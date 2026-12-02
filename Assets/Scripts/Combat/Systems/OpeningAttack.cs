using UnityEngine;

namespace DungeonSlash
{
    public sealed partial class CombatController
    {
        public void ResolveOpeningHit(HitData hit)
        {
            if(hit==null||run==null)return;
            foreach(var target in activeMonsters)
                if(target.Runtime.IsAlive)
                    DealMagic(target,hit,hit.damage.Evaluate(Player,default,default),new Color(.9f,.75f,.55f));
        }
    }
}
