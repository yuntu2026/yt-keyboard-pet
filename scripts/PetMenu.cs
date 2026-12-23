using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Runtime.InteropServices;
using System.IO;

public partial class Floating {
 ContextMenu quick;
 [DllImport("user32.dll")]static extern bool SetForegroundWindow(IntPtr hwnd);
 static readonly string[] themes={"原装","莓果","青瓷"};
 FrameworkElement Symbol(string data,string color=null,double size=18){
  var part=new System.Windows.Shapes.Path{Data=Geometry.Parse(data),Stroke=Ink(color??ui.accent),StrokeThickness=1.65,StrokeStartLineCap=PenLineCap.Round,StrokeEndLineCap=PenLineCap.Round,StrokeLineJoin=PenLineJoin.Round};
  var g=new Grid{Width=24,Height=24};g.Children.Add(part);
  return new Viewbox{Width=size,Height=size,Child=g,VerticalAlignment=VerticalAlignment.Center};
 }
 ControlTemplate RowChrome(bool top){
  var shell=new FrameworkElementFactory(typeof(Border),"shell");
  shell.SetValue(Border.CornerRadiusProperty,new CornerRadius(top?11:7));
  shell.SetValue(Border.BackgroundProperty,Ink(top?ui.card:"#00FFFFFF"));
  var display=new FrameworkElementFactory(typeof(ContentPresenter));display.SetValue(ContentPresenter.ContentSourceProperty,"Header");
  shell.AppendChild(display);
  var template=new ControlTemplate(typeof(MenuItem)){VisualTree=shell};
  var hover=new Trigger{Property=MenuItem.IsHighlightedProperty,Value=true};
  hover.Setters.Add(new Setter(Border.BackgroundProperty,Ink(top?ui.hover:ui.tint),"shell"));template.Triggers.Add(hover);
  return template;
 }
 ControlTemplate standardItem;
 MenuItem Option(ContextMenu m,object header,Action click,bool stay=false,bool top=false){
  var item=new MenuItem{Header=header,Background=Brushes.Transparent,StaysOpenOnClick=stay,Cursor=Cursors.Hand,Template=top?RowChrome(true):standardItem};
  item.Click+=delegate{click();};m.Items.Add(item);return item;
 }
 void Divider(ContextMenu m){
  var bar=new FrameworkElementFactory(typeof(Border));bar.SetValue(Border.BackgroundProperty,Ink(ui.line));
  m.Items.Add(new Separator{Template=new ControlTemplate(typeof(Separator)){VisualTree=bar},Height=1,Margin=new Thickness(10,5,10,5),IsHitTestVisible=false});
 }
 Grid MenuLine(string icon,string caption,FrameworkElement tail=null,bool exit=false){
  var row=new Grid{Height=33,Margin=new Thickness(11,0,10,0)};
  FrameworkElement image=icon==null&&pet.ornaments.Length>0?(FrameworkElement)new Image{Source=pet.ornaments[0].art,Width=19,Height=19,Stretch=Stretch.Uniform}:Symbol(icon??"M12 2 Q13 11 22 12 Q13 13 12 22 Q11 13 2 12 Q11 11 12 2 Z",exit?"#AF3532":ui.accent,19);image.HorizontalAlignment=HorizontalAlignment.Left;row.Children.Add(image);
  RenderOptions.SetBitmapScalingMode(image,BitmapScalingMode.HighQuality);
  var text=Text(caption,13,exit?"#A23230":ui.ink);text.Margin=new Thickness(31,0,0,0);row.Children.Add(text);
  if(tail!=null){tail.HorizontalAlignment=HorizontalAlignment.Right;tail.VerticalAlignment=VerticalAlignment.Center;row.Children.Add(tail);}
  return row;
 }
 Border Switch(bool on){
  var dot=new Border{Width=12,Height=12,Background=Brushes.White,CornerRadius=new CornerRadius(9),HorizontalAlignment=on?HorizontalAlignment.Right:HorizontalAlignment.Left};
  return new Border{Width=30,Height=17,Background=Ink(on?ui.accent:ui.off),CornerRadius=new CornerRadius(10),Padding=new Thickness(2.5),Child=dot};
 }
 void Toggle(ContextMenu m,string icon,string name,Func<bool> read,Action change){
  MenuItem item=null;
  Func<Grid> draw=()=>MenuLine(icon,name,Switch(read()));
  item=Option(m,draw(),()=>{change();item.Header=draw();Redraw(false);SavePrefs();},true);
  System.Windows.Automation.AutomationProperties.SetName(item,name);
 }
 Grid Card(){
  var card=new Grid{Height=66,Margin=new Thickness(8,0,11,0)};
  var img=new Image{Source=pet.Chosen(0),Width=50,Height=49,Stretch=Stretch.Uniform,HorizontalAlignment=HorizontalAlignment.Left};
  RenderOptions.SetBitmapScalingMode(img,BitmapScalingMode.HighQuality);card.Children.Add(img);
  var title=Text(pet.cfg.title,14,"#FFFFFF",true);title.Margin=new Thickness(60,0,14,21);title.TextTrimming=TextTrimming.CharacterEllipsis;card.Children.Add(title);
  var label=Text("打开管理台  ·  表情装饰",11,ui.light);label.Margin=new Thickness(60,23,0,0);card.Children.Add(label);
  var arrow=Symbol("M9 5 L16 12 9 19",ui.gold,16);arrow.HorizontalAlignment=HorizontalAlignment.Right;card.Children.Add(arrow);
  return card;
 }
 void ZoomLine(ContextMenu m){
  var bar=Row();
  var current=Text("",13,ui.accent,true);current.TextAlignment=TextAlignment.Center;current.Width=45;
  Action sync=()=>{current.Text=Math.Round(Width).ToString();Redraw(false);};
  foreach(int dir in new[]{-1,1}){
   int step=dir;
   var b=ButtonFor(step<0?"－":"＋",26,25,false,()=>{ResizePet(Width*(step<0?1/1.08:1.08));sync();});
   b.ToolTip=step<0?"缩小":"放大";b.Margin=new Thickness();bar.Children.Add(b);
   if(step<0)bar.Children.Add(current);
  }
  sync();
  var line=MenuLine("M9 4 H4 V9 M15 4 H20 V9 M4 15 V20 H9 M15 20 H20 V15","桌宠大小",bar);
  line.Height=39;
  Option(m,line,()=>{ResizePet(Width<239?240:Width<319?320:Width<417?418:240);sync();},true).ToolTip="点击切换迷你、标准和大号";
 }
 // Finish the mouse-up and any pending capture changes before opening the menu.
 void RequestMenu(){
  Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Background,new Action(()=>{
   if(source!=null&&!source.IsDisposed&&quick==null)Menu();
  }));
 }
 void Menu(){
  if(savedTheme>=0)FinishDemo();
  if(quick!=null&&quick.IsOpen){quick.IsOpen=false;return;}
  var m=new ContextMenu{FontFamily=new FontFamily("Microsoft YaHei UI"),FontSize=13,PlacementTarget=hidden?null:pet,Placement=PlacementMode.MousePoint,Width=248,HasDropShadow=false,UseLayoutRounding=true,SnapsToDevicePixels=true};
  quick=m;standardItem=RowChrome(false);
  var panel=new FrameworkElementFactory(typeof(Border));
  panel.SetValue(Border.BackgroundProperty,Ink(ui.paper));panel.SetValue(Border.BorderBrushProperty,Ink(ui.line));
  panel.SetValue(Border.CornerRadiusProperty,new CornerRadius(16));panel.SetValue(Border.BorderThicknessProperty,new Thickness(1));panel.SetValue(Border.PaddingProperty,new Thickness(6));
  var scroller=new FrameworkElementFactory(typeof(ScrollViewer));
  scroller.SetValue(ScrollViewer.VerticalScrollBarVisibilityProperty,ScrollBarVisibility.Auto);
  scroller.SetValue(ScrollViewer.HorizontalScrollBarVisibilityProperty,ScrollBarVisibility.Disabled);
  scroller.AppendChild(new FrameworkElementFactory(typeof(ItemsPresenter)));panel.AppendChild(scroller);
  m.Template=new ControlTemplate(typeof(ContextMenu)){VisualTree=panel};
  Option(m,Card(),OpenStudio,false,true).Margin=new Thickness(0,0,0,4);
  ZoomLine(m);
  MenuItem palette=null;
  Func<Grid> picker=()=>{
   var choice=Row();
   choice.Children.Add(Text("●  ",12,new[]{pet.cfg.palette[0],"#7A395E","#24636C"}[pet.skin],true));choice.Children.Add(Text(themes[pet.skin]+"  ",12,ui.ink,true));
   choice.Children.Add(Symbol("M5 11 A7 7 0 0 1 18 8 L20 10 M20 5 V10 H15 M19 13 A7 7 0 0 1 6 16 L4 14 M4 19 V14 H9",ui.muted,16));
   return MenuLine("M12 3 C0 3 0 21 12 21 Q15 21 14 18 C12 13 21 18 21 11 Q21 3 12 3 Z M7 12 h.6 M10 8 h.6 M15 8 h.6 M17 11 h.6","键鼠配色",choice);
  };
  palette=Option(m,picker(),()=>{pet.skin=(pet.skin+1)%3;palette.Header=picker();if(skinRefresh!=null)skinRefresh();SavePrefs();pet.InvalidateVisual();},true);
  Toggle(m,null,pet.ornaments.Length==0?"星光":pet.ornaments[0].name,()=>pet.FirstToggle,()=>pet.FirstToggle=!pet.FirstToggle);
  Toggle(m,"M3 7 H21 V19 H3 Z M7 11 h.4 M12 11 h.4 M17 11 h.4 M8 15 H16 M12 2 V4 M6 3 L7 4 M18 3 L17 4","按键高亮",()=>!pet.simple,()=>pet.simple=!pet.simple);
  Divider(m);
  Toggle(m,"M10 14 L14 10 M8 10 L6 12 C-1 19 6 25 12 19 L14 17 M10 7 L12 5 C18 -1 25 6 19 12 L17 14","键鼠联动",()=>!pet.paused,()=>Pause(!pet.paused));
  Toggle(m,"M4 3 L20 12 L13 13 L10 20 Z M15 16 L20 21 M16 3 V6 M19 8 L22 6","鼠标穿透",()=>pass,()=>{pass=!pass;ApplyWindowFlags();});
  ((MenuItem)m.Items[m.Items.Count-1]).ToolTip="开启后，左键点击托盘头像即可恢复";
  Toggle(m,"M3 7 H6 Q8 7 10 10 L14 15 Q16 18 18 18 H21 M18 15 L21 18 18 21 M3 18 H6 Q8 18 10 15 M14 10 Q16 7 18 7 H21 M18 4 L21 7 18 10","轻点随机表情",()=>pet.randomTap,()=>pet.randomTap=!pet.randomTap);
  Option(m,MenuLine("M21 12 A9 9 0 1 1 3 12 A9 9 0 1 1 21 12 M10 8 L16 12 L10 16 Z","播放演示",Text("8 秒",12,ui.muted)),BeginDemo);
  Option(m,MenuLine(hidden?"M2 12 Q12 -3 22 12 Q12 27 2 12 Z M15 12 A3 3 0 1 1 9 12 A3 3 0 1 1 15 12":"M3 3 L21 21 M6 7 Q4 9 2 12 Q8 21 16 18 M10 5 Q17 4 22 12 Q21 14 19 16 M9 10 Q7 16 14 15",hidden?"显示桌宠":"隐藏桌宠"),ShowPet);
  Divider(m);
  Option(m,MenuLine("M12 2 V12 M7 5 A9 9 0 1 0 17 5","退出桌宠",null,true),Close);
  // The popup does not own activation. Activating it after it opens transfers
  // focus back to the pet and dismisses the menu on a background desktop.
  if(!hidden)SetForegroundWindow(handle);
  m.Closed+=delegate{if(quick==m)quick=null;};
  m.IsOpen=true;
 }
 void CheckStudio(){
  var click=new Action<Button>(b=>b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)));
  click((Button)((Grid)editor.Children[0]).Children[1]);
  if(pet.randomTap||slot!=1)throw new Exception("Disable shuffle");
  click((Button)((Grid)editor.Children[0]).Children[1]);
  if(!pet.randomTap||!pet.ShuffleActive)throw new Exception("Enable shuffle");
  click((Button)((Panel)editor.Children[2]).Children[0]);
  if(pet.randomTap||pet.binding[1]!=0)throw new Exception("Pin tap");
  click((Button)((Panel)editor.Children[3]).Children[2]);
  if(!pet.randomTap||pet.binding[1]!=1)throw new Exception("Reset tap");
  int state=pet.Expressive?2:0;
  click((Button)((Panel)editor.Children[1]).Children[state]);
  click((Button)((Panel)editor.Children[2]).Children[1]);
  if(slot!=state||pet.binding[state]!=1)throw new Exception("Expression editor");
  click((Button)((Panel)editor.Children[3]).Children[2]);
  if(pet.binding[state]!=state)throw new Exception("Expression reset");
  click((Button)((Panel)editor.Children[7]).Children[0]);
  if(Math.Abs(Width-240)>1)throw new Exception("Scale preset");
  click((Button)((Panel)editor.Children[7]).Children[1]);
  if(Math.Abs(Width-320)>1)throw new Exception("Scale reset");
  var original=home;home=Path.Combine(Path.GetDirectoryName(Path.GetFullPath(panelFile)),"test-"+Guid.NewGuid().ToString("N"));
  try{
   Directory.CreateDirectory(home);WritePng(pet.Frame(0),Png(1));pet.custom[1]=ReadFace(Png(1));pet.binding[0]=1;pet.FirstToggle=true;
   pet.randomTap=false;externalTest=false;
   if(!SavePrefs()||!SavePrefs())throw new Exception("Settings save");
   pet.custom[1]=null;pet.binding[0]=0;pet.FirstToggle=false;pet.randomTap=true;LoadPrefs();
   if(pet.randomTap||pet.binding[0]!=1||pet.custom[1]==null||!pet.FirstToggle||Math.Abs(desired-320)>1)throw new Exception("Settings reload");
   pet.randomTap=true;pet.binding[0]=0;pet.custom[1]=null;
  }finally{
   externalTest=true;File.Delete(Png(1));File.Delete(Path.Combine(home,"settings.json"));File.Delete(Path.Combine(home,"settings.json.tmp"));Directory.Delete(home);home=original;
  }
 }
 void CaptureMenu(string file){
  quick.UpdateLayout();
  var bmp=new RenderTargetBitmap((int)Math.Ceiling(quick.ActualWidth*2),(int)Math.Ceiling(quick.ActualHeight*2),192,192,PixelFormats.Pbgra32);
  bmp.Render(quick);WritePng(bmp,Path.Combine(Path.GetDirectoryName(file),"menu.png"));
  Action<int> press=n=>((MenuItem)quick.Items[n]).RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
  press(8);if(pet.randomTap)throw new Exception("Menu shuffle");press(8);
  press(2);if(pet.skin!=1)throw new Exception("Theme switch");press(2);press(2);
  press(3);press(4);press(6);press(7);
  if(pet.FirstToggle||!pet.simple||!pet.paused||!pass)throw new Exception("Menu toggles");
  press(3);press(4);press(6);press(7);
  if(!pet.FirstToggle||pet.simple||pet.paused||pass)throw new Exception("Menu reset");
  var zoom=(Grid)((MenuItem)quick.Items[1]).Header;
  ((Button)((Panel)zoom.Children[2]).Children[2]).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
  if(Math.Abs(Width-345.6)>1)throw new Exception("Zoom "+Width);
  quick.IsOpen=false;
 }
}
