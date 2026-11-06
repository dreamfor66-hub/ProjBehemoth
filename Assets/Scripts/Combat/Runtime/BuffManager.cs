using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DungeonSlash
{
    public sealed class BuffInstance
    {
        public BuffData Data { get; internal set; }
        public BuffManager Manager { get; internal set; }
        public BuffManager Owner => Manager;
        public BuffManager RootActor { get; internal set; }
        public RunState Root { get; internal set; }
        public EquipmentData Source { get; internal set; }
        public float StackCount { get; internal set; } = 1;
        public float ElapsedTime { get; internal set; }
        public float TimeLastStack { get; internal set; }
        public float Duration { get; internal set; }
        public float Potency { get; internal set; } = 1;
        public int MaximumStacks { get; internal set; }
        public bool IsEnd { get; internal set; }
        public float Value { get; internal set; }
        public EquipmentTriggerContext InitialContext { get; internal set; }
        internal bool Started, EndCast;
        internal int StageCount;
        internal readonly List<Unit> Units = new();
        internal readonly Queue<float> StackEvents = new();
        internal sealed class Unit
        {
            public AbilityTriggerState State;
            public readonly List<EquipmentAbility> Targets = new();
            public bool ConditionWasMet;
        }
    }

    // Smash-Dungeon execution model: FIFO commands in UpdateState, lifecycle/timers in Cast.
    // Commands emitted by Cast/events are never recursively applied in the same pass.
    public sealed class BuffManager
    {
        private readonly List<BuffInstance> buffs = new();
        private readonly Queue<Action> commands = new();
        private readonly HashSet<ModifierKind> evaluatingStats=new();
        public RunState Run { get; internal set; }
        public MonsterRuntime Monster { get; }
        public CompanionData Companion { get; }
        public IReadOnlyList<BuffInstance> Active => buffs.Where(b => !b.IsEnd).ToArray();
        public BuffManager(RunState run = null, MonsterRuntime monster = null, CompanionData companion = null) { Run = run; Monster = monster; Companion = companion; }
        public IEnumerable<BuffInstance> FromRoot(BuffManager rootActor, BuffData data = null, BuffTagData tag = null) => Active
            .Where(buff => buff.RootActor == rootActor && (data == null || SameData(buff.Data, data)) && (tag == null || buff.Data.Tags.Contains(tag)));
        public bool Has(BuffData data, BuffTagData tag = null) => Find(data, tag) != null;
        public static bool SameData(BuffData a,BuffData b)=>a!=null && b!=null && string.Equals(a.name,b.name,StringComparison.Ordinal);
        public BuffInstance Find(BuffData data, BuffTagData tag = null) => buffs.FirstOrDefault(b => !b.IsEnd && (SameData(b.Data,data) || tag != null && b.Data.Tags.Contains(tag)));
        public void Add(BuffData data, float stacks = 1, RunState root = null, EquipmentData source = null, float potency = 1, EquipmentTriggerContext context = default, float initialValue = 0, float duration = -1, int maximumStacks = 0, BuffManager rootActor = null)
        {
            if (data == null || stacks <= 0) return;
            var origin = rootActor ?? context.RootActor ?? context.Buff?.RootActor ?? context.Actor ?? root?.Buffs ?? Run?.Buffs ?? this;
            commands.Enqueue(() => AddCore(data, stacks, root ?? Run, source, potency, context, initialValue,duration,maximumStacks,origin));
        }
        private void AddCore(BuffData data, float stacks, RunState root, EquipmentData source, float potency, EquipmentTriggerContext context, float initialValue,float duration,int maximumStacks,BuffManager rootActor = null)
        {
            rootActor ??= context.RootActor ?? context.Buff?.RootActor ?? context.Actor ?? root?.Buffs ?? Run?.Buffs ?? this;
            root?.TrackBuffOwner(this);
            var previous = Active.FirstOrDefault(buff => buff.RootActor == rootActor && (SameData(buff.Data,data) || data.DuplicationData.ConsiderTagIsDuplicate != null && buff.Data.Tags.Contains(data.DuplicationData.ConsiderTagIsDuplicate)));
            if (previous != null)
            {
                switch (data.DuplicationData.Type)
                {
                    case BuffDuplicationType.UsePrev: return;
                    case BuffDuplicationType.StackCount:
                        if(duration>=0)previous.Duration=duration;
                        if(maximumStacks>0)previous.MaximumStacks=maximumStacks;
                        previous.Potency=potency;
                        if(data.ReleaseData.ResetOnReapplyAtCap)previous.TimeLastStack=previous.ElapsedTime;
                        ChangeStackCore(previous, stacks); return;
                    case BuffDuplicationType.UseNew: previous.IsEnd = true; break;
                }
            }
            var instance = new BuffInstance { Data = data, Manager = this, Root = root, RootActor = rootActor, Source = source, Potency = potency, Duration = duration>=0?duration:data.ReleaseData.Time, MaximumStacks=maximumStacks>0?maximumStacks:data.DuplicationData.MaxStackCount, InitialContext = context, Value = initialValue };
            if (root != null) instance.Duration += root.Rule(AbilityRule.BuffDurationBonus, new EquipmentTriggerContext(default, TriggerAttackType.None, TriggerAttackWay.None, false, false, buff: instance));
            BuffInstance.Unit host = null;
            for (var i = 0; i < data.Units.Count; i++)
            {
                var unit = data.Units[i];
                if (host == null || !unit.mergeConditionTrigger)
                { host = new BuffInstance.Unit { State = new AbilityTriggerState(source, unit, i, true) }; instance.Units.Add(host); }
                host.Targets.Add(unit);
            }
            buffs.Add(instance);
            if (!Mathf.Approximately(stacks, 1)) ChangeStackCore(instance, stacks - 1);
        }
        public void Remove(BuffData data, BuffTagData tag = null) => commands.Enqueue(() => { foreach (var buff in buffs.Where(b => SameData(b.Data,data) || tag != null && b.Data.Tags.Contains(tag))) buff.IsEnd = true; });
        public void Remove(BuffInstance instance) { if (instance != null) commands.Enqueue(() => instance.IsEnd = true); }
        public void ChangeStack(BuffInstance instance, float value, bool set = false) { if (instance != null) commands.Enqueue(() => ChangeStackCore(instance, set ? value - instance.StackCount : value)); }
        public void ChangeStack(BuffData data, float value, bool set = false, RunState root = null, EquipmentData source = null)
        {
            if (data == null) return;
            commands.Enqueue(() => {
                var instance = Find(data);
                if (instance != null) ChangeStackCore(instance, set ? value - instance.StackCount : value);
                else if (value > 0) AddCore(data, value, root ?? Run, source, 1, default, 0, -1, 0);
            });
        }
        private static void ChangeStackCore(BuffInstance buff, float delta)
        {
            if (buff.IsEnd) return;
            var value = Mathf.Clamp(buff.StackCount + delta, 0, Mathf.Max(1, buff.MaximumStacks));
            if (value < .00001f) value = 0;
            if (value == buff.StackCount) return;
            if (value > buff.StackCount) buff.TimeLastStack = buff.ElapsedTime;
            buff.StackCount = value; buff.StackEvents.Enqueue(delta);
            if (value <= 0) buff.IsEnd = true;
        }
        public void UpdateState(float dt)
        {
            dt = Mathf.Max(0, dt);
            foreach (var buff in buffs)
            {
                if (buff.IsEnd) continue;
                buff.ElapsedTime += dt;
                if (buff.Data.ReleaseData.Type == BuffReleaseType.Time && buff.ElapsedTime - (buff.Data.ReleaseData.ResetOnStack ? buff.TimeLastStack : 0) > buff.Duration) buff.IsEnd = true;
                foreach (var unit in buff.Units)
                    if (unit.State.Ability.trigger.triggerType == TriggerType.OnTimer && unit.State.Ability.Matches(buff.Root ?? Run, Context(buff))) unit.State.AdvanceTimer(dt);
            }
            var count = commands.Count;
            while (count-- > 0) commands.Dequeue()();
        }
        private EquipmentTriggerContext Context(BuffInstance buff) => new(default, TriggerAttackType.None, TriggerAttackWay.None, false, Monster?.IsStunned ?? false, target: Monster, attackBuff: buff.InitialContext.AttackBuff ?? (buff.Data.attackPattern.Length > 0 ? buff.Data : null), damage: buff.InitialContext.Damage, buff: buff, actor: this, recipient: this, rootActor: buff.RootActor);
        public void Cast()
        {
            foreach (var buff in buffs.ToArray())
            {
                if (!buff.Started) { buff.Started = true; DispatchOne(buff, TriggerType.OnBuffStart, Context(buff)); (buff.Root ?? Run)?.NotifyAbilityLifecycle(TriggerType.OnBuffStart, Context(buff)); }
                if (!buff.IsEnd)
                {
                    while (buff.StackEvents.Count > 0) { buff.StackEvents.Dequeue(); DispatchOne(buff, TriggerType.OnBuffStack, Context(buff)); }
                    foreach (var unit in buff.Units)
                    {
                        var context = Context(buff); var run = buff.Root ?? Run;
                        var met = unit.State.Ability.Matches(run, context);
                        if (unit.State.Ability.trigger.triggerType == TriggerType.OnConditionMet && met && !unit.ConditionWasMet) Execute(buff, unit, TriggerType.OnConditionMet, context);
                        unit.ConditionWasMet = met;
                        if (unit.State.Ability.trigger.triggerType == TriggerType.OnTimer)
                            while (!buff.IsEnd && unit.State.ConsumeTimer()) Execute(buff, unit, TriggerType.OnTimer, context);
                    }
                    if (buff.Data.ReleaseData.Type == BuffReleaseType.Instant) buff.IsEnd = true;
                }
                CheckRelease(buff);
                if (buff.IsEnd && !buff.EndCast) { buff.EndCast = true; DispatchOne(buff, TriggerType.OnBuffEnd, Context(buff)); (buff.Root ?? Run)?.NotifyAbilityLifecycle(TriggerType.OnBuffEnd, Context(buff)); }
            }
            buffs.RemoveAll(b => b.EndCast);
        }
        public void Tick(float dt) { UpdateState(dt); Cast(); }
        public void Dispatch(TriggerType type, EquipmentTriggerContext context)
        {
            foreach (var buff in buffs.ToArray())
            {
                if (buff.IsEnd) continue;
                if (type == TriggerType.OnCombatWon) buff.StageCount++;
                DispatchOne(buff, type, context.WithBuff(buff)); CheckRelease(buff);
            }
        }
        public IEnumerable<EquipmentActivation> CollectHit(TriggerType type,EquipmentTriggerContext context)
        {
            foreach(var buff in buffs.ToArray())
                if(!buff.IsEnd)
                    foreach(var unit in buff.Units)
                        if(unit.State.TryTrigger(buff.Root??Run,type,context.WithBuff(buff)))
                            foreach(var target in unit.Targets)
                                foreach(var effect in target.effects) yield return new EquipmentActivation(buff.Source,target,effect,context.WithBuff(buff),"buff:"+buff.Data.GetInstanceID());
        }
        public void CheckReleases() {foreach(var buff in buffs)CheckRelease(buff);}
        private void DispatchOne(BuffInstance buff, TriggerType type, EquipmentTriggerContext context)
        { foreach (var unit in buff.Units) Execute(buff, unit, type, context); }
        private void Execute(BuffInstance buff, BuffInstance.Unit unit, TriggerType type, EquipmentTriggerContext context)
        {
            var run = buff.Root ?? Run;
            if (!unit.State.TryTrigger(run, type, context)) return;
            // A merged group shares the host's roll, cadence and conditions; targets remain ordered.
            foreach (var target in unit.Targets)
                foreach (var effect in target.effects)
                    ExecuteEffect(buff, target, effect, context.WithRoot(buff.RootActor));
        }
        private void ExecuteEffect(BuffInstance buff, BuffUnitData unit, EquipmentEffect effect, EquipmentTriggerContext context)
        {
            var run = buff.Root ?? Run;
            var value = run != null ? run.EffectValue(effect, context) : effect.IsAttack ? effect.AttackHit.damage.FormulaValue(null, context) : effect.effectMagnitude + (effect.valueVariables?.Sum(v => v.type == EffectScale.BuffStacks ? buff.StackCount * v.multiplier : 0) ?? 0);
            if (unit.target == TargetType.ThisBuff)
            {
                if (effect.effectType == EffectType.RemoveBuff) Remove(buff);
                else if (effect.effectType is EffectType.ChangeBuffStack or EffectType.SetBuffStack) ChangeStack(buff, value, effect.effectType == EffectType.SetBuffStack);
                else if (effect.effectType == EffectType.ChangeBuffValue) buff.Value = Mathf.Max(0,buff.Value+value);
                return;
            }
            if (context.Actor == this && unit.target == TargetType.Enemy && context.Recipient != null)
            {
                run?.ExecuteActivation(new EquipmentActivation(buff.Source, new EquipmentAbility { target = TargetType.Recipient }, effect, context, "buff:" + buff.Data.GetInstanceID()), false);
                return;
            }
            if (Companion != null && unit.target is TargetType.Owner or TargetType.OwnerStat)
            {
                run?.ExecuteActivation(new EquipmentActivation(buff.Source, new EquipmentAbility { target = TargetType.Recipient }, effect, context.WithActor(this, this), "buff:" + buff.Data.GetInstanceID()), false);
                return;
            }
            if (Monster != null && unit.target is TargetType.Owner or TargetType.OwnerStat)
            {
                switch (effect.effectType)
                {
                    case EffectType.Heal: Monster.Heal(value); break;
                    case EffectType.Damage:
                        var damage = value * buff.Potency * StatusMultiplier(buff) * (buff.Root?.Fatigue.FinalDamageMultiplier??1);
                        var result = HitPipeline.Attack(new HitRequest(effect.AttackHit, this, damage, HitResolution.Raw, buff.Root ?? Run, this, context));
                        Monster.RecordStatusDamage(buff.Data, result.Damage); break;
                    case EffectType.AddBuff: Add(effect.buff, Mathf.Max(0, value), buff.Root, buff.Source, buff.Potency, context: context, rootActor: buff.RootActor); break;
                    case EffectType.RemoveBuff: Remove(effect.buff, effect.buffTag); break;
                    case EffectType.Cleanse: Cleanse(); break;
                    case EffectType.ChangeBuffStack: ChangeStack(effect.buff ?? buff.Data, value); break;
                }
                return;
            }
            if (Monster == null && unit.target is TargetType.Owner or TargetType.OwnerStat && effect.effectType == EffectType.Damage)
            {
                if (run != null) HitPipeline.Attack(new HitRequest(effect.AttackHit, this, value * buff.Potency, HitResolution.Environmental, run, this, context));
                return;
            }
            run?.ExecuteActivation(new EquipmentActivation(buff.Source, unit, effect, context, "buff:" + buff.Data.GetInstanceID()), false);
        }
        private static void CheckRelease(BuffInstance buff)
        {
            var release = buff.Data.ReleaseData;
            if (release.Type == BuffReleaseType.TriggerCount && buff.Units.Sum(u => u.State.Activations) >= release.Count || release.Type == BuffReleaseType.Stage && buff.StageCount >= release.Count) buff.IsEnd = true;
        }
        public float Rule(AbilityRule rule, EquipmentTriggerContext context)
        {
            var total = 0f;
            foreach (var buff in buffs.Where(b => !b.IsEnd))
                foreach (var unit in buff.Units)
                    if (unit.State.Ability.trigger.triggerType == TriggerType.Passive && unit.State.Ability.Matches(buff.Root ?? Run, context.WithBuff(buff)))
                        foreach (var target in unit.Targets)
                            foreach (var effect in target.effects)
                                if (effect.effectType == EffectType.RuleModifier && effect.rule == rule && (rule is not AbilityRule.BuffDurationBonus and not AbilityRule.BlockBuff || effect.buff==null || effect.buff==context.Buff?.Data)) total += (buff.Root ?? Run)?.EffectValue(effect, context.WithBuff(buff)) ?? effect.effectMagnitude;
            return total;
        }
        public IEnumerable<(EquipmentAbility Unit,EquipmentTriggerContext Context)> PassiveUnits(EquipmentTriggerContext context,bool ignoreConditions=false)
        {
            foreach(var buff in buffs.Where(b=>!b.IsEnd))
                foreach(var unit in buff.Units)
                    if(unit.State.Ability.trigger.triggerType==TriggerType.Passive && (ignoreConditions || unit.State.Ability.Matches(buff.Root??Run,context.WithBuff(buff))))
                        foreach(var target in unit.Targets)yield return(target,context.WithBuff(buff));
        }
        public float Stat(ModifierKind kind)
        {
            if(!evaluatingStats.Add(kind))return 0;
            try{
            var total=0f;
            foreach(var buff in buffs.Where(b=>!b.IsEnd))
                foreach(var unit in buff.Units)
                    if(unit.State.Ability.trigger.triggerType==TriggerType.Passive && unit.State.Ability.Matches(buff.Root??Run,Context(buff)))
                        foreach(var target in unit.Targets)
                            foreach(var effect in target.effects)
                                if(effect.effectType==EffectType.StatIncrease && effect.effectStatType==kind) total+=(buff.Root??Run)?.EffectValue(effect,Context(buff))??effect.effectMagnitude;
            return total;
            }finally{evaluatingStats.Remove(kind);}
        }
        public void EndCombat()
        {
            commands.Clear();
            // Permanent and multi-stage effects survive transitions, just as in the source.
            buffs.RemoveAll(buff=>buff.Data.ReleaseData.Type is BuffReleaseType.Time or BuffReleaseType.TriggerCount or BuffReleaseType.Instant || buff.Data.ReleaseData.Type==BuffReleaseType.Stage && buff.Data.ReleaseData.Count<=1);
        }
        public void RemoveSource(EquipmentData source) { foreach (var buff in buffs.Where(b => b.Source == source)) buff.IsEnd = true; }
        public float PeriodicDamage(BuffInstance buff)=>buff.Data.Units.Where(u=>u.trigger.triggerType==TriggerType.OnTimer).SelectMany(u=>u.effects).Where(e=>e.effectType==EffectType.Damage).Sum(effect=>(buff.Root!=null?buff.Root.EffectValue(effect,Context(buff)):effect.AttackHit.damage.FormulaValue(null, Context(buff)))*buff.Potency*StatusMultiplier(buff));
        public void Clear() { commands.Clear(); buffs.Clear(); }
        public int RemainingUses(BuffData data)
        {
            var buff = Find(data);
            return buff == null ? 0 : Mathf.Max(0, buff.Data.ReleaseData.Count - buff.Units.Sum(u => u.State.Activations));
        }
        public void Cleanse() { foreach (var buff in buffs.Where(b => b.Data.harmful)) buff.IsEnd = true; }
        private static float StatusMultiplier(BuffInstance buff)
        {
            var catalog = CombatStatusCatalog.Instance;
            if (buff.Root == null || catalog == null) return 1;
            if (SameData(buff.Data, catalog.poison)) return buff.Root.Player.PoisonMultiplier;
            if (SameData(buff.Data, catalog.burn)) return buff.Root.Player.ElementMultiplier(SpellElement.Fire);
            return 1;
        }
    }
}
