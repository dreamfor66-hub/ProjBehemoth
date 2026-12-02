using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using DungeonSlash;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object=UnityEngine.Object;

[InitializeOnLoad]
internal static partial class ActProgressionUXPreparation
{
    internal const string Folder="Docs/Production/ActProgressionUX-2026-11-07/";
    const string Revision="v8";
    static double next;
    static ActProgressionUXPreparation()=>EditorApplication.update+=Poll;
    static void Poll()
    {
        if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.timeSinceStartup<next)return;
        next=EditorApplication.timeSinceStartup+4;
        if(!File.Exists(Folder+"Ready.txt")||File.Exists(Folder+"Installed.txt")&&File.ReadAllText(Folder+"Installed.txt").StartsWith(Revision))return;
        var scenes=new[]{"Assets/Scenes/MainGameScene.unity","Assets/Scenes/Trials/Angular01_Main.unity"};
        if(scenes.Any(p=>SceneManager.GetSceneByPath(p).isLoaded&&SceneManager.GetSceneByPath(p).isDirty))return;
        try
        {
            PrepareData();
            foreach(var path in scenes)
            {
                var scene=SceneManager.GetSceneByPath(path);var loaded=scene.isLoaded;
                if(!loaded)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
                try{PrepareScene(scene);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);}
                finally{if(!loaded)EditorSceneManager.CloseScene(scene,true);}
            }
            AssetDatabase.SaveAssets();File.WriteAllText(Folder+"Installed.txt",Revision+"\n");
        }
        catch(Exception e){File.WriteAllText(Folder+"PreparationError.txt",e.ToString());Debug.LogException(e);next+=60;}
    }
    static T[] All<T>()where T:Object=>AssetDatabase.FindAssets("t:"+typeof(T).Name,new[]{"Assets/Data"})
        .Select(g=>AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(g))).Where(a=>a!=null).ToArray();
    static RectTransform Rect(Transform parent,string name,Vector2 pos,Vector2 size)
    {
        var r=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();r.SetParent(parent,false);
        r.anchorMin=r.anchorMax=r.pivot=Vector2.one*.5f;r.anchoredPosition=pos;r.sizeDelta=size;return r;
    }
    static TextMeshProUGUI Text(Transform parent,string name,TextMeshProUGUI sample,string value,Vector2 pos,Vector2 size,float font)
    {
        var t=Rect(parent,name,pos,size).gameObject.AddComponent<TextMeshProUGUI>();t.font=sample.font;t.fontSharedMaterial=sample.fontSharedMaterial;
        t.fontSize=font;t.enableAutoSizing=false;t.color=new Color32(225,214,183,255);t.alignment=TextAlignmentOptions.Center;t.raycastTarget=false;t.text=value;return t;
    }
    static Button Button(Transform parent,string name,Sprite frame,Vector2 pos,Vector2 size)
    {
        var r=Rect(parent,name,pos,size);var image=r.gameObject.AddComponent<Image>();image.sprite=frame;image.type=Image.Type.Sliced;image.color=new Color32(31,29,24,255);
        return r.gameObject.AddComponent<Button>();
    }
    static void Place(Component component,Vector2 pos,Vector2 size)
    {var r=(RectTransform)component.transform;r.anchorMin=r.anchorMax=r.pivot=Vector2.one*.5f;r.anchoredPosition=pos;r.sizeDelta=size;}
    static Sprite UiSprite(string path)
    {
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);
        if(importer.textureType!=TextureImporterType.Sprite||importer.spriteBorder!=Vector4.one*2)
        {importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.spritePixelsPerUnit=100;importer.spriteBorder=Vector4.one*2;importer.mipmapEnabled=false;importer.alphaIsTransparency=true;importer.SaveAndReimport();}
        return AssetDatabase.LoadAssetAtPath<Sprite>(path)??throw new InvalidOperationException("Missing imported UI sprite: "+path);
    }
    static void PrepareScene(Scene scene)
    {
        var roots=scene.GetRootGameObjects();T Find<T>()where T:Component=>roots.SelectMany(r=>r.GetComponentsInChildren<T>(true)).Single();
        var backdrop=Find<StageBackdropView>();
        var existingColumns=backdrop.background.transform.Find("Foreground Pillars");
        if(existingColumns!=null&&existingColumns.GetComponent<CanvasRenderer>()==null)existingColumns.gameObject.AddComponent<CanvasRenderer>();
        if(backdrop.background.transform.Find("Foreground Pillars")==null)
        {
            var r=Rect(backdrop.background.transform,"Foreground Pillars",Vector2.zero,Vector2.zero);
            r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=r.offsetMax=Vector2.zero;
            var columns=r.gameObject.AddComponent<RoomPillarOcclusion>();columns.source=backdrop.background;
        }
        var shop=Find<ShopView>();var serialized=new SerializedObject(shop);
        var panel=(GameObject)serialized.FindProperty("panel").objectReferenceValue;
        var sample=(TextMeshProUGUI)serialized.FindProperty("goldLabel").objectReferenceValue;
        var oldItems=serialized.FindProperty("items");var first=(ShopItemView)oldItems.GetArrayElementAtIndex(0).objectReferenceValue;
        var frame=UiSprite("Assets/Art/UI/T_UI_Common_Rect_Frame.png");
        var panelPainting=panel.GetComponent<Image>();panelPainting.sprite=UiSprite("Assets/Art/UI/T_UI_Common_Rect_PanelFrame.png");panelPainting.type=Image.Type.Sliced;panelPainting.color=Color.white;
        if(panelPainting is CrispPanelImage crisp){crisp.color=new Color32(12,11,10,255);crisp.borderColor=new Color32(128,105,61,255);crisp.borderThickness=2;}
        var oldGallery=panel.transform.Find("Merchant Gallery");
        foreach(Transform child in panel.transform)child.gameObject.SetActive(false);
        var shopPage=(RectTransform)panel.transform;shopPage.anchorMin=Vector2.zero;shopPage.anchorMax=Vector2.one;shopPage.offsetMin=shopPage.offsetMax=Vector2.zero;
        var root=Rect(panel.transform,"Merchant Gallery",Vector2.zero,new Vector2(1460,800));
        Text(root,"Merchant Title",sample,GameText.Get("ui.shop.gallery.title"),new Vector2(-530,350),new Vector2(300,56),32);
        var gold=Text(root,"Gold",sample,"",new Vector2(555,350),new Vector2(270,56),28);
        var merchant=Rect(root,"Merchant Portrait",new Vector2(-530,12),new Vector2(310,580)).gameObject.AddComponent<Image>();merchant.raycastTarget=false;merchant.preserveAspect=true;
        merchant.sprite=All<ExplorationSettings>().First().For(RoomEncounterType.Shop)?.front;
        Text(root,"Stock rule",sample,GameText.Get("ui.shop.stock.fixed"),new Vector2(120,293),new Vector2(990,36),19);
        var cards=new List<ShopItemView>();
        for(var i=0;i<18;i++)
        {
            var button=Button(root,"Stock "+(i+1),frame,new Vector2(-288+(i%6)*180,205-(i/6)*147),new Vector2(168,134));
            var icon=Rect(button.transform,"Item Icon",new Vector2(0,28),new Vector2(60,60)).gameObject.AddComponent<Image>();icon.preserveAspect=true;icon.raycastTarget=false;
            var title=Text(button.transform,"Item Name",sample,"",new Vector2(0,-17),new Vector2(165,38),19);
            var price=Text(button.transform,"Price",sample,"",new Vector2(0,-48),new Vector2(165,28),21);
            var description=Text(button.transform,"Description",sample,"",Vector2.zero,new Vector2(150,32),18);description.gameObject.SetActive(false);
            var card=button.gameObject.AddComponent<ShopItemView>();card.Configure(button,description,icon,title,price);cards.Add(card);
        }
        var focusedTitle=Text(root,"Selected Name",sample,"",new Vector2(175,-226),new Vector2(1030,38),28);
        var focusedDescription=Text(root,"Selected Effect",sample,"",new Vector2(175,-282),new Vector2(1030,75),22);
        var purchase=Button(root,"Purchase",frame,new Vector2(20,-356),new Vector2(370,52));
        var purchaseLabel=Text(purchase.transform,"Label",sample,"",Vector2.zero,new Vector2(350,48),25);
        var leave=Button(root,"Leave",frame,new Vector2(540,-356),new Vector2(285,52));Text(leave.transform,"Label",sample,GameText.Get("ui.event.leave"),Vector2.zero,new Vector2(275,48),25);
        shop.Configure(panel,cards,leave,gold);shop.compact=true;shop.focusedTitle=focusedTitle;shop.focusedDescription=focusedDescription;shop.purchase=purchase;shop.purchaseLabel=purchaseLabel;
        shop.previousPage.gameObject.SetActive(false);shop.nextPage.gameObject.SetActive(false);EditorUtility.SetDirty(shop);
        var view=Find<RunExpansionView>();view.eventIllustrationAspect=.5f;view.eventMargin=32;view.eventColumnGap=32;
        view.eventBodySize=29;view.eventChoiceTitleSize=28;view.eventChoiceDescriptionSize=23;
        view.tooltip.expandToFit=true;view.tooltip.maximumWidth=1120;EditorUtility.SetDirty(view.tooltip);EditorUtility.SetDirty(view);
        var tooltipState=new SerializedObject(view.tooltip);var tooltipPanel=(GameObject)tooltipState.FindProperty("panel").objectReferenceValue;
        if(tooltipPanel!=null&&tooltipPanel.TryGetComponent<Image>(out var tooltipPainting)){tooltipPainting.sprite=frame;tooltipPainting.type=Image.Type.Sliced;tooltipPainting.color=Color.white;}
        for(var i=0;i<3;i++)
        {if(view.spellButtons[i].transform.Find("Slot Key")!=null)continue;var hint=Text(view.spellButtons[i].transform,"Slot Key",sample,(i+1).ToString(),new Vector2(-63,32),new Vector2(28,24),18);hint.color=new Color32(208,175,100,255);}
        if(oldGallery!=null)Object.DestroyImmediate(oldGallery.gameObject);
    }
    static void Sync(LocalizedData asset){EditorUtility.SetDirty(asset);BehemothTextEditor.SyncAsset(asset);}
    static void PrepareData()
    {
        var table=BehemothTextEditor.Table;
        table.Set("ui.event.preview.choose","다음 후보 중 선택","2026-11-07 event feedback");
        table.Set("ui.event.infamy.fled","내 얼굴을 알아본 순간, 상대가 짐을 움켜쥔다.\n\n대답을 기다리지 않고 어둠 속으로 달아난다. 살해와 약탈의 소문이 먼저 이곳에 도착했다.","2026-11-07 event feedback");
        table.Set("ui.event.infamy.plundered","상대를 죽이고 남은 물건을 모두 챙겼다.\n\n악명이 퍼졌다. 앞으로 사람들은 만남을 피하거나 나를 알아보고 도망칠 수 있다.","2026-11-07 event feedback");
        table.Set("ui.shop.gallery.title","후드 행상의 좌판","2026-11-07 shop");
        table.Set("ui.shop.stock.fixed","물건을 골라 효과를 확인하세요. 구매한 자리는 다시 채워지지 않습니다.","2026-11-07 shop");
        var audit=new StringBuilder();
        foreach(var story in All<RandomEventData>().Where(s=>!s.excludedFromRandomPool))
        {
            story.illustratedPopup=true;
            var options=story.options.Concat(story.pages.SelectMany(p=>p.options)).Distinct().ToArray();
            foreach(var option in options)
            {
                if(option.effects.Any(e=>e.kind==EventEffectKind.Fight))
                {
                    // A hostile choice is explicit data. Training activation is not a surprise attack.
                    if(story.encounterKind==EventEncounterKind.Hostile||story.encounterKind==EventEncounterKind.Person)
                    {option.hostility=EventHostility.Ambush;foreach(var e in option.effects.Where(e=>e.kind==EventEffectKind.Fight))e.openingHit=new HitData{damage=new HitDamage{basis=DamageBasis.Weapon,amount=1},hitFxType=HitFxType.Strong};}
                }
                if(story.encounterKind==EventEncounterKind.Person && option.nextPage<0 && !option.KeepsEncounterAvailable &&
                    (option.title.Contains("빼앗")||option.title.Contains("강제로")||option.title.Contains("낚아")||option.title.Contains("내놓")||option.title.Contains("짓누르")||option.title.Contains("떼어 낸")))
                {
                    option.hostility=EventHostility.Plunder;option.title="죽이고 남은 물건을 모두 챙긴다";
                    option.description="이 사람이 지닌 사건 보상과 추가 골드를 얻습니다. 악명이 퍼져 이후 사람들과 만날 기회가 줄고, 상대가 도망칠 수 있습니다.";
                    option.goldCost=0;option.hpCost=option.maxHpCost=0;option.consumeHealingPotion=false;option.requirements.Clear();option.requiredFlag=option.requiredPerk="";option.requiredRelic=null;
                }
            }
            audit.AppendLine(story.id+" | "+story.displayName+" | "+story.pages.Count+" story stages | "+options.Length+" choices | "+options.Count(o=>o.hostility==EventHostility.Plunder)+" lethal loot routes");
            Sync(story);
        }
        RewriteEventBranches();
        File.WriteAllText(Folder+"EventAudit.txt",audit.ToString());
        File.WriteAllText(BehemothTextEditor.CsvPath,table.ExportCsv(),new UTF8Encoding(true));EditorUtility.SetDirty(table);
    }
    static void RewriteEventBranches()
    {
        foreach(var story in All<RandomEventData>().Where(s=>!s.excludedFromRandomPool))
        {
            if(story.id=="StormBottle"&&story.pages.Count>0)
            {
                var page=story.pages[0];var trade=page.options.Where(o=>o.effects.Any(e=>e.kind==EventEffectKind.Relic||e.kind==EventEffectKind.SpellChoice)).ToList();
                if(trade.Count>1)
                {
                    var nextPage=story.pages.Count;story.pages.Add(new EventPage{narrative="여인이 병과 얇은 교본을 차례로 내려놓는다.\n\n“병은 봉인을 깨는 순간 당신 것이 됩니다. 글을 배우면 다음부터는 직접 담을 수 있겠죠. 무엇을 가져갈 건가요?”",options=trade});
                    page.options.RemoveAll(o=>trade.Contains(o));page.options.Insert(0,new EventOption{title="물건과 가르침을 살펴본다",description="병과 교본의 효과와 대가를 확인합니다.",nextPage=nextPage});
                }
            }
            Sync(story);
        }
        RewriteLongChoices();
        foreach(var story in All<RandomEventData>().Where(s=>s.id=="StormBottle"))
        {
            var group=story.pages[0].options.FirstOrDefault(o=>o.title=="물건과 가르침을 살펴본다");
            if(group!=null&&group.nextPage>=0&&!story.pages[group.nextPage].options.Any(o=>o.nextPage==0))
                story.pages[group.nextPage].options.Add(new EventOption{title="이야기로 돌아간다.",nextPage=0});
            Sync(story);
        }
    }
}
