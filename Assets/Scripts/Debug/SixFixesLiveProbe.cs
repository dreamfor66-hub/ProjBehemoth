#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using DungeonSlash;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = UnityEngine.Object;

public sealed class SixFixesLiveProbe : MonoBehaviour
{
    const string Folder = "Docs/Production/SixFixes-2026-11-02/";
    GameFlowController flow;
    DungeonController dungeon;
    ExplorationView view;
    RunController run;
    CombatController combat;
    PlayerCombatData previous;
    bool background;
    int checks, failures;
    void Awake() { previous = RunSession.SelectedCharacter; background = Application.runInBackground; Application.runInBackground = true; }
    void OnDestroy() { RunSession.SelectedCharacter = previous; Application.runInBackground = background; }
    static void Call(object target, string method, params object[] args) => target.GetType().GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(target, args);
    void Check(bool passed, string label)
    { checks++; if (!passed) failures++; File.AppendAllText(Folder + "Runtime.txt", (passed ? "PASS " : "FAIL ") + label + "\n"); }
    public void Run() => StartCoroutine(SafeMatrix());
    IEnumerator SafeMatrix()
    {
        var matrix = Matrix();
        while (true)
        {
            object yielded;
            try { if (!matrix.MoveNext()) yield break; yielded = matrix.Current; }
            catch (Exception exception)
            { File.AppendAllText(Folder + "Runtime.txt", "EXCEPTION " + exception + "\n"); UnityEditor.EditorApplication.delayCall += () => UnityEditor.EditorApplication.isPlaying = false; yield break; }
            yield return yielded;
        }
    }
    IEnumerator Capture(string name)
    {
        yield return new WaitForEndOfFrame();
        var texture = ScreenCapture.CaptureScreenshotAsTexture(); File.WriteAllBytes(Folder + name + ".png", texture.EncodeToPNG()); Destroy(texture);
    }
    void Click(Button button)
    {
        var point = RectTransformUtility.WorldToScreenPoint(null, ((RectTransform)button.transform).TransformPoint(((RectTransform)button.transform).rect.center));
        var data = new PointerEventData(EventSystem.current) { position = point, button = PointerEventData.InputButton.Left };
        ExecuteEvents.Execute(button.gameObject, data, ExecuteEvents.pointerClickHandler);
    }
    IEnumerator Matrix()
    {
        Directory.CreateDirectory(Folder); File.WriteAllText(Folder + "Runtime.txt", "Scoped existing Unity runtime: six requested changes. No full balance suite.\n");
        yield return null; yield return null;
        flow = FindFirstObjectByType<GameFlowController>(); dungeon = FindFirstObjectByType<DungeonController>();
        view = FindFirstObjectByType<ExplorationView>(); run = FindFirstObjectByType<RunController>(); combat = FindFirstObjectByType<CombatController>();
        RunSession.SelectedCharacter = combat.Content.characters.First(character => character.character == CharacterKind.Warrior);
        flow.StartNewRun(); yield return null;
        Check(run.State.Spellbook.Count == 1 && run.State.SelectedSkill.displayName == "열참" && run.State.SkillSlotCapacity == 3, "Warrior starts with only 열참 and three slots");
        var stock = run.GetShopStock(123, 456);
        Check(stock.All(offer => offer.Price == (offer.Perk != null ? offer.Perk.shopPrice : offer.Item.price) * 5), "all merchant categories priced 5x");
        Check(ReferenceEquals(stock, run.GetShopStock(123, 456)), "stock and prices frozen on revisiting same merchant");
        run.State.GainGold(126 - run.State.Gold);
        Check(stock.Where(offer => offer.Perk != null).All(offer => !run.Shop.CanPurchase(run.State, offer)), "126G cannot buy a 175G Warrior perk");
        var offerToBuy = stock.First(offer => offer.Perk != null); run.State.GainGold(offerToBuy.Price);
        var beforeGold = run.State.Gold;
        Check(run.TryBuy(offerToBuy) && beforeGold - run.State.Gold == offerToBuy.Price && offerToBuy.Purchased && !run.TryBuy(offerToBuy), "purchase spends exactly displayed 5x price, no duplicate purchase");
        foreach (var budgetGuid in UnityEditor.AssetDatabase.FindAssets("t:ActGrowthBudget"))
        {
            var budget = UnityEditor.AssetDatabase.LoadAssetAtPath<ActGrowthBudget>(UnityEditor.AssetDatabase.GUIDToAssetPath(budgetGuid));
            Check(Mathf.Abs(budget.ExpectedPerkCount - 10) < .01f && Mathf.Abs(budget.ExpectedRelicCount - 2) < .01f, "B" + budget.act + " revised acquisition assumptions still total 10 perks / 2 relics");
        }
        var shop = FindFirstObjectByType<ShopView>(FindObjectsInactive.Include);
        shop.Show(stock, run.State, run.Shop, _ => { }, () => { }); yield return Capture("Shop-5x"); shop.Hide();
        foreach (var act in new[] { 1, 2, 3 })
        {
            flow.DebugJumpToChapter(act);
            foreach (var art in new[] { dungeon.Exploration.eliteEntrance, dungeon.Exploration.bossEntrance, dungeon.Exploration.lockedDoor })
            foreach (var facing in new[] { 0, 1, 3 })
            {
                flow.DebugPlaceRoomObject(art, facing, false); yield return null; yield return null;
                var slot = view.slots.First(item => item.gameObject.activeInHierarchy && item.BoundData == art);
                if (facing != 0)
                {
                    var anchor = ((RectTransform)slot.transform).anchorMin;
                    var support = view.Wall(facing == 1 ? RelativeDirection.Left : RelativeDirection.Right);
                    Check(Vector2.Distance(anchor, FloorArtwork.WallGroundAt(support, anchor.x)) < .001f, $"B{act}/{art.name}/{facing} ground follows authored wall-floor perspective when horizontal socket changes");
                }
                Check(facing == 0 || slot.painting.enabled && slot.painting.sprite == art.side, $"B{act}/{art.name}/{facing} uses authored native-aspect side facade, not warped mesh");
                Check(Mathf.Approximately(slot.painting.color.r, slot.painting.color.g) && Mathf.Approximately(slot.painting.color.g, slot.painting.color.b), $"B{act}/{art.name}/{facing} hue-neutral exposure");
                if (facing != 0 || act == 1) yield return Capture($"B{act}-{art.name}-{facing}");
            }
        }
        flow.DebugJumpToChapter(1);
        var root = UnityEditor.AssetDatabase.LoadAssetAtPath<RoomObjectData>("Assets/Data/Presentation/Exploration/Data_RoomObject_유리덮개.asset");
        foreach (var facing in new[] { 0, 1, 3 })
        {
            flow.DebugPlaceRoomObject(root, facing, false); yield return null;
            var slot = view.slots.First(item => item.gameObject.activeInHierarchy && item.BoundData == root);
            Check(root.sidePaintedForRightWall && (facing == 0 || (slot.painting.rectTransform.localScale.x < 0) == (facing == 1)), "root attachment authored side plane faces room on view " + facing);
            yield return Capture("RootAttachment-" + facing);
        }
        foreach (var name in new[] { "길위의노마법사", "금니의도박꾼", "버려진호위용병", "노마법사의펼친책", "성직자", "깃발곁의가시등짐승" })
        {
            var art = UnityEditor.AssetDatabase.LoadAssetAtPath<RoomObjectData>("Assets/Data/Presentation/Exploration/Data_RoomObject_" + name + ".asset");
            foreach (var facing in new[] { 0, 1, 2, 3 })
            {
                flow.DebugPlaceRoomObject(art, facing, false); yield return null;
                var slot = view.slots.First(item => item.gameObject.activeInHierarchy && item.BoundData == art);
                var right = ((RectTransform)slot.transform).anchorMin.x > .5f;
                Check((slot.painting.rectTransform.localScale.x < 0) == (right != art.GazeFacesLeft(facing)), name + "/" + facing + " gaze points inward, view identity preserved");
                yield return Capture("Npc-" + name + "-" + facing);
            }
        }
        flow.DebugPlaceRoomObject(dungeon.Exploration.hiddenWall, 1, false); yield return null;
        var passage = dungeon.State.Graph.Passages.First();
        var hidden = view.slots.First(item => item.gameObject.activeInHierarchy && item.BoundData == dungeon.Exploration.hiddenWall);
        var wall = view.wallSearchEffect.wall; var wallOrigin = wall.anchoredPosition;
        Click(hidden.button); yield return null;
        Check(passage.SearchProgress == 1 && view.narrationText.text == GameText.Get("ui.explore.wall.hollow"), "first wall knock gives hollow clue");
        Check(view.wallSearchEffect.IsPlaying && !hidden.button.interactable, "knock emits fragments and disables repeat investigation");
        for (var repeat = 0; repeat < 12; repeat++) { Click(hidden.button); Call(flow, "InvestigatePassage", passage); }
        Check(passage.SearchProgress == 1, "rapid click spam and direct callbacks cannot skip clue");
        yield return new WaitForSecondsRealtime(.12f); yield return Capture("SecretWall-FirstKnock");
        yield return new WaitForSecondsRealtime(1.4f);
        Check(view.narration.alpha > .99f && passage.SearchProgress == 1 && wall.anchoredPosition == wallOrigin, "clue remains readable and tiny tremor restores exact wall position");
        yield return new WaitForSecondsRealtime(1.2f);
        Click(hidden.button); yield return null;
        Check(passage.SearchProgress == 2 && view.narrationText.text == GameText.Get("ui.explore.wall.loose"), "second spaced knock gives falling mortar clue");
        yield return Capture("SecretWall-SecondKnock");
        yield return new WaitForSecondsRealtime(dungeon.Exploration.secretWallSearchInterval + .1f);
        Click(hidden.button); yield return null;
        Check(passage.Discovered && passage.SearchProgress == 3 && view.narrationText.text == GameText.Get("ui.explore.wall.opened"), "third spaced knock opens passage with discovery text");
        yield return Capture("SecretWall-Opened");
        var practice = new GameObject("Scoped skill impact practice").AddComponent<OctoberReviewLiveProbe>(); practice.Setup(CharacterKind.Warrior, false);
        yield return null; yield return null;
        var scene = FindFirstObjectByType<CombatSceneView>();
        var skill = run.State.SelectedSkill; var position = scene.MonsterPosition;
        var segment = new AttackSegment(position + Vector2.left * 320, position + Vector2.right * 320, combat.Player.SegmentWidth);
        var input = FindFirstObjectByType<CombatInputController>();
        Vector2 ScreenAt(Vector2 point) => RectTransformUtility.WorldToScreenPoint(scene.UiCamera, scene.LogicalArea.TransformPoint(point));
        var hp = combat.Enemies[0].CurrentHp; var mp = combat.Player.CurrentMp;
        Call(input, "Begin", -2, ScreenAt(segment.Start));
        yield return null;
        Call(input, "Move", -2, ScreenAt(segment.End)); Call(input, "End", -2, ScreenAt(segment.End), false);
        Check(combat.Enemies[0].CurrentHp < hp && combat.Player.CurrentMp < mp, "quick right stroke beyond target uses 열참 with path damage and MP cost");
        Check(scene.IsCameraShaking && scene.IsCriticalFlashing && HitFxTable.Instance.Get(skill.hits[0].hitFxType).heavySlash && HitFxTable.Instance.Get(skill.hits[0].hitFxType).slashWidthMultiplier > 2, "열참 hit gives heavy ribbon, strong camera shake and single fading flash");
        yield return Capture("YeolCham-Impact");
        yield return new WaitForSecondsRealtime(.55f);
        Check(!scene.IsCameraShaking && !scene.IsCriticalFlashing, "impact feedback ends and restores scene");
        run.State.RuntimeFor(skill).ResetCooldown(); combat.Player.RefillMp();
        Check(combat.TryUseSkill(skill, new AttackSegment(position + Vector2.up * 330 + Vector2.left * 160, position + Vector2.up * 330 + Vector2.right * 160, 20)) && !scene.IsCameraShaking && !scene.IsCriticalFlashing, "off-path miss has slash but no false impact shake/flash");
        File.AppendAllText(Folder + "Runtime.txt", $"COMPLETE {checks} checks; {failures} failures.\n");
        UnityEditor.EditorApplication.delayCall += () => UnityEditor.EditorApplication.isPlaying = false;
    }
}
#endif
