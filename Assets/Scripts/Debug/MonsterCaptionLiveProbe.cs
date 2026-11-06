#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using DungeonSlash;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

// Explicit, scoped presentation checks in the existing Editor. No balance/FX suite.
public sealed class MonsterCaptionLiveProbe : MonoBehaviour
{
    public const string Folder = "Docs/Production/MonsterCaptionFix-2026-11-05/";
    const BindingFlags Fields = BindingFlags.Instance | BindingFlags.NonPublic;
    readonly Dictionary<UnityEngine.Object, string> originals = new();
    CombatController combat;
    CombatSceneView scene;
    OctoberReviewLiveProbe practice;
    bool previousBackground;
    PlayerCombatData previousCharacter;
    int failures;

    void Awake()
    {
        previousBackground = Application.runInBackground;
        previousCharacter = RunSession.SelectedCharacter;
        Application.runInBackground = true;
    }

    void OnDestroy()
    {
        Application.runInBackground = previousBackground;
        RunSession.SelectedCharacter = previousCharacter;
    }

    static T Ref<T>(object owner, string field) where T : class =>
        owner.GetType().GetField(field, Fields)?.GetValue(owner) as T;

    void Check(bool passed, string label)
    {
        if (!passed) failures++;
        File.AppendAllText(Folder + "Runtime.txt", (passed ? "PASS " : "FAIL ") + label + "\n");
    }

    public void Run() => StartCoroutine(Safe());

    IEnumerator Safe()
    {
        Directory.CreateDirectory(Folder + "Screens");
        File.WriteAllText(Folder + "Runtime.txt", "Existing Unity Editor. Scoped exact previous-version attack captions, runtime clones only. No art, balance or FX suite.\n");
        if (File.Exists(Folder + "Complete.txt")) File.Delete(Folder + "Complete.txt");
        var stack = new Stack<IEnumerator>(); stack.Push(Matrix());
        while (stack.Count > 0)
        {
            object next;
            try
            {
                if (!stack.Peek().MoveNext()) { stack.Pop(); continue; }
                next = stack.Peek().Current;
                if (next is IEnumerator nested) { stack.Push(nested); continue; }
            }
            catch (Exception error)
            {
                failures++; File.AppendAllText(Folder + "Runtime.txt", "EXCEPTION " + error + "\n"); break;
            }
            yield return next;
        }
        Check(originals.All(pair => pair.Key != null && JsonUtility.ToJson(pair.Key) == pair.Value), "saved monster/attack assets retain their authored serialized values");
        File.AppendAllText(Folder + "Runtime.txt", "COMPLETE failures=" + failures + "; screenshots require actual visual review.\n");
        File.WriteAllText(Folder + "Complete.txt", failures.ToString());
        EditorApplication.delayCall += () => EditorApplication.isPlaying = false;
    }

    MonsterData Clone(string path)
    {
        var source = AssetDatabase.LoadAssetAtPath<MonsterData>(path);
        if (source == null) throw new InvalidDataException(path);
        originals.TryAdd(source, JsonUtility.ToJson(source));
        var copy = Instantiate(source);
        copy.normalAttackInterval = copy.chargeInterval = 999;
        copy.attacks = source.attacks.Select(attack =>
        {
            originals.TryAdd(attack, JsonUtility.ToJson(attack));
            var cloned = Instantiate(attack); cloned.chargeTimeLimit = 6; return cloned;
        }).ToList();
        return copy;
    }

    void PauseFixture(int act = 1)
    {
        combat = FindFirstObjectByType<CombatController>(); scene = FindFirstObjectByType<CombatSceneView>();
        combat.InputPaused = true; combat.enabled = false;
        FindFirstObjectByType<CombatInputController>().enabled = false;
        foreach (var flow in FindObjectsByType<GameFlowController>(FindObjectsSortMode.None)) flow.enabled = false;
        FindFirstObjectByType<RunExpansionView>()?.HideModal();
        FindFirstObjectByType<ExplorationView>()?.SetVisible(false);
        foreach (var mark in FindObjectsByType<RoomWallMarkPainting>(FindObjectsSortMode.None)) mark.enabled = false;
        var backdrop = FindFirstObjectByType<StageBackdropView>();
        if (backdrop != null && backdrop.artwork?.Length >= act)
        {
            backdrop.enabled = false; backdrop.background.sprite = backdrop.artwork[act - 1].walls;
            backdrop.background.color = Color.white;
            foreach (var door in backdrop.doorLayers ?? Array.Empty<Image>()) if (door != null) door.enabled = false;
            foreach (var shadow in backdrop.apertureShadows ?? Array.Empty<RoomApertureShadow>()) if (shadow != null) shadow.Show(null, false);
        }
    }

