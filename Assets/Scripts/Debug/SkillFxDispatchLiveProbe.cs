#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using DungeonSlash;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

// Explicit opt-in artwork check. Every painting must be spawned by TryUseSkill,
// using an unchanged runtime clone of a saved skill. Never calls Play directly.
public sealed class SkillFxDispatchLiveProbe : MonoBehaviour
{
    public const string Folder = "Docs/Production/MonsterSkills-2026-11-05/FXDispatch/";
    static readonly HitFxType[] Types = { HitFxType.FireBurst, HitFxType.IceBurst, HitFxType.LightningBurst,
        HitFxType.PoisonBurst, HitFxType.ArcaneBurst, HitFxType.SupportBurst, HitFxType.ShieldImpact };
    static readonly BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

    [Serializable] sealed class CaseResult
    {
        public string type, source, sourceHashBefore, sourceHashAfter, character, painting, screenshot;
        public bool accepted, savedSourceUnchanged, sourceWasDirty, sourceDirtyAfter;
        public int spawnedPaintings;
        public Vector2 castOrigin, impactPosition;
    }
    [Serializable] sealed class Report { public int failures; public List<CaseResult> cases = new(); }
    readonly Report report = new();
    PlayerCombatData previousCharacter;
    bool previousBackground;
    CombatController combat;
    CombatInputController input;
    CombatSceneView scene;
    RunController run;
    OctoberReviewLiveProbe practice;

    void Awake()
    {
        previousCharacter = RunSession.SelectedCharacter;
        previousBackground = Application.runInBackground;
        Application.runInBackground = true;
    }
    void OnDestroy()
    {
        RunSession.SelectedCharacter = previousCharacter;
        Application.runInBackground = previousBackground;
    }
    public void Run(string selection = "all") => StartCoroutine(Safe(selection));
    void Check(bool passed, string label)
    {
        if (!passed) report.failures++;
        File.AppendAllText(Folder + "Runtime.txt", (passed ? "PASS " : "FAIL ") + label + "\n");
    }
    static string Hash(string path)
    {
        using var hash = SHA256.Create();
        return BitConverter.ToString(hash.ComputeHash(File.ReadAllBytes(path))).Replace("-", "").ToLowerInvariant();
    }
    static HitData FirstHit(SpellData skill) => skill.indicators.Count > 0
        ? skill.Hit(skill.indicators[0].hitId) : skill.hits.FirstOrDefault();
    static bool Selected(HitFxType type, string selection) => selection == "all" || selection == "verify"
        || selection.Split(',').Any(value => string.Equals(value.Trim(), type.ToString(), StringComparison.OrdinalIgnoreCase));

    IEnumerator Safe(string selection)
    {
        Directory.CreateDirectory(Folder + "Screens");
        if (File.Exists(Folder + "Complete.txt")) File.Delete(Folder + "Complete.txt");
        File.WriteAllText(Folder + "Runtime.txt", "Existing Editor; scoped seven authored FX dispatch check. "
            + "Production CombatController.TryUseSkill, runtime skill/enemy clones, no asset writes or balance suite.\n");
        var stack = new Stack<IEnumerator>(); stack.Push(Matrix(selection));
        while (stack.Count > 0)
        {
            object yielded;
            try
            {
                if (!stack.Peek().MoveNext()) { stack.Pop(); continue; }
                yielded = stack.Peek().Current;
                if (yielded is IEnumerator nested) { stack.Push(nested); continue; }
            }
            catch (Exception error)
            {
                report.failures++;
                File.AppendAllText(Folder + "Runtime.txt", "EXCEPTION " + error + "\n");
                break;
            }
            yield return yielded;
        }
        File.WriteAllText(Folder + "Results.json", JsonUtility.ToJson(report, true));
        File.AppendAllText(Folder + "Runtime.txt", "COMPLETE failures=" + report.failures
            + "; screenshots require separate visual review.\n");
        File.WriteAllText(Folder + "Complete.txt", report.failures.ToString());
        EditorApplication.delayCall += () => EditorApplication.isPlaying = false;
    }

