using System.IO;
using UnityEditor;
using UnityEngine;

// One explicit scoped request in the already-open Editor. Never starts a second Editor.
[InitializeOnLoad]
internal static class WarriorVerticalVerification
{
    const string Request = "Assets/Editor/Verification/Results/WarriorVerticalForward.request";
    const string DownRequest = "Assets/Editor/Verification/Results/WarriorOneHandDown.request";
    const string Report = "Assets/Editor/Verification/Results/WarriorVertical-2026-11-05/Runtime.txt";
    const string DownReport = "Assets/Editor/Verification/Results/WarriorOneHandDown-2026-11-05/Runtime.txt";
    const string Pending = "Behemoth.WarriorVertical.Pending";
    const string PendingDown = "Behemoth.WarriorVertical.PendingDown";
    static bool running;
    static double deadline;
    static string activeReport = Report;
    static WarriorVerticalVerification() => EditorApplication.update += Poll;

    static void Poll()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;
        if (running && EditorApplication.timeSinceStartup > deadline)
        {
            running = false;
            File.AppendAllText(activeReport, "TIMEOUT: runtime verification remains pending.\n");
            EditorApplication.isPlaying = false;
            return;
        }
        if (SessionState.GetBool(Pending, false) && EditorApplication.isPlaying)
        {
            SessionState.SetBool(Pending, false);
            activeReport = SessionState.GetBool(PendingDown, false) ? DownReport : Report;
            running = true;
            deadline = EditorApplication.timeSinceStartup + 100;
            var probe = new GameObject("Scoped Warrior vertical pose verification").AddComponent<WarriorVerticalLiveProbe>();
            if (SessionState.GetBool(PendingDown, false)) probe.RunDownOnly();
            else probe.Run();
            return;
        }
        if (running && !EditorApplication.isPlaying) { running = false; return; }
        if ((!File.Exists(Request) && !File.Exists(DownRequest)) || EditorApplication.isPlayingOrWillChangePlaymode) return;
        var downOnly = File.Exists(DownRequest);
        File.Delete(downOnly ? DownRequest : Request);
        activeReport = downOnly ? DownReport : Report;
        Directory.CreateDirectory(Path.GetDirectoryName(activeReport));
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (scene.isDirty || !scene.path.EndsWith("MainGameScene.unity"))
        {
            File.WriteAllText(activeReport, "PENDING: saved MainGameScene required; designer scene preserved.\n");
            return;
        }
        // The request can be observed before the PNG file watcher has imported
        // an atomic replacement. Reimport the exact reviewed paintings before
        // entering Play so the test cannot pass against stale texture objects.
        foreach (var state in downOnly ? new[] { "ReadyTopToBottom", "AttackTopToBottom" }
            : new[] { "Idle", "ReadyTopToBottom", "AttackTopToBottom", "ReadyBottomToTop", "AttackBottomToTop" })
            AssetDatabase.ImportAsset("Assets/Art/World/Angular/States/Heroes/T_Sprite_Character_Warrior_" + state + ".png",
                ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
        AssetDatabase.ImportAsset("Assets/Data/Presentation/Angular/Animations/Hero-Warrior.asset",
            ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
        SessionState.SetBool(Pending, true);
        SessionState.SetBool(PendingDown, downOnly);
        EditorApplication.isPlaying = true;
    }
}
