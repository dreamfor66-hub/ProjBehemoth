using System.IO;
using DungeonSlash;
using UnityEditor;
using UnityEngine;

// Only the explicit request starts this scoped matrix. No parallel Editor,
// scene save, automatic suite or production-asset preparation is performed.
[InitializeOnLoad]
internal static class SkillFxDispatchVerification
{
    const string Request = "Temp/SkillFxDispatch.request", Pending = "Behemoth.SkillFxDispatch.Pending";
    static bool running;
    static double deadline;
    static SkillFxDispatchVerification() => EditorApplication.update += Poll;
    static void Poll()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;
        if (running && !EditorApplication.isPlaying) running = false;
        if (running && EditorApplication.timeSinceStartup > deadline)
        {
            running = false;
            File.AppendAllText(SkillFxDispatchLiveProbe.Folder + "Runtime.txt", "TIMEOUT; scoped runtime result pending.\n");
            EditorApplication.isPlaying = false; return;
        }
        var pending = SessionState.GetString(Pending, "");
        if (pending != "" && EditorApplication.isPlaying && Object.FindFirstObjectByType<CombatController>() != null)
        {
            SessionState.EraseString(Pending); running = true; deadline = EditorApplication.timeSinceStartup + 90;
            new GameObject("Scoped seven FX actual skill dispatch").AddComponent<SkillFxDispatchLiveProbe>().Run(pending); return;
        }
        if (!File.Exists(Request) || EditorApplication.isPlayingOrWillChangePlaymode) return;
        var command = File.ReadAllText(Request).Trim(); File.Delete(Request);
        Directory.CreateDirectory(SkillFxDispatchLiveProbe.Folder);
        if (command.Length == 0) command = "all";
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (scene.isDirty || !scene.path.EndsWith("MainGameScene.unity"))
        {
            File.WriteAllText(SkillFxDispatchLiveProbe.Folder + "Runtime.txt", "PENDING: saved MainGameScene required; designer scene preserved.\n"); return;
        }
        SessionState.SetString(Pending, command); EditorApplication.isPlaying = true;
    }
}
