#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using DungeonSlash;
using UnityEngine;
using UnityEngine.UI;

public sealed class ForegroundPillarLiveProbe : MonoBehaviour
{
    const string Folder = "Docs/Production/ForegroundPillars-2026-11-07/";
    bool previousBackground;
    int failures, checks;
    void Awake() { previousBackground = Application.runInBackground; Application.runInBackground = true; StartCoroutine(Run()); }
    void OnDestroy() { Application.runInBackground = previousBackground; }
    void Check(bool pass, string description)
    {
        checks++; if (!pass) failures++;
        File.AppendAllText(Folder + "Runtime.txt", (pass ? "PASS " : "FAIL ") + description + "\n");
    }
    void VerifyCoveredPixels(Image pillar, Rect placement, Color32[] before, Color32[] after, int width, int height, Vector2 lo, Vector2 hi)
    {
        var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        texture.LoadImage(File.ReadAllBytes(UnityEditor.AssetDatabase.GetAssetPath(pillar.sprite)));
        var samples = 0; var maxDelta = 0;
        for (var y = 4; y < texture.height - 4; y += 8)
            for (var x = 4; x < texture.width - 4; x += 8)
            {
                if (texture.GetPixel(x, y).a < .999f || texture.GetPixel(x - 3, y).a < .999f || texture.GetPixel(x + 3, y).a < .999f || texture.GetPixel(x, y - 3).a < .999f || texture.GetPixel(x, y + 3).a < .999f) continue;
                var point = placement.min + Vector2.Scale(placement.size, new Vector2((x + .5f) / texture.width, (y + .5f) / texture.height));
                var sx = Mathf.RoundToInt(Mathf.Lerp(lo.x, hi.x, point.x)); var sy = Mathf.RoundToInt(Mathf.Lerp(lo.y, hi.y, point.y));
                if (sx < 0 || sy < 0 || sx >= width || sy >= height) continue;
                var p = sy * width + sx;
                maxDelta = Mathf.Max(maxDelta, Mathf.Abs(before[p].r - after[p].r), Mathf.Abs(before[p].g - after[p].g), Mathf.Abs(before[p].b - after[p].b)); samples++;
            }
        Destroy(texture);
        Check(samples > 500 && maxDelta <= 3, pillar.sprite.name + " whole shaft/plinth occludes doors; " + samples + " samples, max RGB delta=" + maxDelta);
    }
    IEnumerator Run()
    {
        Directory.CreateDirectory(Folder + "Screens");
        File.WriteAllText(Folder + "Runtime.txt", "Existing Unity Editor, scoped whole-pillar/door verification only.\n");
        yield return null; yield return null;
        var flow = FindFirstObjectByType<GameFlowController>(); flow.StartNewRun();
        yield return new WaitForSecondsRealtime(1);
        flow.StopAllCoroutines(); flow.enabled = false;
        FindFirstObjectByType<RoomTransitionView>()?.RevealScene();
        foreach (var transition in FindObjectsByType<PixelDitherTransition>(FindObjectsInactive.Include, FindObjectsSortMode.None)) transition.Reveal();
        yield return new WaitForSecondsRealtime(.5f);
        var run = FindFirstObjectByType<RunController>(); var backdrop = FindFirstObjectByType<StageBackdropView>();
        var exploration = FindFirstObjectByType<ExplorationView>();
        backdrop.enabled = false; exploration.SetVisible(true);
        var door = UnityEditor.AssetDatabase.LoadAssetAtPath<RoomObjectData>("Assets/Data/Presentation/Exploration/Data_RoomObject_잠긴문.asset");
        FindFirstObjectByType<RunExpansionView>().HideModal();
        Check(backdrop.leftPillar != null && backdrop.rightPillar != null, "two saved ordinary pillar Images");
        Check(backdrop.leftPillar.transform.parent.GetSiblingIndex() > exploration.objectLayer.GetSiblingIndex(), "pillars draw above door objects");
        Check(!backdrop.leftPillar.raycastTarget && !backdrop.rightPillar.raycastTarget, "pillars do not intercept interaction");
        var i = 0;
        foreach (var entry in backdrop.foregroundPaintings)
        {
            var path = UnityEditor.AssetDatabase.GetAssetPath(entry.background);
            var act = path.Contains("B3") ? 3 : path.Contains("B2") ? 2 : 1;
            run.State.CurrentAct = act;
            var graph = new DungeonGraph(); var center = graph.AddRoom(new DungeonPosition(0, 0));
            foreach (var offset in new[] { new DungeonPosition(0, 1), new DungeonPosition(-1, 0), new DungeonPosition(1, 0) }) graph.Connect(center, graph.AddRoom(offset));
            backdrop.Refresh(act, new DungeonRunState(10, graph, act));
            backdrop.background.sprite = entry.background; backdrop.background.color = Color.white;
            backdrop.RefreshForeground(); exploration.Clear();
            foreach (var layer in backdrop.doorLayers) layer.enabled = false;
            if (backdrop.apertureShadows != null) foreach (var shadow in backdrop.apertureShadows) if (shadow != null) shadow.Show(null, false);
            // No-doors captures expose seams; door captures exercise the original reported overlap.
            Canvas.ForceUpdateCanvases(); yield return new WaitForEndOfFrame();
            var baseline = ScreenCapture.CaptureScreenshotAsTexture();
            backdrop.leftPillar.enabled = backdrop.rightPillar.enabled = false;
            yield return new WaitForEndOfFrame(); var plain = ScreenCapture.CaptureScreenshotAsTexture();
            var a = baseline.GetPixels32(); var b = plain.GetPixels32();
            // Compare only the column's quiet interior; animated HUD/torch effects are outside it.
            var delta = 0; var samples = 0;
            var corners = new Vector3[4]; backdrop.background.rectTransform.GetWorldCorners(corners);
            var canvas = backdrop.background.canvas.rootCanvas;
            var camera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            var lo = RectTransformUtility.WorldToScreenPoint(camera, corners[0]); var hi = RectTransformUtility.WorldToScreenPoint(camera, corners[2]);
            if (i == 0) File.AppendAllText(Folder + "Runtime.txt", $"Screen {baseline.width}x{baseline.height}; backdrop {lo}..{hi}; canvas {canvas.renderMode}\n");
            foreach (var side in new[] { .11f, .89f })
                for (var y = .35f; y < .9f; y += .01f)
                {
                    var sx = Mathf.Clamp(Mathf.RoundToInt(Mathf.Lerp(lo.x, hi.x, side)), 0, baseline.width - 1);
                    var sy = Mathf.Clamp(Mathf.RoundToInt(Mathf.Lerp(lo.y, hi.y, y)), 0, baseline.height - 1);
                    var pixel = sy * baseline.width + sx;
                    delta = Mathf.Max(delta, Mathf.Abs(a[pixel].r - b[pixel].r), Mathf.Abs(a[pixel].g - b[pixel].g), Mathf.Abs(a[pixel].b - b[pixel].b)); samples++;
                }
            Check(samples > 25 && delta <= 3, entry.background.name + " overlay aligns with original pixels; max RGB delta=" + delta + " samples=" + samples);
            Destroy(baseline); Destroy(plain);
            backdrop.RefreshForeground();
            for (var direction = 0; direction < 3; direction++) exploration.Add(door, direction, false, backdrop.artwork[act - 1].wallObjectSupports[direction], 1, false, () => { });
            Canvas.ForceUpdateCanvases(); yield return new WaitForEndOfFrame();
            Check(backdrop.leftPillar.sprite == entry.left && backdrop.rightPillar.sprite == entry.right, entry.background.name + " matching independent PNGs selected");
            var capture = ScreenCapture.CaptureScreenshotAsTexture();
            var covered = capture.GetPixels32();
            VerifyCoveredPixels(backdrop.leftPillar, entry.leftPlacement, a, covered, capture.width, capture.height, lo, hi);
            VerifyCoveredPixels(backdrop.rightPillar, entry.rightPlacement, a, covered, capture.width, capture.height, lo, hi);
            File.WriteAllBytes(Folder + "Screens/" + i.ToString("00") + "-" + entry.background.name + ".png", capture.EncodeToPNG()); Destroy(capture);
            i++; yield return null;
        }
        backdrop.background.sprite = backdrop.foregroundPaintings[5].background; backdrop.RefreshForeground();
        File.AppendAllText(Folder + "Runtime.txt", $"COMPLETE {checks} checks, {failures} failures, {i} actual Game captures.\n");
        // Briefly leave the reproduced scene visible, then restore the editor's saved state.
        yield return new WaitForSecondsRealtime(2);
        UnityEditor.EditorApplication.isPlaying = false;
    }
}
#endif
