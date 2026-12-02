using System.Linq;
using UnityEngine;

namespace DungeonSlash
{
    public sealed partial class CombatController
    {
        RunState hitFeedbackRun;
        float combatPresentationTime;
        public float CombatPresentationTime => combatPresentationTime;
        public float CombatDeltaTime => InputPaused ? 0 : Time.deltaTime * (sceneView != null ? sceneView.SimulationScale : 1f);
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
            var focusMonster = context.Recipient?.Monster ?? context.Actor?.Monster;
            var target = activeMonsters.FirstOrDefault(item => item.Runtime == focusMonster);
            // Frame the painted body, not the footprint below it. This also keeps
            // incoming attacks focused on the attacking monster in our front view.
            var focus = target != null ? target.Position : sceneView.MonsterPosition;
            focus = Vector2.Lerp(sceneView.LogicalArea.rect.center, focus, .45f);
            sceneView?.TriggerImpactEmphasis(fx.emphasis, focus);
            if (fx.impactShake > 0) ShakeCombat(fx.impactShake, fx.impactDuration);
            if (fx.flash > 0) sceneView?.TriggerImpactFlash(fx.flash, fx.impactDuration * .5f);
        }
        void PresentSkillRelease(SkillAimState aim)
        {
            var first = aim.Indicators.Length > 0 ? aim.Skill.Hit(aim.Indicators[0].HitId) : aim.Skill.hits.FirstOrDefault();
            var fx = first != null ? HitFxTable.Instance?.Get(first.hitFxType) : null;
            if (fx?.releasePainting == null) return;
            var bounds = SkillActorPainting.VisibleBounds(playerView?.Painting, sceneView.LogicalArea);
            SkillImpactPainting.Play(sceneView.ImpactPaintingRoot, fx.releasePainting, bounds.center,
                fx.releaseSize, fx.releaseLifetime, this);
        }
        bool PresentSkillImpact(HitData hit, Vector2 position)
        {
            var fx = HitFxTable.Instance?.Get(hit.hitFxType);
            if (fx?.impactPainting == null) return false;
            SkillImpactPainting.Play(sceneView.ImpactPaintingRoot, fx.impactPainting, position,
                fx.paintingSize, fx.paintingLifetime, this);
            return true;
        }
        void OnDestroy() => BindHitFeedback(null);
        void OnDisable() => sceneView?.ResetImpactEmphasis();
    }
}
