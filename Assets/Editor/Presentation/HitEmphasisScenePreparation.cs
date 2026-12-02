using System;
using System.Linq;
using DungeonSlash;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Save the camera targets in the scene. No runtime reparenting or manual bake is required.
[InitializeOnLoad]
internal static class HitEmphasisScenePreparation
{
    static bool busy;
    internal static bool IsPreparing => busy;
    static HitEmphasisScenePreparation()
    {
        EditorApplication.delayCall += Prepare;
        // This is a startup migration, not a scene-editing callback. Re-running
        // it after scene saves/opens feeds other migrations and reloads the
        // designer's scene setup continuously.
    }

    static void Queue() { if (!busy) EditorApplication.delayCall += Prepare; }

    internal static void Prepare()
    {
        if (busy || EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (EditorApplication.isCompiling || EditorApplication.isUpdating) { Queue(); return; }
        // Opening/restoring scene setups must not discard any unsaved designer work.
        for (var index = 0; index < SceneManager.sceneCount; index++)
        {
            var openScene = SceneManager.GetSceneAt(index);
            if (openScene.isDirty || string.IsNullOrEmpty(openScene.path)) return;
        }
        busy = true;
        var setup = EditorSceneManager.GetSceneManagerSetup();
        try
        {
            var paths = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path)
                .Append("Assets/Scenes/MainGameScene.unity")
                .Concat(setup.Where(scene => scene.isLoaded && !string.IsNullOrEmpty(scene.path)).Select(scene => scene.path))
                .Distinct().Where(path => AssetDatabase.LoadAssetAtPath<SceneAsset>(path) != null).ToArray();
            foreach (var path in paths)
            {
                var scene = SceneManager.GetSceneByPath(path);
                var opened = !scene.isLoaded;
                if (opened) scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
                var changed = false;
                try
                {
                    var views = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<CombatSceneView>(true));
                    var backdrops = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<StageBackdropView>(true)).ToArray();
                    foreach (var view in views)
                    {
                        if (view.LogicalArea == null) continue;
                        var backdrop = backdrops.FirstOrDefault(item => item.background != null);
                        if (view.impactCameraLayers == null || view.impactCameraLayers.Length == 0)
                        {
                            var layers = new[] { backdrop != null ? backdrop.background.rectTransform : null,
                                view.LogicalArea.Find("Actors") as RectTransform,
                                view.LogicalArea.Find("CombatEffects") as RectTransform }.Where(root => root != null).ToArray();
                            if (layers.Length == 0) continue;
                            view.impactCameraLayers = layers;
                            EditorUtility.SetDirty(view);
                            changed = true;
                        }
                        if (view.GetComponent<CombatImpactEmphasis>() == null)
                        {
                            view.gameObject.AddComponent<CombatImpactEmphasis>();
                            changed = true;
                        }
                    }
                    if (changed)
                    {
                        EditorSceneManager.MarkSceneDirty(scene);
                        if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Hit emphasis scene save failed: " + path);
                    }
                }
                finally { if (opened) EditorSceneManager.CloseScene(scene, true); }
            }
        }
        catch (Exception exception) { Debug.LogException(exception); }
        finally
        {
            // Only scenes opened by this migration are closed above. Restoring
            // the unchanged setup would reload the designer's open scenes.
            busy = false;
        }
    }
}
