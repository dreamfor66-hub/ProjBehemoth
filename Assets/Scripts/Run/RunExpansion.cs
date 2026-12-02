using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DungeonSlash
{
    public sealed class SpellRuntime
    {
        public SpellData Data { get; }
        public float Cooldown { get; private set; }
        public SpellRuntime(SpellData data) => Data = data;
        public void Tick(float dt) => Cooldown = Mathf.Max(0, Cooldown - dt);
        public void Use(PlayerCombatRuntime player) => Cooldown = Data.cooldownSeconds * player.SpellCooldownFor(Data);
        public void ResetCooldown() => Cooldown = 0;
        public void BeginCombat(PlayerCombatRuntime player) => Cooldown = 0;
        public void Reduce(float seconds) => Cooldown = Mathf.Max(0, Cooldown - seconds);
    }

    public sealed partial class RunState
    {
        public const int ExclusiveLimit = 3;
        public int Seed { get; set; }
        public int NpcInfamy { get; private set; }
        public HashSet<string> InfamyObservedRooms { get; } = new();
        public void CommitNpcMurder() => NpcInfamy++;
        public int ExclusiveCount => EquippedItems.Count(item => item.scope == RelicScope.Exclusive);
        public IReadOnlyList<SpellRuntime> Spellbook => spellbook;
        private readonly List<SpellRuntime> spellbook = new();
        private readonly List<SpellData> spellSlots = new();
        public int SkillSlotCapacity => Mathf.Max(3, 3 + Mathf.RoundToInt(Player.BuffStat(ModifierKind.SkillSlots)));
        private int selectedSkillIndex;
        public int SelectedSkillIndex
        {
            get => SkillAt(selectedSkillIndex) != null ? selectedSkillIndex : Enumerable.Range(0, SkillSlotCapacity).FirstOrDefault(index => SkillAt(index) != null);
            private set => selectedSkillIndex = value;
        }
        public SpellData SelectedSkill => SkillAt(SelectedSkillIndex);
        public SpellData SkillAt(int index) => index >= 0 && index < SkillSlotCapacity && index < spellSlots.Count ? spellSlots[index] : null;
        public bool HasEmptySkillSlot => Enumerable.Range(0, SkillSlotCapacity).Any(index => SkillAt(index) == null);
        public void SelectSkill(int index) { if (SkillAt(index) != null) SelectedSkillIndex = index; }
        public void CycleSkill(int step)
        {
            for (var offset = 1; offset <= SkillSlotCapacity; offset++)
            {
                var index = (SelectedSkillIndex + (step < 0 ? -offset : offset) + SkillSlotCapacity) % SkillSlotCapacity;
                if (SkillAt(index) == null) continue;
                SelectedSkillIndex = index; return;
            }
        }
        public Queue<SpellData> PendingSpellOffers { get; } = new();
        public HashSet<string> EventFlags { get; } = new();
        public Dictionary<string, SpellData> EventSpellChoices { get; } = new();
        public HashSet<string> SeenEvents { get; } = new();
        public int WonCombats { get; set; }
        public int CurrentAct { get; set; } = 1;
        public int NormalCombatsInAct { get; set; }
        public bool MagicIntroduced => true;
        public float MagicOfferWeight => 1;
        public bool CanOffer(EquipmentData item) => item != null && (item.grantedSpell == null || item.grantedSpell.CanUse(Player.Data.character));
        public int SpellCasts { get; set; }
        public Dictionary<string, int> EventBurdens { get; } = new();
        public int EventGoldDebt { get; set; }
        public void AddBurden(string kind, int combats) { EventBurdens.TryGetValue(kind, out var count); EventBurdens[kind] = count + combats; }
        public void CompleteEventConsequences()
        {
            foreach (var key in EventBurdens.Keys.ToArray()) if (--EventBurdens[key] <= 0) EventBurdens.Remove(key);
            if (EventGoldDebt > 0) { var payment = Math.Min(Gold, Math.Min(15, EventGoldDebt)); SpendGold(payment); EventGoldDebt -= payment; }
        }
        public SpellData Slot(SwipeDirection slot) => SkillAt((int)slot);
        public SpellRuntime RuntimeFor(SpellData spell) => spellbook.FirstOrDefault(item => item.Data == spell);
        public bool RememberSpell(SpellData spell)
        {
            if(spell==null||!spell.CanUse(Player.Data.character)||RuntimeFor(spell)!=null)return false;
            spellbook.Add(new SpellRuntime(spell));return true;
        }
        public bool LearnSpell(SpellData spell) => LearnSpell(spell, false);
        public bool LearnSpell(SpellData spell, bool replace)
        {
            if (spell == null || !spell.CanUse(Player.Data.character)) return false;
            if (Enumerable.Range(0, SkillSlotCapacity).Any(slot => SkillAt(slot) == spell)) return true;
            var index = Enumerable.Range(0, SkillSlotCapacity).Where(slot => SkillAt(slot) == null).DefaultIfEmpty(-1).First();
            if (index < 0 && !replace) return false;
            RememberSpell(spell);
            return AssignSkill(index >= 0 ? index : SelectedSkillIndex, spell);
        }
        public bool EquipKnownSpell(SpellData spell)
        {
            return EquipKnownSkill(SelectedSkillIndex, spell);
        }
        public bool EquipKnownSkill(int index, SpellData spell) => spell != null && RuntimeFor(spell) != null && AssignSkill(index, spell);
        private bool AssignSkill(int index, SpellData spell)
        {
            if (index < 0 || index >= SkillSlotCapacity || !spell.CanUse(Player.Data.character)) return false;
            while (spellSlots.Count < SkillSlotCapacity) spellSlots.Add(null);
            var previousIndex = spellSlots.IndexOf(spell);
            if (previousIndex >= 0) spellSlots[previousIndex] = spellSlots[index];
            spellSlots[index] = spell;
            if (SelectedSkill == null) SelectedSkillIndex = index;
            return true;
        }
        public bool AssignSpell(SwipeDirection slot, SpellData spell)
        {
            return EquipKnownSkill((int)slot, spell);
        }
        public void TickSpells(float dt) { foreach (var spell in spellbook) spell.Tick(dt); }
        public void ReduceSpellCooldowns(float seconds) { foreach (var spell in spellbook) spell.Reduce(seconds); }
        public bool CanPay(int gold, float hp, float maxHp = 0) => Gold >= gold && Player.CurrentHp > hp && Player.MaxHp - maxHp >= 20f;
        public bool Pay(int gold, float hp, float maxHp = 0)
        {
            if (!CanPay(gold, hp, maxHp)) return false;
            SpendGold(gold); Player.TakeEnvironmentalDamage(hp);
            if (maxHp != 0) Player.ApplyModifiers(new[] { new StatModifier { kind = ModifierKind.MaxHp, value = -maxHp } });
            return true;
        }
    }
}
