using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Reflection;
using System.IO;
using System.Globalization;

namespace Clay {
public sealed class Trio : IDisposable {
 public readonly Game game=new Game(Environment.TickCount);
 public readonly Album album=new Album();
 public bool Paused,Manual,Book;
 public bool First=true;
 public int Inspect=-1;
 public float MouseX=205,MouseY=108;
 public double T;
 public int Placed;
 public bool Active {get{return !Book&&!Paused&&(hen.Turning||dust.Count>0||flights.Count>0||hop>0||game.Phase==Stage.Cook||game.Phase==Stage.Done&&reward<2||talkTime>.001&&talkTime<.28);}}
 public bool Changed,Dragging,Over;
 public int Loose;
 float handX,handY;
 int heldKind;
 internal int Flying{get{return flights.Count==0?-1:flights[flights.Count-1].col;}}
 public bool OnSite(float x,float y){
 if(game.Phase!=Stage.Build||Paused||Book)return false;
 float bottom=249,top=Placed<7?156:Placed<13?124:91;
 float xx=(x-120)/93,yy=(y-(top+bottom)/2)/((bottom-top)/2);
 return xx*xx+yy*yy<=1.13;
 }
 public bool Release(bool dragged,float x,float y,int kind=0,float centerX=float.NaN,float centerY=float.NaN){
 if(!dragged||!OnSite(x,y))return false;
 int c=game.Count;heldKind=kind;handX=float.IsNaN(centerX)?x:centerX;handY=float.IsNaN(centerY)?y:centerY;Poke(false,true);return game.Count==c+1;
 }
 public bool Stroke(){
 if(Paused||Book)return false;
 if(game.Phase==Stage.Cook){game.Key();return false;}
 if(game.Phase!=Stage.Build || Loose>=6 || Loose+game.Count>=20)return false;
 return game.Key();
 }
 const double pi=Math.PI;
 double hop,reward,nextBlink=2.6,nextYap=28,talkTime,pulse;
 string talk="";
 int streak;
 readonly Random rand=new Random();
 List<Particle> dust=new List<Particle>(),flights=new List<Particle>();
 class Particle {public float x,y,u,v,age,life,r;public int kind,col;}
 Dictionary<string,Bitmap> assets=new Dictionary<string,Bitmap>();
 Dictionary<int,Font> fonts=new Dictionary<int,Font>();
 readonly StringFormat format=new StringFormat(){LineAlignment=StringAlignment.Center,Alignment=StringAlignment.Center,FormatFlags=StringFormatFlags.NoWrap};
 const int Coffee=0x422414, White=0xfff8e0, Mint=0x0b7969, Gold=0xffc140;
 static readonly int[] pops={0xf95647,0xffdf54,0x23b483,0xff983e,0xfffcdd};
 public Bitmap Art(string key){
 Bitmap result;
 if(!assets.TryGetValue(key,out result)){
 using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream(key+".png"))
 using(var png=new Bitmap(stream)){
 result=new Bitmap(png.Width,png.Height,PixelFormat.Format32bppPArgb);
 using(var g=Graphics.FromImage(result))g.DrawImage(png,new Rectangle(0,0,png.Width,png.Height),0,0,png.Width,png.Height,GraphicsUnit.Pixel);
 }assets[key]=result;}
 return result;
 }
 Bitmap ground;int groundId=-1;
 void Base(Graphics g,float scale){
 int w=(int)(360*scale),h=(int)(340*scale);
 if(ground==null||groundId!=Placed||ground.Width!=w){
 if(ground!=null)ground.Dispose();
 ground=new Bitmap(w,h,PixelFormat.Format32bppPArgb);groundId=Placed;
 using(var gfx=Graphics.FromImage(ground)){
 gfx.InterpolationMode=InterpolationMode.HighQualityBilinear;
 gfx.PixelOffsetMode=PixelOffsetMode.HighQuality;
 using(var file=Assembly.GetExecutingAssembly().GetManifestResourceStream("land"+Placed+".png"))
 using(var img=new Bitmap(file))gfx.DrawImage(img,new Rectangle(0,0,w,h),0,0,img.Width,img.Height,GraphicsUnit.Pixel);}
 }
 var state=g.Save();g.ResetTransform();
 g.DrawImage(ground,new Rectangle(0,0,w,h),0,0,w,h,GraphicsUnit.Pixel);g.Restore(state);
 }
 public void Dispose(){hen.Dispose();timber.Dispose();if(ground!=null)ground.Dispose();foreach(var a in assets.Values)a.Dispose();foreach(var a in fonts.Values)a.Dispose();format.Dispose();}
 static float Sin(double a){return (float)Math.Sin(a);}
 static Color C(int hex,int a=255){return Color.FromArgb(Math.Min(255,Math.Max(a,0)),hex>>16&255,hex>>8&255,hex&255);}
 static void Disc(Graphics g,int c,float x,float y,float w,float h,int alpha=255){
 using(var b=new SolidBrush(C(c,alpha)))g.FillEllipse(b,x-w/2,y-h/2,w,h);}
 static void Round(Graphics g,int c,float x,float y,float w,float h,float r,int alpha=255){
 if(w<=0||h<=0)return;float d=Math.Min(2*r,Math.Min(w,h));
 using(var p=new GraphicsPath())using(var b=new SolidBrush(C(c,alpha))){
 p.AddArc(x,y,d,d,180,90);p.AddArc(x+w-d,y,d,d,270,90);p.AddArc(x+w-d,y+h-d,d,d,0,90);p.AddArc(x,y+h-d,d,d,90,90);p.CloseFigure();g.FillPath(b,p);}}
 void Txt(Graphics g,string s,float x,float y,int size,int c,bool bold=true){
 Font f;int k=bold?size:-size;
 if(!fonts.TryGetValue(k,out f)){f=new Font("Microsoft YaHei",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel);fonts[k]=f;}
 using(var b=new SolidBrush(C(c)))g.DrawString(s,f,b,x,y,format);}
 void icon(Graphics g,string key,float x,float y,float ratio=1,float deg=0){
 var a=Art(key);float unit=key.StartsWith("mud",StringComparison.Ordinal)?3f:1.5f;float w=ratio*a.Width/unit,h=ratio*a.Height/unit;
 var st=g.Save();g.TranslateTransform(x,y);if(deg!=0)g.RotateTransform(deg);g.DrawImage(a,-w/2,-h/2,w,h);g.Restore(st);}
 public void Talk(string line,double duration=2.7){talk=line;talkTime=duration;}
 public void Begin(int n,int flavor){game.Restore(n,flavor);Placed=game.Count;flights.Clear();dust.Clear();reward=0;}
 public void Poke(bool chicken){Poke(chicken,false);}
 void Poke(bool chicken,bool drop){
 if(Paused||Book)return;
 var stage=game.Phase;
 
 if(stage==Stage.Ready&&flights.Count>0)return;
 int before=game.Count;
 if(drop)game.Place(true,true);else if(chicken)game.Pet();else if(stage==Stage.Build){Talk(Loose>0?"把土拖进圈里！":"打字掉土，拖过来砌");return;}else game.Kiln();
 nextYap=T+34;
 if(chicken){
 hop=.48;
 if(stage==Stage.Build){Burst(259,115,1);Talk(Banter.Say(0,rand.Next()));}
 if(stage==Stage.Ready){Talk(Game.Tastes[game.Flavor]+"味，点窑开火！");Burst(252,131,1);Changed=true;}
 if(stage==Stage.Cook){Talk(Banter.Say(3,rand.Next()),1.4);Burst(170,132,4);}
 if(stage==Stage.Done){Talk(Dishes.Line(game.Flavor,game.Grade));Burst(249,132,1);}
 }
 if(game.Count>before){
 int id=game.Count;float x=120,y=112;
 if(id<=19){
 int layer=id<=7?0:id<=13?1:id<=17?2:3;
 int cnt=new[]{7,6,4,2}[layer],n=id-1-new[]{0,7,13,17}[layer];
 int k=n%2==0?(cnt-1)/2-n/2:(cnt+1)/2+n/2;
 double gap=new[]{.4,.39,0.0,0.0}[layer],r=new[]{75,69,55,33}[layer],height=new[]{30,55,79,99}[layer];
 double a=gap+(k+.5)*(pi-gap)*2/cnt+(layer==2?.48:layer==3?.86:0);
 x=(float)(120+r*Math.Sin(a));y=(float)(222+(.38*(r*Math.Cos(a)-9))-.925*height);}
 flights.Add(new Particle{x=x,y=y,u=handX,v=handY,life=.24f,kind=id,col=heldKind});
 if(id==1)Talk("第一块！开工大吉");if(id==10)Talk("半壁江山，都是泥");
 if(id==20)Talk("窑搭好啦，点我换味",4);
 Changed=true;
 }
 if(!chicken&&stage==Stage.Ready){Talk("守住绿区，十秒封神",3);hop=.47;Burst(120,208,2);Changed=true;}
 if(!chicken&&stage==Stage.Cook){pulse=.18;Burst(120,216,5);}
 if(stage==Stage.Done&&!chicken){Begin(0,game.Flavor);hop=.44;Talk("吃饱了，再搬一窑");Changed=true;}
 }
 void Burst(float x,float y,int type){
 int n=type==2?42:type==1?5:type==4?8:10;
 for(int i=0;i<n&&dust.Count<110;i++){
 var p=new Particle{x=x,y=y,kind=type,age=0,life=.39f,r=rand.Next(2,6),u=rand.Next(-58,59),v=rand.Next(-82,-18),col=0xbd632c};
 if(type==2){p.u=rand.Next(-168,169);p.v=-rand.Next(94,296);p.life=1.28f;p.col=pops[i%5];}
 if(type==1){p.v=-rand.Next(45,96);p.r=rand.Next(6,11);p.life=.82f;p.col=0xff5060;}
 if(type==3){p.r=rand.Next(6,12);p.life=.9f;p.v=-63;p.col=0x45312d;}
 if(type==4){p.v=rand.Next(-20,51);p.u=-rand.Next(60,162);p.col=0xe6ffff;}
 if(type==5){p.col=0xffbd29;p.v=-rand.Next(50,120);p.life=.53f;}
 dust.Add(p);
 }}
 public void Step(double dt){
 if(Book||Paused)return;
 T+=dt;
 if(T>nextYap){if(game.Phase==Stage.Build||game.Phase==Stage.Ready)Talk(game.Phase==Stage.Build&&Loose>0?(rand.Next(2)==0?"泥堆成山咯，快来拖":"窑火等着呢，快拖土"):Banter.Say(game.Phase==Stage.Ready?2:1,rand.Next()),2.8);nextYap=T+rand.Next(45,88);}
 hop=Math.Max(0,hop-dt);pulse=Math.Max(0,pulse-dt);talkTime=Math.Max(0,talkTime-dt);
 if(T>nextBlink+.133)nextBlink=T+2+rand.NextDouble()*3.1;
 hen.Follow(MouseX,MouseY,dt);
 for(int i=flights.Count-1;i>=0;i--){
 var p=flights[i];p.age+=(float)dt;
 if(p.age>=p.life){
 Placed=Math.Max(Placed,p.kind);Burst(p.x,p.y,0);flights.RemoveAt(i);
 if(Placed==20){hop=.46;Burst(120,112,2);}}}
 for(int i=dust.Count-1;i>=0;i--){
 var p=dust[i];p.age+=(float)dt;
 if(p.age>=p.life){dust.RemoveAt(i);continue;}
 p.x+=(float)dt*p.u;p.y+=(float)dt*p.v;
 if(p.kind==0||p.kind==2)p.v+=(float)dt*384;
 }
 Stage old=game.Phase;game.Step(dt);
 if(old==Stage.Cook&&game.Phase==Stage.Done){
 First=album.Add(game.Flavor,game.Grade);Changed=true;reward=0;hop=.48;streak=game.Grade>1?streak+1:0;
 Burst(120,154,game.Grade==0?3:2);Talk(Dishes.Line(game.Flavor,game.Grade),5);
 }
 if(game.Phase==Stage.Done)reward+=dt;
 }
 void sparks(Graphics g){
 foreach(var p in dust){
 float k=p.age/p.life;int a=(int)(255*(1-k*k));float r=p.r;
 if(p.kind==1){var st=g.Save();g.TranslateTransform(p.x,p.y);g.RotateTransform(-45);
 Round(g,p.col,-r*.5f,-r*.5f,r,r,1,a);Disc(g,p.col,0,-r*.45f,r,r,a);Disc(g,p.col,r*.45f,0,r,r,a);g.Restore(st);}
 else if(p.kind==0){Disc(g,p.u<0?0x875431:0x654126,p.x,p.y,r*1.2f,r,a);}
 else if(p.kind==2){
 var st=g.Save();g.TranslateTransform(p.x,p.y);g.RotateTransform(k*600+p.u);
 Round(g,p.col,-r,-r*.6f,r*1.6f,r,1,a);g.Restore(st);}
 else Disc(g,p.col,p.x,p.y,r,r,a);
 }}
 void fire(Graphics g){
 float power=game.Phase==Stage.Cook?(float)game.Heat/100:0;
 for(int j=0;j<4;j++){
 float x=106+j*9.6f,y=225-((j%2)*2);
 var state=g.Save();g.TranslateTransform(x,y);g.RotateTransform(10*j-16);
 using(var wood=new LinearGradientBrush(new RectangleF(-4,-10,8,14),C(0x331e16),C(0x855533),0f))g.FillRectangle(wood,-3.9f,-10,7.8f,13);
 Disc(g,0x452815,0,3,8,6);Disc(g,0xa07348,0,2.7f,7,5.8f);Disc(g,0x684128,0,3,5,3.8f);Disc(g,0xae7542,0,3,3,2.2f);g.Restore(state);}
 if(game.Phase!=Stage.Cook ||power<=.01)return;
 int bad=game.Heat>game.High?1:0;
 for(int r=1;r<16;r++)Disc(g,bad==1?0xff3410:0xff8618,120,214,20+r*4,25+r*4,(int)((17-r)*power*1.9));
 for(int i=0;i<10;i++){
 float x=120+(i-4.5f)*3.7f;
 float h=(13+27*power+Sin(T*13+i*5)*4+Sin(T*9+i)*3)*(1-.1f*Math.Abs(i-4.5f))+(float)pulse*32;
 for(int j=0;j<4;j++){
 float w=8-j*1.75f,top=224-h*(1-.20f*j),u=Sin(T*9+i*2+j*.25)*3;
 int col=j==0?0xfe3407:j==1?0xff8409:j==2?0xffbf24:0xffffbd;
 using(var p=new GraphicsPath())using(var brush=new LinearGradientBrush(new PointF(x,225),new PointF(x,top),C(col,217),C(col,31))){
 p.AddBezier(x,225,x-w*1.25f,216,x-w*.1f,top+6,x+u,top);p.AddBezier(x+u,top,x+u*1.4f,top+10,x+w*1.65f,218,x,225);g.FillPath(brush,p);}
 }}
 for(int i=0;i<8;i++){
 float t=(float)((T*1.2+i*.386)%1);
 Disc(g,0xffd73f,120+Sin(T*7+i*6.9)*14,219-56*t,3-2*t,4-2*t,(int)(255*(1-t)));}
 for(int i=0;i<5;i++){
 float t=(float)((T*.94+.2*i)%1);
 Disc(g,bad==1?0x47352f:0xfff6de,120+Sin(i+T*2)*8*t+10*t,99-51*t,9+t*14,9+t*14,(int)((1-t)*150));}
 }
 readonly HenRig hen=new HenRig();
 readonly Bitmap timber=Timber.Make(750,212);
 internal float EyeY{get{return hen.EyeY;}}
 internal float BeakY{get{return hen.BeakY;}}
 internal bool IsHen(float x,float y){
 if(Math.Abs(x-hen.EyeX)<26&&Math.Abs(y-hen.EyeY)<26)return true;
 return x>204;
 }
 void chicken(Graphics g){
 float lift=hop>0?Sin(hop/.48*pi):0;
 for(int i=0;i<9;i++)Disc(g,0x24160e,264,231,105-7*i,31-2*i,(int)((13+i)*(1-.61*lift)));
 for(int i=0;i<4;i++)Disc(g,0x22150d,263,237,52-7*i,15-i*2,(int)(42*(1-lift)));
 hen.Draw(g,T,lift,(T>=nextBlink&&T<nextBlink+.132)||(hop>.34&&hop<.44));
 }
 static void Ln(Graphics g,int color,float x,float y,float x1,float y1,float width=1){
 using(var p=new Pen(C(color),width))g.DrawLine(p,x,y,x1,y1);}
 static GraphicsPath Cut(float x,float y,float w,float h,float bevel){
 var p=new GraphicsPath();float r=bevel;
 p.AddPolygon(new PointF[]{new PointF(x+r,y),new PointF(x+w-r,y),new PointF(x+w,y+r),new PointF(x+w,y+h-r),new PointF(x+w-r,y+h),new PointF(x+r,y+h),new PointF(x,y+h-r),new PointF(x,y+r)});return p;}
 void bolt(Graphics g,float x,float y){
 Disc(g,0x22140e,x,y+.7f,6,6);Disc(g,0xa2733b,x,y,5,5);
 Disc(g,0xe2b56c,x,y-.5f,3.7f,3.7f);Disc(g,0xffedbb,x-.6f,y-1,1.8f,1.5f);}
 void wood(Graphics g,int x,int y,int w,int h,bool nails=true){
 using(var bottom=Cut(x,y+3,w,h,6))using(var shade=new SolidBrush(C(0x201207,239)))g.FillPath(shade,bottom);
 using(var path=Cut(x,y,w,h,6)){
 var state=g.Save();g.SetClip(path);
 g.DrawImage(timber,new Rectangle(x,y,w,h),new Rectangle(0,0,Math.Min(750,w*2),Math.Min(212,h*2)),GraphicsUnit.Pixel);
 using(var depth=new LinearGradientBrush(new Rectangle(x,y,w,h),C(0xd5a05d,38),C(0x170c02,95),90))g.FillPath(depth,path);
 g.Restore(state);
 using(var p=new Pen(C(0x342116),1.5f))g.DrawPath(p,path);}
 using(var trim=Cut(x+2,y+2,w-4,h-4,5))using(var p=new Pen(C(0xcc9651,187),.84f))g.DrawPath(p,trim);
 Ln(g,0xe3b36a,x+7,y+1,x+w-7,y+1,.68f);
 if(nails){bolt(g,x+10,y+h/2);bolt(g,x+w-10,y+h/2);}
 }
 void stamp(Graphics g,int x,int y,int w,int h,string text){
 using(var path=Cut(x,y,w,h,3))
 using(var br=new LinearGradientBrush(new Rectangle(x,y,w,h),C(0xb84a29),C(0x7f2519),90))
 using(var border=new Pen(C(0xe3ae62),1)){g.FillPath(br,path);g.DrawPath(border,path);}
 Txt(g,text,x+w/2,y+h/2-1,14,0xffe9bc);}
 void drawBook(Graphics g){
 wood(g,11,9,338,312,false);
 Round(g,0xefd9ad,18,56,324,257,2);
 for(int i=0;i<13;i++)Ln(g,0xe6c99b,21,66+i*20,338,66+i*20,.7f);
 Txt(g,"窑鸡食谱",84,32,20,0xffe4ae);Txt(g,"已收录   "+album.Unlocked+" / 12",231,32,13,0xefd196);
 stamp(g,304,19,31,29,"关");
 for(int i=0;i<12;i++){
 float x=28+(i%4)*77,y=60+(i/4)*72;bool ok=album.Hits[i]>0;int f=i/4,q=i%4;
 Round(g,ok?0xffefc9:0xe0c296,x,y,72,67,2);
 if(ok){icon(g,"food"+i,x+36,y+23,.43f);Txt(g,Dishes.Name(f,q),x+36,y+52,11,Coffee);}
 else{Txt(g,"未开窑",x+36,y+23,12,0x906c47);Txt(g,Game.Tastes[f]+" · "+Game.Quality[q],x+36,y+46,11,0x705035);}
 if(i==Inspect)Round(g,0x9e321e,x+8,y+63,56,2,1);
 }
 string hint="绿区 6 秒上等 · 10 秒传说 · 过热 3 秒焦黑";
 if(Inspect>=0&&album.Hits[Inspect]>0)hint="出炉 "+album.Hits[Inspect]+" 次    "+Dishes.Line(Inspect/4,Inspect%4);
 Txt(g,hint,180,293,13,Coffee);
 }
 void ui(Graphics g){
 if(talkTime>0&&!Paused&&!Dragging){
 int w=Math.Min(235,38+talk.Length*14),x=Math.Min(249,350-w/2);
 int yy=31-(int)(hop>0?6*Sin(hop/.48*pi):0);
 using(var outline=Cut(x-w/2,yy-15,w,30,5))using(var b=new LinearGradientBrush(new Rectangle(0,yy-15,w,30),C(0xffefca),C(0xe4c794),90))
 using(var p=new Pen(C(0x674529),1.3f)){g.FillPath(b,outline);g.DrawPath(p,outline);}
 bolt(g,x-w/2+10,yy);bolt(g,x+w/2-10,yy);
 Txt(g,talk,x,yy-1,14,Coffee);}
 if(Paused){wood(g,88,282,184,39);Txt(g,"已歇业  ·  点我继续",180,301,14,White);return;}
 if(game.Phase==Stage.Cook){
 wood(g,42,277,276,53,false);
 bool high=game.Heat>game.High,cold=game.Heat<game.Low;
 Txt(g,Math.Ceiling(game.Left)+"s",71,294,15,White);
 Round(g,0x22110b,92,287,158,14,3);Round(g,0xa33c1f,94,289,154,10,2);
 Round(g,0x7eaf6e,94+1.54f*(float)game.Low,289,1.54f*(float)(game.High-game.Low),10,1);
 for(int i=0;i<=10;i++)Ln(g,0xffdfa6,95+i*15.25f,289,95+i*15.25f,292,.8f);
 float z=94+1.54f*(float)game.Heat;
 Round(g,0x342010,z-3,284,6,20,2);Round(g,White,z-2,285,4,18,1);
 Txt(g,game.Good.ToString("0.0",CultureInfo.InvariantCulture)+"s",280,294,13,0xe2e7ac);
 Txt(g,high?"火太旺了，摸鸡降温":cold?"火小啦，点窑添柴":"点窑升温    ·    摸鸡降温",180,315,13,high?0xffc281:White);return;
 }
 wood(g,44,278,272,44,false);
 bolt(g,54,300);bolt(g,306,300);
 Ln(g,0x211109,156,286,156,314);Ln(g,0x9b6e42,157,286,157,314);
 if(game.Phase==Stage.Build){
 icon(g,"mud1",77,299,.83f,-10);
 Txt(g,Placed+" / 20",121,294,14,White);
 Round(g,0x241509,95,306,52,6,2);Round(g,0xdaad5e,96,307,50*Placed/20f,4,1);
 Txt(g,Dragging?(Over?"松手砌土":"拖进圈里"):Loose>0?"拖土搭窑":Manual?"右键取土":game.Boost>0?"加速 "+Math.Ceiling(game.Boost)+"s":"打字掉土",199,299,15,0xffe7b0);
 }else if(game.Phase==Stage.Ready){
 Txt(g,"换味 · "+Game.Tastes[game.Flavor],107,299,14,White);
 Txt(g,"点火开烤",201,299,15,0xffcb78);
 }else{
 Txt(g,Dishes.Name(game.Flavor,game.Grade),107,299,14,White);Txt(g,"再来一窑",200,299,15,0xffca77);
 string s=(First?"新菜！":"")+Game.Quality[game.Grade]+(streak>1?" · "+streak+" 连香":"");
 int w=36+s.Length*12;wood(g,120-w/2,134,w,28,false);Txt(g,s,120,148,12,0xffdf8c);}
 stamp(g,247,285,48,29,"图鉴");
 }
 public void Paint(Graphics g,float scale){
 g.ResetTransform();g.Clear(Color.Transparent);g.ScaleTransform(scale,scale);
 g.SmoothingMode=SmoothingMode.AntiAlias;g.InterpolationMode=InterpolationMode.Bilinear;
 g.PixelOffsetMode=PixelOffsetMode.HighQuality;g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
 if(Book){drawBook(g);return;}
 Base(g,scale);
 if(Placed>=17&&game.Phase!=Stage.Done)fire(g);
 foreach(var p in flights){
 float s=p.age/p.life,x=p.u+(p.x-p.u)*s,y=p.v+(p.y-p.v)*s-29*Sin(s*pi);
 icon(g,"mud"+p.col,x,y,1.51f-.49f*s, -10+44*s);}
 if(Dragging){
 float z=Placed<7?156:Placed<13?124:91;
 using(var p=new Pen(C(Over?0x8afb94:0xffe7af),3)){p.DashPattern=new float[]{2,2};p.DashOffset=(float)(-T*9%4);g.DrawEllipse(p,27,z,186,249-z);}
 wood(g,62,(int)z-35,116,29);Txt(g,Over?"松手砌这块":"拖到这里",120,z-21,13,White);}
 chicken(g);
 if(game.Phase==Stage.Done){
 float k=(float)Math.Min(1,reward*3.3);
 icon(g,"food"+(game.Flavor*4+game.Grade),120,211+14*(1-k),.35f+k*.76f+.21f*Sin(pi*k),-15*(1-k));
 }
 sparks(g);ui(g);
 }
}
}
