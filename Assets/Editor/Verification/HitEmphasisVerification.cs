using System;
using System.IO;
using DungeonSlash;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

[InitializeOnLoad]
internal static class HitEmphasisVerification
{
    const string Request = "Temp/HitEmphasis.request";
    const string Pending = "Behemoth.HitEmphasis.Pending", Started = "Behemoth.HitEmphasis.Started";
    const string PreviousPause = "Behemoth.HitEmphasis.PreviousPause";
    static HitEmphasisVerification() => EditorApplication.update += Poll;
    static void End(string error = null)
    {
        var ownedPlaySession = SessionState.GetString(Pending, "") != "";
        Directory.CreateDirectory(HitEmphasisLiveProbe.Folder);
        if (error != null)
        {
            File.AppendAllText(HitEmphasisLiveProbe.Folder + "Runtime.txt", error + "\n");
            File.WriteAllText(HitEmphasisLiveProbe.Folder + "Complete.txt", error);
        }
        SessionState.EraseString(Pending); SessionState.EraseFloat(Started);
        if (ownedPlaySession && EditorApplication.isPlaying) EditorApplication.isPlaying = false;
        if (ownedPlaySession) EditorApplication.delayCall += RestorePause;
    }
    static void RestorePause()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) { EditorApplication.delayCall += RestorePause; return; }
        EditorApplication.isPaused = SessionState.GetBool(PreviousPause, false); SessionState.EraseBool(PreviousPause);
    }
    static void Poll()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating || HitEmphasisScenePreparation.IsPreparing) return;
        try
        {
            var phase = SessionState.GetString(Pending, "");
            if (phase != "")
            {
                if (EditorApplication.timeSinceStartup - SessionState.GetFloat(Started, 0) > 100) { End("TIMEOUT scoped live check; runtime verification pending."); return; }
                if (phase == "running")
                {
                    if (File.Exists(HitEmphasisLiveProbe.Folder + "Complete.txt")) End();
                    else if (!EditorApplication.isPlayingOrWillChangePlaymode) End("INTERRUPTED scoped live check before completion.");
                    return;
                }
                if (!EditorApplication.isPlaying || Object.FindFirstObjectByType<CombatController>() == null) return;
                SessionState.SetString(Pending, "running");
                new GameObject("Scoped HitFx emphasis verification").AddComponent<HitEmphasisLiveProbe>().Run(); return;
            }
            if (!File.Exists(Request)) return;
            var command = File.ReadAllText(Request).Trim(); File.Delete(Request);
            Directory.CreateDirectory(HitEmphasisLiveProbe.Folder);
            if (command != "check") { File.WriteAllText(HitEmphasisLiveProbe.Folder + "Complete.txt", "REJECTED: explicit check command required."); return; }
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            { File.WriteAllText(HitEmphasisLiveProbe.Folder + "Complete.txt", "PENDING: existing Play session preserved; run this scoped check from saved Edit mode."); return; }
            for (var index = 0; index < SceneManager.sceneCount; index++)
                if (SceneManager.GetSceneAt(index).isDirty)
                { File.WriteAllText(HitEmphasisLiveProbe.Folder + "Complete.txt", "PENDING: dirty scene preserved; save designer changes before scoped check."); return; }
            if (!SceneManager.GetActiveScene().path.EndsWith("MainGameScene.unity", StringComparison.Ordinal))
            { File.WriteAllText(HitEmphasisLiveProbe.Folder + "Complete.txt", "PENDING: saved MainGameScene required; current scene preserved."); return; }
            if (File.Exists(HitEmphasisLiveProbe.Folder + "Complete.txt")) File.Delete(HitEmphasisLiveProbe.Folder + "Complete.txt");
            SessionState.SetBool(PreviousPause, EditorApplication.isPaused); EditorApplication.isPaused = false;
            SessionState.SetString(Pending, "start"); SessionState.SetFloat(Started, (float)EditorApplication.timeSinceStartup);
            EditorApplication.isPlaying = true;
        }
        catch (Exception error) { End("BRIDGE EXCEPTION " + error); }
    }
}
