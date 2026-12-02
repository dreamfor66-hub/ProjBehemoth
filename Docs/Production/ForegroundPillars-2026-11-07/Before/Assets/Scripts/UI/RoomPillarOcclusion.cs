using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UI;

namespace DungeonSlash
{
    /// <summary>The original painting's columns are a separate foreground object, over every door leaf.</summary>
    [ExecuteAlways,RequireComponent(typeof(CanvasRenderer))]
    public sealed class RoomPillarOcclusion : MaskableGraphic
    {
        public Image source;
        private Sprite painting;
        public override Texture mainTexture=>source?.sprite!=null?source.sprite.texture:s_WhiteTexture;
        protected override void Awake(){base.Awake();raycastTarget=false;}
        private void LateUpdate()
        {
            if(source==null)return;
            if(painting!=source.sprite||color!=source.color){painting=source.sprite;color=source.color;SetAllDirty();}
            transform.SetAsLastSibling();
        }
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();if(source?.sprite==null)return;
            var uv=DataUtility.GetOuterUV(source.sprite);var r=GetPixelAdjustedRect();
            // These strips follow the installed shared room projection. They sample the exact
            // background pixels; there is no re-painted seam, darkening, or per-door trim.
            void Quad(float x0,float y0,float x1,float y1,float x2,float y2,float x3,float y3)
            {
                var points=new[]{new Vector2(x0,y0),new Vector2(x1,y1),new Vector2(x2,y2),new Vector2(x3,y3)};var start=vh.currentVertCount;
                foreach(var p in points)vh.AddVert(r.min+Vector2.Scale(r.size,p),color,new Vector2(Mathf.Lerp(uv.x,uv.z,p.x),Mathf.Lerp(uv.y,uv.w,p.y)));
                vh.AddTriangle(start,start+1,start+2);vh.AddTriangle(start,start+2,start+3);
            }
            Quad(.823f,.255f,.962f,.255f,.948f,.49f,.839f,.49f);
            Quad(.839f,.49f,.948f,.49f,.944f,1,.847f,1);
            Quad(.038f,.255f,.177f,.255f,.161f,.49f,.052f,.49f);
            Quad(.052f,.49f,.161f,.49f,.153f,1,.056f,1);
        }
    }
}
