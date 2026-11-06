using System.IO;
using DungeonSlash;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
internal static class SkillAimVerification
{
    const string Request = SkillAimLiveProbe.Folder + "command.txt";
    const string LegacyRequest = SkillAimPreparation.Folder + "command.txt";
    const string PreviousRequest = "Assets/Editor/Verification/Results/SpellIndicators/command.txt";
    const string Pending = "Behemoth.SkillAim.Pending";
    const string Inspect = "Behemoth.SkillAim.Inspect";
    static SkillAimVerification() => EditorApplication.update += Poll;
    static void Poll()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;
        if (EditorApplication.isPlaying && SessionState.GetBool(Pending, false))
        {
            SessionState.SetBool(Pending, false);
            var probe = new GameObject("Scoped skill aim verification").AddComponent<SkillAimLiveProbe>();
            if (SessionState.GetBool(Inspect, false)) probe.Inspect(); else probe.Run();
            return;
        }
        var request = File.Exists(Request) ? Request : File.Exists(PreviousRequest) ? PreviousRequest : LegacyRequest;
        if (!File.Exists(request)) return;
        var command = File.ReadAllText(request).Trim(); File.Delete(request);
        if (command == "status")
        {
            File.WriteAllText(SkillAimLiveProbe.Folder + "EditorStatus.txt", $"revision={SkillAimLiveProbe.Revision}\nplaying={EditorApplication.isPlaying}\nscene={UnityEngine.SceneManagement.SceneManager.GetActiveScene().path}\n"); return;
        }
        if (command == "select-skill") { Select("t:SpellData", "IcicleShower"); return; }
        if (command == "select-fx") { Selection.activeObject = HitFxTable.Instance; return; }
        if (command == "select-buff") { Selection.activeObject = CombatStatusCatalog.Instance.burn; return; }
        if (command == "stop") { EditorApplication.isPlaying = false; return; }
        if (command == "refresh") { AssetDatabase.Refresh(); return; }
        if (command == "prepare") { SkillAimPreparation.Prepare(); SpellIndicatorPreparation.Prepare(); return; }
        if ((command == "verify" || command == "inspect") && !EditorApplication.isPlayingOrWillChangePlaymode)
        { SkillAimPreparation.Prepare(); SessionState.SetBool(Inspect, command == "inspect"); SessionState.SetBool(Pending, true); EditorApplication.isPlaying = true; }
    }
    static void Select(string filter, string id)
    {
        foreach (var guid in AssetDatabase.FindAssets(filter, new[] { "Assets/Data" }))
        {
            var asset = AssetDatabase.LoadAssetAtPath<SpellData>(AssetDatabase.GUIDToAssetPath(guid));
            if (asset.id != id) continue;
            Selection.activeObject = asset; EditorGUIUtility.PingObject(asset); break;
        }
    }
}
