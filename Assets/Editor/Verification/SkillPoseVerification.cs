using System.IO;
using UnityEditor;
using UnityEngine;

// The file request is explicit opt-in. Never starts a second Editor or saves a designer scene.
[InitializeOnLoad]
internal static class SkillPoseVerification
{
    const string Request = "Temp/SkillPose.request";
    const string Pending = "Behemoth.SkillPose.Pending";
    static bool running;
    static double deadline;
    static SkillPoseVerification() => EditorApplication.update += Poll;
    static void Poll()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;
        if (running && EditorApplication.timeSinceStartup > deadline)
        {
            running = false; File.AppendAllText(SkillPoseLiveProbe.Folder + "Runtime.txt", "TIMEOUT runtime verification pending.\n"); EditorApplication.isPlaying = false; return;
        }
        if (running && !EditorApplication.isPlaying) running = false;
        if (SessionState.GetBool(Pending, false) && EditorApplication.isPlaying && Object.FindFirstObjectByType<DungeonSlash.CombatController>() != null)
        {
            SessionState.SetBool(Pending, false); running = true; deadline = EditorApplication.timeSinceStartup + 60;
            new GameObject("Scoped skill pose verification").AddComponent<SkillPoseLiveProbe>().Run(); return;
        }
        if (!File.Exists(Request) || EditorApplication.isPlayingOrWillChangePlaymode) return;
        var command = File.ReadAllText(Request).Trim(); File.Delete(Request);
        if (command != "verify") return;
        Directory.CreateDirectory(SkillPoseLiveProbe.Folder);
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (scene.isDirty || !scene.path.EndsWith("MainGameScene.unity"))
        { File.WriteAllText(SkillPoseLiveProbe.Folder + "Runtime.txt", "PENDING: saved MainGameScene required; designer scene preserved.\n"); return; }
        SessionState.SetBool(Pending, true); EditorApplication.isPlaying = true;
    }
}
