using System;
using System.IO;
using System.Reflection;
using DungeonSlash;
using UnityEditor;
using UnityEngine;

// Explicit, narrowly scoped review in the already-open Editor; no saved scene changes.
[InitializeOnLoad]
internal static class WarriorIdleRelaxedVerification
{
    const string Request = "Temp/WarriorIdleRelaxed.request";
    const string Folder = "Docs/Production/WarriorIdleColorRestore-2026-11-06/Runtime/";
    const string Pending = "Behemoth.WarriorIdleRelaxed";
    static int phase;
    static double next, deadline;
    static CombatInputController input;
    static CombatSceneView scene;
    static PlayerView player;
    static CombatSpriteAnimator pose;
    static Vector2 contact;
    static Vector2 paintingPosition;
    static bool background;
    static int failures;
    static WarriorIdleRelaxedVerification() => EditorApplication.update += Poll;
    static void Check(bool ok, string text)
    {
        File.AppendAllText(Folder + "Runtime.txt", (ok ? "PASS " : "FAIL ") + text + "\n");
        if (!ok) failures++;
    }
    static void Contact(string method, params object[] args) => typeof(CombatInputController)
        .GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(input, args);
    static void Capture(string name)
    {
        // Capture the actual gameplay camera; overlay TMP text is outside this
        // intermediate. The pose itself is rendered by this camera unchanged.
        var frame = UnityEngine.Object.FindFirstObjectByType<ArcadeRasterCamera>().Frame;
        var previous = RenderTexture.active;
        RenderTexture.active = frame;
        var image = new Texture2D(frame.width, frame.height, TextureFormat.RGB24, false);
        image.ReadPixels(new Rect(0, 0, frame.width, frame.height), 0, 0);
        image.Apply();
        File.WriteAllBytes(Folder + name + ".png", image.EncodeToPNG());
        UnityEngine.Object.Destroy(image);
        RenderTexture.active = previous;
    }
    static void Finish()
    {
        if (input != null) input.GuardModifierForVerification = null;
        Application.runInBackground = background;
        SessionState.SetBool(Pending, false);
        phase = 0;
        EditorApplication.isPlaying = false;
    }
    static void Poll()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;
        try
        {
            if (File.Exists(Request) && !EditorApplication.isPlayingOrWillChangePlaymode)
            {
                File.Delete(Request);
                Directory.CreateDirectory(Folder);
                var active = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
                if (active.isDirty || !active.path.EndsWith("MainGameScene.unity"))
                {
                    File.WriteAllText(Folder + "Runtime.txt", "PENDING saved MainGameScene required; designer scene preserved.\n");
                    return;
                }
                File.WriteAllText(Folder + "Runtime.txt", "Existing Editor: Warrior Idle, Guard release and Ready cancellation only.\n");
                AssetDatabase.ImportAsset("Assets/Art/World/Angular/States/Heroes/T_Sprite_Character_Warrior_Idle.png", ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
                AssetDatabase.ImportAsset("Assets/Art/Characters/Combat/Warrior/T_Sprite_Character_Warrior_Idle.png", ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
                SessionState.SetBool(Pending, true);
                EditorApplication.isPlaying = true;
                return;
            }
            if (!SessionState.GetBool(Pending, false) || !EditorApplication.isPlaying) return;
            var now = EditorApplication.timeSinceStartup;
            if (phase == 0)
            {
                background = Application.runInBackground;
                Application.runInBackground = true;
                new GameObject("Scoped Warrior Idle review").AddComponent<OctoberReviewLiveProbe>().Setup(CharacterKind.Warrior, false);
                input = UnityEngine.Object.FindFirstObjectByType<CombatInputController>();
                scene = UnityEngine.Object.FindFirstObjectByType<CombatSceneView>();
                player = UnityEngine.Object.FindFirstObjectByType<PlayerView>();
                pose = player.Painting.GetComponent<CombatSpriteAnimator>();
                input.GuardModifierForVerification = false;
                failures = 0; phase = 1; next = now + 1; deadline = now + 30;
                return;
            }
            if (now > deadline) { Check(false, "Timeout"); Finish(); return; }
            if (now < next) return;
            if (phase == 1)
            {
                Check(pose.State == CombatVisualState.Idle && player.Painting.sprite == pose.library.idle, "installed Idle is visible");
                Check(AssetDatabase.GetAssetPath(player.Painting.sprite) == "Assets/Art/World/Angular/States/Heroes/T_Sprite_Character_Warrior_Idle.png", "production painting source");
                Capture("Idle");
                paintingPosition = player.Painting.rectTransform.anchoredPosition;
                // Review-only translation exposes the off-screen shield at unchanged
                // production pixel size. Restore before all interaction checks.
                var rect = player.Painting.rectTransform;
                var screen = RectTransformUtility.WorldToScreenPoint(scene.UiCamera, rect.position);
                if (RectTransformUtility.ScreenPointToWorldPointInRectangle((RectTransform)rect.parent,
                    screen + Vector2.up * (Screen.height * .65f), scene.UiCamera, out var reviewPosition))
                    rect.position = reviewPosition;
                phase = 6; next = now + .3;
            }
            else if (phase == 6)
            {
                Capture("Idle-Unoccluded-ReviewOnly");
                player.Painting.rectTransform.anchoredPosition = paintingPosition;
                input.GuardModifierForVerification = true;
                contact = RectTransformUtility.WorldToScreenPoint(scene.UiCamera, scene.LogicalArea.TransformPoint(scene.MonsterPosition + Vector2.left * 350));
                Contact("Begin", 11991, contact);
                phase = 2; next = now + .3;
            }
            else if (phase == 2)
            {
                Check(pose.State == CombatVisualState.Guard && player.Painting.sprite == pose.library.guard, "existing authored Guard");
                Capture("Guard");
                Contact("End", 11991, contact, false);
                input.GuardModifierForVerification = false;
                phase = 3; next = now + .4;
            }
            else if (phase == 3)
            {
                Check(pose.State == CombatVisualState.Idle && player.Painting.sprite == pose.library.idle, "guard release restores corrected Idle");
                Capture("Idle-AfterGuard");
                contact = RectTransformUtility.WorldToScreenPoint(scene.UiCamera, scene.LogicalArea.TransformPoint(scene.MonsterPosition + Vector2.up * 300));
                Contact("Begin", 11992, contact);
                phase = 4; next = now + .2;
            }
            else if (phase == 4)
            {
                Check(pose.State == CombatVisualState.Ready, "existing Ready while held");
                Contact("End", 11992, contact, true);
                phase = 5; next = now + .4;
            }
            else
            {
                Check(pose.State == CombatVisualState.Idle && player.Painting.sprite == pose.library.idle, "Ready cancellation restores corrected Idle");
                Capture("Idle-AfterCancel");
                File.AppendAllText(Folder + "Runtime.txt", "COMPLETE failures=" + failures + "\n");
                Finish();
            }
        }
        catch (Exception error)
        {
            Directory.CreateDirectory(Folder);
            File.AppendAllText(Folder + "Runtime.txt", "FAIL " + error + "\n");
            Finish();
        }
    }
}
