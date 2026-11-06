using System.IO;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
internal static class WarriorStyleContinuityVerification
{
    const string Request="Temp/WarriorStyleContinuity.request";
    const string Pending="Behemoth.WarriorStyleContinuity";
    const string Phase="Behemoth.WarriorStyleContinuity.Phase";
    const string Root="Docs/Production/WarriorIdleContinuity-2026-11-06/";
    static double deadline;
    static bool running;
    static WarriorStyleContinuityVerification()=>EditorApplication.update+=Poll;
    static void Poll()
    {
        if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
        if(running&&!EditorApplication.isPlaying){running=false;return;}
        if(running&&EditorApplication.timeSinceStartup>deadline)
        {File.AppendAllText(Root+SessionState.GetString(Phase,"Before")+"/Runtime.txt","TIMEOUT: incomplete runtime capture.\n");EditorApplication.isPlaying=false;running=false;return;}
        if(SessionState.GetBool(Pending,false)&&EditorApplication.isPlaying)
        {
            SessionState.SetBool(Pending,false);running=true;deadline=EditorApplication.timeSinceStartup+90;
            new GameObject("Scoped Warrior state style continuity").AddComponent<WarriorStyleContinuityLiveProbe>().Run(Root+SessionState.GetString(Phase,"Before")+"/");return;
        }
        if(!File.Exists(Request)||EditorApplication.isPlayingOrWillChangePlaymode)return;
        var phase=File.ReadAllText(Request).Trim()=="after"?"After":"Before";File.Delete(Request);
        Directory.CreateDirectory(Root+phase);
        var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if(scene.isDirty||!scene.path.EndsWith("MainGameScene.unity"))
        {File.WriteAllText(Root+phase+"/Runtime.txt","PENDING: saved MainGameScene required; designer edits preserved.\n");return;}
        AssetDatabase.ImportAsset("Assets/Art/World/Angular/States/Heroes/T_Sprite_Character_Warrior_Idle.png",ImportAssetOptions.ForceSynchronousImport|ImportAssetOptions.ForceUpdate);
        SessionState.SetString(Phase,phase);SessionState.SetBool(Pending,true);EditorApplication.isPlaying=true;
    }
}
