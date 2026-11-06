using System.Collections.Generic;
using UnityEngine;
namespace DungeonSlash
{
    [CreateAssetMenu(menuName = "Dungeon Slash/Game Content")]
    public sealed class GameContent : ScriptableObject
    {
        public int schemaVersion;
        public int gameplayRevision, artRevision, narrativeRevision;
        public int spellbookPoolRevision;
        public int skillRevision;
        public int growthPacingRevision;
        public RunBalanceSettings progressionSettings;
        public int fatigueRevision;
        public FatigueSettings fatigue;
        public GameVariables variables;
        public List<PlayerCombatData> characters = new();
        [Tooltip("현재 플레이 가능한 명단. 비어 있으면 전체 캐릭터 목록을 사용합니다. 원본 캐릭터 데이터는 유지됩니다.")]
        public List<PlayerCombatData> playableCharacters = new();
        public bool IsPlayable(PlayerCombatData character) => character != null && characters.Contains(character)
            && (playableCharacters == null || playableCharacters.Count == 0 || playableCharacters.Contains(character));
        public List<EquipmentData> equipment = new();
        public List<PerkData> perks = new();
        public List<SpellData> spells = new();
        public List<StageSetData> stages = new();
        public List<RandomEventData> events = new();
    }
}
