using UnityEngine;
using UnityEngine.UI;

namespace DungeonSlash
{
    // The opening is a void behind the frame, including partially transparent art.
    // Its boundary follows the image-derived contour; no extra authored geometry.
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class RoomApertureShadow : MaskableGraphic
    {
        private FloorArtwork.OpeningContour opening;
        public void Show(FloorArtwork.OpeningContour value, bool visible)
        {
            if(opening!=value){opening=value;SetVerticesDirty();}
            enabled=visible&&opening?.left?.Length>1;
            raycastTarget=false;color=Color.black;
        }
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();if(opening?.left==null||opening.right==null)return;
            var rect=rectTransform.rect;var count=Mathf.Min(opening.left.Length,opening.right.Length);
            Vector3 Point(Vector2 p)=>new(rect.xMin+p.x*rect.width,rect.yMin+p.y*rect.height);
            for(var i=0;i<count;i++)
            {
                mesh.AddVert(Point(opening.left[i]),Color.black,Vector2.zero);
                mesh.AddVert(Point(opening.right[i]),Color.black,Vector2.zero);
                if(i==0)continue;var n=i*2;
                mesh.AddTriangle(n-2,n-1,n+1);mesh.AddTriangle(n-2,n+1,n);
            }
        }
    }
}
