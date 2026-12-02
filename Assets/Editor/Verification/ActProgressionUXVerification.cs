using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
internal static class ActProgressionUXVerification
{
    const string Request="Temp/ActProgressionUX.request";
    static ActProgressionUXVerification()=>EditorApplication.update+=Poll;
    static void Poll()
    {
        if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
        if(EditorApplication.isPlaying&&SessionState.GetBool("ActProgressionUX.Pending",false))
        {
            SessionState.SetBool("ActProgressionUX.Pending",false);
            if(SessionState.GetString("ActProgressionUX.Command","") is "balance" or "middle" or "b3")new GameObject("Act progression balance comparison").AddComponent<ActProgressionBalanceLiveProbe>().Run(SessionState.GetString("ActProgressionUX.Command",""));
            else new GameObject("Act progression scoped review").AddComponent<ActProgressionUXLiveProbe>().Run();return;
        }
        if(EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(Request))return;
        var command=File.ReadAllText(Request).Trim();File.Delete(Request);
        SessionState.SetString("ActProgressionUX.Command",command);
        if(command=="status")
        {File.WriteAllText(ActProgressionUXPreparation.Folder+"EditorStatus.txt","playing="+EditorApplication.isPlaying+"\ndirty="+UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty);return;}
        var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if(scene.isDirty||scene.path!="Assets/Scenes/MainGameScene.unity")
        {File.WriteAllText(ActProgressionUXPreparation.Folder+"Blocked.txt","Scoped review requires saved MainGameScene; existing unsaved edits preserved.");return;}
        if(command=="middle")ActMiddleGrowthPreparation.Prepare();
        SessionState.SetBool("ActProgressionUX.Pending",true);EditorApplication.isPlaying=true;
    }
}
