using System.IO;
using System.Linq;
using DungeonSlash;
using UnityEditor;

[InitializeOnLoad]
internal static class MerchantDataCleanup
{
    static MerchantDataCleanup()=>EditorApplication.update+=Prepare;
    static void Prepare()
    {
        const string folder=ActProgressionUXPreparation.Folder;
        if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode||File.Exists(folder+"MerchantDataCleanup.txt")||!File.Exists(folder+"MerchantCombatInstalled.txt"))return;
        var profile=AssetDatabase.LoadAssetAtPath<NpcApproachData>("Assets/Data/Dungeon/NpcApproaches/Data_NpcApproach_행상.asset");
        if(profile==null||profile.encounter==null)return;
        var all=AssetDatabase.FindAssets("t:EncounterData",new[]{"Assets/Data/Dungeon/NpcApproaches"}).Select(g=>AssetDatabase.LoadAssetAtPath<EncounterData>(AssetDatabase.GUIDToAssetPath(g))).Where(e=>e!=null&&e.id=="MerchantHumanIdentity"&&e!=profile.encounter).ToArray();
        foreach(var duplicate in all)
        {
            var path=AssetDatabase.GetAssetPath(duplicate);var guid=AssetDatabase.AssetPathToGUID(path);
            var referenced=Directory.EnumerateFiles("Assets","*",SearchOption.AllDirectories).Where(f=>f.Replace('\\','/')!=path&&(f.EndsWith(".asset")||f.EndsWith(".prefab")||f.EndsWith(".unity"))).Any(f=>File.ReadAllText(f).Contains("guid: "+guid));
            if(referenced)continue;
            Directory.CreateDirectory(folder+"ArchivedNewData");File.Copy(path,folder+"ArchivedNewData/"+Path.GetFileName(path),true);File.Copy(path+".meta",folder+"ArchivedNewData/"+Path.GetFileName(path)+".meta",true);AssetDatabase.DeleteAsset(path);
        }
        File.WriteAllText(folder+"MerchantDataCleanup.txt","Unused duplicate encounters checked for serialized references, archived, and removed. Active encounter GUID preserved.\n");
    }
}
