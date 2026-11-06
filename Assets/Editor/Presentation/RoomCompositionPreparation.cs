using System.IO;
using DungeonSlash;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
internal static class RoomCompositionPreparation
{
    const string Marker = "Docs/Production/RoomComposition-2026-11-02/Installed-composition-v3.txt";
    static RoomCompositionPreparation() => EditorApplication.update += Prepare;
    static void Prepare()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (File.Exists(Marker)) { EditorApplication.update -= Prepare; return; }
        SetDoor("엘리트입구", new Rect(.35f, .075f, .31f, .64f));
        SetDoor("보스입구", new Rect(.31f, .105f, .38f, .635f));
        SetDoor("잠긴문", new Rect(.13f, .025f, .74f, .95f));
        foreach (var name in new[] { "길위의노마법사", "다친강아지" })
        {
            var data = Load(name); data.sideGazePaintedLeft = true; EditorUtility.SetDirty(data);
        }
        var root = Load("유리덮개");
        root.front = Import("정면"); root.usedFront = Import("수확후"); root.wallRelief = true;
        root.SetDerivedGeometry(new[] { ExplorationArtPreparation.Geometry(root.front), ExplorationArtPreparation.Geometry(root.usedFront) });
        EditorUtility.SetDirty(root);
        var mechanism = Load("벽장치"); mechanism.wallRelief = true; EditorUtility.SetDirty(mechanism);
        var table = BehemothTextEditor.Table;
        table.Set("ui.explore.elitedoor", "정예 · 교차한 칼날의 철문", "2026-11-03 room composition affordance");
        table.Set("ui.explore.bossdoor", "보스 · 사자 문양의 겹문", "2026-11-03 room composition affordance");
        EditorUtility.SetDirty(table); BehemothTextEditor.ExportDefault();
        AssetDatabase.SaveAssets();
        Directory.CreateDirectory(Path.GetDirectoryName(Marker));
        File.WriteAllText(Marker, "Preserved original source PNGs/GUIDs. Saved leaf-only door regions, independent side gaze directions, and shallow root-relief normal/harvested PNG bindings.\n");
        EditorApplication.update -= Prepare;
    }
    static RoomObjectData Load(string name) => AssetDatabase.LoadAssetAtPath<RoomObjectData>("Assets/Data/Presentation/Exploration/Data_RoomObject_" + name + ".asset");
    static void SetDoor(string name, Rect region)
    {
        var data = Load(name); data.doorLeafRegion = region; EditorUtility.SetDirty(data);
    }
    static Sprite Import(string state)
    {
        var path = "Assets/Art/World/Exploration/T_UI_World_혈근부착물_" + state + ".png";
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite; importer.spriteImportMode = SpriteImportMode.Single;
        importer.alphaIsTransparency = true; importer.mipmapEnabled = false; importer.maxTextureSize = 2048;
        importer.textureCompression = TextureImporterCompression.Uncompressed; importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
