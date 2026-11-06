using System.IO;
using DungeonSlash;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
internal static class SixFixesVerification
{
    const string Request = "Temp/SixFixes.request";
    const string Pending = "SixFixes.Pending";
    static double deadline;
    static bool running;
    static SixFixesVerification() => EditorApplication.update += Poll;
    static void Poll()
    {
        if (SixFixesPreparation.IsPreparing || SkillFeaturePreparation.IsPreparing || EditorApplication.isCompiling || EditorApplication.isUpdating) return;
        if (running && EditorApplication.timeSinceStartup > deadline)
        { File.AppendAllText(SixFixesPreparation.Folder + "Runtime.txt", "TIMEOUT\n"); running = false; EditorApplication.isPlaying = false; }
        if (running && !EditorApplication.isPlaying) running = false;
        if (EditorApplication.isPlaying && SessionState.GetBool(Pending, false) && Object.FindFirstObjectByType<GameFlowController>() != null)
        {
            SessionState.SetBool(Pending, false); running = true; deadline = EditorApplication.timeSinceStartup + 180;
            new GameObject("Scoped six fixes verification").AddComponent<SixFixesLiveProbe>().Run(); return;
        }
        if (!File.Exists(Request)) return;
        var command = File.ReadAllText(Request).Trim(); File.Delete(Request);
        if (command == "status")
        {
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            var labels = Object.FindObjectsByType<TMPro.TextMeshProUGUI>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            File.WriteAllText(SixFixesPreparation.Folder + "EditorStatus.txt", $"playing={EditorApplication.isPlaying}\nscene={scene.path}\ndirty={scene.isDirty}\nlegacySpellbookLabels={System.Linq.Enumerable.Count(labels, label => label.gameObject.scene == scene && label.text == "주문서")}\n"); return;
        }
        if (command == "stop") { SessionState.SetBool(Pending, false); EditorApplication.isPlaying = false; return; }
        if (command == "verify" && !EditorApplication.isPlayingOrWillChangePlaymode && File.Exists(SixFixesPreparation.Folder + "Installed-v4.txt"))
        { SessionState.SetBool(Pending, true); EditorApplication.isPlaying = true; }
    }
}
