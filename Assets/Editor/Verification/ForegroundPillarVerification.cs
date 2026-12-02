using System.IO;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
internal static class ForegroundPillarVerification
{
    static ForegroundPillarVerification() => EditorApplication.update += Poll;
    static void Poll()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;
        if (EditorApplication.isPlaying && SessionState.GetBool("ForegroundPillar.Pending", false))
        {
            SessionState.SetBool("ForegroundPillar.Pending", false);
            new GameObject("Scoped pillar verification").AddComponent<ForegroundPillarLiveProbe>();
            return;
        }
        const string request = "Temp/ForegroundPillar.request";
        if (EditorApplication.isPlayingOrWillChangePlaymode || !File.Exists(request)) return;
        File.Delete(request);
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (scene.isDirty || scene.path != "Assets/Scenes/MainGameScene.unity")
        {
            File.WriteAllText(ForegroundPillarPreparation.Folder + "Blocked.txt", "Saved MainGameScene required; unsaved work preserved."); return;
        }
        SessionState.SetBool("ForegroundPillar.Pending", true); EditorApplication.isPlaying = true;
    }
}
