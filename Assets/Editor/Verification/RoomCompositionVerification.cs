using System.IO;
using System.Linq;
using DungeonSlash;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
internal static class RoomCompositionVerification
{
    const string Request = "Temp/RoomComposition.request";
    const string Folder = "Docs/Production/RoomComposition-2026-11-02/";
    const string Pending = "RoomComposition.Pending";
    const string Mode = "RoomComposition.Mode";
    static double deadline;
    static bool running;

    static RoomCompositionVerification() => EditorApplication.update += Poll;

    static void Poll()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating || SixFixesPreparation.IsPreparing || SkillFeaturePreparation.IsPreparing) return;
        Directory.CreateDirectory(Folder);
        if (running && EditorApplication.timeSinceStartup > deadline)
        {
            File.AppendAllText(Folder + SessionState.GetString(Mode, "verify") + "/Runtime.txt", "TIMEOUT\n");
            running = false;
            EditorApplication.isPlaying = false;
        }
        if (running && !EditorApplication.isPlaying) running = false;
        if (EditorApplication.isPlaying && SessionState.GetBool(Pending, false) && Object.FindFirstObjectByType<GameFlowController>() != null)
        {
            SessionState.SetBool(Pending, false);
            running = true;
            deadline = EditorApplication.timeSinceStartup + 900;
            new GameObject("Placed room composition capture").AddComponent<RoomCompositionLiveProbe>().Run(SessionState.GetString(Mode, "verify"));
            return;
        }
        if (!File.Exists(Request)) return;
        var command = File.ReadAllText(Request).Trim().ToLowerInvariant();
        if (command is "verify" or "baseline" or "artfinish")
        {
            const string signature = "Docs/Production/Exploration-2026-10-31/IntegrationReview/DerivedSignature.txt";
            if (!File.Exists(Folder + "Installed-composition-v3.txt") || !File.Exists(signature) || !File.ReadAllText(signature).StartsWith("integration-v14-import-aware-local-exposure")) return;
            if (command == "artfinish" && !CurrentArtSignature(File.ReadAllText(signature))) return;
        }
        File.Delete(Request);
        if (command == "status")
        {
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            File.WriteAllText(Folder + "EditorStatus.txt", $"playing={EditorApplication.isPlaying}\nscene={scene.path}\ndirty={scene.isDirty}\nrunning={running}\npending={SessionState.GetBool(Pending, false)}\n");
            return;
        }
        if (command == "stop")
        {
            SessionState.SetBool(Pending, false);
            running = false;
            EditorApplication.isPlaying = false;
            return;
        }
        if (command != "baseline" && command != "verify" && command != "artfinish")
        {
            File.WriteAllText(Folder + "RequestError.txt", "Unknown command: " + command);
            return;
        }
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            File.WriteAllText(Folder + "RequestError.txt", "Refused to replace an existing Play session. Stop the scoped session before requesting a capture.");
            return;
        }
        var active = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (active.path != "Assets/Scenes/MainGameScene.unity")
        {
            File.WriteAllText(Folder + "RequestError.txt", "MainGameScene must be open. Current scene: " + active.path);
            return;
        }
        SessionState.SetString(Mode, command);
        SessionState.SetBool(Pending, true);
        Directory.CreateDirectory(Folder + command);
        File.WriteAllText(Folder + command + "/Runtime.txt", "QUEUED actual Unity placed-room capture. Structural checks are not art acceptance.\n");
        EditorApplication.isPlaying = true;
    }

    static bool CurrentArtSignature(string signature)
    {
        var lines = signature.Split('\n').Select(line => line.TrimEnd('\r').Replace('\\', '/')).ToHashSet();
        foreach (var name in new[] { "길위의노마법사", "졸고있는경비병", "벽장치" })
        {
            var subject = AssetDatabase.LoadAssetAtPath<RoomObjectData>("Assets/Data/Presentation/Exploration/Data_RoomObject_" + name + ".asset");
            if (subject == null) return false;
            var paintings = name == "벽장치" ? new[] { subject.front } : new[] { subject.front, subject.side, subject.rear };
            foreach (var painting in paintings.Distinct())
            {
                if (painting == null) return false;
                var path = AssetDatabase.GetAssetPath(painting);
                if (!File.Exists(path)) return false;
                var fingerprint = path + ":" + File.GetLastWriteTimeUtc(path).Ticks + ":" + new FileInfo(path).Length;
                if (!lines.Contains(fingerprint.Replace('\\', '/'))) return false;
                var normalizedPath = path.Replace('\\', '/');
                var importedFingerprint = "imported:" + normalizedPath + ":" + AssetDatabase.GetAssetDependencyHash(normalizedPath);
                if (!lines.Contains(importedFingerprint)) return false;
            }
        }
        return true;
    }
}
