using System;
using System.IO;
using DungeonSlash;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
internal static class HitPipelinePreparation
{
    internal const string Folder = "Assets/Editor/Verification/Results/HitPipeline/";
    const string Pending = Folder + "PendingMigration.json";
    [Serializable] sealed class Writes { public Row[] rows; }
    [Serializable] sealed class Row { public string path, text; }
    static HitPipelinePreparation() => EditorApplication.delayCall += Prepare;
    internal static void Prepare()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode)
        { EditorApplication.delayCall += Prepare; return; }
        if (!File.Exists(Pending)) return;
        var writes = JsonUtility.FromJson<Writes>(File.ReadAllText(Pending));
        AssetDatabase.StartAssetEditing();
        try
        {
            foreach (var row in writes.rows)
            {
                var path = "Assets/" + row.path;
                if (!Path.GetFullPath(path).StartsWith(Path.GetFullPath("Assets/Data").TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException(path);
                var temporary = path + ".hit-migration~";
                File.WriteAllText(temporary, row.text, new System.Text.UTF8Encoding(false));
                File.Replace(temporary, path, null);
            }
            File.Delete(Pending);
            File.WriteAllText(Folder + "MigrationApplied.txt", $"Applied {writes.rows.Length} reviewed data migrations; GUIDs and unrelated YAML preserved.\n");
        }
        finally { AssetDatabase.StopAssetEditing(); }
        AssetDatabase.Refresh();
    }
}
