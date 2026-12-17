using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Text;
using System.Reflection;
using System.Globalization;
namespace Clay {
internal static class Win {
 [StructLayout(LayoutKind.Sequential)]internal struct Header {public int size,width,height;public short planes,bpp;public int compression,sizeImage,x,y,used,important;}
 [StructLayout(LayoutKind.Sequential,Pack=1)]internal struct Blend {public byte op,flags,alpha,format;}
 [StructLayout(LayoutKind.Sequential)]internal struct Input {public ushort page,usage;public uint flags;public IntPtr target;}
 [DllImport("user32.dll")]internal static extern bool SetProcessDPIAware();
 [DllImport("user32.dll")]internal static extern IntPtr GetDC(IntPtr window);
 [DllImport("user32.dll")]internal static extern int ReleaseDC(IntPtr window,IntPtr dc);
 [DllImport("gdi32.dll")]internal static extern IntPtr CreateCompatibleDC(IntPtr dc);
 [DllImport("gdi32.dll")]internal static extern bool DeleteDC(IntPtr dc);
 [DllImport("gdi32.dll")]internal static extern bool DeleteObject(IntPtr o);
 [DllImport("gdi32.dll")]internal static extern IntPtr SelectObject(IntPtr dc,IntPtr obj);
 [DllImport("gdi32.dll")]internal static extern IntPtr CreateDIBSection(IntPtr dc,ref Header header,uint use,out IntPtr data,IntPtr f,uint offset);
 [DllImport("user32.dll",SetLastError=true)]internal static extern bool UpdateLayeredWindow(IntPtr h,IntPtr dest,ref Point pos,ref Size sz,IntPtr dc,ref Point src,uint key,ref Blend blend,uint flags);
 [DllImport("user32.dll",SetLastError=true)]internal static extern bool RegisterRawInputDevices(ref Input d,uint n,uint size);
 [DllImport("user32.dll")]internal static extern uint GetRawInputData(IntPtr h,uint cmd,IntPtr data,ref uint size,uint head);
 [DllImport("user32.dll")]internal static extern bool SetWindowPos(IntPtr h,IntPtr after,int x,int y,int w,int ht,uint flags);
 internal static bool Listen(IntPtr target,bool enable){
 var r=new Input{page=1,usage=6,flags=enable?0x100u:1u,target=enable?target:IntPtr.Zero};
 return RegisterRawInputDevices(ref r,1,(uint)Marshal.SizeOf(typeof(Input)));
 }
 // Process only the device type and key-break flag in a short-lived raw input packet.
 internal static unsafe bool Press(IntPtr h){
 uint len=64,head=IntPtr.Size==8?24u:16u;byte* b=stackalloc byte[64];
 uint n=GetRawInputData(h,0x10000003,(IntPtr)b,ref len,head);
 bool down=n<=64 && n>=head+4 && *(uint*)b==1 && (b[head+2]&1)==0;
 for(int i=0;i<64;i++)b[i]=0;return down;
 }
}
internal class Layer:Form {
 IntPtr dc,dib,old;Bitmap pixels; Graphics canvas;
 public Layer(){
 FormBorderStyle=FormBorderStyle.None;ShowInTaskbar=false;TopMost=true;
 AutoScaleMode=AutoScaleMode.None;StartPosition=FormStartPosition.Manual;
 Text="窑鸡模拟器 · 三黄母鸡";Cursor=Cursors.Hand;
 }
 protected override CreateParams CreateParams{get{var p=base.CreateParams;p.ExStyle|=0x80000|0x08000000|0x80;return p;}}
 protected override bool ShowWithoutActivation{get{return true;}}
 protected override void WndProc(ref Message m){
 if(m.Msg==0x21){m.Result=(IntPtr)3;return;}
 if(m.Msg==0x14){m.Result=(IntPtr)1;return;}base.WndProc(ref m);
 }
 protected override void OnPaint(PaintEventArgs e){}
 void free(){
 if(canvas!=null){canvas.Dispose();canvas=null;pixels.Dispose();Win.SelectObject(dc,old);Win.DeleteObject(dib);Win.DeleteDC(dc);}
 }
 protected override void Dispose(bool disposing){if(disposing)free();base.Dispose(disposing);}
 internal Graphics Buffer(){
 if(canvas!=null && pixels.Size==Size)return canvas;
 free();dc=Win.CreateCompatibleDC(IntPtr.Zero);
 Win.Header head=new Win.Header{size=40,width=Width,height=-Height,planes=1,bpp=32};
 IntPtr data;dib=Win.CreateDIBSection(dc,ref head,0,out data,IntPtr.Zero,0);
 old=Win.SelectObject(dc,dib);
 pixels=new Bitmap(Width,Height,Width*4,PixelFormat.Format32bppPArgb,data);
 canvas=Graphics.FromImage(pixels);return canvas;
 }
 internal void ShowPixels(){
 canvas.Flush(FlushIntention.Sync);
 var b=new Win.Blend{alpha=255,format=1};Size sz=Size;Point p=Location,o=new Point();
 if(!Win.UpdateLayeredWindow(Handle,IntPtr.Zero,ref p,ref sz,dc,ref o,0,ref b,2))throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
 }
 internal void Raise(){Win.SetWindowPos(Handle,new IntPtr(-1),0,0,0,0,0x13);}
 internal void Snapshot(string file){pixels.Save(file,ImageFormat.Png);}
}
internal sealed class Clod:Layer {
 internal readonly int slot;
 internal readonly Desk app;
 internal bool Held,Air;
 public int type;
 float x,y,startX,startY,targetX,targetY,t,span;
 Point down,orig;
 bool moved;
 internal Clod(Desk host,int i){slot=i;app=host;Text="手拖土块";}
 const int Variants=12;
 internal static int Count {get{return Variants;}}
 internal static void DrawSprite(Graphics g,Trio scene,int type,bool air,bool held,float u){
 var state=g.Save();
 g.InterpolationMode=InterpolationMode.HighQualityBicubic;
 g.SmoothingMode=SmoothingMode.AntiAlias;g.PixelOffsetMode=PixelOffsetMode.HighQuality;
 float roll=(type*17%23-11);
 if(!air&&!held){
 for(int k=0;k<7;k++)using(var b=new SolidBrush(Color.FromArgb(9+k*3,37,19,7)))g.FillEllipse(b,9+k*1.8f,42+k*.35f,45-k*3.6f,10-k*.9f);
 }
 g.TranslateTransform(31,28);
 g.RotateTransform(held?-10:roll+(1-u)*(type%2==0?195:-215));
 float f=held?1.51f:1.36f;
 if(air&&u>.75f){float squish=(float)Math.Sin((u-.75)*Math.PI*4);g.ScaleTransform(1+.036f*squish,1-.047f*squish);}
 g.DrawImage(scene.Art("mud"+type),-23*f,-22*f,46*f,44*f);
 g.Restore(state);
 }
 public void Draw(){
 var g=Buffer();g.ResetTransform();g.Clear(Color.Transparent);g.ScaleTransform(Width/62f,Height/56f);
 DrawSprite(g,app.scene,type,Air,Held,Air?Math.Min(1,t/span):1);
 ShowPixels();
 }
 internal void Fall(Point target,bool fresh){
 Held=false;Air=true;t=0;
 Size=new Size((int)(62*app.Zoom),(int)(56*app.Zoom));
 targetX=target.X;targetY=target.Y;
 var area=app.Area;
 startX=fresh?Math.Max(area.Left,Math.Min(area.Right-Width,target.X+app.rng.Next(-105,106))):Left;
 startY=fresh?area.Top-Height:Top;
 span=fresh?.81f:.32f;
 Location=new Point((int)startX,(int)startY);
 if(!Visible)Show();Raise();Draw();
 }
 internal void Advance(float dt){
 if(!Air||Held||!Visible)return;
 t+=dt;float u=Math.Min(1,t/span),a=Math.Min(1,u/.77f);
 x=startX+(targetX-startX)*(1-(1-a)*(1-a));
 y=startY+(targetY-startY)*a*a-(u>.77?Math.Abs((float)Math.Sin((u-.77)/.23*Math.PI))*15:0);
 if(t>=span){x=targetX;y=targetY;Air=false;}
 Location=new Point((int)x,(int)y);Draw();
 }
 internal void Grab(Point screen){
 if(Held||app.scene.Paused||app.scene.Book||!Visible)return;
 down=screen;orig=Location;moved=false;Held=true;Air=false;Capture=true;Raise();Draw();app.Highlight(true,down);
 }
 internal void Shift(Point pt){
 if(!Held)return;
 int dx=pt.X-down.X,dy=pt.Y-down.Y;if(!moved&&dx*dx+dy*dy<36)return;
 moved=true;Location=new Point(orig.X+dx,orig.Y+dy);app.Highlight(true,pt);
 }
 internal void Drop(Point pt,bool cancel){
 if(!Held)return;
 if(!cancel)Shift(pt);
 Held=false;Capture=false;app.Highlight(false,pt);
 if(!cancel&&moved&&app.TryPlace(pt,type,new Point(Left+Width/2,Top+Height/2))){Hide();app.Recount();return;}
 Fall(app.Landing(slot),false);
 if(!cancel)app.scene.Talk(moved?"偏啦，拖进虚线圈":"按住我拖到窑里");
 }
 protected override void OnMouseDown(MouseEventArgs e){
 if(e.Button==MouseButtons.Left)Grab(Cursor.Position);
 else if(e.Button==MouseButtons.Right)app.ShowMenu(Cursor.Position);}
 protected override void OnMouseMove(MouseEventArgs e){Shift(Cursor.Position);}
 protected override void OnMouseUp(MouseEventArgs e){if(e.Button==MouseButtons.Left)Drop(Cursor.Position,false);}
 protected override void OnMouseCaptureChanged(EventArgs e){base.OnMouseCaptureChanged(e);if(Held&&!Capture)Drop(Cursor.Position,true);}
}
internal sealed class Desk:Layer {
 public readonly Trio scene=new Trio();
 public readonly Random rng=new Random();
 internal readonly Clod[] rocks=new Clod[6];
 readonly System.Windows.Forms.Timer timer=new System.Windows.Forms.Timer();
 readonly Stopwatch clock=Stopwatch.StartNew();
 readonly bool probe;
 readonly string config=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"ClayKilnPet","save-v1.txt");
 bool watch,muted=true,closing,down,drag,dirty=true;
 Point start,basePos;
 double last,lastPaint,lastSave,lastKey=-1;
 int zoomIndex=1;
 float[] zooms={.8f,1f,1.25f,1.5f,1.85f};
 public float Zoom{get{return zooms[zoomIndex];}}
 public Rectangle Area{get{return Screen.FromRectangle(Bounds).WorkingArea;}}
 ContextMenuStrip menu;
 int savedLoose;
 public Desk(bool testing){
 probe=testing;if(probe)config=Path.GetFullPath("probe-save.txt");var area=Screen.PrimaryScreen.WorkingArea;
 for(int i=0;i<6;i++)rocks[i]=new Clod(this,i);
 int count=0,f=0,x=-1,y=-1;bool positioned=false;
 using(var gg=Graphics.FromHwnd(IntPtr.Zero)){if(gg.DpiX>119)zoomIndex=2;if(gg.DpiX>165)zoomIndex=3;}
 if(!probe&&File.Exists(config))try{
 var s=File.ReadAllLines(config);
 count=int.Parse(s[0]);f=int.Parse(s[1]);scene.album.Unpack(s[2]);zoomIndex=Math.Max(0,Math.Min(4,int.Parse(s[3])));scene.Manual=s[4]=="1";
 x=int.Parse(s[5]);y=int.Parse(s[6]);muted=s[7]=="1";savedLoose=Math.Min(6,Math.Max(0,int.Parse(s[8])));scene.Paused=s.Length>9&&s[9]=="1";positioned=true;
 }catch{}
 scene.Begin(count,f);ResizePet();
 if(positioned)foreach(var sc in Screen.AllScreens)if(sc.WorkingArea.Contains(x+Width/2,y+Height/2)){area=sc.WorkingArea;break;}
 Location=Clamp(positioned?new Point(x,y):new Point(area.Right-Width-24,area.Bottom-Height-1),area);
 for(int i=0;i<Clod.Count;i++)scene.Art("mud"+i);
 scene.Talk(scene.Manual?"右键取土，拖入窑里":count<20?"打字掉土，拖来砌窑":"点鸡换味，点窑开火",6);
 timer.Interval=16;timer.Tick+=Tick;
 }
 void ResizePet(){Size=new Size((int)(360*Zoom),(int)(340*Zoom));}
 Point Clamp(Point p,Rectangle a){return new Point(Math.Max(a.Left,Math.Min(a.Right-Width,p.X)),Math.Max(a.Top,Math.Min(a.Bottom-Height,p.Y)));}
 void Save(){
 try{
 string dir=Path.GetDirectoryName(config);Directory.CreateDirectory(dir);string tmp=config+".new";
 File.WriteAllLines(tmp,new[]{(scene.game.Phase==Stage.Done?0:scene.game.Count).ToString(),scene.game.Flavor.ToString(),scene.album.Pack(),zoomIndex.ToString(),scene.Manual?"1":"0",Left.ToString(),Top.ToString(),muted?"1":"0",scene.Loose.ToString(),scene.Paused?"1":"0"});
 if(File.Exists(config))File.Replace(tmp,config,null);else File.Move(tmp,config);
 }catch{scene.Talk("进度暂时存不了");}
 lastSave=clock.Elapsed.TotalSeconds;scene.Changed=false;
 }
 internal void Recount(){
 int n=0;foreach(var r in rocks)if(r.Visible)n++;scene.Loose=n;dirty=true;scene.Changed=true;
 }
 void InputMode(){
 bool use=!scene.Manual&&!scene.Paused&&!scene.Book;
 if(use==watch)return;
 if(Win.Listen(Handle,use))watch=use;
 else if(use){scene.Manual=true;scene.Talk("请右键空投土块",6);}
 }
 internal Point Landing(int slot){
 Rectangle area=Area;float s=Zoom;int dx=(int)(62*s);
 bool left=Left-area.Left>=area.Right-Right;
 int free=left?Left-area.Left:area.Right-Right;
 int cols=Math.Max(1,Math.Min(3,free/dx));
 int x=left?Left-(slot%cols+1)*dx:Right+slot%cols*dx;
 int y=Math.Min(area.Bottom-(int)(61*s),Top+(int)(242*s))-(slot/cols)*(int)(55*s);
 if(free<dx){x=area.Left+slot%3*dx;y=area.Bottom-(1+slot/3)*(int)(56*s);}
 return new Point(Math.Max(area.X,Math.Min(area.Right-dx,x)),Math.Max(area.Top,y));
 }
 internal void Spawn(){
 if(scene.Paused||scene.Book||scene.game.Phase!=Stage.Build||scene.Loose>=6||scene.Loose+scene.game.Count>=20)return;
 List<Clod> pool=new List<Clod>();foreach(var r in rocks)if(!r.Visible)pool.Add(r);
 if(pool.Count==0)return;var rock=pool[rng.Next(pool.Count)];
 var choices=new List<int>(Clod.Count);
 for(int n=0;n<Clod.Count;n++)choices.Add(n);
 foreach(var used in rocks)if(used.Visible)choices.Remove(used.type);
 rock.type=choices[rng.Next(choices.Count)];rock.Fall(Landing(rock.slot),true);Recount();
 if(scene.Loose==1)scene.Talk(scene.Manual?"按住土块拖到窑里":"土来啦，拖到窑里",3);
 if(scene.Loose==6)scene.Talk("仓库爆满！快拖土",3);
 }
 internal void Highlight(bool held,Point p){
 scene.Dragging=held;scene.Over=held&&scene.OnSite((p.X-Left)/Zoom,(p.Y-Top)/Zoom);dirty=true;}
 internal bool TryPlace(Point pos,int kind,Point centre){
 bool res=scene.Release(true,(pos.X-Left)/Zoom,(pos.Y-Top)/Zoom,kind,(centre.X-Left)/Zoom,(centre.Y-Top)/Zoom);
 if(res){Play(scene.game.Count==20?1:0);dirty=true;}
 return res;}
 void Gather(){foreach(var r in rocks)if(r.Visible&&!r.Held)r.Fall(Landing(r.slot),false);}
 void Tap(float x,float y){
 if(scene.Paused){Pause();return;}
 if(scene.Book){if(x>=298&&y<63)ToggleBook();else {int ix=(int)((x-28)/77),iy=(int)((y-60)/72);scene.Inspect=x>=28&&y>=60&&ix<4&&iy<3?iy*4+ix:-1;}dirty=true;return;}
 if(y>=277&&x>=244&&scene.game.Phase!=Stage.Cook){ToggleBook();return;}
 bool bird=y>=277?scene.game.Phase==Stage.Ready&&x<155:scene.IsHen(x,y);
 scene.Poke(bird);dirty=true;
 if(bird)Play(2);
 }
 void Pause(){scene.Paused=!scene.Paused;InputMode();dirty=true;Save();}
 void ToggleBook(){scene.Book=!scene.Book;scene.Inspect=-1;InputMode();dirty=true;}
 void Add(string label,Action run){menu.Items.Add(label,null,delegate{run();dirty=true;});}
 internal void ShowMenu(Point p){
 if(menu!=null)menu.Dispose();
 menu=new ContextMenuStrip();menu.ShowImageMargin=false;
 menu.Font=SystemFonts.MenuFont;
 if(scene.Book)Add("返回小岛",ToggleBook);
 else if(!scene.Paused){
 Add("出品图鉴   "+scene.album.Unlocked+" / 12",ToggleBook);
 if(scene.game.Phase==Stage.Build){
 Add("空投一块土",Spawn);
 Add("召回散落的土块",Gather);}
 }
 if(!scene.Book)Add(scene.Paused?"继续营业":"暂停营业",Pause);
 Add(scene.Manual?"启用打字掉土":"关闭打字掉土",delegate{scene.Manual=!scene.Manual;InputMode();Save();});
 Add(muted?"开启音效":"静音",delegate{muted=!muted;if(!muted)Play(1);Save();});
 var sizes=new ToolStripMenuItem("桌宠大小");menu.Items.Add(sizes);
 for(int i=0;i<zooms.Length;i++){int index=i;var item=new ToolStripMenuItem((int)Math.Round(zooms[i]*100)+"%");item.Checked=zoomIndex==index;
 item.Click+=delegate{var a=Area;int x=Left+Width/2,y=Bottom;zoomIndex=index;ResizePet();Location=Clamp(new Point(x-Width/2,y-Height),a);Gather();dirty=true;Save();};sizes.DropDownItems.Add(item);}
 menu.Items.Add(new ToolStripSeparator());Add("玩法说明",delegate{
 bool prior=scene.Paused;scene.Paused=true;InputMode();
 MessageBox.Show(this,"打字随机掉土，最多堆六块。按住土块拖到虚线圈内松手，每次砌一块。点鸡老板，六秒加速掉土。\n\n砌满二十块，点鸡换口味，点窑开火。十二秒内打字或点窑加热，摸鸡降温。绿区累计六秒上等、十秒传说，过热三秒变焦炭。\n\n开窑后点菜品再来一局。按住小岛拖动，右键能暂停或退出。程序只处理按下信号，不保存键名与文本。","窑鸡模拟器 · 打工鸡开灶",MessageBoxButtons.OK,MessageBoxIcon.Information);
 scene.Paused=prior;InputMode();});
 Add("收摊退出",Close);menu.Show(p);
 }
 protected override void OnMouseDown(MouseEventArgs e){
 if(e.Button==MouseButtons.Right){ShowMenu(Cursor.Position);return;}
 if(e.Button!=MouseButtons.Left)return;
 start=Cursor.Position;basePos=Location;down=true;drag=false;Capture=true;}
 protected override void OnMouseMove(MouseEventArgs e){
 if(!down)return;Point p=Cursor.Position;int x=p.X-start.X,y=p.Y-start.Y;
 if(!drag&&x*x+y*y<36)return;
 drag=true;Location=Clamp(new Point(basePos.X+x,basePos.Y+y),Screen.FromPoint(p).WorkingArea);}
 protected override void OnMouseUp(MouseEventArgs e){
 if(!down||e.Button!=MouseButtons.Left)return;
 down=false;Capture=false;if(!drag)Tap(e.X/Zoom,e.Y/Zoom);else{Gather();Save();}
 }
 protected override void OnMouseCaptureChanged(EventArgs e){base.OnMouseCaptureChanged(e);if(!Capture)down=false;}
 protected override void WndProc(ref Message m){
 if(m.Msg==255&&watch&&!closing&&!probe&&Win.Press(m.LParam)){
 double t=clock.Elapsed.TotalSeconds;
 if(t-lastKey>=.028){lastKey=t;if(scene.Stroke())Spawn();}
 }
 base.WndProc(ref m);
 }
 internal void Render(){scene.Paint(Buffer(),Zoom);ShowPixels();dirty=false;}
 void Tick(object sender,EventArgs e){
 double now=clock.Elapsed.TotalSeconds;double dt=Math.Min(.1,now-last);last=now;
 var p=Cursor.Position;scene.MouseX=(p.X-Left)/Zoom;scene.MouseY=(p.Y-Top)/Zoom;
 Stage old=scene.game.Phase;
 scene.Step(dt);bool motion=false;
 if(!scene.Paused&&!scene.Book)foreach(var r in rocks){if(r.Held){r.Shift(p);if((Control.MouseButtons&MouseButtons.Left)==0)r.Drop(p,false);}if(r.Air){r.Advance((float)dt);motion=true;}}
 if(old!=scene.game.Phase&&scene.game.Phase==Stage.Done){Play(1);Save();}
 if(scene.Changed&&now-lastSave>.65)Save();
 bool active=scene.Active||motion||scene.Dragging;
 if(dirty||(!scene.Paused&&!scene.Book&&(active||now-lastPaint>.055))){Render();lastPaint=now;}
 int period=active?15:scene.Paused||scene.Book?125:32;
 if(timer.Interval!=period)timer.Interval=period;
 }
 protected override void OnShown(EventArgs e){
 base.OnShown(e);Render();InputMode();
 if(probe){BeginInvoke((Action)Probe);return;}
 bool stopped=scene.Paused;scene.Paused=false;
 for(int i=0;i<savedLoose;i++)Spawn();
 scene.Paused=stopped;
 last=clock.Elapsed.TotalSeconds;timer.Start();}
 protected override void OnFormClosed(FormClosedEventArgs e){
 closing=true;timer.Stop();timer.Dispose();
 if(watch)Win.Listen(Handle,false);
 Save();foreach(var r in rocks)r.Dispose();scene.Dispose();if(menu!=null)menu.Dispose();if(player!=null)player.Dispose();base.OnFormClosed(e);
 }
 System.Media.SoundPlayer player;
 void Play(int sound){
 if(muted||probe)return;
 try{
 int n=sound==1?5600:1800;var m=new MemoryStream();var w=new BinaryWriter(m);
 w.Write(Encoding.ASCII.GetBytes("RIFF"));w.Write(36+2*n);w.Write(Encoding.ASCII.GetBytes("WAVEfmt "));w.Write(16);w.Write((short)1);w.Write((short)1);w.Write(22050);w.Write(44100);w.Write((short)2);w.Write((short)16);w.Write(Encoding.ASCII.GetBytes("data"));w.Write(2*n);
 double theta=0;
 for(int i=0;i<n;i++){double t=i/(double)n;
 double freq=sound==0?205-105*t:sound==1?(t<.32?523:t<.64?659:784):680+Math.Sin(t*5)*220;
 theta+=2*Math.PI*freq/22050;
 w.Write((short)(Math.Sin(theta)*Math.Min(1,t*60)*Math.Exp(-3*t)*4000));}
 m.Position=0;if(player!=null)player.Dispose();player=new System.Media.SoundPlayer(m);player.Play();
 }catch{}
 }
 void Probe(){
 var log=new List<string>();
 try{
 Action<bool,string> check=(ok,msg)=>{if(!ok)throw new Exception(msg);log.Add("PASS "+msg);};
 RuleTest.Run();check(watch,"WM_INPUT registered");
 zoomIndex=2;ResizePet();Location=Clamp(Location,Area);
 for(int i=0;i<160;i++)if(scene.Stroke())Spawn();
 check(scene.Loose==6 && scene.game.Count==0,"160 strokes, cap=6, no placement");
 foreach(var b in rocks)b.Advance(1);
 int actual=0;
 foreach(var b in rocks)if(b.Visible)actual++;
 check(actual==6,"six layered windows");
 var kinds=new HashSet<int>();foreach(var item in rocks)kinds.Add(item.type);
 check(kinds.Count==6,"all six soil shapes are different");
 var r=rocks[0]; Point a=new Point(r.Left+r.Width/2,r.Top+r.Height/2);
 Point t=new Point(Left+(int)(120*Zoom),Top+(int)(203*Zoom));
 r.Grab(a);r.Drop(a,false);check(scene.game.Count==0&&r.Visible,"misclick");r.Advance(1);
 r.Grab(a);r.Shift(new Point(Left+20,Top+50));r.Drop(new Point(Left+20,Top+50),false);
 check(scene.game.Count==0&&r.Visible,"miss");r.Advance(1);
 Pause();check(!watch&&!scene.Release(true,120,203),"paused");Pause();
 r.Grab(a);r.Shift(t);Render();Snapshot("active.png");r.Snapshot("piece.png");check(scene.Over&&scene.Dragging,"target feedback");
 r.Drop(t,false);check(scene.Flying==r.type,"same soil on release");scene.Step(.3);Render();check(!r.Visible&&scene.Loose==5&&scene.game.Count==1&&scene.Placed==1,"release +1");
 scene.Poke(false);scene.Poke(true);check(scene.game.Count==1,"click kiln and pet cannot build");
 for(int i=1;i<20;i++){
 Spawn();
 Clod pick=null;foreach(var b in rocks)if(b.Visible){pick=b;break;}
 pick.Advance(1);var p=new Point(pick.Left+18,pick.Top+20);pick.Grab(p);pick.Drop(t,false);scene.Step(.3);}
 check(scene.game.Phase==Stage.Ready&&scene.Loose==0&&scene.Placed==20&&!scene.Release(true,120,191),"manual 20/20");
 Tap(256,170);Tap(120,178);check(scene.game.Phase==Stage.Cook&&scene.game.Flavor==1,"flavor + start");
 for(int i=0;i<750;i++){if(scene.game.Heat<51)Tap(115,178);scene.Step(.016);}
 check(scene.game.Phase==Stage.Done&&scene.game.Grade==3&&scene.album.Total==1,"legendary + album");
 Tap(120,200);check(scene.game.Count==0,"next round");ToggleBook();Render();ToggleBook();
 check(watch,"resume");
 scene.Begin(9,2);Save();scene.Begin(10,2);Save();
 var saved=File.ReadAllLines(config);var read=new Album();read.Unpack(saved[2]);
 check(saved[0]=="10"&&saved[1]=="2"&&read.Total==1,"save + atomic replace + read");
 scene.Manual=true;InputMode();check(!watch,"disable input");
 scene.Manual=false;InputMode();check(watch,"enable input");
 log.Add("all checks passed");
 }catch(Exception exc){log.Add(exc.ToString());Environment.ExitCode=2;}
 finally{File.WriteAllLines("probe.txt",log);Close();}
 }
}
static class Program {
 [STAThread]static void Main(string[] args){
 Win.SetProcessDPIAware();Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
 bool test=args.Length>0&&args[0]=="--probe";
 if(args.Length>0&&args[0]=="--motion"){Motion();return;}
 if(args.Length>0&&args[0]=="--verify"){try{Verify();}catch(Exception ex){File.WriteAllText("verify.log",ex.ToString());Environment.ExitCode=1;}return;}
 bool unique;
 using(var mutex=new Mutex(true,"Local\\ClayPet-3f0a"+(test?"-qa":""),out unique)){
 if(!unique)return;
 Application.Run(new Desk(test));}
 }
 static void Motion(){
 Directory.CreateDirectory("look");
 using(var v=new Trio())using(var b=new Bitmap(540,510,PixelFormat.Format32bppPArgb))using(var g=Graphics.FromImage(b)){
 v.Begin(20,0);v.MouseX=88;v.MouseY=20;
 for(int i=0;i<20;i++)v.Step(.04);
 for(int i=0;i<144;i++){
 double u=i*2*Math.PI/144;v.MouseX=(float)(188-150*Math.Cos(u));v.MouseY=(float)(149-122*Math.Cos(u*2));
 v.Step(1/24.0);v.Paint(g,1.5f);
 var p=new PointF(v.MouseX,v.MouseY);g.TranslateTransform(p.X,p.Y);
 using(var pen=new Pen(Color.FromArgb(255,79,42,12),1.4f)){
 var poly=new PointF[]{new PointF(0,0),new PointF(1,16),new PointF(5,12),new PointF(9,19),new PointF(12,17),new PointF(8,10),new PointF(14,10)};
 g.FillPolygon(Brushes.White,poly);g.DrawPolygon(pen,poly);}
 g.ResetTransform();g.CompositingMode=CompositingMode.SourceOver;
 b.Save("look/p"+i.ToString("000")+".png",ImageFormat.Png);
 }}
 }
 static void GazeQA(){
 using(var sheet=new Bitmap(1350,850))using(var grid=Graphics.FromImage(sheet)){
 grid.Clear(Color.FromArgb(224,216,196));
 for(int row=0;row<2;row++){
 float last=-1;
 for(int i=0;i<3;i++){
 using(var v=new Trio())using(var b=new Bitmap(450,425,PixelFormat.Format32bppPArgb))using(var g=Graphics.FromImage(b)){
 v.Begin(20,0);v.MouseX=row==0?0:560;v.MouseY=108+(i-1)*175;
 for(int n=0;n<60;n++)v.Step(1/60.0);
 v.Paint(g,1.25f);grid.DrawImage(b,new Rectangle(450*i,425*row,450,425),0,0,450,425,GraphicsUnit.Pixel);
 if(i>0&&v.BeakY<=last+9)throw new Exception("beak travel too small");
 if(i==0&&v.BeakY>=v.EyeY||i==2&&v.BeakY<=v.EyeY)throw new Exception("pitch");
 last=v.BeakY;
 }}}
 sheet.Save("pitch.png",ImageFormat.Png);}
 }
 static void ClodQA(){
 using(var v=new Trio())using(var sheet=new Bitmap(960,552,PixelFormat.Format32bppPArgb))using(var gg=Graphics.FromImage(sheet)){
 gg.Clear(Color.FromArgb(234,225,210));
 for(int i=0;i<Clod.Count;i++){
 int x=240*(i%4),y=184*(i/4);var st=gg.Save();
 gg.TranslateTransform(x+120,y+92);
 gg.RotateTransform(i*17%23-11);
 gg.DrawImage(v.Art("mud"+i),-103.5f,-99,207,198);
 gg.Restore(st);
 }
 sheet.Save("土团造型.png",ImageFormat.Png);
 foreach(float zoom in new float[]{.8f,1,1.25f,1.5f,1.85f}){
 using(var im=new Bitmap((int)(62*zoom),(int)(56*zoom),PixelFormat.Format32bppPArgb))using(var g=Graphics.FromImage(im)){
 for(int id=0;id<Clod.Count;id++)for(int step=-2;step<=20;step++){
 g.ResetTransform();g.Clear(Color.Transparent);g.ScaleTransform(im.Width/62f,im.Height/56f);
 Clod.DrawSprite(g,v,id,step>=0,step==-1,Math.Max(0,step/20f));g.Flush();
 if(im.GetPixel(im.Width/2,im.Height/2).A<245)throw new Exception("empty centre");
 for(int j=0;j<im.Width;j++)if(im.GetPixel(j,0).A>10||im.GetPixel(j,im.Height-1).A>10)throw new Exception("clipped y "+id+" "+step+" "+zoom);
 for(int j=0;j<im.Height;j++)if(im.GetPixel(0,j).A>10||im.GetPixel(im.Width-1,j).A>10)throw new Exception("clipped x "+id+" "+step+" "+zoom);
 }}}
 }
 }
 static void Verify(){
 ClodQA();
 RuleTest.Run();GazeTest.Run();GazeQA();var sw=Stopwatch.StartNew();
 using(var sheet=new Bitmap(1440,990))using(var grid=Graphics.FromImage(sheet))using(var v=new Trio()){
 grid.Clear(Color.FromArgb(244,236,210));int[] ids={0,8,20,20,20,20};
 for(int i=0;i<6;i++){
 using(var b=new Bitmap(720,680,PixelFormat.Format32bppPArgb))using(var g=Graphics.FromImage(b)){
 v.Begin(ids[i],1);v.MouseY=i==0?0:i==1?350:100;v.MouseX=i==2?430:0;for(int t=0;t<30;t++)v.Step(.02);v.T=.42+i*.25;v.Book=false;v.Loose=i==1?3:0;
 if(i==0)v.Talk("打字掉土，拖来砌窑");
 if(i==1){v.Talk("按住土块，拖进圈里");v.Dragging=true;v.Over=true;}
 if(i==2){v.Dragging=false;v.Talk("窑搭好啦，点我换味");}
 if(i==3){v.Poke(false);v.Step(.2);}
 if(i==4){v.Poke(false);for(int j=0;j<780;j++){if(v.game.Heat<52&&v.game.Phase==Stage.Cook)v.Poke(false);v.Step(.016);}}
 if(i==5){v.album.Add(0,0);v.album.Add(2,2);v.Book=true;}
 v.Paint(g,2f);if(i==1){g.TranslateTransform(134,161);g.RotateTransform(-12);g.DrawImage(v.Art("mud0"),-34,-33,68,66);}b.Save("stage"+i+".png",ImageFormat.Png);
 grid.DrawImage(b,new Rectangle(i%3*480,i/3*495+18,480,454));
 }}
 sheet.Save("preview.png",ImageFormat.Png);
 v.Book=false;v.Begin(20,2);v.Poke(false);
 using(var b=new Bitmap(450,425,PixelFormat.Format32bppPArgb))using(var g=Graphics.FromImage(b)){
 sw.Restart();for(int i=0;i<180;i++){v.Step(.015);v.Paint(g,1.25f);}sw.Stop();}
 File.WriteAllText("verify.log","12 clods x 5 scales x 23 poses + 600 outcomes + 6 states passed. Paint 180 frames at 125% in "+sw.ElapsedMilliseconds+" ms");}
 }
}
}
