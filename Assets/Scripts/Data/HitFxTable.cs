using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DungeonSlash
{
    public enum HitFxType { None, Weak, Strong, Heavy, FireBurst, IceBurst, LightningBurst, PoisonBurst, ArcaneBurst, SupportBurst, ShieldImpact }
    [Serializable]
    public sealed class HitFxEntry
    {
        public HitFxType type;
        [Min(0)] public float impactShake;
        [Min(0)] public float impactDuration = .18f;
        [Range(0, .15f)] public float flash;
        public bool heavySlash;
        [Min(1)] public float slashWidthMultiplier = 1;
        [Tooltip("완성된 충돌 순간 원화. 전체 구도를 한 번에 표시하며 변형하지 않습니다.")] public Sprite impactPainting;
        [Min(1), Tooltip("원화의 긴 변 표시 크기. 가로세로 비율은 PNG에서 자동으로 계산합니다.")] public float paintingSize = 360;
        [Min(.02f)] public float paintingLifetime = .32f;
        [Tooltip("선택 사항: 시전자에게 한 번 표시할 별도 발사 순간 원화. 충돌 원화와 독립적입니다.")] public Sprite releasePainting;
        [Min(1)] public float releaseSize = 150;
        [Min(.02f)] public float releaseLifetime = .2f;
    }
    [CreateAssetMenu(menuName = "Dungeon Slash/Hit FX Table")]
    public sealed class HitFxTable : ScriptableObject
    {
        [TableList(AlwaysExpanded = true, DrawScrollView = true, MinScrollViewHeight = 0, MaxScrollViewHeight = 200, ShowIndexLabels = true)] public List<HitFxEntry> entries = new();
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
            error = null; return true;
        }
        static bool Positive(float value) => !float.IsNaN(value) && !float.IsInfinity(value) && value > 0;
    }
}