    IEnumerator Prepare(IReadOnlyList<MonsterData> monsters, int act = 1)
    {
        practice.Setup(CharacterKind.Warrior, false);
        yield return null; yield return null;
        combat = FindFirstObjectByType<CombatController>();
        combat.PrepareEncounter(FindFirstObjectByType<RunController>().State, monsters, act); combat.BeginPreparedCombat();
        PauseFixture(act); yield return null; yield return null; PauseFixture(act);
        Check(combat.Enemies.Where(enemy => monsters.Contains(enemy.Data)).All(enemy => !AssetDatabase.Contains(enemy.Data)), "review actors use runtime data clones");
    }

    MonsterView View(MonsterRuntime runtime) => FindObjectsByType<MonsterView>(FindObjectsSortMode.None)
        .First(view => view.gameObject.activeInHierarchy && Ref<MonsterRuntime>(view, "boundRuntime") == runtime);

    void BindAll()
    {
        foreach (var enemy in combat.Enemies) View(enemy).Bind(enemy);
        // A second pass lets layout see every peer's freshly bound pose.
        foreach (var enemy in combat.Enemies) View(enemy).Bind(enemy);
        Canvas.ForceUpdateCanvases();
    }

    Rect InScene(RectTransform rect)
    {
        var corners = new Vector3[4]; rect.GetWorldCorners(corners);
        var points = corners.Select(point => (Vector2)scene.LogicalArea.InverseTransformPoint(point)).ToArray();
        return Rect.MinMaxRect(points.Min(point => point.x), points.Min(point => point.y), points.Max(point => point.x), points.Max(point => point.y));
    }

    Rect Status(MonsterView view)
    {
        var graphics = new[] { "attackNameLabel", "chargeTimeLabel", "attackNameBackdrop", "chargeTimeBackdrop", "directionalGuardLabel" }
            .Select(field => Ref<Graphic>(view, field)).Where(graphic => graphic != null && graphic.isActiveAndEnabled).ToList();
        var guard = Ref<Image>(view, "directionalGuardFill");
        if (guard != null && guard.isActiveAndEnabled && guard.transform.parent is RectTransform bar)
            graphics.Add(bar.GetComponent<Image>());
        var boxes = graphics.Where(graphic => graphic != null).Select(graphic => InScene(graphic.rectTransform)).ToArray();
        if (boxes.Length == 0) return new Rect();
        return Rect.MinMaxRect(boxes.Min(box => box.xMin), boxes.Min(box => box.yMin), boxes.Max(box => box.xMax), boxes.Max(box => box.yMax));
    }

    static float Gap(Rect a, Rect b)
    {
        var x = Mathf.Max(0, Mathf.Max(a.xMin - b.xMax, b.xMin - a.xMax));
        var y = Mathf.Max(0, Mathf.Max(a.yMin - b.yMax, b.yMin - a.yMax));
        return new Vector2(x, y).magnitude;
    }

    void Inspect(MonsterRuntime runtime, string label, bool requireTimer = true)
    {
        var view = View(runtime); var action = Ref<TextMeshProUGUI>(view, "attackNameLabel");
        var timer = Ref<TextMeshProUGUI>(view, "chargeTimeLabel");
        var prefab=AssetDatabase.LoadAssetAtPath<MonsterView>("Assets/Prefabs/Combat/MonsterView.prefab");
        var comparison=Instantiate(prefab.gameObject,view.transform.parent);
        comparison.SetActive(false);
        var copy=comparison.GetComponent<MonsterView>();
        copy.Root.anchorMin=view.Root.anchorMin;copy.Root.anchorMax=view.Root.anchorMax;copy.Root.pivot=view.Root.pivot;
        copy.Root.anchoredPosition3D=view.Root.anchoredPosition3D;copy.Root.localScale=view.Root.localScale;copy.Root.localRotation=view.Root.localRotation;
        var legacy=comparison.AddComponent<LegacyMonsterCaptionView>();
        legacy.Configure(copy.Root,copy.Painting,Ref<TextMeshProUGUI>(copy,"stateLabel"),Ref<Image>(copy,"hpFill"),
            Ref<TextMeshProUGUI>(copy,"attackNameLabel"),Ref<TextMeshProUGUI>(copy,"chargeTimeLabel"),
            Ref<Image>(copy,"attackNameBackdrop"),Ref<Image>(copy,"chargeTimeBackdrop"),Ref<Image>(copy,"directionalGuardFill"),Ref<TextMeshProUGUI>(copy,"directionalGuardLabel"));
        legacy.presentation=view.presentation;
        // Use untouched prefab geometry/font values, not the new runtime layout.
        Check(Ref<Graphic>(copy,"attackNameLabel")!=action && Ref<Graphic>(copy,"chargeTimeLabel")!=timer,label+" comparison UI uses independent prefab objects");
        foreach(var field in new[]{"attackNameLabel","chargeTimeLabel","attackNameBackdrop","chargeTimeBackdrop"})
        {
            var target=Ref<Graphic>(copy,field);var original=Ref<Graphic>(prefab,field);
            target.rectTransform.anchoredPosition=original.rectTransform.anchoredPosition;
            target.rectTransform.sizeDelta=original.rectTransform.sizeDelta;
            if(target is TextMeshProUGUI t&&original is TextMeshProUGUI o){t.fontSize=o.fontSize;t.enableAutoSizing=o.enableAutoSizing;}
        }
        legacy.Bind(runtime);Canvas.ForceUpdateCanvases();
        foreach(var field in new[]{"attackNameLabel","chargeTimeLabel","attackNameBackdrop","chargeTimeBackdrop"})
        {
            var current=Ref<Graphic>(view,field);var expected=Ref<Graphic>(legacy,field);
            var actualRect=InScene(current.rectTransform);var expectedRect=InScene(expected.rectTransform);
            Check(Vector2.Distance(actualRect.position,expectedRect.position)<.1f&&Vector2.Distance(actualRect.size,expectedRect.size)<.1f,
                label+" exact previous position/size "+field+" actual="+actualRect+" previous="+expectedRect);
            if(current is TextMeshProUGUI t&&expected is TextMeshProUGUI e)
                Check(Mathf.Approximately(t.fontSize,e.fontSize)&&t.enableAutoSizing==e.enableAutoSizing,label+" exact previous font "+field+" ="+t.fontSize);
        }
        Destroy(comparison);
    }

