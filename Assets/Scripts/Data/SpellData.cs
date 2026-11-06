using Sirenix.OdinInspector;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DungeonSlash
{
    public enum SwipeDirection { Left, Right, Up, Down }
    public static class SwipeDirectionUtility
    {
        public static string Label(SwipeDirection direction) => direction switch { SwipeDirection.Left => "←", SwipeDirection.Right => "→", SwipeDirection.Up => "↑", _ => "↓" };
    }
    public enum SpellElement { Fire, Ice, Lightning }
    public enum SkillTargetingMode { Coordinate, Actor }
    public enum SkillAllegiance { Offensive, Support }
    public enum SkillReadyPose { General, LeftToRight, TopToBottom, BottomToTop, Guard }
    public enum SkillCastPose { Attack, LeftToRight, TopToBottom, BottomToTop, Guard, Ready }
    [System.Flags] public enum SkillActorTargets { Self = 1, Companions = 2, Enemies = 4, All = Self | Companions | Enemies }

    [CreateAssetMenu(menuName = "Dungeon Slash/Skill")]
    public sealed class SpellData : LocalizedData
    {
        public string id;
        public string displayName;
        [TextArea(5, 12)] public string description;
        public Sprite icon;
        [Min(0)] public int tier;
        public SpellElement element;
        [Min(0)] public float mpCost = 8;
        [Min(.1f)] public float cooldownSeconds = 5;
        public List<CharacterKind> allowedCharacters = new();
        public SkillTargetingMode aimMode;
        public SkillAllegiance allegiance;
        [Tooltip("우클릭 조준 중 사용할 원화 자세. General은 직업의 기본 Ready를 사용하며 포인터 방향에 따라 바뀌지 않습니다.")]
        public SkillReadyPose readyPose;
        [Tooltip("스킬 확정 순간 사용할 원화 자세. Guard는 가드 원화만 사용하며 방어 판정을 부여하지 않습니다.")]
        public SkillCastPose castPose;
        [Sirenix.OdinInspector.ShowIf(nameof(IsActorTargeted))] public SkillActorTargets actorTargets = SkillActorTargets.Self;
        [Min(0), Tooltip("Indicators 목록의 다음 항목까지의 시간. 0이면 같은 프레임에 순서대로 처리합니다.")] public float hitInterval = .12f;
        [Tooltip("모두 함께 미리 보이고, 확정된 기준점에서 목록 순서대로 각각 1회 실행합니다. 같은 HitId를 여러 번 참조할 수 있습니다.")]
        [TableList(AlwaysExpanded = true, DrawScrollView = true, MinScrollViewHeight = 0, MaxScrollViewHeight = 200, ShowIndexLabels = true)] public List<IndicatorData> indicators = new();
        [TableList(AlwaysExpanded = true, DrawScrollView = true, MinScrollViewHeight = 0, MaxScrollViewHeight = 200, ShowIndexLabels = true)] public List<HitData> hits = new();

        public bool IsActorTargeted => aimMode == SkillTargetingMode.Actor;
        public bool HasWeaponDamage => hits.Any(hit => hit?.damage?.basis == DamageBasis.Weapon);
        public bool CanUse(CharacterKind character) => allowedCharacters.Count == 0 || allowedCharacters.Contains(character);
        public HitData Hit(int id) => hits.FirstOrDefault(hit => hit != null && hit.hitId == id);
        public Color Color => element switch { SpellElement.Fire => new(1f, .43f, .2f), SpellElement.Ice => new(.35f, .9f, 1f), _ => new(.9f, .8f, 1f) };

        public void ResolveReadyPose(out CombatVisualState state, out SwordSwingDirection direction)
        {
            state = readyPose == SkillReadyPose.Guard ? CombatVisualState.Guard : CombatVisualState.Ready;
            direction = readyPose switch
            {
                SkillReadyPose.LeftToRight => SwordSwingDirection.LeftToRight,
                SkillReadyPose.TopToBottom => SwordSwingDirection.TopToBottom,
                SkillReadyPose.BottomToTop => SwordSwingDirection.BottomToTop,
                _ => SwordSwingDirection.RightToLeft
            };
        }

        public void ResolveCastPose(SwordSwingDirection fallback, out CombatVisualState state, out SwordSwingDirection direction)
        {
            state = castPose == SkillCastPose.Guard ? CombatVisualState.Guard
                : castPose == SkillCastPose.Ready ? CombatVisualState.Ready : CombatVisualState.Attack;
            direction = castPose switch
            {
                SkillCastPose.LeftToRight => SwordSwingDirection.LeftToRight,
                SkillCastPose.TopToBottom => SwordSwingDirection.TopToBottom,
                SkillCastPose.BottomToTop => SwordSwingDirection.BottomToTop,
                SkillCastPose.Ready => SwordSwingDirection.RightToLeft,
                _ => fallback
            };
        }

        public bool TryValidate(out string error)
        {
            bool Finite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
            bool Point(Vector2 value) => Finite(value.x) && Finite(value.y);
            if (!System.Enum.IsDefined(typeof(SkillReadyPose), readyPose) || !System.Enum.IsDefined(typeof(SkillCastPose), castPose))
            { error = "Ready/Cast 원화 자세가 유효하지 않습니다."; return false; }
            if (indicators == null || hits == null || (!IsActorTargeted && indicators.Count == 0) || hits.Count == 0) { error = "Indicators와 Hits에 한 항목 이상 필요합니다."; return false; }
            if (IsActorTargeted && indicators.Count == 0 && hits.Count != 1) { error = "범위 없는 대상 지정은 HitData 한 개가 필요합니다."; return false; }
            if (!Finite(hitInterval) || hitInterval < 0) { error = "Hit Interval은 0 이상이어야 합니다."; return false; }
            if (IsActorTargeted && actorTargets == 0) { error = "선택 가능한 대상이 없습니다."; return false; }
            var ids = new HashSet<int>();
            foreach (var hit in hits)
                if (hit == null || !ids.Add(hit.hitId) || hit.damage == null || !Finite(hit.damage.amount) || hit.damage.amount < 0 || !System.Enum.IsDefined(typeof(DamageBasis), hit.damage.basis) || hit.hitApplyBuff == null || hit.hitApplyBuff.Any(buff => buff == null) || !System.Enum.IsDefined(typeof(HitFxType), hit.hitFxType))
                { error = "HitId는 고유해야 하며 대미지·HitFx·버프 참조가 유효해야 합니다."; return false; }
            for (var i = 0; i < indicators.Count; i++)
            {
                var area = indicators[i];
                if (area == null || !ids.Contains(area.hitId) || !Finite(area.radius) || area.radius < 0 || !System.Enum.IsDefined(typeof(IndicatorType), area.type)
                    || (area.IsLine ? !Point(area.startPos) || !Point(area.endPos) : !Point(area.offset)))
                { error = $"Indicator {i + 1}: 범위 값 또는 HitId 참조가 유효하지 않습니다."; return false; }
            }
            error = null; return true;
        }
    }
}
