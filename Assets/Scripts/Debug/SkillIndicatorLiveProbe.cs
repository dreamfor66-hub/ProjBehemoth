#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using DungeonSlash;
using UnityEngine;
using Object = UnityEngine.Object;

public sealed partial class SkillAimLiveProbe
{
    IEnumerator SequenceMatrix(Vector2 a, Vector2 b)
    {
        var origin = (a + b) * .5f;
        BuffData Marker(string name)
        {
            var value = ScriptableObject.CreateInstance<BuffData>(); value.name = value.displayName = name;
            value.ReleaseData = new BuffReleaseData { Type = BuffReleaseType.Time, Time = 30 };
            value.DuplicationData = new BuffDuplicationData { Type = BuffDuplicationType.StackCount, MaxStackCount = 10 };
            return value;
        }
        var markerA = Marker("Scoped indicator A"); var markerB = Marker("Scoped indicator B");
        var skill = ScriptableObject.CreateInstance<SpellData>(); skill.name = skill.displayName = "5개 경로 검증";
        skill.id = "Scoped_FiveIndicatorSequence"; skill.mpCost = 2; skill.hitInterval = .3f;
        IndicatorData Line(Vector2 start, Vector2 end, int id) => new() { type = IndicatorType.Line, startPos = start, endPos = end, radius = 24, hitId = id };
        skill.indicators = new()
        {
            Line(a - origin + Vector2.down * 170, a - origin + Vector2.up * 170, 51),
            Line(b - origin + Vector2.down * 170, b - origin + Vector2.up * 170, 7),
            Line(a - origin + Vector2.left * 150, b - origin + Vector2.right * 150, 31),
            Line(a - origin + new Vector2(-160, -90), a - origin + new Vector2(160, 90), 51),
            Line(b - origin + new Vector2(-160, 90), b - origin + new Vector2(160, -90), 7)
        };
        skill.hits = new()
        {
            new HitData { hitId = 31, damage = new HitDamage { amount = 7 } },
            new HitData { hitId = 7, damage = new HitDamage { amount = 5 }, hitApplyBuff = new() { markerB } },
            new HitData { hitId = 51, damage = new HitDamage { amount = 3 }, hitApplyBuff = new() { markerA } }
        };
        Select(skill);
        var h0 = combat.Enemies[0].CurrentHp; var h1 = combat.Enemies[1].CurrentHp;
        var mp = combat.Player.CurrentMp; var casts = run.State.SpellCasts;
        Contact("Begin", -2, Screen(origin)); yield return null; yield return null;
        var aim = input.SkillAim;
        Check(aim?.Indicators.Length == 5 && aim.Indicators.Select(area => area.Segment.Start).Distinct().Count() == 5, "five distinct authored lines preview together before release");
        Check(combat.Enemies[0].CurrentHp == h0 && combat.Enemies[1].CurrentHp == h1, "showing five indicators does not hit before release");
        yield return Capture("00-FiveIndicators");
        Contact("End", -2, Screen(origin), false); yield return null;
        Check(Mathf.Abs(h0 - combat.Enemies[0].CurrentHp - 3) < .05f && combat.Enemies[1].CurrentHp == h1, "step 1 hits only its own line using HitId 51 rather than hit-list index");
        Check(combat.Enemies[0].Buffs.Has(markerA) && !combat.Enemies[1].Buffs.Has(markerA) && !combat.Enemies[0].Buffs.Has(markerB), "step 1 applies only its referenced buff to the struck recipient");
        combat.InputPaused = true; yield return new WaitForSecondsRealtime(.4f);
        Check(combat.Enemies[1].CurrentHp == h1, "paused indicator sequence cannot advance");
        // Later geometry must be the release snapshot, even if the authored data changes.
        skill.indicators[1].startPos += Vector2.right * 2000; skill.indicators[1].endPos += Vector2.right * 2000;
        input.CancelAll(); combat.InputPaused = false;
        var expected = new[] { new Vector2(3, 5), new Vector2(10, 12), new Vector2(13, 12), new Vector2(13, 17) };
        for (var i = 0; i < expected.Length; i++)
        {
            var deadline = Time.realtimeSinceStartup + 3;
            while (Time.realtimeSinceStartup < deadline && (h0 - combat.Enemies[0].CurrentHp < expected[i].x - .01f || h1 - combat.Enemies[1].CurrentHp < expected[i].y - .01f)) yield return null;
            Check(Mathf.Abs(h0 - combat.Enemies[0].CurrentHp - expected[i].x) < .05f && Mathf.Abs(h1 - combat.Enemies[1].CurrentHp - expected[i].y) < .05f,
                $"step {i + 2} resolves its own fixed line in authored list order");
        }
        Check(run.State.SpellCasts == casts + 1 && combat.Player.CurrentMp < mp - skill.mpCost + 2, "five-path sequence pays MP and starts cooldown only once");
        Check(combat.Enemies[0].Buffs.Find(markerA)?.StackCount == 2 && combat.Enemies[1].Buffs.Find(markerB)?.StackCount == 2,
            "reused HitIds apply once per matching indicator without duplicating body-part hits");
        foreach (var enemy in combat.Enemies) { enemy.Buffs.Remove(markerA); enemy.Buffs.Remove(markerB); enemy.Buffs.UpdateState(0); }

        var offset = new IndicatorData { type = IndicatorType.Circle, offset = new Vector2(90, 60), radius = 20 }.Resolve(origin);
        Check(offset.Center == origin + new Vector2(90, 60) && offset.Intersects(new CircleHitShape(offset.Center + Vector2.right * 19, 0)) && !offset.Intersects(new CircleHitShape(origin, 0)), "circle offset and radius define both visible and colliding area");
        var width = Line(Vector2.down * 100, Vector2.up * 100, 0); width.radius = 40;
        Check(width.Resolve(Vector2.zero).Intersects(new CircleHitShape(new Vector2(20, 0), 0)) && !width.Resolve(Vector2.zero).Intersects(new CircleHitShape(new Vector2(21, 0), 0)), "line Radius is full thickness, not a second half-width");
        var context = new EquipmentTriggerContext(default, TriggerAttackType.None, TriggerAttackWay.None, false, false, spell: skill);
        Check(Mathf.Abs(new HitDamage { basis = DamageBasis.Weapon, amount = .5f }.Evaluate(combat.Player, skill.element, context) - combat.Player.NormalAttackDamage * .5f) < .05f, "one damage payload supports weapon scaling without separate SpellData damage fields");
        var fx = HitFxTable.Instance;
        Check(fx != null && fx.TryValidate(out _) && ReferenceEquals(fx.Get(HitFxType.Heavy), fx.Get(HitFxType.Heavy)), "all hits selecting one HitFx type use the same shared table entry");
        var fxCopy = Object.Instantiate(fx); fxCopy.entries.Add(fxCopy.entries[0]);
        Check(!fxCopy.TryValidate(out _), "duplicate HitFx types fail table validation"); Destroy(fxCopy);

        skill.indicators[0].hitId = 404; Select(skill); mp = combat.Player.CurrentMp;
        Check(!skill.TryValidate(out _) && !combat.TryUseSkill(skill, origin) && combat.Player.CurrentMp == mp && run.State.RuntimeFor(skill).Cooldown == 0, "missing HitId is rejected before MP or cooldown payment");
        skill.indicators[0].hitId = 51; skill.hits.Add(skill.hits[0]);
        Check(!skill.TryValidate(out _) && !combat.TryUseSkill(skill, origin), "duplicate HitData IDs cannot silently resolve to a different hit");
        skill.hits.RemoveAt(skill.hits.Count - 1);
        var example = DesignerAssetPaths.Load<SpellData>("Assets/Data/Examples/Spells/Data_Spell_난무_5개경로예제.asset");
        Check(example != null && example.TryValidate(out _) && example.indicators.Count == 5 && !combat.Content.spells.Contains(example), "saved five-path example is editable without changing the production reward pool");

        var slow = combat.Content.spells.First(spell => spell.id == "FrostRing").hits[0].hitApplyBuff.Single();
        combat.Enemies[0].Buffs.Add(slow, root: run.State); combat.Enemies[0].Buffs.UpdateState(0);
        Check(Mathf.Abs(combat.Enemies[0].Buffs.Rule(AbilityRule.ActionSpeedBonus, default) + .35f) < .001f && Mathf.Abs(combat.Enemies[0].SlowRemaining - 3) < .1f,
            "slow duration and action-speed amount are authored in BuffData");
        combat.Enemies[0].Buffs.Remove(slow); combat.Enemies[0].Buffs.UpdateState(0);
        var burn = CombatStatusCatalog.Instance.burn;
        var burnSkill = ScriptableObject.CreateInstance<SpellData>(); burnSkill.name = burnSkill.displayName = "HitApplyBuff 검증";
        burnSkill.indicators.Add(new IndicatorData { type = IndicatorType.Circle, radius = 30 });
        burnSkill.hits.Add(new HitData { hitId = 0, hitApplyBuff = new() { burn }, hitFxType = HitFxType.None });
        Select(burnSkill); yield return Cast(a);
        Check(combat.Enemies[0].Buffs.Has(burn) && !combat.Enemies[1].Buffs.Has(burn), "HitApplyBuff can apply a saved burn buff only to the hurt target");
        h0 = combat.Enemies[0].CurrentHp; yield return new WaitForSeconds(1.1f);
        Check(combat.Enemies[0].CurrentHp < h0, "burn periodic damage is executed by the buff system");
        combat.Enemies[0].Buffs.Remove(burn); combat.Enemies[0].Buffs.UpdateState(0);
        Destroy(skill); Destroy(burnSkill); Destroy(markerA); Destroy(markerB);
    }
}
#endif