    IEnumerator Capture(string name)
    {
        BindAll(); yield return new WaitForEndOfFrame();
        var frame = ScreenCapture.CaptureScreenshotAsTexture();
        File.WriteAllBytes(Folder + "Screens/" + name + ".png", frame.EncodeToPNG()); Destroy(frame);
    }

    IEnumerator Matrix()
    {
        yield return null; yield return null;
        practice = new GameObject("Scoped monster caption practice clones").AddComponent<OctoberReviewLiveProbe>();
        var spider = Clone("Assets/Data/Combat/Monsters/Data_Monster_B1_Normal_거미.asset");
        yield return Prepare(new[] { spider });
        var enemy = combat.Enemies[0]; var view = View(enemy);
        enemy.BeginNormalAttack(); BindAll(); Inspect(enemy, "spider normal"); yield return Capture("01-Spider-Normal");
        enemy.CompleteNormalAttack(); enemy.StartCharge(scene.LogicalArea.InverseTransformPoint(view.Root.position));
        BindAll(); Inspect(enemy, "spider charge"); yield return Capture("03-Spider-Charge");

        var skeleton = Clone("Assets/Data/Combat/Monsters/Data_Monster_B1_Normal_해골전사.asset");
        var goblin = Clone("Assets/Data/Combat/Monsters/Data_Monster_B1_Normal_고블린사냥꾼.asset");
        yield return Prepare(new[] { skeleton, goblin, spider });
        foreach (var member in combat.Enemies) member.StartCharge(scene.LogicalArea.InverseTransformPoint(View(member).Root.position));
        BindAll(); foreach (var member in combat.Enemies) Inspect(member, "three actors " + member.Data.displayName);
        var blocks = combat.Enemies.Select(member => Status(View(member))).ToArray();

        yield return Capture("04-Three-Charges");

        var bell = Clone("Assets/Data/Combat/Monsters/Data_Monster_B1_Boss_납골당의종.asset");
        var puppet = Clone("Assets/Data/Combat/Monsters/Data_Monster_B1_Boss_실인형.asset");
        bell.supportRoster = new List<MonsterData> { puppet, puppet };
        yield return Prepare(new[] { bell });
        enemy = combat.Enemies.First(member => member.Data == bell); view = View(enemy);
        enemy.StartCharge(scene.LogicalArea.InverseTransformPoint(view.Root.position));
        BindAll(); Check(combat.Enemies.Count == 3, "wide bell review includes two real spawned support actors");
        Inspect(enemy, "wide bell with supports"); yield return Capture("05-Bell-Supports");

        var crab = Clone("Assets/Data/Combat/Monsters/Data_Monster_B2_Boss_수정등딱지.asset");
        yield return Prepare(new[] { crab }, 2);
        enemy = combat.Enemies[0]; enemy.BeginNormalAttack(); BindAll();
        Check(enemy.HasDirectionalGuard, "crab retains actual authored directional guard");
        Inspect(enemy, "guard crab"); yield return Capture("06-Guard-Crab");
    }
}
#endif
