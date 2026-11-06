using System.IO;
using System.Collections.Generic;
using System.Linq;
using DungeonSlash;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
internal static class SpellIndicatorPreparation
{
    internal const string Folder = "Assets/Editor/Verification/Results/SpellIndicators/";
    static SpellIndicatorPreparation() => EditorApplication.delayCall += Prepare;
    internal static void Prepare()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating)
        { EditorApplication.delayCall += Prepare; return; }
        Directory.CreateDirectory(Folder);
        var skills = AssetDatabase.FindAssets("t:SpellData", new[] { "Assets/Data" }).Select(guid => AssetDatabase.LoadAssetAtPath<SpellData>(AssetDatabase.GUIDToAssetPath(guid))).ToArray();
        var sources = new HashSet<string>();
        var localized = skills.Cast<LocalizedData>().Concat(AssetDatabase.FindAssets("t:BuffData", new[] { "Assets/Data/Combat/Buffs/OnHit" })
            .Select(guid => AssetDatabase.LoadAssetAtPath<LocalizedData>(AssetDatabase.GUIDToAssetPath(guid))));
        foreach (var data in localized)
        { sources.Add(AssetDatabase.GetAssetPath(data)); BehemothTextEditor.SyncAsset(data); EditorUtility.SetDirty(data); AssetDatabase.SaveAssetIfDirty(data); }
        foreach (var guid in AssetDatabase.FindAssets("t:EquipmentData", new[] { "Assets/Data/Items/Relics" }))
        {
            var data = AssetDatabase.LoadAssetAtPath<EquipmentData>(AssetDatabase.GUIDToAssetPath(guid));
            if (data.grantedSpell == null) continue;
            sources.Add(AssetDatabase.GetAssetPath(data));
            BehemothTextEditor.SyncAsset(data); EditorUtility.SetDirty(data); AssetDatabase.SaveAssetIfDirty(data);
        }
        var table = BehemothTextEditor.Table;
        var csv = ScriptableObject.CreateInstance<GameTextDatabase>();
        if (File.Exists(BehemothTextEditor.CsvPath)) csv.ImportCsv(File.ReadAllText(BehemothTextEditor.CsvPath));
        foreach (var entry in table.entries.Where(entry => sources.Any(path => entry.source == path || (entry.source ?? "").StartsWith(path + ":")))) csv.Set(entry.key, entry.kr, entry.source);
        File.WriteAllText(BehemothTextEditor.CsvPath, csv.ExportCsv(), new System.Text.UTF8Encoding(true)); Object.DestroyImmediate(csv);
        EditorUtility.SetDirty(table); AssetDatabase.SaveAssetIfDirty(table);
        var errors = skills.Select(skill => skill.TryValidate(out var error) ? null : skill.name + ": " + error).Where(error => error != null).ToList();
        if (HitFxTable.Instance == null) errors.Add("HitFxTable is missing.");
        else if (!HitFxTable.Instance.TryValidate(out var error)) errors.Add(error);
        File.WriteAllText(Folder + "AssetValidation.txt", $"skills={skills.Length}\nerrors={errors.Count}\n" + string.Join("\n", errors));
    }
}
