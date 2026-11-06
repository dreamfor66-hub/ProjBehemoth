using System.Linq;

namespace DungeonSlash
{
    public sealed partial class GameFlowController
    {
        private void ShowCombatLoot(int roomId)
        {
            var loot = runController.ClaimCombatLoot(roomId);
            void Complete()
            {
                if (expansionView != null) expansionView.ResolvePendingSpells(AfterRoomResolution);
                else AfterRoomResolution();
            }
            void Relic()
            {
                var relic = loot.Relic ? runController.GetChestRelic(runController.State.Seed, roomId * 313) : null;
                if (relic != null && runController.TryGrantRelic(relic) && expansionView != null)
                {
                    expansionView.ShowMessage(GameText.Get("ui.growth.loot.title"), GameText.Format("ui.growth.loot.relic", relic.displayName), Complete);
                    return;
                }
                Complete();
            }
            if (loot.Perk && runController.Perks.GetChoices(runController.State, roomId).Any())
            {
                runController.State.GrantPerkChoices(1);
                ShowPerkChoice(Relic);
            }
            else Relic();
        }
    }
}
