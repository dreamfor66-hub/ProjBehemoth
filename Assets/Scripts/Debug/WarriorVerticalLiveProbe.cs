#if UNITY_EDITOR
using System.Collections;
using System.IO;
using System.Reflection;
using DungeonSlash;
using UnityEngine;
using UnityEngine.UI;

// Focused production input/painting checks. Practice enemies are runtime clones.
public sealed class WarriorVerticalLiveProbe : MonoBehaviour
{
    string Folder = "Assets/Editor/Verification/Results/WarriorVertical-2026-11-05/";
    CombatController combat;
    CombatInputController input;
    CombatSceneView scene;
    PlayerView player;
    Image body;
    CombatSpriteAnimator pose;
    int failures;
    bool background;
    PlayerCombatData savedCharacter;

    void Awake()
    {
        background = Application.runInBackground;
        Application.runInBackground = true;
        savedCharacter = RunSession.SelectedCharacter;
    }
    void OnDestroy()
    {
        Application.runInBackground = background;
        RunSession.SelectedCharacter = savedCharacter;
        if (input != null) input.GuardModifierForVerification = null;
    }
    static T Ref<T>(object owner, string field) => (T)owner.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(owner);
    void Contact(string method, params object[] args) => typeof(CombatInputController).GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(input, args);
    Vector2 ScreenAt(Vector2 point) => RectTransformUtility.WorldToScreenPoint(scene.UiCamera, scene.LogicalArea.TransformPoint(point));
    void Check(bool ok, string message)
    {
        File.AppendAllText(Folder + "Runtime.txt", (ok ? "PASS " : "FAIL ") + message + "\n");
        if (!ok) failures++;
    }
    IEnumerator Capture(string name)
    {
        yield return new WaitForEndOfFrame();
        var frame = ScreenCapture.CaptureScreenshotAsTexture();
        File.WriteAllBytes(Folder + name + ".png", frame.EncodeToPNG());
        Destroy(frame);
    }
    Vector2 Axis(SwordSwingDirection direction) => direction switch
    {
        SwordSwingDirection.LeftToRight => Vector2.right,
        SwordSwingDirection.RightToLeft => Vector2.left,
        SwordSwingDirection.TopToBottom => Vector2.down,
        _ => Vector2.up
    };
    bool OverButton(Vector2 screen) => (bool)typeof(CombatInputController).GetMethod("OverButton", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(input, new object[] { screen });
    Vector2 BottomStrokePoint()
    {
        // The bottom HUD owns its buttons. Begin the upward stroke on the battle
        // surface above that HUD, rather than synthesizing a click on skill slot 2.
        foreach (var distance in new[] { 180f, 140f, 100f })
        {
            var point = ScreenAt(scene.MonsterPosition + Vector2.down * distance);
            if (!OverButton(point)) return point;
        }
        return ScreenAt(scene.MonsterPosition + Vector2.down * 100);
    }
    IEnumerator Stroke(int id, SwordSwingDirection direction, bool charged, bool capture)
    {
        combat.Player.ResetAttackCooldown();
        var axis = Axis(direction);
        var start = direction == SwordSwingDirection.BottomToTop ? BottomStrokePoint() : ScreenAt(scene.MonsterPosition - axis * 300);
        var end = direction == SwordSwingDirection.TopToBottom ? BottomStrokePoint() : ScreenAt(scene.MonsterPosition + axis * 300);
        Check(!OverButton(start), "stroke begins on battle surface " + direction);
        Contact("Begin", id, start);
        yield return null;
        yield return null;
        Check(input.IsPreparingAttack && input.PreparingSwing == direction, "press predicts " + direction);
        Check(pose.State == CombatVisualState.Ready && body.sprite == pose.library.For(CombatVisualState.Ready, direction), "authored Ready " + direction);
        if (capture) yield return Capture(direction + "-Ready");
        if (charged)
        {
            var until = Time.time + combat.Player.CurrentChargeDuration + .06f;
            while (Time.time < until) { Contact("Move", id, start); yield return null; }
            Check(pose.State == CombatVisualState.Ready && body.enabled && body.sprite != null, "charged hold retains visible Ready " + direction);
        }
        // Fresh fast stroke samples after the held/captured anticipation frame.
        Contact("Move", id, start);
        yield return null;
        for (var step = 1; step <= 5; step++)
        {
            Contact("Move", id, Vector2.Lerp(start, end, step / 5f));
            yield return null;
        }
        Contact("End", id, end, false);
        yield return null;
        Check(combat.Player.AttackCooldownRemaining > 0 && pose.State == CombatVisualState.Attack, "production traversal fires " + direction);
        Check(Ref<CharacterAttack>(combat, "currentAttack").Charged == charged, "normal/charged semantics " + direction + " charged=" + charged);
        Check(pose.SwingDirection == direction && body.sprite == pose.library.For(CombatVisualState.Attack, direction), "matching authored Attack " + direction);
        if (capture) yield return Capture(direction + "-Attack");
        yield return new WaitForSeconds(pose.library.attackPoseSeconds + .05f);
        Check(pose.State == CombatVisualState.Idle && body.sprite == pose.library.idle && body.enabled, "returns to corrected Idle " + direction);
    }
    public void Run() => StartCoroutine(Review());
    public void RunDownOnly()
    {
        Folder = "Assets/Editor/Verification/Results/WarriorOneHandDown-2026-11-05/";
        StartCoroutine(Review(true));
    }
    IEnumerator Review(bool downOnly = false)
    {
        Directory.CreateDirectory(Folder);
        File.WriteAllText(Folder + "Runtime.txt", "Existing Unity Editor, scoped production Begin/Move/End contacts. No balance or DPS comparisons.\n");
        yield return null;
        yield return null;
        new GameObject("Warrior vertical practice clones").AddComponent<OctoberReviewLiveProbe>().Setup(CharacterKind.Warrior, false);
        combat = FindFirstObjectByType<CombatController>();
        input = FindFirstObjectByType<CombatInputController>();
        scene = FindFirstObjectByType<CombatSceneView>();
        player = FindFirstObjectByType<PlayerView>();
        body = player.Painting;
        input.GuardModifierForVerification = false;
        yield return new WaitForSecondsRealtime(.8f);
        pose = body.GetComponent<CombatSpriteAnimator>();
        var position = body.rectTransform.anchoredPosition;
        var scale = body.rectTransform.localScale;
        var size = body.rectTransform.sizeDelta;
        Check(pose.library.readyTopToBottom != null && pose.library.attackTopToBottom != null
            && pose.library.readyBottomToTop != null && pose.library.attackBottomToTop != null, "four saved vertical PNG assignments");
        yield return Capture("Idle");
        yield return Stroke(1101, SwordSwingDirection.TopToBottom, false, true);
        if (downOnly)
        {
            yield return Stroke(1105, SwordSwingDirection.TopToBottom, true, false);
            Check(body.rectTransform.anchoredPosition == position && body.rectTransform.localScale == scale
                && body.rectTransform.sizeDelta == size, "one-hand pose swaps retain fixed actor transforms");
            File.AppendAllText(Folder + "Runtime.txt", "COMPLETE failures=" + failures
                + ". Downward normal/charged input and authored swaps only; artwork requires separate visual review. Real touch-device feel remains untested.\n");
            UnityEditor.EditorApplication.isPlaying = false;
            yield break;
        }
        yield return Stroke(1102, SwordSwingDirection.BottomToTop, false, true);
        yield return Stroke(1103, SwordSwingDirection.LeftToRight, false, true);
        yield return Stroke(1104, SwordSwingDirection.RightToLeft, false, true);
        yield return Stroke(1105, SwordSwingDirection.TopToBottom, true, false);
        yield return Stroke(1106, SwordSwingDirection.BottomToTop, true, false);

        combat.Player.ResetAttackCooldown();
        var top = ScreenAt(scene.MonsterPosition + Vector2.up * 300);
        var bottom = BottomStrokePoint();
        Contact("Begin", 1110, top);
        Contact("Begin", 1111, bottom);
        yield return null;
        Check(input.PreparingSwing == SwordSwingDirection.TopToBottom, "second contact preserves first held direction");
        Contact("End", 1110, top, true);
        yield return null;
        yield return null;
        Check(input.IsPreparingAttack && input.PreparingSwing == SwordSwingDirection.BottomToTop
            && body.sprite == pose.library.readyBottomToTop, "cancel first exposes remaining upward Ready");
        Contact("End", 1111, bottom, true);
        yield return null;
        yield return null;
        Check(!input.IsPreparingAttack && pose.State == CombatVisualState.Idle && combat.Player.AttackCooldownRemaining <= 0, "cancellation restores Idle without firing");

        // One guard contact remains down across repeated overlap/lift/repress cycles.
        input.GuardModifierForVerification = true;
        var guardPoint = ScreenAt(scene.MonsterPosition + Vector2.left * 350);
        Contact("Begin", 1120, guardPoint);
        yield return null;
        input.GuardModifierForVerification = false;
        for (var cycle = 0; cycle < 3; cycle++)
        {
            Contact("Begin", 1121, cycle % 2 == 0 ? top : bottom);
            Contact("Move", 1121, cycle % 2 == 0 ? bottom : top);
            yield return null;
            Check(combat.Player.IsGuarding && pose.State == CombatVisualState.Guard, "guard blocks overlapping vertical attack cycle " + cycle);
            Contact("End", 1121, cycle % 2 == 0 ? bottom : top, false);
            yield return null;
            Check(combat.Player.IsGuarding && Ref<System.Collections.IDictionary>(input, "contacts").Count == 1,
                "guard contact survives other lift/repress cycle " + cycle);
        }
        Contact("End", 1120, guardPoint, false);
        yield return null;
        yield return null;
        Check(!combat.Player.IsGuarding && pose.State == CombatVisualState.Idle, "final guard release returns to corrected Idle");
        Check(body.rectTransform.anchoredPosition == position && body.rectTransform.localScale == scale
            && body.rectTransform.sizeDelta == size, "pose swaps retain fixed actor transforms");
        var fallback = ScriptableObject.CreateInstance<CombatSpriteAnimation>();
        fallback.ready = pose.library.ready;
        fallback.attack = pose.library.attack;
        Check(fallback.For(CombatVisualState.Ready, SwordSwingDirection.TopToBottom) == fallback.ready
            && fallback.For(CombatVisualState.Attack, SwordSwingDirection.BottomToTop) == fallback.attack, "unconfigured actors retain existing paintings");
        var missing = ScriptableObject.CreateInstance<CombatSpriteAnimation>();
        missing.idle = pose.library.idle;
        pose.Play(missing, CombatVisualState.Ready, true, SwordSwingDirection.TopToBottom);
        Check(body.enabled && body.sprite == missing.idle, "missing Ready safely falls back instead of drawing white Image");
        pose.Play(combat.Player.Data.combatAnimation, CombatVisualState.Idle);
        Destroy(fallback);
        Destroy(missing);
        File.AppendAllText(Folder + "Runtime.txt", "COMPLETE failures=" + failures + ". Real touch-device feel remains untested.\n");
        UnityEditor.EditorApplication.isPlaying = false;
    }
}
#endif
