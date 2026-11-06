using System.Collections.Generic;
using UnityEngine;

namespace DungeonSlash
{
    public enum MonsterAttackType { Normal, Charge }

    [CreateAssetMenu(menuName = "Dungeon Slash/Monster Attack Data")]
    public sealed class MonsterAttackData : LocalizedData
    {
        public MonsterAttackType type = MonsterAttackType.Normal;
        [Tooltip("Leave empty when this attack should not announce a name.")]
        public string displayName = "";
        public HitData hit = new() { damage = new HitDamage { amount = 12, guardAmount = 24 }, hitFxType = HitFxType.None };
        public float damage { get => hit.damage.amount; set => hit.damage.amount = value; }
        public float shieldDamage { get => hit.damage.guardAmount < 0 ? hit.damage.amount : hit.damage.guardAmount; set => hit.damage.guardAmount = value; }
        [Tooltip("Normal attacks only: telegraph time. A Charge attack's telegraph is chargeTimeLimit.")]
        [Min(.01f)] public float windupDuration = .75f;
        [Min(.01f)] public float recoveryDuration = .5f;
        public bool guardable = true;
        [Tooltip("Optional living support needed to perform this attack.")]
        public string requiredSupportId;

        [Header("Charge")]
        [Tooltip("Only used by Charge attacks. This is the weak-point exposure window.")]
        [Min(.1f)] public float chargeTimeLimit = 2.5f;
        public List<WeakPointDefinition> chargeWeakPoints = new();

        [Header("Mechanics")]
        public MonsterCombatMechanics combatMechanics = new();
        public ChargeSummonMechanics chargeSummonMechanics = new();
    }
}
