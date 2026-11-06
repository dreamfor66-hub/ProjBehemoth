using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace DungeonSlash.Tests
{
    public sealed class CombatDifficultyTests
    {
        GameContent Content => DesignerAssetPaths.Load<GameContent>("Assets/Data/GameContent.asset");
        RunState Warrior()
        {
            var run = new RunState(Content.characters.First(character => character.character == CharacterKind.Warrior), Content.progressionSettings);
            run.BeginCombat(); return run;
        }
        DamageResult Hit(PlayerCombatRuntime player, float hp, float cost) => new DamageResolver().ApplyToPlayer(player, new DamageRequest(DamageType.MonsterAttack, hp, cost, true));
        [Test] public void WarriorHasNoAutomaticGuardRelic_AndOnlyRecoversWhenGuardIsReleased()
        {
            var run = Warrior(); var player = run.Player;
            Assert.That(player.Data.startingRelic, Is.Null);
            Assert.That(run.Rule(AbilityRule.GuardRecoveryPerSecond), Is.Zero);
            player.TrySetGuard(true); Hit(player, 10, 10); var before = player.ShieldCurrent;
            player.Tick(2); Assert.That(player.ShieldCurrent, Is.EqualTo(before).Within(.001));
            player.TrySetGuard(false); player.Tick(2);
            Assert.That(player.ShieldCurrent, Is.EqualTo(before + player.Data.normalShieldRegen * 2).Within(.001));
        }
        [TestCase(35, 24, 0)] [TestCase(12, 24, 15)] [TestCase(1, 24, 28.75f)] [TestCase(24, 24, 0)] [TestCase(1, 0, 0)]
        public void GuardBreakOnlyPassesTheUnabsorbedFractionToHealth(float capacity, float cost, float expected)
        {
            var data = ScriptableObject.CreateInstance<PlayerCombatData>(); data.shieldMax = capacity;
            try
            {
                var player = new PlayerCombatRuntime(data); player.TrySetGuard(true);
                var hit = Hit(player, 30, cost);
                Assert.That(hit.HpDamage, Is.EqualTo(expected).Within(.001));
                Assert.That(hit.ShieldDamage, Is.EqualTo(Mathf.Min(capacity, cost)).Within(.001));
                Assert.That(player.ShieldState == ShieldState.Broken, Is.EqualTo(capacity <= cost));
            }
            finally { Object.DestroyImmediate(data); }
        }
        [Test] public void ActualGuardPerksBuyAnotherHit_AndFasterRecoveryFromBreak()
        {
            var baseRun = Warrior(); var capacity = Warrior(); var efficiency = Warrior(); var recovery = Warrior();
            var perks = new PerkSystem(Content.perks);
            perks.Apply(capacity, Content.perks.First(perk => perk.displayName == "견고한 방패"), false);
            perks.Apply(efficiency, Content.perks.First(perk => perk.displayName == "방어 효율"), false);
            perks.Apply(recovery, Content.perks.First(perk => perk.displayName == "방패 회복"), false);
            foreach (var run in new[] { baseRun, capacity, efficiency, recovery }) { run.Player.TrySetGuard(true); Hit(run.Player, 30, 24); }
            var baseDamage = Hit(baseRun.Player, 30, 24).HpDamage;
            Assert.That(baseDamage, Is.GreaterThan(0));
            Assert.That(Hit(capacity.Player, 30, 24).HpDamage, Is.Zero);
            Assert.That(capacity.Player.ShieldState, Is.Not.EqualTo(ShieldState.Broken));
            Assert.That(Hit(efficiency.Player, 30, 24).HpDamage, Is.LessThan(baseDamage));
            Hit(recovery.Player, 30, 24); baseRun.Player.TrySetGuard(false); recovery.Player.TrySetGuard(false);
            baseRun.Player.Tick(4); recovery.Player.Tick(4);
            Assert.That(recovery.Player.ShieldCurrent, Is.GreaterThan(baseRun.Player.ShieldCurrent));
        }
    }
}
