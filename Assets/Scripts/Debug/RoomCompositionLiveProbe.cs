#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using DungeonSlash;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using Object = UnityEngine.Object;

public sealed class RoomCompositionLiveProbe : MonoBehaviour
{
    const string Folder = "Docs/Production/RoomComposition-2026-11-02/";
    const BindingFlags Members = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    readonly List<Object> temporary = new();
    readonly Dictionary<string, string> sourceHashes = new(StringComparer.Ordinal);
    GameFlowController flow;
    DungeonController dungeon;
    RunController run;
    StageBackdropView backdrop;
    ExplorationView world;
    FloorArtwork[] previousArtwork;
    PlayerCombatData previousCharacter;
    BaseInputModule[] input;
    int? previousSeed;
    bool previousBackground;
    string previousHistory;
    string mode;
    string output;
    bool matrixCompleted;
    int checks, failures, screenshots;

    void Awake()
    {
        previousCharacter = RunSession.SelectedCharacter;
        previousSeed = RunSession.ForcedSeed;
        previousBackground = Application.runInBackground;
        previousHistory = PlayerPrefs.GetString("Behemoth.EventHistory.v1", "");
        Application.runInBackground = true;
        input = FindObjectsByType<BaseInputModule>(FindObjectsSortMode.None).Where(module => module.enabled).ToArray();
        foreach (var module in input) module.enabled = false;
    }

    void OnDestroy()
    {
        if (backdrop != null && previousArtwork != null) backdrop.artwork = previousArtwork;
        foreach (var item in temporary) if (item != null) Destroy(item);
        foreach (var module in input ?? Array.Empty<BaseInputModule>()) if (module != null) module.enabled = true;
        RunSession.SelectedCharacter = previousCharacter;
        RunSession.ForcedSeed = previousSeed;
        Application.runInBackground = previousBackground;
        if (previousHistory == "") PlayerPrefs.DeleteKey("Behemoth.EventHistory.v1");
        else PlayerPrefs.SetString("Behemoth.EventHistory.v1", previousHistory);
    }

    public void Run(string requestedMode)
    {
        mode = requestedMode == "baseline" ? "baseline" : requestedMode == "artfinish" ? "artfinish" : "verify";
        output = Folder + mode + "/";
        Directory.CreateDirectory(output);
        Directory.CreateDirectory(output + "Screens");
        File.WriteAllText(output + "Runtime.txt", "Actual existing Unity Game capture. No pixel composites. No balance suite.\nStructural assertions do not approve perspective, color, ink scale, or art quality.\n");
        File.WriteAllText(output + "Manifest.csv", "capture,act,theme,subject,view,background,anchor_x,anchor_y,screen_x,screen_y,screen_width,screen_height,tint_r,tint_g,tint_b,native_painting,inset_region\n");
        StartCoroutine(Guarded(Matrix()));
    }

    IEnumerator Guarded(IEnumerator routine)
    {
        var stack = new Stack<IEnumerator>();
        stack.Push(routine);
        while (stack.Count > 0)
        {
            object yielded = null;
            bool moved;
            try
            {
                moved = stack.Peek().MoveNext();
                if (moved) yielded = stack.Peek().Current;
            }
            catch (Exception exception)
            {
                Check(false, "EXCEPTION " + exception);
                break;
            }
            if (!moved) { stack.Pop(); continue; }
            if (yielded is IEnumerator child) { stack.Push(child); continue; }
            yield return yielded;
        }
        File.AppendAllText(output + "Runtime.txt", $"{(matrixCompleted ? "COMPLETE" : "ABORTED")} {checks} structural checks; {failures} failures; {screenshots} actual Game screenshots. Visual review remains a separate required gate.\n");
        EditorApplication.delayCall += () => EditorApplication.isPlaying = false;
    }

    void Check(bool passed, string description)
    {
        checks++;
        if (!passed) failures++;
        File.AppendAllText(output + "Runtime.txt", (passed ? "PASS " : "FAIL ") + description + "\n");
    }

