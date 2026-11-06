using System;
using System.IO;
using System.Linq;
using DungeonSlash;
using UnityEditor;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;
using RunState = DungeonSlash.RunState;

[InitializeOnLoad]
internal static class GrowthPacingVerification
{
    const string Request = "Assets/Editor/Verification/GrowthPacing.request";
    const string Pending = "GrowthPacing.Pending";
    const string Output = GrowthPacingPreparation.Output;
    static double deadline;
    static TestRunnerApi runner;
    static GrowthPacingVerification() => EditorApplication.update += Poll;
    static void Poll()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;
        if (EditorApplication.isPlaying && SessionState.GetBool(Pending, false) && UnityEngine.Object.FindFirstObjectByType<GameFlowController>() != null)
        {
            SessionState.SetBool(Pending, false);
            new GameObject("Growth pacing focused live checks").AddComponent<GrowthPacingLiveProbe>().Run();
            deadline = EditorApplication.timeSinceStartup + 180;
        }
        if (deadline > 0 && EditorApplication.isPlaying && EditorApplication.timeSinceStartup > deadline)
        { EditorApplication.isPlaying = false; deadline = 0; File.AppendAllText(Output + "Live.txt", "TIMEOUT\n"); }
        if (!File.Exists(Request) || EditorApplication.isPlayingOrWillChangePlaymode) return;
        var content = DesignerAssetPaths.Load<GameContent>("Assets/Data/GameContent.asset");
        if (content == null || content.growthPacingRevision < 3) return;
        var command = File.ReadAllText(Request).Trim(); File.Delete(Request);
        if (command == "status")
        {
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            File.WriteAllText(Output + "Status.txt", $"playing={EditorApplication.isPlaying}\nscene={scene.path}\ndirty={scene.isDirty}\n");
            return;
        }
        if (command == "tests")
        {
            runner = ScriptableObject.CreateInstance<TestRunnerApi>();
            runner.RegisterCallbacks(new Results());
            runner.Execute(new ExecutionSettings(new Filter { testMode = TestMode.EditMode, testNames = new[]
            {
                "DungeonSlash.Tests.GrowthPacingTests",
                "DungeonSlash.Tests.BehemothExpansionTests.Planner_FirstSixNormalsSingle_ThenGradualPacks_ElitesNeverRepeat",
                "DungeonSlash.Tests.DungeonSlashCoreTests.DungeonGeneration_CreatesOneElitePerBasementFloor"
            } }));
            return;
        }
        if (command != "verify") return;
        Directory.CreateDirectory(Output);
        try
        {
            Verify(content);
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (scene.path != "Assets/Scenes/MainGameScene.unity" || scene.isDirty) throw new InvalidOperationException("Live checks require saved MainGameScene.");
            SessionState.SetBool(Pending, true); EditorApplication.isPlaying = true;
        }
        catch (Exception exception) { File.AppendAllText(Output + "Static.txt", "ABORTED " + exception + "\n"); Debug.LogException(exception); }
    }
    static void Verify(GameContent content)
    {
        var balance = content.progressionSettings;
        var settings = AssetDatabase.LoadAssetAtPath<DungeonGenerationSettings>("Assets/Data/Settings/Data_DungeonGenerationSettings_미궁_생성_규칙.asset");
        File.WriteAllText(Output + "Static.txt", "Scoped deterministic route counts, not random-run averages or DPS/balance simulations. Full-clear route assumption; short boss-rush routes earn less.\n");
        void Check(bool passed, string message)
        { File.AppendAllText(Output + "Static.txt", (passed ? "PASS " : "FAIL ") + message + "\n"); if (!passed) throw new InvalidOperationException(message); }
        Check(balance.combatPerkDropChance == 0 && balance.goddessExperience == 0, "no stacked combat-perk roll or shrine XP");
        Check(Enumerable.Range(1, 40).All(level => balance.RequirementForLevel(level + 1) > balance.RequirementForLevel(level)), "native XP requirements strictly increase");
        var triples = AssetDatabase.FindAssets("t:EncounterData").Select(guid => AssetDatabase.LoadAssetAtPath<EncounterData>(AssetDatabase.GUIDToAssetPath(guid)))
            .Where(encounter => encounter.category == RoomEncounterType.Combat && encounter.members.Count == 3)
            .Select(encounter => encounter.name + ":" + string.Join(";", encounter.members.Select(member => member.offset.ToString("F4")))).ToHashSet();
        Check(File.ReadAllLines(Output + "ExistingTriplePositions.txt").All(triples.Contains), "every previously authored triple position remains unchanged");
        foreach (var stage in content.stages)
        {
            Check(stage.hardCombats.Any(encounter => encounter.members.Count == 2 && encounter.members.Select(member => member.monster).Distinct().Count() == 1), "B" + stage.act + " authored same-species pairs");
            Check(stage.hardCombats.Any(encounter => encounter.members.Count == 3 && encounter.members.Select(member => member.monster).Distinct().Count() == 1), "B" + stage.act + " authored same-species triples");
        }
        File.WriteAllText(Output + "Routes.csv", "seed,act,base_rooms,normal_combats,elites,shrines,level_perks,total_perk_expectation,preboss_relic_expectation,boss_relics,ending_level,remaining_xp,potential_annex_relics,total_relic_expectation\n");
        foreach (var seed in new[] { 1, 7, 31 })
        {
            var run = new RunState(content.characters.First(character => character.character == CharacterKind.Warrior), balance);
            var planner = new EncounterPlanner(content, seed);
            for (var act = 1; act <= 3; act++)
            {
                run.CurrentAct = act;
                var graph = new DungeonGenerator(settings).Generate(seed, act).Graph;
                var distances = graph.DistancesFrom(graph.StartRoom);
                var normals = graph.Rooms.Where(room => room.Type == RoomEncounterType.Combat).OrderBy(room => distances[room.RoomId]).ThenBy(room => room.RoomId).ToArray();
                var before = run.Level;
                var serial = 0;
                foreach (var room in normals)
                {
                    var encounter = planner.Get(act, RoomEncounterType.Combat, room.RoomId, serial++, run.Level);
                    Check(encounter != null, $"seed{seed}/B{act}/{room.RoomId} valid encounter");
                    var level = run.Level;
                    var experience = encounter.members.Sum(member => member.monster.experienceReward);
                    run.GainExperience(experience);
                    Check(run.Level - level <= 1, $"seed{seed}/B{act}/{room.RoomId} at most one natural level, XP{experience}, requirement{balance.RequirementForLevel(level)}");
                    while (run.PendingPerkChoices > 0) run.ConsumePendingPerkChoice();
                }
                var elites = graph.Rooms.Count(room => room.Type == RoomEncounterType.Elite);
                var shrines = graph.Rooms.Count(room => room.Type == RoomEncounterType.Goddess);
                Check(elites == (act == 1 ? 1 : 2), $"seed{seed}/B{act} elite count1/2/2");
                Check(DungeonGraphValidator.HasExpectedStructure(new DungeonRunState(seed, graph, act), settings), $"seed{seed}/B{act} actual room bounds and connectivity");
                var perks = run.Level - before;
                var perkExpectation = perks + shrines + .75f + .25f;
                var chestExpectation = act == 1 ? 1f : (settings.chestRoomCount + 1) * settings.ChestRelicChance;
                var relicExpectation = elites + chestExpectation + normals.Length * balance.RelicDropChance(act) + .25f + .15f;
                var exploration = settings.exploration;
                var mimicChance = act >= 2 ? exploration.annexCombatChance : 0;
                var annexExpectation = (exploration.concealedEntranceChance + exploration.lockedEntranceChance) * (1 - exploration.annexEventChance)
                    * (mimicChance + (1 - mimicChance) * exploration.annexRelicChance);
                File.AppendAllText(Output + "Routes.csv", string.Join(",", seed, act, graph.Rooms.Count(room => !room.IsOptionalAnnex && !room.IsExplorationAlcove), normals.Length, elites, shrines, perks, perkExpectation, relicExpectation, 1, run.Level, run.Experience, annexExpectation, relicExpectation + 1 + annexExpectation) + "\n");
                if (seed == 7)
                {
                    var budget = AssetDatabase.FindAssets("t:ActGrowthBudget").Select(guid => AssetDatabase.LoadAssetAtPath<ActGrowthBudget>(AssetDatabase.GUIDToAssetPath(guid))).First(item => item.act == act);
                    budget.normalCombatOpportunities = normals.Length; budget.eliteCombatOpportunities = elites; budget.goddessOpportunities = shrines;
                    budget.acquisitionSettings = balance; budget.generationSettings = settings; budget.cumulativeLevelUpPerks = run.Level - 1;
                    budget.inheritedExperience = Enumerable.Range(1, before - 1).Sum(balance.RequirementForLevel);
                    budget.expectedExperience = Enumerable.Range(1, run.Level - 1).Sum(balance.RequirementForLevel) + run.Experience;
                    budget.perkAcquisitions = new()
                    {
                        Count("레벨업: 명시적 seed7 탐색 경로", perks, 1),
                        new GrowthOpportunity { source = "별도 여신상", acquisitionSource = GrowthAcquisitionSource.GoddessPerk },
                        Count("NPC·이벤트", 3, .25f), Count("상인 퍽 구매", 1, .25f)
                    };
                    budget.relicAcquisitions = new()
                    {
                        new GrowthOpportunity { source = "정예 처치", acquisitionSource = GrowthAcquisitionSource.EliteRelic },
                        new GrowthOpportunity { source = "기본 경로 상자: 실제 생성 확률", acquisitionSource = GrowthAcquisitionSource.ChestRelic },
                        new GrowthOpportunity { source = "일반 전투 유물", acquisitionSource = GrowthAcquisitionSource.CombatRelicLoot },
                        new GrowthOpportunity { source = "선택 분기: 생성 가능한 위치·발견·완주 전부 수락 시 잠재 기대", acquisitionSource = GrowthAcquisitionSource.OptionalAnnexRelic },
                        Count("NPC·이벤트", 1, .25f), Count("상인 유물 구매", 1, .15f)
                    };
                    budget.designIntent = "일반 몬스터 XP와 레벨별 증가 요구량 유지. 정예1/2/2 유물, 보스+1 별도. 막당 퍽10~12/유물3~4 목표는 런 보장이 아님. seed7 전체 일반방 탐색 경로와 여신상 수 실측; 이벤트·구매는 미실측 수락 가정. 방 확대의 체력/피로와 다체 압박 가치는 검증 대기.";
                    foreach (var valuation in budget.valuations) valuation.needsDesignerReview = true;
                    EditorUtility.SetDirty(budget); AssetDatabase.SaveAssetIfDirty(budget);
                }
            }
        }
        File.AppendAllText(Output + "Static.txt", "COMPLETE scoped static checks. No XP discarded or overflow deferred. NPC/event0.75 perk/0.25 relic and merchant0.25 perk/0.15 relic are explicit unmeasured assumptions.\n");
    }
    static GrowthOpportunity Count(string source, float opportunities, float rate) => new()
    { source = source, opportunities = opportunities, acquisitionRate = rate, unitsPerAcquisition = 1, assumption = "명시적 탐색/수락 가정. 런 평균 실측 또는 부족분 보장 아님." };
    sealed class Results : ICallbacks
    {
        public void RunStarted(ITestAdaptor testsToRun) => File.WriteAllText(Output + "UnitTests.txt", "Running scoped growth/encounter tests.\n");
        public void TestStarted(ITestAdaptor test) { }
        public void TestFinished(ITestResultAdaptor result)
        { if (!result.Test.IsSuite) File.AppendAllText(Output + "UnitTests.txt", result.Test.FullName + ": " + result.TestStatus + "\n" + result.Message + "\n"); }
        public void RunFinished(ITestResultAdaptor result)
        {
            TestRunnerApi.SaveResultToFile(result, Output + "UnitTests.xml");
            File.AppendAllText(Output + "UnitTests.txt", $"COMPLETE passed={result.PassCount}, failed={result.FailCount}, skipped={result.SkipCount}\n");
        }
    }
}
