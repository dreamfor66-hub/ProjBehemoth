using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DungeonSlash
{
    public sealed partial class GameFlowController
    {
        private bool TryNpcInfamyReaction(DungeonRoom room,RandomEventData story)
        {
            var run=runController.State;
            if(story==null||story.encounterKind!=EventEncounterKind.Person||run.NpcInfamy<=0||room.IsCleared)return false;
            var key=dungeonController.Floor+":"+room.RoomId;
            if(!run.InfamyObservedRooms.Add(key))return false;
            var fear=Mathf.Min(.7f,run.NpcInfamy*.18f);
            if(new System.Random(StableHash(story.id,run.Seed+room.RoomId*3571)).NextDouble()>=fear)return false;
            room.IsCleared=true;room.ObjectRemoved=true;
            expansionView.ShowMessage(story.displayName,GameText.Get("ui.event.infamy.fled"),AfterRoomResolution);
            return true;
        }
        private IEnumerable<EventEffect> PlunderSources(RandomEventData story)=>story.options.Concat(story.pages.SelectMany(p=>p.options)).Where(o=>o.hostility!=EventHostility.Plunder).SelectMany(o=>o.effects);
        private IEnumerable<SpellData> PlunderSpells(RandomEventData story)
        {
            var source=PlunderSources(story).ToArray();var run=runController.State;
            return source.Where(e=>e.spell!=null).Select(e=>e.spell).Concat(source.Where(e=>e.kind==EventEffectKind.SpellChoice)
                .SelectMany(e=>(e.spellPool.Count>0?e.spellPool:content.spells).Where(s=>s!=null&&s.tier<2)))
                .Where(s=>s!=null&&s.CanUse(run.Player.Data.character)).Distinct();
        }
        private List<EventEffect> CollectPlunderLoot(RandomEventData story,EventOption choice)
        {
            var run=runController.State;var source=PlunderSources(story).ToArray();
            var loot=new List<EventEffect>();
            var gold=source.Concat(choice.effects).Where(e=>e.kind==EventEffectKind.Gold).Select(e=>e.amount).DefaultIfEmpty(0).Max();
            loot.Add(new EventEffect{kind=EventEffectKind.Gold,amount=Mathf.Max(0,gold)+story.plunderBonusGold});
            loot.AddRange(choice.effects.Where(e=>e.kind==EventEffectKind.SetFlag||e.kind==EventEffectKind.RemoveFlag));
            foreach(var relic in source.Where(e=>e.kind==EventEffectKind.Relic).Select(e=>e.relic).Where(r=>r!=null).Distinct())
                loot.Add(new EventEffect{kind=EventEffectKind.Relic,relic=relic});
            foreach(var effect in source.Where(e=>e.kind==EventEffectKind.Stat&&e.amount>0)
                .GroupBy(e=>e.stat).Select(g=>g.OrderByDescending(e=>e.amount).First()))loot.Add(effect);
            if(source.Any(e=>e.kind==EventEffectKind.Heal))loot.Add(new EventEffect{kind=EventEffectKind.Heal,amount=source.Where(e=>e.kind==EventEffectKind.Heal).Max(e=>e.amount)});
            if(source.Any(e=>e.kind==EventEffectKind.PerkChoice))
                loot.AddRange(runController.Perks.GetChoices(run,run.Seed+run.SeenEvents.Count*997).Select(p=>new EventEffect{kind=EventEffectKind.Perk,perk=p}));
            foreach(var kind in new[]{EventEffectKind.SharedRelicChoice,EventEffectKind.ExclusiveChoice})
                if(source.Any(e=>e.kind==kind))loot.AddRange((kind==EventEffectKind.ExclusiveChoice?runController.GetExclusiveChoices(run.Seed+run.SeenEvents.Count*577):runController.GetRelicChoices(run.Seed,run.SeenEvents.Count*997)).Select(r=>new EventEffect{kind=EventEffectKind.Relic,relic=r}));
            if(source.Any(e=>e.kind==EventEffectKind.RandomSharedRelic))
            {
                var found=runController.GetRelicChoices(run.Seed,StableHash(story.id,run.SeenEvents.Count*997)).FirstOrDefault();
                if(found!=null&&!loot.Any(e=>e.relic==found))loot.Add(new EventEffect{kind=EventEffectKind.Relic,relic=found});
            }
            foreach(var kind in new[]{EventEffectKind.Potion})
                if(source.Any(e=>e.kind==kind))loot.Add(new EventEffect{kind=kind});
            return loot;
        }
        private void PlunderNpc(DungeonRoom room,RandomEventData story,EventOption choice)
        {
            var run=runController.State;var loot=CollectPlunderLoot(story,choice);var spells=PlunderSpells(story).ToArray();
            run.CommitNpcMurder();activeEvent=story;activeStoryIllustration=story.illustration;
            room.IsCleared=true;room.ObjectRemoved=true;room.StoryInvestigated=true;
            foreach(var spell in spells)run.RememberSpell(spell);
            var messages=new List<string>{GameText.Get("ui.event.infamy.plundered")};
            messages.AddRange(spells.Where(s=>s!=null&&s.CanUse(run.Player.Data.character)).Distinct().Select(s=>GameText.Format("ui.event.learnedspell",s.displayName)));
            ApplyEventEffects(story,loot,0,messages);
        }
    }
}
