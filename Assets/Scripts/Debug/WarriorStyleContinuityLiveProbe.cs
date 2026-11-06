#if UNITY_EDITOR
using System.Collections;
using System.IO;
using System.Reflection;
using DungeonSlash;
using UnityEngine;
using UnityEngine.UI;

// Scoped presentation check through production input; never saves runtime objects.
public sealed class WarriorStyleContinuityLiveProbe : MonoBehaviour
{
    string folder;
    CombatController combat;
    CombatInputController input;
    CombatSceneView scene;
    PlayerView player;
    Image body;
    CombatSpriteAnimator pose;
    bool background;
    PlayerCombatData selected;
    int failures;
    Vector2 originalSize;
    Vector3 originalScale;

    void Awake(){background=Application.runInBackground;Application.runInBackground=true;selected=RunSession.SelectedCharacter;}
    void OnDestroy(){Application.runInBackground=background;RunSession.SelectedCharacter=selected;if(input!=null){input.CancelAll();input.GuardModifierForVerification=null;}}
    void Contact(string name,params object[] values)=>typeof(CombatInputController).GetMethod(name,BindingFlags.Instance|BindingFlags.NonPublic).Invoke(input,values);
    Vector2 ScreenAt(Vector2 point)=>RectTransformUtility.WorldToScreenPoint(scene.UiCamera,scene.LogicalArea.TransformPoint(point));
    bool OverButton(Vector2 p)=>(bool)typeof(CombatInputController).GetMethod("OverButton",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(input,new object[]{p});
    void Check(bool ok,string label){File.AppendAllText(folder+"Runtime.txt",(ok?"PASS ":"FAIL ")+label+"\n");if(!ok)failures++;}
    public void Run(string output){folder=output;StartCoroutine(Review());}
    IEnumerator Capture(string label)
    {
        yield return new WaitForEndOfFrame();
        var frame=FindFirstObjectByType<ArcadeRasterCamera>().Frame;
        var previous=RenderTexture.active;
        RenderTexture.active=frame;
        var shot=new Texture2D(frame.width,frame.height,TextureFormat.RGB24,false);
        shot.ReadPixels(new Rect(0,0,frame.width,frame.height),0,0);shot.Apply();
        File.WriteAllBytes(folder+label+".png",shot.EncodeToPNG());Destroy(shot);RenderTexture.active=previous;
        var rect=body.GetPixelAdjustedRect();
        var pixelsToLocal=Mathf.Min(rect.width/body.sprite.rect.width,rect.height/body.sprite.rect.height);
        var p0=RectTransformUtility.WorldToScreenPoint(scene.UiCamera,body.rectTransform.TransformPoint(pose.FramePoint(Vector2.zero)));
        var p1=RectTransformUtility.WorldToScreenPoint(scene.UiCamera,body.rectTransform.TransformPoint(pose.FramePoint(Vector2.right*pixelsToLocal)));
        File.AppendAllText(folder+"Rendering.txt",$"{label}: frame={Time.frameCount}; state={pose.State}; direction={pose.SwingDirection}; source={UnityEditor.AssetDatabase.GetAssetPath(body.sprite)}; imageSize={body.rectTransform.sizeDelta}; localScale={body.rectTransform.localScale}; color={body.color}; framingReady={player.IsCombatFramingReady}; framingZoom={player.CameraFramingZoom:F4}; renderedPixelsPerSourcePixel={Vector2.Distance(p0,p1):F6}\n");
        Check(body.rectTransform.sizeDelta==originalSize&&body.rectTransform.localScale==originalScale,"same production image dimensions/scale: "+label);
    }
    Vector2 Bottom()
    {
        foreach(var distance in new[]{180f,140f,100f})
        {var point=ScreenAt(scene.MonsterPosition+Vector2.down*distance);if(!OverButton(point))return point;}
        return ScreenAt(scene.MonsterPosition+Vector2.down*100);
    }
    IEnumerator Stroke(int id,SwordSwingDirection direction)
    {
        combat.Player.ResetAttackCooldown();
        var axis=direction==SwordSwingDirection.LeftToRight?Vector2.right:direction==SwordSwingDirection.RightToLeft?Vector2.left:direction==SwordSwingDirection.TopToBottom?Vector2.down:Vector2.up;
        var start=direction==SwordSwingDirection.BottomToTop?Bottom():ScreenAt(scene.MonsterPosition-axis*300);
        var end=direction==SwordSwingDirection.TopToBottom?Bottom():ScreenAt(scene.MonsterPosition+axis*300);
        Check(!OverButton(start),"production battle contact: "+direction);
        Contact("Begin",id,start);yield return null;yield return null;
        Check(pose.State==CombatVisualState.Ready&&body.sprite==pose.library.For(CombatVisualState.Ready,direction),"authored Ready: "+direction);
        yield return Capture("Ready-"+direction);
        Contact("Move",id,start);yield return null;
        for(int step=1;step<=5;step++){Contact("Move",id,Vector2.Lerp(start,end,step/5f));yield return null;}
        Contact("End",id,end,false);yield return null;
        Check(pose.State==CombatVisualState.Attack&&body.sprite==pose.library.For(CombatVisualState.Attack,direction),"authored Attack: "+direction);
        yield return Capture("Attack-"+direction);
        yield return new WaitForSeconds(pose.library.attackPoseSeconds+.08f);
        Check(pose.State==CombatVisualState.Idle&&body.sprite==pose.library.idle,"returns to Idle: "+direction);
        yield return Capture("Idle-After-"+direction);
    }
    IEnumerator Review()
    {
        Directory.CreateDirectory(folder);
        File.WriteAllText(folder+"Runtime.txt","Existing Unity Editor. Production framing, no actor translation/scale compensation or sprite replacement during capture. Idle + Guard + four Ready/Attack directions; no balance suite.\n");
        File.WriteAllText(folder+"Rendering.txt","Actual gameplay raster camera frames. TMP overlay excluded; images are not generated mockups.\n");
        yield return null;yield return null;
        new GameObject("Warrior continuity practice clone").AddComponent<OctoberReviewLiveProbe>().Setup(CharacterKind.Warrior,false);
        combat=FindFirstObjectByType<CombatController>();input=FindFirstObjectByType<CombatInputController>();scene=FindFirstObjectByType<CombatSceneView>();player=FindFirstObjectByType<PlayerView>();body=player.Painting;pose=body.GetComponent<CombatSpriteAnimator>();
        input.CancelAll();input.GuardModifierForVerification=false;
        var until=Time.realtimeSinceStartup+5;
        while(!player.IsCombatFramingReady&&Time.realtimeSinceStartup<until)yield return null;
        yield return null;yield return null;
        Check(player.IsCombatFramingReady,"production combat framing fully settled before comparisons");
        originalSize=body.rectTransform.sizeDelta;originalScale=body.rectTransform.localScale;
        yield return Capture("Idle");
        input.GuardModifierForVerification=true;
        var guard=ScreenAt(scene.MonsterPosition+Vector2.left*350);
        Contact("Begin",18100,guard);yield return null;yield return null;
        Check(pose.State==CombatVisualState.Guard,"production Guard");yield return Capture("Guard");
        Contact("End",18100,guard,false);input.GuardModifierForVerification=false;yield return null;yield return null;
        yield return Capture("Idle-AfterGuard");
        yield return Stroke(18101,SwordSwingDirection.RightToLeft);
        yield return Stroke(18102,SwordSwingDirection.LeftToRight);
        yield return Stroke(18103,SwordSwingDirection.TopToBottom);
        yield return Stroke(18104,SwordSwingDirection.BottomToTop);
        File.AppendAllText(folder+"Runtime.txt","COMPLETE failures="+failures+". Functional assignment/frame checks only; art continuity requires visual comparison of the saved Play frames.\n");
        UnityEditor.EditorApplication.isPlaying=false;
    }
}
#endif
