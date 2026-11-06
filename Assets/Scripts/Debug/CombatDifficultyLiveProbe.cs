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

// Tight deterministic pilot, not a human success-rate claim. Production damage, HP, skill MP,
// cooldowns, attack delays, weak-point geometry and authored reward grants are used unchanged.
public sealed class CombatDifficultyLiveProbe : MonoBehaviour
{
    const string Output = "Assets/Editor/Verification/Results/CombatDifficulty/";
    CombatController combat; CombatSceneView scene;
    PlayerCombatData previousCharacter; int? previousSeed; bool background; float speed;
    BaseInputModule[] modules; string label;
    readonly List<UnityEngine.Object> temporary = new();
    void Awake()
    {
        previousCharacter = RunSession.SelectedCharacter; previousSeed = RunSession.ForcedSeed;
        background = Application.runInBackground; speed = Time.timeScale;
        Application.runInBackground = true; Time.timeScale = 2;
        modules = FindObjectsByType<BaseInputModule>(FindObjectsSortMode.None).Where(item => item.enabled).ToArray();
        foreach (var module in modules) module.enabled = false;
    }
    void OnDestroy()
    {
        RunSession.SelectedCharacter = previousCharacter; RunSession.ForcedSeed = previousSeed;
        Application.runInBackground = background; Time.timeScale = speed;
        foreach (var module in modules) if (module != null) module.enabled = true;
        foreach (var item in temporary) if (item != null) Destroy(item);
    }
    public void Run(string phase) { label = phase; StartCoroutine(Guarded()); }
    IEnumerator Guarded()
    {
        Directory.CreateDirectory(Output);
        File.WriteAllText(Output + label + ".txt", "Scoped deterministic production combat pilot, 2x game time. No normalized damage/HP grants, no free skills, no healing during a fight. Not whole-run or human success-rate verification.\n");
        File.WriteAllText(Output + label + ".csv", "case,act,character,perks,skills,weakpoints,seconds,hp_lost,min_guard,guard_breaks,normal_telegraphs,weakpoint_breaks,casts,guard_duty,result\n");
        var routine = Matrix();
        while (true)
        {
            object current;
            try { if (!routine.MoveNext()) break; current = routine.Current; }
            catch (Exception exception) { File.AppendAllText(Output + label + ".txt", "FAIL " + exception + "\n"); break; }
            yield return current;
        }
        File.AppendAllText(Output + label + ".txt", "COMPLETE\n");
        EditorApplication.delayCall += () => EditorApplication.isPlaying = false;
    }
    IEnumerator Matrix()
    {
        yield return null; yield return null;
        if (label == "presentation") { yield return Presentation(); yield break; }
        combat = FindFirstObjectByType<CombatController>(); scene = FindFirstObjectByType<CombatSceneView>();
        foreach (var flow in FindObjectsByType<GameFlowController>(FindObjectsSortMode.None)) { flow.StopAllCoroutines(); flow.enabled = false; }
        typeof(CombatController).GetField("Completed", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(combat, null);
        FindFirstObjectByType<RunExpansionView>().HideModal(); FindFirstObjectByType<ArcadeHudController>().Close();
        FindFirstObjectByType<DungeonController>().HideNavigation(); FindFirstObjectByType<CombatInputController>().enabled = false;
        combat.SetInfiniteBattle(false);
        var b1 = combat.Content.stages.First(stage => stage.act == 1);
        if (label == "tuned")
            foreach (var budget in AssetDatabase.FindAssets("t:ActGrowthBudget").Select(guid => AssetDatabase.LoadAssetAtPath<ActGrowthBudget>(AssetDatabase.GUIDToAssetPath(guid))))
            { budget.referenceBuilds.Clear(); EditorUtility.SetDirty(budget); AssetDatabase.SaveAssetIfDirty(budget); }
        if (label == "baseline")
        {
            foreach (var encounter in b1.earlyCombats.Distinct()) yield return Fight(encounter, 1, 0, true, true, false, CharacterKind.Warrior);
            var pair = b1.hardCombats.First(item => item.members.Count == 2 && item.members.Select(member => member.monster).Distinct().Count() == 2);
            yield return Fight(pair, 1, 5, true, true, false, CharacterKind.Warrior);
            yield return Fight(pair, 1, 5, false, true, false, CharacterKind.Warrior);
            yield return Fight(b1.bosses[0], 1, 10, true, true, false, CharacterKind.Warrior);
            yield break;
        }
        if (label == "controls")
        {
            var pair = b1.hardCombats.First(item => item.members.Count == 2 && item.members.Select(member => member.monster).Distinct().Count() == 2);
            foreach (var count in new[] { 0, 5 })
            {
                yield return Fight(pair, 1, count, true, true, false, CharacterKind.Warrior);
                yield return Fight(pair, 1, count, false, true, false, CharacterKind.Warrior);
                yield return Fight(pair, 1, count, true, true, true, CharacterKind.Warrior);
            }
            yield return Fight(b1.bosses[0], 1, 10, false, true, false, CharacterKind.Warrior);
            yield return Fight(b1.bosses[0], 1, 10, true, false, false, CharacterKind.Warrior);
            yield return Fight(b1.bosses[0], 1, 10, true, false, true, CharacterKind.Warrior);
            yield return Fight(b1.bosses[0], 1, 0, true, true, false, CharacterKind.Warrior);
            yield return Fight(b1.bosses[0], 1, 10, true, true, false, CharacterKind.Warrior);
            yield break;
        }
        foreach (var stage in combat.Content.stages)
        {
            var act = stage.act;
            var early = stage.earlyCombats.Concat(stage.hardCombats.Where(item => item.members.Count == 1)).Distinct();
            if (label == "roster")
            {
                // Comparable progression and each class's actual class mechanics, not Warrior guard recovery.
                var sample = early.First();
                foreach (var kind in new[] { CharacterKind.Warrior, CharacterKind.Rogue })
                    yield return Fight(sample, act, (act - 1) * 10, true, true, false, kind);
                continue;
            }
            foreach (var encounter in early) yield return Fight(encounter, act, (act - 1) * 10, true, true, false, CharacterKind.Warrior);
            var pairs = stage.hardCombats.Where(item => item.members.Count == 2);
            yield return Fight(pairs.First(item => item.members.Select(member => member.monster).Distinct().Count() > 1), act, (act - 1) * 10 + 5, true, true, true, CharacterKind.Warrior);
            yield return Fight(stage.hardCombats.First(item => item.members.Count == 3 && item.members.Select(member => member.monster).Distinct().Count() == 1), act, (act - 1) * 10 + 8, true, true, true, CharacterKind.Warrior);
            foreach (var encounter in stage.elites.Distinct()) yield return Fight(encounter, act, (act - 1) * 10 + 6, true, true, true, CharacterKind.Warrior);
            foreach (var encounter in stage.bosses.Distinct()) yield return Fight(encounter, act, act * 10, true, true, true, CharacterKind.Warrior);
        }
    }
    RunState Build(CharacterKind kind, int count, bool defense)
    {
        var content = combat.Content; var character = content.characters.First(item => item.character == kind);
        var state = new RunState(character, content.progressionSettings) { Seed = 731103 };
        if (character.startingRelic != null) state.TryEquip(character.startingRelic);
        var perks = new PerkSystem(content.perks);
        // Exact fixed real rewards. A one-for-one choice swap compares defense against offense.
        string[] pattern = defense
            ? new[] { "무기 숙련", "빠른 검", "견고한 방패", "방패 회복", "방어 효율", "무기 숙련", "빠른 검", "집중된 준비", "마력 회복", "빠른 재사용" }
            : new[] { "무기 숙련", "빠른 검", "집중된 준비", "깊은 치명상", "예리한 눈", "무기 숙련", "빠른 검", "집중된 준비", "마력 회복", "빠른 재사용" };
        var available = content.perks.Where(item => PerkSystem.IsAvailable(item, state)).ToArray();
        for (var i = 0; i < count; i++)
        {
            var name = pattern[i % pattern.Length];
            var chosen = available.FirstOrDefault(item => item.displayName == name && !state.ActivePerks.Any(active => active.Data == item && !active.CanStack));
            if (chosen == null) chosen = available.FirstOrDefault(item => !state.ActivePerks.Any(active => active.Data == item && !active.CanStack) && item.modifiers.Any(mod => mod.kind is ModifierKind.NormalDamage or ModifierKind.ChargeDamage or ModifierKind.AttackSpeed));
            if (chosen == null) throw new InvalidOperationException("No valid authored reward for " + kind + "/" + i);
            perks.Apply(state, chosen, false);
        }
        // Explicit moderate acquisition scenario, not best-in-slot or a random-roll mean.
        // Three before B1 boss, seven before B2 boss, eleven before B3 boss (boss relics inherited).
        // Utility/skill-slot drops deliberately count as real acquisitions without assuming free DPS.
        if (label != "baseline")
        {
            var gear = new[] { "날_선_부적", "차지_코일", "기술의_두루마리", "번개_심줄", "검의_방패", "서리_파동의_마도서", "가시_성벽", "충격_방패", "이지스_배터리", "인챈트_파이어의_마도서", "인챈트_아이스의_마도서" };
            var acquired = count == 0 ? 0 : count < 10 ? 1 : count < 15 ? 3 : count < 20 ? 5 : count < 25 ? 7 : count < 30 ? 9 : 11;
            foreach (var name in gear.Take(acquired))
            {
                var item = AssetDatabase.LoadAssetAtPath<EquipmentData>("Assets/Data/Items/Relics/Data_Relic_" + name + ".asset");
                if (item == null || !state.TryEquip(item)) throw new InvalidOperationException("Invalid acquired relic " + name);
            }
        }
        // XP is recorded at reachable checkpoints but doesn't inject extra stats; selected perks above are exact counts.
        var levelUps = Mathf.Max(0, count - (count == 0 ? 0 : count <= 6 ? 1 : count <= 10 ? 3 : count <= 20 ? 6 : 9));
        state.GainExperience(Enumerable.Range(1, levelUps).Sum(content.progressionSettings.RequirementForLevel));
        while (state.PendingPerkChoices > 0) state.ConsumePendingPerkChoice();
        return state;
    }
    IEnumerator Fight(EncounterData encounter, int act, int count, bool skills, bool weakpoints, bool defense, CharacterKind kind)
    {
        combat.ResetEncounter(); var state = Build(kind, count, defense);
        combat.PrepareFixedEncounter(state, encounter, act); combat.BeginPreparedCombat();
        var player = state.Player; var initialHp = player.CurrentHp; var elapsed = 0f; var charging = 0f;
        var minGuard = player.ShieldCurrent; var guardTime = 0f; var breaks = 0; var telegraphs = 0; var weakBreaks = 0;
        var oldShield = player.ShieldState; var states = new Dictionary<MonsterRuntime, MonsterState>();
        var caseName = encounter.name + (defense ? "-defense" : "-offense");
        if (label == "tuned" && kind == CharacterKind.Warrior)
        {
            var budget = AssetDatabase.FindAssets("t:ActGrowthBudget").Select(guid => AssetDatabase.LoadAssetAtPath<ActGrowthBudget>(AssetDatabase.GUIDToAssetPath(guid))).First(item => item.act == act);
            var buildLabel = $"B{act} / {count} perks / {(defense ? "가드 투자" : "공격 투자")}";
            if (!budget.referenceBuilds.Any(build => build.label == buildLabel))
            {
                budget.referenceBuilds.Add(new GrowthReferenceBuild { label = buildLabel, checkpoint = count == act * 10 ? GrowthCheckpoint.PreBoss : count == (act - 1) * 10 ? GrowthCheckpoint.Opening : GrowthCheckpoint.Middle,
                    scenario = GrowthScenario.Required, experience = Enumerable.Range(1, state.Level - 1).Sum(combat.Content.progressionSettings.RequirementForLevel),
                    acquisitionBasis = "현재 획득 구조의 고정 보상 빌드. 아래 퍽·유물 자산 그대로 검증. 성장당 선택·효과를 명시하며 최적 조합이나 무작위 런 평균이 아님. 피로100%, 포션 미사용.",
                    perks = state.ActivePerks.Select(item => new GrowthPerkGrant { perk = item.Data, stacks = item.StackCount }).ToList(), relics = state.EquippedItems.ToList() });
                EditorUtility.SetDirty(budget); AssetDatabase.SaveAssetIfDirty(budget);
            }
        }
        File.AppendAllText(Output + label + ".txt", $"START {caseName}/B{act}/{kind}/{count} perks: normal={player.NormalAttackDamage:F2}, guard={player.ShieldMax:F2}, actual={string.Join(";", state.ActivePerks.Select(item => item.Data.displayName + "x" + item.StackCount))}, relics={string.Join(";", state.EquippedItems.Select(item => item.displayName))}\n");
        yield return null;
        while (combat.IsActive && player.IsAlive && elapsed < 150)
        {
            var dt = Time.deltaTime; elapsed += dt;
            var enemies = combat.Enemies.Where(enemy => enemy.IsAlive).ToArray(); if (enemies.Length == 0) break;
            minGuard = Mathf.Min(minGuard, player.ShieldCurrent);
            if (oldShield != ShieldState.Broken && player.ShieldState == ShieldState.Broken) breaks++;
            oldShield = player.ShieldState;
            foreach (var enemy in enemies)
            {
                var before = states.TryGetValue(enemy, out var prior) ? prior : MonsterState.Idle;
                if (before != enemy.State && enemy.State == MonsterState.Attacking) telegraphs++;
                if (before != enemy.State && enemy.State == MonsterState.Stunned) weakBreaks++;
                states[enemy] = enemy.State;
            }
            // .20s reaction lead, all staggered follow-up hits included. Guarding costs offense time.
            var danger = enemies.Any(enemy => enemy.State == MonsterState.Attacking && enemy.StateTimer <= .20f || enemy.State == MonsterState.Charging && enemy.StateTimer <= .20f);
            player.TrySetGuard(danger); if (player.IsGuarding) { guardTime += dt; charging = 0; yield return null; continue; }
            if (danger) { charging = 0; yield return null; continue; }
            var normal = NormalSegment(enemies);
            if (skills)
            {
                var skill = state.Spellbook.FirstOrDefault(item => item.Cooldown <= 0 && item.Data.mpCost <= player.CurrentMp);
                if (skill != null) combat.TryUseSkill(skill.Data, normal);
                if (!combat.IsActive) break;
            }
            var target = weakpoints ? enemies.Where(enemy => enemy.State == MonsterState.Charging && enemy.WeakPoints.Any(point => !point.IsDestroyed && !point.IsOptional)).OrderBy(enemy => enemy.StateTimer).FirstOrDefault() : null;
            if (target != null)
            {
                if (player.CanStartCharge()) charging += dt;
                if (charging >= player.CurrentChargeDuration) { combat.ExecuteAttack(WeakSegment(target), true); charging = 0; }
            }
            else
            {
                charging = 0;
                if (player.CanNormalAttack()) combat.ExecuteAttack(normal, false);
            }
            yield return null;
        }
        player.TrySetGuard(false);
        var won = combat.Enemies.All(enemy => !enemy.IsAlive);
        var result = won ? "won" : player.IsAlive ? "timeout" : "lost";
        var hpLost = initialHp - player.CurrentHp;
        File.AppendAllText(Output + label + ".csv", $"{caseName},{act},{kind},{count},{skills},{weakpoints},{elapsed:F2},{hpLost:F2},{minGuard:F2},{breaks},{telegraphs},{weakBreaks},{state.SpellCasts},{guardTime / Mathf.Max(.01f, elapsed):F3},{result}\n");
        File.AppendAllText(Output + label + ".txt", $"RESULT {caseName}/{kind}: {result}; seconds={elapsed:F2}, HP lost={hpLost:F2}, guard breaks={breaks}, casts={state.SpellCasts}\n");
        yield return null;
    }
    Vector2 Position(MonsterRuntime target)
    {
        var actors = (IEnumerable)typeof(CombatController).GetField("activeMonsters", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(combat);
        foreach (var actor in actors) if (ReferenceEquals(actor.GetType().GetProperty("Runtime").GetValue(actor), target)) return (Vector2)actor.GetType().GetProperty("Position").GetValue(actor);
        throw new InvalidOperationException("Actor missing");
    }
    AttackSegment NormalSegment(MonsterRuntime[] enemies)
    {
        var guarded = enemies.FirstOrDefault(enemy => enemy.IsDirectionalGuardActive && (enemy.NormalAttack.combatMechanics.directionalGuard.breakByAttackWay & TriggerAttackWayFilter.Horizontal) == 0);
        if (guarded != null)
        {
            var center = Position(guarded);
            return new AttackSegment(center - Vector2.up * 180, center + Vector2.up * 180, combat.Player.SegmentWidth);
        }
        var rect = scene.LogicalArea.rect;
        var ys = enemies.Select(enemy => Position(enemy).y + enemy.Data.BodySize.y * enemy.VisualScale * .25f).ToArray();
        return ys.Concat(ys.SelectMany(a => ys.Select(b => (a + b) * .5f)))
            .Select(y => new AttackSegment(new Vector2(rect.xMin + 35, y), new Vector2(rect.xMax - 35, y), combat.Player.SegmentWidth))
            .OrderByDescending(segment => enemies.Count(enemy => enemy.Data.IntersectsBody(segment, Position(enemy), enemy.VisualScale))).First();
    }
    AttackSegment WeakSegment(MonsterRuntime enemy)
    {
        var points = enemy.WeakPoints.Where(point => !point.IsDestroyed && !point.IsOptional).ToArray();
        return points.SelectMany(a => points.Select(b =>
        {
            var direction = a == b ? Vector2.right : (b.HitShape.Center - a.HitShape.Center).normalized;
            return new AttackSegment(a.HitShape.Center - direction * 65, b.HitShape.Center + direction * 65, combat.Player.SegmentWidth);
        })).OrderByDescending(segment => WeakPointHitResolver.Resolve(segment, points).Count()).First();
    }
    IEnumerator Presentation()
    {
        DontDestroyOnLoad(gameObject);
        yield return UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("OutGameScene");
        var menu = FindFirstObjectByType<OutGameMenuView>(); menu.ShowCharacters(); yield return null;
        var view = menu.selection; var warrior = view.content.characters.FindIndex(item => item.character == CharacterKind.Warrior);
        view.Select(warrior); yield return null;
        if (view.selectionRelic != null && !view.selectionRelic.text.Contains("없음")) throw new InvalidOperationException("Missing no-starter label");
        if (view.selectionRelicIcon != null && view.selectionRelicIcon.enabled) throw new InvalidOperationException("Empty starter still has icon");
        File.AppendAllText(Output + label + ".txt", "PASS Warrior selection handles null starter, shows localized absence and hides empty icon\n");
        var rogue = view.content.characters.FindIndex(item => item.character == CharacterKind.Rogue);
        // Select directly to verify data even when the designer has temporarily hidden a class button.
        if (view.content.IsPlayable(view.content.characters[rogue]))
        {
            view.Select(rogue); yield return null;
            if (view.selectionRelicIcon != null && !view.selectionRelicIcon.enabled) throw new InvalidOperationException("Other class starter icon did not restore");
            File.AppendAllText(Output + label + ".txt", "PASS other playable class starter icon restores\n");
        }
        view.Select(warrior); view.startButton.onClick.Invoke(); yield return null; yield return null;
        var run = FindFirstObjectByType<RunController>();
        if (run.State.EquippedItems.Any() || run.State.Spellbook.Count != 1) throw new InvalidOperationException("Fresh Warrior must start without a relic and with only the basic skill");
        File.AppendAllText(Output + label + ".txt", "PASS actual start button opens a fresh Warrior run with zero relics and only one starting skill\n");
    }
}
#endif
