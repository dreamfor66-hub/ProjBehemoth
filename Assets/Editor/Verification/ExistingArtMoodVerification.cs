using System;
using System.IO;
using System.Security.Cryptography;
using DungeonSlash;
using UnityEditor;
using UnityEngine;

// Explicit scoped art captures in the existing Editor. Never installs art on open.
[InitializeOnLoad]
internal static class ExistingArtMoodVerification
{
    const string Folder="Docs/Production/ExistingArtMood-2026-11-01/";
    const string Request="Temp/ExistingArtMood.request";
    static bool playReady;
    static ExistingArtMoodVerification()
    {
        EditorApplication.update+=Poll;
        EditorApplication.playModeStateChanged+=state=>playReady=state==PlayModeStateChange.EnteredPlayMode;
    }
    static void Poll()
    {
        if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
        if(File.Exists(Request)&&!EditorApplication.isPlayingOrWillChangePlaymode)
        {
            var command=File.ReadAllText(Request).Trim();File.Delete(Request);
            try
            {
                Directory.CreateDirectory(Folder);
                if(command=="status")
                    File.WriteAllText(Folder+"EditorStatus.txt","playing="+EditorApplication.isPlaying+"\nscene="+UnityEngine.SceneManagement.SceneManager.GetActiveScene().path+"\n"+DateTime.UtcNow.ToString("O"));
                else if(command=="reset-rejected-art")RestoreRejectedArt();
                else if(command=="refresh-first")
                {
                    AssetDatabase.ImportAsset("Assets/Art/World/Angular/Restoration01/B1-Walls.png",ImportAssetOptions.ForceSynchronousImport);
                    WorldRenewalPreparation.UpdateArtRevision();AssetDatabase.SaveAssets();
                    File.WriteAllText(Folder+"Background/FirstSelected-Imported.txt",DateTime.UtcNow.ToString("O"));
                }
                else if(command=="foundation"||command=="foundation-candidate"||command=="foundation-first")
                {
                    var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
                    if(scene.isDirty||scene.path!="Assets/Scenes/MainGameScene.unity")throw new InvalidOperationException("Preserve current edits; capture requires saved MainGameScene.");
                    SessionState.SetBool("ExistingArtMood.Candidate",command=="foundation-candidate");
                    SessionState.SetBool("ExistingArtMood.FirstOnly",command=="foundation-first");
                    SessionState.SetBool("ExistingArtMood.Review",true);EditorApplication.isPlaying=true;
                }
            }
            catch(Exception e){File.WriteAllText(Folder+"EditorError.txt",e.ToString());Debug.LogException(e);}
        }
        if(playReady&&EditorApplication.isPlaying&&SessionState.GetBool("ExistingArtMood.Review",false)&&UnityEngine.Object.FindFirstObjectByType<GameFlowController>()!=null)
        {
            SessionState.SetBool("ExistingArtMood.Review",false);
            new GameObject("Background foundation scoped capture").AddComponent<ExplorationDepthLiveProbe>().RunExistingArtFoundation(SessionState.GetBool("ExistingArtMood.Candidate",false),SessionState.GetBool("ExistingArtMood.FirstOnly",false));
        }
    }

    [Serializable] sealed class RestorePlan { public RestoreEntry[] entries; public RestorePatch[] patches; }
    [Serializable] sealed class RestoreEntry { public string target,original,beforeSha256,expectedAfterSha256,metaSha256; }
    [Serializable] sealed class RestorePatch { public string target,expectedBlock,replacementBlock; }
    static string Hash(string path)
    {
        using(var sha=SHA256.Create())using(var stream=File.OpenRead(path))
            return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-","").ToLowerInvariant();
    }
    static void RestoreRejectedArt()
    {
        const string reset="Docs/Production/ArtReset-2026-11-01/";
        var plan=JsonUtility.FromJson<RestorePlan>(File.ReadAllText(reset+"CombinedRestorePlan.json"));
        // Validate the entire transaction before changing any installed image.
        foreach(var e in plan.entries)
        {
            if(!e.target.StartsWith("Assets/Art/",StringComparison.Ordinal)||!e.target.EndsWith(".png",StringComparison.OrdinalIgnoreCase)
                ||Hash(e.target)!=e.expectedAfterSha256||Hash(e.original)!=e.beforeSha256||Hash(e.target+".meta")!=e.metaSha256)
                throw new InvalidDataException("Preserve unrecognized user changes: "+e.target);
        }
        foreach(var p in plan.patches)
            if(!p.target.StartsWith("Assets/Data/Presentation/",StringComparison.Ordinal)||!File.ReadAllText(p.target).Contains(p.expectedBlock))
                throw new InvalidDataException("Authored data changed since reset audit: "+p.target);
        AssetDatabase.StartAssetEditing();
        try
        {
            foreach(var e in plan.entries)
            {
                BackupRejected(reset,e.target);BackupRejected(reset,e.target+".meta");
                File.Copy(e.original,e.target,true);
            }
            foreach(var p in plan.patches)
            {
                BackupRejected(reset,p.target);
                var text=File.ReadAllText(p.target);
                File.WriteAllText(p.target,text.Replace(p.expectedBlock,p.replacementBlock));
            }
        }
        finally { AssetDatabase.StopAssetEditing(); }
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        foreach(var e in plan.entries)
            if(Hash(e.target)!=e.beforeSha256||Hash(e.target+".meta")!=e.metaSha256)
                throw new InvalidDataException("Reset verification mismatch: "+e.target);
        WorldRenewalPreparation.UpdateArtRevision();AssetDatabase.SaveAssets();
        File.WriteAllText(reset+"ResetInstalled.txt",plan.entries.Length+" PNG originals restored; "+plan.patches.Length+" narrow art-placement/binding patches. GUID/meta preserved. Gameplay, events and tuning preserved.\n"+DateTime.UtcNow.ToString("O"));
    }
    static void BackupRejected(string root,string target)
    {
        var backup=root+"RejectedInstalled/"+target;
        if(File.Exists(backup))return;
        Directory.CreateDirectory(Path.GetDirectoryName(backup));File.Copy(target,backup);
    }
}
