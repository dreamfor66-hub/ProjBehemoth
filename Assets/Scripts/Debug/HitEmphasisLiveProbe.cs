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
using UnityEngine.UI;
using Object = UnityEngine.Object;

// Explicit scoped live check. Fixtures and every changed profile are runtime clones.
public sealed class HitEmphasisLiveProbe : MonoBehaviour
{
    public const string Folder = "Docs/Production/HitEmphasis-2026-11-06/";
    static readonly BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    static readonly FieldInfo FxCache = typeof(HitFxTable).GetField("cached", BindingFlags.Static | BindingFlags.NonPublic);
    [Serializable] sealed class Row { public string name; public bool passed; public float zoom, roll, speed; }
    [Serializable] sealed class Report { public int failures; public List<Row> cases = new(); }
    readonly Report report = new();
    readonly Dictionary<Object, string> sourceJson = new();
    readonly Dictionary<Object, bool> sourceDirty = new();
    CombatController combat;
    CombatInputController input;
    CombatSceneView scene;
    RunController run;
    PlayerView playerView;
    MonsterView monsterView;
    OctoberReviewLiveProbe practice;
    HitFxTable originalTable, table;
    PlayerCombatData previousCharacter;
    bool background, cleaned;
    float originalTimeScale;
    Vector2 target;
    GameObject fixedPainting;
    Sprite fixedSprite;
    CombatImpactEmphasis Camera => scene.ImpactEmphasis;

