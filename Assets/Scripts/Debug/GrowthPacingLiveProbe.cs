#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using DungeonSlash;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using Object = UnityEngine.Object;

public sealed class GrowthPacingLiveProbe : MonoBehaviour
{
    const string Output = "Assets/Editor/Verification/Results/GrowthPacing/";
    readonly List<Object> temporary = new();
    PlayerCombatData previousCharacter;
    int? previousSeed;
    string previousHistory;
    bool previousBackground;
    BaseInputModule[] modules;
    int checks, failures;
    void Awake()
    {
        previousCharacter = RunSession.SelectedCharacter; previousSeed = RunSession.ForcedSeed;
        previousHistory = PlayerPrefs.GetString("Behemoth.EventHistory.v1", "");
        previousBackground = Application.runInBackground; Application.runInBackground = true;
        modules = FindObjectsByType<BaseInputModule>(FindObjectsSortMode.None).Where(module => module.enabled).ToArray();
        foreach (var module in modules) module.enabled = false;
    }
    void OnDestroy()
    {
        RunSession.SelectedCharacter = previousCharacter; RunSession.ForcedSeed = previousSeed;
        Application.runInBackground = previousBackground;
        foreach (var module in modules) if (module != null) module.enabled = true;
        foreach (var item in temporary) if (item != null) Destroy(item);
        if (string.IsNullOrEmpty(previousHistory)) PlayerPrefs.DeleteKey("Behemoth.EventHistory.v1");
        else PlayerPrefs.SetString("Behemoth.EventHistory.v1", previousHistory);
    }
    void Check(bool passed, string message)
    { checks++; if (!passed) failures++; File.AppendAllText(Output + "Live.txt", (passed ? "PASS " : "FAIL ") + message + "\n"); }
    public void Run() => StartCoroutine(Guarded());
    IEnumerator Guarded()
    {
        File.WriteAllText(Output + "Live.txt", "Existing Unity, actual Game captures. Scoped progression/reward/pair and same-species formation checks; not a DPS or whole-run balance test.\n");
        var routine = Matrix();
        while (true)
        {
            object current;
            try { if (!routine.MoveNext()) break; current = routine.Current; }
            catch (Exception exception) { Check(false, exception.ToString()); break; }
            yield return current;
        }
        File.AppendAllText(Output + "Live.txt", $"COMPLETE {checks} checks; {failures} failures\n");
        EditorApplication.delayCall += () => EditorApplication.isPlaying = false;
    }
    IEnumerator Matrix()
    {
        var flow = FindFirstObjectByType<GameFlowController>();
        var combat = FindFirstObjectByType<CombatController>();
        var scene = FindFirstObjectByType<CombatSceneView>();
        var run = FindFirstObjectByType<RunController>();
        RunSession.SelectedCharacter = combat.Content.characters.First(character => character.character == CharacterKind.Warrior);
        RunSession.ForcedSeed = 7; flow.StartNewRun();
        foreach (var controller in FindObjectsByType<GameFlowController>(FindObjectsSortMode.None)) controller.enabled = false;
        FindFirstObjectByType<DungeonController>().HideNavigation();
        FindFirstObjectByType<RunExpansionView>().HideModal();
        var stage = combat.Content.stages.First(item => item.act == 1);
        var selected = combat.Content.stages.SelectMany(item => item.hardCombats).Where(encounter => encounter.members.Count > 1).Distinct().ToArray();
        foreach (var source in selected)
        {
            var encounter = Instantiate(source); temporary.Add(encounter);
            var practiceSpecies = source.members.Select(member => member.monster).Distinct().ToDictionary(species => species, species =>
            {
                var monster = Instantiate(species); temporary.Add(monster);
                monster.maxHp = 50000; monster.normalAttackInterval = monster.chargeInterval = 999;
                return monster;
            });
            encounter.members = source.members.Select(member => new EncounterMember { monster = practiceSpecies[member.monster], offset = member.offset, actionDelay = member.actionDelay }).ToList();
            var act = combat.Content.stages.First(item => item.hardCombats.Contains(source)).act;
            combat.ResetEncounter(); combat.PrepareFixedEncounter(run.State, encounter, act); combat.BeginPreparedCombat();
            yield return null; yield return null;
            Check(combat.Enemies.Count == source.members.Count, source.name + " actual simultaneously present count");
            Check(combat.Enemies.Select(enemy => enemy.Data).Distinct().Count() == source.members.Select(member => member.monster).Distinct().Count(), source.name + " duplicate actors genuinely share one species data asset");
            var actors = (IList)typeof(CombatController).GetField("activeMonsters", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(combat);
            var positions = actors.Cast<object>().Select(actor => (Vector2)actor.GetType().GetProperty("Position").GetValue(actor)).ToArray();
            Check(positions.Select(position => position.x).Distinct().Count() == positions.Length, source.name + " independent positions, no same-ID actor collapse");
            Check(actors.Cast<object>().Select((actor, index) => Mathf.Approximately((float)actor.GetType().GetProperty("VisualScale").GetValue(actor), scene.GetMonsterScale(source.members[index].monster))).All(equal => equal), source.name + " species scale unchanged in group");
            File.AppendAllText(Output + "Live.txt", source.name + " actual positions " + string.Join(";", positions.Select(position => position.ToString("F2"))) + "\n");
            if (positions.Length == 2)
            {
                Check(Mathf.Abs(positions[1].x - positions[0].x) <= Mathf.Abs(source.members[1].offset.x - source.members[0].offset.x) + 1, source.name + " pair uses tightened authored spacing without resizing species");
                var input = FindFirstObjectByType<CombatInputController>();
                var health = combat.Enemies.Select(enemy => enemy.CurrentHp).ToArray();
                var ordered = positions.OrderBy(position => position.x).ToArray();
                var start = ordered[0] + Vector2.left * 180;
                var end = ordered[1] + Vector2.right * 180;
                Vector2 Screen(Vector2 point) => RectTransformUtility.WorldToScreenPoint(scene.UiCamera, scene.LogicalArea.TransformPoint(point));
                void Contact(string method, params object[] values) => typeof(CombatInputController).GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(input, values);
                Contact("Begin", -2, Screen(start)); yield return null;
                var previous = start;
                foreach (var target in ordered.Append(end))
                {
                    for (var step = 1; step <= 3; step++) { Contact("Move", -2, Screen(Vector2.Lerp(previous, target, step / 3f))); yield return null; }
                    previous = target;
                }
                Contact("End", -2, Screen(end), false); yield return new WaitForSeconds(.15f);
                Check(combat.Enemies.Select((enemy, index) => enemy.CurrentHp < health[index]).All(hit => hit), source.name + " physical right-drag path hits both independent actors");
            }
            yield return new WaitForEndOfFrame();
            var image = ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(Output + source.name + ".png", image.EncodeToPNG()); Destroy(image);
        }
        var elite = stage.elites[0].members.Select(member => member.monster).ToArray();
        var reward = run.GetCombatReward(elite, RoomEncounterType.Elite);
        Check(reward.Experience == 0 && reward.Gold > 0, "elite reward does not add level-up XP on top of a relic");
        Check(run.GetGoddessRoomReward().Experience == 0 && run.GoddessPerkChoices == 1, "shrine grants one choice, no simultaneous XP level-up");
        var room = FindFirstObjectByType<DungeonController>().State.Player.CurrentRoom;
        room.Type = RoomEncounterType.Elite;
        var beforeLevel = run.State.Level;
        typeof(GameFlowController).GetMethod("CombatCompleted", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(flow, new object[] { new CombatResult(true, false, elite) });
        yield return new WaitForSeconds(1);
        var rewardPopup = FindFirstObjectByType<RewardPopupView>();
        var confirm = (UnityEngine.UI.Button)typeof(RewardPopupView).GetField("confirmButton", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(rewardPopup);
        confirm.onClick.Invoke(); yield return null;
        var expansion = FindFirstObjectByType<RunExpansionView>();
        Check(run.State.Level == beforeLevel && run.State.PendingPerkChoices == 0, "elite live flow does not become a perk choice");
        Check(flow.State == GameFlowState.PerkChoice, "elite live flow opens relic-selection stage");
        var offers = run.GetRelicChoices(run.State.Seed, room.RoomId + 1000);
        Check(offers.Count > 0, "elite has valid unowned relic candidates");
        yield return new WaitForEndOfFrame();
        var relicImage = ScreenCapture.CaptureScreenshotAsTexture(); File.WriteAllBytes(Output + "EliteRelicChoice.png", relicImage.EncodeToPNG()); Destroy(relicImage);
        var relicCount = run.State.EquippedItems.Count;
        expansion.ActiveChoices.First(choice => choice.button.gameObject.activeInHierarchy && choice.button.interactable).button.onClick.Invoke();
        yield return null;
        Check(run.State.EquippedItems.Count == relicCount + 1, "elite selection actually grants exactly one relic");
        Check(run.GetCombatReward(new[] { combat.MimicMonster }, RoomEncounterType.Chest).Experience == 0, "mimic cannot cause a double level before its chest relic");
        combat.ResetEncounter();
        flow.DebugJumpToChapter(3);
        var thirdRoom = FindFirstObjectByType<DungeonController>().State.Player.CurrentRoom;
        thirdRoom.Type = RoomEncounterType.Boss;
        foreach (var relic in combat.Content.equipment.Where(item => item != null && item.scope == RelicScope.Exclusive && item.exclusiveCharacter == CharacterKind.Warrior))
            if (run.State.ExclusiveCount < RunState.ExclusiveLimit) run.TryGrantRelic(relic);
        var boss = combat.Content.stages.First(item => item.act == 3).bosses[0].members.Select(member => member.monster).ToArray();
        typeof(GameFlowController).GetMethod("CombatCompleted", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(flow, new object[] { new CombatResult(true, false, boss) });
        yield return new WaitForSeconds(1);
        confirm.onClick.Invoke(); yield return null;
        Check(flow.State == GameFlowState.PerkChoice && expansion.IsModalOpen, "final boss offers its relic before the victory screen, including exclusive-cap fallback");
        var beforeBossRelics = run.State.EquippedItems.Count;
        expansion.ActiveChoices.First(choice => choice.button.gameObject.activeInHierarchy && choice.button.interactable).button.onClick.Invoke();
        yield return null;
        Check(run.State.EquippedItems.Count == beforeBossRelics + 1, "final boss grants one additional relic");
        Check(Enumerable.Range(1, 20).All(level => combat.Content.progressionSettings.RequirementForLevel(level + 1) > combat.Content.progressionSettings.RequirementForLevel(level)), "increasing level requirements remain in the installed runtime");
    }
}
#endif
