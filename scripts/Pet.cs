using System;
using System.IO;
using System.Diagnostics;
using System.Globalization;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using System.Windows.Input;
using System.Windows.Controls;
using Forms=System.Windows.Forms;
using DC=System.Windows.Media.DrawingContext;

public class Rig {
 public string title, gazeMask, blinkMask; public int[] head,joy,body,arm,spirit,face,neck,root,tip,shoulder;
 public string motif,facesSheet,companionName;
 public int pawWidth=108;
 public string pawCover,bodyMask;
 public string[] previewColors;
 public double pawJoint=.70;
 public Ornament[] accessories;
 public string anatomy; public int[] mark; public int[][] hands,props; public int[][] gaze,expressions;public string[] palette;
 public static Stream Resource(string name){return typeof(Rig).Assembly.GetManifestResourceStream(name);}
 public static Rig Load(){
  using(var r=new StreamReader(Resource("rig")))return new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<Rig>(r.ReadToEnd());
 }
}
public partial class Pet : FrameworkElement {
 public Rig cfg=Rig.Load();
 public bool simple,paused; public int skin;
 public double t, mx, my, heat, lastMouse=-20, lastHit=-20, wink=-20, wheel=-20, lastActivity;
 public int mb;
 enum Face { Smile, Laugh, Focus, Amazed, Pout, Sleep }
 Face mood;
 BitmapSource[] extra;
 double amazedUntil, focusUntil, poutUntil, lastErase=-20, lastClick=-20;
 double tilt,lift,doze,accentTime=-20;
 int erases;
 public bool Expressive { get{return extra!=null;} }
 Face Mood(){
  if(paused)return Face.Smile;
  if(t-wink<1.00)return Face.Laugh;
  if(extra==null)return Face.Smile;
  if(t<poutUntil)return Face.Pout;
  if(t<amazedUntil)return Face.Amazed;
  if(t<focusUntil)return Face.Focus;
  if(t-lastActivity>15)return Face.Sleep;
  return Face.Smile;
 }
 void HitFace(int code){
  if(code==8||code==46){
   erases=t-lastErase<.67?erases+1:1;lastErase=t;
   if(erases>=2)poutUntil=t+1.10;
  }else erases=0;
  if(code==13)amazedUntil=t+.80;
  if(heat>.48)focusUntil=t+.64;
 }
 public const double W=900,H=754;
 static double Sin(double n){return Math.Sin(n);}
 static double Clamp(double n,double a,double b){return Math.Max(a,Math.Min(b,n));}
 static double Ease(double n,double z,double k){return n+(z-n)*k;}
 public class Key { public int id; public string label; public double x,y,w,down=-20; public bool held,accent; }
 public List<Key> keys=new List<Key>(); public Dictionary<int,Key> map=new Dictionary<int,Key>();
 class Hand { public double push,grip,x,y,tx,ty,hit=-20; public Key key; public Hand(int x,int y){this.x=this.tx=x;this.y=this.ty=y;} }
 // Hand names refer to screen sides. The character faces the viewer.
 Hand left=new Hand(168,619), right=new Hand(614,556);
 double gx,gy,breath,lean,bob,mouseX=165,mouseY=606;
 BitmapSource sheet,head,joy,body,arm,mark;
 Dictionary<string,Brush> inks=new Dictionary<string,Brush>();
 Dictionary<string,Geometry> paths=new Dictionary<string,Geometry>();
 static readonly CultureInfo ci=CultureInfo.InvariantCulture;
 DC d; BitmapSource board; int cached=-1;
 string red,rose,cream,dark,gold,pink;
 public Pet(){
  using(Stream s=Rig.Resource("parts")){sheet=BitmapFrame.Create(s,BitmapCreateOptions.PreservePixelFormat,BitmapCacheOption.OnLoad);sheet.Freeze();}
  VerifyRig();
  head=Part(sheet,cfg.head,"head");body=Torso();if(!Human)arm=Part(sheet,cfg.arm,"arm");Gear();
  if(cfg.expressions!=null){
   var other=cfg.facesSheet=="parts"?sheet:Atlas("faces");
   extra=new BitmapSource[4];
   for(int i=0;i<4;i++)extra[i]=Part(other,cfg.expressions[i],"expressions["+i+"]");
  }
  joy=Part(sheet,cfg.joy,"joy");if(cfg.mark!=null)mark=Part(sheet,cfg.mark,"mark");
  sheet=null; RenderOptions.SetBitmapScalingMode(this,BitmapScalingMode.LowQuality);
  Row(0,"Esc 1 2 3 4 5 6 7 8 9 0 - = ⌫",new int[]{27,49,50,51,52,53,54,55,56,57,48,189,187,8},1,2);
  Row(1,"Tab Q W E R T Y U I O P [ ] \\",new int[]{9,81,87,69,82,84,89,85,73,79,80,219,221,220},1.5,1.5);
  Row(2,"Caps A S D F G H J K L ; ' Enter",new int[]{20,65,83,68,70,71,72,74,75,76,186,222,13},1.8,2.2);
  Row(3,"Shift Z X C V B N M , . / ↑ Del",new int[]{16,90,88,67,86,66,78,77,188,190,191,38,46},2.5,1.5);
  Row(4,"Ctrl ◆ Alt — Alt Fn ← ↓ →",new int[]{17,91,18,32,165,93,37,40,39},1,1);
  map[160]=map[161]=map[16];map[162]=map[163]=map[17];map[164]=map[18];map[92]=map[91];
  for(int j=0;j<10;j++)map[96+j]=map[48+j];
 }
 void Row(int row,string labels,int[] ids,double a,double b){
  // Reverse the logical rows, preserving the wider near edge of the desk.
  int depth=4-row;
  double zoom=1/(1-depth*.038);
  double unit=34*zoom, xx=373-unit*7.5;
  double rowY=550+28*depth*zoom;string[] names=labels.Split(' ');
  for(int i=0;i<ids.Length;i++){
   double u=row==4?new double[]{1.5,1.2,1.3,5.6,1.2,1.2,1,1,1}[i]:i==0?a:i==ids.Length-1?b:1;
   Key key=new Key{id=ids[i],label=names[i],x=W-DX-(xx+unit*u/2)*Scale,y=DY+rowY*Scale,w=u*unit-3,accent=u>1.4||ids[i]==27||ids[i]>=37&&ids[i]<=40};
   xx+=unit*u;keys.Add(key);map[key.id]=key;
  }
 }
 public void Move(double x,double y,int buttons,bool scroll){
  if(paused)return;
  if((buttons&1)!=0&&(mb&1)==0){if(t-lastClick<.36)amazedUntil=t+.73;lastClick=t;}
  mx=Clamp(x,-1,1);my=Clamp(y,-1,1);mb=buttons;lastMouse=lastActivity=t;if(scroll)wheel=t;
 }
 public void Press(int code,bool down){
  if(paused)return;
  Key k;if(!map.TryGetValue(code,out k)){if(!down)return;lastHit=lastActivity=t;heat=Math.Min(1,heat+.13);return;}
  if(!down){k.held=false;return;}if(k.held)return;
  k.held=true;k.down=t;lastHit=lastActivity=t;heat=Math.Min(1,heat+.16);
  HitFace(code);
  Hand h=Assign(k);
  h.key=k;h.hit=t;
 }
 public void Reset(){sampleUntil=0;randomSample=false;foreach(Key k in keys){k.held=false;k.down=-20;} left.hit=right.hit=lastHit=lastMouse=-20;left.key=right.key=null;heat=mx=my=mb=0;erases=0;lastErase=lastClick=wink=-20;amazedUntil=poutUntil=focusUntil=0;lastActivity=t;}
 public void Step(double dt){
  t+=dt;heat*=Math.Exp(-dt*1.42);
  double look=1-Math.Exp(-dt*19),rest=!follow?0:t-lastActivity>14?.24:1;
  gx=Ease(gx,mx*rest,look);gy=Ease(gy,my*rest,look);
  headX=Ease(headX,gx,1-Math.Exp(-dt*7));headY=Ease(headY,gy,1-Math.Exp(-dt*7));
  eyeX=gx;eyeY=gy;
  mouseX=Ease(mouseX,165+mx*29,look);mouseY=Ease(mouseY,606+my*23,look);
  breath=4*Sin(2.65*t); bob=8*Math.Exp(-Math.Abs((t-lastHit-.075)*17))+heat*3*Sin(16*t);
  Face next=t<sampleUntil&&sample>=0?(Face)sample:Mood();
  if(next!=mood){accentTime=t;mood=next;}
  double snap=1-Math.Exp(-dt*11);
  doze=Ease(doze,mood==Face.Sleep?1:0,1-Math.Exp(-dt*3));
  tilt=Ease(tilt,mood==Face.Laugh?-5:mood==Face.Pout?5:mood==Face.Amazed?-3:0,snap);
  lift=Ease(lift,mood==Face.Amazed?-12:mood==Face.Focus?7:mood==Face.Laugh?-6:0,snap);
  UpdateHands(dt);
 }
 Brush B(string s){
  Brush b;if(inks.TryGetValue(s,out b))return b;
  string[] a=s.Split('/');Color c=(Color)ColorConverter.ConvertFromString(a[0]);
  b=a.Length==1?(Brush)new SolidColorBrush(c):new LinearGradientBrush(c,(Color)ColorConverter.ConvertFromString(a[1]),90);
  b.Freeze();inks.Add(s,b);return b;
 }
 Pen P(string c,double w){if(c==null)return null;var pen=new Pen(B(c),w){LineJoin=PenLineJoin.Round,StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round};pen.Freeze();return pen;}
 Geometry G(string s){Geometry g;if(paths.TryGetValue(s,out g))return g;g=Geometry.Parse(s);g.Freeze();paths[s]=g;return g;}
 void F(string path,string fill,string stroke=null,double w=1){d.DrawGeometry(fill==null?null:B(fill),P(stroke,w),G(path));}
 void E(double x,double y,double a,double b,string fill,string stroke=null,double w=1){d.DrawEllipse(fill==null?null:B(fill),P(stroke,w),new Point(x,y),a,b);}
 void R(double x,double y,double a,double b,double r,string fill,string stroke=null,double w=1){d.DrawRoundedRectangle(fill==null?null:B(fill),P(stroke,w),new Rect(x,y,a,b),r,r);}
 void T(double x,double y){d.PushTransform(new TranslateTransform(x,y));}
 void A(double deg){d.PushTransform(new RotateTransform(deg));}
 void S(double x,double y){d.PushTransform(new ScaleTransform(x,y));}
 void Pop(int n=1){while(n-->0)d.Pop();}
 void flower(double x,double y,double r,string fill,string core){
  if(cfg.motif=="paw"){
   E(x,y+r*.3,r*.74,r*.58,fill);for(int j=-1;j<=1;j++)E(x+r*j*.66,y-r*(j==0?.65:.4),r*.28,r*.32,fill);return;
  }
  if(cfg.motif=="heart"){T(x,y);S(r,r);F("M0 1 C-2 -.4 -.6 -1.5 0 -.54 C.6 -1.5 2 -.4 0 1 Z",fill);Pop(2);return;}
  if(cfg.motif!="flower"){star(x,y,r,fill);return;}
  T(x,y);for(int j=0;j<5;j++){A(72*j);E(0,-r*.53,r*.43,r*.51,fill);Pop();}E(0,0,r*.24,r*.24,core);Pop();
 }
 void star(double x,double y,double r,string c){T(x,y);S(r,r);F("M0,-1 Q.14,-.15 .76,0 Q.14,.15 0,1 Q-.14,.15 -.76,0 Q-.14,-.15 0,-1Z",c);Pop(2);}
 void Emblem(double x,double y,double r){
  if(mark==null)flower(x,y,r,rose,cream);
  else{E(x,y,r+1,r+1,gold,dark,1.2);d.PushClip(new EllipseGeometry(new Point(x,y),r,r));d.DrawImage(mark,new Rect(x-r,y-r,2*r,2*r));Pop();}
 }
 void cap(Key k,bool active){
  double a=k.w/2;
  double col=(W-DX-k.x)/Scale, py=(k.y-DY)/Scale;
  T(col,py+(active?3:0));
  double zoom=1+(py-550)*.038/28;
  d.PushTransform(new MatrixTransform(1,0,(col-373)*.00114,.86*zoom*zoom,0,0));
  string top=active?"#FFF5B2/#FF9D4D":k.accent?rose+"/"+red:"#FFFEF8/"+cream;
  R(-a,-12,k.w,30,5,k.accent?dark:"#B48D8C",dark,1.9);
  R(-a,-13,k.w,25,5,top,active?gold:k.accent?red:"#D3A29B",1.6);
  R(-a+3,-11,k.w-6,1.8,.8,"#90FFFFFF");
  // The chassis is reflected horizontally. Reverse the legend vertically too.
  S(1,-1);
  if(k.id==32){
   F("M-82,4 Q-40,0 -18,3 M18,3 Q40,0 82,4",null,gold,1.6);
   Emblem(0,0,10);flower(-31,1,3.5,gold,red);flower(31,1,3.5,gold,red);
  }else{
   var ft=new FormattedText(k.label,ci,FlowDirection.LeftToRight,new Typeface(new FontFamily("Segoe UI"),FontStyles.Normal,FontWeights.Bold,FontStretches.Normal),k.label.Length>1?12:16,B(active?dark:k.accent?"#FFF6D8":dark),1.0);
   d.DrawText(ft,new Point(-ft.Width/2,-ft.Height/2-1));
  }
  Pop(3);
 }
 const double DX=76,DY=95,Scale=.872;
 void desk(){
  T(W-DX,DY);S(-Scale,Scale);
  if(cached!=skin){
   cached=skin;
   var palette=skin==0?cfg.palette:skin==1?new[]{"#593752","#985374","#FAD9DE","#301F38","#FDD184","#FF99B9"}:new[]{"#295768","#428F9F","#CEEDEB","#1E3042","#FFD795","#7FD8CC"};
   red=palette[0];rose=palette[1];cream=palette[2];dark=palette[3];gold=palette[4];pink=palette[5];
   DC keep=d;var plane=new DrawingVisual();using(d=plane.RenderOpen()){
    d.PushTransform(new TranslateTransform(0,-502));
    E(380,710,306,22,"#260E0412");E(748,696,100,18,"#260E0412");
    // Project the mouse mat onto the same desk plane as the keys.
    d.PushTransform(new MatrixTransform(1,0,.39,1,-239,0));
    R(654,528,197,174,42,dark,dark,5);R(654,524,197,170,40,red+"/"+dark,dark,5);
    R(662,532,181,154,36,null,gold,2);
    flower(813,557,15,rose,gold);flower(798,571,7,pink,red);star(699,651,11,gold);
    F("M676,664 Q724,627 733,683 M776,685 Q790,654 837,645 M794,665 Q817,662 828,682",null,"#69FFCAA4",2);
    flower(786,668,12,pink,red);flower(816,660,6,rose,gold);
    Pop();
    F("M88,725 Q46,725 50,702 L94,541 Q97,520 117,520 H630 Q652,520 655,545 L696,699 Q703,725 672,725 Z",red+"/"+dark,dark,6);
    F("M78,711 Q48,711 54,689 L94,535 Q98,519 113,519 H634 Q650,519 654,535 L692,689 Q698,711 671,711 Z",red,dark,4);
    F("M78,705 Q56,705 62,687 L101,536 Q104,525 114,525 H633 Q643,525 647,536 L684,687 Q689,705 669,705Z",dark,gold,3);
    foreach(Key k in keys)cap(k,false);
    for(int i=-1;i<2;i++)star(373+i*24,717,i==0?5:3,gold);
    Pop();
   }
   var rendered=new RenderTargetBitmap(920,235,96,96,PixelFormats.Pbgra32);
   rendered.Render(plane);rendered.Freeze();board=rendered;d=keep;
  }
  d.DrawImage(board,new Rect(0,502,920,235));
  foreach(Key k in keys)if(!simple&&(t-k.down<.155||k.held))cap(k,true);
  Pop(2);T(mouseX,mouseY);
  double size=1+(mouseY-606)*.0012;
  d.PushTransform(new MatrixTransform(size,0,-.33,.87*size,0,0));
  A(184+gx*4);S(1,(mb&3)!=0?.95:1);
  E(0,-9,43,54,"#660E0B20");
  F("M-38,0 C-38,-40 -28,-54 0,-54 C28,-54 38,-40 38,0 C41,32 30,57 0,57 C-30,57 -41,32 -38,0Z",red,dark,4);
  F("M-34,-1 C-34,-36 -24,-50 0,-50 C24,-50 34,-36 34,-1 C37,29 26,48 0,48 C-26,48 -37,29 -34,-1Z","#FFFFFF/"+cream,gold,2);
  F("M0,-51 V-12 M-34,-7 Q0,-16 34,-7",null,red,2);
  R(-5,-39,10,20,4,t-wheel<.25?gold:red,dark,1);
  if((mb&3)!=0)E((mb&1)!=0?-17:17,-26,10,16,gold);
  Emblem(0,23,13);Pop(4);
 }