    public void Run() => StartCoroutine(Safe());
    void Awake()
    {
        previousCharacter = RunSession.SelectedCharacter;
        background = Application.runInBackground;
        originalTimeScale = Time.timeScale;
        Application.runInBackground = true;
    }
    void OnDestroy() => Cleanup();
    void Remember(Object value)
    {
        if (value == null || sourceJson.ContainsKey(value)) return;
        sourceJson[value] = JsonUtility.ToJson(value); sourceDirty[value] = EditorUtility.IsDirty(value);
    }
    void Check(bool passed, string name)
    {
        if (!passed) report.failures++;
        report.cases.Add(new Row { name = name, passed = passed,
            zoom = scene?.ImpactEmphasis != null ? Camera.CurrentZoom : 1,
            roll = scene?.ImpactEmphasis != null ? Camera.CurrentRoll : 0,
            speed = scene != null ? scene.SimulationScale : 1 });
        File.AppendAllText(Folder + "Runtime.txt", (passed ? "PASS " : "FAIL ") + name + "\n");
    }
    void Contact(string method, params object[] values)
        => typeof(CombatInputController).GetMethod(method, Private).Invoke(input, values);
    Vector2 Screen(Vector2 logical)
        => RectTransformUtility.WorldToScreenPoint(scene.UiCamera, scene.LogicalArea.TransformPoint(scene.LogicalToPresentation(logical)));
    void ResetCamera() { scene.ResetImpactEmphasis(); scene.ResetCameraShake(); }
    void Strike(bool charged)
    {
        combat.SetManualGuard(false); combat.Player.ResetAttackCooldown();
        combat.ExecuteAttack(new AttackSegment(target + Vector2.left * 240, target + Vector2.right * 240, 40), charged);
        scene.ResetCameraShake();
    }
    void MonsterStrike(MonsterAttackType type)
    {
        var active = (IList)typeof(CombatController).GetField("activeMonsters", Private).GetValue(combat);
        var attack = combat.Enemies[0].Data.attacks.First(value => value.type == type);
        typeof(CombatController).GetMethod("ApplyMonsterAttack", Private).Invoke(combat, new object[] { active[0], attack });
        scene.ResetCameraShake();
    }
    static IEnumerator Wait(float seconds)
    {
        var until = Time.realtimeSinceStartup + seconds;
        while (Time.realtimeSinceStartup < until) yield return null;
    }
    void Capture(string name)
    {
        var frame = Object.FindFirstObjectByType<ArcadeRasterCamera>()?.Frame;
        if (frame == null) throw new InvalidOperationException("No live combat framebuffer to capture");
        var previous = RenderTexture.active;
        var width = Mathf.Min(960, frame.width);
        var height = Mathf.Max(1, Mathf.RoundToInt((float)frame.height * width / frame.width));
        var capture = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        try
        {
            Graphics.Blit(frame, capture); RenderTexture.active = capture;
            var texture = new Texture2D(width, height, TextureFormat.RGB24, false);
            texture.ReadPixels(new Rect(0, 0, width, height), 0, 0); texture.Apply();
            File.WriteAllBytes(Folder + "Screens/" + name + ".png", texture.EncodeToPNG()); Object.Destroy(texture);
        }
        finally { RenderTexture.active = previous; RenderTexture.ReleaseTemporary(capture); }
    }
    IEnumerator Sequence(string prefix)
    {
        var began = Time.realtimeSinceStartup;
        for (var index = 0; index < 13; index++)
        {
            while (Time.realtimeSinceStartup < began + index / 12f) yield return null;
            yield return new WaitForEndOfFrame(); Capture(prefix + "-" + index.ToString("00"));
        }
    }
    IEnumerator Safe()
    {
        Directory.CreateDirectory(Folder + "Screens");
        if (File.Exists(Folder + "Complete.txt")) File.Delete(Folder + "Complete.txt");
        File.WriteAllText(Folder + "Runtime.txt", "Scoped existing-Editor runtime check. Real ExecuteAttack/ApplyMonsterAttack, cloned tank/profile data, no balance suite.\n");
        var stack = new Stack<IEnumerator>(); stack.Push(Matrix());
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
                report.failures++; File.AppendAllText(Folder + "Runtime.txt", "EXCEPTION " + error + "\n"); break;
            }
            yield return yielded;
        }
        try { Cleanup(); }
        catch (Exception error) { report.failures++; File.AppendAllText(Folder + "Runtime.txt", "CLEANUP EXCEPTION " + error + "\n"); }
        File.WriteAllText(Folder + "Results.json", JsonUtility.ToJson(report, true));
        File.WriteAllText(Folder + "PlaytestMatrix.md", "# HitFx 강조 연출 런타임 검증\n\n기존 Unity Editor의 실제 전투 경로와 런타임 복제 데이터를 사용했습니다. 캡처 이미지는 별도 시각 검토가 필요합니다.\n\n| 결과 | 검증 | 확대 | 회전 | 전투 속도 |\n|---|---|---:|---:|---:|\n"
            + string.Join("\n", report.cases.Select(row => $"| {(row.passed ? "PASS" : "FAIL")} | {row.name} | {row.zoom:0.000} | {row.roll:0.00} | {row.speed:0.00} |")) + "\n");
        File.AppendAllText(Folder + "Runtime.txt", "COMPLETE failures=" + report.failures + "; captures require separate visual review.\n");
        File.WriteAllText(Folder + "Complete.txt", report.failures.ToString());
    }
    void Cleanup()
    {
        if (cleaned) return; cleaned = true;
        if (scene != null) ResetCamera();
        if (input != null) { input.CancelAll(); input.GuardModifierForVerification = null; }
        if (originalTable != null && FxCache != null) FxCache.SetValue(null, originalTable);
        foreach (var item in sourceJson)
            if (item.Key != null) Check(JsonUtility.ToJson(item.Key) == item.Value && EditorUtility.IsDirty(item.Key) == sourceDirty[item.Key], "production asset unchanged: " + item.Key.name);
        if (table != null) Object.Destroy(table);
        if (fixedPainting != null) Object.Destroy(fixedPainting);
        if (fixedSprite != null) Object.Destroy(fixedSprite);
        RunSession.SelectedCharacter = previousCharacter;
        Application.runInBackground = background;
    }
    IEnumerator Matrix()
    {
        yield return null; yield return null;
        combat = Object.FindFirstObjectByType<CombatController>();
        originalTable = HitFxTable.Instance; Remember(originalTable);
        Remember(combat.Content.characters.First(value => value.character == CharacterKind.Warrior));
        table = Object.Instantiate(originalTable); FxCache.SetValue(null, table);
        practice = new GameObject("Scoped impact emphasis tank fixture").AddComponent<OctoberReviewLiveProbe>();
        practice.Setup(CharacterKind.Warrior, false);
        combat = Object.FindFirstObjectByType<CombatController>(); input = Object.FindFirstObjectByType<CombatInputController>();
        scene = Object.FindFirstObjectByType<CombatSceneView>(); run = Object.FindFirstObjectByType<RunController>();
        playerView = Object.FindFirstObjectByType<PlayerView>(); monsterView = Object.FindFirstObjectByType<MonsterView>();
        foreach (var flow in Object.FindObjectsByType<GameFlowController>(FindObjectsSortMode.None)) { flow.StopAllCoroutines(); flow.enabled = false; }
        input.CancelAll(); input.enabled = false; input.GuardModifierForVerification = false;
        Object.FindFirstObjectByType<RunExpansionView>()?.HideModal();
        combat.InputPaused = false;
        var until = Time.realtimeSinceStartup + 4;
        while (!combat.IsCombatPresentationReady && Time.realtimeSinceStartup < until) yield return null;
        yield return null;
        var active = (IList)typeof(CombatController).GetField("activeMonsters", Private).GetValue(combat);
        target = (Vector2)active[0].GetType().GetProperty("Position").GetValue(active[0]);
        Check(!AssetDatabase.Contains(combat.Enemies[0].Data) && !AssetDatabase.Contains(table), "tank and configurable FX are runtime clones");
        Check(scene.impactCameraLayers.Length >= 3 && Camera != null, "painted camera layers configured without HUD root");
        Check(combat.Player.Data.normalHit.hitFxType == HitFxType.Weak && combat.Player.Data.chargeHit.hitFxType == HitFxType.Strong, "player ordinary and charged attacks select authored Weak/Strong HitFx");

        ResetCamera(); var hp = combat.Enemies[0].CurrentHp; Strike(false); yield return Wait(.1f);
        Check(combat.Enemies[0].CurrentHp < hp && !Camera.IsActive && scene.SimulationScale == 1, "ordinary real player hit damages without emphasis");

        var hud = Object.FindFirstObjectByType<CombatHudView>().transform;
        var hudPosition = hud.position; var hudRotation = hud.rotation; var hudScale = hud.lossyScale;
        ResetCamera(); hp = combat.Enemies[0].CurrentHp; Strike(true); yield return Wait(.1f); yield return new WaitForEndOfFrame();
        Check(combat.Enemies[0].CurrentHp < hp && Camera.CurrentZoom > 1.1f && Camera.CurrentRoll < -.5f && scene.SimulationScale < .15f, "charged real player hit zooms, rolls and slows");
        Check(Vector3.Distance(hud.position, hudPosition) < .01f && Quaternion.Angle(hud.rotation, hudRotation) < .01f && Vector3.Distance(hud.lossyScale, hudScale) < .001f, "HUD remains fixed during camera emphasis");
        var attackSprite = playerView.Painting.sprite; var cooldown = combat.Player.AttackCooldownRemaining; var clock = combat.CombatPresentationTime;
        yield return Wait(.1f);
        Check(playerView.Painting.sprite == attackSprite && playerView.Painting.GetComponent<CombatSpriteAnimator>().State == CombatVisualState.Attack, "authored player Attack painting holds through hit slow");
        File.AppendAllText(Folder + "Runtime.txt", $"CLOCK sample cooldown={cooldown - combat.Player.AttackCooldownRemaining:0.0000} pose={combat.CombatPresentationTime - clock:0.0000} speed={scene.SimulationScale:0.000}\n");
        Check(cooldown - combat.Player.AttackCooldownRemaining < .05f && combat.CombatPresentationTime - clock < .05f, "recovery and pose clocks advance with combat slow");
        Capture("PlayerStrong-Hold");
        Check(Mathf.Approximately(Time.timeScale, originalTimeScale), "global Time.timeScale stays unchanged");
        yield return Wait(.65f);
        Check(!Camera.IsActive && Camera.CurrentZoom == 1 && Camera.CurrentRoll == 0 && scene.SimulationScale == 1, "emphasis and slow automatically return to baseline");
        ResetCamera(); Strike(true); yield return Sequence("PlayerStrong");

        ResetCamera(); var playerHp = combat.Player.CurrentHp; MonsterStrike(MonsterAttackType.Normal); yield return Wait(.1f);
        Check(combat.Player.CurrentHp < playerHp && Camera.CurrentZoom > 1.1f && Camera.CurrentRoll > .5f && scene.SimulationScale < .15f, "real normal monster attack selects MonsterStrike emphasis");
        var monsterSprite = monsterView.Painting.sprite; yield return Wait(.2f);
        Check(monsterView.Painting.sprite == monsterSprite && monsterView.Painting.GetComponent<CombatSpriteAnimator>().State == CombatVisualState.Attack, "authored monster Attack painting holds through hit slow");
        combat.Player.Heal(combat.Player.MaxHp); ResetCamera(); MonsterStrike(MonsterAttackType.Charge); yield return Wait(.1f);
        Check(Camera.CurrentZoom >= 1.19f && Camera.CurrentRoll > 1 && scene.SimulationScale <= .061f, "real monster charged attack selects MonsterHeavy emphasis");
        combat.Player.Heal(combat.Player.MaxHp); ResetCamera(); MonsterStrike(MonsterAttackType.Charge); yield return Sequence("MonsterHeavy");
        combat.Player.Heal(combat.Player.MaxHp);

        var strong = table.Get(HitFxType.Strong); var authored = strong.emphasis;
        strong.emphasis = JsonUtility.FromJson<HitEmphasisProfile>(JsonUtility.ToJson(authored));
        var profile = strong.emphasis;
        profile.enabled = false; ResetCamera(); Strike(true); yield return Wait(.1f);
        Check(!Camera.IsActive && scene.SimulationScale == 1, "per HitFx enabled=false suppresses the entire emphasis");
        profile.enabled = true; profile.zoomEnabled = false; profile.rollEnabled = false; profile.slowEnabled = true;
        ResetCamera(); Strike(true); yield return Wait(.1f);
        Check(Camera.CurrentZoom == 1 && Camera.CurrentRoll == 0 && scene.SimulationScale < .15f, "slow works independently with zoom and roll disabled");
        profile.zoomEnabled = true; profile.rollEnabled = false; profile.slowEnabled = false;
        ResetCamera(); Strike(true); yield return Wait(.1f);
        Check(Camera.CurrentZoom > 1.1f && Camera.CurrentRoll == 0 && scene.SimulationScale == 1, "zoom works independently with roll and slow disabled");
        profile.zoomEnabled = false; profile.rollEnabled = true;
        ResetCamera(); Strike(true); yield return Wait(.1f);
        Check(Camera.CurrentZoom == 1 && Camera.CurrentRoll < -.5f && scene.SimulationScale == 1, "roll works independently with zoom and slow disabled");
        strong.emphasis = authored;

        ResetCamera(); Strike(true); yield return Wait(.1f);
        var body = (RectHitShape)typeof(CombatController).GetMethod("GetPlayerBodyShape", Private).Invoke(combat, null);
        var top = body.Center + Vector2.up * Mathf.Min(body.Size.y * .4f, 100);
        var bottom = body.Center - Vector2.up * Mathf.Min(body.Size.y * .4f, 100);
        foreach (var p in new[] { scene.LogicalArea.rect.center, target, body.Center })
        {
            var mapped = scene.PresentationToLogical(scene.LogicalToPresentation(p));
            var accepted = scene.TryScreenToLogical(Screen(p), scene.UiCamera, out var fromScreen);
            Check(Vector2.Distance(mapped, p) < .01f && accepted && Vector2.Distance(fromScreen, p) < .05f, "camera inverse and real screen coordinate round trip: " + p);
        }
        var bounds = SkillActorPainting.VisibleBounds(playerView.Painting, scene.LogicalArea);
        var playerSelected = false;
        for (var y = bounds.yMin + 5; y < bounds.yMax && !playerSelected; y += 14)
            for (var x = bounds.xMin + 5; x < bounds.xMax && !playerSelected; x += 14)
                playerSelected = SkillActorPainting.Contains(playerView.Painting, scene.LogicalArea, new Vector2(x, y));
        Check(bounds.width > 0 && bounds.height > 0 && playerSelected, "player painting bounds and selection remain reachable through the transformed camera");
        fixedPainting = new GameObject("Scoped fixed companion-style selection fixture", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        var fixedRect = fixedPainting.GetComponent<RectTransform>(); fixedRect.SetParent(scene.LogicalArea, false);
        fixedRect.sizeDelta = new Vector2(80, 80); fixedRect.anchoredPosition = new Vector2(240, 0);
        fixedSprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 1, 1), Vector2.one * .5f);
        var fixedImage = fixedPainting.GetComponent<Image>(); fixedImage.sprite = fixedSprite; fixedImage.raycastTarget = false;
        var fixedWorld = fixedRect.position;
        var fixedLogical = scene.PresentationToLogical(new Vector2(240, 0));
        var fixedBounds = SkillActorPainting.VisibleBounds(fixedImage, scene.LogicalArea);
        Check(SkillActorPainting.Contains(fixedImage, scene.LogicalArea, fixedLogical)
            && !SkillActorPainting.Contains(fixedImage, scene.LogicalArea, scene.PresentationToLogical(new Vector2(340, 0)))
            && fixedBounds.Contains(fixedLogical) && fixedRect.position == fixedWorld,
            "fixed companion-style painting uses canonical selection without camera motion");
        Object.Destroy(fixedPainting); fixedPainting = null; Object.Destroy(fixedSprite); fixedSprite = null;
        var analyzer = new SwipeGestureAnalyzer(); analyzer.Reset(Vector2.zero, 0);
        analyzer.AddSample(new Vector2(20, 0), .02f, .2f); analyzer.AddSample(new Vector2(40, 0), .04f, .2f);
        var gestureBefore = analyzer.TryGetGesture(10, 20, .8f, out var beforeGesture);
        var offset = new Vector2(230, -70); analyzer.Translate(offset);
        var gestureAfter = analyzer.TryGetGesture(10, 20, .8f, out var afterGesture);
        Check(gestureBefore && gestureAfter && Vector2.Distance(afterGesture.TrailStart, beforeGesture.TrailStart + offset) < .01f
            && Mathf.Abs(afterGesture.Speed - beforeGesture.Speed) < .01f && Mathf.Abs(afterGesture.Distance - beforeGesture.Distance) < .01f,
            "camera rebasing preserves multiframe swipe distance and timing history");
        combat.InputPaused = true; var zoom = Camera.CurrentZoom; var roll = Camera.CurrentRoll; clock = combat.CombatPresentationTime;
        yield return Wait(.2f);
        Check(Camera.CurrentZoom == zoom && Camera.CurrentRoll == roll && combat.CombatPresentationTime == clock && combat.CombatDeltaTime == 0, "gameplay pause holds emphasis and simulation without consuming the beat");
        combat.InputPaused = false; yield return Wait(.9f);
        Check(!Camera.IsActive && scene.SimulationScale == 1, "unpause completes and restores the beat");

        // A physically stationary press must not become a swipe as the camera moves.
        ResetCamera(); combat.Player.ResetAttackCooldown();
        var heldScreen = Screen(body.Center);
        hp = combat.Enemies[0].CurrentHp;
        Contact("Begin", 701, heldScreen); MonsterStrike(MonsterAttackType.Charge);
        for (var index = 0; index < 8; index++) { yield return null; Contact("Move", 701, heldScreen); }
        var contacts = (IDictionary)typeof(CombatInputController).GetField("contacts", Private).GetValue(input);
        var held = contacts[701];
        var capturing = held != null && (bool)held.GetType().GetField("Capturing").GetValue(held);
        Check(held != null && !input.IsGuardHeld && !combat.Player.IsGuarding && !capturing && combat.Enemies[0].CurrentHp == hp, "fixed physical screen contact during zoom creates no synthetic swipe or guard");
        Contact("End", 701, heldScreen, false);
        combat.Player.Heal(combat.Player.MaxHp); ResetCamera();
        Contact("Begin", 710, Screen(top)); Contact("Move", 710, Screen(bottom));
        Check(combat.Player.IsGuarding, "downward guard press enters guard before overlapping contacts");
        MonsterStrike(MonsterAttackType.Charge); combat.Player.Heal(combat.Player.MaxHp);
        for (var cycle = 0; cycle < 3; cycle++)
        {
            Contact("Begin", 711, Screen(target)); Contact("Move", 711, Screen(target + Vector2.right * 20));
            yield return null; Check(combat.Player.IsGuarding, "overlap cycle " + cycle + ": second contact preserves held guard");
            Contact("End", 710, Screen(bottom), false); yield return null;
            Check(!combat.Player.IsGuarding, "overlap cycle " + cycle + ": guard lift releases while second finger remains");
            Contact("Begin", 710, Screen(top)); Contact("Move", 710, Screen(bottom)); yield return null;
            Check(combat.Player.IsGuarding, "overlap cycle " + cycle + ": guard repress works without clearing other finger");
            Contact("End", 711, Screen(target), false); yield return null;
            Check(combat.Player.IsGuarding, "overlap cycle " + cycle + ": other finger lift preserves guard");
        }
        Contact("End", 710, Screen(bottom), false); yield return null;
        Check(!input.IsGuardHeld && !combat.Player.IsGuarding, "last guard contact release leaves no stuck guard");

        ResetCamera(); combat.Player.Heal(combat.Player.MaxHp);
        MonsterStrike(MonsterAttackType.Normal); MonsterStrike(MonsterAttackType.Charge); yield return Wait(.1f);
        Check(Camera.CurrentZoom <= 1.201f && scene.SimulationScale >= .059f, "overlapping hits choose strongest beat without cumulative zoom or multiplied slow");
        ResetCamera(); Check(!Camera.IsActive && scene.SimulationScale == 1, "explicit reset restores camera and simulation immediately");

        // Connected impacts still use HitFx when a monster guard absorbs HP
        // damage, or a charge cuts only an exposed weak point outside the body.
        var enemy = combat.Enemies[0];
        var guardData = enemy.NormalAttack.combatMechanics.directionalGuard;
        enemy.NormalAttack.combatMechanics.directionalGuard = new DirectionalGuardData { enabled = true, maxGuard = 10000 };
        typeof(MonsterRuntime).GetField("directionalGuardActive", Private).SetValue(enemy, true);
        typeof(MonsterRuntime).GetField("directionalGuardCurrent", Private).SetValue(enemy, 10000f);
        hp = enemy.CurrentHp; Strike(true); yield return Wait(.1f);
        Check(enemy.CurrentHp == hp && Camera.CurrentZoom > 1.1f && scene.SimulationScale < .15f, "outgoing charge absorbed by monster guard still uses its authored HitFx emphasis");
        enemy.NormalAttack.combatMechanics.directionalGuard = guardData;
        typeof(MonsterRuntime).GetField("directionalGuardActive", Private).SetValue(enemy, false);
        ResetCamera(); enemy.StartCharge(target); enemy.MoveWeakPoints(Vector2.right * 1500);
        var weakPoint = enemy.WeakPoints.First(point => point.IsActive && !point.IsOptional);
        var remainingHits = weakPoint.RemainingHits;
        hp = enemy.CurrentHp; combat.Player.ResetAttackCooldown();
        var weakCenter = weakPoint.HitShape.Center;
        combat.ExecuteAttack(new AttackSegment(weakCenter + Vector2.left * 60, weakCenter + Vector2.right * 60, 40), true);
        yield return Wait(.1f);
        Check(weakPoint.RemainingHits < remainingHits && enemy.CurrentHp == hp && Camera.CurrentZoom > 1.1f && scene.SimulationScale < .15f, "weak-point-only charge impact still uses its authored HitFx emphasis");
        enemy.EndCharge(); ResetCamera();
        Strike(true); combat.enabled = false;
        Check(!Camera.IsActive && scene.SimulationScale == 1, "controller disable cancels emphasis"); combat.enabled = true;
        combat.Player.Heal(combat.Player.MaxHp);
        combat.Enemies[0].TakeDamage(combat.Enemies[0].CurrentHp - 1); ResetCamera(); Strike(true);
        Check(!combat.Enemies[0].IsAlive && !combat.IsActive, "final real charged hit enters victory while retaining impact");
        yield return Wait(1.2f);
        Check(!Camera.IsActive && scene.SimulationScale == 1, "final-kill presentation completes and restores camera/slow");
        combat.ResetEncounter();
        Check(!combat.IsActive && !Camera.IsActive && scene.SimulationScale == 1, "encounter reset leaves normal camera and simulation");
        Check(Mathf.Approximately(Time.timeScale, originalTimeScale), "all cases preserve global time scale");
    }
}
#endif
