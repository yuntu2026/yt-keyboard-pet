using System;
using System.IO;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

public partial class Pet {
 public bool Human {get{return cfg.anatomy=="human"&&cfg.hands!=null;}}
 public bool sparkle=true,follow=true;
 public int[] binding={0,1,2,3,4,5};
 public BitmapSource[] custom=new BitmapSource[6];
 public int sample=-1;
 public double sampleUntil;
 public BitmapSource Frame(int n){return n==0?head:n==1?joy:extra==null?head:extra[n-2];}
 public BitmapSource Chosen(int n){return custom[n]??Frame(binding[n]);}
 public bool randomTap=true;
 readonly Random reactions=new Random();
 int previousTap=-1;
 bool randomSample;
 public bool ShuffleActive {get{return randomSample&&sampleUntil>t;}}
 public void Tap(){
  lastActivity=t;
  if(!randomTap){
   sampleUntil=0;randomSample=false;wink=t;
  }else{
   int count=Expressive?6:2;
   int current=ShuffleActive?sample:binding[(int)mood];
   int[] options=new int[count];int available=0;
   for(int i=0;i<count;i++)
    if(i!=current&&(count==2||i!=previousTap))options[available++]=i;
   previousTap=sample=options[reactions.Next(available)];
   randomSample=true;sampleUntil=t+1.3;wink=-20;
  }
  InvalidateVisual();
 }
 public void Preview(int n){
  if(n==1&&randomTap){Tap();return;}
  randomSample=false;sample=n;sampleUntil=t+2;InvalidateVisual();
 }
 BitmapSource[] humanArms;
 public string[] labels={"微笑","欢笑","认真","惊讶","鼓腮","打盹"};
 public string[] states={"日常待机","轻点角色","快速打字","按下回车","连续删除","静置休息"};
 public double eyeX,eyeY;
 double headX,headY;
 public void Aim(double dx,double dy){
  // dx/dy are in the unscaled 900 x 754 artboard, with the eye midpoint at the origin.
  double r=Math.Sqrt(dx*dx+dy*dy),f=r>3?Math.Tanh(r/125)/r:0;
  mx=dx*f;my=dy*f;
 }
 public Point Eyes(){
  double cx=0,cy=-88;
  if(cfg.gaze!=null){
   double z=HeadScale();cx=((cfg.gaze[0][0]+cfg.gaze[1][0])*.5-cfg.face[0])*z;
   cy=((cfg.gaze[0][1]+cfg.gaze[1][1])*.5-cfg.face[1])*z;
  }
  double a=turn*Math.PI/180;
  return new Point((chinX==0?447:chinX)+cx*Math.Cos(a)-cy*Math.Sin(a),(chinY==0?(427):chinY)+cy*Math.Cos(a)+cx*Math.Sin(a));
 }
 double HeadScale(){return Math.Min(538.0/cfg.head[2],404.0/Math.Max(1,cfg.face[1]-cfg.head[1]));}
 static BitmapSource Part(BitmapSource src,int[] a,string label="parts"){
  CheckBox(a,src,label);
  var b=new CroppedBitmap(src,new Int32Rect(a[0],a[1],a[2],a[3]));
  var c=new FormatConvertedBitmap(b,PixelFormats.Pbgra32,null,0);
  int stride=a[2]*4;var pixels=new byte[stride*a[3]];c.CopyPixels(pixels,stride,0);
  bool filled=false,clear=false;
  for(int i=3;i<pixels.Length&&(!filled||!clear);i+=4){if(pixels[i]>64)filled=true;if(pixels[i]<20)clear=true;}
  Need(filled,label+" 裁框是空白，请核对坐标。");
  if(label!="mark")Need(clear,label+" 没有透明像素。请用透明背景 PNG，保留部件外少量透明边距。");
  var flat=BitmapSource.Create(a[2],a[3],96,96,PixelFormats.Pbgra32,null,pixels,stride);flat.Freeze();return flat;
 }
 void Decorations(){
  if(sparkle){
   star(95,234-heat*42+13*Sin(t*2),10+4*Sin(t*2),gold);star(150,220-heat*42,6+3*Sin(t*3),rose);
   star(763,275+9*Sin(t*1.4),10+5*Sin(t*2),gold);
  }
  FloatOrnaments();
 }
 // Actual touch-typing columns, from the typist's perspective. Screen-left is her right.
 static bool OnScreenLeft(int code){
  if(code>=65&&code<=90)return "YUIOPHJKLNM".IndexOf((char)code)>=0;
  if(code>=48&&code<=57)return code==48||code>=54;
  switch(code){
   case 8:case 13:case 46:case 186:case 187:case 188:case 189:case 190:case 191:
   case 219:case 220:case 221:case 222:case 165:case 93:case 37:case 38:case 39:case 40:return true;
  }
  return false;
 }
 static int Finger(int code){
  if(code==32||code==18||code==165||code==91)return 0;
  if("4567RTYUF GHJVBNM".IndexOf((char)code)>=0)return 1;
  if("38EIDK".IndexOf((char)code)>=0||code==188)return 2;
  if("29WOSL".IndexOf((char)code)>=0||code==190)return 3;
  return 4;
 }
 Hand Assign(Key k){
  if(k.id==32)return (right.key!=null&&right.key.held&&right.key.id!=32)?left:right;
  return OnScreenLeft(k.id)?left:right;
 }
 void Place(Hand h,bool l,double dt,ref double bend){
  double age=t-h.hit;
  bool typing=t-lastHit<.40&&lastHit>=lastMouse;
  bool key=h.key!=null&&(age<.22||h.key.held)&&(age<.15||!l||mb==0||h.key.held);
  bool mouse=l&&!key&&!typing;
  double sign=l?1:-1;
  int id=key?h.key.id:l?74:70;
  Key dest=map[id];
  int digit=Finger(id);
  double press=key&&(age<.105||h.key.held)?1:0;
  h.push=Ease(h.push,mouse?((mb&3)!=0?1:0):press,1-Math.Exp(-dt*45));
  h.grip=Ease(h.grip,mouse?1:0,1-Math.Exp(-dt*18));
  if(mouse){h.tx=mouseX+(Human?-12:3);h.ty=mouseY+(Human?24:13)+6*h.push;bend-=17;}
  else{
   h.tx=dest.x;h.ty=dest.y+(key?3:-3)+4*h.push;
   if(id==32)h.tx+=l?-39:39;
   if(Human){
    // Wrist target follows a finger, with the entire hand remaining roughly parallel to the keys.
    h.tx-=sign*FingerX[digit];
    h.ty+=FingerY[digit];
   }
   if(!Human){
    // Paws tap in two zones. The precise virtual key still lights up on wide reaches.
    h.tx=l?Clamp(h.tx,228,392):Clamp(h.tx,507,681);
    h.ty=Clamp(h.ty,581,671)-8*(1-h.push);
   }
   if(key)bend+=(h.tx-(l?352:565))*.115;
  }
 }
 void UpdateHands(double dt){
  double bend=0;Place(left,true,dt,ref bend);Place(right,false,dt,ref bend);
  double gap=Human?95:Math.Max(88,cfg.pawWidth*.89), overlap=gap-(right.tx-left.tx);
  if(overlap>0){
   double priority=left.hit>right.hit?.12:right.hit>left.hit?.88:.5;
   left.tx-=overlap*priority;right.tx+=overlap*(1-priority);
  }
  double k=1-Math.Exp(-dt*((t-lastHit<.19)?48:20));
  left.x=Ease(left.x,left.tx,k);left.y=Ease(left.y,left.ty,k);
  right.x=Ease(right.x,right.tx,k);right.y=Ease(right.y,right.ty,k);
  lean=Ease(lean,Clamp(bend,-26,26)+headX*5,1-Math.Exp(-dt*10));
 }
 static readonly double[] FingerX={35,16,0,-14,-27};
 static readonly double[] FingerY={18,2,0,2,8};
 void Chest(){
  if(String.IsNullOrWhiteSpace(cfg.pawCover))return;
  double sc=565.0/cfg.body[2];
  T(447+lean,394+breath+bob);A(lean*.055);S(sc,sc);T(-cfg.neck[0],-cfg.neck[1]);
  d.PushClip(G(cfg.pawCover));
  d.DrawImage(body,new Rect(cfg.body[0],cfg.body[1],cfg.body[2],cfg.body[3]));
  Pop();
  // Pinned collar accessories should remain in front of the collar overlay.
  Pop();Wear("body",cfg.body,cfg.neck,sc);Pop(3);
 }
 static Brush FadeShoulder(){
  var brush=new LinearGradientBrush{StartPoint=new Point(0,0),EndPoint=new Point(0,1)};
  brush.GradientStops.Add(new GradientStop(Colors.Transparent,0));
  brush.GradientStops.Add(new GradientStop(Colors.Transparent,.11));
  brush.GradientStops.Add(new GradientStop(Colors.Black,.34));
  brush.Freeze();return brush;
 }
 static readonly Brush Fur=FadeShoulder();
 void Paw(Hand h,bool leftSide){
  double side=leftSide?-1:1;
  double sx=447+lean+side*cfg.shoulder[0],sy=394+breath+bob+cfg.shoulder[1];
  double dx=h.x-sx,dy=Math.Max(90,h.y-sy);
  double ax=cfg.tip[0]-cfg.root[0],ay=cfg.tip[1]-cfg.root[1];
  double extent=Math.Sqrt(ax*ax+ay*ay), joint=(1-cfg.pawJoint)*extent;
  double rest=Math.Atan2(-side*ax,ay)*180/Math.PI;
  double turn=Clamp(Math.Atan2(dx,dy)*.32,-.23,.23);
  double reach=dx*Math.Sin(turn)+dy*Math.Cos(turn), shift=dx*Math.Cos(turn)-dy*Math.Sin(turn);
  double width=cfg.pawWidth*(1+.045*h.push),unit=width/cfg.arm[2];
  double foot=Clamp(joint*unit,reach*.21,reach*.40)*(1-.065*h.push);
  double up=(reach-foot)/(extent-joint);
  var r=new Rect(cfg.arm[0]-cfg.tip[0],cfg.arm[1]-cfg.tip[1],cfg.arm[2],cfg.arm[3]);
  E(h.x,h.y+1,width*.39,9,"#44200B16");
  T(h.x,h.y);A(-turn*180/Math.PI);
  // One seam, shared by a shoulder anchored under the collar and a paw that stays flat.
  d.PushClip(new RectangleGeometry(new Rect(-600,-600,1200,600-foot+.55)));
  T(0,-foot);d.PushTransform(new MatrixTransform(unit,0,shift/(extent-joint),up,0,0));
  T(0,joint);A(rest);S(-side,1);
  d.PushOpacityMask(Fur);d.DrawImage(arm,r);Pop(7);
  d.PushClip(new RectangleGeometry(new Rect(-600,-foot-.55,1200,600)));
  S(unit,foot/joint);A(rest);S(-side,1);
  d.DrawImage(arm,r);Pop(6);
 }
 void HumanArm(Hand h,bool l){
  double sign=l?1:-1;
  double sx=447+lean-sign*cfg.shoulder[0],sy=394+breath+bob+cfg.shoulder[1];
  double dx=h.x-sx,dy=h.y-sy;
  double rot=Clamp(Math.Atan2(-dx,dy)*180/Math.PI-sign*3,-30,30)+h.grip*8;
  double len=Clamp(Math.Sqrt(dx*dx+dy*dy),140,209);
  bool grip=l&&h.grip>.55;
  var pic=humanArms[grip?1:0];
  double w=104-4*h.grip;
  E(h.x+2,h.y-5,40,11,"#29200B16");E(h.x,h.y-5,30,6,"#4F290916");
  if(!String.IsNullOrWhiteSpace(cfg.pawCover)){
   // A cape covers the shoulder. Keep the fingers and cuff at one scale,
   // extending only the fabric above the cuff when reaching the far row.
   double angle=Clamp(Math.Atan2(-dx,dy)*180/Math.PI,-39,39);
   double rad=angle*Math.PI/180;
   double reach=dy*Math.Cos(rad)-dx*Math.Sin(rad);
   double drift=dx*Math.Cos(rad)+dy*Math.Sin(rad);
   double cuff=Clamp(reach*.62,91,110);
   double stretch=Math.Max(.45,(reach-cuff)/80);
   var r=new Rect(-w*(grip?.38:.41),-cuff-80,w,cuff+86);
   T(h.x,h.y);A(angle);
   d.PushClip(new RectangleGeometry(new Rect(-500,-600,1000,600-cuff+.5)));
   T(0,-cuff);d.PushTransform(new MatrixTransform(sign,0,(drift+sign*w*(grip?.12:.09))/80,stretch,0,0));T(0,cuff);
   d.DrawImage(pic,r);Pop(4);
   d.PushClip(new RectangleGeometry(new Rect(-500,-cuff-.5,1000,600)));
   S(sign,1);d.DrawImage(pic,r);Pop(4);
   return;
  }
  T(h.x,h.y);A(rot);S(sign,1);
  d.DrawImage(pic,new Rect(-w*(grip?.38:.41),-len*.963,w,len));
  Pop(3);
 }

}
