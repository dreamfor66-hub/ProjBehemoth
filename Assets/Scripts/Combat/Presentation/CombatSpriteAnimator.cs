using UnityEngine;
using UnityEngine.UI;

namespace DungeonSlash
{
    [RequireComponent(typeof(Image))]
    public sealed class CombatSpriteAnimator : BaseMeshEffect
    {
        public ArcadePresentation presentation;
        public CombatSpriteAnimation library;
        public CombatVisualState State {get;private set;}
        public SwordSwingDirection SwingDirection {get;private set;}
        private Image target;
        public bool Available=>presentation!=null&&presentation.arcade&&library!=null;
        protected override void Awake(){base.Awake();target=GetComponent<Image>();}
        public void Play(CombatSpriteAnimation source,CombatVisualState state,bool restart=false,SwordSwingDirection direction=SwordSwingDirection.RightToLeft)
        {
            library=source;
            if(!Available)return;
            State=state;
            SwingDirection=direction;
            target=target!=null?target:GetComponent<Image>();
            // Unity's destroyed/missing asset wrappers can be CLR-non-null. Use Unity's
            // null comparison rather than ?? so an unassigned pose never draws a white quad.
            var sprite=library.For(state,direction);
            if(sprite==null)sprite=library.idle;
            target.overrideSprite=null;
            target.sprite=sprite;
            target.enabled=sprite!=null;
            target.SetVerticesDirty();
        }
        public Vector2 FramePoint(Vector2 point, bool inverse = false)
        {
            FrameTransform(out var center, out var scale, out var offset);
            return inverse ? (Vector2)center + (point - (Vector2)center - (Vector2)offset) / Mathf.Max(.0001f, scale)
                : (Vector2)center + (point - (Vector2)center) * scale + (Vector2)offset;
        }
        private void FrameTransform(out Vector3 center, out float scale, out Vector3 offset)
        {
            var rect=((RectTransform)transform).rect;
            center=rect.center; scale=Available?library.canvasScale:1; offset=Vector3.zero;
            if(!Available)return;
            var padding=library.canvasPaddingPixels;
            target=target!=null?target:GetComponent<Image>();
            if(target.sprite!=null && padding!=Vector4.zero)
            {
                var expanded=target.sprite.rect.size;
                var original=expanded-new Vector2(padding.x+padding.z,padding.y+padding.w);
                if(original.x>0 && original.y>0 && rect.width>0 && rect.height>0 && target.preserveAspect)
                {
                    var oldPixelScale=Mathf.Min(rect.width/original.x,rect.height/original.y);
                    var newPixelScale=Mathf.Min(rect.width/expanded.x,rect.height/expanded.y);
                    scale*=oldPixelScale/newPixelScale;
                    offset=new Vector3(padding.z-padding.x,padding.w-padding.y,0)*(.5f*oldPixelScale*library.canvasScale);
                }
            }
        }
        public override void ModifyMesh(VertexHelper vertices)
        {
            if(!IsActive()||!Available)return;
            // The same constant framing transform drives drawing and actor selection.
            FrameTransform(out var center, out var scale, out var offset);
            if(Mathf.Approximately(scale,1f)&&offset==Vector3.zero)return;
            var vertex=new UIVertex();
            for(var i=0;i<vertices.currentVertCount;i++)
            {vertices.PopulateUIVertex(ref vertex,i);vertex.position=center+(vertex.position-center)*scale+offset;vertices.SetUIVertex(vertex,i);}
        }
    }
}
