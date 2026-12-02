using System.Collections;
using System.Linq;
using UnityEngine;

namespace DungeonSlash
{
    public sealed partial class CombatController
    {
        public bool TryUseSkill(SpellData skill, AttackSegment segment, SwordSwingDirection? swing = null)
            => TryUseSkill(skill, (segment.Start + segment.End) * .5f, swing);

        public bool TryUseSkill(SpellData skill, Vector2 origin, SwordSwingDirection? swing = null)
        {
            if (!IsActive || InputPaused || Player == null || !Player.IsAlive || Player.HoldingGuard) return false;
            if (skill == null || !skill.CanUse(Player.Data.character) || run.RuntimeFor(skill) == null || !skill.TryValidate(out _)) return false;
            var aim = BuildSkillAim(skill, origin);
            if (aim == null || !aim.Valid)
            {
                ShowDamage(origin + Vector2.up * 55, GameText.Get("ui.skill.target.required"), Color.gray); return false;
            }
            var runtime = run.RuntimeFor(skill);
            if (runtime.Cooldown > 0)
            {
                ShowDamage(origin + Vector2.up * 55, GameText.Format("ui.skill.cooldown", runtime.Cooldown), Color.gray); return false;
            }
            if (!Player.TrySpendMp(skill.mpCost))
            {
                ShowDamage(origin + Vector2.up * 55, GameText.Get("ui.mana.insufficient"), new Color(.5f, .65f, 1)); return false;
            }
            runtime.Use(Player); run.SpellCasts++;
            var previous = run.ActionContext;
            var independent = !playerActionOpen;
            var context = new EquipmentTriggerContext(new AttackSegment(origin, origin, 0), TriggerAttackType.None, TriggerAttackWay.None, false, false,
                aim.Target?.Buffs.Monster, spell: skill, enemyCount: activeMonsters.Count(monster => monster.Runtime.IsAlive), actor: run.Buffs, recipient: aim.Target?.Buffs, castOrigin: origin);
            if (independent) run.StartAction(context);
            playerView?.PlaySkill(skill, swing ?? (origin.x < sceneView.LogicalArea.rect.center.x ? SwordSwingDirection.LeftToRight : SwordSwingDirection.RightToLeft));
            ShowDamage((aim.Target?.Position ?? origin) + Vector2.up * 75, skill.displayName, skill.Color);
            StartCoroutine(ExecuteIndicators(aim, 1, encounterSerial));
            run.EmitEvent(TriggerType.OnSpellCast, context); ResolveQueuedAbilities(0);
            if (independent) run.CompleteAction(TriggerType.OnSpellCast, context);
            else run.SetPreparedAction(previous);
            if (IsActive && activeMonsters.All(monster => !monster.Runtime.IsAlive)) Finish(true);
            return true;
        }

        private IEnumerator ExecuteIndicators(SkillAimState confirmed, float multiplier, int serial)
        {
            PresentSkillRelease(confirmed);
            // Resolve ALL geometry and hit references once at confirmation. Moving
            // the pointer, actors, or an authored asset cannot redirect later steps.
            if (confirmed.Skill.IsActorTargeted && confirmed.Indicators.Length == 0)
            {
                var hit = confirmed.Skill.hits.Single();
                if (confirmed.Target != null) PresentSkillImpact(hit, confirmed.Target.Position);
                ApplySkillRecipients(confirmed, hit, default,
                    SkillActors().Where(actor => actor.Buffs == confirmed.Target?.Buffs).ToArray(), multiplier);
                yield break;
            }
            var indicators = confirmed.Indicators.ToArray();
            var hits = indicators.Select(area => confirmed.Skill.Hit(area.HitId)).ToArray();
            var interval = confirmed.Skill.hitInterval;
            for (var index = 0; index < indicators.Length; index++)
            {
                if (index > 0)
                {
                    var elapsed = 0f;
                    while (elapsed < interval && IsActive && Player.IsAlive && serial == encounterSerial)
                    { yield return null; if (!InputPaused) elapsed += CombatDeltaTime; }
                }
                while (InputPaused && IsActive && serial == encounterSerial) yield return null;
                if (!IsActive || !Player.IsAlive || serial != encounterSerial) yield break;
                ApplyIndicatorHit(confirmed, indicators[index], hits[index], multiplier);
                if (activeMonsters.All(monster => !monster.Runtime.IsAlive)) { Finish(true); yield break; }
            }
        }

        private void ApplyIndicatorHit(SkillAimState confirmed, ResolvedIndicator indicator, HitData hit, float multiplier)
        {
            if (hit == null) return;
            var skill = confirmed.Skill;
            var affected = skill.IsActorTargeted
                ? SkillActors().Where(actor => actor.Buffs == confirmed.Target?.Buffs).ToArray()
                : SkillActors().Where(actor => SkillTeamAllows(skill, actor) && SkillAreaContains(indicator, actor)).ToArray();
            var fx = HitFxTable.Instance?.Get(hit.hitFxType);
            if (!PresentSkillImpact(hit, skill.IsActorTargeted ? confirmed.Target.Position : indicator.Center) && !skill.IsActorTargeted)
            {
                if (indicator.Type == IndicatorType.Circle) attackLine?.ShowSpellArea(indicator.Center, indicator.Radius, skill.Color);
                else if (indicator.Type == IndicatorType.Line) attackLine?.ShowSkill(indicator.Segment, fx);
                else attackLine?.ShowIndicatorArea(indicator, skill.Color);
            }
            ApplySkillRecipients(confirmed, hit, indicator.Segment, affected, multiplier);
        }

        private void ApplySkillRecipients(SkillAimState confirmed, HitData hit, AttackSegment segment, SkillActor[] affected, float multiplier)
        {
            var skill = confirmed.Skill;
            foreach (var actor in affected)
            {
                var target = activeMonsters.FirstOrDefault(monster => monster.Runtime == actor.Buffs.Monster && monster.Runtime.IsAlive);
                var context = new EquipmentTriggerContext(segment, TriggerAttackType.None, TriggerAttackWay.None, false, target?.Runtime.IsStunned ?? false,
                    target?.Runtime, spell: skill, actor: run.Buffs, recipient: actor.Buffs, castOrigin: confirmed.Origin, rootActor: run.Buffs);
                var damage = hit.damage.Evaluate(Player, skill.element, context) * multiplier;
                if (target != null) HitSpell(target, skill, damage, segment, hit, confirmed.Origin);
                else
                {
                    var result = HitPipeline.Attack(new HitRequest(hit, actor.Buffs, damage, HitResolution.Incoming, run, run.Buffs, context));
                    if (actor.Kind == SkillActorTargets.Self && damage > 0) ShowPlayerDamage(result.Player);
                    ResolveQueuedAbilities(0);
                }
            }
        }

        private void ApplySkillHit(SpellData skill, Vector2 origin, float multiplier, BuffManager recipient = null)
        {
            var aim = BuildSkillAim(skill, origin);
            if (aim != null && skill.IsActorTargeted && recipient != null)
            {
                aim.Target = SkillActors().FirstOrDefault(actor => actor.Buffs == recipient);
                aim.Valid = aim.Target != null;
            }
            if (aim != null && aim.Valid) StartCoroutine(ExecuteIndicators(aim, multiplier, encounterSerial));
        }
    }
}
