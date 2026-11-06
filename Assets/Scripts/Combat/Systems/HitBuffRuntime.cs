using UnityEngine;
namespace DungeonSlash
{
    public sealed partial class CombatController
    {
        private void ApplyHitBuffs(HitData hit, BuffManager recipient, EquipmentTriggerContext context)
        {
            HitPipeline.ApplyBuffs(hit, recipient, run, context);
            ResolveQueuedAbilities(0);
        }

    }
}
