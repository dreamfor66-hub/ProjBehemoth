using System.IO;
using DungeonSlash;
using UnityEditor;
using UnityEngine;

// An explicit request is the only entry point; uses the already open Editor.
[InitializeOnLoad]
internal static class MonsterCaptionVerification
{
    const string Request = "Temp/MonsterCaption.request", Pending = "Behemoth.MonsterCaption.Pending";
    static bool running;
    static double deadline;
    static MonsterCaptionVerification() => EditorApplication.update += Poll;
    static void Poll()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;
        if (running && !EditorApplication.isPlaying) running = false;
        if (running && EditorApplication.timeSinceStartup > deadline)
        {
            running = false; File.AppendAllText(MonsterCaptionLiveProbe.Folder + "Runtime.txt", "TIMEOUT; verification remains pending.\n");
            EditorApplication.isPlaying = false; return;
        }
        if (SessionState.GetBool(Pending, false) && EditorApplication.isPlaying && Object.FindFirstObjectByType<CombatController>() != null)
        {
            SessionState.EraseBool(Pending); running = true; deadline = EditorApplication.timeSinceStartup + 90;
            new GameObject("Scoped actor-relative monster captions").AddComponent<MonsterCaptionLiveProbe>().Run(); return;
        }
        if (!File.Exists(Request) || EditorApplication.isPlayingOrWillChangePlaymode) return;
        var command = File.ReadAllText(Request).Trim(); File.Delete(Request);
        Directory.CreateDirectory(MonsterCaptionLiveProbe.Folder);
        if (command != "verify")
        {
            File.WriteAllText(MonsterCaptionLiveProbe.Folder + "Runtime.txt", "PENDING: request must be verify.\n"); return;
        }
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (scene.isDirty || !scene.path.EndsWith("MainGameScene.unity"))
        {
            File.WriteAllText(MonsterCaptionLiveProbe.Folder + "Runtime.txt", "PENDING: saved MainGameScene required; designer scene preserved.\n"); return;
        }
        SessionState.SetBool(Pending, true); EditorApplication.isPlaying = true;
    }
}
