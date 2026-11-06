using System.IO;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
internal static class MonsterSkillArtVerification
{
    const string Request="Temp/MonsterSkillVisual.request",Pending="MonsterSkillVisual.Pending";
    static bool running;static double deadline;
    static string outputFolder=MonsterSkillArtLiveProbe.Folder;
    static MonsterSkillArtVerification()=>EditorApplication.update+=Poll;
    static void Poll()
    {
        if(EditorApplication.isCompiling||EditorApplication.isUpdating||File.Exists("Temp/MonsterSkillArt.request"))return;
        if(running&&!EditorApplication.isPlaying)running=false;
        if(running&&EditorApplication.timeSinceStartup>deadline){running=false;File.AppendAllText(outputFolder+"Live.txt","TIMEOUT\n");EditorApplication.isPlaying=false;}
        if(SessionState.GetString(Pending,"")!=""&&EditorApplication.isPlaying&&Object.FindFirstObjectByType<DungeonSlash.CombatController>()!=null)
        {
            var selection=SessionState.GetString(Pending,"");SessionState.EraseString(Pending);running=true;deadline=EditorApplication.timeSinceStartup+180;
            var redesign=selection.StartsWith("dd:");
            outputFolder=redesign?"Docs/Production/MonsterDDRedesign-2026-11-06/":MonsterSkillArtLiveProbe.Folder;
            new GameObject("Scoped installed monster art review").AddComponent<MonsterSkillArtLiveProbe>().Run(redesign?selection.Substring(3):selection,outputFolder,!redesign);return;
        }
        if(!File.Exists(Request)||EditorApplication.isPlayingOrWillChangePlaymode)return;
        var command=File.ReadAllText(Request).Trim();File.Delete(Request);
        var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if(scene.isDirty||!scene.path.EndsWith("MainGameScene.unity")){File.WriteAllText(MonsterSkillArtLiveProbe.Folder+"Live.txt","PENDING saved MainGameScene required.\n");return;}
        SessionState.SetString(Pending,command);EditorApplication.isPlaying=true;
    }
}
