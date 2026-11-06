using System;
using System.Collections.Generic;
using System.Linq;

namespace DungeonSlash
{
    public sealed partial class RunState
    {
        readonly HashSet<BuffManager> buffOwners = new();
        public event Action<HitData, EquipmentTriggerContext> HitResolved;
        internal void TrackBuffOwner(BuffManager owner) => buffOwners.Add(owner);
        public IEnumerable<BuffInstance> BuffsRootedAt(BuffManager rootActor, BuffData data = null, BuffTagData tag = null) => buffOwners
            .SelectMany(owner => owner.Active).Where(buff => buff.RootActor == rootActor && (data == null || BuffManager.SameData(buff.Data, data)) && (tag == null || buff.Data.Tags.Contains(tag)));
        internal void NotifyHitResolved(HitData hit, EquipmentTriggerContext context)
        {
            HitResolved?.Invoke(hit, context);
            if (context.Damage <= 0) return;
            // An opt-in event: no existing trigger is replayed for DoT or bonus
            // damage. New root-scoped mechanics can select the causing Buff here.
            if (context.RootActor == Buffs) EmitEvent(TriggerType.OnRootDamageDealt, context);
            else context.RootActor?.Dispatch(TriggerType.OnRootDamageDealt, context);
        }
    }
}
