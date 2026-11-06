#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
namespace DungeonSlash
{
    public sealed partial class ExplorationDepthLiveProbe
    {
        public void RunAppliedColorFoundation()
        {
            outputFolder="Docs/Production/AppliedColorDirection-2026-11-01/Runtime/Backgrounds/";
            reportPrefix="Applied";
            StartCoroutine(Guarded(ExistingArtFoundation(false,false)));
        }
        public void RunAppliedColor(string mode)
        {
            if(mode=="backgrounds"){RunAppliedColorFoundation();return;}
            outputFolder="Docs/Production/AppliedColorDirection-2026-11-01/Runtime/"+mode+"/";
            if(mode=="dd-background")outputFolder="Docs/Production/DDDrawingDirection-2026-11-01/Runtime/";
            reportPrefix="Applied";
            StartCoroutine(Guarded(mode=="dd-background"?AppliedDrawingBackground():mode=="actors"?AppliedActors():mode=="merchant-monster"?AppliedMonsters(true):mode=="monsters"?AppliedMonsters():mode=="outgame-start"?OutgameRenewal(true):mode=="outgame"?OutgameRenewal():mode=="npc-front"?AppliedWorld(true,true):mode=="npcs"?AppliedWorld(true,false):mode=="world"?AppliedWorld():mode=="companion"?PaletteCohesion(true,false):mode=="camp"?AppliedCamp():mode=="ui"?AppliedUi():mode=="ui-shop"?AppliedShopOnly():mode=="events"?AppliedEventArt():PaletteCohesion(false,true)));
        }
        [Serializable] sealed class DrawingSource { public string source; }
        IEnumerator AppliedDrawingBackground()
        {
            yield return AppliedContext();Require(flow.DebugJumpToChapter(1),"drawing study actual chapter1");
            Require(flow.DebugClearInspectionRoom(),"drawing study clear fixture only");yield return Settle();
            var record=JsonUtility.FromJson<DrawingSource>(File.ReadAllText("Docs/Production/DDDrawingDirection-2026-11-01/B1-Approved-SurfaceCleanup-v2.json"));
            var texture=new Texture2D(2,2);Require(texture.LoadImage(File.ReadAllBytes(record.source)),"candidate loads original generated PNG");texture.filterMode=FilterMode.Bilinear;
            var sprite=Sprite.Create(texture,new Rect(0,0,texture.width,texture.height),Vector2.one*.5f,100);sprite.name="DD drawing study - temporary runtime only";
            var body=Ref<Image>(FindFirstObjectByType<PlayerView>(),"body");var bodyWasEnabled=body.enabled;
            backdrop.enabled=false;var oldSprite=backdrop.background.sprite;var oldColor=backdrop.background.color;
            try
            {
                foreach(var layer in backdrop.doorLayers)if(layer!=null)layer.enabled=false;
                backdrop.background.sprite=sprite;backdrop.background.color=Color.white;body.enabled=false;yield return Settle();
                yield return Shot("DD-B1-Background-Only");body.enabled=bodyWasEnabled;yield return Settle();
                yield return Shot("DD-B1-With-Current-Actor");
                Check(backdrop.background.sprite==sprite,"candidate displayed in actual existing room canvas");
                log.AppendLine("DRAWING STUDY ONLY: current actor and old door overlays are not declared DD-style accepted. Candidate does not mutate production PNGs, scene or gameplay data.");
            }
            finally
            {body.enabled=bodyWasEnabled;backdrop.background.sprite=oldSprite;backdrop.background.color=oldColor;backdrop.enabled=true;Destroy(sprite);Destroy(texture);}
            Require(flow.DebugJumpToChapter(1),"drawing study returns chapter1 start");
        }
        IEnumerator AppliedContext()
        {
            flow=FindFirstObjectByType<GameFlowController>();dungeon=FindFirstObjectByType<DungeonController>();run=FindFirstObjectByType<RunController>();
            combat=FindFirstObjectByType<CombatController>();world=FindFirstObjectByType<ExplorationView>();backdrop=FindFirstObjectByType<StageBackdropView>();expansion=FindFirstObjectByType<RunExpansionView>();
            yield return Settle(.8f);yield return CloseMessages();
        }
        IEnumerator AppliedActors()
        {
            yield return AppliedContext();var content=Ref<GameContent>(flow,"content");
            var target=combat.GetDebugMonsterCatalog().FirstOrDefault(m=>m.name.Contains("고블린"))??combat.GetDebugMonsterCatalog().First();
            foreach(var character in content.characters.Where(content.IsPlayable))
            {
                RunSession.SelectedCharacter=character;run.BeginRun();
                for(var act=1;act<=3;act++)
                {
                    Require(flow.DebugJumpToChapter(act),"actual actor chapter "+character.character+" B"+act);yield return Settle();
                    Require(flow.DebugClearInspectionRoom(),"clear actor inspection room");
                    var room=dungeon.State.Player.CurrentRoom;var fixture=ScriptableObject.CreateInstance<RandomEventData>();
                    fixture.roomInteriors=new Sprite[3];fixture.roomInteriors[act-1]=backdrop.artwork[act-1].walls;room.Story=fixture;room.StoryPrepared=true;
                    Navigation();yield return Settle();var navBody=Ref<Image>(FindFirstObjectByType<PlayerView>(),"body");
                    Check(navBody.enabled&&navBody.sprite==character.combatAnimation.idle,"actual navigation PNG "+character.character+" B"+act);
                    yield return Shot("Actor-"+character.character+"-B"+act+"-Navigation");room.Story=null;Destroy(fixture);
                }
                flow.DebugJumpToChapter(1);Require(flow.StartCheatBattle(target),"actual combat actor "+character.character);yield return WaitCombat();
                yield return CloseMessages();
                Require(!expansion.IsModalOpen,"actor painting is unobscured by tutorial/message modal "+character.character);
                combat.enabled=false;var player=FindFirstObjectByType<PlayerView>();var body=Ref<Image>(player,"body");var animator=body.GetComponent<CombatSpriteAnimator>();
                Require(animator!=null,"authored player animator "+character.character);
                var rootPosition=player.Root.anchoredPosition;
                foreach(var pose in new[]{CombatVisualState.Idle,CombatVisualState.Ready,CombatVisualState.Attack,CombatVisualState.Guard})
                {
                    animator.Play(character.combatAnimation,pose,true);yield return Settle();
                    Check(body.enabled&&body.sprite==character.combatAnimation.For(pose),"actual distinct PNG "+character.character+"/"+pose);
                    Check(player.Root.anchoredPosition==rootPosition,"no procedural pose displacement "+character.character+"/"+pose);
                    yield return Shot("Actor-"+character.character+"-"+pose);
                }
                if(character.combatAnimation.readyLeftToRight!=null||character.combatAnimation.attackLeftToRight!=null)
                foreach(var pose in new[]{CombatVisualState.Ready,CombatVisualState.Attack})
                {
                    animator.Play(character.combatAnimation,pose,true,SwordSwingDirection.LeftToRight);yield return Settle();
                    Check(body.enabled&&body.sprite==character.combatAnimation.For(pose,SwordSwingDirection.LeftToRight),"actual directional PNG "+character.character+"/"+pose);
                    yield return Shot("Actor-"+character.character+"-"+pose+"-LeftToRight");
                }
                combat.enabled=true;
            }
            RunSession.SelectedCharacter=priorCharacter;run.BeginRun();Require(flow.DebugJumpToChapter(1),"return to original selected class chapter1 start");
            log.AppendLine("Art framing/PNG binding only. No DPS, reward, fatigue or whole-system regression.");
        }
        IEnumerator AppliedCamp()
        {
            yield return AppliedContext();var subject=dungeon.Exploration.For(RoomEncounterType.Camp);
            for(var act=1;act<=3;act++)
            {
                Require(flow.DebugJumpToChapter(act),"camp actual chapter "+act);Require(flow.DebugPlaceRoomObject(subject,0,false),"saved blind camp alcove B"+act);yield return Settle();
                yield return Shot("Camp-B"+act+"-World");Click(Slot(subject).button);yield return Settle();
                Check(expansion.modalIllustration.sprite==flow.campIllustration,"new actual painted camp popup B"+act);
                Check(expansion.modalIllustration.sprite.texture.width>1000,"full resolution painted camp source B"+act);
                yield return Shot("Camp-B"+act+"-Popup");Click(expansion.ActiveChoices.Last(c=>c.button.gameObject.activeInHierarchy).button);yield return Settle();
                Check(flow.State==GameFlowState.DungeonNavigation,"camp leave returns to same alcove B"+act);
            }
            Require(flow.DebugJumpToChapter(1),"camp review returns to start");
        }
        IEnumerator AppliedEventArt()
        {
            yield return AppliedContext();var content=Ref<GameContent>(flow,"content");
            foreach(var story in content.events.Where(e=>e!=null&&!e.excludedFromRandomPool))
            {
                Require(story.worldObject!=null,"active encounter owns a visible subject "+story.id);
                Require(flow.DebugJumpToChapter(Mathf.Clamp(story.minAct,1,3)),"actual event chapter "+story.id);
                Require(flow.DebugPlaceRoomObject(story.worldObject,0,false),"actual authored event placement "+story.id);yield return Settle();
                Click(Slot(story.worldObject).button);yield return Settle();
                Check(expansion.IsModalOpen||flow.State==GameFlowState.RoomEvent,"actual first encounter responds "+story.id);
                if(expansion.modalIllustration.sprite!=null)log.AppendLine("VISIBLE EVENT ART "+story.id+": "+AssetDatabase.GetAssetPath(expansion.modalIllustration.sprite));
                yield return Shot("Event-"+story.id+"-Opening");
            }
            Require(flow.DebugJumpToChapter(1),"event art review returns chapter1 start");
            log.AppendLine("Opening art/context only; no choice outcomes or event/balance regression.");
        }
        IEnumerator AppliedUi()
        {
            yield return AppliedContext();var content=Ref<GameContent>(flow,"content");
            var character=content.characters.Single(c=>c.character==CharacterKind.Wizard);RunSession.SelectedCharacter=character;run.BeginRun();flow.DebugJumpToChapter(1);yield return Settle();
            var cards=FindFirstObjectByType<PerkChoiceView>(FindObjectsInactive.Include);Require(cards!=null,"actual saved reward cards");
            var items=Ref<System.Collections.Generic.List<PerkChoiceItem>>(cards,"items");
            for(var i=0;i<content.perks.Count;i+=3)
            {
                var group=content.perks.Skip(i).Take(3).ToArray();cards.Show(group,_=>{});yield return Settle();
                for(var j=0;j<group.Length;j++)Check(Ref<Image>(items[j],"icon").sprite==group[j].icon,"actual perk icon "+group[j].id);
                yield return Shot("UI-Perks-"+(i/3+1));cards.Hide();
            }
            var relics=content.equipment.Where(e=>e!=null&&e.IsRelic).ToArray();
            for(var i=0;i<relics.Length;i+=3)
            {
                var group=relics.Skip(i).Take(3).ToArray();cards.ShowRelics(group,_=>{});yield return Settle();
                for(var j=0;j<group.Length;j++)Check(Ref<Image>(items[j],"icon").sprite==group[j].icon,"actual relic icon "+group[j].id);
                yield return Shot("UI-Relics-"+(i/3+1));cards.Hide();
            }
            foreach(var spell in content.spells)run.State.RememberSpell(spell);
            expansion.ShowSpellbook();yield return Settle();var book=expansion.spellbookView;
            foreach(var spell in content.spells)
            {
                book.Preview(spell);yield return Settle();if(book.equip.IsInteractable())Click(book.equip);yield return Settle();
                var path=AssetDatabase.GetAssetPath(spell.icon);Check(path=="Assets/Art/UI/Icons/Items/T_UI_Icon_"+spell.id+".png","correct spell meaning bound "+spell.id);
                Check(book.slotIcons[(int)SwipeDirection.Left].sprite==spell.icon,"actual prepared spellbook icon "+spell.id);
                Check(spell.icon.texture.width>=512&&spell.icon.texture.filterMode==FilterMode.Bilinear,"painted full resolution spell import "+spell.id);
                yield return Shot("UI-Spell-"+spell.id);
            }
            Click(book.close);yield return Settle();
            Require(flow.DebugPlaceRoomObject(dungeon.Exploration.For(RoomEncounterType.Shop),0,false),"actual saved merchant inspection");run.State.GainGold(500);Call(flow,"ShowShop",dungeon.State.Player.CurrentRoom);yield return Settle();
            yield return AppliedShopPages();
            yield return Shot("UI-Wizard-HUD-With-Spells");
            RunSession.SelectedCharacter=priorCharacter;run.BeginRun();Require(flow.DebugJumpToChapter(1),"UI art review returns original class/start");
            log.AppendLine("Actual item/reward/book/HUD presentation only. No balance/DPS or whole-system gameplay regression.");
        }
        IEnumerator AppliedShopOnly()
        {
            yield return AppliedContext();Require(flow.DebugJumpToChapter(1),"merchant art chapter1");
            Require(flow.DebugPlaceRoomObject(dungeon.Exploration.For(RoomEncounterType.Shop),0,false),"actual merchant stock placement");
            run.State.GainGold(500);Call(flow,"ShowShop",dungeon.State.Player.CurrentRoom);yield return Settle();
            yield return AppliedShopPages();Require(flow.DebugJumpToChapter(1),"merchant art review returns start");
        }
        IEnumerator AppliedShopPages()
        {
            var shop=Ref<ShopView>(flow,"shopView");var slots=Ref<System.Collections.Generic.List<ShopItemView>>(shop,"items");
            var offers=Ref<System.Collections.Generic.IReadOnlyList<ShopOffer>>(shop,"lastOffers");
            Check(offers!=null&&offers.Count==10,"actual merchant owns 10 offers across pages");
            var seen=new System.Collections.Generic.HashSet<ShopOffer>();var page=1;
            do
            {
                foreach(var item in slots.Where(s=>s.gameObject.activeInHierarchy))
                {seen.Add(item.Offer);Check(item.Offer!=null&&Ref<Image>(item,"icon").sprite==item.Offer.Icon,"actual merchant offer art "+item.Offer?.DisplayName);}
                yield return Shot("UI-Merchant-Stock-Page"+page++);
                if(shop.nextPage==null||!shop.nextPage.gameObject.activeInHierarchy||!shop.nextPage.IsInteractable())break;
                Click(shop.nextPage);yield return Settle();
            }while(page<5);
            Check(offers!=null&&seen.Count==offers.Count&&seen.All(o=>offers.Contains(o)),"every authored merchant offer reachable with actual pagination");
            Click(Ref<Button>(shop,"leaveButton"));yield return Settle();
        }
        IEnumerator AppliedWorld(bool npcsOnly=false,bool frontOnly=false)
        {
            yield return AppliedContext();var content=Ref<GameContent>(flow,"content");var settings=dungeon.Exploration;
            var subjects=settings.roomObjects.Select(b=>b.artwork).Concat(new[]{settings.key,settings.mechanism,settings.lockedDoor,settings.hiddenWall,settings.eliteEntrance,settings.bossEntrance})
                .Concat(settings.concealedEntranceClues).Concat(content.events.Where(e=>e!=null&&!e.excludedFromRandomPool).Select(e=>e.worldObject))
                .Where(a=>a!=null).Distinct().ToList();
            foreach(var story in content.events.Where(e=>e!=null&&!e.excludedFromRandomPool))
                subjects.AddRange((story.pages.Count>0?story.pages.SelectMany(p=>p.options):story.options).Select(o=>o.resultingWorldObject).Where(a=>a!=null));
            foreach(var subject in subjects.ToArray())
            {if(subject.usedForm!=null)subjects.Add(subject.usedForm);if(subject.rearApproach!=null&&subject.rearApproach.aftermath!=null)subjects.Add(subject.rearApproach.aftermath);}
            var seen=new System.Collections.Generic.HashSet<Sprite>();
            Require(flow.DebugJumpToChapter(1),"world art capture uses actual chapter1");yield return Settle();
            foreach(var subject in subjects.Distinct())
            foreach(var used in new[]{false,true})foreach(var view in new[]{0,1,2})
            {
                if(frontOnly&&view!=0)continue;
                if((subject.wallMounted||subject.fitsDoorway)&&view==2)continue;
                var expected=subject.Painting(view,used);if(expected==null||!seen.Add(expected))continue;
                if(npcsOnly&&!AssetDatabase.GetAssetPath(expected).Contains("/World/Exploration/T_Sprite_Character_")&&!expected.name.Contains("회수꾼도적"))continue;
                Require(flow.DebugPlaceRoomObject(subject,view,false),"actual saved world subject "+subject.name+"/"+view);
                if(used)
                {var room=dungeon.State.Player.CurrentRoom;room.Story=null;room.IsCleared=true;room.ObjectUsed=true;room.ObjectAftermath=subject;
                    if(room.Type==RoomEncounterType.Shop)Call(Call(flow,"GetRoomMemory",room),"MarkMerchantDeparted");Navigation();}
                yield return Settle();var shown=world.slots.FirstOrDefault(s=>s.gameObject.activeInHierarchy&&(s.BoundData==subject||s.BoundData==subject.usedForm));
                if(subject==settings.hiddenWall)
                {Check(shown!=null&&!shown.painting.enabled,"concealed wall remains actual background");continue;}
                if(subject==settings.key&&used)continue;
                if(shown==null){log.AppendLine("No standalone slot for contextual/removed subject "+subject.name+"/"+view+" used="+used);continue;}
                if(!subject.fitsDoorway&&!subject.roomInterior)Check(shown.painting.enabled&&shown.painting.sprite==expected,"actual world PNG "+expected.name);
                Check(shown.button!=null&&shown.button.IsInteractable(),"world subject retains interaction surface "+subject.name);
                yield return Shot("World-"+subject.name+"-"+view+"-"+(used?"Used":"Ready"));
            }
            Require(flow.DebugJumpToChapter(1),"world art review returns to chapter1 start");
            log.AppendLine("Scope: actual saved world PNG/used-state layout only, no event reward, map-generation, balance or whole-system regression.");
        }
        [Serializable] sealed class ColorCandidates { public ColorCandidate[] entries; }
        [Serializable] sealed class ColorCandidate { public string monster,data; }
        IEnumerator AppliedMonsters(bool merchantOnly=false)
        {
            yield return AppliedContext();
            var entries=JsonUtility.FromJson<ColorCandidates>("{\"entries\":"+File.ReadAllText("Docs/Production/AppliedColorDirection-2026-11-01/MonsterAudit/FirstColorCandidates.json").TrimStart('\uFEFF')+"}").entries;
            var catalog=combat.GetDebugMonsterCatalog();
            entries=entries.Concat(catalog.Where(m=>m.combatAnimation!=null&&m.combatAnimation.idle!=null&&(AssetDatabase.GetAssetPath(m.combatAnimation.idle).Contains("후드행상변이")||AssetDatabase.GetAssetPath(m.combatAnimation.idle).Contains("가시등시련수")))
                .Select(m=>new ColorCandidate{monster=m.displayName,data=AssetDatabase.GetAssetPath(m)})).ToArray();
            if(merchantOnly)entries=catalog.Where(m=>m.combatAnimation!=null&&m.combatAnimation.idle!=null&&new[]{"후드행상변이","회수꾼도적","회수견","가시등시련수"}.Any(n=>AssetDatabase.GetAssetPath(m.combatAnimation.idle).Contains(n))).Select(m=>new ColorCandidate{monster=m.displayName,data=AssetDatabase.GetAssetPath(m)}).ToArray();
            foreach(var entry in entries.GroupBy(e=>e.data).Select(g=>g.First()))
            {
                var monster=AssetDatabase.LoadAssetAtPath<MonsterData>(entry.data);Require(monster!=null&&catalog.Contains(monster),"actual active P1 monster "+entry.monster);
                var act=monster.name.Contains("B3")?3:monster.name.Contains("B2")?2:1;
                var leader=monster.diesWithLeader?catalog.FirstOrDefault(m=>m.supportRoster.Contains(monster)):monster;
                Require(leader!=null,"authored spawn leader "+entry.monster);flow.DebugJumpToChapter(act);Require(flow.StartCheatBattle(leader),"actual P1 combat "+entry.monster);yield return WaitCombat();
                var view=FindObjectsByType<MonsterView>(FindObjectsSortMode.None).First(v=>v.gameObject.activeInHierarchy&&Ref<MonsterData>(v,"boundData")==monster);
                var body=Ref<Image>(view,"body");combat.enabled=false;var runtime=combat.Enemies.First(e=>e.Data==monster);
                var center=view.Root.anchoredPosition+FindFirstObjectByType<CombatSceneView>().MonsterPosition;
                foreach(var pose in new[]{CombatVisualState.Idle,CombatVisualState.Ready,CombatVisualState.Attack,CombatVisualState.Stunned,CombatVisualState.Dead})
                {
                    if(pose==CombatVisualState.Stunned&&monster.combatAnimation.stunned==null)continue;
                    var sprite=monster.combatAnimation.For(pose);if(sprite==null)continue;
                    switch(pose)
                    {
                        case CombatVisualState.Idle:runtime.EndCharge();runtime.CompleteNormalAttack();break;
                        case CombatVisualState.Ready:runtime.StartCharge(center);if(runtime.State!=MonsterState.Charging)runtime.BeginNormalAttack();break;
                        case CombatVisualState.Attack:runtime.EndCharge();runtime.BeginNormalAttack();view.PlayAttack(10);break;
                        case CombatVisualState.Stunned:runtime.EnterStun();break;
                        case CombatVisualState.Dead:runtime.TakeDamage(float.MaxValue);break;
                    }
                    view.Bind(runtime);Call(combat,"SyncWeakPointViews");yield return Settle();
                    Check(body.enabled&&body.sprite==sprite,"actual monster PNG "+entry.monster+"/"+pose);
                    Check(view.Root.localScale==Vector3.one*runtime.VisualScale,"authored species volume retained "+entry.monster+"/"+pose);
                    yield return Shot("Monster-"+entry.monster+"-"+pose);
                }
                combat.enabled=true;
            }
            Require(flow.DebugJumpToChapter(1),"return to chapter1 start");
        }
    }
}
#endif
