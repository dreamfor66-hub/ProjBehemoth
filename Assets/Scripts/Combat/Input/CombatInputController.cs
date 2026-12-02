using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace DungeonSlash
{
    public sealed class CombatInputController : MonoBehaviour
    {
        [SerializeField] private CombatSceneView sceneView;
        [SerializeField] private CombatController combat;
        private sealed class Contact
        {
            public Vector2 Start, Latest, AttackStart;
            public Vector2 LastScreen;
            public SwordSwingDirection Swing;
            public bool SwingLocked;
            public float Held;
            public bool Guard, Eligible, Charged, Capturing, Consumed, PlayerOrigin, Spell, WaitingRecovery;
            public int ChargeLevel = 1, Target = -1;
            public SpellData Skill;
            public float StillSince = -1f;
            public readonly SwipeGestureAnalyzer Analyzer = new();
            public readonly TargetTraversalConfirmation Traversal = new();
        }
        private readonly Dictionary<int, Contact> contacts = new();
        public PointerGestureState State { get; private set; }
        public float ChargeProgress { get; private set; }
        public float SecondChargeProgress { get; private set; }
        public Vector2 ChargeOrigin { get; private set; }
        public bool TryGetAttackPointer(out Vector2 position)
        {
            var contact=contacts.Values.FirstOrDefault(c=>!c.Guard&&!c.Consumed);
            position=contact!=null?contact.Latest:Vector2.zero;return contact!=null;
        }
        public float CastingSeconds { get; private set; }
        public bool IsChargingAction => State is PointerGestureState.Charging or PointerGestureState.Charged or PointerGestureState.SecondCharging or PointerGestureState.SecondCharged;
        public SpellData PreparingSkill => contacts.Values.FirstOrDefault(contact => contact.Spell && !contact.Consumed && !contact.Guard)?.Skill;
        public bool IsPreparingAttack => combat?.Player != null && combat.Player.IsAlive && !combat.Player.HoldingGuard && contacts.Values.Any(contact => !contact.Consumed && !contact.Guard && (contact.Spell ? contact.Skill != null : combat.Player.CanStartCharge() && !contact.WaitingRecovery));
        // Predict the Ready from the press side; latch the first deliberate stroke.
        // Crossing the target or lifting another finger cannot change that contact's pose.
        public SwordSwingDirection PreparingSwing => contacts.Values.FirstOrDefault(contact=>!contact.Consumed&&!contact.Guard)?.Swing??SwordSwingDirection.RightToLeft;
        public bool IsGuardKeyHeld
        {
            get
            {
#if UNITY_EDITOR
                if(GuardModifierForVerification.HasValue)return GuardModifierForVerification.Value;
#endif
                return Input.GetKey(KeyCode.Space);
            }
        }
#if UNITY_EDITOR
        internal bool? SpellModifierForVerification { get; set; }
        public bool? GuardModifierForVerification { get; set; }
#endif
        public bool IsSpellKeyHeld
        {
            get
            {
#if UNITY_EDITOR
                if(SpellModifierForVerification.HasValue)return SpellModifierForVerification.Value;
#endif
                return Input.GetKey(KeyCode.LeftShift)||Input.GetKey(KeyCode.RightShift);
            }
        }
        public bool IsCastingHeld => false;
        public bool IsGuardHeld => contacts.Values.Any(contact => contact.Guard && !contact.Consumed) || IsGuardKeyHeld;
        public void Configure(CombatSceneView scene, CombatController controller) { sceneView = scene; combat = controller; }
        private void Awake() => Input.simulateMouseWithTouches = false;
        private void OnDisable() => CancelAll();
        private void OnApplicationFocus(bool focused) { if (!focused) CancelAll(); }
        private void Update()
        {
            if (combat == null || combat.Player == null || !combat.IsActive || combat.InputPaused) { CancelAll(); return; }
            if (Input.GetKeyDown(KeyCode.Escape)) CancelAll();
            if (!contacts.Values.Any(contact => contact.Spell && !contact.Consumed)
                && !(EventSystem.current?.currentSelectedGameObject?.GetComponent<TMPro.TMP_InputField>() is { isFocused: true }))
                for (var slot = 0; slot < 3; slot++)
                    if (Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1 + slot)) || Input.GetKeyDown((KeyCode)((int)KeyCode.Keypad1 + slot)))
                        combat.Run.SelectSkill(slot);
            if (Input.mouseScrollDelta.y != 0 && !contacts.Values.Any(contact => contact.Spell && !contact.Consumed))
                combat.Run.CycleSkill(Input.mouseScrollDelta.y > 0 ? -1 : 1);
            // Apply keyboard defense before processing this frame's offensive samples.
            if (IsGuardKeyHeld) ApplyGuard(true);
            if (Input.touchCount > 0)
            {
                foreach (var touch in Input.touches)
                {
                    if (touch.phase == TouchPhase.Began) Begin(touch.fingerId, touch.position);
                    else if (touch.phase is TouchPhase.Ended or TouchPhase.Canceled) End(touch.fingerId, touch.position, touch.phase == TouchPhase.Canceled);
                    else Move(touch.fingerId, touch.position);
                }
            }
            else
            {
                if (Input.GetMouseButtonDown(0)) Begin(-1, Input.mousePosition);
                if (Input.GetMouseButton(0)) Move(-1, Input.mousePosition);
                if (Input.GetMouseButtonUp(0)) End(-1, Input.mousePosition, false);
                if (Input.GetMouseButtonDown(1)) Begin(-2,Input.mousePosition);
                if (Input.GetMouseButton(1)) Move(-2,Input.mousePosition);
                if (Input.GetMouseButtonUp(1)) End(-2,Input.mousePosition,false);
            }
            var held = IsGuardHeld;
            ApplyGuard(held);
            CastingSeconds = 0;
            RefreshState();
        }
        private bool OverButton(Vector2 position)
        {
            if (EventSystem.current == null) return false;
            var hits = new List<RaycastResult>();
            EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = position }, hits);
            return hits.Any(hit => hit.gameObject.GetComponentInParent<Button>() != null
                && !(combat != null && combat.IsActive && hit.gameObject.GetComponentInParent<CompanionView>() != null));
        }
        private void Begin(int id, Vector2 screen)
        {
            if (OverButton(screen) || !sceneView.TryScreenToLogical(screen, null, out var position)) return;
            var spell = id == -2;
            var guard = !spell && IsGuardKeyHeld;
            var onPlayer = combat.IsPointerInsidePlayerBody(position);
            var contact = new Contact { Start = position, Latest = position, LastScreen = screen, Guard = guard, PlayerOrigin=onPlayer, Spell=spell, Eligible = !spell && !guard && combat.Player.CanStartCharge() };
            contact.WaitingRecovery=!spell&&!guard&&!combat.Player.CanStartCharge();
            contact.Skill = spell ? combat.Run.SelectedSkill : null;
            contact.Swing = SwordSwingDirectionUtility.FromVector(sceneView.MonsterPosition - position);
            contact.Analyzer.Reset(position, Time.unscaledTime); contacts[id] = contact;
            if (guard) ApplyGuard(true);
            else if (!spell && IsGuardHeld) contact.Consumed = true;
        }
        private void Move(int id, Vector2 screen)
        {
            if (!contacts.TryGetValue(id, out var contact) || contact.Consumed) return;
            // Rebase the existing stroke at the same physical screen position.
            // Camera travel must never manufacture a swipe or a downward guard.
            sceneView.TryScreenToLogical(contact.LastScreen, sceneView.UiCamera, out var rebased);
            var cameraShift = rebased - contact.Latest;
            if (cameraShift.sqrMagnitude > .0001f)
            {
                contact.Start += cameraShift;
                contact.AttackStart += cameraShift;
                contact.Latest = rebased;
                contact.Analyzer.Translate(cameraShift);
            }
            sceneView.TryScreenToLogical(screen, sceneView.UiCamera, out var current);
            contact.LastScreen = screen;
            var previous = contact.Latest; contact.Latest = current; contact.Held += combat.CombatDeltaTime;
            if (contact.Guard) return;
            if (!contact.Spell && contact.PlayerOrigin && combat.IsDownwardGuardGesture(contact.Start,current))
            {contact.Guard=true;contact.Eligible=false;contact.Capturing=false;ApplyGuard(true);return;}
            if (IsGuardHeld) { contact.Consumed=true; return; }
            // Skills aim continuously and commit only on release. Pointer speed and
            // traversal never rotate, resize, or trigger their authored attack area.
            if (contact.Spell) return;
            var player = combat.Player;
            // A held contact survives recovery, but none of that blocked time counts as charge.
            // Re-arm from the current pointer position when offense becomes available again.
            if (!contact.Spell && !player.CanStartCharge())
            {
                contact.WaitingRecovery=true;contact.Held=0;contact.Eligible=contact.Charged=contact.Capturing=false;
                contact.ChargeLevel=1;contact.Analyzer.Reset(current,Time.unscaledTime);contact.Traversal.Reset();return;
            }
            if (contact.WaitingRecovery)
            {
                contact.WaitingRecovery=false;contact.Start=contact.Latest=current;contact.Held=0;
                contact.Swing = SwordSwingDirectionUtility.FromVector(sceneView.MonsterPosition - current);
                contact.SwingLocked = false;
                contact.Eligible=true;contact.Charged=contact.Capturing=false;contact.ChargeLevel=1;
                contact.Analyzer.Reset(current,Time.unscaledTime);contact.Traversal.Reset();return;
            }
            var stroke = current - contact.Start;
            if (!contact.SwingLocked && stroke.magnitude > player.ChargeTolerance)
            {
                contact.Swing = SwordSwingDirectionUtility.FromVector(stroke);
                contact.SwingLocked = true;
            }
            if (contact.Capturing) { if (ConfirmTraversal(contact, previous, current)) Commit(contact); return; }
            contact.Analyzer.AddSample(current, Time.unscaledTime, player.SwipeSampleWindowSeconds);
            if (contact.Eligible && !contact.Spell)
            {
                if (contact.Held >= player.CurrentChargeDuration) contact.Charged = true;
                if (player.DoubleChargeEnabled && contact.Held >= player.CurrentChargeDuration * 2f) contact.ChargeLevel = 2;
                if (Vector2.Distance(current, contact.Start) > player.ChargeTolerance) contact.Eligible = false;
            }
            if ((!contact.Eligible || contact.Charged) && contact.Analyzer.TryGetGesture(player.MinimumSwipeDistance, player.MinimumSwipeSpeed, player.MinimumDirectionConsistency, out var gesture))
            {
                contact.Capturing = true; contact.AttackStart = gesture.TrailStart;
                if (ConfirmTraversal(contact, contact.Start, current)) Commit(contact);
            }
        }
        private void End(int id, Vector2 screen, bool canceled)
        {
            if (!contacts.TryGetValue(id, out var contact)) return;
            if (!canceled && !contact.Consumed) Move(id, screen);
            sceneView.TryScreenToLogical(screen, sceneView.UiCamera, out var released);
            contact.Latest = released;
            if (!canceled && !contact.Consumed)
            {
                if (contact.Spell)
                {
                    if (!OverButton(screen) && sceneView.TryScreenToLogical(screen, null, out var aim) && !IsGuardHeld)
                        combat.TryUseSkill(contact.Skill, aim, contact.Swing);
                    contact.Consumed = true;
                }
                else if (contact.Capturing) Commit(contact);
            }
            contacts.Remove(id);
            ApplyGuard(IsGuardHeld);
            if (!IsCastingHeld) CastingSeconds = 0;
        }
        private bool ConfirmTraversal(Contact contact, Vector2 from, Vector2 to)
        {
            var direction = (to - contact.AttackStart).normalized;
            var crossed = combat.FarthestTraversalTarget(from, to, contact.AttackStart, direction);
            if (crossed >= 0 && crossed != contact.Target)
            { contact.Target = crossed; contact.Traversal.Reset(); }
            if (contact.Target < 0) return false;
            var moving = Vector2.Distance(from, to) > combat.Player.TraversalStationaryDistance;
            if (moving) contact.StillSince = -1f;
            else if (contact.StillSince < 0) contact.StillSince = Time.unscaledTime;
            if (!moving && contact.StillSince >= 0 && Time.unscaledTime - contact.StillSince >= combat.Player.TraversalStopConfirmSeconds) return true;
            if (!combat.TryGetTraversalTargetState(contact.Target, from, out var wasInside, out _) || !combat.TryGetTraversalTargetState(contact.Target, to, out var inside, out var outside)) return false;
            var confirmed = contact.Traversal.Observe(combat.DoesTraversalTargetTouch(contact.Target, from, to), wasInside, inside, outside, Vector2.Distance(from, to), Time.unscaledTime,
                combat.Player.TraversalExitDistance, combat.Player.TraversalStationaryDistance, combat.Player.TraversalStopConfirmSeconds);
            return confirmed && !combat.HasTraversalTargetAhead(contact.Target, to, direction);
        }
        private void Commit(Contact contact)
        {
            if (IsGuardHeld || contact.Consumed) return;
            var segment = new AttackSegment(contact.AttackStart, contact.Latest, combat.Player.SegmentWidth);
            if (contact.Spell) combat.TryUseSkill(contact.Skill, segment, contact.Swing);
            else combat.ExecuteAttack(segment, contact.Charged, contact.ChargeLevel,contact.Swing);
            contact.Consumed = true;
        }
        private void RefreshState()
        {
            ChargeProgress = SecondChargeProgress = 0;
            var contact = contacts.Values.FirstOrDefault(item => !item.Guard && !item.Spell && !item.Consumed);
            if (contact != null)
            {
                ChargeOrigin = contact.Latest;
                if(!combat.Player.CanStartCharge()||contact.WaitingRecovery){State=PointerGestureState.Pressed;return;}
                ChargeProgress = contact.Eligible || contact.Charged ? Mathf.Clamp01(contact.Held / combat.Player.CurrentChargeDuration) : 0;
                SecondChargeProgress = combat.Player.DoubleChargeEnabled ? Mathf.Clamp01(contact.Held / combat.Player.CurrentChargeDuration - 1f) : 0;
                State = contact.Capturing ? PointerGestureState.Attacking : contact.Charged ? PointerGestureState.Charged : contact.Eligible ? PointerGestureState.Charging : PointerGestureState.Pressed;
            }
            else State = IsGuardHeld ? PointerGestureState.Guarding : PointerGestureState.None;
        }
        public void CancelAll()
        {
            contacts.Clear(); State = PointerGestureState.None; CastingSeconds = ChargeProgress = SecondChargeProgress = 0;
            combat?.Player?.TrySetGuard(false);
        }
        private void ApplyGuard(bool held)
        {
            if (held)
            {
                foreach (var c in contacts.Values.Where(c => !c.Guard))
                { c.Consumed=true; c.Eligible=c.Charged=c.Capturing=false; c.Held=0; c.Traversal.Reset(); }
                ChargeProgress=SecondChargeProgress=0;
            }
            combat.SetManualGuard(held);
        }
        public SkillAimState SkillAim
        {
            get
            {
                var contact = contacts.Values.FirstOrDefault(item => item.Spell && !item.Consumed && !item.Guard);
                return contact?.Skill != null ? combat.BuildSkillAim(contact.Skill, contact.Latest) : null;
            }
        }
        public AttackSegment? SpellAim => SkillAim?.Segment;
        public void ResetCasting() => CastingSeconds = 0;
    }
}
