using System;
using System.IO;
using DungeonSlash;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
internal static class SkillFeatureVerification
{
    const string Request = "Temp/SkillFeature.request";
    const string Pending = "SkillFeature.Pending";
    static bool running;
    static double deadline;
    static SkillFeatureVerification() => EditorApplication.update += Poll;
    static void Poll()
    {
        if (SkillFeaturePreparation.IsPreparing || EditorApplication.isCompiling || EditorApplication.isUpdating) return;
        if (running && EditorApplication.timeSinceStartup > deadline)
        {
            running = false; File.AppendAllText(SkillFeaturePreparation.Folder + "Runtime.txt", "TIMEOUT\n"); EditorApplication.isPlaying = false;
        }
        if (running && !EditorApplication.isPlaying) running = false;
        if (EditorApplication.isPlaying && SessionState.GetBool(Pending, false) && UnityEngine.Object.FindFirstObjectByType<CombatController>() != null)
        {
            SessionState.SetBool(Pending, false); running = true; deadline = EditorApplication.timeSinceStartup + 120;
            new GameObject("Scoped skill input and growth verification").AddComponent<SkillFeatureLiveProbe>().Run(); return;
        }
        if (!File.Exists(Request)) return;
        var command = File.ReadAllText(Request).Trim(); File.Delete(Request);
        Directory.CreateDirectory(SkillFeaturePreparation.Folder);
        if (command == "stop") { EditorApplication.isPlaying = false; return; }
        if (command == "status")
        {
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            File.WriteAllText(SkillFeaturePreparation.Folder + "EditorStatus.txt", $"playing={EditorApplication.isPlaying}\nscene={scene.path}\ndirty={scene.isDirty}\n"); return;
        }
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (command == "verify") { SessionState.SetBool(Pending, true); EditorApplication.isPlaying = true; }
    }
}
