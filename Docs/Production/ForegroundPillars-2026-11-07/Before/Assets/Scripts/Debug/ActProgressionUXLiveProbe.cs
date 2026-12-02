#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using DungeonSlash;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class ActProgressionUXLiveProbe:MonoBehaviour
{
    const string Folder="Docs/Production/ActProgressionUX-2026-11-07/";
    int failed,checks;
    bool previousBackground;
    void Awake(){previousBackground=Application.runInBackground;Application.runInBackground=true;}
    void OnDestroy(){Application.runInBackground=previousBackground;Time.timeScale=1;}
    GameFlowController liveFlow;RunExpansionView liveView;ShopView liveShop;RunController liveRun;CombatController liveCombat;
    ShopOffer[] liveOffers;bool manual;int previousSlot=-1;
    void Update()
    {
        if(!manual)return;
        const string control="Temp/ActUXLive.command";
        if(File.Exists(control))
        {
            var command=File.ReadAllText(control).Trim();File.Delete(control);
            if(command=="stop"){Time.timeScale=1;UnityEditor.EditorApplication.isPlaying=false;return;}
            if(command=="event")ShowLiveEvent();
            if(command=="shop"){liveView.HideModal();liveShop.Show(liveOffers,liveRun.State,liveRun.Shop,_=>{},()=>liveShop.Hide());}
            if(command=="keys")
            {
                liveShop.Hide();liveView.HideModal();Time.timeScale=0;
                var spells=liveCombat.Content.spells.Where(s=>s.CanUse(CharacterKind.Warrior)).Take(3).ToArray();
                for(var i=0;i<spells.Length;i++){liveRun.State.RememberSpell(spells[i]);liveRun.State.EquipKnownSkill(i,spells[i]);}
                liveCombat.PrepareFixedEncounter(liveRun.State,liveCombat.Content.stages[0].earlyCombats[0],1);liveCombat.BeginPreparedCombat();
                FindFirstObjectByType<CombatInputController>().enabled=true;
            }
            if(command=="hover")
            {
                var choice=liveView.ActiveChoices.First(c=>c.button.gameObject.activeSelf);
                choice.button.GetComponent<ChoicePreview>()?.OnPointerEnter(new PointerEventData(EventSystem.current){position=new Vector2(Screen.width*.6f,Screen.height*.4f)});
            }
        }
        if(liveCombat.IsActive&&liveRun.State.SelectedSkillIndex!=previousSlot)
        {previousSlot=liveRun.State.SelectedSkillIndex;File.AppendAllText(Folder+"NativeKeys.txt",previousSlot+" "+liveRun.State.SelectedSkill?.displayName+"\n");}
    }
    void ShowLiveEvent()
    {
        liveShop.Hide();liveCombat.ResetEncounter();Time.timeScale=1;
        var story=liveCombat.Content.events.First(e=>e.id=="StormBottle");
        typeof(GameFlowController).GetMethod("ShowEventPage",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(liveFlow,new object[]{FindFirstObjectByType<DungeonController>().State.Player.CurrentRoom,story,0,0});
    }
    T Field<T>(object o,string name)=>(T)o.GetType().GetField(name,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic).GetValue(o);
    void Check(bool pass,string label){checks++;if(!pass)failed++;File.AppendAllText(Folder+"Runtime.txt",(pass?"PASS ":"FAIL ")+label+"\n");}
    public void Run()=>StartCoroutine(Matrix());
    IEnumerator Capture(string name)
    {
        yield return new WaitForSecondsRealtime(.4f);Canvas.ForceUpdateCanvases();yield return new WaitForEndOfFrame();Directory.CreateDirectory(Folder+"Screens");
        var image=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(Folder+"Screens/"+name+".png",image.EncodeToPNG());Destroy(image);
        yield return null;
    }
    IEnumerator Matrix()
    {
        File.WriteAllText(Folder+"Runtime.txt","Existing Unity Editor; scoped UI/event/input checks.\n");
        yield return null;yield return null;
        var flow=FindFirstObjectByType<GameFlowController>();flow.StartNewRun();yield return new WaitForSecondsRealtime(1);
        flow.StopAllCoroutines();flow.enabled=false;
        FindFirstObjectByType<RoomTransitionView>()?.RevealScene();
        foreach(var transition in FindObjectsByType<PixelDitherTransition>(FindObjectsInactive.Include,FindObjectsSortMode.None))transition.Reveal();
        yield return new WaitForSecondsRealtime(1);
        var run=FindFirstObjectByType<RunController>();var combat=FindFirstObjectByType<CombatController>();
        var content=combat.Content;var view=FindFirstObjectByType<RunExpansionView>();var shop=FindFirstObjectByType<ShopView>(FindObjectsInactive.Include);
        RunSession.SelectedCharacter=content.characters.First(c=>c.character==CharacterKind.Warrior);run.BeginRun();
        view.HideModal();run.State.GainGold(10000);
        var offers=content.equipment.Where(e=>e!=null&&e.IsRelic&&e.scope==RelicScope.Shared&&e.grantedSpell==null).Take(18).Select(e=>new ShopOffer(e)).ToArray();
        Action<ShopOffer> buy=null;buy=offer=>{run.TryBuy(offer);shop.Show(offers,run.State,run.Shop,buy,()=>shop.Hide());};
        foreach(var count in new[]{6,10,12,18})
        {
            shop.Show(offers.Take(count).ToArray(),run.State,run.Shop,buy,()=>shop.Hide());yield return null;
            Check(!shop.previousPage.gameObject.activeSelf&&!shop.nextPage.gameObject.activeSelf,count+" stock has no page controls");
            Check(shop.GetComponentsInChildren<ShopItemView>().Length==count,count+" visible stock cards");
            var shopPanel=(RectTransform)Field<GameObject>(shop,"panel").transform;
            Check(shopPanel.GetComponent<Image>().sprite!=null,"shop background has a real imported sprite");
            Check(shop.GetComponentsInChildren<ShopItemView>().All(card=>{var bounds=RectTransformUtility.CalculateRelativeRectTransformBounds(shopPanel,card.transform);return bounds.min.x>=shopPanel.rect.xMin&&bounds.max.x<=shopPanel.rect.xMax&&bounds.min.y>=shopPanel.rect.yMin&&bounds.max.y<=shopPanel.rect.yMax;}),count+" stock cards fit within the shop frame");
            yield return Capture("Shop-"+count);
        }
        shop.purchase.onClick.Invoke();Check(offers[0].Purchased,"purchase updates stable stock slot");shop.Hide();
        foreach(var story in content.events.Where(s=>s!=null&&!s.excludedFromRandomPool))
        {
            foreach(var page in story.pages)
            {
                var choices=page.options.Select(o=>new PresentationChoice{Title=o.title,Description=o.description,
                    PreviewTitle=o.title,PreviewDescription=(string)typeof(GameFlowController).GetMethod("PreviewEventRewards",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(flow,new object[]{story,o,0})}).ToArray();
                view.ShowModal(story.displayName,page.narrative,choices,page.illustration!=null?page.illustration:story.illustration,illustratedEvent:true);yield return null;
                Check(!view.previousPage.gameObject.activeSelf&&!view.nextPage.gameObject.activeSelf,story.id+" current choices on one page");
                Check(view.ActiveChoices.Count(c=>c.button.gameObject.activeSelf)==choices.Length,story.id+" all current choices visible");
                var modalRect=(RectTransform)view.modal.transform;
                Check(view.ActiveChoices.Where(c=>c.button.gameObject.activeSelf).All(c=>{var bounds=RectTransformUtility.CalculateRelativeRectTransformBounds(modalRect,c.button.transform);return bounds.min.y>=modalRect.rect.yMin&&bounds.max.y<=modalRect.rect.yMax;}),story.id+" choice rows fit inside the event frame");
            }
        }
        var bottle=content.events.First(e=>e.id=="StormBottle");var first=bottle.pages[0];
        typeof(GameFlowController).GetMethod("ShowEventPage",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(flow,new object[]{FindFirstObjectByType<DungeonController>().State.Player.CurrentRoom,bottle,0,0});
        yield return null;var reveal=view.modalNarrative.GetComponent<EventNarrativeReveal>();
        Check(view.modalNarrative.maxVisibleCharacters<first.narrative.Length,"event narrative reveals cumulatively from its beginning");reveal.Complete();
        yield return Capture("Event-Story");
        view.ActiveChoices.First(c=>c.button.gameObject.activeSelf).button.onClick.Invoke();yield return null;
        var reward=view.ActiveChoices.First(c=>c.button.gameObject.activeSelf);reward.button.GetComponent<ChoicePreview>().OnPointerEnter(new PointerEventData(EventSystem.current){position=new Vector2(Screen.width*.7f,Screen.height*.4f)});
        Check(view.tooltip.IsVisible&&view.tooltip.VisibleTitle.Contains("폭풍"),"reward hover exposes its actual relic details");yield return Capture("Event-RewardHover");view.tooltip.Hide();view.HideModal();
        var revealed=FindFirstObjectByType<RoomPillarOcclusion>();Check(revealed!=null&&revealed.source!=null,"foreground pillar object uses actual room painting");
        run.State.LearnSpell(content.spells.First(s=>s.CanUse(CharacterKind.Warrior)));
        foreach(var slot in new[]{0,1,2}){var before=run.State.SelectedSkill;run.State.SelectSkill(slot);Check(run.State.SelectedSkill!=null,"slot selection preserves a valid skill "+slot);}
        run.BeginRun();run.State.Seed=11072026;
        var npcRoom=FindFirstObjectByType<DungeonController>().State.Player.CurrentRoom;
        var stolen=bottle.pages.SelectMany(p=>p.options).First(o=>o.hostility==EventHostility.Plunder);
        var goldBeforePlunder=run.State.Gold;
        typeof(GameFlowController).GetMethod("PlunderNpc",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(flow,new object[]{npcRoom,bottle,stolen});
        Check(run.State.NpcInfamy==1,"lethal plunder gains NPC infamy");
        Check(npcRoom.IsCleared&&npcRoom.ObjectRemoved,"murdered NPC is removed from this room");
        Check(run.State.EquippedItems.Any(e=>e.id=="StormBottle"),"plunder includes the authored purchasable relic");
        Check(run.State.Gold>=goldBeforePlunder+bottle.plunderBonusGold,"plunder includes extra gold");
        Check(run.State.Spellbook.Count>1,"plunder remembers obtainable spell rewards without replacing equipped skills");
        view.HideModal();
        var escaped=false;var fearMethod=typeof(GameFlowController).GetMethod("TryNpcInfamyReaction",BindingFlags.Instance|BindingFlags.NonPublic);
        for(var seed=1;seed<=40&&!escaped;seed++)
        {run.State.Seed=seed;run.State.InfamyObservedRooms.Clear();var room=new DungeonRoom(900+seed,new DungeonPosition(0,0));escaped=(bool)fearMethod.Invoke(flow,new object[]{room,bottle});if(escaped)Check(room.IsCleared&&room.ObjectRemoved,"recognized NPC flees and removes its encounter");}
        Check(escaped,"infamy can cause a deterministic future NPC escape");view.HideModal();
        var approach=UnityEditor.AssetDatabase.LoadAssetAtPath<NpcApproachData>("Assets/Data/Dungeon/NpcApproaches/Data_NpcApproach_행상.asset");
        typeof(GameFlowController).GetMethod("BeginNpcIdentityCombat",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(flow,new object[]{npcRoom,approach,approach.concealedEncounter});
        Check(combat.IsActive&&!view.IsModalOpen,"NPC ambush enters live combat without a confirmation page");
        Check(combat.Enemies.Any(e=>e.CurrentHp<e.MaxHp),"NPC ambush applies its authored opening HitData once");
        combat.ResetEncounter();view.HideModal();
        typeof(GameFlowController).GetMethod("BeginNpcIdentityCombat",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(flow,new object[]{npcRoom,approach,approach.encounter});
        Check(combat.IsActive&&combat.Enemies.Any(e=>e.CurrentHp<e.MaxHp),"ordinary human merchant also enters a real battle with an opening hit");
        yield return Capture("Merchant-Human-Combat");
        float npcWait=0;while(combat.Enemies.First().State!=MonsterState.Charging&&npcWait<12){npcWait+=Time.deltaTime;yield return null;}
        Check(combat.Enemies.First().State==MonsterState.Charging,"ordinary merchant exposes an authored charge and weak point");
        yield return Capture("Merchant-Ready-WeakPoint");
        var merchantEnemy=combat.Enemies.First();var point=merchantEnemy.WeakPoints.First().HitShape.Center;
        combat.ExecuteAttack(new AttackSegment(point-Vector2.right*90,point+Vector2.right*90,combat.Player.SegmentWidth),true);
        Check(merchantEnemy.IsStunned,"merchant padlock weak point resolves through the normal charged-hit path");
        yield return Capture("Merchant-Stunned");combat.ResetEncounter();view.HideModal();
        run.BeginRun();run.State.Seed=11072026;
        var merchantStock=run.GetShopStock(run.State.Seed,700).Select(o=>o.DisplayName+":"+o.Price).ToArray();
        run.State.CommitNpcMurder();run.ClearChapterShopCache();
        Check(merchantStock.SequenceEqual(run.GetShopStock(run.State.Seed,700).Select(o=>o.DisplayName+":"+o.Price)),"global NPC infamy preserves ordinary merchant stock and prices");
        yield return DoorAndWorldFrames(run);
        File.AppendAllText(Folder+"Runtime.txt",$"COMPLETE checks={checks} failures={failed}. Native number-key and subjective feel checks remain separate.\n");
        liveFlow=flow;liveView=view;liveShop=shop;liveRun=run;liveCombat=combat;liveOffers=offers;manual=true;
        shop.Show(offers,run.State,run.Shop,_=>{},()=>shop.Hide());File.WriteAllText(Folder+"ManualReady.txt","shop displayed; live command event/hover/keys/stop\n");
    }
    IEnumerator DoorAndWorldFrames(RunController run)
    {
        var backdrop=FindFirstObjectByType<StageBackdropView>();var exploration=FindFirstObjectByType<ExplorationView>();
        backdrop.enabled=false;exploration.SetVisible(true);
        var door=UnityEditor.AssetDatabase.LoadAssetAtPath<RoomObjectData>("Assets/Data/Presentation/Exploration/Data_RoomObject_잠긴문.asset");
        for(var act=1;act<=3;act++)
        {
            var graph=new DungeonGraph();var center=graph.AddRoom(new DungeonPosition(0,0));
            foreach(var offset in new[]{new DungeonPosition(0,1),new DungeonPosition(-1,0),new DungeonPosition(1,0)})graph.Connect(center,graph.AddRoom(offset));
            DungeonRunState state=null;
            for(var seed=1;seed<100;seed++){state=new DungeonRunState(seed,graph,act);if(StageBackdropView.ThemeFor(backdrop.artwork[act-1],state,center)==null)break;}
            run.State.CurrentAct=act;backdrop.Refresh(act,state);exploration.Clear();
            for(var i=0;i<3;i++)exploration.Add(door,i,false,backdrop.artwork[act-1].wallObjectSupports[i],1,false,()=>{});
            yield return null;
            Check(FindFirstObjectByType<RoomPillarOcclusion>().transform.GetSiblingIndex()>exploration.objectLayer.GetSiblingIndex(),"B"+act+" pillars draw above left/right/front door objects");
            yield return Capture("Doors-B"+act);
        }
        run.State.CurrentAct=1;exploration.Clear();backdrop.Refresh(1,FindFirstObjectByType<DungeonController>().State);
        var subjects=new[]{"Data_RoomObject_상인","Data_RoomObject_번개병장수","Data_RoomObject_깃발곁의가시등짐승"};
        for(var i=0;i<subjects.Length;i++)
        {var art=UnityEditor.AssetDatabase.LoadAssetAtPath<RoomObjectData>("Assets/Data/Presentation/Exploration/"+subjects[i]+".asset");exploration.Add(art,0,false,new Vector2(.25f+i*.25f,.33f),1,false,()=>{});}
        yield return Capture("World-NPC-Continuity");exploration.Clear();backdrop.enabled=true;
    }
}
#endif
