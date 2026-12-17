using System;
using System.Drawing;
namespace Clay {
 internal static class Timber {
 static int Pin(double a){return Math.Max(0,Math.Min(255,(int)a));}
 public static Bitmap Make(int w,int h){
 var rng=new Random(401);var b=new Bitmap(w,h);
 for(int y=0;y<h;y++){
 double pitch=rng.NextDouble()*4;
 for(int x=0;x<w;x++){
 double a=x*.044,grain=y+.43*Math.Sin(a*.8+y*.04)+2*Math.Sin(a*.27+y*.022)+.6*Math.Sin(.08*x+.13*y);
 double d=Math.Sqrt(Math.Pow(.29*(x-403),2)+Math.Pow(y-24,2));
 grain+=Math.Exp(-d*.061)*8*Math.Sin(d*.27);
 double k=6*Math.Cos(grain*.29)+3*Math.Sin(grain*1.86)+pitch+4*Math.Sin(.15*grain+Math.Sin(x*.016))+
 (rng.NextDouble()-.5)*18-18*Math.Pow(Math.Abs(Math.Sin(grain*.85+a*.5)),18);
 b.SetPixel(x,y,Color.FromArgb(Pin(90+1.18*k),Pin(55+k*.86),Pin(33+k*.53)));
 }}return b;
 }
 }
}
