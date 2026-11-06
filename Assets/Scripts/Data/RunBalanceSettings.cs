using UnityEngine;
namespace DungeonSlash
{
    [CreateAssetMenu(menuName = "Dungeon Slash/Run Balance Settings")]
    public sealed class RunBalanceSettings : ScriptableObject
    {
        [Min(1)] public int startingGold = 25;
        [Min(1)] public int initialExperienceRequirement = 45;
        [Min(1)] public int experienceRequirementGrowth = 25;
        public System.Collections.Generic.List<int> experienceRequirements = new();
        [Range(0, 1)] public float combatPerkDropChance;
        [Range(0, 1)] public float combatRelicDropChance;
        public float[] actCombatRelicDropChances;
        public float RelicDropChance(int act) => actCombatRelicDropChances != null && act > 0 && act <= actCombatRelicDropChances.Length
            ? Mathf.Clamp01(actCombatRelicDropChances[act - 1]) : combatRelicDropChance;
        [Min(0)] public int goddessExperience = 35;
        [Min(0)] public int goddessPerkChoices = 1;
        [Min(1f)] public float fountainHeal = 35f;
        [Min(1f)] public float toxicFountainHeal = 24f;
        [Min(1f)] public float poisonTravelDamage = 6f;
        [Range(0f, 1f)] public float poisonActionSlow = .15f;
        [Min(1)] public int rewardGold = 24;
        [Min(1)] public int eliteGoldBonus = 20;
        public int RequirementForLevel(int level) => level > 0 && level <= experienceRequirements.Count
            ? Mathf.Max(1, experienceRequirements[level - 1])
            : experienceRequirements.Count > 0
                ? Mathf.Max(1, experienceRequirements[experienceRequirements.Count - 1] + (level - experienceRequirements.Count) * experienceRequirementGrowth)
                : Mathf.Max(1, initialExperienceRequirement + (level - 1) * experienceRequirementGrowth);
    }
}
