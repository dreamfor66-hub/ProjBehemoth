using System;
using System.IO;
using System.Linq;
using DungeonSlash;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

// Installs existing PNGs and ordinary Images once; never samples/crops paintings at runtime.
[InitializeOnLoad]
internal static class ForegroundPillarPreparation
{
    internal const string Folder = "Docs/Production/ForegroundPillars-2026-11-07/";
    const string Revision = "whole-pillars-v3";
    [Serializable] internal sealed class Placement
    {
        public float x, y, width, height;
        public Rect Rect => new Rect(x, y, width, height);
    }
    [Serializable] internal sealed class Entry
    {
        public string background, left, right;
        public Placement leftPlacement, rightPlacement;
    }
    [Serializable] internal sealed class Manifest { public Entry[] entries; }
    static double next;
    static ForegroundPillarPreparation() => EditorApplication.update += Poll;
    static void Poll()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.timeSinceStartup < next) return;
        next = EditorApplication.timeSinceStartup + 3;
        if (!File.Exists(Folder + "Ready.txt") || File.Exists(Folder + "Installed.txt") && File.ReadAllText(Folder + "Installed.txt").StartsWith(Revision)) return;
        var paths = new[] { "Assets/Scenes/MainGameScene.unity", "Assets/Scenes/Trials/Angular01_Main.unity" };
        if (paths.Any(path => SceneManager.GetSceneByPath(path).isLoaded && SceneManager.GetSceneByPath(path).isDirty)) return;
        try
        {
            foreach (var path in paths)
            {
                var scene = SceneManager.GetSceneByPath(path); var loaded = scene.isLoaded;
                if (!loaded) scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
                try
                {
                    var backdrop = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<StageBackdropView>(true)).Single();
                    PrepareScene(backdrop);
                    EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
                }
                finally { if (!loaded) EditorSceneManager.CloseScene(scene, true); }
            }
            File.WriteAllText(Folder + "Installed.txt", Revision + "\n");
        }
        catch (Exception error) { File.WriteAllText(Folder + "Error.txt", error.ToString()); Debug.LogException(error); next += 60; }
    }
    static Sprite Import(string path)
    {
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) { AssetDatabase.ImportAsset(path); importer = AssetImporter.GetAtPath(path) as TextureImporter; }
        if (importer == null) throw new InvalidOperationException("Missing pillar PNG: " + path);
        if (importer.textureType != TextureImporterType.Sprite || importer.textureCompression != TextureImporterCompression.Uncompressed || importer.spriteImportMode != SpriteImportMode.Single || importer.mipmapEnabled || importer.spriteBorder != Vector4.zero)
        {
            importer.textureType = TextureImporterType.Sprite; importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100; importer.spriteBorder = Vector4.zero;
            importer.mipmapEnabled = false; importer.alphaIsTransparency = true;
            importer.textureCompression = TextureImporterCompression.Uncompressed; importer.maxTextureSize = 2048;
            importer.npotScale = TextureImporterNPOTScale.None;
            var settings = new TextureImporterSettings(); importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect; importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path) ?? throw new InvalidOperationException("Missing imported sprite: " + path);
    }
    internal static void PrepareScene(StageBackdropView backdrop)
    {
        if (!File.Exists(Folder + "Manifest.json")) return;
        var manifest = JsonUtility.FromJson<Manifest>(File.ReadAllText(Folder + "Manifest.json"));
        if (manifest.entries.Any(entry => entry.leftPlacement == null || entry.rightPlacement == null || entry.leftPlacement.width <= 0 || entry.leftPlacement.height <= 0 || entry.rightPlacement.width <= 0 || entry.rightPlacement.height <= 0))
            throw new InvalidOperationException("Pillar placement must retain its source crop's nonzero dimensions.");
        var old = backdrop.background.transform.Find("Foreground Pillars");
        if (old != null) Object.DestroyImmediate(old.gameObject);
        var root = new GameObject("Foreground Pillars", typeof(RectTransform)).GetComponent<RectTransform>();
        root.SetParent(backdrop.background.transform, false);
        root.anchorMin = Vector2.zero; root.anchorMax = Vector2.one; root.offsetMin = root.offsetMax = Vector2.zero;
        var canvas = root.gameObject.AddComponent<Canvas>();
        canvas.overridePixelPerfect = true; canvas.pixelPerfect = false;
        Image Make(string name)
        {
            var image = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image)).GetComponent<Image>();
            image.transform.SetParent(root, false); image.raycastTarget = false; return image;
        }
        backdrop.leftPillar = Make("Left Pillar"); backdrop.rightPillar = Make("Right Pillar");
        backdrop.foregroundPaintings = manifest.entries.Select(entry => new StageBackdropView.ForegroundPainting
        {
            background = AssetDatabase.LoadAssetAtPath<Sprite>(entry.background),
            left = Import(entry.left), right = Import(entry.right),
            leftPlacement = entry.leftPlacement.Rect, rightPlacement = entry.rightPlacement.Rect
        }).ToArray();
        if (backdrop.foregroundPaintings.Any(entry => entry.background == null)) throw new InvalidOperationException("Missing original room painting.");
        root.SetAsLastSibling(); backdrop.RefreshForeground(); EditorUtility.SetDirty(backdrop);
    }
}
