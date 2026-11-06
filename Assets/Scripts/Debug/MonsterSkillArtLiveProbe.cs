#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using DungeonSlash;
using UnityEngine;

public sealed class MonsterSkillArtLiveProbe : MonoBehaviour
{
    public const string Folder="Docs/Production/MonsterSkills-2026-11-05/";
    [Serializable] sealed class Row { public string species,monster; }
    [Serializable] sealed class Plan { public Row[] items; }
    string outputFolder=Folder;bool includeFx=true;
    bool background; PlayerCombatData previous;
    int failures;
    void Awake(){background=Application.runInBackground;previous=RunSession.SelectedCharacter;Application.runInBackground=true;}
    void OnDestroy(){Application.runInBackground=background;RunSession.SelectedCharacter=previous;}
    public void Run(string selection,string directory=null,bool verifyFx=true){outputFolder=directory??Folder;includeFx=verifyFx;StartCoroutine(Safe(selection));}
    void Check(bool ok,string label){if(!ok)failures++;File.AppendAllText(outputFolder+"Live.txt",(ok?"PASS ":"FAIL ")+label+"\n");}
    IEnumerator Capture(string name)
    {
        // Attackless supports are forced into Ready only to review their saved
        // painting. They do not announce a real skill in this review fixture.
        foreach(var view in FindObjectsByType<MonsterView>(FindObjectsSortMode.None))
        {
            var label=(TMPro.TextMeshProUGUI)typeof(MonsterView).GetField("attackNameLabel",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(view);
            if(label!=null&&label.enabled&&string.IsNullOrWhiteSpace(label.text))
                foreach(var field in new[]{"attackNameLabel","chargeTimeLabel","attackNameBackdrop","chargeTimeBackdrop"})
                    if(typeof(MonsterView).GetField(field,BindingFlags.Instance|BindingFlags.NonPublic).GetValue(view) is UnityEngine.UI.Graphic graphic)graphic.enabled=false;
        }
        Canvas.ForceUpdateCanvases();yield return new WaitForEndOfFrame();
        var shot=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(outputFolder+"Screens/"+name+".png",shot.EncodeToPNG());Destroy(shot);
    }
    IEnumerator Safe(string selection)
    {
        Directory.CreateDirectory(outputFolder+"Screens");File.WriteAllText(outputFolder+"Live.txt","Existing Unity Editor. Scoped artwork state/FX matrix. Runtime clones, no DPS/balance suite.\n");
        var stack=new System.Collections.Generic.Stack<IEnumerator>();stack.Push(Matrix(selection));
        while(stack.Count>0)
        {
            object yielded;
            try{if(!stack.Peek().MoveNext()){stack.Pop();continue;}yielded=stack.Peek().Current;if(yielded is IEnumerator nested){stack.Push(nested);continue;}}
            catch(Exception error){failures++;File.AppendAllText(outputFolder+"Live.txt","EXCEPTION "+error+"\n");break;}
            yield return yielded;
        }
        File.AppendAllText(outputFolder+"Live.txt","COMPLETE failures="+failures+"\n");
        File.WriteAllText(outputFolder+"LiveComplete.txt",failures.ToString());
        UnityEditor.EditorApplication.isPlaying=false;
    }
    IEnumerator Matrix(string selection)
    {
        yield return null;yield return null;
        var practice=new GameObject("Artwork runtime practice clones").AddComponent<OctoberReviewLiveProbe>();
        practice.Setup(CharacterKind.Warrior,false);
        yield return null;yield return null;
        foreach(var flow in FindObjectsByType<GameFlowController>(FindObjectsSortMode.None))flow.enabled=false;
        FindFirstObjectByType<RunExpansionView>().HideModal();
        var plan=JsonUtility.FromJson<Plan>(File.ReadAllText(outputFolder+"Install.json"));
        foreach(var row in plan.items.Where(r=>selection=="all"||selection.Split(',').Contains(r.species)))
        {
            practice.Setup(CharacterKind.Warrior,false,row.monster);
            var combat=FindFirstObjectByType<CombatController>();combat.InputPaused=true;combat.enabled=false;
            combat.Enemies[0].Data.diesWithLeader=false;
            FindFirstObjectByType<CombatInputController>().enabled=false;
            yield return null;yield return null;
            foreach(var flow in FindObjectsByType<GameFlowController>(FindObjectsSortMode.None))flow.enabled=false;
            // Compose each act's actors on its actual saved floor painting.
            // This changes only the live review fixture, never authored data.
            var backdrop=FindFirstObjectByType<StageBackdropView>();
            var act=row.monster.Contains("_B3_")?3:row.monster.Contains("_B2_")?2:1;
            if(backdrop!=null&&backdrop.artwork!=null&&backdrop.artwork.Length>=act)
            {
                backdrop.enabled=false;var floor=backdrop.artwork[act-1];
                backdrop.background.sprite=row.monster.Contains("_Boss_")&&floor.bossInterior!=null?floor.bossInterior:floor.walls;
                backdrop.background.color=Color.white;
                foreach(var door in backdrop.doorLayers??Array.Empty<UnityEngine.UI.Image>())if(door!=null)door.enabled=false;
                foreach(var shadow in backdrop.apertureShadows??Array.Empty<RoomApertureShadow>())if(shadow!=null)shadow.Show(null,false);
            }
            ClearExplorationPainting();
            var runtime=combat.Enemies[0];var data=runtime.Data;var library=data.combatAnimation;
            var view=FindObjectsByType<MonsterView>(FindObjectsSortMode.None).First(v=>v.Painting!=null&&v.Painting.sprite==library.idle);
            var scale=view.Root.localScale;
            Check(new[]{library.idle,library.ready,library.attack,library.stunned,library.dead}.All(s=>s!=null)&&new[]{library.idle,library.ready,library.attack,library.stunned,library.dead}.Distinct().Count()==5,row.species+" five distinct authored poses");
            view.Bind(runtime);Check(view.Painting.sprite==library.idle,row.species+" Idle");yield return Capture(row.species+"-Idle");
            runtime.BeginNormalAttack();view.Bind(runtime);Check(view.Painting.sprite==library.ready,row.species+" Ready");yield return Capture(row.species+"-Ready");
            // Review the new painting against the REAL authored circles and
            // production weak-point views. Debug rings exist only in this probe.
            var sceneView=FindFirstObjectByType<CombatSceneView>();
            var center=(Vector2)sceneView.LogicalArea.InverseTransformPoint(view.Root.position);
            var outline=new GameObject("Review only body circles",typeof(RectTransform),typeof(CanvasRenderer)).AddComponent<MonsterArtBodyOutline>();
            outline.rectTransform.SetParent(sceneView.LogicalArea,false);
            outline.rectTransform.anchorMin=outline.rectTransform.anchorMax=Vector2.one*.5f;
            outline.raycastTarget=false;outline.color=new Color(.2f,.85f,1,.8f);
            outline.shapes=data.BodyShapes(center,runtime.VisualScale).ToArray();outline.SetAllDirty();
            foreach(var attack in data.GetAttacks(MonsterAttackType.Charge))
                if(!string.IsNullOrEmpty(attack.requiredSupportId))runtime.LivingSupports.Add(attack.requiredSupportId);
            var chargeCount=data.GetAttacks(MonsterAttackType.Charge).Count();
            for(var charge=0;charge<chargeCount;charge++)
            {
                runtime.StartCharge(center);view.Bind(runtime);
                typeof(CombatController).GetMethod("SyncWeakPointViews",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(combat,null);
                Check(runtime.State==MonsterState.Charging&&runtime.WeakPoints.Count==runtime.CurrentChargeAttack.chargeWeakPoints.Count,row.species+" authored Charge weak points "+charge);
                yield return Capture(row.species+"-WeakPoints-"+charge);
                runtime.EndCharge();
            }
            if(chargeCount==0)yield return Capture(row.species+"-BodyCircles");
            Destroy(outline.gameObject);
            typeof(CombatController).GetMethod("SyncWeakPointViews",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(combat,null);
            view.PlayAttack(60);view.Bind(runtime);Check(view.Painting.sprite==library.attack,row.species+" Attack");yield return Capture(row.species+"-Attack");
            runtime.EnterStun();view.Bind(runtime);Check(view.Painting.sprite==library.stunned,row.species+" Stunned interrupts attack");yield return Capture(row.species+"-Stunned");
            runtime.TakeDamage(float.MaxValue);view.Bind(runtime);Check(view.Painting.sprite==library.dead,row.species+" Dead");yield return Capture(row.species+"-Dead");
            Check(view.Root.localScale==scale&&view.Painting.rectTransform.localRotation==Quaternion.identity&&view.Painting.rectTransform.localScale==Vector3.one,row.species+" fixed species scale, no procedural pose movement");
            combat.enabled=true;FindFirstObjectByType<CombatInputController>().enabled=true;
        }
        if(selection.Split(',').Contains("caption-group"))yield return CaptionGroup(practice);
        if(!includeFx)yield break;
        // Full authored impact on first frame, with an opacity-only lifetime.
        var owner=FindFirstObjectByType<CombatController>();var scene=FindFirstObjectByType<CombatSceneView>();
        owner.InputPaused=false;owner.enabled=false;
        var table=HitFxTable.Instance;
        var authored=UnityEditor.AssetDatabase.LoadAssetAtPath<HitFxTable>("Assets/Data/Combat/Resources/HitFxTable.asset");
        Check(table==authored,"production Resources HitFxTable resolves saved authored table");
        Check(table!=null&&table.entries.Count(e=>e.impactPainting!=null)==7,"seven authored skill impact paintings are loaded");
        foreach(var entry in table.entries.Where(e=>e.impactPainting!=null))
        {
            var effect=SkillImpactPainting.Play(scene.LogicalArea,entry.impactPainting,new Vector2(0,80),entry.paintingSize,1,owner);
            var image=effect.GetComponent<UnityEngine.UI.Image>();var rect=image.rectTransform;var size=rect.sizeDelta;var position=rect.anchoredPosition;
            Check(image.color.a==1&&!image.raycastTarget,"FX "+entry.type+" full first frame; input transparent");yield return Capture("FX-"+entry.type);
            owner.InputPaused=true;var alpha=image.color.a;yield return new WaitForSecondsRealtime(.15f);
            Check(Mathf.Approximately(alpha,image.color.a),"FX "+entry.type+" pauses opacity lifetime");owner.InputPaused=false;
            yield return new WaitForSecondsRealtime(.2f);
            Check(rect.sizeDelta==size&&rect.anchoredPosition==position&&rect.localScale==Vector3.one&&rect.localRotation==Quaternion.identity,"FX "+entry.type+" fixed composition while fading");
            Destroy(effect.gameObject);yield return null;
        }
    }

    IEnumerator CaptionGroup(OctoberReviewLiveProbe practice)
    {
        practice.Setup(CharacterKind.Warrior,false);yield return null;yield return null;
        ClearExplorationPainting();
        var combat=FindFirstObjectByType<CombatController>();var scene=FindFirstObjectByType<CombatSceneView>();
        var run=FindFirstObjectByType<RunController>();
        var names=new[]{"해골전사","고블린사냥꾼","흡혈박쥐"};
        var copies=names.Select(name=>
        {
            var source=UnityEditor.AssetDatabase.LoadAssetAtPath<MonsterData>("Assets/Data/Combat/Monsters/Data_Monster_B1_Normal_"+name+".asset");
            var copy=Instantiate(source);copy.normalAttackInterval=copy.chargeInterval=999;
            copy.attacks=source.attacks.Select(attack=>{var clone=Instantiate(attack);clone.chargeTimeLimit=6;return clone;}).ToList();
            return copy;
        }).ToArray();
        combat.PrepareEncounter(run.State,copies,1);combat.BeginPreparedCombat();
        combat.InputPaused=true;combat.enabled=false;FindFirstObjectByType<CombatInputController>().enabled=false;
        foreach(var flow in FindObjectsByType<GameFlowController>(FindObjectsSortMode.None))flow.enabled=false;
        yield return null;yield return null;
        var views=FindObjectsByType<MonsterView>(FindObjectsSortMode.None).Where(v=>v.gameObject.activeInHierarchy&&v.Painting!=null&&v.Painting.enabled).ToArray();
        Check(combat.Enemies.Count==3,"caption group has three runtime actors");
        foreach(var enemy in combat.Enemies)
        {
            var view=views.First(v=>v.Painting.sprite==enemy.Data.combatAnimation.idle);
            enemy.StartCharge(scene.LogicalArea.InverseTransformPoint(view.Root.position));view.Bind(enemy);
        }
        yield return null;yield return Capture("Caption-ThreeCharges");
        var boxes=new System.Collections.Generic.List<Rect>();
        foreach(var view in views)
        {
            var label=(TMPro.TextMeshProUGUI)typeof(MonsterView).GetField("attackNameLabel",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(view);
            var time=(TMPro.TextMeshProUGUI)typeof(MonsterView).GetField("chargeTimeLabel",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(view);
            Canvas.ForceUpdateCanvases();label.ForceMeshUpdate();time.ForceMeshUpdate();
            Check(label.enabled&&time.enabled&&!label.isTextOverflowing&&!time.isTextOverflowing,"caption group readable action and timer "+view.Painting.sprite.name);
            var corners=new Vector3[4];label.rectTransform.GetWorldCorners(corners);
            var a=(Vector2)scene.LogicalArea.InverseTransformPoint(corners[0]);var b=(Vector2)scene.LogicalArea.InverseTransformPoint(corners[2]);
            boxes.Add(Rect.MinMaxRect(a.x,a.y,b.x,b.y));
        }
        Check(boxes.SelectMany((a,i)=>boxes.Skip(i+1).Select(b=>a.Overlaps(b))).All(overlap=>!overlap),"simultaneous action captions occupy separate rows");
    }

    static void ClearExplorationPainting()
    {
        // Setup starts a temporary random exploration run before replacing its
        // encounter. Its wall marks/key props belong to that unrelated room,
        // not the chosen act's saved review backdrop.
        FindFirstObjectByType<ExplorationView>()?.SetVisible(false);
        foreach(var mark in FindObjectsByType<RoomWallMarkPainting>(FindObjectsSortMode.None))mark.enabled=false;
    }
}
sealed class MonsterArtBodyOutline : UnityEngine.UI.MaskableGraphic
{
    public CircleHitShape[] shapes=Array.Empty<CircleHitShape>();
    protected override void OnPopulateMesh(UnityEngine.UI.VertexHelper mesh)
    {
        mesh.Clear();
        foreach(var shape in shapes)
            for(var n=0;n<64;n++)
            {
                var a=Mathf.PI*2*n/64;var b=Mathf.PI*2*(n+1)/64;var i=mesh.currentVertCount;
                var inner=Mathf.Max(0,shape.Radius-1.4f);var outer=shape.Radius+1.4f;
                mesh.AddVert(shape.Center+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*inner,color,Vector2.zero);
                mesh.AddVert(shape.Center+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*outer,color,Vector2.zero);
                mesh.AddVert(shape.Center+new Vector2(Mathf.Cos(b),Mathf.Sin(b))*outer,color,Vector2.zero);
                mesh.AddVert(shape.Center+new Vector2(Mathf.Cos(b),Mathf.Sin(b))*inner,color,Vector2.zero);
                mesh.AddTriangle(i,i+1,i+2);mesh.AddTriangle(i,i+2,i+3);
            }
    }
}
#endif
