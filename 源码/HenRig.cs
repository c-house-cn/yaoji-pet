using System;
using System.IO;
using System.Drawing;
using System.Reflection;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Drawing.Drawing2D;
namespace Clay {
// The colour plate and its companion alpha channel come from a single photographed hen.
// The mesh deforms around the ankle, shoulder, upper neck and head, not around the canvas.
internal sealed class HenRig : IDisposable {
 const int Tw=1173,Th=782,Cols=53,Rows=66,W=396,H=420;
 const double R=.218;
 readonly int[] tex=new int[Tw*Th];
 readonly Bitmap frame=new Bitmap(W,H,PixelFormat.Format32bppPArgb);
 struct Node {internal double x,y,u,v;}
 readonly Node[] nodes=new Node[Cols*Rows];
 readonly Gaze gaze=new Gaze();
 double turn=-1;
 internal float EyeX,EyeY,BeakX,BeakY;
 internal bool Turning {get{return Math.Abs(turn)<.999;}}
 public HenRig(){
 var app=Assembly.GetExecutingAssembly();
 using(var input=app.GetManifestResourceStream("hen.jpg"))
 using(var im=new Bitmap(input))
 using(var file=app.GetManifestResourceStream("hen.mask")){
 var data=im.LockBits(new Rectangle(0,0,Tw,Th),ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);
 Marshal.Copy(data.Scan0,tex,0,tex.Length);im.UnlockBits(data);
 using(var reader=new BinaryReader(file)){
 var mask=reader.ReadBytes(Tw*Th);
 for(int i=0;i<tex.Length;i++){
 int a=mask[i],c=tex[i];tex[i]=a<<24|(((c>>16)&255)*a/255)<<16|(((c>>8)&255)*a/255)<<8|(c&255)*a/255;
 }}}
 }
 public void Dispose(){frame.Dispose();}
 static double S(double x){x=Math.Min(1,Math.Max(0,x));return x*x*(3-2*x);}
 internal void Follow(float x,float y,double dt){
 gaze.Step(x-264,(y-108)/Math.Max(1,Math.Abs(x-264)/155),dt);
 turn=gaze.Right?Math.Min(1,turn+dt*12):Math.Max(-1,turn-dt*12);
 }
 // Cached trigonometry per frame. A longer neck extension accompanies the upstroke.
 double c,s,c2,s2,reach,rise,side,k,breath,tail,headx,heady,bob;
 Node project(double x,double y){
 double ax=x-405,ay=y-124;
 double weight=1-S((.41*ax+.912*ay-68)/223);
 double xx=x+(headx+ax*c-ay*s-x)*weight;
 double yy=y+(heady+ax*s+ay*c-y)*weight;
 double foot=S((630-y)/225);
 yy+=breath*foot+tail*S((x-703)/160)*foot;
 xx+=foot*(2.7*breath+reach*.06);
 // Frontward foreshortening while the feet pivot across a change of side.
 xx=607+(xx-607)*k;
 return new Node{x=198+side*(xx-607)*(R*2),y=398+(yy-742)*(R*2)+bob*2,u=x,v=y};
 }
 static int Blend(int a,int b,int f){
 unchecked{int rb=((a&0xff00ff)*(256-f)+(b&0xff00ff)*f)>>8;
 int ga=(((a>>8)&0xff00ff)*(256-f)+((b>>8)&0xff00ff)*f);
 return (rb&0xff00ff)|(ga&unchecked((int)0xff00ff00));}}
 int sample(double u,double v){
 int i=(int)u,j=(int)v;
 if(i<1||i>=Tw-2||j<0||j>=Th-2)return 0;
 int a=j*Tw+i,x=(int)((u-i)*256),y=(int)((v-j)*256);
 return Blend(Blend(tex[a],tex[a+1],x),Blend(tex[a+Tw],tex[a+Tw+1],x),y);
 }
 unsafe void tri(Node a,Node b,Node d,int* outp){
 double x1=b.x-a.x,y1=b.y-a.y,x2=d.x-a.x,y2=d.y-a.y;
 double det=x1*y2-x2*y1;if(Math.Abs(det)<.001)return;
 int x0=Math.Max(0,(int)Math.Ceiling(Math.Min(a.x,Math.Min(b.x,d.x))));
 int y0=Math.Max(0,(int)Math.Ceiling(Math.Min(a.y,Math.Min(b.y,d.y))));
 int x3=Math.Min(W-1,(int)Math.Max(a.x,Math.Max(b.x,d.x)));
 int y3=Math.Min(H-1,(int)Math.Max(a.y,Math.Max(b.y,d.y)));
 for(int y=y0;y<=y3;y++){
 double r=((x0-a.x)*y2-(y-a.y)*x2)/det,t=((y-a.y)*x1-(x0-a.x)*y1)/det;
 for(int x=x0;x<=x3;x++,r+=y2/det,t-=y1/det){
 if(r<-.00001||t<-.00001||r+t>1.00001)continue;
 double u=a.u+(b.u-a.u)*r+(d.u-a.u)*t,v=a.v+(b.v-a.v)*r+(d.v-a.v)*t;
 int col=sample(u,v);if(col!=0)outp[y*W+x]=col;
 }}
 }
 internal unsafe void Draw(Graphics g,double time,float lift,bool blink){
 double down=gaze.Y;
 double arc=down>0?-.50*down:-.275*down;
 double pitch=.37-(down>0?.99:.77)*down+.029*Math.Sin(time*3.3)+.10*lift;
 c=Math.Cos(pitch);s=Math.Sin(pitch);c2=Math.Cos(arc);s2=Math.Sin(arc);
 reach=13-22*Math.Abs(gaze.X);rise=down>0?24*down:22*down;
 breath=3.4*Math.Sin(time*3);tail=7*Math.Sin(time*4.5)+15*lift;
 side=turn<=0?1:-1;k=.51+.49*Math.Abs(turn);
 bob=-17*lift-(1-Math.Abs(turn))*5;
 headx=520-115*c2+231*s2+reach;
 heady=355-115*s2-231*c2+rise+3*Math.Sin(time*2.3);
 var eye=project(405,124);var tip=project(335,161);
 EyeX=(float)(165+eye.x/2);EyeY=(float)(43+eye.y/2);
 BeakX=(float)(165+tip.x/2);BeakY=(float)(43+tip.y/2);
 for(int y=0;y<Rows;y++)for(int x=0;x<Cols;x++)
 nodes[y*Cols+x]=project(300+12*x,12*y);
 var data=frame.LockBits(new Rectangle(0,0,W,H),ImageLockMode.WriteOnly,PixelFormat.Format32bppPArgb);
 try{
 int* ptr=(int*)data.Scan0;
 for(int q=0;q<W*H;q++)ptr[q]=0;
 for(int y=Rows-2;y>=0;y--)for(int x=0;x<Cols-1;x++){
 int i=y*Cols+x;var a=nodes[i];var b=nodes[i+1];var d=nodes[i+Cols];var e=nodes[i+Cols+1];
 tri(a,b,d,ptr);tri(d,e,b,ptr);}
 }finally{frame.UnlockBits(data);}
 var state=g.Save();g.DrawImage(frame,165,43,198,210);
 // The eyelids travel with the head, independently of the body or the ground.
 g.TranslateTransform(EyeX,EyeY);g.RotateTransform((float)(side*pitch*180/Math.PI));
 if(blink){
 using(var b=new SolidBrush(Color.FromArgb(255,181,125,87)))g.FillEllipse(b,-2.55f,-2.45f,5.1f,4.9f);
 using(var p=new Pen(Color.FromArgb(87,50,28),.9f))g.DrawArc(p,-2.4f,-1.25f,4.8f,1.9f,0,180);
 }else{
 using(var b=new SolidBrush(Color.FromArgb(48,29,18)))g.FillEllipse(b,(float)(gaze.X*.47-1.55),(float)(gaze.Y*.57-1.55),3.1f,3.1f);
 g.FillEllipse(Brushes.White,(float)(gaze.X*.5-.93),(float)(gaze.Y*.57-1.26),1.03f,1.03f);
 }
 g.Restore(state);
 }
}
}
