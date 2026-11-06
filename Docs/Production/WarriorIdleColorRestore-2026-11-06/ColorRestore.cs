using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

// Pointwise RGB grading only. No sampling, drawing, resizing or alpha edits.
public static class WarriorIdleColorRestore
{
    static double Smooth(double a, double b, double v)
    {
        double t=Math.Max(0,Math.Min(1,(v-a)/(b-a)));
        return t*t*(3-2*t);
    }
    static byte Channel(byte value,double gain,double strength)
    { return (byte)Math.Max(0,Math.Min(255,Math.Round(value*(1+(gain-1)*strength)))); }

    // gains: steel RGB, ivory RGB, blue RGB, leather RGB. All derived from
    // the reference/current material median RGB values in the analysis record.
    public static long[] Apply(string source,string destination,double[] gains)
    {
        using(var image=new Bitmap(source))
        {
            var rect=new Rectangle(0,0,image.Width,image.Height);
            var data=image.LockBits(rect,ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);
            if(data.Stride!=image.Width*4) throw new InvalidOperationException("Unexpected PNG stride");
            var bytes=new byte[data.Stride*data.Height];
            Marshal.Copy(data.Scan0,bytes,0,bytes.Length);
            image.UnlockBits(data);
            long changed=0,protectedInk=0;
            for(int i=0;i<bytes.Length;i+=4)
            {
                byte b=bytes[i],g=bytes[i+1],r=bytes[i+2],a=bytes[i+3];
                int max=Math.Max(r,Math.Max(g,b)),min=Math.Min(r,Math.Min(g,b));
                if(a==0 || max<=48) { if(a>0)protectedInk++; continue; }
                double saturation=(max-min)/(double)max;
                double leather=0,ivory=0;
                if(r>=g && g>=b)
                {
                    leather=Smooth(.28,.40,saturation);
                    ivory=Smooth(.06,.14,saturation)*(1-leather);
                }
                double blue=Smooth(3,14,b-r)*Smooth(0,6,b-g);
                double steel=1-ivory-leather;
                double strength=Smooth(48,80,max);
                // Preserve the existing small steel specular accents. Broad
                // ivory cloth planes still receive the full reference grade.
                double highlight=Smooth(210,238,max)*steel*(1-blue);
                double gainR=(gains[0]*steel+gains[3]*ivory+gains[9]*leather)*(1-blue)+gains[6]*blue;
                double gainG=(gains[1]*steel+gains[4]*ivory+gains[10]*leather)*(1-blue)+gains[7]*blue;
                double gainB=(gains[2]*steel+gains[5]*ivory+gains[11]*leather)*(1-blue)+gains[8]*blue;
                strength*=1-highlight;
                bytes[i]=Channel(b,gainB,strength);
                bytes[i+1]=Channel(g,gainG,strength);
                bytes[i+2]=Channel(r,gainR,strength);
                if(bytes[i]!=b || bytes[i+1]!=g || bytes[i+2]!=r)changed++;
                // bytes[i+3] is deliberately never assigned.
            }
            using(var output=new Bitmap(image.Width,image.Height,PixelFormat.Format32bppArgb))
            {
                var target=output.LockBits(rect,ImageLockMode.WriteOnly,PixelFormat.Format32bppArgb);
                Marshal.Copy(bytes,0,target.Scan0,bytes.Length);
                output.UnlockBits(target);
                output.Save(destination,ImageFormat.Png);
            }
            return new long[]{changed,protectedInk,image.Width,image.Height};
        }
    }

    public static void Comparison(string reference,string before,string after,string destination)
    {
        string[] paths={reference,before,after};
        string[] labels={"Original material-color reference","Before color correction","After RGB correction / same pixels"};
        using(var board=new Bitmap(1440,520,PixelFormat.Format24bppRgb))
        using(var graphics=Graphics.FromImage(board))
        using(var font=new Font(FontFamily.GenericSansSerif,11))
        {
            graphics.Clear(Color.FromArgb(30,29,28));
            graphics.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            for(int i=0;i<paths.Length;i++)
            using(var image=new Bitmap(paths[i]))
            {
                double scale=Math.Min(440.0/image.Width,450.0/image.Height);
                int width=(int)Math.Round(image.Width*scale),height=(int)Math.Round(image.Height*scale);
                graphics.DrawString(labels[i],font,Brushes.Bisque,480*i+15,15);
                graphics.DrawImage(image,new Rectangle(480*i+(480-width)/2,55,width,height));
            }
            board.Save(destination,ImageFormat.Png);
        }
    }
}
