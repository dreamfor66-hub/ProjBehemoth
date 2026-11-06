using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace DungeonSlash.Tests
{
    public sealed class GrowthPacingTests
    {
        GameContent Content => DesignerAssetPaths.Load<GameContent>("Assets/Data/GameContent.asset");
        [Test]
        public void InstalledProgression_PreservesIncreasingRequirements_SeparatesShrineAndLoot()
        {
            var settings = Content.progressionSettings;
            Assert.That(settings, Is.Not.Null);
            Assert.That(settings.combatPerkDropChance, Is.Zero);
            Assert.That(settings.goddessExperience, Is.Zero);
            Assert.That(settings.goddessPerkChoices, Is.EqualTo(1));
            foreach (var level in Enumerable.Range(1, 50))
                Assert.That(settings.RequirementForLevel(level + 1), Is.GreaterThan(settings.RequirementForLevel(level)));
        }
        [Test]
        public void GeneratedVolumeAndElites_AreAuthoredPerAct()
        {
            var settings = AssetDatabase.LoadAssetAtPath<DungeonGenerationSettings>("Assets/Data/Settings/Data_DungeonGenerationSettings_미궁_생성_규칙.asset");
            Assert.That(Enumerable.Range(1, 3).Select(settings.EliteCount), Is.EqualTo(new[] { 1, 2, 2 }));
            Assert.That(settings.RoomRange(1), Is.EqualTo(new Vector2Int(26, 30)));
            Assert.That(settings.RoomRange(2), Is.EqualTo(new Vector2Int(30, 34)));
            Assert.That(settings.RoomRange(3), Is.EqualTo(new Vector2Int(34, 38)));
        }
        [Test]
        public void NormalPools_ContainMixedPairsAndSameSpeciesPairsAndTriples()
        {
            foreach (var stage in Content.stages)
            {
                Assert.That(stage.hardCombats.Any(encounter => encounter.members.Count == 2 && encounter.members.Select(member => member.monster).Distinct().Count() == 2), Is.True);
                foreach (var count in new[] { 2, 3 })
                    Assert.That(stage.hardCombats.Any(encounter => encounter.members.Count == count && encounter.members.Select(member => member.monster).Distinct().Count() == 1), Is.True);
                Assert.That(stage.hardCombats.Where(encounter => encounter.members.Count > 1).All(encounter => encounter.members.Select(member => member.actionDelay).Distinct().Count() == encounter.members.Count), Is.True);
            }
        }
        [Test]
        public void EligibleNormalEncounters_CannotCrossTwoLevelBoundariesFromAnyValidRemainder()
        {
            var settings = Content.progressionSettings;
            for (var level = 1; level <= 30; level++)
            foreach (var stage in Content.stages)
            {
                var planner = new EncounterPlanner(Content, level * 31);
                for (var count = 0; count < 18; count++)
                {
                    var encounter = planner.Get(stage.act, RoomEncounterType.Combat, count, count, level);
                    var experience = encounter.members.Sum(member => member.monster.experienceReward);
                    Assert.That(experience, Is.LessThanOrEqualTo(settings.RequirementForLevel(level + 1)), encounter.name);
                }
            }
        }
    }
}
