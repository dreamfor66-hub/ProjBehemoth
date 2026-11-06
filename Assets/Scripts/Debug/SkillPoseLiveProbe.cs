#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Reflection;
using DungeonSlash;
using UnityEngine;
using UnityEngine.UI;

// Opt-in, scoped checks in the existing Editor. Production pointer handlers and
// authored PNG assignments are exercised; practice enemies remain runtime clones.
public sealed class SkillPoseLiveProbe : MonoBehaviour
{
    public const string Folder = "Assets/Editor/Verification/Results/SkillPoses-2026-11-05/";
    CombatController combat;
    CombatInputController input;
    CombatSceneView scene;
    RunController run;
    PlayerView player;
    Image body;
    CombatSpriteAnimator animator;
    PlayerCombatData previous;
    bool background;
    int failures;
    static readonly BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

    void Awake() { previous = RunSession.SelectedCharacter; background = Application.runInBackground; Application.runInBackground = true; }
    void OnDestroy() { RunSession.SelectedCharacter = previous; Application.runInBackground = background; if (input != null) input.GuardModifierForVerification = null; }
    void Check(bool passed, string label) { File.AppendAllText(Folder + "Runtime.txt", (passed ? "PASS " : "FAIL ") + label + "\n"); if (!passed) failures++; }
    void Contact(string method, params object[] args) => typeof(CombatInputController).GetMethod(method, Private).Invoke(input, args);
    Vector2 ScreenAt(Vector2 point) => RectTransformUtility.WorldToScreenPoint(scene.UiCamera, scene.LogicalArea.TransformPoint(point));
    SpellData Skill(string path) => UnityEditor.AssetDatabase.LoadAssetAtPath<SpellData>("Assets/Data/Items/" + path + ".asset");
    void Select(SpellData skill)
    {
        if (skill == null) throw new InvalidOperationException("Required authored skill asset missing.");
        run.State.RememberSpell(skill); run.State.EquipKnownSkill(0, skill); run.State.SelectSkill(0);
        run.State.RuntimeFor(skill).ResetCooldown(); combat.Player.RefillMp(); input.CancelAll(); player.InterruptAttack();
    }
    IEnumerator Capture(string name)
    {
        yield return new WaitForEndOfFrame();
        var frame = ScreenCapture.CaptureScreenshotAsTexture(); File.WriteAllBytes(Folder + name + ".png", frame.EncodeToPNG()); Destroy(frame);
    }
    public void Run() => StartCoroutine(Safe());
    IEnumerator Safe()
    {
        Directory.CreateDirectory(Folder);
        File.WriteAllText(Folder + "Runtime.txt", "Existing Editor; scoped production skill contact and pose checks. Runtime practice clones only. No DPS/balance suite.\n");
        var stack = new System.Collections.Generic.Stack<IEnumerator>(); stack.Push(Matrix());
        while (stack.Count > 0)
        {
            object yielded;
            try
            {
                if (!stack.Peek().MoveNext()) { stack.Pop(); continue; }
                yielded = stack.Peek().Current;
                if (yielded is IEnumerator nested) { stack.Push(nested); continue; }
            }
            catch (Exception exception) { failures++; File.AppendAllText(Folder + "Runtime.txt", "EXCEPTION " + exception + "\n"); break; }
            yield return yielded;
        }
        File.AppendAllText(Folder + "Runtime.txt", "COMPLETE failures=" + failures + "; real touch device remains untested; artwork requires separate visual review.\n");
        UnityEditor.EditorApplication.delayCall += () => UnityEditor.EditorApplication.isPlaying = false;
    }
    IEnumerator Matrix()
    {
        yield return null; yield return null;
        new GameObject("Skill pose practice clones").AddComponent<OctoberReviewLiveProbe>().Setup(CharacterKind.Warrior, false);
        combat = FindFirstObjectByType<CombatController>(); input = FindFirstObjectByType<CombatInputController>();
        scene = FindFirstObjectByType<CombatSceneView>(); run = FindFirstObjectByType<RunController>(); player = FindFirstObjectByType<PlayerView>();
        foreach (var flow in FindObjectsByType<GameFlowController>(FindObjectsSortMode.None)) flow.enabled = false;
        input.GuardModifierForVerification = false;
        yield return new WaitForSecondsRealtime(.8f);
        var framingDeadline = Time.realtimeSinceStartup + 5;
        while (!player.IsCombatFramingReady && Time.realtimeSinceStartup < framingDeadline) yield return null;
        yield return null;
        body = player.Painting; animator = body.GetComponent<CombatSpriteAnimator>();
        var position = body.rectTransform.anchoredPosition; var scale = body.rectTransform.localScale; var size = body.rectTransform.sizeDelta;
        var point = ScreenAt(scene.MonsterPosition);
        var other = ScreenAt(scene.MonsterPosition + Vector2.left * 260);
        var heat = Skill("Skills/Data_Spell_열참"); Select(heat);
        Check(heat.readyPose == SkillReadyPose.TopToBottom && heat.castPose == SkillCastPose.TopToBottom, "열참 saved Ready/Cast uses TopToBottom");
        Contact("Begin", -2, point); yield return null; yield return null;
        Check(input.PreparingSkill == heat && animator.State == CombatVisualState.Ready && animator.SwingDirection == SwordSwingDirection.TopToBottom
            && body.sprite == animator.library.readyTopToBottom, "열참 right hold displays authored TopToBottom Ready");
        Contact("Move", -2, other); yield return null; yield return null;
        Check(animator.SwingDirection == SwordSwingDirection.TopToBottom, "moving skill pointer retains authored Ready direction");
        yield return Capture("01-Heat-Ready");
        var casts = run.State.SpellCasts;
        Contact("End", -2, point, false); yield return null;
        Check(run.State.SpellCasts == casts + 1 && animator.State == CombatVisualState.Attack && body.sprite == animator.library.attackTopToBottom, "열참 release casts once with matching downward Attack");
        yield return Capture("02-Heat-Attack");

        var spell = Skill("Spells/Data_Spell_화염폭발"); Select(spell);
        combat.Player.StartAttackCooldown();
        var mp = combat.Player.CurrentMp;
        Contact("Begin", -2, other); yield return null; yield return null;
        Check(animator.State == CombatVisualState.Ready && animator.SwingDirection == SwordSwingDirection.RightToLeft && body.sprite == animator.library.ready,
            "ordinary spell uses General Ready during weapon recovery");
        yield return Capture("03-Spell-General-Ready");
        Contact("End", -2, other, true); yield return null; yield return null;
        Check(input.PreparingSkill == null && !input.IsPreparingAttack && animator.State == CombatVisualState.Idle && Mathf.Approximately(mp, combat.Player.CurrentMp),
            "canceled spell clears Ready and preserves MP");

        var shield = Skill("Skills/Data_Spell_방패_밀치기"); Select(shield);
        Check(shield.CanUse(CharacterKind.Warrior) && !shield.CanUse(CharacterKind.Wizard) && shield.readyPose == SkillReadyPose.Guard && shield.castPose == SkillCastPose.Guard,
            "shield bash is Warrior-only with saved Guard Ready/Cast");
        var shieldArea = shield.indicators[0].Resolve(scene.MonsterPosition);
        Check(shieldArea.Type == IndicatorType.Shield && shieldArea.Intersects(new CircleHitShape(shieldArea.Center + new Vector2(.85f, .75f) * shieldArea.Radius, 0))
            && !shieldArea.Intersects(new CircleHitShape(shieldArea.Center + new Vector2(.6f, -.7f) * shieldArea.Radius, 0)),
            "shield collision includes broad shoulder and excludes tapered lower corner");
        Check(shieldArea.Intersects(new CircleHitShape(shieldArea.Center + Vector2.up * (shieldArea.Radius + 10), 10))
            && !shieldArea.Intersects(new CircleHitShape(shieldArea.Center + Vector2.up * (shieldArea.Radius + 10.1f), 10)),
            "shield edge includes exact tangent and rejects outside circle");
        Contact("Begin", -2, point); yield return null; yield return null;
        Check(animator.State == CombatVisualState.Guard && body.sprite == animator.library.guard && !combat.Player.IsGuarding,
            "shield bash aim uses Guard painting without granting guard state");
        yield return Capture("04-Shield-Ready");
        casts = run.State.SpellCasts; var hp = combat.Enemies[0].CurrentHp;
        Contact("End", -2, point, false); yield return null;
        Check(run.State.SpellCasts == casts + 1 && combat.Enemies[0].CurrentHp < hp && animator.State == CombatVisualState.Guard && body.sprite == animator.library.guard,
            "shield bash release applies damage while retaining Guard painting");
        yield return Capture("05-Shield-Impact");

        Select(spell); combat.Player.ResetAttackCooldown();
        Contact("Begin", 5001, other); Contact("Begin", -2, point); yield return null; yield return null;
        Contact("End", -2, point, true); yield return null; yield return null;
        Check(input.PreparingSkill == null && input.IsPreparingAttack && animator.State == CombatVisualState.Ready,
            "canceling skill retains independent held weapon contact");
        Contact("End", 5001, other, true);
        input.GuardModifierForVerification = true; Contact("Begin", 5002, other); yield return null;
        input.GuardModifierForVerification = false;
        casts = run.State.SpellCasts;
        for (var cycle = 0; cycle < 3; cycle++)
        {
            Contact("Begin", -2, point); yield return null;
            Contact("End", -2, point, false); yield return null; yield return null;
            Check(combat.Player.IsGuarding && input.IsGuardHeld && animator.State == CombatVisualState.Guard && run.State.SpellCasts == casts,
                "sustained guard survives skill overlap/lift/repress " + cycle);
        }
        Contact("End", 5002, other, false); yield return null; yield return null;
        Check(!combat.Player.IsGuarding && input.PreparingSkill == null && animator.State == CombatVisualState.Idle, "last guard release restores Idle");
        Check(body.rectTransform.anchoredPosition == position && body.rectTransform.localScale == scale && body.rectTransform.sizeDelta == size,
            $"all skill poses retain fixed actor transforms (position {position}->{body.rectTransform.anchoredPosition}, scale {scale}->{body.rectTransform.localScale}, size {size}->{body.rectTransform.sizeDelta}, framing={player.IsCombatFramingReady})");

        var fallback = ScriptableObject.CreateInstance<CombatSpriteAnimation>(); fallback.idle = animator.library.idle; fallback.readyTopToBottom = animator.library.readyTopToBottom;
        Check(fallback.For(CombatVisualState.Ready, SwordSwingDirection.TopToBottom) == fallback.readyTopToBottom,
            "directional Ready can be assigned without directional Attack");
        animator.Play(fallback, CombatVisualState.Ready, true, SwordSwingDirection.BottomToTop);
        Check(body.enabled && body.sprite == fallback.idle, "missing selected Ready safely falls back to Idle instead of a white Image");
        animator.Play(combat.Player.Data.combatAnimation, CombatVisualState.Idle); Destroy(fallback);
    }
}
#endif
