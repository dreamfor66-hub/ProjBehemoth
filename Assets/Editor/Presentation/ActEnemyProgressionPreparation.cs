using System;
using System.IO;
using System.Linq;
using System.Text;
using DungeonSlash;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
internal static class ActEnemyProgressionPreparation
{
    static ActEnemyProgressionPreparation()=>EditorApplication.update+=Poll;
    static void Poll()
    {
        const string folder=ActProgressionUXPreparation.Folder;
        if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(folder+"BalanceInstalled.txt")||File.Exists(folder+"EnemyTuningInstalled.txt")&&File.ReadAllText(folder+"EnemyTuningInstalled.txt").StartsWith("v3"))return;
        try
        {
            var log=new StringBuilder();
            var roster=new[]{("B2_Normal_종토끼",600f,100f),("B2_Normal_장막예언자",630f,110f),("B2_Normal_엄니순례자",800f,125f),("B2_Normal_깃바늘정령",600f,98f),("B2_Normal_결정성게",960f,115f),
                ("B3_Normal_향로망령",900f,150f),("B3_Normal_재가고일",1000f,160f),("B3_Normal_숯불도롱뇽",980f,150f),("B3_Normal_뱀수문장",1120f,165f),("B3_Normal_공허의눈",1100f,160f)};
            var monsters=AssetDatabase.FindAssets("t:MonsterData",new[]{"Assets/Data/Combat/Monsters"}).Select(g=>AssetDatabase.LoadAssetAtPath<MonsterData>(AssetDatabase.GUIDToAssetPath(g))).ToArray();
            foreach(var (suffix,hp,guard) in roster)
            {
                var monster=monsters.Single(m=>m.name=="Data_Monster_"+suffix);log.AppendLine(monster.name+": HP "+monster.maxHp+" -> "+hp);monster.maxHp=hp;EditorUtility.SetDirty(monster);
                foreach(var attack in monster.attacks.Where(a=>a!=null))
                {
                    var total=guard*(attack.type==MonsterAttackType.Charge?1.5f:1f);var perHit=total/Mathf.Max(1,attack.combatMechanics.hitCount);
                    log.AppendLine("  "+attack.displayName+": guard "+attack.shieldDamage+" -> "+perHit);attack.shieldDamage=perHit;EditorUtility.SetDirty(attack);
                }
            }
            AssetDatabase.SaveAssets();File.WriteAllText(folder+"EnemyTuning.txt",log.ToString());File.WriteAllText(folder+"EnemyTuningInstalled.txt","v3\n");
        }
        catch(Exception e){File.WriteAllText(folder+"EnemyTuningError.txt",e.ToString());Debug.LogException(e);EditorApplication.update-=Poll;}
    }
}
