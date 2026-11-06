using System;
using UnityEngine;

namespace DungeonSlash
{
    public enum HitResolution { PlayerScaled, Raw, Incoming, Environmental }

    public readonly struct HitRequest
    {
        public readonly HitData Hit;
        public readonly BuffManager Actor, Recipient, RootActor;
        public readonly RunState Run;
        public readonly EquipmentTriggerContext Context;
        public readonly float Damage, GuardDamage;
        public readonly HitResolution Resolution;
        public readonly bool Apply, Guardable, ApplyBuffs;
        public readonly System.Random Random;
        public HitRequest(HitData hit, BuffManager recipient, float damage, HitResolution resolution = HitResolution.PlayerScaled,
            RunState run = null, BuffManager actor = null, EquipmentTriggerContext context = default, System.Random random = null,
            bool apply = true, float guardDamage = -1, bool guardable = true, bool applyBuffs = true)
        {
            Hit = hit; Recipient = recipient; Damage = damage; Resolution = resolution; Run = run ?? actor?.Run ?? recipient?.Run;
            Actor = actor ?? context.Actor ?? Run?.Buffs; Context = context; Random = random; Apply = apply; Guardable = guardable; ApplyBuffs = applyBuffs;
            RootActor = context.RootActor ?? context.Buff?.RootActor ?? Actor;
            GuardDamage = guardDamage >= 0 ? guardDamage : hit?.damage?.guardAmount >= 0 ? hit.damage.guardAmount : damage;
        }
    }

    public readonly struct HitResult
    {
        public readonly float Damage;
        public readonly MonsterDamageResult Monster;
        public readonly DamageResult Player;
        public readonly bool Applied;
        internal HitResult(float damage, MonsterDamageResult monster, DamageResult player, bool applied)
        { Damage = damage; Monster = monster; Player = player; Applied = applied; }
    }

    // Every real attack ends here. A target-only hit has no Indicator at all;
    // area systems first find recipients with their resolved Indicator geometry.
    // Trigger/weak-point orchestration remains at its existing call sites.
    public static class HitPipeline
    {
        static readonly DamageResolver resolver = new();
        public static HitResult Attack(in HitRequest request)
        {
            if (request.Hit == null) throw new ArgumentNullException(nameof(request.Hit));
            var owner = request.Recipient;
            if (owner == null || owner.Monster != null && !owner.Monster.IsAlive || owner.Monster == null && owner.Companion == null && owner.Run?.Player.IsAlive != true) return default;
            var amount = Mathf.Max(0, request.Damage);
            MonsterDamageResult monster = default; DamageResult player = default;
            if (owner.Monster != null)
            {
                if (request.Resolution == HitResolution.PlayerScaled && request.Run?.Player != null)
                    monster = resolver.ResolveMonster(owner.Monster, amount, request.Run.Player, request.Random ?? new System.Random(1), request.Apply);
                else
                {
                    if (request.Apply) owner.Monster.TakeDamage(amount);
                    monster = new MonsterDamageResult(amount, false, owner.Monster.IsStunned);
                }
                amount = monster.Damage;
            }
            else if (owner.Companion == null && request.Apply)
            {
                player = request.Resolution == HitResolution.Environmental
                    ? owner.Run.Player.ApplyEnvironmentalDamage(amount)
                    : owner.Run.Player.ReceiveDamage(new DamageRequest(DamageType.MonsterAttack, amount, request.GuardDamage, request.Guardable, request.Actor?.Monster));
                amount = player.HpDamage;
            }
            else amount = 0;
            var result = new HitResult(amount, monster, player, request.Apply);
            if (request.Apply)
            {
                var context = request.Context.WithDamage(amount).WithActor(request.Actor, owner).WithRoot(request.RootActor);
                request.Run?.NotifyHitResolved(request.Hit, context);
                if (request.ApplyBuffs) ApplyBuffs(request.Hit, owner, request.Run, context);
            }
            return result;
        }

        public static void ApplyBuffs(HitData hit, BuffManager recipient, RunState run, EquipmentTriggerContext context)
        {
            if (hit == null || hit.hitApplyBuff == null || hit.hitApplyBuff.Count == 0 || recipient == null || recipient.Monster != null && !recipient.Monster.IsAlive) return;
            foreach (var buff in hit.hitApplyBuff)
                if (buff != null && (run == null || run.CanApplyBuff(buff, context))) recipient.Add(buff, root: run, context: context, rootActor: context.RootActor ?? context.Actor);
            recipient.Tick(0);
        }
    }
}