    IEnumerator Matrix(string selection)
    {
        yield return null; yield return null;
        var selected = Types.Where(type => Selected(type, selection)).ToArray();
        Check(selected.Length > 0, "valid scoped FX selection: " + selection);
        var savedSkills = AssetDatabase.FindAssets("t:SpellData", new[] { "Assets/Data" })
            .Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<SpellData>)
            .Where(skill => skill != null && skill.TryValidate(out _)).ToArray();
        var savedTable = AssetDatabase.LoadAssetAtPath<HitFxTable>("Assets/Data/Combat/Resources/HitFxTable.asset");
        Check(savedTable != null && HitFxTable.Instance == savedTable, "production Resources resolves saved HitFx table");
        practice = new GameObject("Scoped FX dispatch runtime practice").AddComponent<OctoberReviewLiveProbe>();

        foreach (var type in selected)
        {
            // Prefer a one-indicator offensive spell. Support also covers the
            // separate directly selected actor dispatch branch (no indicator).
            var source = savedSkills.Where(skill => FirstHit(skill)?.hitFxType == type)
                .OrderBy(skill => skill.allegiance == SkillAllegiance.Offensive ? 0 : 1)
                .ThenBy(skill => skill.indicators.Count == 1 ? 0 : skill.indicators.Count == 0 ? 1 : 2)
                .ThenBy(skill => skill.indicators.Count).ThenBy(skill => skill.mpCost)
                .ThenBy(AssetDatabase.GetAssetPath).FirstOrDefault();
            Check(source != null, type + " saved representative exists");
            if (source == null) continue;
            var path = AssetDatabase.GetAssetPath(source);
            var serializedSource = JsonUtility.ToJson(source);
            var row = new CaseResult { type = type.ToString(), source = path, sourceHashBefore = Hash(path), sourceWasDirty = EditorUtility.IsDirty(source) };
            report.cases.Add(row);
            var character = source.allowedCharacters.Count > 0 ? source.allowedCharacters[0] : CharacterKind.Warrior;
            row.character = character.ToString();
            practice.Setup(character, false);
            combat = FindFirstObjectByType<CombatController>(); input = FindFirstObjectByType<CombatInputController>();
            scene = FindFirstObjectByType<CombatSceneView>(); run = FindFirstObjectByType<RunController>();
            input.CancelAll(); input.enabled = false;
            foreach (var flow in FindObjectsByType<GameFlowController>(FindObjectsSortMode.None)) flow.enabled = false;
            FindFirstObjectByType<RunExpansionView>()?.HideModal();
            combat.InputPaused = false; combat.enabled = false; combat.SetManualGuard(false);
            var framingDeadline = Time.realtimeSinceStartup + 5;
            while (!combat.IsCombatPresentationReady && Time.realtimeSinceStartup < framingDeadline) yield return null;
            yield return null;
            FindFirstObjectByType<RunExpansionView>()?.HideModal();
            Check(combat.Enemies.All(enemy => !AssetDatabase.Contains(enemy.Data)), type + " practice enemies are runtime clones");

            var clone = Instantiate(source); clone.name = source.name;
            Check(!AssetDatabase.Contains(clone) && JsonUtility.ToJson(source) == JsonUtility.ToJson(clone),
                type + " saved skill cloned without authored-value edits");
            run.State.RememberSpell(clone); run.State.RuntimeFor(clone).ResetCooldown(); combat.Player.RefillMp();
            // Each evidence frame belongs to this cast only. A paused preceding
            // case must not leave its floating name/damage on the next capture.
            foreach (var number in FindObjectsByType<DamageNumberView>(FindObjectsSortMode.None)) Destroy(number.gameObject);
            foreach (var effect in FindObjectsByType<SkillImpactPainting>(FindObjectsSortMode.None)) Destroy(effect.gameObject);
            yield return null;

            var aim = Aim(clone);
            Check(aim != null && aim.Valid && aim.Ready, type + " production aim valid and ready");
            if (aim == null || !aim.Valid || !aim.Ready) { Destroy(clone); input.enabled = true; combat.enabled = true; continue; }
            var entry = HitFxTable.Instance.Get(type);
            Check(entry?.impactPainting != null, type + " authored impact assigned");
            if (entry?.impactPainting == null) { Destroy(clone); input.enabled = true; combat.enabled = true; continue; }
            row.castOrigin = aim.Origin;
            row.impactPosition = clone.IsActorTargeted ? aim.Target.Position : aim.Indicators[0].Center;
            row.painting = AssetDatabase.GetAssetPath(entry.impactPainting);
            var casts = run.State.SpellCasts; var mp = combat.Player.CurrentMp;
            // StartCoroutine dispatches the first indicator immediately. Freeze
            // only after real casting, preserving its first complete painting.
            row.accepted = combat.TryUseSkill(clone, aim.Origin);
            combat.InputPaused = true;
            var spawned = FindObjectsByType<SkillImpactPainting>(FindObjectsSortMode.None);
            row.spawnedPaintings = spawned.Length;
            Check(row.accepted && run.State.SpellCasts == casts + 1, type + " actual TryUseSkill accepted exactly one cast");
            Check(row.accepted && Mathf.Approximately(combat.Player.CurrentMp, mp - clone.mpCost)
                && run.State.RuntimeFor(clone).Cooldown > 0, type + " real cast spends authored MP and starts cooldown");
            var impact = spawned.Select(effect => effect.GetComponent<Image>()).FirstOrDefault(image => image.sprite == entry.impactPainting);
            Check(impact != null, type + " actual cast spawned shared-table impact PNG");
            if (impact != null)
            {
                var rect = impact.rectTransform;
                Check(Mathf.Approximately(impact.color.a, 1) && !impact.raycastTarget
                    && Vector2.Distance(rect.anchoredPosition, row.impactPosition) < .01f,
                    type + " complete first-frame impact at resolved aim position");
                var expectedSize = entry.impactPainting.rect.size * (entry.paintingSize / Mathf.Max(entry.impactPainting.rect.width, entry.impactPainting.rect.height));
                Check(Vector2.Distance(rect.sizeDelta, expectedSize) < .01f && rect.localScale == Vector3.one
                    && rect.localRotation == Quaternion.identity, type + " actual dispatch retains authored composition size");
            }
            FindFirstObjectByType<RunExpansionView>()?.HideModal();
            Canvas.ForceUpdateCanvases(); yield return new WaitForEndOfFrame();
            Check(impact != null && impact.isActiveAndEnabled && impact.canvasRenderer.absoluteDepth >= 0,
                type + " dispatched painting submitted to live Canvas");
            row.screenshot = "Screens/" + type + "-ActualCast.png";
            var shot = ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(Folder + row.screenshot, shot.EncodeToPNG()); Destroy(shot);
            row.sourceHashAfter = Hash(path); row.sourceDirtyAfter = EditorUtility.IsDirty(source);
            row.savedSourceUnchanged = row.sourceHashBefore == row.sourceHashAfter && serializedSource == JsonUtility.ToJson(source)
                && row.sourceWasDirty == row.sourceDirtyAfter;
            Check(row.savedSourceUnchanged, type + " saved skill asset and pre-existing dirty state unchanged");
            foreach (var effect in spawned) if (effect != null) Destroy(effect.gameObject);
            // Cancel any delayed later indicators before disposing this clone.
            combat.ResetEncounter(); Destroy(clone);
            combat.enabled = true; input.enabled = true; yield return null;
        }
        Check(report.cases.Count == selected.Length, "all selected FX families exercised through production skill dispatch");
    }

    SkillAimState Aim(SpellData skill)
    {
        var actors = ((IEnumerable)typeof(CombatController).GetMethod("SkillActors", Private).Invoke(combat, null))
            .Cast<SkillActor>().ToArray();
        if (!skill.IsActorTargeted)
        {
            var target = actors.First(actor => actor.Kind == (skill.allegiance == SkillAllegiance.Offensive
                ? SkillActorTargets.Enemies : SkillActorTargets.Self));
            var offset = skill.indicators[0].Resolve(Vector2.zero).Center;
            return combat.BuildSkillAim(skill, target.Position - offset);
        }
        foreach (var actor in actors.Where(actor => (skill.actorTargets & actor.Kind) != 0)
            .OrderBy(actor => actor.Kind == SkillActorTargets.Self ? 0 : 1))
        {
            var points = new List<Vector2> { actor.Position };
            if (actor.Buffs.Monster != null)
                points.AddRange(actor.Buffs.Monster.Data.BodyShapes(actor.Position, actor.Buffs.Monster.VisualScale).Select(shape => shape.Center));
            else
                for (var y = 1; y < 5; y++) for (var x = 1; x < 5; x++)
                    points.Add(actor.Bounds.min + Vector2.Scale(actor.Bounds.size, new Vector2(x / 5f, y / 5f)));
            foreach (var point in points)
            {
                var aim = combat.BuildSkillAim(skill, point);
                if (aim.Valid) return aim;
            }
        }
        return null;
    }
}
#endif
