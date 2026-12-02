using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using DungeonSlash;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
internal static class ActProgressionBalancePreparation
{
    const string Folder=ActProgressionUXPreparation.Folder;
    static ActProgressionBalancePreparation()=>EditorApplication.update+=Poll;
    static void Poll()
    {
        if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(Folder+"BalanceReady.txt")||File.Exists(Folder+"BalanceInstalled.txt"))return;
        try{Install();File.WriteAllText(Folder+"BalanceInstalled.txt","v1\n");}
        catch(Exception e){File.WriteAllText(Folder+"BalanceError.txt",e.ToString());Debug.LogException(e);}
    }
    static T[] All<T>()where T:UnityEngine.Object=>AssetDatabase.FindAssets("t:"+typeof(T).Name,new[]{"Assets/Data"}).Select(g=>AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(g))).ToArray();
    static EquipmentAbility Trigger(TriggerType type,int count,TriggerAttackTypeFilter filter,params EquipmentEffect[] effects)=>new()
    {trigger=new EquipmentTrigger{triggerType=type,triggerCount=count,chancePercent=100,triggerAttackTypeFilter=filter,triggerAttackWayFilter=TriggerAttackWayFilter.All,resetCountEachCombat=true},effects=effects.ToList()};
    static EquipmentEffect Effect(EffectType type,float amount)=>new(){effectType=type,effectMagnitude=amount,effectCount=1};
    static void Install()
    {
        var items=All<EquipmentData>();var log=new StringBuilder();
        EquipmentData Item(string id)=>items.Single(e=>e.id==id);
        void Save(EquipmentData item){EditorUtility.SetDirty(item);BehemothTextEditor.SyncAsset(item);log.AppendLine(item.displayName+": "+item.description);}
        var edge=Item("EdgeCharm");edge.abilities.Clear();
        edge.abilities.Add(Trigger(TriggerType.OnHit,3,TriggerAttackTypeFilter.NormalAttack,Effect(EffectType.ReduceSpellCooldown,1.5f),Effect(EffectType.RestoreMp,2)));
        edge.description="일반공격을 3회 적중할 때마다 모든 스킬의 남은 쿨타임을 1.5초 줄이고 MP를 2 회복합니다. 추가타는 횟수에 포함하지 않습니다.";Save(edge);
        var wire=Item("ThunderWire");
        wire.abilities.Add(Trigger(TriggerType.OnSpellCast,1,TriggerAttackTypeFilter.All,Effect(EffectType.RestoreGuard,12)));
        wire.description="일반 베기 피해 +20%, 공격 재사용 대기시간 -12%. 스킬을 사용할 때마다 가드게이지를 12 회복합니다.";Save(wire);
        var battery=Item("AegisBattery");
        battery.abilities.Add(Trigger(TriggerType.OnGuard,3,TriggerAttackTypeFilter.All,Effect(EffectType.RestoreMp,4),Effect(EffectType.ReduceSpellCooldown,2)));
        battery.description="최대 가드게이지 +25. 가드에 3회 성공할 때마다 MP를 4 회복하고 모든 스킬의 남은 쿨타임을 2초 줄입니다.";Save(battery);
        var execution=Item("Executioner");
        execution.abilities.Add(Trigger(TriggerType.OnWeakPointBreak,1,TriggerAttackTypeFilter.All,Effect(EffectType.RestoreMp,4),Effect(EffectType.ReduceSpellCooldown,3)));
        execution.description="기절한 대상에게 무기 피해 +35%. 약점을 파괴할 때마다 MP를 4 회복하고 모든 스킬의 남은 쿨타임을 3초 줄입니다.";Save(execution);
        var wisp=Item("GuidingWisp");
        foreach(var ability in wisp.abilities)for(var i=0;i<ability.effects.Count;i++)
        {var effect=ability.effects[i];if(effect.IsAttack){effect.hit??=new HitData();effect.hit.damage=new HitDamage{basis=DamageBasis.Formula,scale=EffectScale.NormalWeapon,scaleRatio=.55f};ability.effects[i]=effect;}}
        wisp.description="차지 적중과 스킬 발동에 위습이 일반 무기 피해의 55%만큼 추가 공격합니다. 무기 성장이 위습의 피해도 강화합니다.";Save(wisp);
        var oath=Item("PilgrimOath");oath.abilities.Clear();
        oath.abilities.Add(Trigger(TriggerType.OnGuard,3,TriggerAttackTypeFilter.All,Effect(EffectType.RestoreGuard,18),Effect(EffectType.RestoreMp,4)));
        oath.description="가드에 3회 성공할 때마다 가드게이지를 18, MP를 4 회복합니다. 순례자의 인연을 증명합니다.";Save(oath);
        var bottle=Item("StormBottle");
        foreach(var ability in bottle.abilities)for(var i=0;i<ability.effects.Count;i++)
        {var effect=ability.effects[i];if(effect.IsAttack){effect.hit??=new HitData();effect.hit.damage=new HitDamage{basis=DamageBasis.Formula,amount=8,scale=EffectScale.NormalWeapon,scaleRatio=.35f};ability.effects[i]=effect;}}
        bottle.abilities.Add(Trigger(TriggerType.OnWeakPointBreak,1,TriggerAttackTypeFilter.All,Effect(EffectType.RestoreMp,4)));
        bottle.description="차지 적중에 번개 피해 8 + 일반 무기 피해의 35%를 추가합니다. 약점을 파괴할 때마다 MP를 4 회복합니다. 번개 피해 증가가 적용됩니다.";Save(bottle);
        var shard=Item("MirrorShard");
        shard.abilities.Add(Trigger(TriggerType.OnHit,4,TriggerAttackTypeFilter.NormalAttack|TriggerAttackTypeFilter.ChargeAttack,Effect(EffectType.ReduceSpellCooldown,2)));
        shard.description="매 4번째 무기 적중에 피해 40%를 추가하고 모든 스킬의 남은 쿨타임을 2초 줄입니다. 추가타는 횟수에 포함하지 않습니다.";Save(shard);
        File.WriteAllText(Folder+"RelicChanges.txt",log.ToString());
        ActMiddleGrowthPreparation.Prepare();
        File.WriteAllText(BehemothTextEditor.CsvPath,BehemothTextEditor.Table.ExportCsv(),new UTF8Encoding(true));EditorUtility.SetDirty(BehemothTextEditor.Table);AssetDatabase.SaveAssets();
    }
}
