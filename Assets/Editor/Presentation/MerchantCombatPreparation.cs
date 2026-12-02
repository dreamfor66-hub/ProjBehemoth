using System.IO;
using System.Collections.Generic;
using DungeonSlash;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
internal static class MerchantCombatPreparation
{
    const string Folder=ActProgressionUXPreparation.Folder;
    static MerchantCombatPreparation()=>EditorApplication.update+=Prepare;
    static T Asset<T>(string path)where T:ScriptableObject
    {var asset=AssetDatabase.LoadAssetAtPath<T>(path);if(asset!=null)return asset;asset=ScriptableObject.CreateInstance<T>();AssetDatabase.CreateAsset(asset,path);return asset;}
    static void Prepare()
    {
        const string art="Assets/Art/Combat/Lore01/T_Sprite_Character_후드행상_";
        if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode||File.Exists(Folder+"MerchantCombatInstalled.txt")&&File.ReadAllText(Folder+"MerchantCombatInstalled.txt").StartsWith("v3")||!File.Exists(art+"Dead.png"))return;
        var pictures=new Dictionary<string,Sprite>();
        foreach(var state in new[]{"Idle","Ready","Attack","Stunned","Dead"})
        {
            var path=art+state+".png";AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
            var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;
            importer.spritePixelsPerUnit=100;importer.alphaIsTransparency=true;importer.mipmapEnabled=false;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.filterMode=FilterMode.Bilinear;importer.SaveAndReimport();
            pictures[state]=AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
        var animation=Asset<CombatSpriteAnimation>("Assets/Data/Presentation/Animations/Data_MonsterAnimation_후드행상.asset");
        animation.idle=pictures["Idle"];animation.ready=pictures["Ready"];animation.attack=pictures["Attack"];animation.stunned=pictures["Stunned"];animation.dead=pictures["Dead"];animation.illustratedLayout=true;EditorUtility.SetDirty(animation);
        var normal=Asset<MonsterAttackData>("Assets/Data/Combat/Attacks/Data_Attack_후드행상_Normal_주머니칼_베기.asset");
        normal.type=MonsterAttackType.Normal;normal.displayName="주머니칼 베기";normal.hit=new HitData{damage=new HitDamage{amount=14,guardAmount=36},hitFxType=HitFxType.Strong};normal.windupDuration=.8f;normal.recoveryDuration=.65f;
        var charge=Asset<MonsterAttackData>("Assets/Data/Combat/Attacks/Data_Attack_후드행상_Charge_기습_찌르기.asset");
        charge.type=MonsterAttackType.Charge;charge.displayName="기습 찌르기";charge.hit=new HitData{damage=new HitDamage{amount=30,guardAmount=65},hitFxType=HitFxType.Strong};charge.chargeTimeLimit=2.7f;charge.recoveryDuration=.9f;
        charge.chargeWeakPoints=new List<WeakPointDefinition>{new(){id="padlock",localPosition=new Vector2(0,-5),hitRadius=45,requiredChargeHits=1}};
        var monster=Asset<MonsterData>("Assets/Data/Combat/Monsters/Data_Monster_Special_후드행상.asset");
        monster.displayName="후드 행상";monster.portrait=pictures["Idle"];monster.combatAnimation=animation;monster.maxHp=700;monster.normalAttackInterval=2.8f;monster.chargeInterval=7.5f;monster.stunDuration=3;monster.stunDamageMultiplier=1.6f;monster.experienceReward=0;monster.goldReward=50;monster.combatScale=.75f;
        monster.hitBoxes=new List<MonsterHitBox>{new(){center=new Vector2(0,-5),radius=175},new(){center=new Vector2(0,185),radius=82},new(){center=new Vector2(0,-220),radius=60}};
        monster.attacks=new List<MonsterAttackData>{normal,charge};monster.encounterHint="칼을 치켜들면 가슴의 자물쇠를 노려 준비를 끊는다.";
        var profile=AssetDatabase.LoadAssetAtPath<NpcApproachData>("Assets/Data/Dungeon/NpcApproaches/Data_NpcApproach_행상.asset");
        var encounter=profile.encounter!=null&&profile.encounter.id=="MerchantHumanIdentity"?profile.encounter:Asset<EncounterData>("Assets/Data/Dungeon/NpcApproaches/Data_Encounter_후드행상.asset");
        encounter.id="MerchantHumanIdentity";encounter.displayName="후드 행상";encounter.hint=monster.encounterHint;encounter.category=RoomEncounterType.Combat;
        encounter.members=new List<EncounterMember>{new(){monster=monster,actionDelay=1.5f}};
        profile.encounter=encounter;profile.aftermath=AssetDatabase.LoadAssetAtPath<RoomObjectData>("Assets/Data/Presentation/Exploration/Data_RoomObject_남겨진짐.asset");profile.removeAfterCombat=false;EditorUtility.SetDirty(profile);
        foreach(var item in new LocalizedData[]{normal,charge,monster,encounter}){EditorUtility.SetDirty(item);BehemothTextEditor.SyncAsset(item);}
        BehemothTextEditor.Table.Set("ui.npc.approach.ambush.hint","선제타를 한 번 가하고 즉시 전투에 들어갑니다.","2026-11-07 NPC combat");
        BehemothTextEditor.Table.Set("ui.npc.approach.merchant.victory","행상은 더 이상 움직이지 않는다. 남은 짐과 바닥의 동전을 챙긴다.\n\n살해의 소문이 퍼지지만, 다른 행상들의 거래와 가격은 그들 각자의 사정에 달려 있다.","2026-11-07 NPC combat");
        File.WriteAllText(BehemothTextEditor.CsvPath,BehemothTextEditor.Table.ExportCsv(),new System.Text.UTF8Encoding(true));EditorUtility.SetDirty(BehemothTextEditor.Table);AssetDatabase.SaveAssets();
        foreach(var obsolete in new[]{"Assets/Data/Combat/Attacks/Data_Attack_Merchant_Normal_주머니칼.asset","Assets/Data/Combat/Attacks/Data_Attack_Merchant_Charge_기습찌르기.asset"})
        {
            if(!File.Exists(obsolete))continue;var guid=AssetDatabase.AssetPathToGUID(obsolete);var referenced=false;
            foreach(var file in Directory.EnumerateFiles("Assets","*",SearchOption.AllDirectories))
                if(file.Replace('\\','/')!=obsolete&&(file.EndsWith(".asset")||file.EndsWith(".prefab")||file.EndsWith(".unity"))&&File.ReadAllText(file).Contains("guid: "+guid)){referenced=true;break;}
            if(referenced)throw new System.InvalidOperationException("Duplicate new merchant attack still referenced: "+obsolete);
            Directory.CreateDirectory(Folder+"ArchivedNewData");File.Copy(obsolete,Folder+"ArchivedNewData/"+Path.GetFileName(obsolete),true);File.Copy(obsolete+".meta",Folder+"ArchivedNewData/"+Path.GetFileName(obsolete)+".meta",true);AssetDatabase.DeleteAsset(obsolete);
        }
        File.WriteAllText(Folder+"MerchantCombatInstalled.txt","v3\n");
    }
}
