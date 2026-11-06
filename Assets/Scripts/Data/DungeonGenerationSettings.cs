using UnityEngine;
using UnityEngine.Serialization;

namespace DungeonSlash
{
    [CreateAssetMenu(menuName = "Dungeon Slash/Dungeon Generation Settings")]
    public sealed class DungeonGenerationSettings : ScriptableObject
    {
        public ExplorationSettings exploration;
        [Min(5)] public int minRooms = 20;
        [Min(5)] public int maxRooms = 26;
        [Tooltip("Act1/2/3 base room ranges. Empty uses minRooms/maxRooms; optional annexes are additional.")]
        public Vector2Int[] actRoomRanges = System.Array.Empty<Vector2Int>();
        [Tooltip("Act1/2/3 elite counts. Missing entries use eliteRoomCount.")]
        public int[] actEliteCounts = { 1, 2, 2 };
        public Vector2Int RoomRange(int act) => actRoomRanges != null && act > 0 && act <= actRoomRanges.Length
            ? actRoomRanges[act - 1] : new Vector2Int(minRooms, maxRooms);
        public int EliteCount(int act) => actEliteCounts != null && act > 0 && act <= actEliteCounts.Length
            ? Mathf.Max(0, actEliteCounts[act - 1]) : eliteRoomCount;
        [Min(1)] public int minimumBossDistance = 7;
        [FormerlySerializedAs("minimumMajorRewardDistance")] [Min(1)] public int minimumChestDistance = 4;
        [Min(1)] public int minimumRewardRooms = 2;
        [Min(1)] public int minimumFountainRooms = 1;
        [Min(1)] public int minimumShopRooms = 1;
        [Min(1)] public int minimumGoddessRooms = 1;
        [Min(0)] public int eliteRoomCount = 1;
        [FormerlySerializedAs("majorRewardRoomCount")] [Min(1)] public int chestRoomCount = 1;
        [Range(0, 1)] public float relicChestChance = .1f;
        [Range(0, 1)] public float mimicChestChance = .05f;
        public float ChestRelicChance => Mathf.Clamp01(relicChestChance + Mathf.Min(mimicChestChance, 1 - relicChestChance));
        [Range(0f, 1f)] public float loopChance = .18f;
        [Range(0f, 1f)] public float combatRoomRatioMin = .35f;
        [Range(0f, 1f)] public float combatRoomRatioMax = .55f;
        [Min(1)] public int maxGenerationAttempts = 60;
        [Range(0, 8)] public int eventRoomCount = 2;
        [Min(2), Tooltip("Minimum traversable room-to-room steps between repeated shops, goddess shrines, or fountains (including poisoned fountains).")]
        public int minimumRepeatedFacilityDistance = 4;
        [Header("Act one pacing")]
        [Min(0), Tooltip("Opening corridor of guaranteed normal combats, before the first branching decision.")]
        public int firstActOpeningCombats = 3;
        [Min(1)] public int firstActServiceDistance = 4;
        [Min(1)] public int firstActCampDistance = 7;
        [Range(2, 4)] public int firstActMaximumExits = 3;
        [Min(0)] public int firstActMaximumJunctions = 3;
        [Range(0, 1)] public float firstActLoopChance = .06f;
    }
}
