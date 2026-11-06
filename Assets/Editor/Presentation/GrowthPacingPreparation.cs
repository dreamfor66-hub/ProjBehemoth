using System;
using System.IO;
using System.Linq;
using DungeonSlash;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
internal static class GrowthPacingPreparation
{
    internal const string Output = "Assets/Editor/Verification/Results/GrowthPacing/";
    static double next;
    static GrowthPacingPreparation() => EditorApplication.update += Poll;
    static void Poll()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.timeSinceStartup < next) return;
        next = EditorApplication.timeSinceStartup + 10;
        var content = DesignerAssetPaths.Load<GameContent>("Assets/Data/GameContent.asset");
        if (content == null || content.skillRevision < 6) return;
        if (content.growthPacingRevision >= 3) { EditorApplication.update -= Poll; return; }
        Directory.CreateDirectory(Output);
        try
        {
            var balance = AssetDatabase.LoadAssetAtPath<RunBalanceSettings>("Assets/Data/Settings/Data_RunBalanceSettings_레벨과_보상_규칙.asset");
            var generation = AssetDatabase.LoadAssetAtPath<DungeonGenerationSettings>("Assets/Data/Settings/Data_DungeonGenerationSettings_미궁_생성_규칙.asset");
            if (content.growthPacingRevision == 2)
            {
                balance.actCombatRelicDropChances = new[] { .025f, 0f, 0f };
                generation.relicChestChance = .1f; generation.mimicChestChance = .05f;
                content.growthPacingRevision = 3;
                Save(balance); Save(generation); Save(content);
                return;
            }
            if (content.growthPacingRevision == 1)
            {
                balance.experienceRequirements = Enumerable.Range(1, 30).Select(level => level <= 7 ? 25 + (level - 1) * 7
                    : level <= 14 ? 74 + (level - 8) * 4 : 98 + (level - 14) * 18).ToList();
                balance.experienceRequirementGrowth = 18;
                content.growthPacingRevision = 2;
                Save(balance); Save(content);
                File.WriteAllText(Output + "Curve-v2.txt", "Native XP requirements: " + string.Join(",", balance.experienceRequirements) + "; thereafter+18. No fixed encounter fraction, XP cap, discarded XP or delayed award queue.\n");
                return;
            }
            balance.combatPerkDropChance = 0;
            balance.goddessExperience = 0;
            balance.goddessPerkChoices = 1;
            balance.actCombatRelicDropChances = new[] { .05f, 0f, 0f };
            generation.actRoomRanges = new[] { new Vector2Int(26, 30), new Vector2Int(30, 34), new Vector2Int(34, 38) };
            generation.actEliteCounts = new[] { 1, 2, 2 };
            generation.minimumGoddessRooms = 3;
            generation.eventRoomCount = 3;
            var all = AssetDatabase.FindAssets("t:EncounterData").Select(guid => AssetDatabase.LoadAssetAtPath<EncounterData>(AssetDatabase.GUIDToAssetPath(guid))).ToArray();
            var oldTriples = all.Where(encounter => encounter.category == RoomEncounterType.Combat && encounter.members.Count == 3)
                .Select(encounter => encounter.name + ":" + string.Join(";", encounter.members.Select(member => member.offset.ToString("F4")))).ToArray();
            if (!File.Exists(Output + "ExistingTriplePositions.txt")) File.WriteAllLines(Output + "ExistingTriplePositions.txt", oldTriples);
            const string pairBackup = Output + "ExistingPairPositions.json";
            if (!File.Exists(pairBackup))
                File.WriteAllText(pairBackup, JsonUtility.ToJson(new PairPositions { entries = all
                    .Where(encounter => encounter.category == RoomEncounterType.Combat && encounter.members.Count == 2)
                    .Select(encounter => new PairPosition { path = AssetDatabase.GetAssetPath(encounter), offsets = encounter.members.Select(member => member.offset).ToArray() }).ToArray() }, true));
            var originalPairs = JsonUtility.FromJson<PairPositions>(File.ReadAllText(pairBackup));
            foreach (var encounter in all.Where(encounter => encounter.category == RoomEncounterType.Combat && encounter.members.Count == 2))
            {
                var original = originalPairs.entries.FirstOrDefault(entry => entry.path == AssetDatabase.GetAssetPath(encounter));
                if (original == null) continue;
                var center = original.offsets.Average(offset => offset.x);
                for (var index = 0; index < encounter.members.Count; index++)
                    encounter.members[index].offset = new Vector2(center + (original.offsets[index].x - center) * .85f, original.offsets[index].y);
                Save(encounter);
            }
            foreach (var stage in content.stages)
            {
                var singles = stage.earlyCombats.Concat(stage.hardCombats).Where(encounter => encounter.members.Count == 1)
                    .Select(encounter => encounter.members[0].monster).Distinct().OrderBy(monster => monster.experienceReward).ToArray();
                foreach (var monster in singles)
                {
                    AddPack(stage, monster, 2);
                    if (singles.Take(2).Contains(monster)) AddPack(stage, monster, 3);
                }
                Save(stage);
            }
            var view = UnityEngine.Object.FindFirstObjectByType<CombatSceneView>(FindObjectsInactive.Include);
            if (view != null)
            {
                var serialized = new SerializedObject(view);
                serialized.FindProperty("twoMonsterOffset").vector2Value = new Vector2(230, -35);
                serialized.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.RecordPrefabInstancePropertyModifications(view);
                UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(view.gameObject.scene);
                UnityEditor.SceneManagement.EditorSceneManager.SaveScene(view.gameObject.scene);
            }
            content.progressionSettings = balance;
            content.growthPacingRevision = 1;
            Save(balance); Save(generation); Save(content);
            BehemothTextEditor.ExportDefault();
            AssetDatabase.SaveAssets();
            File.WriteAllText(Output + "Installed.txt", DateTime.UtcNow.ToString("O") + "\nSaved native increasing XP, separate elite/boss relics, no combat perk roll or shrine XP. Pair offsets85%, existing triples unchanged.\n");
        }
        catch (Exception exception) { File.WriteAllText(Output + "PreparationError.txt", exception.ToString()); Debug.LogException(exception); }
    }
    static void Save(UnityEngine.Object value) { EditorUtility.SetDirty(value); AssetDatabase.SaveAssetIfDirty(value); }
    [Serializable] sealed class PairPositions { public PairPosition[] entries; }
    [Serializable] sealed class PairPosition { public string path; public Vector2[] offsets; }
    static void AddPack(StageSetData stage, MonsterData monster, int count)
    {
        var path = "Assets/Data/Dungeon/Encounters/Data_Encounter_" + stage.act + "막_" + monster.displayName.Replace(" ", "") + "_" + count + "체.asset";
        var encounter = AssetDatabase.LoadAssetAtPath<EncounterData>(path);
        if (encounter == null)
        {
            encounter = ScriptableObject.CreateInstance<EncounterData>();
            encounter.id = stage.id + "_" + AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(monster)) + "_Pack" + count;
            encounter.displayName = monster.displayName + " 무리";
            encounter.hint = monster.encounterHint;
            encounter.category = RoomEncounterType.Combat;
            encounter.minimumPlayerLevel = count == 3 && stage.act == 1 ? 7 : stage.minimumPackLevel;
            for (var index = 0; index < count; index++)
                encounter.members.Add(new EncounterMember { monster = monster,
                    offset = new Vector2((index - (count - 1) * .5f) * (count == 2 ? 408 : 370), monster.FormationFootprintOffset - (count == 3 && index != 1 ? 65 : 0)),
                    actionDelay = index * 1.6f });
            AssetDatabase.CreateAsset(encounter, path);
            BehemothTextEditor.SyncAsset(encounter);
        }
        if (!stage.hardCombats.Contains(encounter)) stage.hardCombats.Add(encounter);
        Save(encounter);
    }
}