    void Require(bool passed, string description)
    {
        Check(passed, description);
        if (!passed) throw new InvalidOperationException(description);
    }

    static string Csv(string value) => "\"" + (value ?? "").Replace("\"", "\"\"") + "\"";
    static string Number(float value) => value.ToString("0.#####", CultureInfo.InvariantCulture);
    static string Safe(string value) => string.Concat(value.Select(character => Path.GetInvalidFileNameChars().Contains(character) ? '_' : character));
    static bool Finite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
    static bool FiniteRect(Rect value) => Finite(value.x) && Finite(value.y) && Finite(value.width) && Finite(value.height);
    static string HashFile(string path)
    {
        using var sha = SHA256.Create();
        return BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path))).Replace("-", "").ToLowerInvariant();
    }
    static object Member(object value, string name) => value.GetType().GetProperty(name, Members)?.GetValue(value)
        ?? value.GetType().GetField(name, Members)?.GetValue(value);

    void Navigation()
    {
        typeof(GameFlowController).GetMethod("ShowNavigation", Members).Invoke(flow, null);
        backdrop.Refresh(run.State.CurrentAct, dungeon.State);
        Canvas.ForceUpdateCanvases();
    }

    IEnumerator Capture(int act, RoomThemeData theme, RoomObjectData subject, int facing, string category, bool used = false)
    {
        Require(flow.DebugPlaceRoomObject(subject, facing, used), $"place B{act}/{subject.name}/{facing}");
        var room = dungeon.State.Player.CurrentRoom;
        if (subject.wallSuspended && !subject.fitsDoorway)
        {
            room.ObjectAftermath = subject; room.Type = RoomEncounterType.Empty; dungeon.State.Graph.Passages.Clear();
            var direction = DirectionUtility.ToAbsolute(dungeon.State.Player.Facing, facing == 0 ? RelativeDirection.Forward : facing == 1 ? RelativeDirection.Left : RelativeDirection.Right);
            var neighbor = dungeon.State.Graph.At(room.Position + DirectionUtility.Offset(direction));
            if (neighbor != null) { room.Connections.Remove(neighbor.RoomId); neighbor.Connections.Remove(room.RoomId); }
        }
        var originalStory = room.Story;
        var fixture = originalStory != null ? Instantiate(originalStory) : ScriptableObject.CreateInstance<RandomEventData>();
        temporary.Add(fixture);
        fixture.roomTheme = theme;
        fixture.roomInteriors = Array.Empty<Sprite>();
        room.Story = fixture;
        room.StoryPrepared = true;
        Navigation();
        yield return null;
        yield return new WaitForEndOfFrame();
        var themeName = theme != null ? theme.name : "Base";
        var label = $"B{act}/{themeName}/{subject.name}/{facing}";
        var expected = theme != null ? theme.Resolve(act, dungeon.State.Player.Facing) : backdrop.artwork[act - 1].walls;
        Check(backdrop.background.sprite == expected, label + " uses explicitly selected actual room painting");
        var slot = world.slots.FirstOrDefault(item => item != null && item.gameObject.activeInHierarchy && item.BoundData == subject);
        Require(slot != null, label + " has visible bound subject");
        if (mode == "artfinish")
        {
            var expectedPainting = subject.Painting(facing, used);
            Check(slot.painting.sprite == expectedPainting, label + " image binds the recorded authored source for this view");
            if (subject.wallRelief)
            {
                var surface = slot.GetComponentInChildren<RoomOpeningPainting>(true);
                Check(!slot.painting.enabled && surface != null && surface.gameObject.activeInHierarchy && Member(surface, "sprite") is Sprite rendered && rendered == expectedPainting,
                    label + " active wall projection renders the recorded authored source");
            }
            else Check(slot.painting.enabled, label + " recorded source image is enabled for rendering");
        }
        var rect = (RectTransform)slot.transform;
        var corners = new Vector3[4];
        rect.GetWorldCorners(corners);
        var canvas = rect.GetComponentInParent<Canvas>().rootCanvas;
        var camera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        var minimum = RectTransformUtility.WorldToScreenPoint(camera, corners[0]);
        var maximum = RectTransformUtility.WorldToScreenPoint(camera, corners[2]);
        var finite = Finite(minimum.x) && Finite(minimum.y) && Finite(maximum.x) && Finite(maximum.y);
        Check(finite && maximum.x > minimum.x && maximum.y > minimum.y, label + " has finite positive screen rectangle");
        Check(slot.hitArea != null && slot.hitArea.gameObject.activeInHierarchy && slot.button.interactable, label + " retains active interaction surface");
        var light = slot.painting.color;
        Check(Mathf.Approximately(light.r, light.g) && Mathf.Approximately(light.g, light.b), label + " does not multiply nearby material hue into the subject");
        if (subject.facePlayerOnFirstEncounter)
        {
            Check((slot.painting.rectTransform.localScale.x < 0) == (rect.anchorMin.x > .5f != subject.GazeFacesLeft(facing)), label + " obeys authored inward gaze mapping");
            var subjectBounds = Rect.MinMaxRect(minimum.x, minimum.y, maximum.x, maximum.y);
            var navigation = FindFirstObjectByType<NavigationChoiceView>();
            var inspected = 0;
            var clear = true;
            foreach (var choice in navigation.GetComponentsInChildren<RoomChoiceButton>())
            {
                if (!choice.gameObject.activeInHierarchy) continue;
                inspected++;
                ((RectTransform)choice.transform).GetWorldCorners(corners);
                var low = RectTransformUtility.WorldToScreenPoint(camera, corners[0]);
                var high = RectTransformUtility.WorldToScreenPoint(camera, corners[2]);
                if (subjectBounds.Overlaps(Rect.MinMaxRect(low.x, low.y, high.x, high.y))) clear = false;
            }
            Check(inspected > 0, label + " actually inspects active navigation plaques around living artwork");
            Check(clear, label + " navigation plaques do not hide living artwork or held props");
        }
        if (mode == "verify" && subject.fitsDoorway)
        {
            Check(Member(subject, "UsesInsetDoor") is bool inset && inset, label + " uses authored inset leaf rather than replacement masonry");
            var index = facing == 0 ? 0 : facing == 1 ? 1 : 2;
            Check(backdrop.doorLayers[index].enabled, label + " preserves installed room masonry layer");
            var inlay = slot.GetComponentInChildren<RoomOpeningPainting>(true);
            Check(!slot.painting.enabled && inlay != null && inlay.gameObject.activeInHierarchy, label + " renders clipped inset leaf");
            Check(inlay != null && Member(inlay, "fullFrame") is bool fullFrame && !fullFrame, label + " avoids full replacement-frame projection");
            var doorBounds = Rect.MinMaxRect(minimum.x, minimum.y, maximum.x, maximum.y);
            var clear = true;
            var inspected = 0;
            var navigation = FindFirstObjectByType<NavigationChoiceView>();
            foreach (var choice in navigation.GetComponentsInChildren<RoomChoiceButton>())
            {
                if (!choice.gameObject.activeInHierarchy) continue;
                inspected++;
                ((RectTransform)choice.transform).GetWorldCorners(corners);
                var low = RectTransformUtility.WorldToScreenPoint(camera, corners[0]);
                var high = RectTransformUtility.WorldToScreenPoint(camera, corners[2]);
                if (doorBounds.Overlaps(Rect.MinMaxRect(low.x, low.y, high.x, high.y))) clear = false;
            }
            Check(inspected > 0, label + " actually inspects active navigation plaques");
            Check(clear, label + " navigation plaques do not hide identifying leaf artwork");
            var direction = DirectionUtility.ToAbsolute(dungeon.State.Player.Facing, (RelativeDirection)index);
            var destination = dungeon.State.Graph.At(dungeon.State.Player.CurrentRoom.Position + DirectionUtility.Offset(direction));
            if (destination?.Type is RoomEncounterType.Elite or RoomEncounterType.Boss)
            {
                var choice = navigation.GetComponentsInChildren<RoomChoiceButton>()
                    .First(item => Member(item, "absoluteDirection") is FacingDirection absolute && absolute == direction);
                choice.OnPointerEnter(new PointerEventData(EventSystem.current));
                Check(world.hoverText.gameObject.activeInHierarchy && world.hoverText.text == GameText.Get(subject.labelKey), label + " navigation hover identifies elite/boss even at narrow side angles");
                choice.OnPointerExit(new PointerEventData(EventSystem.current));
                Check(!world.hoverText.gameObject.activeSelf, label + " navigation context clears on exit");
            }
        }
        if (mode != "baseline" && subject.wallSuspended)
        {
            var wall = world.Wall(facing == 0 ? RelativeDirection.Forward : facing == 1 ? RelativeDirection.Left : RelativeDirection.Right);
            Check(rect.anchorMin.y > wall.y, label + " is attached above the physical wall/floor seam");
        }
        var name = Safe(category + "-B" + act + "-" + themeName + "-" + subject.name + "-" + facing);
        var image = ScreenCapture.CaptureScreenshotAsTexture();
        File.WriteAllBytes(output + "Screens/" + name + ".png", image.EncodeToPNG());
        Destroy(image);
        screenshots++;
        var region = Member(subject, "doorLeafRegion") is Rect crop ? crop.ToString("F4") : "legacy";
        var values = new[] { Csv(name), act.ToString(), Csv(themeName), Csv(subject.name), facing.ToString(), Csv(AssetDatabase.GetAssetPath(backdrop.background.sprite)),
            Number(rect.anchorMin.x), Number(rect.anchorMin.y), Number(minimum.x), Number(minimum.y), Number(maximum.x - minimum.x), Number(maximum.y - minimum.y),
            Number(light.r), Number(light.g), Number(light.b), slot.painting.enabled.ToString(), Csv(region) };
        File.AppendAllText(output + "Manifest.csv", string.Join(",", values) + "\n");
        File.AppendAllText(output + "Runtime.txt", "SCREEN " + name + "\n");
        room.Story = originalStory;
        temporary.Remove(fixture);
        Destroy(fixture);
    }

    IEnumerator Matrix()
    {
        yield return null;
        yield return null;
        flow = FindFirstObjectByType<GameFlowController>();
        dungeon = FindFirstObjectByType<DungeonController>();
        run = FindFirstObjectByType<RunController>();
        backdrop = FindFirstObjectByType<StageBackdropView>();
        world = FindFirstObjectByType<ExplorationView>();
        var combat = FindFirstObjectByType<CombatController>();
        Require(flow != null && dungeon != null && run != null && backdrop != null && world != null && combat != null, "existing MainGameScene runtime is available");
        RunSession.ForcedSeed = 7117;
        RunSession.SelectedCharacter = combat.Content.characters.First(character => character.character == CharacterKind.Warrior);
        flow.StartNewRun();
        previousArtwork = backdrop.artwork;
        backdrop.artwork = previousArtwork.Select(source =>
        {
            var clone = Instantiate(source);
            clone.roomVariations = Array.Empty<RoomThemeData>();
            temporary.Add(clone);
            return clone;
        }).ToArray();
        var subjects = AssetDatabase.FindAssets("t:RoomObjectData")
            .Select(guid => AssetDatabase.LoadAssetAtPath<RoomObjectData>(AssetDatabase.GUIDToAssetPath(guid)))
            .Where(subject => subject != null).OrderBy(subject => subject.name, StringComparer.Ordinal).ToArray();
        if (mode == "artfinish")
        {
            yield return ArtFinish(subjects);
            yield break;
        }
        var doors = new[] { dungeon.Exploration.eliteEntrance, dungeon.Exploration.bossEntrance, dungeon.Exploration.lockedDoor };
        for (var act = 1; act <= 3; act++)
        {
            Require(flow.DebugJumpToChapter(act), "chapter B" + act);
            var themes = new RoomThemeData[] { null }.Concat(previousArtwork[act - 1].roomVariations ?? Array.Empty<RoomThemeData>()).Distinct().ToArray();
            Check(themes.Length == 3, "B" + act + " includes base and both installed ordinary room variations");
            foreach (var theme in themes)
            foreach (var door in doors)
            foreach (var facing in new[] { 0, 1, 3 })
                yield return Capture(act, theme, door, facing, "Door");
        }
        Require(flow.DebugJumpToChapter(1), "B1 wall attachment and living-subject review");
        var firstActThemes = new RoomThemeData[] { null }.Concat(previousArtwork[0].roomVariations ?? Array.Empty<RoomThemeData>()).Distinct().ToArray();
        var wallObjects = subjects.Where(subject => subject.wallMounted && !subject.fitsDoorway && !subject.roomInterior).ToArray();
        File.AppendAllText(output + "Runtime.txt", "WALL SUBJECTS " + string.Join(", ", wallObjects.Select(subject => subject.name)) + "\n");
        foreach (var theme in firstActThemes)
        foreach (var subject in wallObjects)
        foreach (var facing in new[] { 0, 1, 3 })
            yield return Capture(1, theme, subject, facing, "Wall");
        var people = subjects.Where(subject => subject.facePlayerOnFirstEncounter).ToArray();
        Check(people.Length >= 15, "all currently authored living room subjects are included");
        foreach (var subject in people)
        foreach (var facing in new[] { 0, 1, 2, 3 })
            yield return Capture(1, null, subject, facing, "Living");
        var stories = AssetDatabase.FindAssets("t:RandomEventData")
            .Select(guid => AssetDatabase.LoadAssetAtPath<RandomEventData>(AssetDatabase.GUIDToAssetPath(guid)))
            .Where(story => story != null && story.worldObject != null && (story.worldObject.wallRelief || story.worldObject.facePlayerOnFirstEncounter) && story.roomTheme != null).ToArray();
        for (var act = 1; act <= 3; act++)
        {
            Require(flow.DebugJumpToChapter(act), "event-specific context B" + act);
            foreach (var story in stories)
            foreach (var facing in story.worldObject.wallRelief ? new[] { 0, 1, 3 } : new[] { 0 })
            {
                yield return Capture(act, story.roomTheme, story.worldObject, facing, "AuthoredContext");
                if (story.worldObject.wallRelief) yield return Capture(act, story.roomTheme, story.worldObject, facing, "Harvested", true);
            }
        }
        File.AppendAllText(output + "Runtime.txt", "COVERAGE doors: all three acts, explicit base and installed ordinary variations, forward/left/right. Wall attachments: B1 all ordinary variants, forward/left/right. Living subjects: every facePlayerOnFirstEncounter asset, B1 base, all four views. Root: actual authored bloodroot event theme in all three acts, normal and harvested, front/left/right. Other event-specific interiors, other used states, B2/B3 NPC lighting, real-device aspect ratios and human visual acceptance are not covered by this structural capture matrix.\n");
        matrixCompleted = true;
    }

    IEnumerator ArtFinish(RoomObjectData[] subjects)
    {
        var people = new[] { "길위의노마법사", "졸고있는경비병" }
            .Select(name => subjects.First(subject => subject.name == "Data_RoomObject_" + name)).ToArray();
        var mechanism = subjects.First(subject => subject.name == "Data_RoomObject_벽장치");
        File.WriteAllText(output + "Sources.csv", "subject,view,path,guid,sha256,bytes,modified_utc,texture_width,texture_height,sprite_width,sprite_height,ppu,bounds_x,bounds_y,bounds_width,bounds_height,footprint_x,footprint_y,footprint_width,footprint_height\n");
        foreach (var subject in people.Append(mechanism))
        foreach (var facing in subject == mechanism ? new[] { 0 } : new[] { 0, 1, 2 })
            RecordSource(subject, facing);
        for (var act = 1; act <= 3; act++)
        {
            Require(flow.DebugJumpToChapter(act), "focused replaced-art context B" + act);
            var themes = new RoomThemeData[] { null }.Concat(previousArtwork[act - 1].roomVariations ?? Array.Empty<RoomThemeData>()).Distinct().ToArray();
            Check(themes.Length == 3, "B" + act + " focused capture includes base and both installed ordinary variations");
            foreach (var theme in themes)
            {
                foreach (var subject in people)
                foreach (var facing in new[] { 0, 1, 2, 3 })
                    yield return Capture(act, theme, subject, facing, "ReplacedLiving");
                foreach (var facing in new[] { 0, 1, 3 })
                    yield return Capture(act, theme, mechanism, facing, "ReplacedMechanism");
            }
        }
        Check(screenshots == 99, "focused matrix captures 72 living views and 27 projected wall-mechanism contexts");
        Check(sourceHashes.Count == 7, "focused matrix records seven distinct replacement source files");
        File.WriteAllText(output + "SourcesEnd.csv", "path,start_sha256,end_sha256,unchanged\n");
        foreach (var source in sourceHashes)
        {
            var currentHash = File.Exists(source.Key) ? HashFile(source.Key) : "missing";
            var unchanged = currentHash == source.Value;
            Check(unchanged, source.Key + " SHA256 remains unchanged throughout all focused captures");
            File.AppendAllText(output + "SourcesEnd.csv", string.Join(",", new[] { Csv(source.Key), source.Value, currentHash, unchanged.ToString() }) + "\n");
        }
        File.AppendAllText(output + "Runtime.txt", "COVERAGE replaced six NPC PNGs: two subjects, all four runtime views including mirrored side, all three acts, explicit base and both ordinary variants. Replaced mechanism front PNG: front/left/right wall projection, all three acts and all ordinary variants. Sources.csv records the seven currently installed source hashes and imported geometry. Prior verify1791/186 evidence is unchanged. This scoped rerun does not approve artwork without visual review and does not repeat doors, root, used states, other NPCs or real-device aspect ratios.\n");
        matrixCompleted = true;
    }

    void RecordSource(RoomObjectData subject, int facing)
    {
        var painting = subject.Painting(facing, false);
        Require(painting != null, subject.name + "/" + facing + " replacement source is bound");
        var path = AssetDatabase.GetAssetPath(painting);
        Require(File.Exists(path), subject.name + "/" + facing + " bound painting has an editable source file");
        var hash = HashFile(path);
        sourceHashes[path] = hash;
        var geometry = subject.Geometry(painting);
        Check(Member(subject, "geometry") is RoomObjectData.PaintingGeometry[] serializedGeometry && serializedGeometry.Any(item => item.sprite == painting),
            subject.name + "/" + facing + " has serialized derived geometry for the exact bound sprite, not fallback bounds");
        Check(FiniteRect(geometry.bounds) && FiniteRect(geometry.footprint) && geometry.bounds.width > 0 && geometry.bounds.height > 0 && geometry.footprint.width > 0 && geometry.footprint.height > 0,
            subject.name + "/" + facing + " imports finite nonempty derived geometry");
        var values = new[] { Csv(subject.name), facing.ToString(), Csv(path), Csv(AssetDatabase.AssetPathToGUID(path)), hash,
            new FileInfo(path).Length.ToString(CultureInfo.InvariantCulture), Csv(File.GetLastWriteTimeUtc(path).ToString("O", CultureInfo.InvariantCulture)),
            painting.texture.width.ToString(), painting.texture.height.ToString(), Number(painting.rect.width), Number(painting.rect.height), Number(painting.pixelsPerUnit),
            Number(geometry.bounds.x), Number(geometry.bounds.y), Number(geometry.bounds.width), Number(geometry.bounds.height),
            Number(geometry.footprint.x), Number(geometry.footprint.y), Number(geometry.footprint.width), Number(geometry.footprint.height) };
        File.AppendAllText(output + "Sources.csv", string.Join(",", values) + "\n");
    }
}
#endif
