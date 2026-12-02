using System;
using System.IO;
using System.Linq;
using DungeonSlash;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
internal static class SkillAimPreparation
{
    internal const string Folder = "Assets/Editor/Verification/Results/SkillAiming/";
    static bool prepared;
    // Saved guides do not need rebuilding when another scene opens. In
    // particular, temporary additive migration scenes must not trigger saves.
    static SkillAimPreparation() { EditorApplication.delayCall += Prepare; }
    internal static void Prepare()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode)
        { EditorApplication.delayCall += Prepare; return; }
        if (prepared) return;
        // Never save unrelated, unsaved designer edits as part of preparation.
        for (var index = 0; index < UnityEngine.SceneManagement.SceneManager.sceneCount; index++)
            if (UnityEngine.SceneManagement.SceneManager.GetSceneAt(index).isDirty) return;
        try
        {
            Directory.CreateDirectory(Folder);
            var table = BehemothTextEditor.Table;
            table.Set("ui.skill.target.required", "유효한 대상을 지정하세요.", "SkillAiming");
            table.Set("ui.run.start.magic", "휠로 스킬을 선택합니다. 우클릭을 누르는 동안 범위나 대상을 조준하고, 놓으면 발동합니다. ESC로 취소합니다.", "SkillAiming");
            table.Set("ui.skill.loadout.hint", "휠: 스킬 선택\n우클릭 유지: 조준\n우클릭 해제: 발동\nESC: 취소", "SkillAiming");
            table.Set("ui.arcade.combat.hint", "긋기 공격 · 길게 눌러 긋기 차지\n스페이스: 가드\n휠: 스킬 선택 · 우클릭 유지: 조준 · 해제: 발동", "SkillAiming");
            EditorUtility.SetDirty(table); AssetDatabase.SaveAssetIfDirty(table);
            // Update only matching CSV rows. Preserve unrelated external CSV edits.
            var csv = ScriptableObject.CreateInstance<GameTextDatabase>();
            if (File.Exists(BehemothTextEditor.CsvPath)) csv.ImportCsv(File.ReadAllText(BehemothTextEditor.CsvPath));
            foreach (var entry in table.entries.Where(entry => entry.source == "SkillAiming" || entry.key is "ui.run.start.magic" or "ui.skill.loadout.hint" or "ui.arcade.combat.hint" || (entry.source ?? "").StartsWith("Assets/Data/Items/Spells/") || (entry.source ?? "").StartsWith("Assets/Data/Items/Skills/"))) csv.Set(entry.key, entry.kr, entry.source);
            File.WriteAllText(BehemothTextEditor.CsvPath, csv.ExportCsv(), new System.Text.UTF8Encoding(true)); UnityEngine.Object.DestroyImmediate(csv);
            foreach (var scene in UnityEngine.Object.FindObjectsByType<CombatSceneView>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                var guide = scene.LogicalArea.GetComponentInChildren<SpellAimGuide>(true);
                if (guide == null)
                {
                    var root = new GameObject("Skill aim indicator", typeof(RectTransform), typeof(CanvasRenderer), typeof(SpellAimGuide));
                    root.transform.SetParent(scene.LogicalArea, false); guide = root.GetComponent<SpellAimGuide>();
                }
                guide.input = UnityEngine.Object.FindFirstObjectByType<CombatInputController>(FindObjectsInactive.Include);
                guide.combat = UnityEngine.Object.FindFirstObjectByType<CombatController>(FindObjectsInactive.Include);
                guide.enabled = true; guide.raycastTarget = false;
                var rect = guide.rectTransform; rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = rect.offsetMax = Vector2.zero;
                rect.SetAsLastSibling(); EditorUtility.SetDirty(guide); EditorSceneManager.MarkSceneDirty(scene.gameObject.scene);
                EditorSceneManager.SaveScene(scene.gameObject.scene);
            }
            prepared = true;
            File.WriteAllText(Folder + "Preparation.txt", "Authored skill areas and recipient data saved. Aim indicator serialized. See Runtime.txt and Review.md for verification results.\n");
        }
        catch (Exception exception) { File.WriteAllText(Folder + "PreparationError.txt", exception.ToString()); Debug.LogException(exception); }
    }
}
