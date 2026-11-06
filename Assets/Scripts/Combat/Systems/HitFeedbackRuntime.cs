using System.Linq;
using UnityEngine;

namespace DungeonSlash
{
    public sealed partial class CombatController
    {
        RunState hitFeedbackRun;
        void BindHitFeedback(RunState state)
        {
            if (hitFeedbackRun == state) return;
            if (hitFeedbackRun != null) hitFeedbackRun.HitResolved -= PresentHitFx;
            hitFeedbackRun = state;
            if (state != null) state.HitResolved += PresentHitFx;
        }
        void PresentHitFx(HitData hit, EquipmentTriggerContext context)
        {
            if (!IsActive || hit.hitFxType == HitFxType.None) return;
            var fx = HitFxTable.Instance?.Get(hit.hitFxType);
            if (fx == null) return;
            if (fx.impactShake > 0) ShakeCombat(fx.impactShake, fx.impactDuration);
            if (fx.flash > 0) sceneView?.TriggerImpactFlash(fx.flash, fx.impactDuration * .5f);
        }
        void PresentSkillRelease(SkillAimState aim)
        {
            var first = aim.Indicators.Length > 0 ? aim.Skill.Hit(aim.Indicators[0].HitId) : aim.Skill.hits.FirstOrDefault();
            var fx = first != null ? HitFxTable.Instance?.Get(first.hitFxType) : null;
            if (fx?.releasePainting == null) return;
            var bounds = SkillActorPainting.VisibleBounds(playerView?.Painting, sceneView.LogicalArea);
            SkillImpactPainting.Play(sceneView.LogicalArea, fx.releasePainting, bounds.center,
                fx.releaseSize, fx.releaseLifetime, this);
        }
        bool PresentSkillImpact(HitData hit, Vector2 position)
        {
            var fx = HitFxTable.Instance?.Get(hit.hitFxType);
            if (fx?.impactPainting == null) return false;
            SkillImpactPainting.Play(sceneView.LogicalArea, fx.impactPainting, position,
                fx.paintingSize, fx.paintingLifetime, this);
            return true;
        }
        void OnDestroy() => BindHitFeedback(null);
    }
}
