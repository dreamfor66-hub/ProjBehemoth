using System;
using System.IO;
using System.Linq;
using DungeonSlash;
using UnityEditor;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;

// Explicit, scoped foreground verification in the already-open editor. Never starts another Unity.
[InitializeOnLoad]
internal static class CombatDifficultyVerification
{
    internal const string Output = "Assets/Editor/Verification/Results/CombatDifficulty/";
    const string Request = "Assets/Editor/Verification/CombatDifficulty.request";
    const string Pending = "CombatDifficulty.Pending";
    static double deadline;
    static TestRunnerApi testRunner;
    static bool testsRunning;
    static CombatDifficultyVerification() => EditorApplication.update += Poll;
    static void Poll()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating || testsRunning) return;
        var pending = SessionState.GetString(Pending, "");
        if (EditorApplication.isPlaying && pending.Length > 0 && UnityEngine.Object.FindFirstObjectByType<CombatController>() != null)
        {
            SessionState.EraseString(Pending);
            new GameObject("Scoped combat difficulty pilot").AddComponent<CombatDifficultyLiveProbe>().Run(pending);
            deadline = EditorApplication.timeSinceStartup + 1200;
        }
        if (deadline > 0 && EditorApplication.isPlaying && EditorApplication.timeSinceStartup > deadline)
        { EditorApplication.isPlaying = false; deadline = 0; File.AppendAllText(Output + "Errors.txt", "TIMEOUT\n"); }
        if (!File.Exists(Request) || EditorApplication.isPlayingOrWillChangePlaymode) return;
        var commands = File.ReadAllLines(Request).Select(line => line.Trim()).Where(line => line.Length > 0).ToArray();
        var command = commands.FirstOrDefault() ?? "";
        if (commands.Length > 1) File.WriteAllLines(Request, commands.Skip(1)); else File.Delete(Request);
        Directory.CreateDirectory(Output);
        if (command == "apply") { ApplyTuning(); return; }
        if (command == "tests")
        {
            testsRunning = true; testRunner = ScriptableObject.CreateInstance<TestRunnerApi>(); testRunner.RegisterCallbacks(new TestResults());
            testRunner.Execute(new ExecutionSettings(new Filter { testMode = TestMode.EditMode, testNames = new[]
            {
                "DungeonSlash.Tests.CombatDifficultyTests", "DungeonSlash.Tests.GrowthPacingTests",
                "DungeonSlash.Tests.DungeonSlashCoreTests.Guard_ExactCapacityBreaksWithoutOverflow_AndMustFullyRecover",
                "DungeonSlash.Tests.DungeonSlashCoreTests.KeyboardGuard_IsActiveOnlyWhileHeldAndDoesNotClearAnExistingGestureGuard",
                "DungeonSlash.Tests.DungeonSlashCoreTests.Shield_IsFullyRestoredAndGuardReadyWhenReturningToNavigation",
                "DungeonSlash.Tests.BehemothExpansionTests.AllClasses_GuardHasNoChip_OrdinaryGuardConsumesGauge"
            } })); return;
        }
        if (command == "status")
        {
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            File.WriteAllText(Output + "Status.txt", $"playing={EditorApplication.isPlaying}\nscene={scene.path}\ndirty={scene.isDirty}\n"); return;
        }
        if (command != "baseline" && command != "tuned" && command != "controls" && command != "roster" && command != "presentation") return;
        var active = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (active.path != "Assets/Scenes/MainGameScene.unity" || active.isDirty)
        { File.WriteAllText(Output + "Errors.txt", "Saved MainGameScene required.\n"); return; }
        SessionState.SetString(Pending, command); EditorApplication.isPlaying = true;
    }
    static void Save(UnityEngine.Object item) { EditorUtility.SetDirty(item); AssetDatabase.SaveAssetIfDirty(item); }
    static void ApplyTuning()
    {
        var content = DesignerAssetPaths.Load<GameContent>("Assets/Data/GameContent.asset");
        var before = Output + "Before.txt";
        if (!File.Exists(before)) File.WriteAllLines(before, content.characters.Select(character => $"{AssetDatabase.GetAssetPath(character)}: guard={character.shieldMax}, normalRegen={character.normalShieldRegen}, brokenRegen={character.brokenShieldRegen}, starter={AssetDatabase.GetAssetPath(character.startingRelic)}")
            .Concat(AssetDatabase.FindAssets("t:MonsterData").Select(guid => AssetDatabase.LoadAssetAtPath<MonsterData>(AssetDatabase.GUIDToAssetPath(guid))).Select(monster => $"{AssetDatabase.GetAssetPath(monster)}: HP={monster.maxHp}")));
        foreach (var character in content.characters)
        {
            character.normalShieldRegen = 1;
            // Class mechanics stay with the other classes; Warrior no longer regenerates while holding guard.
            if (character.character == CharacterKind.Warrior) character.startingRelic = null;
            Save(character);
        }
        var hp = new (string path, float value)[]
        {
            ("B1_Normal_거미",180), ("B1_Normal_경종사냥개",235), ("B1_Normal_고블린사냥꾼",225), ("B1_Normal_해골전사",310), ("B1_Normal_흡혈박쥐",270),
            ("B1_Elite_쌍두문지기",780), ("B1_Elite_움직이는갑옷",650), ("B1_Elite_철갑사마귀",680),
            ("B1_Boss_납골당의종",1550), ("B1_Boss_미궁스핑크스",1800), ("B1_Boss_실짜는공작부인",1450), ("B1_Boss_실인형",115),
            ("B2_Normal_결정성게",300), ("B2_Normal_깃바늘정령",315), ("B2_Normal_엄니순례자",520), ("B2_Normal_장막예언자",440), ("B2_Normal_종토끼",300),
            ("B2_Elite_가면성가수",450), ("B2_Elite_거울나방",850), ("B2_Elite_쌍각파수꾼",1000),
            ("B2_Boss_겨울의일각수",2350), ("B2_Boss_수정등딱지",1800), ("B2_Boss_폭풍의대붕",1700), ("B2_Boss_폭풍해파리",150),
            ("B3_Normal_공허의눈",650), ("B3_Normal_뱀수문장",700), ("B3_Normal_숯불도롱뇽",620), ("B3_Normal_재가고일",480), ("B3_Normal_향로망령",500),
            ("B3_Elite_재의대사제",1050), ("B3_Elite_파계기마수",1450), ("B3_Elite_핏빛백작",1300),
            ("B3_Boss_일식의키메라",3200), ("B3_Boss_잿불왕",3400), ("B3_Boss_잿불의용",4200)
        };
        foreach (var row in hp)
        {
            var path = "Assets/Data/Combat/Monsters/Data_Monster_" + row.path + ".asset";
            var monster = AssetDatabase.LoadAssetAtPath<MonsterData>(path);
            if (monster == null) throw new InvalidOperationException("Missing tuning target: " + path);
            monster.maxHp = row.value; Save(monster);
        }
        var capacity = content.perks.First(perk => perk.displayName == "견고한 방패");
        var capacityStat = capacity.modifiers[0]; capacityStat.value = 15; capacity.modifiers[0] = capacityStat;
        capacity.description = "최대 쉴드가 15 증가합니다."; BehemothTextEditor.SyncAsset(capacity); Save(capacity);
        var efficiency = content.perks.First(perk => perk.displayName == "방어 효율");
        var efficiencyStat = efficiency.modifiers[0]; efficiencyStat.value = .15f; efficiency.modifiers[0] = efficiencyStat;
        efficiency.description = "가드 시 소모하는 쉴드량이 15% 감소합니다."; BehemothTextEditor.SyncAsset(efficiency); Save(efficiency);
        BehemothTextEditor.Table.Set("ui.selection.no_starting_relic", "시작 유물 없음", "CombatDifficulty"); Save(BehemothTextEditor.Table);
        var guide = BehemothTextEditor.Table.Get("ui.tutorial.combat.body");
        const string guardHelp = "가드를 놓으면 게이지가 회복됩니다. 붕괴 시 막지 못한 피해는 체력으로 넘어옵니다.";
        if (!guide.Contains(guardHelp)) BehemothTextEditor.Table.Set("ui.tutorial.combat.body", guide.Replace("키보드에서는 [Space]로 가드할 수 있습니다.", "키보드에서는 [Space]로 가드할 수 있습니다.\n" + guardHelp), "Scripts/UI/ArcadeHudController.cs");
        Save(BehemothTextEditor.Table);
        File.WriteAllText(Output + "Installed.txt", DateTime.UtcNow.ToString("O") + "\nNative HP on individual assets. Warrior starter removed. Shared non-guarding shield recovery1/s. Shield capacity perk+15, efficiency15%. XP/room/reward/weapon/skill values preserved.\n");
    }
    sealed class TestResults : ICallbacks
    {
        public void RunStarted(ITestAdaptor tests) => File.WriteAllText(Output + "Tests.txt", "Scoped guard, class guard, growth and navigation tests.\n");
        public void TestStarted(ITestAdaptor test) { }
        public void TestFinished(ITestResultAdaptor result) { if (!result.Test.IsSuite) File.AppendAllText(Output + "Tests.txt", result.Test.FullName + ": " + result.TestStatus + "\n" + result.Message + "\n"); }
        public void RunFinished(ITestResultAdaptor result)
        {
            TestRunnerApi.SaveResultToFile(result, Output + "Tests.xml");
            File.AppendAllText(Output + "Tests.txt", $"COMPLETE passed={result.PassCount}, failed={result.FailCount}, skipped={result.SkipCount}\n");
            testsRunning = false;
        }
    }
}
