using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DungeonSlash
{
    public enum DamageBasis { Fixed, Weapon, Formula }
    [Serializable]
    public sealed class HitDamage
    {
        public DamageBasis basis;
        [Min(0), Tooltip("Fixed: 기본 대미지. Weapon: 무기 피해 배율(2 = 200%).")] public float amount;
        [ShowIf(nameof(IsFormula)), Tooltip("Formula: 참조값을 합산합니다. 범위 지정과 독립입니다."), TableList(AlwaysExpanded = true, DrawScrollView = true, MinScrollViewHeight = 0, MaxScrollViewHeight = 200, ShowIndexLabels = true)] public List<EffectValueVariable> variables = new();
        [ShowIf(nameof(IsFormula)), Min(1)] public int count = 1;
        [ShowIf(nameof(IsFormula))] public float maximum;
        [ShowIf(nameof(IsFormula))] public bool multiplyByBuffStacks;
        [ShowIf(nameof(IsFormula))] public EffectScale scale;
        [ShowIf(nameof(IsFormula))] public float scaleRatio;
        [Tooltip("음수이면 HP 피해와 같은 가드 피해를 사용합니다.")] public float guardAmount = -1;
        private bool IsFormula => basis == DamageBasis.Formula;
        public bool ScalesWithWeapon => scale is EffectScale.NormalWeapon or EffectScale.ChargeWeapon or EffectScale.DamageDealt;
        public float FormulaValue(RunState run, EquipmentTriggerContext context)
        {
            if (run == null) return amount + (variables?.Sum(variable => variable.type == EffectScale.BuffStacks ? (context.Buff?.StackCount ?? 0) * variable.multiplier : 0) ?? 0);
            return run.EffectValue(new EquipmentEffect { effectType = EffectType.StatIncrease, effectMagnitude = amount, valueVariables = variables,
                effectCount = count, maximumMagnitude = maximum, multiplyByBuffStacks = multiplyByBuffStacks, scale = scale, scaleRatio = scaleRatio }, context);
        }
        public float Evaluate(PlayerCombatRuntime player, SpellElement element, EquipmentTriggerContext context)
        {
            if (basis == DamageBasis.Formula) return FormulaValue(player?.Owner, context);
            var value = basis == DamageBasis.Weapon
                ? (player.NormalAttackDamage * (1 + player.Rule(AbilityRule.WeaponDamageBonus, context)) + player.Rule(AbilityRule.FlatWeaponDamage, context)) * amount
                : amount * player.AllDamageMultiplier * player.ElementMultiplier(element);
            return value * (1 + player.Rule(AbilityRule.SpellDamageBonus, context));
        }
    }
    [Serializable]
    public sealed class HitData
    {
        [TableColumnWidth(48, Resizable = false)] public int hitId;
        [InlineProperty, HideLabel] public HitDamage damage = new();
        public HitFxType hitFxType = HitFxType.Weak;
        [Tooltip("적중 대상에게 각각 1회 부여합니다. 지속시간·중첩·조건은 BuffData에서 설정합니다.")]
        public List<BuffData> hitApplyBuff = new();
        public static HitData Fixed(float amount, HitFxType fx = HitFxType.None) => new() { damage = new HitDamage { amount = amount }, hitFxType = fx };
        public static HitData FromEffect(EquipmentEffect effect) => new()
        {
            damage = new HitDamage { basis = DamageBasis.Formula, amount = effect.effectMagnitude, scale = effect.scale, scaleRatio = effect.scaleRatio,
                variables = effect.valueVariables ?? new(), count = effect.effectType == EffectType.ExtraAttack ? 1 : Math.Max(1, effect.effectCount), maximum = effect.maximumMagnitude, multiplyByBuffStacks = effect.multiplyByBuffStacks },
            hitFxType = HitFxType.None
        };
    }
}
