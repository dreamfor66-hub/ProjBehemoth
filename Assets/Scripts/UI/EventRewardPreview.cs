using System.Collections.Generic;
using System.Linq;

namespace DungeonSlash
{
    public sealed partial class GameFlowController
    {
        private string PreviewEventRewards(RandomEventData story, EventOption option, int depth=0)
            =>PreviewEventRewardPath(story,option,depth,new HashSet<int>{story.pages.FindIndex(p=>p.options.Contains(option))});
        private string PreviewEventRewardPath(RandomEventData story,EventOption option,int depth,HashSet<int> visited)
        {
            var lines=new List<string>(); var run=runController.State;
            if(option.hostility==EventHostility.Plunder)
            {
                lines.Add(GameText.Get("ui.event.infamy.plundered"));
                lines.Add(PreviewEventRewardPath(story,new EventOption{effects=CollectPlunderLoot(story,option)},depth,visited));
                lines.AddRange(PlunderSpells(story).Select(s=>RunExpansionView.SpellDetails(s,run.Player)));
                return string.Join("\n\n",lines);
            }
            void Item(EquipmentData item){if(item!=null)lines.Add(item.displayName+"\n"+item.description);}
            foreach(var effect in option.effects)
            {
                if(effect.kind==EventEffectKind.RandomSharedRelic)Item(runController.GetRelicChoices(run.Seed,StableHash(story.id,run.SeenEvents.Count*997)).FirstOrDefault());
                if(effect.kind==EventEffectKind.Potion)Item(runController.GetPotionDrop(run.Seed,run.SeenEvents.Count));
                if(effect.relic!=null)Item(effect.relic);
                if(effect.perk!=null)lines.Add(effect.perk.displayName+"\n"+effect.perk.description);
                if(effect.spell!=null)lines.Add(RunExpansionView.SpellDetails(effect.spell,run.Player));
                if(effect.kind==EventEffectKind.SpellChoice)
                {
                    var pool=effect.spellPool.Count>0?effect.spellPool:content.spells;
                    var random=new System.Random(StableHash(story.id,run.Seed+run.SeenEvents.Count*7919));
                    lines.Add(GameText.Get("ui.event.preview.choose"));
                    lines.AddRange(pool.Where(s=>run.MagicIntroduced&&s!=null&&s.CanUse(run.Player.Data.character)&&s.tier<2&&run.RuntimeFor(s)==null)
                        .Distinct().OrderBy(_=>random.Next()).Take(System.Math.Max(1,effect.spellChoiceCount)).Select(s=>RunExpansionView.SpellDetails(s,run.Player)));
                }
                if(effect.kind==EventEffectKind.PerkChoice)
                    lines.AddRange(runController.Perks.GetChoices(run,run.Seed+run.SeenEvents.Count*997).Select(p=>p.displayName+"\n"+p.description));
                if(effect.kind==EventEffectKind.SharedRelicChoice||effect.kind==EventEffectKind.ExclusiveChoice)
                    foreach(var item in effect.kind==EventEffectKind.ExclusiveChoice?runController.GetExclusiveChoices(run.Seed+run.SeenEvents.Count*577):runController.GetRelicChoices(run.Seed,run.SeenEvents.Count*997))Item(item);
            }
            if(option.nextPage>=0&&depth<2&&option.nextPage<story.pages.Count&&!visited.Contains(option.nextPage))
            {
                var path=new HashSet<int>(visited){option.nextPage};
                foreach(var next in story.pages[option.nextPage].options)
                {var preview=PreviewEventRewardPath(story,next,depth+1,path);if(!string.IsNullOrWhiteSpace(preview))lines.Add(next.title+"\n"+preview);}
            }
            return string.Join("\n\n",lines.Distinct());
        }
    }
}
