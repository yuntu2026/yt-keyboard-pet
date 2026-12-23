using System;
using System.IO;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

public sealed class Ornament {
 public string name,mode,sheet="props";
 public int[] rect;
 public double x,y,width,angle;
 public bool enabled;
 internal BitmapSource art;
 internal bool visible;
}

public partial class Pet {
 public Ornament[] ornaments;
 public bool HasPupils {get{return cfg.gaze!=null&&!String.IsNullOrWhiteSpace(cfg.gazeMask);}}
 public void SetOrnaments(bool active){foreach(var a in ornaments)a.visible=active;}
 public void ResetOrnaments(){foreach(var a in ornaments)a.visible=a.enabled;}
 public bool FirstToggle {
  get{return ornaments.Length==0?sparkle:ornaments[0].visible;}
  set{if(ornaments.Length==0)sparkle=value;else ornaments[0].visible=value;}
 }
 static void Need(bool ok,string message){if(!ok)throw new InvalidDataException(message);}
 static BitmapSource Atlas(string id){
  using(var f=Rig.Resource(id)){
   Need(f!=null,"缺少 "+id+".png，请补齐对应图集或移除该项配置。");
   var img=BitmapFrame.Create(f,BitmapCreateOptions.PreservePixelFormat,BitmapCacheOption.OnLoad);
   img.Freeze();return img;
  }
 }
 static void CheckBox(int[] r,BitmapSource s,string name){
  Need(r!=null&&r.Length==4&&r[0]>=0&&r[1]>=0&&r[2]>0&&r[3]>0&&r[2]<=s.PixelWidth-r[0]&&r[3]<=s.PixelHeight-r[1],
   name+" 必须是图集内的 [左,上,宽,高]，图集尺寸 "+s.PixelWidth+" × "+s.PixelHeight);
 }
 static void Anchor(int[] p,int[] box,string name){
  Need(p!=null&&p.Length==2&&p[0]>=box[0]&&p[0]<box[0]+box[2]&&p[1]>=box[1]&&p[1]<box[1]+box[3],name+" 需要位于对应部件框内。");
 }
 // Apply the silhouette once, in atlas coordinates. Both the back layer
 // and the foreground collar then use the same sleeve-free bitmap.
 BitmapSource Torso(){
  var src=Part(sheet,cfg.body,"body");
  if(String.IsNullOrWhiteSpace(cfg.bodyMask))return src;
  var shape=Geometry.Parse(cfg.bodyMask);
  var box=new Rect(cfg.body[0],cfg.body[1],cfg.body[2],cfg.body[3]);
  Need(!shape.Bounds.IsEmpty&&box.Contains(shape.Bounds)&&shape.GetArea()>0,"bodyMask 必须在 body 裁框内围出保留区域。");
  var visual=new DrawingVisual();
  using(var dc=visual.RenderOpen()){
   dc.PushTransform(new TranslateTransform(-box.X,-box.Y));
   dc.PushClip(shape);
   dc.DrawImage(src,box);
   dc.Pop();dc.Pop();
  }
  var result=new RenderTargetBitmap(src.PixelWidth,src.PixelHeight,96,96,PixelFormats.Pbgra32);
  result.Render(visual);result.Freeze();
  return result;
 }
 void VerifyRig(){
  if(cfg!=null&&cfg.previewColors!=null){
   Need(cfg.previewColors.Length==2,"previewColors 需要两种背景颜色。");
   foreach(string c in cfg.previewColors)Need(c!=null&&System.Text.RegularExpressions.Regex.IsMatch(c,"^#[0-9A-Fa-f]{6}$"),"previewColors 颜色应为 #RRGGBB。");
  }
  Need(cfg!=null&&!String.IsNullOrWhiteSpace(cfg.title)&&cfg.title.Length<=64,"rig.json 缺少有效 title。");
  Need(cfg.pawWidth>=65&&cfg.pawWidth<=175,"pawWidth 应在 65 到 175 之间。");
  if(cfg.anatomy=="paw")cfg.anatomy="cat"; // legacy cat projects
  Need(cfg.anatomy=="human"||cfg.anatomy=="cat","anatomy 请选择 Q 版人物 human 或猫猫 cat。");
  CheckBox(cfg.head,sheet,"head");CheckBox(cfg.joy,sheet,"joy");CheckBox(cfg.body,sheet,"body");
  if(cfg.mark!=null)CheckBox(cfg.mark,sheet,"mark");
  Anchor(cfg.face,cfg.head,"face");Anchor(cfg.neck,cfg.body,"neck");
  Need(cfg.shoulder!=null&&cfg.shoulder.Length==2&&cfg.shoulder[0]>0,"请设置 shoulder 为舞台上的肩部偏移。");
  if(cfg.anatomy=="human")Need(cfg.hands!=null&&cfg.hands.Length==2,"human 需要 hands 中的敲键、握鼠两张手部裁框。");
  else Need(cfg.hands==null,"猫猫不应配置人手 hands。");
  if(!String.IsNullOrWhiteSpace(cfg.pawCover)){
   var cover=Geometry.Parse(cfg.pawCover).Bounds;
   Need(!cover.IsEmpty&&new Rect(cfg.body[0],cfg.body[1],cfg.body[2],cfg.body[3]).Contains(cover),"pawCover 应在 body 裁框内。");
  }
  if(cfg.anatomy=="cat"){
   Need(cfg.pawJoint>=.45&&cfg.pawJoint<=.88,"pawJoint 是肩到趾尖之间的比例，建议 0.70。");
   CheckBox(cfg.arm,sheet,"arm");Anchor(cfg.root,cfg.arm,"root");Anchor(cfg.tip,cfg.arm,"tip");
   Need(cfg.tip[1]>cfg.root[1]&&Math.Abs(cfg.tip[0]-cfg.root[0])<=(cfg.tip[1]-cfg.root[1])*.6,"猫前腿图要竖直向下，root 在肩膀，tip 在趾尖，避免爪子横扭。");
  }
  Need(cfg.palette!=null&&cfg.palette.Length==6,"palette 需要 6 种颜色。");
  foreach(string color in cfg.palette)Need(color!=null&&System.Text.RegularExpressions.Regex.IsMatch(color,"^#[0-9A-Fa-f]{6}$"),"palette 颜色应为 #RRGGBB。");
  Need(cfg.motif==null||cfg.motif=="flower"||cfg.motif=="star"||cfg.motif=="paw"||cfg.motif=="heart","motif 支持 star、heart、paw、flower。");
  Need(cfg.expressions==null||cfg.expressions.Length==4,"expressions 需要认真、惊讶、鼓腮和困倦四个裁框。");
  Need(cfg.facesSheet==null||cfg.facesSheet=="parts"||cfg.facesSheet=="faces","facesSheet 只能填 parts 或 faces。");
  Need((cfg.gaze!=null)==!String.IsNullOrWhiteSpace(cfg.gazeMask),"gaze 和 gazeMask 应一起提供或同时省略。");
  if(cfg.gaze!=null){
   Need(cfg.gaze.Length==2,"gaze 需要两个瞳孔。");
   foreach(var v in cfg.gaze){
    Need(v!=null&&v.Length==4&&v[2]>0&&v[3]>0,"gaze 的每只眼睛需要中心坐标和两个正半径。");
    Anchor(new[]{v[0],v[1]},cfg.head,"gaze");
   }
  }
  foreach(var path in new[]{cfg.gazeMask,cfg.blinkMask})if(!String.IsNullOrWhiteSpace(path)){
   var rect=Geometry.Parse(path).Bounds;
   Need(!rect.IsEmpty&&new Rect(cfg.head[0],cfg.head[1],cfg.head[2],cfg.head[3]).Contains(rect),"眼神或嘴部遮罩超出 head 框。");
  }
 }
 // Filter oversized moving sprites once to keep outlines stable at desk size.
 static BitmapSource Sprite(BitmapSource source,double displayWidth){
  int width=Math.Max(32,(int)Math.Ceiling(displayWidth*1.3));
  if(source.PixelWidth<=width*2)return source;
  double scale=(double)width/source.PixelWidth;
  var thumb=new TransformedBitmap(source,new ScaleTransform(scale,scale));
  thumb.Freeze();return thumb;
 }
 void Gear(){
  if(Human){
   var hands=Atlas("hands");
   humanArms=new[]{Sprite(Part(hands,cfg.hands[0],"hands[0]"),104),Sprite(Part(hands,cfg.hands[1],"hands[1]"),104)};
  }
  var list=new List<Ornament>();
  // Old layered projects can retain their original coordinates.
  if(cfg.spirit!=null)list.Add(new Ornament{name=cfg.companionName??"小伙伴",mode="buddy",sheet="parts",rect=cfg.spirit,x=108,y=328,width=130,enabled=true});
  if(cfg.props!=null){
   Need(cfg.props.Length==3&&cfg.accessories==null,"旧 props 必须含三个裁框。新配饰请只用 accessories。");
   list.Add(new Ornament{name="头饰",mode="head",rect=cfg.props[0],x=.795,y=.223,width=108});
   list.Add(new Ornament{name="飞舞装饰",mode="flutter",rect=cfg.props[1],x=748,y=344,width=98,angle=32});
   list.Add(new Ornament{name="飘落装饰",mode="fall",rect=cfg.props[2],x=144,y=74,width=26});
  }
  if(cfg.accessories!=null)list.AddRange(cfg.accessories);
  ornaments=list.ToArray();BitmapSource atlas=null;
  var names=new HashSet<string>();
  foreach(var a in ornaments){
   Need(a!=null&&!String.IsNullOrWhiteSpace(a.name)&&a.name.Length<=12&&names.Add(a.name),"配饰 name 需简短且互不重复，最多 12 个字符。");
   Need(a.sheet=="parts"||a.sheet=="props",a.name+" 的 sheet 应为 parts 或 props。");
   bool pinned=a.mode=="head"||a.mode=="body";
   Need(pinned||a.mode=="buddy"||a.mode=="flutter"||a.mode=="fall",a.name+" 的 mode 无效。");
   Need(a.width>0&&a.width<=900&&a.x>=0&&a.y>=0&&a.x<=(pinned?1:W)&&a.y<=(pinned?1:H),a.name+" 的宽度或位置无效。head/body 位置用 0 到 1 的比例，其余用舞台坐标。");
   if(a.sheet=="props"&&atlas==null)atlas=Atlas("props");
   a.art=Sprite(Part(a.sheet=="parts"?sheet:atlas,a.rect,a.name),a.width);
  }
  ResetOrnaments();
 }
 void PaintItem(Ornament a,double x,double y,double angle,double width,double horizontal){
  double h=width*a.art.PixelHeight/a.art.PixelWidth;
  T(x,y);A(angle+a.angle);
  if(cfg.spirit!=null&&a.rect==cfg.spirit){d.DrawImage(a.art,new Rect(-65,-65,130,130));Pop(2);return;}
  S(horizontal,1);
  d.DrawImage(a.art,new Rect(-width/2,-h/2,width,h));Pop(3);
 }
 void Wear(string mode,int[] box,int[] origin,double scale){
  foreach(var a in ornaments)if(a.visible&&a.mode==mode)
   PaintItem(a,box[0]+a.x*box[2]-(mode=="body"?origin[0]:0),box[1]+a.y*box[3]-(mode=="body"?origin[1]:0),0,a.width/scale,1);
 }
 void FloatOrnaments(){
  foreach(var a in ornaments)if(a.visible){
   if(a.mode=="buddy")PaintItem(a,a.x+gx*13+8*Sin(t*1.6),a.y+14*Sin(t*2.6)+gy*11-heat*45,-11+8*Sin(t*2.3)+heat*23,a.width,1);
   if(a.mode=="flutter")PaintItem(a,a.x+27*Sin(t*1.83),a.y+32*Sin(t*2.03),12*Sin(2*t),a.width,.78+.21*Sin(t*10));
   if(a.mode=="fall")for(int i=0;i<5;i++){
    double q=(t*.113+.226*i)%1;
    d.PushOpacity(.86*Sin(q*Math.PI));
    PaintItem(a,(i%2==0?a.x:W-a.x)+Sin(q*8+i)*49,a.y+(530-a.y)*q,360*q+92*i,a.width*(1+.3*Sin(i*2)),1);Pop();
   }
  }
 }
}
