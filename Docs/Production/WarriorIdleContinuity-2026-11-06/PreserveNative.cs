using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

// Import-time preservation after the built-in painting edit. Original native
// helmet pixels are copied without scaling; no articulated pose transforms.
public static class PreserveWarriorNative
{
    public static void Prepare(string candidate,string previous,string original,string world,string preview,string review)
    {
        using(var source=new Bitmap(candidate))
        using(var prior=new Bitmap(previous))
        using(var old=new Bitmap(original))
        using(var paint=new Bitmap(2896,2704,PixelFormat.Format32bppArgb))
        {
            using(var g=Graphics.FromImage(paint))
            {
                g.CompositingMode=CompositingMode.SourceCopy;
                g.InterpolationMode=InterpolationMode.HighQualityBicubic;
                g.DrawImage(source,new Rectangle(706,881,1223,1177));
            }
            // Preserve the accepted arm/shield/sword silhouette. Use the old
            // edge where the edit did not cover it, never invent stretched RGB.
            for(int y=0;y<2704;y++)for(int x=0;x<2896;x++)
            {
                var p=prior.GetPixel(x,y);var q=paint.GetPixel(x,y);
                if(q.A<128&&p.A>0)q=p;
                paint.SetPixel(x,y,Color.FromArgb(p.A,q.R,q.G,q.B));
            }
            // Head/neck restoration is deliberately native-size pixel copy.
            // The lower seam ends in the scarf, with a short material-only blend.
            for(int y=840;y<1230;y++)for(int x=1160;x<1550;x++)
            {
                var o=old.GetPixel(x,y-40);var q=paint.GetPixel(x,y);
                double t=y<1180?1.0:Math.Max(0,(1230-y)/50.0);
                if(y>=1165)t*=Math.Min(1,Math.Min((x-1160)/35.0,(1550-x)/35.0));
                if(y<1165)paint.SetPixel(x,y,o);
                else if(o.A>200&&q.A>200)
                    paint.SetPixel(x,y,Color.FromArgb(q.A,(int)Math.Round(o.R*t+q.R*(1-t)),(int)Math.Round(o.G*t+q.G*(1-t)),(int)Math.Round(o.B*t+q.B*(1-t))));
            }
            paint.Save(world,ImageFormat.Png);
            using(var crop=paint.Clone(new Rectangle(790,860,1190,1220),PixelFormat.Format32bppArgb))crop.Save(review,ImageFormat.Png);
            using(var small=new Bitmap(518,432,PixelFormat.Format32bppArgb))
            using(var g=Graphics.FromImage(small))
            {
                g.InterpolationMode=InterpolationMode.HighQualityBicubic;
                double s=0.26211072664359863;
                g.DrawImage(paint,new RectangleF((float)(235-1355*s),(float)(119-895*s),(float)(2896*s),(float)(2704*s)));
                small.Save(preview,ImageFormat.Png);
            }
        }
    }
}
