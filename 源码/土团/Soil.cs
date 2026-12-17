using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading.Tasks;
namespace Studio {
internal sealed class Soil {
 // Directional displacement on a sphere. A depth buffer gives each grain a contact shadow.
 const int W=414,H=396,SS=3;
 const double Pi=Math.PI;
 readonly double[] zbuf=new double[W*H],tone=new double[W*H],pigment=new double[W*H];
 readonly Random random;
 readonly int seed;
 struct P{public double x,y,z,albedo;}
 Soil(int n){seed=n;random=new Random(89231+n*13171);}
 double rnd(){return random.NextDouble();}
 static double Mix(double a,double b,double u){return a+(b-a)*u;}
 static double limit(double x){return Math.Min(1,Math.Max(0,x));}
 static double hash(int x,int y,int z){
 unchecked {uint n=(uint)(x*116389223+y*374761393+z*668265263);n=(n^(n>>13))*1274126177u;return ((n^(n>>16))&65535)/32768.0-1;}}
 static double N(double x,double y,double z){
 int i=(int)Math.Floor(x),j=(int)Math.Floor(y),k=(int)Math.Floor(z);
 double a=x-i,b=y-j,c=z-k;a*=a*(3-2*a);b*=b*(3-2*b);c*=c*(3-2*c);
 return Mix(Mix(Mix(hash(i,j,k),hash(i+1,j,k),a),Mix(hash(i,j+1,k),hash(i+1,j+1,k),a),b),
 Mix(Mix(hash(i,j,k+1),hash(i+1,j,k+1),a),Mix(hash(i,j+1,k+1),hash(i+1,j+1,k+1),a),b),c);
 }
 P vertex(double u,double v){
 double x=Math.Cos(u)*Math.Cos(v),y=Math.Sin(u)*Math.Cos(v),z=Math.Sin(v);
 double a=x+seed*5.73,b=y-1.26*seed,d=z+seed*7.02;
 double lo=N(a*2.15,b*2.15,d*2.15),m=N(a*4.7,b*4.7,d*4.7),f=N(a*10,b*10,d*10);
 double q=N(a*21,b*21,d*21),r=N(a*46,b*46,d*46),s=N(a*92,b*92,d*92);
 double fissure=Math.Abs(N(2.05*a+.13*f,2.05*b+.10*q,2.05*d+.07*r)+.17*m+.045*r);
 double crack=limit(1-fissure*11)*limit(.93+lo+.43*f);
 double shape=EarthForm.Radius(x,y,z,seed);
 double radius=(shape*.69+.316+((seed==1||seed==3||seed==5)?.118:.158)*lo+.086*m+.055*f+.027*q+.016*r+.011*s-.116*crack);
 double amp=138+3*Math.Sin(seed*2);
 double sx=1.03+.035*Math.Sin(seed*7.1),sy=.955+.038*Math.Cos(seed*1.726);
 return new P{x=x*amp*radius*sx,y=y*amp*radius*sy,z=z*amp*radius,albedo=1+.148*lo+.09*m+.08*f+.06*q+.07*r+.06*s-.70*crack};
 }
 void tri(P a,P b,P c){
 double u=b.x-a.x,v=b.y-a.y,h=c.x-a.x,k=c.y-a.y,D=u*k-h*v;
 if(Math.Abs(D)<.00001)return;
 int xl=Math.Max(0,(int)Math.Ceiling(Math.Min(a.x,Math.Min(b.x,c.x)))),xr=Math.Min(W-1,(int)Math.Max(a.x,Math.Max(b.x,c.x)));
 int yt=Math.Max(0,(int)Math.Ceiling(Math.Min(a.y,Math.Min(b.y,c.y)))),yb=Math.Min(H-1,(int)Math.Max(a.y,Math.Max(b.y,c.y)));
 for(int y=yt;y<=yb;y++){
 double i=((xl-a.x)*k-(y-a.y)*h)/D,j=((y-a.y)*u-(xl-a.x)*v)/D;
 for(int x=xl;x<=xr;x++,i+=k/D,j-=v/D){
 if(i<-.0001||j<-.0001||i+j>1.0001)continue;
 int index=y*W+x;double z=a.z+(b.z-a.z)*i+(c.z-a.z)*j+200;
 if(z<=zbuf[index])continue;
 zbuf[index]=z;tone[index]=a.albedo+(b.albedo-a.albedo)*i+(c.albedo-a.albedo)*j;
 }}}
 void body(){
 const int az=416,lat=146;
 P[] pts=new P[(az+1)*(lat+1)];
 double l=0,t=0,r=0,b=0;
 for(int j=0;j<=lat;j++)for(int i=0;i<=az;i++){
 P p=vertex(i*2*Pi/az,-.87+j*(Pi*.5+.87)/lat);
 l=Math.Min(l,p.x);r=Math.Max(r,p.x);t=Math.Min(t,p.y);b=Math.Max(b,p.y);
 pts[j*(az+1)+i]=p;}
 double scale=Math.Min((282+13*Math.Sin(seed*4.7))/(r-l),(270+15*Math.Cos(seed*3.15))/(b-t));
 for(int pos=0;pos<pts.Length;pos++){
 P p=pts[pos];p.x=(p.x-(l+r)*.5)*scale+W*.5;p.y=(p.y-(t+b)*.5)*scale+H*.5;p.z*=scale;pts[pos]=p;
 if(pos>az&&pos%(az+1)!=0){
 tri(pts[pos-az-2],pts[pos-1],pts[pos]);
 tri(pts[pos-az-2],pts[pos],pts[pos-az-1]);
 }}
 }
 void grit(){
 // Aggregates, small pieces of gravel and flecks of quartz sit partly in the surface.
 for(int n=0;n<4500;n++){
 int x=(int)(W/2+(rnd()-.5)*312),y=(int)(H/2+(rnd()-.5)*300),idx=y*W+x;
 if(zbuf[idx]<1)continue;
 double size=n<140?4+rnd()*8:n<1150?1.8+rnd()*4:.75+rnd()*2.2;
 double z=zbuf[idx]-size*(.16+rnd()*.62);
 double brightness=.72+rnd()*.52;
 double gray=rnd()<.069?.63+.36*rnd():0;
 if(gray>.3)brightness=.94+rnd()*.76;
 double phase=rnd()*5.6,rx=size*(.64+rnd()*.46),ry=size*(.61+rnd()*.5);
 int range=(int)Math.Ceiling(size*1.25);
 for(int j=-range;j<=range;j++)for(int i=-range;i<=range;i++){
 double dx=i/rx,dy=j/ry;
 double rr=1-dx*dx-dy*dy+.21*N(3*dx,dy*2,phase);
 if(rr<0)continue;
 double h=z+size*(Math.Sqrt(rr)*.9+.09*hash(x+i,y+j,n));
 int cell=idx+i+W*j;
 if(h<=zbuf[cell])continue;
 zbuf[cell]=h;tone[cell]=brightness; pigment[cell]=gray;
 }
 }
 }
 static int channel(double v){return (int)Math.Max(0,Math.Min(255,v));}
 static readonly int[] rays={1,-1,W,-W,W+1,-W-1,W-1,1-W};
 int shade(int x,int y){
 int i=y*W+x;double h=zbuf[i];double dx=0,dy=0;
 for(int step=1;step<=9;step*=3){
 double g=step==1?.29:step==3?.33:.38;
 dx+=Math.Max(-1.9,Math.Min(1.9,(zbuf[i+step]-zbuf[i-step])/(step*2)))*g;
 dy+=Math.Max(-1.9,Math.Min(1.9,(zbuf[i+W*step]-zbuf[i-W*step])/(step*2)))*g;
 }
 double nx=(x-W*.5)/152,ny=(y-H*.5)/145;
 double directional=limit((.68+.49*dx+.63*dy)/Math.Sqrt(1+dx*dx+dy*dy));
 double wide=limit(.68-.44*nx-.53*ny-.34*(nx*nx+ny*ny));
 double occlusion=0;
 for(int a=0;a<8;a++){
 int inc=rays[a];double horiz=0;
 for(int n=3;n<=27;n*=3)horiz=Math.Max(horiz,(zbuf[i+inc*n]-h-.68)/n);
 occlusion+=limit(horiz*.81);
 }
 double shadow=0;
 for(int j=3;j<48;j+=4){double rise=zbuf[i-j*W-(int)(j*.77)]-h;
 shadow=Math.Max(shadow,limit((rise/j-.58)*1.4));}
 double lit=(.50+.45*directional+.41*wide-.13*ny)*(1-shadow*.46)*Math.Max(.58,1-occlusion*.07);
 double scatter=(.93+.21*hash(x,y,seed+32))*tone[i]*lit;
 double hue=.909+.11*Math.Cos(seed*2.3);
 double p=pigment[i];double v=Mix(146*hue,187,p)*scatter;
 double green=Mix(.635+.045*Math.Sin(seed*6.7),.84,p);
 double blue=Mix(.387+.035*Math.Sin(seed*.81),.64,p);
 return channel(v+8)<<16|channel(v*green+4)<<8|channel(v*blue+3);
 }
 void render(){
 body();grit();
 using(var b=new Bitmap(W/SS,H/SS,PixelFormat.Format32bppArgb)){
 for(int y=0;y<H;y+=SS)for(int x=0;x<W;x+=SS){
 int r=0,g=0,blue=0,n=0;
 for(int j=0;j<SS;j++)for(int i=0;i<SS;i++){
 if(zbuf[(y+j)*W+x+i]<=0)continue;
 int c=shade(x+i,y+j);r+=c>>16;g+=c>>8&255;blue+=c&255;n++;}
 if(n>0)b.SetPixel(x/SS,y/SS,Color.FromArgb(n*255/(SS*SS),r/n,g/n,blue/n));}
 SpriteCheck.Check(b);b.Save("mud"+seed+".png",ImageFormat.Png);
 }}
 static int Main(string[] args){
 try{
 Directory.SetCurrentDirectory(args[0]);
 Parallel.For(0,12,new ParallelOptions{MaxDegreeOfParallelism=4},n=>new Soil(n).render());
 Console.WriteLine("12 soil masks passed");return 0;}catch(Exception ex){Console.WriteLine(ex);return 1;}
 }
}
}
