using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace DungeonSlash
{
    public sealed class SkillActor
    {
        public BuffManager Buffs;
        public Image Painting;
        public Vector2 Position;
        public Rect Bounds;
        public SkillActorTargets Kind;
    }

    public sealed class SkillAimState
    {
        public SpellData Skill;
        public Vector2 Origin;
        public ResolvedIndicator[] Indicators = System.Array.Empty<ResolvedIndicator>();
        public AttackSegment Segment => Indicators.Length > 0 ? Indicators[0].Segment : default;
        public SkillActor Target;
        public SkillActor[] Affected = System.Array.Empty<SkillActor>();
        public bool Valid, Ready;
    }

    public sealed partial class CombatController
    {
        private readonly Dictionary<CompanionData, BuffManager> companionBuffs = new();
        public BuffManager CompanionBuffs(CompanionData companion)
        {
            if (!companionBuffs.TryGetValue(companion, out var buffs))
                companionBuffs[companion] = buffs = new BuffManager(run, companion: companion);
            return buffs;
        }

        private IEnumerable<SkillActor> SkillActors()
        {
            if (Player != null && Player.IsAlive)
            {
                var bounds = SkillActorPainting.VisibleBounds(playerView?.Painting, sceneView.LogicalArea);
                yield return new SkillActor { Buffs = run.Buffs, Painting = playerView?.Painting, Bounds = bounds, Position = bounds.center, Kind = SkillActorTargets.Self };
            }
            foreach (var pair in companionViews)
                if (pair.Value != null && pair.Value.body != null && run.HasCompanion(pair.Key))
                {
                    var painting = pair.Value.body.GetComponent<Image>();
                    var bounds = SkillActorPainting.VisibleBounds(painting, sceneView.LogicalArea);
                    yield return new SkillActor { Buffs = CompanionBuffs(pair.Key), Painting = painting, Bounds = bounds,
                        Position = bounds.center, Kind = SkillActorTargets.Companions };
                }
            foreach (var monster in activeMonsters.Where(item => item.Runtime.IsAlive))
                yield return new SkillActor { Buffs = monster.Runtime.Buffs, Painting = monster.View?.Painting, Position = monster.Position, Kind = SkillActorTargets.Enemies };
        }

        private bool SkillActorContains(SkillActor actor, Vector2 point)
        {
            if (actor.Buffs.Monster != null)
            {
                var monster = activeMonsters.FirstOrDefault(item => item.Runtime == actor.Buffs.Monster);
                return monster != null && monster.Runtime.Data.IntersectsBody(new AttackSegment(point, point, 0), monster.Position, monster.VisualScale);
            }
            return SkillActorPainting.Contains(actor.Painting, sceneView.LogicalArea, point);
        }

        private static bool SkillTeamAllows(SpellData skill, SkillActor actor) => skill.allegiance == SkillAllegiance.Offensive
            ? actor.Kind == SkillActorTargets.Enemies : actor.Kind != SkillActorTargets.Enemies;

        private bool SkillAreaContains(ResolvedIndicator indicator, SkillActor actor)
        {
            if (actor.Buffs.Monster != null)
            {
                var monster = activeMonsters.First(item => item.Runtime == actor.Buffs.Monster);
                return monster.Runtime.Data.BodyShapes(monster.Position, monster.VisualScale).Any(shape => indicator.Intersects(shape));
            }
            return actor.Bounds.width > 0 && actor.Bounds.height > 0 && indicator.Intersects(actor.Bounds);
        }

        public SkillAimState BuildSkillAim(SpellData skill, Vector2 origin)
        {
            if (skill == null || sceneView == null || Player == null || run == null) return null;
            var aim = new SkillAimState { Skill = skill, Origin = origin };
            if (!skill.TryValidate(out _)) return aim;
            aim.Indicators = skill.indicators.Select(area => area.Resolve(origin)).ToArray();
            aim.Ready = IsActive && !InputPaused && Player.IsAlive && !Player.HoldingGuard && skill.CanUse(Player.Data.character)
                && run.RuntimeFor(skill) is { Cooldown: <= 0 } && Player.CurrentMp >= skill.mpCost;
            if (!sceneView.LogicalArea.rect.Contains(origin)) return aim;
            var actors = SkillActors().ToArray();
            if (skill.IsActorTargeted)
            {
                aim.Target = actors.Where(actor => (skill.actorTargets & actor.Kind) != 0 && SkillActorContains(actor, origin))
                    .OrderBy(actor => actor.Kind == SkillActorTargets.Companions ? 0 : actor.Kind == SkillActorTargets.Enemies ? 1 : 2)
                    .ThenBy(actor => Vector2.SqrMagnitude(actor.Position - origin)).FirstOrDefault();
                aim.Valid = aim.Target != null;
                if (aim.Valid) aim.Affected = new[] { aim.Target };
            }
            else
            {
                aim.Valid = true;
                aim.Affected = actors.Where(actor => SkillTeamAllows(skill, actor) && aim.Indicators.Any(area => SkillAreaContains(area, actor))).ToArray();
            }
            return aim;
        }

        private void ApplyActorActivation(EquipmentActivation activation)
        {
            var actor = activation.Context.Actor;
            var recipient = activation.Context.Recipient;
            if (recipient == null) return;
            var effect = activation.Effect;
            var recipients = new[] { recipient };
            if (effect.targets is AbilityTarget.AllEnemies or AbilityTarget.OtherEnemies)
            {
                var enemyActor = actor?.Monster != null;
                recipients = SkillActors().Where(item => enemyActor ? item.Kind != SkillActorTargets.Enemies : item.Kind == SkillActorTargets.Enemies)
                    .Select(item => item.Buffs).Where(item => effect.targets != AbilityTarget.OtherEnemies || item != recipient).ToArray();
            }
            foreach (var target in recipients)
            {
                var value = run.EffectValue(effect, activation.Context);
                switch (effect.effectType)
                {
                    case EffectType.AddBuff:
                        if (run.CanApplyBuff(effect.buff, activation.Context)) target.Add(effect.buff, Mathf.Max(0, value), run, activation.Source, context: activation.Context);
                        break;
                    case EffectType.RemoveBuff: target.Remove(effect.buff, effect.buffTag); break;
                    case EffectType.Cleanse: target.Cleanse(); break;
                    case EffectType.ChangeBuffStack: case EffectType.SetBuffStack:
                        target.ChangeStack(effect.buff, value, effect.effectType == EffectType.SetBuffStack, run, activation.Source); break;
                    case EffectType.Heal:
                        if (target.Monster != null) target.Monster.Heal(value);
                        else if (target.Companion == null) Player.Heal(value);
                        break;
                    case EffectType.ElementDamage: case EffectType.Damage:
                        if (effect.effectType == EffectType.ElementDamage) value *= Player.ElementMultiplier(effect.element);
                        if (target.Monster != null)
                        {
                            var monster = activeMonsters.FirstOrDefault(item => item.Runtime == target.Monster);
                            if (monster != null && monster.Runtime.IsAlive) DealMagic(monster, effect.AttackHit, value, AbilityColor(effect.element), activation.Context);
                        }
                        else if (target.Companion == null && Player.IsAlive)
                        {
                            // An enchantment on an enemy benefits that enemy and its
                            // extra damage respects the player's current guard.
                            var result = HitPipeline.Attack(new HitRequest(effect.AttackHit, target, value, HitResolution.Incoming, run, actor, activation.Context)).Player;
                            ShowPlayerDamage(result);
                        }
                        break;
                    case EffectType.ApplyStatus:
                        var status = CombatStatusCatalog.Instance?.Get(effect.status);
                        if (status != null) target.Add(status, Mathf.Max(1, Mathf.RoundToInt(value)), run, activation.Source,
                            effect.status is StatusKind.Poison or StatusKind.Burn ? effect.statusDamage : 1,
                            duration: effect.effectTime > 0 ? effect.effectTime : -1, maximumStacks: effect.statusCap);
                        break;
                    default:
                        if (target == run.Buffs) run.ApplyAbilityEffect(effect, activation.Context, activation.BuffKey);
                        break;
                }
                target.UpdateState(0);
            }
        }

        private void NotifyCompanionHit(EquipmentActivation activation, ActiveMonster target, float damage)
        {
            if (activation.Source == null || damage <= 0) return;
            foreach (var companion in activation.Source.abilities.SelectMany(unit => unit.effects).Where(effect => effect.effectType == EffectType.SummonCompanion && effect.companion != null).Select(effect => effect.companion).Distinct())
            {
                var buffs = CompanionBuffs(companion);
                buffs.Dispatch(TriggerType.OnDealtHit, activation.Context.WithDamage(damage).WithActor(buffs, target.Runtime.Buffs));
            }
        }
    }
}
