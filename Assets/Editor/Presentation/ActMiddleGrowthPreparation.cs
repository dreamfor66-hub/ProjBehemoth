using System.IO;
using System.Linq;
using System.Collections.Generic;
using DungeonSlash;
using UnityEditor;

[InitializeOnLoad]
internal static class ActMiddleGrowthPreparation
{
    static ActMiddleGrowthPreparation()=>EditorApplication.update+=Prepare;
    internal static void Prepare()
    {
        const string folder=ActProgressionUXPreparation.Folder;
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating||File.Exists(folder+"ReferenceBuildsV2.txt"))return;
        var content=AssetDatabase.LoadAssetAtPath<GameContent>("Assets/Data/Data_GameContent_게임_콘텐츠_목록.asset");
        var budgets=AssetDatabase.FindAssets("t:ActGrowthBudget",new[]{"Assets/Data/Balance"}).Select(g=>AssetDatabase.LoadAssetAtPath<ActGrowthBudget>(AssetDatabase.GUIDToAssetPath(g))).Where(b=>b!=null&&b.act>=2).ToArray();
        if(content==null||budgets.Length<2)return;
        var sequence=new[]{ModifierKind.NormalDamage,ModifierKind.ShieldMax,ModifierKind.AttackSpeed,ModifierKind.GuardEfficiency,ModifierKind.SkillCooldownReduction,ModifierKind.NormalShieldRegen,ModifierKind.ChargeSpeed,ModifierKind.MpRegen,ModifierKind.NormalDamage,ModifierKind.ShieldMax,ModifierKind.AttackSpeed,ModifierKind.GuardEfficiency};
        var relicOrder=new[]{"EdgeCharm","MirrorShard","AegisBattery","IronFortress","GuidingWisp","ThunderWire","Executioner","ShieldEdge","ChargeWard","DistanceMomentum","GoldenTooth","AdditionalSkillSlot"};
        foreach(var budget in budgets)
        {
            var builds=new List<GrowthReferenceBuild>();
            foreach(var entry in new[]{(GrowthCheckpoint.Opening,GrowthScenario.UnderBudget,(budget.act-1)*6,budget.act-1,100f),
                (GrowthCheckpoint.Opening,GrowthScenario.Required,(budget.act-1)*11,(budget.act-1)*4,100f),
                (GrowthCheckpoint.Middle,GrowthScenario.Required,(budget.act-1)*11+5,(budget.act-1)*4+2,75f),
                (GrowthCheckpoint.PreBoss,GrowthScenario.Required,budget.act*11,budget.act*4,55f)})
            {
                var counts=new Dictionary<PerkData,int>();
                for(var i=0;i<entry.Item3;i++)
                {
                    bool Available(PerkData perk)=>perk!=null&&!perk.excludedCharacters.Contains(CharacterKind.Warrior)&&(perk.scope==RelicScope.Shared||perk.exclusiveCharacter==CharacterKind.Warrior)&&(!counts.ContainsKey(perk)||counts[perk]<perk.maxStacks);
                    var chosen=content.perks.FirstOrDefault(perk=>Available(perk)&&perk.modifiers.Any(m=>m.kind==sequence[i%sequence.Length]));
                    if(chosen==null)chosen=content.perks.First(perk=>Available(perk)&&perk.modifiers.Any(m=>m.kind==ModifierKind.NormalShieldRegen));
                    counts.TryGetValue(chosen,out var stacks);counts[chosen]=stacks+1;
                }
                var build=new GrowthReferenceBuild{label=$"{budget.act}막 {entry.Item1} {entry.Item2} / 실제 퍽{entry.Item3}",checkpoint=entry.Item1,scenario=entry.Item2,fatigue=entry.Item5,
                    acquisitionBasis="MainGameScene 콘텐츠의 전사 획득 가능 퍽만 사용. 막당 퍽 10~12개/유물 3~4개 기회의 전체 탐색 경로 가정. 초반/중반/보스 전 100/75/55 피로. 고정된 획득 선택이며 최적 조합/모든 런을 대표하지 않음.",
                    perks=counts.Select(p=>new GrowthPerkGrant{perk=p.Key,stacks=p.Value,fromEvent=true}).ToList(),
                    relics=relicOrder.Take(entry.Item4).Select(id=>content.equipment.Single(e=>e.id==id)).ToList()};
                var levels=System.Math.Max(1,entry.Item3-(budget.act-1)*3);
                build.experience=Enumerable.Range(1,levels).Sum(l=>content.progressionSettings.RequirementForLevel(l));builds.Add(build);
            }
            budget.referenceBuilds=builds;EditorUtility.SetDirty(budget);
        }
        AssetDatabase.SaveAssets();File.WriteAllText(folder+"ReferenceBuildsV2.txt","Main content / eligible Warrior perks / capped stacks / 4 checkpoints per act\n");
        File.WriteAllText(folder+"MiddleBuildInstalled.txt","v2\n");
    }
}
