#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using DungeonSlash;
using UnityEditor;
using UnityEngine;

public sealed class ActProgressionBalanceLiveProbe:MonoBehaviour
{
    const string Folder="Docs/Production/ActProgressionUX-2026-11-07/";
    CombatController combat;RunController run;CombatSceneView scene;float previousScale;bool background;
    void Awake(){previousScale=Time.timeScale;background=Application.runInBackground;Application.runInBackground=true;}
    void OnDestroy(){Time.timeScale=previousScale;Application.runInBackground=background;}
    bool middleOnly;string mode;
    public void Run(string requested="balance"){mode=requested;middleOnly=requested=="middle";StartCoroutine(Matrix());}
    Vector2 Position(MonsterRuntime enemy)
    {
        var all=(IEnumerable)typeof(CombatController).GetField("activeMonsters",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(combat);
        foreach(var entry in all)if(ReferenceEquals(entry.GetType().GetProperty("Runtime").GetValue(entry),enemy))return(Vector2)entry.GetType().GetProperty("Position").GetValue(entry);
        return Vector2.zero;
    }
    AttackSegment Sweep(MonsterRuntime target,bool weak)
    {
        var points=target.WeakPoints.Where(p=>!p.IsDestroyed&&!p.IsOptional).ToArray();
        if(weak&&points.Length>0)
        {
            var options=new List<AttackSegment>();
            foreach(var a in points)foreach(var b in points)
            {var direction=a==b?Vector2.right:(b.HitShape.Center-a.HitShape.Center).normalized;options.Add(new AttackSegment(a.HitShape.Center-direction*45,b.HitShape.Center+direction*45,combat.Player.SegmentWidth));}
            return options.OrderByDescending(s=>WeakPointHitResolver.Resolve(s,points).Count()).First();
        }
        var center=Position(target);var direction2=target.IsDirectionalGuardActive&&
            (target.Data.GetAttack(MonsterAttackType.Normal).combatMechanics.directionalGuard.breakByAttackWay&TriggerAttackWayFilter.Horizontal)==0?Vector2.up:Vector2.right;
        return new AttackSegment(center-direction2*250,center+direction2*250,combat.Player.SegmentWidth);
    }
    IEnumerator Matrix()
    {
        File.Delete(Folder+"BalanceLive.txt");
        var output=Folder+(middleOnly?"Balance-Middle.tsv":mode=="b3"?"Balance-B3.tsv":"BalanceTelemetry.tsv");File.WriteAllText(output,"act\tbuild\tencounter\tperks\trelics\tseconds\thpLost\tminGuard\tguardDuty\toffenseSeconds\tbreaks\tcasts\tresult\n");
        yield return null;yield return null;
        var flow=FindFirstObjectByType<GameFlowController>();flow.StartNewRun();yield return null;flow.StopAllCoroutines();flow.enabled=false;
        combat=FindFirstObjectByType<CombatController>();run=FindFirstObjectByType<RunController>();scene=FindFirstObjectByType<CombatSceneView>();
        typeof(CombatController).GetField("Completed",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(combat,null);
        FindFirstObjectByType<CombatInputController>().enabled=false;
        FindFirstObjectByType<ArcadeHudController>()?.Close();FindFirstObjectByType<RunExpansionView>().HideModal();FindFirstObjectByType<DungeonController>().HideNavigation();
        RunSession.SelectedCharacter=combat.Content.characters.First(c=>c.character==CharacterKind.Warrior);Time.timeScale=2;
        var budgets=AssetDatabase.FindAssets("t:ActGrowthBudget",new[]{"Assets/Data/Balance"}).Select(g=>AssetDatabase.LoadAssetAtPath<ActGrowthBudget>(AssetDatabase.GUIDToAssetPath(g))).Where(b=>b.act>=2&&(mode!="b3"||b.act==3)).OrderBy(b=>b.act);
        foreach(var budget in budgets)
        {
            var encounters=budget.stage.earlyCombats.Take(1).Concat(budget.stage.hardCombats.Where(e=>e.members.Count==2).Take(1)).Concat(budget.stage.bosses.Take(1)).Distinct();
            if(middleOnly)encounters=budget.stage.hardCombats.Where(e=>e.members.Count==2).Take(1);
            if(mode=="b3")encounters=budget.stage.earlyCombats.Take(1).Concat(budget.stage.hardCombats.Where(e=>e.members.Count==2).Take(1));
            foreach(var encounter in encounters)foreach(var build in budget.referenceBuilds.Where(b=>!middleOnly||b.checkpoint==GrowthCheckpoint.Middle))
            {
                combat.ResetEncounter();run.BeginRun();run.State.Seed=11072026;UnityEngine.Random.InitState(11072026);run.State.CurrentAct=budget.act;build.Apply(run.State);
                if(run.State.ActivePerks.Sum(p=>p.StackCount)!=build.perks.Sum(p=>p.stacks))
                    throw new InvalidOperationException("Reference build did not apply every authored perk: "+build.label);
                var graph=FindFirstObjectByType<DungeonController>().State.Graph;run.State.Fatigue.BeginFloor(combat.Content.fatigue,graph,budget.act);
                while(run.State.Fatigue.Value>build.fatigue)run.State.Fatigue.Step();
                combat.PrepareFixedEncounter(run.State,encounter,budget.act);combat.BeginPreparedCombat();
                float elapsed=0,lost=0,lastHp=combat.Player.CurrentHp,minGuard=combat.Player.ShieldCurrent,guardTime=0,offenseTime=0,charge=0;
                var stunned=new HashSet<MonsterRuntime>();int breaks=0;
                while(combat.IsActive&&combat.Player.IsAlive&&combat.Enemies.Any(e=>e.IsAlive)&&elapsed<120)
                {
                    var dt=Time.deltaTime;elapsed+=dt;var enemies=combat.Enemies.Where(e=>e.IsAlive).ToArray();
                    var guard=enemies.Any(e=>(e.State is MonsterState.Attacking or MonsterState.Charging)&&e.StateTimer<.22f);
                    combat.Player.TrySetGuard(guard);if(guard)guardTime+=dt;else offenseTime+=dt;
                    if(combat.Player.CurrentHp<lastHp)lost+=lastHp-combat.Player.CurrentHp;lastHp=combat.Player.CurrentHp;minGuard=Mathf.Min(minGuard,combat.Player.ShieldCurrent);
                    foreach(var e in enemies){if(e.IsStunned&&stunned.Add(e))breaks++;if(!e.IsStunned)stunned.Remove(e);}
                    if(!guard&&combat.Player.CanNormalAttack())
                    {
                        var target=enemies.Where(e=>e.State==MonsterState.Charging&&e.WeakPoints.Any(p=>!p.IsDestroyed&&!p.IsOptional)).OrderBy(e=>e.StateTimer).FirstOrDefault();
                        if(target!=null){charge+=dt;if(charge>=combat.Player.CurrentChargeDuration){combat.ExecuteAttack(Sweep(target,true),true);charge=0;}}
                        else
                        {
                            charge=0;target=enemies.OrderBy(e=>e.CurrentHp).First();
                            var skill=run.State.Spellbook.FirstOrDefault(s=>s.Cooldown<=0&&s.Data.mpCost<=combat.Player.CurrentMp);
                            if(skill!=null){run.State.SelectSkill(Enumerable.Range(0,run.State.SkillSlotCapacity).FirstOrDefault(i=>run.State.SkillAt(i)==skill.Data));combat.TryCastSpell((SwipeDirection)run.State.SelectedSkillIndex,0,Sweep(target,false));}
                            else combat.ExecuteAttack(Sweep(target,false),false);
                        }
                    }
                    yield return null;
                }
                if(combat.Player.CurrentHp<lastHp)lost+=lastHp-combat.Player.CurrentHp;
                var result=combat.Enemies.All(e=>!e.IsAlive)?"won":combat.Player.IsAlive?"timeout":"lost";
                File.AppendAllText(output,$"{budget.act}\t{build.label}\t{encounter.name}\t{build.perks.Sum(p=>p.stacks)}\t{build.relics.Count}\t{elapsed:F2}\t{lost:F2}\t{minGuard:F2}\t{guardTime/Mathf.Max(.01f,elapsed):F3}\t{offenseTime:F2}\t{breaks}\t{run.State.SpellCasts}\t{result}\n");
                yield return null;
            }
        }
        File.WriteAllText(Folder+"BalanceLive.txt","COMPLETE: deterministic saved reward builds, production combat ticks/hits/guard/skills; mechanical ceiling, subjective/device feel pending.\n");
        EditorApplication.isPlaying=false;
    }
}
#endif
