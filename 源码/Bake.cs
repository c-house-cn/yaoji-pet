using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading.Tasks;
namespace Studio {
struct V {
 public double x,y,z;
 public V(double a,double b,double c){x=a;y=b;z=c;}
 public static V operator +(V a,V b){return new V(a.x+b.x,a.y+b.y,a.z+b.z);}
 public static V operator -(V a,V b){return new V(a.x-b.x,a.y-b.y,a.z-b.z);}
 public static V operator *(V a,double b){return new V(a.x*b,a.y*b,a.z*b);}
 public V norm(){return this*(1/Math.Max(.0000001,Math.Sqrt(x*x+y*y+z*z)));}
 public V cross(V b){return new V(y*b.z-z*b.y,z*b.x-x*b.z,x*b.y-y*b.x);}
 public double dot(V b){return x*b.x+y*b.y+z*b.z;}
 public V R(double a){return new V(x*Math.Cos(a)-y*Math.Sin(a),y*Math.Cos(a)+x*Math.Sin(a),z);}
 public V Y(double a){return new V(x*Math.Cos(a)+z*Math.Sin(a),y,z*Math.Cos(a)-x*Math.Sin(a));}
 public V X(double a){return new V(x,y*Math.Cos(a)-z*Math.Sin(a),z*Math.Cos(a)+y*Math.Sin(a));}
}
partial class Maker {
 const double PI=Math.PI, sn=.38,cs=.924986486;
 const int S=3,SW=920;
 int w,h; double ox,oy; string name; int[] color; V[] ns; double[] depth,shadow;
 V sun=new V(-.52,1,.52).norm(),eye=new V(0,sn,cs),spec;
 double turn=0,pitch=0;
 Random rng=new Random(556);
 double Rand(){return rng.NextDouble();}
 double Pow(double d,double f){return Math.Sign(d)*Math.Pow(Math.Abs(d),f);}
 double cap(double x){return Math.Min(1,Math.Max(x,0));}
 public Maker(string file,int W,int H,int ax,int ay){
 name=file;w=W*S;h=H*S;ox=ax;oy=ay;
 color=new int[w*h];ns=new V[w*h];depth=new double[w*h];shadow=new double[SW*SW];spec=(sun+eye).norm();
 }
 struct P {public V n,p,s;}
 P project(V pos,V n){
 V p=pos.Y(turn).X(pitch);P r=new P(); r.n=n.Y(turn).X(pitch);
 r.p=new V(S*(ox+p.x),S*(oy+sn*p.z-cs*p.y),500+cs*p.z+sn*p.y);
 r.s=new V(SW/2+(p.x+.52*p.y)*2,SW/2+(p.z-.52*p.y)*2,500+p.y);
 return r;}
 void tri(P a,P b,P c,int col,bool sh){
 V o=sh?a.s:a.p, u=(sh?b.s:b.p)-o,v=(sh?c.s:c.p)-o;
 int W=sh?SW:w,H=sh?SW:h;
 double D=u.x*v.y-v.x*u.y;if(Math.Abs(D)<.00001)return;
 int l=Math.Max(0,(int)Math.Ceiling(o.x+Math.Min(0,Math.Min(u.x,v.x)))),r=Math.Min(W-1,(int)(o.x+Math.Max(0,Math.Max(u.x,v.x))));
 int t=Math.Max(0,(int)Math.Ceiling(o.y+Math.Min(0,Math.Min(u.y,v.y)))),bot=Math.Min(H-1,(int)(o.y+Math.Max(0,Math.Max(u.y,v.y))));
 double[] buf=sh?shadow:depth;
 for(int y=t;y<=bot;y++){
 double k=((l-o.x)*v.y-(y-o.y)*v.x)/D,j=((y-o.y)*u.x-(l-o.x)*u.y)/D;
 for(int x=l;x<=r;x++,k+=v.y/D,j-=u.y/D){
 if(k<-.0000001||j<-.0000001||k+j>1.0000001)continue;
 double d=o.z+k*u.z+j*v.z;
 int i=x+y*W;if(d<=buf[i])continue;buf[i]=d;
 if(!sh){color[i]=col;ns[i]=(a.n*(1-k-j)+b.n*k+c.n*j).norm();}
 }}}
 void mesh(Func<V,V> fn,int col,double round,int n){
 int m=2*n;P[] prev=new P[m+1],cur=new P[m+1];
 Func<double,double,V> f=(a,b)=>{double r=Pow(Math.Cos(b),round);return fn(new V(r*Pow(Math.Sin(a),round),Pow(Math.Sin(b),round),r*Pow(Math.Cos(a),round)));};
 for(int j=0;j<=n;j++){
 double b=PI*(j*1.0/n-.5);double bb=Math.Max(-PI/2+.0002,Math.Min(PI/2-.0002,b));
 for(int i=0;i<=m;i++){
 double a=2*PI*i/m+.00000000001;
 V dx=f(a+.0001,bb)-f(a-.0001,bb),dy=f(a,bb+.0001)-f(a,bb-.0001);
 cur[i]=project(f(a,b),dx.cross(dy).norm());
 if(i>0&&j>0){
 for(int k=0;k<2;k++){tri(prev[i-1],prev[i],cur[i],col,k==1);tri(cur[i],cur[i-1],prev[i-1],col,k==1);}
 }}
 var p=prev;prev=cur;cur=p;
 }}
 void E(int col,double x,double y,double z,double a,double b,double c,double angle=0,double round=1,double yaw=0,double tilt=0,int n=0){
 V o=new V(x,y,z);
 mesh(t=>o+new V(t.x*a,t.y*b,t.z*c).X(tilt).R(angle).Y(yaw),col,round,n==0?(a+b+c<20?9:a+b+c<50?14:24):n);}
 // two passes, orthographic light depth and camera depth. Screen-space obscurance plus PCF.
 double hsh(int x,int y){
 unchecked{uint v=(uint)(x*374761393+y*668265263);v=(v^(v>>13))*1274126177u;return ((v^(v>>16))&65535)/65535.0-.5;}}
 double noise(double x,double y){int a=(int)Math.Floor(x),b=(int)Math.Floor(y);double u=x-a,v=y-b;
 return (1-v)*((1-u)*hsh(a,b)+u*hsh(a+1,b))+v*((1-u)*hsh(a,b+1)+u*hsh(a+1,b+1));}
 double fractal(double x,double y){return noise(x*.09,y*.09)+noise(x*.25,y*.25)*.78+noise(x*.77,y*.77)*1.3+noise(x*1.45,y*1.45)*1.66;}
 int shade(int x,int y){
 int i=y*w+x; double z=depth[i]-500;
 V N=ns[i];if(N.dot(eye)<0)N=N*(-1);
 double px=x/(double)S-ox,py=oy-y/(double)S;
 double Y=py*cs+z*sn,Z=z*cs-py*sn;
 int sx=(int)(SW/2+(px+.52*Y)*2),sy=(int)(SW/2+(Z-.52*Y)*2);
 double ao=0,shade=0;
 for(int k=0;k<20;k++){
 int xx=x+ax[k],yy=y+ay[k];
 if(xx>=0&&xx<w&&yy>=0&&yy<h){
 double dz=depth[xx+yy*w]-500-z;
 if(Math.Abs(dz)<38){
 double dx=ax[k]/(double)S,dy=-ay[k]/(double)S;
 V dp=new V(dx,dy*cs+dz*sn,dz*cs-dy*sn);
 double length=Math.Sqrt(dp.dot(dp));
 ao+=Math.Max(0,N.dot(dp)/(.01+length)-.035)*Math.Max(0,1-length/39);
 }}
 xx=sx+bx[k];yy=sy+by[k];
 if(xx>=0&&xx<SW&&yy>=0&&yy<SW && shadow[xx+yy*SW]-500>Y+1.2+.27*(Math.Abs(bx[k])+Math.Abs(by[k])))shade++;
 }
 ao=Math.Max(.42,1-ao*.062);
 int rgb=color[i];double v=cap(N.dot(eye));
 double diff=cap(.2+.8*N.dot(sun))*(1-.032*shade);
 double rim=cap(-.4*N.z+.75*N.y+.65*N.x);
 double gloss=Math.Pow(cap(N.dot(spec)),(rgb&0x2000000)!=0?60:18)*(1-shade*.04);
 double l=(.68+.09*N.y+.32*diff+.04*Math.Max(-N.y,0))*ao;
 double q=(gloss*((rgb&0x2000000)!=0?98:18)+rim*rim*40+Math.Pow(1-v,3)*10)*ao;
 if((rgb&0x1000000)!=0){
 double pattern=.82*fractal(px+.21*Z,Y-.72*Z)+.72*fractal(Z-.62*px,px+.41*Y)+.6*fractal(Y+.82*px,Z+.45*Y);
 l*=.90+pattern*.137;
 q+=(((x*56947^y*367771^i*31241331)&255)/6.2-20)+pattern*8;
 }
 int r=(rgb>>16)&255,g=(rgb>>8)&255,b=rgb&255;
 r=(int)(r*l*1.05+q+6*(1-v));g=(int)(g*l+q);b=(int)(b*(l*.94+.06)+q*.88);
 return Math.Max(0,Math.Min(255,r))<<16|Math.Max(0,Math.Min(255,g))<<8|Math.Max(0,Math.Min(255,b));
 }
 int[] ax=new int[20],ay=new int[20],bx=new int[20],by=new int[20];
 void save(){
 for(int i=0;i<20;i++){
 double angle=i*2.399963;double r=S*(1.7+Math.Pow(i/20.0,1.5)*21);
 ax[i]=(int)Math.Round(r*Math.Cos(angle));ay[i]=(int)Math.Round(r*Math.Sin(angle));bx[i]=(int)Math.Round(Math.Sqrt(i)*2.2*Math.Cos(angle));by[i]=(int)Math.Round(Math.Sqrt(i)*2.2*Math.Sin(angle));}
 // output at 1.5x with 4 subpixels
 int W=w/2,H=h/2;
 using(Bitmap pic=new Bitmap(W,H,PixelFormat.Format32bppArgb)){
 var bd=pic.LockBits(new Rectangle(0,0,W,H),ImageLockMode.WriteOnly,PixelFormat.Format32bppArgb);
 int[] data=new int[W*H];
 for(int y=0;y<H;y++)for(int x=0;x<W;x++){
 int r=0,g=0,b=0,cnt=0;
 for(int a=0;a<4;a++){int xx=x*2+(a&1),yy=y*2+(a>>1);
 if(depth[xx+w*yy]<=0)continue;
 int s=shade(xx,yy);r+=s>>16;g+=(s>>8)&255;b+=s&255;cnt++;}
 if(cnt>0)data[x+y*W]=(cnt*255/4)<<24|(r/cnt)<<16|(g/cnt)<<8|b/cnt;
 }
 System.Runtime.InteropServices.Marshal.Copy(data,0,bd.Scan0,data.Length);pic.UnlockBits(bd);pic.Save(name+".png",ImageFormat.Png);}
 }
}
}
namespace Studio {
partial class Maker {
 const int Soil=0x1000000, Gloss=0x2000000, Cream=0xfff4da, Comb=0xe52e35,Feet=0xff9d22,Leaf=0x4eae61;
 void grass(double x,double z,double size,bool flower){
 for(int j=0;j<12;j++){
 double a=Rand()*2*PI,r=Rand()*size*.48,l=.55+Rand()*.72;
 int c=new[]{0x646428,0x71712e,0x8d8c35,0xb5a55a,0x63702b}[j%5];
 E(Soil+c,x+r*Math.Sin(a),6+size*l*.45,z+r*Math.Cos(a),.62+Rand()*.85,size*l*.74,.49,Rand()*.68-.34,.93,a, .16+Rand()*.78,6);
 }
 if(flower){
 for(int j=0;j<4;j++){
 double ax=x+Rand()*13-6,y=4+1.5*size+Rand()*7,zz=z+Rand()*12-6;
 E(0x6c702c,ax,y*.5,zz,.46,y*.54,.52);
 for(int i=0;i<6;i++){double a=i*PI/3;E(0xfff1c9,ax+Math.Cos(a)*1.8,y+Math.Sin(a)*1.8,zz,1.56,1,.8,a);}
 E(0xe19915,ax,y,zz+1.4,1.65,1.65,1.15);
 }}
 }
 void ground(){
 mesh(v=>{double a=Math.Atan2(v.x,v.z),f=1+.016*Math.Sin(9*a)+.013*Math.Cos(13*a)+.011*Math.Sin(a*23);
 return new V(v.x*155*f,-8+15*v.y+Math.Sin(a*17)*1.4,v.z*118*f);},Soil+0x775337,.51,72);
 E(Soil+0x907047,-3,-1,-1,154,10,117,0,.65,0,0,36);
 for(int i=0;i<126;i++){
 double a=Rand()*PI*2,t=Rand()*.12+.88;
 double x=Math.Sin(a)*155*t,z=Math.Cos(a)*119*t,r=3+Rand()*10;
 int col=new[]{0x78603e,0x91693e,0x60402c,0x503527,0x836346}[i%5];
 E(Soil+col,x,-5-Rand()*5,z,r,r*.69,r*.92,.19*i,.45,1.3*i,0,6);}
 for(int i=0;i<850;i++){
 double a=Rand()*PI*2,t=Math.Sqrt(Rand());
 double x=Math.Sin(a)*153*t,z=Math.Cos(a)*117*t;
 if(x<-8&&z<54&&t<.63)continue;
 bool rim=t>.76;
 int col=rim?new[]{0x839336,0x485f24,0x8e952f,0x819142,0x627022,0x61632a}[i%6]:new[]{0x89673c,0x6b4826,0xbb965f,0xbd9164,0xb8a579}[i%5];
 double r=rim?1.1+Rand()*6:.7+Rand()*2;
 E(Soil+col,x,(rim?4:8.8)+Rand()*1.5,z,r,r*.55,r*1.2,i*.8,.72,i,0,5);
 }
 for(int k=0;k<9;k++){
 double a=k*.075+.72;
 E(Soil+0xc3944d,73+Rand()*30,10,40+Rand()*25,15,.72,.91,0,.7,a*4);}
 for(int i=0;i<30;i++){
 double a=Rand()*PI*2;
 grass(150*Math.Sin(a),113*Math.Cos(a),5+Rand()*7,false);}
 grass(-143,3,17,true);grass(-123,63,12,false);grass(-97,89,10,true);grass(124,59,13,true);grass(138,-42,22,false);grass(5,105,8,true);
 // Split kindling, with the lighter cut ends facing the camera.
 for(int i=0;i<5;i++){
 double x=18+8*(i%3),y=13+i/3*8,z=65+(i%2)*4,a=-.36+i*.06;
 E(Soil+0x65432a,x,y,z,4.6,4.7,23,.03,.42,a);
 E(Soil+0xd7ac70,x+22*Math.Sin(a),y,z+22*Math.Cos(a),3.8,3.8,1,.02,.72,a);
 E(Soil+0x91502a,x+23*Math.Sin(a),y,z+23*Math.Cos(a),1.9,1.9,.7,.02,.72,a);}
 }
 const double K=-60,Z0=-9;
 int[] colors={0xb57042,0xb47643,0xa06136,0xc28550,0xad6439,0xb96835,0x9d603c,0xcf9052,0xb9703f};
 void kiln(int stage){
 ground();
 E(Soil+0x734936,K,10,Z0,88,7,85,0,.7);
 E(Soil+0x9f6845,K,13,Z0,85,6,81,0,.7);
 E(Soil+0x39251c,K,16,Z0,69,4,66);
 for(int i=0;i<17;i++){
 double a=2*PI*i/17; E(Soil+colors[(i*7)%9],K+76*Math.Sin(a),16,Z0+74*Math.Cos(a),14,6,8,0,.47,a);}
 for(int j=-1;j<2;j+=2){
 E(Soil+0x77391e,K+j*9,25,Z0+2,7,7,44,0,.6,j*.68);
 E(Soil+0xe7ab60,K+j*36,25,Z0+36,5.8,5.8,1.5,0,.7,j*.68);}
 int id=0;
 for(int layer=0;layer<4;layer++){
 int cnt=new[]{7,6,4,2}[layer];
 double gap=new[]{.4,.39,0.0,0.0}[layer],r=new[]{75,69,55,33}[layer],height=new[]{30,55,79,99}[layer];
 for(int n=0;n<cnt;n++){
 int k=n%2==0?(cnt-1)/2-n/2:(cnt+1)/2+n/2;
 id++;double span=(PI-gap)*2/cnt,m=gap+(k+.5)*span;
 if(layer==2)m+=.48;if(layer==3)m+=.86;
 if(id>stage)continue;
 double thick=new[]{10.9,12.6,15.5,24.0}[layer];
 double slope=new[]{-1.7,-4.2,-7.8,-8.9}[layer];
 double dh=layer<3?14.3:11.7;
 int c=colors[(id*7+layer*3)%9];
 int pieces=layer==3?4:layer==2?3:2;
 int extras=pieces;double section=span/extras;
 for(int s=0;s<extras;s++){
 double center=m-span*.5+section*(s+.5);
 int mat=colors[(id*7+s*3+layer*2)%9];
 mesh(v=>{double a=center+v.x*section*.511;
 double R=r+thick*v.z+slope*v.y+Math.Sin(a*13+id+v.y*2)*.85+Math.Sin(a*23-v.y)*.55;
 return new V(K+R*Math.Sin(a),height+v.y*(dh+1.3)+Math.Cos(a*5+layer)*1.9+1.4*v.x*(id%3-1)+Math.Sin(a*27+v.y*4)*.89,Z0+R*Math.Cos(a));},mat+Soil,.51,22);}
 for(int j=0;j<8;j++){
 double a=m+span*(Rand()-.5)*.75,h=(Rand()-.5)*1.4;
 double R=r+thick+slope*h;E(Soil+((j%2==0)?0x864e28:0xcf9960),K+R*Math.Sin(a),height+dh*h,Z0+R*Math.Cos(a),Rand()*1.65+.6,.9,1.15,0,.86,a);}
 }}
 if(stage>=13){
 E(0x281314,K,36,Z0+64,29,24,10,0,.5);
 E(0x2d1713,K,50,Z0+61,29,23,12);
 }
 for(int j=-1;j<=1;j+=2)for(int k=0;k<2;k++){
 if(stage>=(j<0?6:7)+k*6)E(Soil+(k==0?0xaa6c43:0x925f39),K+j*33,25+21*k,Z0+78-4*k,8.8,11.2,12,-j*.05,.45);}
 if(stage>=17){
 E(0x251417,K,41,Z0+73,26,28,6,0,.74);
 for(int i=-3;i<=3;i++){
 double a=i*.435;
 E(Soil+(i==0?0xc48a4d:Math.Abs(i)%2==1?0xae6339:0x854725),K+33*Math.Sin(a),47+30*Math.Cos(a),Z0+77-6*Math.Cos(a),i==0?10:8.6,i==0?12:9.5,16,-a,.4,0,.16);
 }}
 if(stage==20){
 E(Soil+0x854726,K,115,Z0,23,12,23,0,.47);
 E(Soil+0xb87245,K,125,Z0,27,7,27,0,.44);
 E(0x251310,K,131,Z0,19,2.5,19);
 }
 save();
 }
 void serving(int f,int g){
 E(0x504334,0,3,0,65,9,47,0,.8);
 E(0xe3cf9d,0,7,0,66,8,48,0,.9);
 E(0x4a6624,0,11,0,56,5,39);
 for(int j=0;j<15;j++){
 double a=j*2.4;
 E(j%2==0?0x536721:0x748a32,43*Math.Sin(a),15,29*Math.Cos(a),10,4,13,0,1,a);}
 int c=g==0?0x432114:f==0?0xc9883a:f==1?0xaf4d1a:0xb63613;
 E(Gloss+c,0,31,-5,39,26,27,0,.86);
 for(int j=-1;j<=1;j+=2){
 E(Cream,38*j,39,21,4,12,4,-.94*j);
 for(int k=0;k<2;k++)E(Cream,(43+5*k)*j,48-k*5,21,4.5,4.6,4.5);
 E(Soil+Gloss+c,j*25,27,20,18,12,13,.72*j);
 E(Soil+Gloss+c,j*35,29,-17,9,9,15,0,1,-j*.27);
 }
 for(int i=0;i<38;i++){
 double x=Rand()*1.6-.8,z=Rand()*1.46-.65;if(x*x+z*z>.88)continue;
 E(i%3==0?0x38994e:0xffe38c,39*x,32+26*Math.Sqrt(1-x*x-z*z),27*z-5,1.2,1.6,2.6,0,.7,i*.52);}
 for(int j=0;j<4;j++)E(f==2?0xc4190f:0xffdd64,(-1+j*.67)*35,18,34-Math.Abs(j-1.5)*3,6.4,4,4.7,j*.52);
 save();}
 static void Main(string[] args){
 Directory.SetCurrentDirectory(args[0]);var jobs=new List<Action>();
 for(int i=0;i<=20;i++){int j=i;jobs.Add(()=>new Maker("land"+j,360,340,180,222).kiln(j));}
 for(int i=0;i<12;i++){int j=i;jobs.Add(()=>new Maker("food"+j,148,104,74,72).serving(j/4,j%4));}
 Parallel.ForEach(jobs,new ParallelOptions{MaxDegreeOfParallelism=5},a=>a());
 Console.WriteLine("Baked "+jobs.Count+" orthographic renders");
 }
}
}
