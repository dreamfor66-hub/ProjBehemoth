#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using DungeonSlash;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

public sealed partial class SkillAimLiveProbe : MonoBehaviour
{
    public const int Revision = 12;
    public const string Folder = "Assets/Editor/Verification/Results/HitPipeline/";
    CombatController combat; CombatInputController input; CombatSceneView scene; RunController run;
    int failures; bool background; PlayerCombatData previous;
    static readonly BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    void Awake() { background = Application.runInBackground; Application.runInBackground = true; previous = RunSession.SelectedCharacter; }
    void OnDestroy() { Application.runInBackground = background; RunSession.SelectedCharacter = previous; if (input != null) input.GuardModifierForVerification = null; }
    void Check(bool value, string label) { File.AppendAllText(Folder + "Runtime.txt", (value ? "PASS " : "FAIL ") + label + "\n"); if (!value) failures++; }
    void Contact(string method, params object[] values) => typeof(CombatInputController).GetMethod(method, Private).Invoke(input, values);
    void Resolve() => typeof(CombatController).GetMethod("ResolveQueuedAbilities", Private).Invoke(combat, new object[] { 0 });
    Vector2 Screen(Vector2 point) => RectTransformUtility.WorldToScreenPoint(scene.UiCamera, scene.LogicalArea.TransformPoint(point));
    void Select(SpellData skill)
    {
        run.State.RememberSpell(skill); run.State.EquipKnownSkill(0, skill); run.State.SelectSkill(0);
        run.State.RuntimeFor(skill).ResetCooldown(); combat.Player.RefillMp();
    }
    Vector2 ActorPoint(SpellData skill, SkillActorTargets kind)
    {
        var painting = kind == SkillActorTargets.Self ? Object.FindFirstObjectByType<PlayerView>().Painting
            : Object.FindFirstObjectByType<CompanionView>().body.GetComponent<Image>();
        var area = SkillActorPainting.VisibleBounds(painting, scene.LogicalArea);
        bool Eligible(Vector2 p) => combat.BuildSkillAim(skill, p)?.Target?.Kind == kind
            && !(bool)typeof(CombatInputController).GetMethod("OverButton", Private).Invoke(input, new object[] { Screen(p) });
        if (Eligible(area.center)) return area.center;
        Vector2? best = null; var distance = float.PositiveInfinity;
        for (var y = area.yMax - 20; y > area.yMin; y -= 14)
            for (var x = area.xMin + 20; x < area.xMax; x += 14)
            {
                var p = new Vector2(x, y);
                if (Eligible(p) && (p - area.center).sqrMagnitude < distance)
                { best = p; distance = (p - area.center).sqrMagnitude; }
            }
        if (best.HasValue) return best.Value;
        throw new InvalidOperationException("No visible selectable actor: " + kind);
    }
    IEnumerator CastActor(SpellData skill, SkillActorTargets kind)
    {
        Contact("Begin", -2, Screen(ActorPoint(skill, kind))); yield return null;
        Contact("Move", -2, Screen(ActorPoint(skill, kind))); yield return null;
        var point = ActorPoint(skill, kind); var aim = combat.BuildSkillAim(skill, point);
        var before = run.State.SpellCasts;
        File.AppendAllText(Folder + "Runtime.txt", $"ACTOR RELEASE {skill.id} kind={aim.Target?.Kind} companion={aim.Target?.Buffs.Companion?.displayName} ready={aim.Ready} harmful={aim.Target?.Buffs.Active.Count(buff => buff.Data.harmful)} point={point}\n");
        Contact("End", -2, Screen(point), false); yield return null;
        File.AppendAllText(Folder + "Runtime.txt", $"ACTOR RESULT casts={run.State.SpellCasts - before} harmful={aim.Target?.Buffs.Active.Count(buff => buff.Data.harmful)}\n");
    }
    IEnumerator Cast(Vector2 point)
    {
        Contact("Begin", -2, Screen(point)); yield return null;
        Contact("Move", -2, Screen(point)); yield return null;
        Contact("End", -2, Screen(point), false); yield return null;
    }
    IEnumerator Capture(string name)
    {
        yield return new WaitForSeconds(.9f);
        yield return new WaitForEndOfFrame();
        var t = ScreenCapture.CaptureScreenshotAsTexture(); File.WriteAllBytes(Folder + name + ".png", t.EncodeToPNG()); Destroy(t);
    }
    public void Run() => StartCoroutine(Safe());
    public void Inspect() => StartCoroutine(Manual());
    IEnumerator Manual()
    {
        yield return null;
        new GameObject("Manual aim practice").AddComponent<OctoberReviewLiveProbe>().Setup(CharacterKind.Warrior, false);
        combat = Object.FindFirstObjectByType<CombatController>(); input = Object.FindFirstObjectByType<CombatInputController>();
        scene = Object.FindFirstObjectByType<CombatSceneView>(); run = Object.FindFirstObjectByType<RunController>();
        foreach (var flow in Object.FindObjectsByType<GameFlowController>(FindObjectsSortMode.None)) flow.enabled = false;
        Select(combat.Content.spells.First(skill => skill.displayName == "열참"));
        var casts = run.State.SpellCasts;
        File.WriteAllText(Folder + "Manual.txt", "READY casts=" + casts + " mp=" + combat.Player.CurrentMp + " hp=" + combat.Enemies[0].CurrentHp + "\n");
        while (combat.IsActive)
        {
            if (run.State.SpellCasts != casts)
            {
                casts = run.State.SpellCasts;
                File.AppendAllText(Folder + "Manual.txt", "CAST casts=" + casts + " mp=" + combat.Player.CurrentMp + " hp=" + combat.Enemies[0].CurrentHp + "\n");
            }
            yield return null;
        }
    }
    IEnumerator Safe()
    {
        Directory.CreateDirectory(Folder); File.WriteAllText(Folder + "Runtime.txt", "Revision " + Revision + "\nExisting Editor; production input Begin/Move/End across live frames. Practice clones only. No DPS/balance suite.\n");
        var stack = new System.Collections.Generic.Stack<IEnumerator>(); stack.Push(Matrix());
        while (stack.Count > 0)
        {
            object result;
            try
            {
                if (!stack.Peek().MoveNext()) { stack.Pop(); continue; }
                result = stack.Peek().Current;
                if (result is IEnumerator nested) { stack.Push(nested); continue; }
            }
            catch (Exception exception) { failures++; File.AppendAllText(Folder + "Runtime.txt", "EXCEPTION " + exception + "\n"); break; }
            yield return result;
        }
        File.AppendAllText(Folder + "Runtime.txt", "COMPLETE failures=" + failures + "\n");
        UnityEditor.EditorApplication.delayCall += () => UnityEditor.EditorApplication.isPlaying = false;
    }
    IEnumerator Matrix()
    {
        yield return null;
        new GameObject("Aim practice").AddComponent<OctoberReviewLiveProbe>().Setup(CharacterKind.Warrior, false);
        combat = Object.FindFirstObjectByType<CombatController>(); input = Object.FindFirstObjectByType<CombatInputController>();
        scene = Object.FindFirstObjectByType<CombatSceneView>(); run = Object.FindFirstObjectByType<RunController>();
        input.GuardModifierForVerification = false;
        foreach (var flow in Object.FindObjectsByType<GameFlowController>(FindObjectsSortMode.None)) flow.enabled = false;
        var source = combat.Enemies[0].Data;
        var encounter = ScriptableObject.CreateInstance<EncounterData>(); encounter.displayName = "조준 검증";
        encounter.members.Add(new EncounterMember { monster = source, offset = new Vector2(-260, 0) });
        encounter.members.Add(new EncounterMember { monster = source, offset = new Vector2(260, 0) });
        combat.ResetEncounter(); combat.PrepareFixedEncounter(run.State, encounter, 1); combat.BeginPreparedCombat();
        yield return null; yield return null;
        var active = (IList)typeof(CombatController).GetField("activeMonsters", Private).GetValue(combat);
        Vector2 Pos(int index) => (Vector2)active[index].GetType().GetProperty("Position").GetValue(active[index]);
        var a = Pos(0); var b = Pos(1);
        yield return HitPipelineMatrix(a, b);
        yield return SequenceMatrix(a, b);
        var slash = combat.Content.spells.First(skill => skill.displayName == "열참"); Select(slash);
        Check(!slash.IsActorTargeted && slash.indicators[0].type == IndicatorType.Line && Mathf.Abs(slash.indicators[0].startPos.x - slash.indicators[0].endPos.x) < .01f, "serialized 열참 is a fixed vertical line");
        var hp0 = combat.Enemies[0].CurrentHp; var hp1 = combat.Enemies[1].CurrentHp; var mp = combat.Player.CurrentMp;
        Contact("Begin", -2, Screen(a)); yield return null;
        Contact("Move", -2, Screen(b)); yield return null;
        var guide = Object.FindFirstObjectByType<SpellAimGuide>();
        Check(guide != null && guide.enabled && guide.CurrentAim != null, "hold displays the live serialized aim indicator");
        Check(combat.Enemies[0].CurrentHp == hp0 && combat.Enemies[1].CurrentHp == hp1 && Mathf.Abs(combat.Player.CurrentMp - mp) < .1f && run.State.RuntimeFor(slash).Cooldown == 0, "pointer movement and traversal while held neither attack nor spend resources");
        var low = combat.BuildSkillAim(slash, b + Vector2.down * 150); var high = combat.BuildSkillAim(slash, b + Vector2.up * 150);
        Check(Mathf.Abs(low.Segment.Start.x - high.Segment.Start.x) < .01f && low.Segment.Start.y < scene.LogicalArea.rect.yMin && high.Segment.End.y > scene.LogicalArea.rect.yMax, "authored long vertical indicator covers the arena across vertical origin movement");
        yield return Capture("01-VerticalAim");
        var preparedSwing = input.PreparingSwing;
        Contact("End", -2, Screen(b), false); yield return null;
        Check(Object.FindFirstObjectByType<PlayerView>().Painting.GetComponent<CombatSpriteAnimator>().SwingDirection == preparedSwing, "moving the aim origin preserves the authored Ready/Attack painting pair");
        Check(combat.Enemies[0].CurrentHp == hp0 && combat.Enemies[1].CurrentHp < hp1 && Mathf.Abs(combat.Player.CurrentMp - (mp - slash.mpCost)) < .3f, "release attacks only the final fixed path and charges MP once");
        var casts = run.State.SpellCasts; Contact("End", -2, Screen(b), false); yield return null;
        Check(run.State.SpellCasts == casts, "duplicate release cannot cast twice");
        Select(slash); mp = combat.Player.CurrentMp;
        Contact("Begin", -2, Screen(a)); yield return null; Contact("End", -2, Screen(a), true); yield return null;
        Check(run.State.RuntimeFor(slash).Cooldown == 0 && Mathf.Abs(combat.Player.CurrentMp - mp) < .1f, "canceled contact is free");
        Contact("Begin", -2, Screen(a)); Contact("End", -2, Screen(new Vector2(scene.LogicalArea.rect.xMax + 100, 0)), false); yield return null;
        Check(run.State.RuntimeFor(slash).Cooldown == 0, "release outside combat cancels");
        var ui = new GameObject("Scoped UI cancel target", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        ui.transform.SetParent(scene.LogicalArea, false);
        var uiRect = (RectTransform)ui.transform; uiRect.sizeDelta = Vector2.one * 70; uiRect.anchoredPosition = a + Vector2.up * 150;
        yield return null;
        var uiPoint = RectTransformUtility.WorldToScreenPoint(scene.UiCamera, uiRect.TransformPoint(uiRect.rect.center));
        Contact("Begin", -2, Screen(a)); Contact("End", -2, uiPoint, false); yield return null;
        Check(run.State.RuntimeFor(slash).Cooldown == 0, "releasing a skill over a UI button cancels without payment");
        Destroy(ui);
        Contact("Begin", -2, Screen(a)); input.CancelAll(); Contact("End", -2, Screen(a), false); yield return null;
        Check(input.SkillAim == null && run.State.RuntimeFor(slash).Cooldown == 0, "cancel clears preview and prevents a later release cast");
        var flurry = combat.Content.spells.First(skill => skill.displayName == "연속베기"); Select(flurry);
        hp0 = combat.Enemies[0].CurrentHp; mp = combat.Player.CurrentMp;
        yield return Cast(a); yield return new WaitForSeconds(flurry.hitInterval * flurry.indicators.Count + .1f);
        Check(Mathf.Abs((hp0 - combat.Enemies[0].CurrentHp) - combat.Player.NormalAttackDamage * flurry.hits[0].damage.amount * flurry.indicators.Count) < .2f && Mathf.Abs(combat.Player.CurrentMp - (mp - flurry.mpCost)) < 1, "release preserves five authored hits with one MP payment");
        var bolt = combat.Content.spells.First(skill => skill.id == "Ember"); Select(bolt);
        var moved = combat.BuildSkillAim(bolt, a + new Vector2(40, 55));
        Check(bolt.indicators[0].type == IndicatorType.Circle && moved.Segment.Start == moved.Origin && Mathf.Approximately(moved.Segment.Width, bolt.indicators[0].radius * 2), "bolt circle shares its radius and two-axis origin with collision");
        Contact("Begin", -2, Screen(a)); yield return null; yield return Capture("02-CircleAim"); Contact("End", -2, Screen(a), false); yield return null;
        var meteor = combat.Content.spells.First(skill => skill.id == "Meteor"); Select(meteor);
        Check(meteor.indicators[0].type == IndicatorType.Line && Mathf.Approximately(combat.BuildSkillAim(meteor, a).Segment.Width, meteor.indicators[0].radius), "meteor previews and resolves its authored column width");
        Contact("Begin", -2, Screen(a)); yield return null; yield return Capture("03-ColumnAim"); Contact("End", -2, Screen(a), true);
        var rain = combat.Content.spells.First(skill => skill.id == "IcicleShower"); Select(rain);
        hp0 = combat.Enemies[0].CurrentHp; mp = combat.Player.CurrentMp; casts = run.State.SpellCasts;
        yield return Cast(a);
        var firstRainHit = combat.Enemies[0].CurrentHp;
        combat.InputPaused = true; yield return new WaitForSecondsRealtime(.2f);
        Check(Mathf.Approximately(firstRainHit, combat.Enemies[0].CurrentHp), "paused falling-area skill cannot apply queued hits");
        combat.InputPaused = false;
        yield return new WaitForSeconds(rain.hitInterval * rain.indicators.Count + .15f);
        var rainContext = new EquipmentTriggerContext(default, TriggerAttackType.None, TriggerAttackWay.None, false, false, spell: rain);
        var rainDamage = rain.hits[0].damage.amount * combat.Player.AllDamageMultiplier * combat.Player.ElementMultiplier(rain.element) * (1 + combat.Player.Rule(AbilityRule.SpellDamageBonus, rainContext)) * rain.indicators.Count;
        Check(Mathf.Abs(hp0 - combat.Enemies[0].CurrentHp - rainDamage) < .2f && run.State.SpellCasts == casts + 1
            && combat.Player.CurrentMp < mp - rain.mpCost + rain.hitInterval * rain.indicators.Count * 1.5f,
            "falling-area skill resumes all authored pulses at the confirmed coordinate with one cast");
        var persistent = combat.Content.spells.First(skill => skill.id == "VortexLightning"); Select(persistent);
        hp0 = combat.Enemies[0].CurrentHp; casts = run.State.SpellCasts;
        yield return Cast(a);
        yield return new WaitForSeconds(persistent.hitInterval * persistent.indicators.Count + .15f);
        var areaContext = new EquipmentTriggerContext(default, TriggerAttackType.None, TriggerAttackWay.None, false, false, spell: persistent);
        var areaDamage = persistent.hits[0].damage.amount * combat.Player.AllDamageMultiplier * combat.Player.ElementMultiplier(persistent.element)
            * (1 + combat.Player.Rule(AbilityRule.SpellDamageBonus, areaContext)) * persistent.indicators.Count;
        Check(Mathf.Abs(hp0 - combat.Enemies[0].CurrentHp - areaDamage) < .2f && run.State.SpellCasts == casts + 1,
            "persistent area applies each authored pulse once at the fixed confirmed coordinate");
        var enchant = combat.Content.spells.First(skill => skill.id == "EnchantLightning"); Select(enchant);
        var buff = enchant.hits.SelectMany(hit => hit.hitApplyBuff).First();
        Check(Mathf.Approximately(buff.ReleaseData.Time, 10) && Mathf.Approximately(enchant.cooldownSeconds, 10), "enchant's authored ten-second duration and cooldown are preserved");
        Contact("Begin", -2, Screen(a)); yield return null; yield return null;
        Check(input.SkillAim?.Target?.Buffs == combat.Enemies[0].Buffs && Object.FindObjectsByType<SkillTargetOutline>(FindObjectsSortMode.None).Any(outline => outline.enabled), "valid hovered enemy has a recipient and visible outline");
        yield return Capture("04-EnemyTarget"); Contact("End", -2, Screen(a), false); yield return null;
        Check(combat.Enemies[0].Buffs.Has(buff) && !run.State.Buffs.Has(buff) && !combat.Enemies[1].Buffs.Has(buff), "targeted enchant applies only to the selected enemy");
        var playerHp = combat.Player.CurrentHp;
        typeof(CombatController).GetMethod("ApplyMonsterAttack", Private).Invoke(combat, new object[] { active[0], source.attacks.First() }); yield return null;
        Check(combat.Player.CurrentHp < playerHp, "enchanted enemy's outgoing hit gains enchant damage against the player");
        combat.Enemies[0].Buffs.Remove(buff); combat.Enemies[0].Buffs.UpdateState(0);
        Select(enchant); var self = ActorPoint(enchant, SkillActorTargets.Self); var selfAim = combat.BuildSkillAim(enchant, self);
        File.AppendAllText(Folder + "Runtime.txt", "SELF " + self + " target=" + selfAim?.Target?.Kind + "\n");
        yield return Cast(self);
        Check(run.State.Buffs.Has(buff), "self is a selectable enchant recipient");
        run.State.Buffs.Remove(buff); run.State.Buffs.UpdateState(0); combat.Player.ResetAttackCooldown();
        hp0 = combat.Enemies[0].CurrentHp;
        combat.ExecuteAttack(new AttackSegment(a + Vector2.left * 120, a + Vector2.right * 120, 24), false); yield return null;
        var ordinaryDamage = hp0 - combat.Enemies[0].CurrentHp;
        Select(enchant); yield return Cast(self);
        hp0 = combat.Enemies[0].CurrentHp; combat.Player.ResetAttackCooldown();
        combat.ExecuteAttack(new AttackSegment(a + Vector2.left * 120, a + Vector2.right * 120, 24), false); yield return null;
        Check(hp0 - combat.Enemies[0].CurrentHp >= ordinaryDamage + 3.9f, "self enchant augments an ordinary attack through the shared outgoing-hit event");
        run.State.Buffs.Remove(buff); run.State.Buffs.UpdateState(0);
        var companionItem = combat.Content.equipment.First(item => item.abilities.SelectMany(unit => unit.effects).Any(effect => effect.effectType == EffectType.SummonCompanion && effect.companion != null));
        companionItem = Object.Instantiate(companionItem); companionItem.scope = RelicScope.Shared;
        run.State.TryEquip(companionItem); typeof(CombatController).GetMethod("RefreshCompanions", Private).Invoke(combat, null);
        yield return null; yield return null;
        var companion = companionItem.abilities.SelectMany(unit => unit.effects).First(effect => effect.effectType == EffectType.SummonCompanion).companion;
        var companionView = Object.FindObjectsByType<CompanionView>(FindObjectsSortMode.None).First();
        var companionPoint = ActorPoint(enchant, SkillActorTargets.Companions);
        Select(enchant); Contact("Begin", -2, Screen(companionPoint)); yield return null; yield return null;
        Check(input.SkillAim?.Target?.Kind == SkillActorTargets.Companions, "companion painting remains selectable through its navigation button");
        yield return Capture("05-CompanionTarget"); Contact("End", -2, Screen(companionPoint), false); yield return null;
        Check(combat.CompanionBuffs(companion).Has(buff) && !run.State.Buffs.Has(buff), "companion has an independent enchant instance");
        hp0 = combat.Enemies[0].CurrentHp;
        var damage = new EquipmentEffect { effectType = EffectType.Damage, effectMagnitude = 1 };
        var ctx = new EquipmentTriggerContext(default, TriggerAttackType.None, TriggerAttackWay.None, false, false, combat.Enemies[0]);
        run.State.ExecuteActivation(new EquipmentActivation(companionItem, new EquipmentAbility { target = TargetType.Enemy }, damage, ctx, "aim companion test"), false); Resolve(); yield return null;
        Check(hp0 - combat.Enemies[0].CurrentHp >= 4.9f, "companion's own attack receives its enchant damage");
        var cleanse = combat.Content.spells.First(skill => skill.id == "Cleanse");
        var affliction = ScriptableObject.CreateInstance<BuffData>(); affliction.name = affliction.displayName = "Scoped cleanse affliction"; affliction.harmful = true;
        affliction.ReleaseData = new BuffReleaseData { Type = BuffReleaseType.Time, Time = 30 };
        var companionBuffs = combat.CompanionBuffs(companion);
        foreach (var manager in new[] { run.State.Buffs, companionBuffs, combat.Enemies[0].Buffs }) { manager.Add(affliction, root: run.State); manager.UpdateState(0); }
        Select(cleanse); yield return Cast(a);
        Check(!combat.Enemies[0].Buffs.Has(affliction) && run.State.Buffs.Has(affliction) && companionBuffs.Has(affliction), "targeted cleanse clears only the selected enemy's harmful effects");
        Select(cleanse); self = ActorPoint(cleanse, SkillActorTargets.Self); yield return Cast(self);
        Check(!run.State.Buffs.Has(affliction) && companionBuffs.Has(affliction), "self cleanse leaves a companion's harmful effects intact");
        Select(cleanse); yield return CastActor(cleanse, SkillActorTargets.Companions);
        Check(!companionBuffs.Has(affliction), "companion cleanse resolves on the selected companion");
        var marker = ScriptableObject.CreateInstance<BuffData>(); marker.name = marker.displayName = "Scoped team marker";
        marker.ReleaseData = new BuffReleaseData { Type = BuffReleaseType.Time, Time = 10 };
        var timed = ScriptableObject.CreateInstance<BuffData>(); timed.name = timed.displayName = "Scoped companion clock";
        timed.ReleaseData = new BuffReleaseData { Type = BuffReleaseType.Time, Time = 10 };
        companionBuffs.Add(timed, root: run.State); companionBuffs.UpdateState(0);
        var beforeTime = Time.time; yield return new WaitForSeconds(.3f);
        Check(Mathf.Abs(companionBuffs.Find(timed).ElapsedTime - (Time.time - beforeTime)) < .08f, "companion buff time advances once per combat frame");
        var teamSkill = Object.Instantiate(enchant); teamSkill.id = "Scoped coordinate team test"; teamSkill.aimMode = SkillTargetingMode.Coordinate;
        teamSkill.indicators = new() { new IndicatorData { type = IndicatorType.Circle, radius = 5000 } }; teamSkill.mpCost = 0;
        teamSkill.hits = new() { new HitData { hitId = 0, hitApplyBuff = new() { marker }, hitFxType = HitFxType.None } };
        teamSkill.allegiance = SkillAllegiance.Offensive; Select(teamSkill); yield return Cast(Vector2.zero);
        Check(combat.Enemies.All(enemy => enemy.Buffs.Has(marker)) && !run.State.Buffs.Has(marker) && !combat.CompanionBuffs(companion).Has(marker), "coordinate offense cannot affect allies even when its area covers everyone");
        foreach (var enemy in combat.Enemies) { enemy.Buffs.Remove(marker); enemy.Buffs.UpdateState(0); }
        teamSkill.allegiance = SkillAllegiance.Support; Select(teamSkill); yield return Cast(Vector2.zero);
        Check(run.State.Buffs.Has(marker) && combat.CompanionBuffs(companion).Has(marker) && combat.Enemies.All(enemy => !enemy.Buffs.Has(marker)), "coordinate support cannot affect enemies even when its area covers everyone");
        var selfBounds = SkillActorPainting.VisibleBounds(Object.FindFirstObjectByType<PlayerView>().Painting, scene.LogicalArea);
        teamSkill.indicators = new() { new IndicatorData { type = IndicatorType.Line, startPos = Vector2.down * 1200, endPos = Vector2.up * 1200, radius = 100 } };
        var edgeAim = combat.BuildSkillAim(teamSkill, new Vector2(selfBounds.xMax + 40, selfBounds.center.y));
        Check(edgeAim.Affected.Any(actor => actor.Kind == SkillActorTargets.Self), "support line width hits an ally when its centerline is outside the body");
        var outsideAim = combat.BuildSkillAim(teamSkill, new Vector2(selfBounds.xMax + 60, selfBounds.center.y));
        Check(outsideAim.Affected.All(actor => actor.Kind != SkillActorTargets.Self), "support line does not hit beyond its displayed width");
        var finite = Object.Instantiate(slash);
        var dir = new Vector2(Mathf.Cos(33 * Mathf.Deg2Rad), Mathf.Sin(33 * Mathf.Deg2Rad));
        finite.indicators = new() { new IndicatorData { type = IndicatorType.Line, startPos = -dir * 90, endPos = dir * 90, radius = 24 } };
        var finiteA = combat.BuildSkillAim(finite, a); var finiteB = combat.BuildSkillAim(finite, a + new Vector2(45, 70));
        Check(Mathf.Abs((finiteA.Segment.End - finiteA.Segment.Start).magnitude - 180) < .01f && Vector2.Distance(finiteB.Segment.Start - finiteA.Segment.Start, new Vector2(45, 70)) < .01f, "finite authored attacks translate on both axes without resizing or rotating");
        var echoItem = ScriptableObject.CreateInstance<EquipmentData>(); echoItem.displayName = "Scoped spell echo"; echoItem.scope = RelicScope.Shared;
        echoItem.abilities.Add(new EquipmentAbility { trigger = new EquipmentTrigger { triggerType = TriggerType.OnSpellCast, triggerCount = 1, chancePercent = 100 }, target = TargetType.Enemy, effects = new() { new EquipmentEffect { effectType = EffectType.EchoSpell, effectMagnitude = .5f, effectTime = .1f } } });
        run.State.TryEquip(echoItem); Select(bolt); hp0 = combat.Enemies[0].CurrentHp;
        yield return Cast(a); yield return new WaitForSeconds(.25f);
        Check(hp0 - combat.Enemies[0].CurrentHp >= bolt.hits[0].damage.amount * 1.49f, "circular coordinate spells retain the shared spell-echo effect at the chosen origin");
        run.State.TryRemoveEquipment(echoItem);
        Select(enchant); mp = combat.Player.CurrentMp; var empty = new Vector2(scene.LogicalArea.rect.xMin + 20, scene.LogicalArea.rect.yMax - 20);
        yield return Cast(empty);
        Check(run.State.RuntimeFor(enchant).Cooldown == 0 && Mathf.Abs(combat.Player.CurrentMp - mp) < .2f, "actor cast with no eligible target spends no MP or cooldown");
        Select(slash); combat.Player.TrySpendMp(combat.Player.CurrentMp); yield return Cast(a);
        Check(run.State.RuntimeFor(slash).Cooldown == 0, "insufficient MP does not consume cooldown");
        Select(slash); yield return Cast(a); casts = run.State.SpellCasts; mp = combat.Player.CurrentMp; yield return Cast(a);
        Check(run.State.SpellCasts == casts && Mathf.Abs(combat.Player.CurrentMp - mp) < .3f, "cooldown rejection does not cast or spend MP");
        Select(slash); Contact("Begin", -2, Screen(a)); input.GuardModifierForVerification = true; yield return null;
        Contact("End", -2, Screen(a), false); yield return null;
        Check(run.State.RuntimeFor(slash).Cooldown == 0 && input.SkillAim == null, "guard overrides and cancels an aimed skill");
        input.GuardModifierForVerification = false; yield return null;
        combat.Player.ResetAttackCooldown(); hp0 = combat.Enemies[0].CurrentHp;
        Contact("Begin", -1, Screen(a + Vector2.left * 170)); yield return null;
        Contact("Move", -1, Screen(a + Vector2.right * 170)); Contact("End", -1, Screen(a + Vector2.right * 170), false); yield return null;
        Check(combat.Enemies[0].CurrentHp < hp0, "ordinary left-button swipe still attacks");
        yield return new WaitForSeconds(combat.Player.CurrentCooldown + .1f);
        var anchor = a + Vector2.left * 170;
        Contact("Begin", 74, Screen(anchor));
        for (var i = 0; i < 3; i++)
        {
            Select(slash); Contact("Begin", -2, Screen(b)); yield return null;
            Contact("Move", 74, Screen(anchor)); Contact("End", -2, Screen(b), true); yield return null;
            Check(input.TryGetAttackPointer(out _), "sustained second contact survives aim lift/repress cycle " + (i + 1));
        }
        var elapsed = 0f; while (elapsed < combat.Player.CurrentChargeDuration + .1f) { Contact("Move", 74, Screen(anchor)); elapsed += Time.deltaTime; yield return null; }
        Check(input.ChargeProgress >= .99f, "held normal contact continues charging through independent skill contacts");
        hp0 = combat.Enemies[0].CurrentHp; Contact("Move", 74, Screen(a + Vector2.right * 170)); Contact("End", 74, Screen(a + Vector2.right * 170), false); yield return null;
        Check(hp0 - combat.Enemies[0].CurrentHp >= combat.Player.ChargeAttackDamage - .1f, "held charge releases its original charged attack");
        Check(combat.Content.spells.All(skill => skill.TryValidate(out _)), "all production skills have saved aim configuration");
        Select(enchant); var restricted = Object.Instantiate(enchant); restricted.actorTargets = SkillActorTargets.Self; Select(restricted);
        Check(!combat.BuildSkillAim(restricted, a).Valid && !combat.TryUseSkill(restricted, a), "actor-target eligibility rejects a faction excluded by authored data");
        Select(enchant); combat.Enemies[1].TakeDamage(combat.Enemies[1].CurrentHp);
        Check(!combat.BuildSkillAim(enchant, b).Valid && !combat.TryUseSkill(enchant, b), "dead actors cannot remain valid targets or receive a cast");
        yield return Capture("06-FinalHud");
    }
}
#endif
