using System;
using System.IO;
using System.Linq;
using DungeonSlash;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
internal static class SixFixesPreparation
{
    internal const string Folder = "Docs/Production/SixFixes-2026-11-02/";
    internal static bool IsPreparing { get; private set; }
    static double next;
    static SixFixesPreparation() => EditorApplication.update += Poll;
    static void Poll()
    {
        if (IsPreparing || EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.timeSinceStartup < next) return;
        if (File.Exists(Folder + "Installed-v4.txt")) { EditorApplication.update -= Poll; return; }
        var view = UnityEngine.Object.FindFirstObjectByType<ExplorationView>(FindObjectsInactive.Include);
        if (view == null || view.gameObject.scene.path != "Assets/Scenes/MainGameScene.unity") return;
        next = EditorApplication.timeSinceStartup + 10; IsPreparing = true;
        try
        {
            Directory.CreateDirectory(Folder);
            InstallSide("엘리트입구"); InstallSide("보스입구"); InstallSide("잠긴문");
            var root = AssetDatabase.LoadAssetAtPath<RoomObjectData>("Assets/Data/Presentation/Exploration/Data_RoomObject_유리덮개.asset");
            root.sidePaintedForRightWall = true; EditorUtility.SetDirty(root); AssetDatabase.SaveAssetIfDirty(root);
            foreach (var name in new[] { "노마법사의펼친책", "성직자", "깃발곁의가시등짐승" })
            {
                var subject = AssetDatabase.LoadAssetAtPath<RoomObjectData>("Assets/Data/Presentation/Exploration/Data_RoomObject_" + name + ".asset");
                subject.rearGazePaintedLeft = true; EditorUtility.SetDirty(subject); AssetDatabase.SaveAssetIfDirty(subject);
            }
            var thirdAct = AssetDatabase.LoadAssetAtPath<FloorArtwork>("Assets/Data/Presentation/Angular/B3.asset");
            thirdAct.wallObjectSupports[1].y = .30f; thirdAct.wallObjectSupports[2].y = .30f;
            EditorUtility.SetDirty(thirdAct); AssetDatabase.SaveAssetIfDirty(thirdAct);
            if (view.wallSearchEffect == null)
            {
                var effect = new GameObject("Wall investigation fragments", typeof(RectTransform), typeof(CanvasRenderer), typeof(WallSearchEffect));
                effect.transform.SetParent(view.objectLayer, false);
                var rect = (RectTransform)effect.transform;
                rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = rect.offsetMax = Vector2.zero;
                view.wallSearchEffect = effect.GetComponent<WallSearchEffect>();
            }
            view.wallSearchEffect.wall = UnityEngine.Object.FindFirstObjectByType<StageBackdropView>(FindObjectsInactive.Include)?.background.rectTransform;
            view.wallSearchEffect.raycastTarget = false;
            var table = BehemothTextEditor.Table;
            table.Set("ui.explore.wall.wait", "가루가 가라앉기를 기다린 뒤 다시 두드린다.", "2026-11-02 paced investigation");
            EditorUtility.SetDirty(table); AssetDatabase.SaveAssetIfDirty(table); BehemothTextEditor.ExportDefault();
            foreach (var label in view.gameObject.scene.GetRootGameObjects().SelectMany(rootObject => rootObject.GetComponentsInChildren<TMPro.TextMeshProUGUI>(true)).Where(label => label.text == "주문서"))
            {
                var binding = label.GetComponent<GameTextBinding>() ?? label.gameObject.AddComponent<GameTextBinding>();
                binding.key = "ui.spellbook.title"; binding.Refresh(); EditorUtility.SetDirty(binding); EditorUtility.SetDirty(label);
            }
            foreach (var guid in AssetDatabase.FindAssets("t:ActGrowthBudget"))
            {
                var budget = AssetDatabase.LoadAssetAtPath<ActGrowthBudget>(AssetDatabase.GUIDToAssetPath(guid));
                foreach (var row in budget.perkAcquisitions.Where(row => row.source == "상인 퍽 구매"))
                { row.acquisitionRate = .25f; row.assumption = "가격 5배: 워리어 퍽 175G. 상인 방문 1회 중 25%에서 퍽 1개 구매하는 미실측 가정. 회복/유물과 경쟁하는 예산이며 첫 상점 구매 보장 없음."; }
                foreach (var row in budget.relicAcquisitions.Where(row => row.source == "상인 유물 구매"))
                { row.acquisitionRate = .15f; row.assumption = "가격 5배, 예: 스킬 슬롯 유물 325G. 방문 1회 중 15%에서 1개 구매하는 미실측 가정. 첫 상점에서 구매를 보장하지 않음."; }
                budget.designIntent = "가격 5배 반영: 보스 전 막당 퍽10/유물2 기대 목표. 상점 의존 감소분은 일반 전투 독립 확률 루팅(퍽28.125%, 유물7.5%)으로 이동. 8전투/6레벨업/여신1/NPC 퍽0.5·유물0.25/상자1/상인 퍽0.25·유물0.15 가정. 시작 유물 제외, 보스 유물+1. 런별 획득 보장·실측 아님. 전투 가치와 B2/B3 적 수치는 변경하지 않음.";
                EditorUtility.SetDirty(budget); AssetDatabase.SaveAssetIfDirty(budget);
            }
            EditorUtility.SetDirty(view);
            EditorSceneManager.MarkSceneDirty(view.gameObject.scene); EditorSceneManager.SaveScene(view.gameObject.scene);
            AssetDatabase.SaveAssets();
            File.WriteAllText(Folder + "Installed.txt", DateTime.UtcNow.ToString("O") + "\nSide artwork bound with alpha-derived geometry. Wall investigation effect serialized in MainGameScene; localized wait text and revised acquisition assumptions saved.\n");
            File.WriteAllText(Folder + "Installed-v2.txt", "Steep side perspective revision; root orientation saved against the loaded data object.\n");
            File.WriteAllText(Folder + "Installed-v3.txt", "Legacy raw spellbook navigation label bound to localized skill title.\n");
            File.WriteAllText(Folder + "Installed-v4.txt", "Rear painting gaze authored independently for three left-looking originals; B3 floor supports lowered to actual masonry footing.\n");
        }
        catch (Exception exception) { File.WriteAllText(Folder + "PreparationError.txt", exception.ToString()); Debug.LogException(exception); }
        finally { IsPreparing = false; }
    }
    static void InstallSide(string name)
    {
        var path = "Assets/Art/World/Exploration/T_UI_World_" + name + "_측면.png";
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        if (importer == null) throw new FileNotFoundException(path);
        importer.textureType = TextureImporterType.Sprite; importer.spriteImportMode = SpriteImportMode.Single;
        importer.alphaIsTransparency = true; importer.mipmapEnabled = false; importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.maxTextureSize = 2048; importer.SaveAndReimport();
        var data = AssetDatabase.LoadAssetAtPath<RoomObjectData>("Assets/Data/Presentation/Exploration/Data_RoomObject_" + name + ".asset");
        data.side = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        var sprites = new[] { data.front, data.side, data.rear, data.usedFront, data.usedSide, data.usedRear }.Where(sprite => sprite != null).Distinct();
        data.SetDerivedGeometry(sprites.Select(ExplorationArtPreparation.Geometry).ToArray());
        EditorUtility.SetDirty(data); AssetDatabase.SaveAssetIfDirty(data);
    }
}