 double chinX,chinY,turn;
 void character(){
  double bx=447+lean,by=394+breath+bob;
  d.PushClip(new RectangleGeometry(new Rect(0,0,W,570)));
  double sc=565.0/cfg.body[2];
  T(bx,by);A(lean*.055);S(sc,sc);
  d.DrawImage(body,new Rect(cfg.body[0]-cfg.neck[0],cfg.body[1]-cfg.neck[1],cfg.body[2],cfg.body[3]));if(String.IsNullOrWhiteSpace(cfg.pawCover))Wear("body",cfg.body,cfg.neck,sc);Pop(3);
  Pop();Decorations();
  double accent=Math.Max(0,1-(t-accentTime)*2.2);
  double shake=mood==Face.Pout?Sin(24*t)*accent*5:0;
  chinX=bx+headX*14+shake;
  chinY=by+33+headY*7+lift+doze*(11+4*Sin(t*2))-(mood==Face.Amazed?6:0)*accent;
  turn=headX*5+1.9*Sin(t*1.36)+lean*.05+tilt+doze*(6+Sin(t*2));
 }
 void portrait(){
  T(chinX,chinY);A(turn);
  double z=HeadScale();S(z,z);T(-cfg.face[0],-cfg.face[1]);
  Rect rect=new Rect(cfg.head[0],cfg.head[1],cfg.head[2],cfg.head[3]);
  double v=t%3.83;
  int slot=(int)mood;int art=ShuffleActive?slot:binding[slot];
  bool blink=(slot==0&&sampleUntil<t&&Math.Abs(v-2.28)<.077);
  if(!ShuffleActive&&custom[slot]!=null)d.DrawImage(custom[slot],rect);
  else if(art>=2&&extra!=null){
   d.DrawImage(extra[art-2],rect);
   if(art==5&&t-lastActivity>17.1&&!String.IsNullOrEmpty(cfg.blinkMask)){
    d.PushClip(G(cfg.blinkMask));d.DrawImage(head,rect);Pop();
   }
  }else if(art==1)d.DrawImage(joy,rect);
  else if(blink){
   d.DrawImage(joy,rect);
   if(!String.IsNullOrEmpty(cfg.blinkMask)){
    d.PushClip(G(cfg.blinkMask));d.DrawImage(head,rect);Pop();
   }
  }
  else{
   d.DrawImage(head,rect);
   if(cfg.gaze!=null&&!String.IsNullOrEmpty(cfg.gazeMask)){
    d.PushClip(G(cfg.gazeMask));
    foreach(int[] a in cfg.gaze){
     double x=eyeX*a[2]*(Human?.43:.32),y=eyeY*a[3]*(Human?.31:.26);
     E(a[0],a[1],a[2]+3,a[3]+4,"#E9C9C8/#FFF8EE");
     d.PushClip(new EllipseGeometry(new Point(a[0]+x,a[1]+y),a[2]+1,a[3]+2));
     T(x,y);d.DrawImage(head,rect);Pop(2);
    }Pop();
   }
  }
  Wear("head",cfg.head,cfg.face,z);
  Pop(4);
 }
 void FallbackPulse(Key key,double q){
   T(key.x,key.y);S(1+q*.4,1);
   F("M-33,2 C-33,20 33,20 33,2",null,gold,3*(1-q)+.3);Pop(2);
 }
 void reach(Hand h,bool l){
  double s=l?-1:1;
  if(Human)HumanArm(h,l);else Paw(h,l);
  double age=t-h.hit;
  if(age<.32 && !simple&&sparkle){
   double q=age/.32;
   d.PushOpacity(1-q*q);star(h.key.x+36*s+q*s*19,h.key.y-4-40*q,10+4*q,gold);
   FallbackPulse(h.key,q);
   star(h.key.x-35*s,h.key.y-9-21*q,6,pink);Pop();
  }
 }
 public void Paint(DC canvas){
  d=canvas;
  if(cached!=skin){d.PushOpacity(0);desk();d.Pop();}
  character();desk();reach(left,true);reach(right,false);Chest();portrait();
  if(paused){R(680,425,90,56,25,dark,gold,2);R(712,439,8,28,3,cream);R(730,439,8,28,3,cream);}
  d=null;
 }
 protected override void OnRender(DC canvas){Paint(canvas);}
 public void Play(int i){
  double a=i/30.0;
  if(i==0){Reset();wink=-20;}
  if(i<30||i>=169)Move(Math.Sin(a*3.7),-Math.Cos(a*3.7)*.93,i%86<6?1:0,i%95<3);
  else{mx=.39*Sin(a*1.7);my=.64;}
  int[] seq={65,72,83,74,87,75,69,13,32,79,71,73,84,78,67,76,81,80,68,77,83,13,32};
  if(i>=30 && i<168){
   int j=i-30;
   if(j%6==0)Press(seq[j/6],true);
   if(j%6==4)Press(seq[j/6],false);
  }
  if(i==114){skin=1;wink=t;}
  if(i==54)focusUntil=t+.86;
  if(i==150)poutUntil=t+1.1;
  if(i>=207){lastActivity=t-16;amazedUntil=focusUntil=poutUntil=0;}
  if(i==180)skin=2;
  if(i==216)skin=0;
  if(i==239)lastActivity=t;
 }
 public void Save(string file,int size,bool bg,Point? cursor=null){
  DrawingVisual vis=new DrawingVisual();RenderOptions.SetBitmapScalingMode(vis,BitmapScalingMode.HighQuality);using(DC g=vis.RenderOpen()){
   g.PushTransform(new ScaleTransform(size/W,size/W));
   if(bg){
    if(cfg.previewColors==null)g.DrawRectangle(B("#2B1F36/#4A283B"),null,new Rect(0,0,W,H+4));
    else{
     g.DrawRectangle(B(String.Join("/",cfg.previewColors)),null,new Rect(0,0,W,H+4));
     g.DrawEllipse(B("#48FFFFFF"),null,new Point(450,335),314,314);
     g.DrawEllipse(null,P("#98FFFFFF",2),new Point(450,335),329,329);
     g.DrawEllipse(B("#26313A7D"),null,new Point(427,704),342,26);
    }
   }
   Paint(g);
   if(cursor.HasValue){
    g.PushTransform(new TranslateTransform(cursor.Value.X,cursor.Value.Y));
    g.DrawEllipse(B("#38FFE1B7"),P("#BAFFE1B7",2),new Point(),18,18);
    g.DrawGeometry(B("#FFFAE8"),P("#2F1824",3),G("M0 0 L3 37 12 27 21 43 28 39 19 23 33 22 Z"));g.Pop();
   }
   g.Pop();
  }
  var bmp=new RenderTargetBitmap(size,(int)Math.Ceiling(size*H/W),96,96,PixelFormats.Pbgra32);bmp.Render(vis);
  var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(bmp));using(Stream f=File.Create(file))enc.Save(f);
 }
 public void Check(string dir,bool movie){
  Directory.CreateDirectory(dir);
  using(var stream=File.Create(Path.Combine(dir,"icon.ico"))){
   var v=new DrawingVisual();using(var c=v.RenderOpen())c.DrawImage(head,new Rect(0,12,256,230));
   var bmp=new RenderTargetBitmap(256,256,96,96,PixelFormats.Pbgra32);bmp.Render(v);
   var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(bmp));var bytes=new MemoryStream();enc.Save(bytes);
   using(var writer=new BinaryWriter(stream)){writer.Write(new byte[]{0,0,1,0,1,0,0,0,0,0,1,0,32,0});writer.Write((int)bytes.Length);writer.Write(22);writer.Write(bytes.ToArray());}
  }
  for(int w=0;w<12;w++)Step(.025); Save(Path.Combine(dir,"preview.png"),900,false);
  Save(Path.Combine(dir,"small.png"),360,true);
  if(map[32].y>=map[65].y||map[65].y>=map[27].y||map[65].x<=map[76].x||mouseX>=map[13].x)throw new Exception("Desk orientation");
  foreach(Key k in keys){
   Press(k.id,true);for(int i=0;i<4;i++)Step(1.0/60);
   Hand h=left.hit>right.hit?left:right;
   if(h.key!=k||Math.Abs(h.x-h.tx)>22||Math.Abs(h.y-h.ty)>18||right.x-left.x<87)throw new Exception("Key "+k.label);
   Press(k.id,false);
  }
  Reset();Step(1);
  Press(17,true);Press(75,true);Step(.1);
  if(!map[17].held||!map[75].held)throw new Exception("Chord");
  Reset();paused=true;Press(69,true);Move(.9,.9,1,false);
  if(map[69].held||mx!=0||mb!=0)throw new Exception("Pause");
  paused=false;Move(1,1,1,true);for(int i=0;i<30;i++)Step(.033);
  if(Math.Abs(mouseX-194)>1||Math.Abs(left.x-(Human?182:197))>1||Math.Abs(left.y-(Human?659:648))>1)throw new Exception("Mouse");
  Move(-1,-1,0,false);for(int i=0;i<30;i++)Step(.033);
  if(Math.Abs(mouseX-136)>1||Math.Abs(left.x-(Human?124:139))>1||Math.Abs(left.y-(Human?607:596))>1)throw new Exception("Mouse");
  Reset();Step(1);
  if(Expressive){
   Press(13,true);Step(.03);if(mood!=Face.Amazed)throw new Exception("Return");Press(13,false);
   Press(8,true);Press(8,false);Step(.12);Press(8,true);Press(8,false);Step(.03);
   if(mood!=Face.Pout)throw new Exception("Erase");
   for(int i=0;i<35;i++)Step(.02);
   if(Math.Abs(left.x-mouseX-(Human?-12:3))>1||Math.Abs(right.y-right.ty)>4)throw new Exception("Idle pose");
   Reset();Step(16);if(mood!=Face.Sleep)throw new Exception("Sleep");
   Step(3);Save(Path.Combine(dir,"sleep.png"),450,true);
   for(int i=0;i<5;i++){Press(75,true);Press(75,false);Step(.04);}
   if(mood!=Face.Focus)throw new Exception("Fast typing");
   wink=t;Step(.1);if(mood!=Face.Laugh)throw new Exception("Smile");
  }
  Reset();Step(1);t=0;lastActivity=0;accentTime=-20;
  var observed=new HashSet<Face>();
  for(int i=0;i<240;i++){
   Play(i);Step(1.0/30);
   if(observed.Add(mood)) Save(Path.Combine(dir,"face-"+((int)mood)+".png"),450,true);
   if(movie||i==68||i==11||i==46||i==95||i==117||i==142||i==202) Save(Path.Combine(dir,i.ToString("000")+".png"),movie?720:540,true);
  }
  if(Expressive&&observed.Count!=6)throw new Exception("Missing expressions");
  Reset();Step(1);
  foreach(string seq in new[]{"GH","BN","TY","F "," J","56"}){
   Reset();
   foreach(char key in seq){Press((int)key,true);for(int j=0;j<12;j++){Step(.016);if(right.x-left.x<87)throw new Exception("Crossing hands");}}
  }
  Reset();Step(.5);sample=0;sampleUntil=t+4;
  for(int i=0;i<8;i++){
   double a=i*Math.PI/4,dx=Math.Sin(a),dy=-Math.Cos(a);
   Aim(dx*250,dy*250);Step(.38);
   if(eyeX*dx+eyeY*dy<.93)throw new Exception("Pointer direction");
   if(!movie)Save(Path.Combine(dir,"orbit-"+i+".png"),450,true);
  }
  sampleUntil=0;sample=-1;Reset();Step(1);SetOrnaments(true);
  Save(Path.Combine(dir,"decor.png"),540,true);
  if(!movie){
   ResetOrnaments();
   foreach(int[] pair in new[]{new[]{8,27},new[]{71,72},new[]{78,66}}){
    Reset();Step(.55);Press(pair[0],true);Press(pair[1],true);
    for(int j=0;j<8;j++){
     Step(1.0/60);
     if(right.x-left.x<87)throw new Exception("Overlapping arms");
    }
    Save(Path.Combine(dir,"reach-"+pair[0]+".png"),720,true);
   }
  }
  if(movie){
   Reset();ResetOrnaments();Step(.6);
   for(int i=0;i<120;i++){
    double a=i*Math.PI/60;
    Point cursor=new Point(447+304*Math.Sin(a),325-245*Math.Cos(a));
    Point at=Eyes();Aim(cursor.X-at.X,cursor.Y-at.Y);Step(1.0/30);
    Save(Path.Combine(dir,"gaze-"+i.ToString("000")+".png"),540,true,cursor);
   }
  }
  Reset();Step(.1);
  for(int i=0;i<120;i++){
   int old=previousTap;
   Tap();Step(.03);
   if(!ShuffleActive||(int)mood!=sample||sample<0||sample>=(Expressive?6:2)||sample==old)throw new Exception("Tap shuffle");
  }
  Step(1.5);if(ShuffleActive||mood!=Face.Smile)throw new Exception("Tap timeout");
  randomTap=false;Tap();Step(.03);
  if(ShuffleActive||mood!=Face.Laugh)throw new Exception("Fixed tap");
  randomTap=true;
  File.WriteAllText(Path.Combine(dir,"report.txt"),cfg.anatomy+(HasPupils?" | pupil tracking":" | head tracking only")+" | "+String.Join(", ",Array.ConvertAll(ornaments,x=>x.name))+" | "+observed.Count+" expressions, "+keys.Count+" positions OK, desk orientation OK, chord OK, pause OK, mouse motion and click OK, 240 demo steps OK, 8 gaze directions and 6 simultaneous key pairs OK, 120 random taps, timeout and fixed tap OK");
 }
}
public partial class Floating : Window {
 Pet pet; DispatcherTimer timer=new DispatcherTimer(); Stopwatch watch=Stopwatch.StartNew(); double prev;
 Forms.NotifyIcon tray; HwndSource source; bool pass,hidden; double demo=-20;int frame; int buttons;
 const int InputMsg=0xFF;
 [StructLayout(LayoutKind.Sequential)]struct Device{public ushort page,usage;public uint flags;public IntPtr hwnd;}
 [DllImport("user32.dll",SetLastError=true)]static extern bool RegisterRawInputDevices(Device[] d,uint n,uint sz);
 [DllImport("user32.dll")]static extern uint GetRawInputData(IntPtr h,uint cmd,IntPtr data,ref uint size,uint head);
 [DllImport("user32.dll")]static extern int GetWindowLong(IntPtr h,int i);
 [DllImport("user32.dll")]static extern int SetWindowLong(IntPtr h,int i,int v);
 IntPtr handle,buffer=Marshal.AllocHGlobal(512);
 bool Register(bool on){
  Device[] dev=new Device[2];
  for(int i=0;i<2;i++)dev[i]=new Device{page=1,usage=(ushort)(i==0?6:2),flags=on?0x100u:1u,hwnd=on?handle:IntPtr.Zero};
  return RegisterRawInputDevices(dev,2,(uint)Marshal.SizeOf(typeof(Device)));
 }
 IntPtr Input(IntPtr h,int msg,IntPtr wp,IntPtr lp,ref bool handled){
  if(msg==InputMsg&&!pet.paused&&!hidden&&savedTheme<0){
   uint sz=512;int off=8+2*IntPtr.Size;
   if(GetRawInputData(lp,0x10000003,buffer,ref sz,(uint)off)==uint.MaxValue)return IntPtr.Zero;
   DecodeInput(off);
  }
  return IntPtr.Zero;
 }
 void DecodeInput(int off){
   int type=Marshal.ReadInt32(buffer);
   if(type==1){
    int id=Marshal.ReadInt16(buffer,off+6);int flags=Marshal.ReadInt16(buffer,off+2);
    if(id==18&&(flags&2)!=0)id=165;
    pet.Press(id,(flags&1)==0);
   }else if(type==0){
    int f=Marshal.ReadInt16(buffer,off+4);
    if((f&1)!=0)buttons|=1;if((f&2)!=0)buttons&=~1;
    if((f&4)!=0)buttons|=2;if((f&8)!=0)buttons&=~2;
    pending=true;mouseFlags|=f;
    if((f&0xC0F)!=0)ReadPointer();
   }
   Wake();
 }
 bool pending;
 int mouseFlags;
 void ReadPointer(){
  if(!pending||pet.paused||hidden||!pet.IsVisible)return;
  pending=false;
  var p=Forms.Cursor.Position;
  Point mouse=pet.PointFromScreen(new Point(p.X,p.Y));
  Point eye=pet.Eyes();
  pet.Move(0,0,buttons,(mouseFlags&0xC00)!=0);
  pet.Aim(mouse.X-eye.X,mouse.Y-eye.Y);
  mouseFlags=0;
 }
 void Wake(){
  if(!timer.IsEnabled||timer.Interval.TotalMilliseconds<=(eco?36:21))return;
  timer.Interval=TimeSpan.FromMilliseconds(eco?36:20);
  timer.Stop();timer.Start();
 }
 void CheckDecoder(){
  int off=8+2*IntPtr.Size;
  Marshal.WriteInt32(buffer,1);Marshal.WriteInt16(buffer,off+6,65);Marshal.WriteInt16(buffer,off+2,0);DecodeInput(off);
  if(!pet.map[65].held)throw new Exception("raw down");
  Marshal.WriteInt16(buffer,off+2,1);DecodeInput(off);
  if(pet.map[65].held)throw new Exception("raw up");
  Marshal.WriteInt32(buffer,0);Marshal.WriteInt16(buffer,off+4,1);DecodeInput(off);
  if(pet.mb!=1)throw new Exception("raw left");
  Marshal.WriteInt16(buffer,off+4,2);DecodeInput(off);
  if(pet.mb!=0)throw new Exception("raw release");
  Pause(true);Pause(false);
 }
 void ResizePet(double value){
  double x=Left+Width/2,y=Top+Height;
  Rect r=SystemParameters.WorkArea;
  Width=Math.Min(r.Width,Math.Max(180,Math.Min(Math.Min(960,r.Height*Pet.W/Pet.H),value)));Height=Width*Pet.H/Pet.W;
  Left=Math.Max(r.Left,Math.Min(x-Width/2,r.Right-Width));Top=Math.Max(r.Top,Math.Min(r.Bottom,y)-Height); pending=true;SavePrefs();if(studio!=null)Redraw(false);
 }
 void ApplyWindowFlags(){int v=GetWindowLong(handle,-20);SetWindowLong(handle,-20,(pass?v|32:v&~32)|0x08000080);}
 void Pause(bool value){pet.Reset();pet.paused=value;buttons=0;Register(!value&&!hidden);FinishDemo();pending=true;}
 void ShowPet(){hidden=!hidden;if(hidden)Hide();else Show();pet.Reset();buttons=0;FinishDemo();pending=true;Register(!hidden&&!pet.paused);}
 int savedTheme=-1;
 void FinishDemo(){
  if(savedTheme>=0){pet.skin=savedTheme;savedTheme=-1;pet.Reset();pending=true;if(skinRefresh!=null)skinRefresh();}
  demo=-20;
 }
 void BeginDemo(){
  if(hidden)ShowPet();Pause(false);pet.sampleUntil=0;savedTheme=pet.skin;demo=pet.t;frame=0;Wake();
 }
 public Floating(bool test,bool autoplay){
  pet=new Pet{Width=Pet.W,Height=Pet.H};
  Content=new Viewbox{Stretch=Stretch.Fill,Child=pet};
  ui=new PetTheme(pet.cfg.palette);
  ReadPrefs(test||autoplay);Title=pet.cfg.title+"  ·  键鼠桌宠";Width=desired;Height=Width*Pet.H/Pet.W;WindowStyle=WindowStyle.None;
  WindowStartupLocation=WindowStartupLocation.Manual;ResizeMode=ResizeMode.NoResize;AllowsTransparency=true;
  ShowActivated=false;ShowInTaskbar=false;Background=Brushes.Transparent;Topmost=true;
  var wa=SystemParameters.WorkArea;Left=wa.Right-Width-18;Top=wa.Bottom-Height-8;
  LocationChanged+=delegate{pending=true;};
  MouseLeftButtonDown+=delegate(object o,MouseButtonEventArgs e){
   if(e.ClickCount==2){
    e.Handled=true;
    Dispatcher.BeginInvoke(DispatcherPriority.Background,new Action(OpenStudio));
    return;
   }
   if(e.ClickCount!=1||e.LeftButton!=MouseButtonState.Pressed)return;
   double x=Left,y=Top;
   DragMove();
   if(Math.Abs(Left-x)<SystemParameters.MinimumHorizontalDragDistance&&Math.Abs(Top-y)<SystemParameters.MinimumVerticalDragDistance){
    if(savedTheme>=0)FinishDemo();
    pet.Tap();Wake();
   }
  };
  MouseRightButtonUp+=delegate(object o,MouseButtonEventArgs e){e.Handled=true;RequestMenu();};
  MouseWheel+=delegate(object o,MouseWheelEventArgs e){ResizePet(Width*(e.Delta>0?1.08:1/1.08));};
  SourceInitialized+=delegate{
   handle=new WindowInteropHelper(this).Handle;source=HwndSource.FromHwnd(handle);source.AddHook(Input);ApplyWindowFlags();
   if(!Register(true))throw new Exception("Windows 无法连接键盘或鼠标。");
   {
    tray=new Forms.NotifyIcon(); tray.Icon=System.Drawing.Icon.ExtractAssociatedIcon(System.Reflection.Assembly.GetExecutingAssembly().Location);
    tray.Text="右键打开快捷菜单 · 双击桌宠打开管理台";tray.MouseClick+=delegate(object o,Forms.MouseEventArgs e){if(e.Button==Forms.MouseButtons.Right)RequestMenu();else if(pass){pass=false;ApplyWindowFlags();}else ShowPet();};tray.Visible=true;
   }
  };
  Closed+=delegate{if(quick!=null)quick.IsOpen=false;if(studio!=null)studio.Close();timer.Stop();Register(false);source.RemoveHook(Input);Marshal.FreeHGlobal(buffer);if(tray!=null){tray.Visible=false;tray.Dispose();}};
  Loaded+=delegate{
   if(test)CheckDecoder();
   pending=!test&&!autoplay;
   if(panelFile!=null){OpenStudio();pet.SetOrnaments(true);Redraw(false);}
   if(autoplay||test)demo=0;
   prev=watch.Elapsed.TotalSeconds;
   timer.Tick+=delegate{
    double tm=watch.Elapsed.TotalSeconds,dt=tm-prev;prev=tm;
    if(panelFile!=null&&studio!=null&&tm>1){
     var surface=(FrameworkElement)studio.Content;surface.UpdateLayout();
     var pic=new RenderTargetBitmap((int)surface.ActualWidth,(int)surface.ActualHeight,96,96,PixelFormats.Pbgra32);
     pic.Render(surface);WritePng(pic,panelFile);CheckStudio();studio.Close();RequestMenu();
    }
    if(panelFile!=null&&studio==null&&quick!=null&&tm>1.65){CaptureMenu(panelFile);panelFile=null;ShowPet();testPhase=1;}
    if(testPhase==1&&tm>1.96){RequestMenu();testPhase=2;}
    else if(testPhase==2&&tm>2.28){if(quick==null||!quick.IsOpen)throw new Exception("Tray menu failed");quick.IsOpen=false;ShowPet();testPhase=3;}
    if(test&&tm>2.6&&(hidden||panelFile!=null))throw new Exception("Menu test did not finish");
    if(test&&tm>2.6){Close();return;}if(hidden){timer.Interval=TimeSpan.FromMilliseconds(200);return;}
    if(pet.t-demo<8&&frame<240){int target=(int)((pet.t-demo)*30);while(frame<=target&&frame<240)pet.Play(frame++);}
    if(savedTheme>=0&&pet.t-demo>=8)FinishDemo();
    if(savedTheme<0&&pet.t-demo>=8)ReadPointer();
    pet.Step(dt);pet.InvalidateVisual();
    int ms=pet.paused?240:pet.t-demo<8||pet.t-pet.lastActivity<.65||pet.t<pet.sampleUntil?20:pet.t-pet.lastActivity<2?42:pet.t-pet.lastActivity<15?90:155;
    if(eco)ms=Math.Max(ms,pet.t-pet.lastActivity<1?36:160);
    if(timer.Interval.TotalMilliseconds!=ms)timer.Interval=TimeSpan.FromMilliseconds(ms);
   };timer.Interval=TimeSpan.FromMilliseconds(17);timer.Start();
  };
 }
 int testPhase;
 static string panelFile;
 [STAThread]public static int Main(string[] args){
  try{
   if(args.Length==1&&args[0]=="--validate"){new Pet();return 0;}
   if(args.Length>=2&&(args[0]=="--preview"||args[0]=="--movie")){new Pet().Check(args[1],args[0]=="--movie");return 0;}
   bool test=args.Length>0&&args[0]=="--smoke";
   if(test&&args.Length>1)panelFile=args[1];
   RenderOptions.ProcessRenderMode=RenderMode.SoftwareOnly;
   bool first;
   using(var instance=new System.Threading.Mutex(true,"Local\\YTDeskPet-"+typeof(Floating).Assembly.ManifestModule.ModuleVersionId.ToString(),out first)){
    if(!first&&!test)return 0;
    var app=new Application();return app.Run(new Floating(test,args.Length>0&&args[0]=="--demo"));
   }
  }catch(Exception e){if(args.Length>0){using(var err=new StreamWriter(Console.OpenStandardError(),new System.Text.UTF8Encoding(false)))err.WriteLine(e.GetBaseException().Message);}else MessageBox.Show(e.Message,"桌宠");return 1;}
 }
}
