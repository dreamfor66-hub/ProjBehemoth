using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DungeonSlash
{
    public enum HitFxType { None, Weak, Strong, Heavy, FireBurst, IceBurst, LightningBurst, PoisonBurst, ArcaneBurst, SupportBurst, ShieldImpact, MonsterStrike, MonsterHeavy }
    [Serializable]
    public sealed class HitEmphasisProfile
    {
        [Tooltip("적중 순간의 카메라 확대·기울기·히트슬로우를 함께 켭니다. 아래 세 요소는 각각 끌 수 있습니다.")]
        [LabelText("강조 사용"), PropertySpace(0, 6)] public bool enabled;
        [BoxGroup("카메라"), EnableIf(nameof(enabled)), LabelText("확대 사용")] public bool zoomEnabled = true;
        [BoxGroup("카메라"), EnableIf(nameof(enabled)), ShowIf(nameof(zoomEnabled)), LabelText("확대 배율")]
        [Min(1), Tooltip("전투 화면만 확대합니다. HUD는 영향을 받지 않습니다. 1 = 원래 크기.")]
        public float zoomMultiplier = 1.12f;
        [BoxGroup("카메라"), EnableIf(nameof(enabled)), LabelText("기울임 사용")] public bool rollEnabled = true;
        [BoxGroup("카메라"), EnableIf(nameof(enabled)), ShowIf(nameof(rollEnabled)), LabelText("기울임 (도)")]
        [Range(-12, 12), Tooltip("화면 기울기(도). 부호로 방향을 정합니다. 캐릭터 포즈 자체는 변형하지 않습니다.")]
        public float rollDegrees = -2;
        [BoxGroup("카메라 시간"), EnableIf(nameof(enabled)), LabelText("진입 (초)")]
        [Min(0), Tooltip("확대·기울기에 도달하는 실제 시간(초). 히트슬로우에 영향받지 않습니다.")]
        public float zoomInSeconds = .06f;
        [BoxGroup("카메라 시간"), EnableIf(nameof(enabled)), LabelText("유지 (초)")]
        [Min(0), Tooltip("확대·기울기를 유지하는 실제 시간(초).")]
        public float holdSeconds = .3f;
        [BoxGroup("카메라 시간"), EnableIf(nameof(enabled)), LabelText("복귀 (초)")]
        [Min(0), Tooltip("원래 화면으로 돌아오는 실제 시간(초).")]
        public float recoverySeconds = .24f;
        [BoxGroup("히트슬로우"), EnableIf(nameof(enabled)), LabelText("슬로우 사용")] public bool slowEnabled = true;
        [BoxGroup("히트슬로우"), EnableIf(nameof(enabled)), ShowIf(nameof(slowEnabled)), LabelText("전투 속도 (0~1)")]
        [Range(0, 1), Tooltip("전투 시뮬레이션 속도. 0 = 완전 정지, 1 = 원래 속도. UI와 카메라 복귀는 정상 진행합니다.")]
        public float slowScale = .08f;
        [BoxGroup("히트슬로우"), EnableIf(nameof(enabled)), ShowIf(nameof(slowEnabled)), LabelText("지속 (초)")]
        [Min(0), Tooltip("히트슬로우를 유지하는 실제 시간(초).")]
        public float slowSeconds = .34f;

        public bool TryValidate(out string error)
        {
            if (!Finite(zoomMultiplier) || zoomMultiplier < 1 || !Finite(rollDegrees) || Mathf.Abs(rollDegrees) > 12
                || !Nonnegative(zoomInSeconds) || !Nonnegative(holdSeconds) || !Nonnegative(recoverySeconds)
                || !Finite(slowScale) || slowScale < 0 || slowScale > 1 || !Nonnegative(slowSeconds))
            { error = "강조 연출: 확대 ≥ 1, 기울기 ±12도 이내, 속도 0–1, 시간은 유한한 0 이상이어야 합니다."; return false; }
            error = null; return true;
        }
        static bool Nonnegative(float value) => Finite(value) && value >= 0;
        static bool Finite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
    }
    [Serializable]
    public sealed class HitFxEntry
    {
        [HideLabel, TableColumnWidth(135, Resizable = false)] public HitFxType type;
        [HideInTables, TabGroup("설정", "카메라·슬로우"), InlineProperty, HideLabel, HideReferenceObjectPicker]
        [Tooltip("이 HitFx를 선택한 모든 공격이 공유하는 적중 강조 설정입니다.")]
        public HitEmphasisProfile emphasis = new();
        [HideInTables, TabGroup("설정", "충돌·베기"), LabelText("흔들림 강도"), Min(0)] public float impactShake;
        [HideInTables, TabGroup("설정", "충돌·베기"), LabelText("흔들림 시간 (초)"), Min(0)] public float impactDuration = .18f;
        [HideInTables, TabGroup("설정", "충돌·베기"), LabelText("플래시 강도"), Range(0, .15f)] public float flash;
        [HideInTables, TabGroup("설정", "충돌·베기"), LabelText("강한 베기")] public bool heavySlash;
        [HideInTables, TabGroup("설정", "충돌·베기"), LabelText("베기 너비 배율"), Min(1)] public float slashWidthMultiplier = 1;
        [HideInTables, TabGroup("설정", "원화"), LabelText("충돌 원화")]
        [Tooltip("완성된 충돌 순간 원화. 전체 구도를 한 번에 표시하며 변형하지 않습니다.")] public Sprite impactPainting;
        [HideInTables, TabGroup("설정", "원화"), LabelText("충돌 크기"), Min(1), Tooltip("원화의 긴 변 표시 크기. 가로세로 비율은 PNG에서 자동으로 계산합니다.")] public float paintingSize = 360;
        [HideInTables, TabGroup("설정", "원화"), LabelText("충돌 유지 (초)"), Min(.02f)] public float paintingLifetime = .32f;
        [HideInTables, TabGroup("설정", "원화"), LabelText("발사 원화")]
        [Tooltip("선택 사항: 시전자에게 한 번 표시할 별도 발사 순간 원화. 충돌 원화와 독립적입니다.")] public Sprite releasePainting;
        [HideInTables, TabGroup("설정", "원화"), LabelText("발사 크기"), Min(1)] public float releaseSize = 150;
        [HideInTables, TabGroup("설정", "원화"), LabelText("발사 유지 (초)"), Min(.02f)] public float releaseLifetime = .2f;
#if UNITY_EDITOR
        [NonSerialized, HideInInspector] public Action<HitFxEntry> EditorSelect;
        [ShowInInspector, DisplayAsString, HideLabel, PropertyOrder(1)]
        private string EditorSummary => emphasis == null || !emphasis.enabled ? "꺼짐" : string.Join(" · ", new[]
        {
            emphasis.zoomEnabled ? $"확대 {emphasis.zoomMultiplier:0.##}배" : null,
            emphasis.rollEnabled ? $"기울임 {emphasis.rollDegrees:0.#}°" : null,
            emphasis.slowEnabled ? $"슬로우 {emphasis.slowScale:0.##}" : null
        }.Where(value => value != null));
        [Button("편집"), TableColumnWidth(55, Resizable = false), PropertyOrder(2)]
        private void Edit() => EditorSelect?.Invoke(this);
#endif
    }
    [CreateAssetMenu(menuName = "Dungeon Slash/Hit FX Table")]
    public sealed class HitFxTable : ScriptableObject
    {
        [LabelText("HitFx 목록"), PropertyOrder(0)]
        [TableList(AlwaysExpanded = true, DrawScrollView = true, MinScrollViewHeight = 100, MaxScrollViewHeight = 190, ShowIndexLabels = false)] public List<HitFxEntry> entries = new();
        [SerializeField, HideInInspector] private int emphasisVersion;
#if UNITY_EDITOR
        public int EmphasisVersion { get => emphasisVersion; set => emphasisVersion = value; }
        [NonSerialized] private HitFxEntry editorSelection;
        [ShowInInspector, InlineProperty, HideLabel, HideReferenceObjectPicker, HideDuplicateReferenceBox, PropertyOrder(10)]
        [BoxGroup("상세 편집"), LabelWidth(145)]
        private HitFxEntry EditorSelection
        {
            get
            {
                if (editorSelection == null || !entries.Contains(editorSelection))
                    editorSelection = entries.FirstOrDefault(entry => entry != null && entry.type == HitFxType.Strong)
                        ?? entries.FirstOrDefault(entry => entry != null);
                return editorSelection;
            }
            set => editorSelection = value;
        }
        public void BindEditorRows()
        {
            foreach (var entry in entries)
                if (entry != null) entry.EditorSelect = selected => editorSelection = selected;
        }
#endif
        private static HitFxTable cached;
        public static HitFxTable Instance => cached != null ? cached : cached = Resources.Load<HitFxTable>("HitFxTable");
        public HitFxEntry Get(HitFxType type) => entries.FirstOrDefault(entry => entry != null && entry.type == type);
        public bool TryValidate(out string error)
        {
            if (entries == null || entries.Any(entry => entry == null))
            { error = "HitFx 테이블에 비어 있는 항목이 있습니다."; return false; }
            foreach (HitFxType type in Enum.GetValues(typeof(HitFxType)))
                if (entries.Count(entry => entry != null && entry.type == type) != 1)
                { error = $"HitFx {type}: 테이블에 정확히 한 항목이 필요합니다."; return false; }
            foreach (var entry in entries)
                if (!Enum.IsDefined(typeof(HitFxType), entry.type)
                    || !Positive(entry.paintingSize) || !Positive(entry.paintingLifetime)
                    || !Positive(entry.releaseSize) || !Positive(entry.releaseLifetime))
                { error = "HitFx 원화 크기·지속시간은 유한한 양수여야 합니다."; return false; }
            foreach (var entry in entries)
                if (entry.emphasis == null || !entry.emphasis.TryValidate(out _))
                { error = $"HitFx {entry.type}: 강조 연출의 확대·기울기·속도·시간을 확인하세요."; return false; }
            error = null; return true;
        }
        static bool Positive(float value) => !float.IsNaN(value) && !float.IsInfinity(value) && value > 0;
    }
}
