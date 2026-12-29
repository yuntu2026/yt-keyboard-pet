using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Web.Script.Serialization;
using System.Collections.Generic;
using System.Windows.Threading;

public class Prefs {
 public double width=320;
 public int[] expressions={0,1,2,3,4,5};
 public bool sparkle=true,follow=true,eco=false,simple=false;
 public Dictionary<string,bool> ornaments=new Dictionary<string,bool>();
 public int skin;
 public bool? randomTap;
 public bool[] user=new bool[6];
}
public partial class Floating {
 PetTheme ui;
 sealed class PetTheme {
  public readonly string ink,accent,muted,line,tint,paper,card,hover,gold,light,off;
  static string Mix(string a,string b,double amount){
   Color x=(Color)ColorConverter.ConvertFromString(a),y=(Color)ColorConverter.ConvertFromString(b);
   return Color.FromRgb((byte)(x.R+(y.R-x.R)*amount),(byte)(x.G+(y.G-x.G)*amount),(byte)(x.B+(y.B-x.B)*amount)).ToString();
  }
  static string Darken(string color,double limit){
   Color c=(Color)ColorConverter.ConvertFromString(color);
   double l=(.213*c.R+.715*c.G+.072*c.B)/255;
   return l>limit?Mix(color,"#101322",1-limit/l):color;
  }
  public PetTheme(string[] p){
   ink=Darken(Mix(p[3],p[0],.21),.19);
   accent=Darken(Mix(p[0],p[1],.36),.42);
   card=Darken(Mix(ink,p[0],.64),.32);hover=Mix(card,accent,.58);
   string white="#FFFFFF";
   muted=Mix(ink,white,.28);line=Mix(accent,white,.72);off=Mix(ink,white,.64);
   paper=Mix(p[2],white,.66);tint=Mix(accent,white,.87);
   light=Mix(p[2],white,.5);gold=Mix(p[4],white,.25);
  }
 }
 Window studio;
 Action skinRefresh;
 StackPanel editor;
 Border portraitBox;
 TextBlock notice;
 int slot;
 bool eco,externalTest;
 double desired=320;
 string home;
 readonly JavaScriptSerializer json=new JavaScriptSerializer();
 string Png(int n){return Path.Combine(home,"slot-"+n+".png");}
 static BitmapSource ReadFace(string path){
  if(new FileInfo(path).Length>16*1024*1024)throw new Exception("请选择小于 16 MB 的透明 PNG。");
  var bytes=File.ReadAllBytes(path);

  using(var stream=new MemoryStream(bytes)){
   var png=new PngBitmapDecoder(stream,BitmapCreateOptions.PreservePixelFormat,BitmapCacheOption.OnDemand);
   var src=png.Frames[0];
   if(src.PixelWidth>4096||src.PixelHeight>4096||src.PixelWidth<48||src.PixelHeight<48)
    throw new Exception("请使用 48 至 4096 像素的图片。");
   var img=new FormatConvertedBitmap(src,PixelFormats.Pbgra32,null,0);
   int w=img.PixelWidth,h=img.PixelHeight;byte[] data=new byte[4*w*h];img.CopyPixels(data,4*w,0);
   int blank=0,solid=0;
   for(int i=3;i<data.Length;i+=4){if(data[i]<20)blank++;if(data[i]>150)solid++;}
   if(blank<w*h*.02||solid<w*h*.02)throw new Exception("请导入透明背景的完整头部图，保留头发和帽子。");
   var result=BitmapSource.Create(w,h,96,96,PixelFormats.Pbgra32,null,data,w*4);result.Freeze();
   if(w<=900&&h<=900)return result;
   double z=900.0/Math.Max(w,h);
   var small=new TransformedBitmap(result,new ScaleTransform(z,z));small.Freeze();return small;
  }
 }
 static void WritePng(BitmapSource src,string path){
  var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(src));
  using(var f=File.Create(path))enc.Save(f);
 }
 void ReadPrefs(bool isolated){
  externalTest=isolated;
  string name=pet.cfg.title.Trim().TrimEnd('.');
  foreach(char c in Path.GetInvalidFileNameChars())name=name.Replace(c,'_');
  home=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"YuntuKeyboardPet","Q-"+name);
  if(isolated)return;
  LoadPrefs();
 }
 void LoadPrefs(){
  try{
   var o=json.Deserialize<Prefs>(File.ReadAllText(Path.Combine(home,"settings.json")));
   desired=Math.Max(180,Math.Min(960,o.width));pet.skin=Math.Max(0,Math.Min(2,o.skin));eco=o.eco;
   foreach(var a in pet.ornaments)if(o.ornaments!=null&&o.ornaments.ContainsKey(a.name))a.visible=o.ornaments[a.name];
   pet.randomTap=o.randomTap??(o.expressions[1]==1&&!o.user[1]);
   pet.sparkle=o.sparkle;pet.follow=o.follow;pet.simple=o.simple;
   for(int n=0;n<6;n++){
    if(o.expressions[n]>=0&&o.expressions[n]<(pet.Expressive?6:2))pet.binding[n]=o.expressions[n];
    if(o.user[n])try{pet.custom[n]=ReadFace(Png(n));}catch{}
   }
  }catch{}
 }
 bool SavePrefs(){
  if(externalTest)return true;
  try{
   var o=new Prefs{width=Width,randomTap=pet.randomTap,skin=savedTheme>=0?savedTheme:pet.skin,eco=eco,sparkle=pet.sparkle,follow=pet.follow,simple=pet.simple,expressions=pet.binding};
   foreach(var a in pet.ornaments)o.ornaments[a.name]=a.visible;
   for(int n=0;n<6;n++)o.user[n]=pet.custom[n]!=null;
   Directory.CreateDirectory(home);
   string file=Path.Combine(home,"settings.json");
   File.WriteAllText(file+".tmp",json.Serialize(o));
   if(File.Exists(file))File.Replace(file+".tmp",file,null);else File.Move(file+".tmp",file);
   return true;
  }catch{return false;}
 }
 SolidColorBrush Ink(string c){var b=new SolidColorBrush((Color)ColorConverter.ConvertFromString(c));b.Freeze();return b;}
 TextBlock Text(string s,int size=14,string color=null,bool bold=false){
  return new TextBlock{Text=s,FontSize=size,Foreground=Ink(color??ui.ink),FontWeight=bold?FontWeights.SemiBold:FontWeights.Normal,VerticalAlignment=VerticalAlignment.Center};
 }
 StackPanel Row(){return new StackPanel{Orientation=Orientation.Horizontal};}
 Border Tile(UIElement content,string fill,string line,int pad,int r){
  return new Border{Background=Ink(fill),BorderBrush=Ink(line),BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(r),Padding=new Thickness(pad),Child=content};
 }
 Button ButtonFor(object content,double w,double h,bool selected,Action click){
  var b=new Button{Content=content,Width=w,Height=h,Background=Ink(selected?ui.tint:"#FFFFFF"),BorderBrush=Ink(selected?ui.accent:ui.line),BorderThickness=new Thickness(selected?1.5:1),Margin=new Thickness(0,0,7,7),Cursor=Cursors.Hand,FontSize=13,Foreground=Ink(selected?ui.accent:ui.ink),FontWeight=selected?FontWeights.Bold:FontWeights.Normal};
  var chrome=new FrameworkElementFactory(typeof(Border));
  chrome.SetValue(Border.CornerRadiusProperty,new CornerRadius(9));
  foreach(var dp in new[]{Border.BackgroundProperty,Border.BorderThicknessProperty,Border.BorderBrushProperty})
   chrome.SetValue(dp,new TemplateBindingExtension(dp==Border.BackgroundProperty?Control.BackgroundProperty:dp==Border.BorderThicknessProperty?Control.BorderThicknessProperty:Control.BorderBrushProperty));
  var display=new FrameworkElementFactory(typeof(ContentPresenter));display.SetValue(HorizontalAlignmentProperty,HorizontalAlignment.Center);display.SetValue(VerticalAlignmentProperty,VerticalAlignment.Center);
  chrome.AppendChild(display);
  var tpl=new ControlTemplate(typeof(Button)){VisualTree=chrome};
  var over=new Trigger{Property=IsMouseOverProperty,Value=true};over.Setters.Add(new Setter(Control.BorderBrushProperty,Ink(ui.accent)));tpl.Triggers.Add(over);
  b.Template=tpl;b.Click+=delegate{click();};return b;
 }
 void Status(string msg){
  bool ok=SavePrefs();if(notice!=null)notice.Text=ok?msg:"本次设置暂时无法写入磁盘";
 }
 void Redraw(bool show){
  if(show){pet.Preview(slot);Wake();}
  pet.InvalidateVisual();
  if(studio==null)return;
  editor.Children.Clear();
  var heading=new Grid{Height=34,Margin=new Thickness(0,0,0,9)};
  heading.Children.Add(Text("表情设置",20,ui.ink,true));
  var shuffle=ButtonFor((pet.randomTap?"✓  ":"")+"轻点随机表情",144,31,pet.randomTap,()=>{
   pet.randomTap=!pet.randomTap;slot=1;Redraw(true);Status(pet.randomTap?"轻点角色随机换表情，连续两次不重复":"轻点角色将使用选定的表情");
  });
  shuffle.HorizontalAlignment=HorizontalAlignment.Right;shuffle.Margin=new Thickness(0,0,7,0);
  heading.Children.Add(shuffle);editor.Children.Add(heading);
  var modes=new UniformGrid{Rows=1,Columns=pet.Expressive?6:2,HorizontalAlignment=HorizontalAlignment.Left};
  for(int i=0;i<(pet.Expressive?6:2);i++){
   int n=i;modes.Children.Add(ButtonFor(pet.states[n],74,35,slot==n,()=>{slot=n;Redraw(true);}));
  }
  editor.Children.Add(modes);
  var faces=Row();
  for(int i=0;i<(pet.Expressive?6:2);i++){
   int n=i;var box=new StackPanel{HorizontalAlignment=HorizontalAlignment.Center};
   box.Children.Add(new Image{Source=pet.Frame(i),Height=53,Width=60,Stretch=Stretch.Uniform});
   var caption=Text(pet.labels[i],12);caption.HorizontalAlignment=HorizontalAlignment.Center;box.Children.Add(caption);
   faces.Children.Add(ButtonFor(box,74,90,!(slot==1&&pet.randomTap)&&pet.binding[slot]==i&&pet.custom[slot]==null,()=>{if(slot==1)pet.randomTap=false;pet.binding[slot]=n;pet.custom[slot]=null;Redraw(true);Status("已保存   ·   "+pet.states[slot]+"时显示"+pet.labels[n]);}));
  }
  editor.Children.Add(faces);
  var acts=Row();
  acts.Children.Add(ButtonFor("导入透明头图",127,32,!(slot==1&&pet.randomTap)&&pet.custom[slot]!=null,Import));
  acts.Children.Add(ButtonFor("导出对齐模板",124,32,false,Export));
  acts.Children.Add(ButtonFor("恢复当前表情",126,32,false,()=>{if(slot==1)pet.randomTap=true;pet.binding[slot]=slot;pet.custom[slot]=null;Redraw(true);Status("已恢复当前状态的默认表情");}));
  acts.Children.Add(ButtonFor("预览",81,32,false,()=>{Redraw(true);}));
  editor.Children.Add(acts);
  var cap=Text("装饰与互动",18,ui.ink,true);cap.Margin=new Thickness(0,12,0,10);editor.Children.Add(cap);
  var toggles=new UniformGrid{Columns=4,HorizontalAlignment=HorizontalAlignment.Left};
  Action<string,bool,Action> toggle=(label,flag,fn)=>{
   var title=Text((flag?"✓  ":"")+label,13,flag?ui.accent:ui.ink,flag);
   var b=ButtonFor(new Viewbox{MaxWidth=102,StretchDirection=StretchDirection.DownOnly,Child=title},109,34,flag,()=>{fn();Redraw(false);Status("装饰与互动已保存");});
   b.ToolTip=label;toggles.Children.Add(b);
  };
  foreach(var item in pet.ornaments){
   var a=item;
   toggle(a.name,a.visible,()=>a.visible=!a.visible);
  }
  toggle("星光",pet.sparkle,()=>pet.sparkle=!pet.sparkle);toggle(pet.HasPupils?"眼神追随":"转头跟随",pet.follow,()=>{pet.follow=!pet.follow;pending=true;});
  toggle("键帽高亮",!pet.simple,()=>pet.simple=!pet.simple);toggle("省电模式",eco,()=>eco=!eco);
  editor.Children.Add(new ScrollViewer{Content=toggles,Height=82,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled});
  var size=Text("桌宠大小",18,ui.ink,true);size.Margin=new Thickness(0,11,0,9);editor.Children.Add(size);
  var scales=Row();
  foreach(int px in new[]{240,320,418}){
   int val=px;scales.Children.Add(ButtonFor((px==240?"迷你":px==320?"标准":"大号")+"  "+px,113,36,Math.Abs(Width-px)<1,()=>{ResizePet(val);Redraw(false);Status("已保存窗口大小");}));
  }
  scales.Children.Add(ButtonFor("－",53,36,false,()=>{ResizePet(Width/1.08);Redraw(false);}));
  scales.Children.Add(ButtonFor("＋",53,36,false,()=>{ResizePet(Width*1.08);Redraw(false);}));
  editor.Children.Add(scales);
  editor.Children.Add(Text("当前宽度 "+Math.Round(Width)+"    ·    鼠标停在桌宠上，可用滚轮微调",12,ui.muted));
  var stack=new StackPanel{HorizontalAlignment=HorizontalAlignment.Center};
  var lead=Text(pet.states[slot],14,ui.gold,true);lead.HorizontalAlignment=HorizontalAlignment.Center;lead.Margin=new Thickness(0,4,0,15);stack.Children.Add(lead);
  bool shuffleSlot=slot==1&&pet.randomTap;
  stack.Children.Add(new Image{Source=shuffleSlot?pet.Frame(pet.ShuffleActive?pet.sample:1):pet.Chosen(slot),Stretch=Stretch.Uniform,Height=216,Width=237});
  var name=Text(shuffleSlot?"随机表情":pet.custom[slot]!=null?"自定义头图":pet.labels[pet.binding[slot]],19,"#FFFFFF",true);name.HorizontalAlignment=HorizontalAlignment.Center;name.Margin=new Thickness(0,16,0,6);stack.Children.Add(name);
  var hint=Text(new[]{pet.follow&&pet.custom[0]==null&&pet.binding[0]==0?(pet.HasPupils?"平时看向鼠标":"朝鼠标轻轻转头"):"平时显示的表情",shuffleSlot?"选右侧任一表情即可固定":"点击角色时","连续敲击键盘时","按回车或快速双击时","连按退格或删除键时","静置 15 秒后"}[slot],12,ui.light);hint.HorizontalAlignment=HorizontalAlignment.Center;stack.Children.Add(hint);
  portraitBox.Child=stack;
 }
 void Import(){
  var dia=new Microsoft.Win32.OpenFileDialog{Title="选择和模板对齐的透明头部图",Filter="透明 PNG|*.png"};
  if(dia.ShowDialog(studio)!=true)return;
  try{
   var img=ReadFace(dia.FileName);
   Directory.CreateDirectory(home);WritePng(img,Png(slot));
   if(slot==1)pet.randomTap=false;
   pet.custom[slot]=img;Redraw(true);Status("已使用本地头图，头图随头部移动");
  }catch(Exception ex){MessageBox.Show(studio,ex.Message,"头图导入失败");}
 }
 void Export(){
  var dia=new Microsoft.Win32.SaveFileDialog{FileName="头部对齐模板.png",Filter="PNG|*.png"};
  if(dia.ShowDialog(studio)!=true)return;
  try{WritePng(pet.Frame(0),dia.FileName);Status("保留模板尺寸、位置和透明背景，画好后导入");}catch(Exception ex){MessageBox.Show(studio,ex.Message,"模板导出失败");}
 }
 void OpenStudio(){
  if(savedTheme>=0)FinishDemo();
  if(studio!=null){studio.WindowState=WindowState.Normal;studio.Activate();return;}
  studio=new Window{Title="桌宠管理台  ·  "+pet.cfg.title,Background=Ink(ui.paper),WindowStartupLocation=WindowStartupLocation.CenterScreen,Width=Math.Min(873,SystemParameters.WorkArea.Width),Height=Math.Min(624,SystemParameters.WorkArea.Height),MinWidth=490,MinHeight=390,FontFamily=new FontFamily("Microsoft YaHei UI")};
  RenderOptions.SetBitmapScalingMode(studio,BitmapScalingMode.HighQuality);
  var content=new StackPanel{Width=836,Height=547};
  var head=Row();var title=Text("桌宠管理台",25,ui.ink,true);title.Width=190;head.Children.Add(title);
  head.Children.Add(Text(pet.cfg.title,15,ui.accent,true));head.Margin=new Thickness(0,0,0,16);content.Children.Add(head);
  var panels=Row();var leftBox=new StackPanel{Width=291};
  portraitBox=Tile(null,ui.card,ui.card,15,17);portraitBox.Height=370;leftBox.Children.Add(portraitBox);
  var skinlabel=Text("键鼠配色",16,ui.ink,true);skinlabel.Margin=new Thickness(0,16,0,9);leftBox.Children.Add(skinlabel);
  var skins=Row();Action paint=null;
  paint=()=>{skins.Children.Clear();for(int i=0;i<3;i++){
   int n=i;var label=Row();label.Children.Add(Text("●  ",13,new[]{pet.cfg.palette[0],"#7A395E","#24636C"}[n],true));label.Children.Add(Text(themes[n],13,ui.ink,true));
   skins.Children.Add(ButtonFor(label,90,36,pet.skin==n,()=>{if(savedTheme>=0)FinishDemo();pet.skin=n;paint();Redraw(false);Status("已保存键鼠配色");}));
  }};skinRefresh=paint;paint();leftBox.Children.Add(skins);
  notice=Text("更改自动保存在本机",12,ui.muted);notice.TextWrapping=TextWrapping.Wrap;notice.Margin=new Thickness(0,10,0,0);leftBox.Children.Add(notice);
  panels.Children.Add(leftBox);editor=new StackPanel{Width=486};var panel=Tile(editor,"#FFFFFF",ui.line,15,16);panel.Margin=new Thickness(15,0,0,0);panel.Height=481;panels.Children.Add(panel);content.Children.Add(panels);
  studio.Content=new Border{Background=studio.Background,Padding=new Thickness(15),Child=new Viewbox{Child=content}};
  studio.Closed+=delegate{studio=null;skinRefresh=null;editor=null;portraitBox=null;notice=null;};Redraw(false);studio.Show();studio.Activate();
 }
}
