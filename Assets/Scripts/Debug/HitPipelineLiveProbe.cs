#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DungeonSlash;
using UnityEngine;
using Object = UnityEngine.Object;

public sealed partial class SkillAimLiveProbe
{
    IEnumerator HitPipelineMatrix(Vector2 a, Vector2 b)
    {
        var state = run.State; var enemy = combat.Enemies[0]; var other = combat.Enemies[1];
        var events = new List<(HitData Hit, EquipmentTriggerContext Context)>();
        void Record(HitData hit, EquipmentTriggerContext context) => events.Add((hit, context));
        state.HitResolved += Record;
        try
        {
            var marker = ScriptableObject.CreateInstance<BuffData>(); marker.name = marker.displayName = "Hit pipeline marker";
            marker.ReleaseData = new BuffReleaseData { Type = BuffReleaseType.Time, Time = 30 };
            var direct = new HitData { damage = new HitDamage { amount = 4 }, hitApplyBuff = new() { marker }, hitFxType = HitFxType.None };
            var hp = enemy.CurrentHp;
            var result = HitPipeline.Attack(new HitRequest(direct, enemy.Buffs, 4, HitResolution.Raw, state, state.Buffs));
            Check(Mathf.Abs(hp - enemy.CurrentHp - 4) < .001f && result.Damage == 4 && events.Last().Hit == direct, "target-only Attack requires HitData and resolves without any Indicator");
            Check(enemy.Buffs.Has(marker) && !other.Buffs.Has(marker), "direct-target HitData applies its buff only to the recipient");
            var instance = enemy.Buffs.Find(marker);
            Check(instance.Owner == enemy.Buffs && instance.RootActor == state.Buffs && instance.Root == state, "buff Owner is the enemy; RootActor is the applying player; scaling Run is retained");
            Check(state.BuffsRootedAt(state.Buffs, marker).Contains(instance) && !state.Buffs.Active.Contains(instance), "root lookup finds a player's buff on an enemy without treating it as player-owned");
            enemy.Buffs.Remove(marker); enemy.Buffs.UpdateState(0);
            var rejected = false;
            try { HitPipeline.Attack(new HitRequest(null, enemy.Buffs, 1, HitResolution.Raw, state)); }
            catch (ArgumentNullException) { rejected = true; }
            Check(rejected, "Attack refuses a missing HitData instead of silently using a second damage route");

            var utility = Object.Instantiate(combat.Content.spells.First(skill => skill.id == "EnchantLightning"));
            utility.name = utility.displayName = "No-area recipient skill"; utility.id = "ScopedNoAreaSkill"; utility.indicators.Clear();
            Select(utility); yield return Cast(a);
            var enchant = utility.hits[0].hitApplyBuff[0];
            Check(utility.TryValidate(out _) && enemy.Buffs.Has(enchant), "actor spell with one HitData and no Indicators casts on its selected recipient");
            enemy.Buffs.Remove(enchant); enemy.Buffs.UpdateState(0);
            utility.hits.Add(new HitData { hitId = 999 });
            Check(!utility.TryValidate(out _), "a recipient-only spell cannot ambiguously choose between multiple unreferenced hits");
            Object.Destroy(utility);

            // Provenance survives child application and two different appliers.
            var child = ScriptableObject.CreateInstance<BuffData>(); child.name = child.displayName = "Hit pipeline child";
            child.ReleaseData = new BuffReleaseData { Type = BuffReleaseType.Time, Time = 30 };
            var parent = ScriptableObject.CreateInstance<BuffData>(); parent.name = parent.displayName = "Hit pipeline parent";
            parent.ReleaseData = new BuffReleaseData { Type = BuffReleaseType.Time, Time = 30 };
            parent.Units.Add(new EquipmentAbility { trigger = new EquipmentTrigger { triggerType = TriggerType.OnBuffStart, triggerCount = 1, chancePercent = 100 },
                target = TargetType.Owner, effects = new() { new EquipmentEffect { effectType = EffectType.AddBuff, buff = child, effectMagnitude = 1, effectCount = 1 } } });
            enemy.Buffs.Add(parent, root: state, rootActor: state.Buffs); enemy.Buffs.Tick(0); enemy.Buffs.Tick(0);
            Check(enemy.Buffs.Find(child)?.RootActor == state.Buffs && enemy.Buffs.Find(child)?.Owner == enemy.Buffs, "a child buff inherits the original root rather than its enemy owner");
            enemy.Buffs.Add(marker, root: state, rootActor: state.Buffs); enemy.Buffs.Add(marker, root: state, rootActor: other.Buffs); enemy.Buffs.Tick(0);
            Check(enemy.Buffs.FromRoot(state.Buffs, marker).Count() == 1 && enemy.Buffs.FromRoot(other.Buffs, marker).Count() == 1, "same buff from different roots retains separate attribution");
            foreach (var data in new[] { marker, parent, child }) { enemy.Buffs.Remove(data); enemy.Buffs.UpdateState(0); }

            var burn = CombatStatusCatalog.Instance.burn;
            var before = state.Player.CurrentHp;
            enemy.Buffs.Add(burn, root: state, context: new EquipmentTriggerContext(default, TriggerAttackType.None, TriggerAttackWay.None, false, false,
                actor: state.Buffs, recipient: enemy.Buffs), rootActor: state.Buffs); enemy.Buffs.Tick(0);
            events.Clear(); hp = enemy.CurrentHp; enemy.Buffs.Tick(1.01f);
            var tick = events.FirstOrDefault(item => item.Context.Buff?.Data == burn);
            Check(enemy.CurrentHp < hp && tick.Hit != null && tick.Context.Recipient == enemy.Buffs && tick.Context.RootActor == state.Buffs, "burn tick uses HitData Attack with enemy recipient and original player root");
            Check(tick.Context.Buff?.Owner == enemy.Buffs && new AbilityCondition { kind = AbilityConditionKind.BuffRootIsOwner }.Matches(state, tick.Context), "root-attributed damage context can select the originating buff for future rules");
            Check(Mathf.Approximately(before, state.Player.CurrentHp), "provenance support does not install healing or other new gameplay effects");
            enemy.Buffs.Remove(burn); enemy.Buffs.UpdateState(0);

            var payload = new HitData { damage = new HitDamage { basis = DamageBasis.Formula, amount = 2, scale = EffectScale.NormalWeapon, scaleRatio = .25f, count = 2 } };
            var effect = new EquipmentEffect { effectType = EffectType.Damage, hit = payload };
            Check(Mathf.Abs(state.EffectValue(effect, default) - (2 + state.Player.NormalAttackDamage * .25f) * 2) < .001f, "effect damage formula comes from its HitData including scale and count");
            events.Clear(); hp = enemy.CurrentHp;
            state.ExecuteActivation(new EquipmentActivation(null, new EquipmentAbility { target = TargetType.Enemy }, effect,
                new EquipmentTriggerContext(default, TriggerAttackType.None, TriggerAttackWay.None, false, false, enemy), "scoped-hit"), false);
            Resolve();
            Check(events.Any(item => item.Hit == payload) && enemy.CurrentHp < hp, "equipment target-only damage reaches the common HitData pipeline");

            events.Clear(); state.Player.ResetAttackCooldown();
            combat.ExecuteAttack(new AttackSegment(a + Vector2.left * 110, a + Vector2.right * 110, 24), false); yield return null;
            Check(events.Any(item => item.Hit == state.Player.Data.normalHit), "ordinary weapon attack uses the character's normal HitData");
            events.Clear(); state.Player.ResetAttackCooldown();
            combat.ExecuteAttack(new AttackSegment(a + Vector2.left * 110, a + Vector2.right * 110, 24), true); yield return null;
            Check(events.Any(item => item.Hit == state.Player.Data.chargeHit), "charged weapon attack uses the character's charge HitData");
            events.Clear();
            var active = (System.Collections.IList)typeof(CombatController).GetField("activeMonsters", Private).GetValue(combat);
            var attack = enemy.Data.attacks.First();
            typeof(CombatController).GetMethod("ApplyMonsterAttack", Private).Invoke(combat, new object[] { active[0], attack }); yield return null;
            Check(events.Any(item => item.Hit == attack.hit && item.Context.RootActor == enemy.Buffs), "monster attacks carry their own HitData and monster root");
            var playerHp = state.Player.CurrentHp;
            var incoming = new HitData { damage = new HitDamage { amount = 2, guardAmount = 3 }, hitFxType = HitFxType.None };
            state.Player.TrySetGuard(true);
            var guarded = HitPipeline.Attack(new HitRequest(incoming, state.Buffs, 2, HitResolution.Incoming, state, enemy.Buffs));
            state.Player.TrySetGuard(false);
            Check(guarded.Player.WasGuarded && Mathf.Approximately(playerHp, state.Player.CurrentHp), "shared incoming Attack preserves guard absorption and separate guard amount");
            foreach (var data in new[] { marker, parent, child }) Object.Destroy(data);
        }
        finally { state.HitResolved -= Record; }
    }
}
#endif
