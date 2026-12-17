using System;
namespace Clay {
public enum Stage { Build, Ready, Cook, Done }
public sealed class Game {
 public int Count,Flavor,Grade;
 public Stage Phase;
 public double Heat,Left,Good,Boost,Hot;
 public double Low {get{return Flavor==0?38:Flavor==1?44:54;}}
 public double High {get{return Flavor==2?78:72;}}
 public static readonly string[] Tastes={"盐焗","蜜汁","麻辣"};
 public static readonly string[] Quality={"炭烤","家常","上等","传说"};
 readonly Random rand;
 int need=1;
 public Game(int seed){rand=new Random(seed);}
 public void Restore(int count,int flavor){
 Count=Math.Max(0,Math.Min(20,count));Flavor=Math.Max(0,Math.Min(2,flavor));
 Phase=Count==20?Stage.Ready:Stage.Build;Heat=Boost=Hot=Good=Left=0;need=1;
 }
 public bool Key(){
 if(Phase==Stage.Build && --need<=0){need=Boost>0?rand.Next(1,3):rand.Next(2,6);return true;}
 else if(Phase==Stage.Cook)Heat=Math.Min(100,Heat+1.65);
 return false;
 }
 public bool Place(bool dragged,bool overSite){
 if(!dragged||!overSite||Phase!=Stage.Build||Count>=20)return false;
 if(++Count==20){Boost=0;Phase=Stage.Ready;}
 return true;
 }
 public void Kiln(){
 switch(Phase){
 case Stage.Build:break;
 case Stage.Ready:Heat=(Low+High)*.5;Left=12;Good=Hot=0;Phase=Stage.Cook;break;
 case Stage.Cook:Heat=Math.Min(100,Heat+10);break;
 case Stage.Done:Restore(0,Flavor);break;
 }}
 public void Pet(){
 if(Phase==Stage.Build){Boost=6;need=1;}
 else if(Phase==Stage.Ready)Flavor=(Flavor+1)%3;
 else if(Phase==Stage.Cook)Heat=Math.Max(0,Heat-12);
 }
 public void Step(double dt){
 if(dt<=0 || double.IsNaN(dt))return;
 Boost=Math.Max(0,Boost-dt);
 if(Phase!=Stage.Cook)return;
 double span=Math.Min(dt,Left),rate=5+Flavor*1.2;
 double after=Math.Max(0,Heat-rate*span);
 Good+=Math.Max(0,Math.Min(Heat,High)-Math.Max(after,Low))/rate;
 Hot+=Math.Max(0,Heat-Math.Max(after,High))/rate;
 Heat=after;Left-=span;
 if(Left<.00001){Left=0;Phase=Stage.Done;Grade=Hot>=3-1e-6?0:Good>=10-1e-6?3:Good>=6-1e-6?2:1;}
 }
}
public static class RuleTest {
 static void Check(bool ok,string msg){if(!ok)throw new Exception(msg);}
 public static void Run(){
 var a=new Album();
 for(int seed=0;seed<50;seed++){
 var g=new Game(seed);Check(g.Key(),"首按掉土");g.Pet();Check(g.Boost==6,"加速");
 int generated=0;for(int i=0;i<500;i++){if(g.Key())generated++;g.Kiln();g.Step(.08);}
 Check(generated>100&&generated<240&&g.Count==0,"禁止自动搭窑");
 Check(!g.Place(false,true)&&!g.Place(true,false)&&g.Count==0,"误操作");
 for(int i=0;i<20;i++)Check(g.Place(true,true)&&g.Count==i+1,"手放");
 Check(!g.Place(true,true)&&g.Phase==Stage.Ready,"已满");g.Key();Check(g.Phase==Stage.Ready,"禁止自动点火");
 for(int f=0;f<3;f++){
 g.Restore(20,f);g.Pet();Check(g.Flavor==(f+1)%3,"选味");
 for(int strategy=0;strategy<4;strategy++){
 g.Restore(20,f);g.Kiln();g.Kiln();double h=g.Heat;g.Pet();Check(g.Heat<h,"降温");
 for(int i=0;i<751&&g.Phase==Stage.Cook;i++){
 if(strategy==0)g.Kiln();
 if((strategy==3 || (strategy==2 && g.Left>6.25)) && g.Heat<g.Low+2)g.Kiln();
 g.Step(.016);Check(g.Heat>=0&&g.Heat<=100,"温度限幅");
 }
 Check(g.Phase==Stage.Done&&g.Grade==strategy,"结算 "+f+" "+strategy+" "+g.Good);
 Check(a.Add(f,g.Grade)==(seed==0),"图鉴");g.Kiln();Check(g.Count==0&&g.Phase==Stage.Build,"复位");
 }}}
 var b=new Album();b.Unpack(a.Pack());Check(b.Total==600&&b.Unlocked==12,"重读存档");
 b.Unpack("bad,-1,3"); Check(b.Total==3,"损坏兼容");
 }
}
}
