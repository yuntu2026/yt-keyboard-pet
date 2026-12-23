using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Diagnostics;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Web.Script.Serialization;
using System.Text;

public class Maker {
 static string tools,project,compiler;
 static string[] units={"Pet.cs","Motion.cs","Outfit.cs","Studio.cs","PetMenu.cs"};
 static string Quote(string p){return "\""+p+"\"";}
 static void Run(string app,string args,string cwd){
  var info=new ProcessStartInfo(app,args){UseShellExecute=false,CreateNoWindow=true,WorkingDirectory=cwd,RedirectStandardError=true,StandardErrorEncoding=Encoding.UTF8};
  using(var p=Process.Start(info)){
   var error=p.StandardError.ReadToEnd();p.WaitForExit();
   if(p.ExitCode!=0)throw new Exception(Path.GetFileName(app)+" 失败。"+error);
  }
 }
 static string ProjectFile(string name){
  string f=Path.Combine(project,name);
  if(!File.Exists(f))throw new FileNotFoundException("找不到 "+name+"，请核对工程目录和 rig.json。");
  return f;
 }
 static List<string> Resources(){
  var js=new JavaScriptSerializer();
  var rig=js.Deserialize<Dictionary<string,object>>(File.ReadAllText(ProjectFile("rig.json"),Encoding.UTF8));
  Func<string,bool> has=k=>rig.ContainsKey(k)&&rig[k]!=null;
  var files=new List<string>{"parts.png","rig.json"};
  if(has("expressions")&&(!has("facesSheet")||!Object.Equals(rig["facesSheet"],"parts")))files.Add("faces.png");
  if(has("hands"))files.Add("hands.png");
  bool props=has("props");
  if(has("accessories")){
   var items=rig["accessories"] as System.Collections.IEnumerable;
   if(items==null)throw new Exception("accessories 必须是数组。");
   foreach(object row in items){
    var a=row as Dictionary<string,object>;
    if(a==null)throw new Exception("accessories 中每项应为对象。");
    if(!a.ContainsKey("sheet")||!Object.Equals(a["sheet"],"parts"))props=true;
   }
  }
  if(props)files.Add("props.png");
  foreach(string f in files)ProjectFile(f);
  return files;
 }
 static void Compile(string output,List<string> files,string icon){
  var args=new StringBuilder("/nologo /target:winexe /platform:x64 /optimize+ /codepage:65001 /r:System.Xaml.dll /r:System.Web.Extensions.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll");
  args.Append(" /out:"+Quote(output));
  foreach(string lib in new[]{"PresentationFramework","PresentationCore","WindowsBase"})args.Append(" /r:"+Quote(Path.Combine(compiler,"WPF",lib+".dll")));
  foreach(string file in files)args.Append(" /resource:"+file+","+Path.GetFileNameWithoutExtension(file));
  if(icon!=null)args.Append(" /win32icon:"+Quote(icon));
  foreach(string s in units)args.Append(" "+Quote(Path.Combine(tools,s)));
  Run(Path.Combine(compiler,"csc.exe"),args.ToString(),project);
 }
 static void Build(string dest,bool single,bool ui){
  var files=Resources();
  if(single){
   if(!String.Equals(Path.GetExtension(dest),".exe",StringComparison.OrdinalIgnoreCase))throw new Exception("输出文件必须是 .exe。");
   Directory.CreateDirectory(Path.GetDirectoryName(dest));
  }else{
   if(Directory.Exists(dest)&&Directory.GetFileSystemEntries(dest).Length!=0)throw new IOException("输出目录不是空目录。请更换新目录。");
   Directory.CreateDirectory(dest);
  }
  string output=single?dest:Path.Combine(dest,"桌宠.exe");
  string staging=Path.Combine(Path.GetDirectoryName(output),"pet-"+Guid.NewGuid().ToString("N")+".exe");
  string icon=Path.Combine(project,"icon.ico");
  try{
   Compile(staging,files,single&&File.Exists(icon)?icon:null);
   if(!single){
    string qa=Path.Combine(dest,"预览");
    Run(staging,"--preview "+Quote(qa),dest);
    if(!File.Exists(Path.Combine(qa,"report.txt")))throw new Exception("预览自检没有生成报告。");
    Compile(staging,files,Path.Combine(qa,"icon.ico"));
    if(ui){
     Run(staging,"--smoke "+Quote(Path.Combine(qa,"panel.png")),dest);
     foreach(string name in new[]{"panel.png","menu.png"})if(!File.Exists(Path.Combine(qa,name)))throw new Exception("窗口检查未通过 "+name);
    }
    File.Copy(Path.Combine(qa,"preview.png"),Path.Combine(dest,"透明预览.png"));
    File.WriteAllText(Path.Combine(dest,"使用说明.txt"),
     "双击桌宠.exe 启动。左键拖动，滚轮缩放，双击角色打开管理台。\r\n右键角色或托盘头像打开快捷菜单。穿透后左键点托盘头像恢复操作。右键菜单底部可退出。\r\n轻点角色随机换表情，右键可关闭「轻点随机表情」。在管理台选「轻点角色」再选一张脸即可固定。\r\n表情按动作分配，导入 PNG 前先导出头图模板。自定义头图随头部移动。\r\n设置仅保存在本机。运行时全局响应键鼠，不保存输入正文。输入密码前请关闭键鼠联动。\r\n适用于 Windows x64 和 .NET Framework 4.8。二维分层动画，本地生成的未签名程序。\r\n",Encoding.UTF8);
    Console.WriteLine(File.ReadAllText(Path.Combine(qa,"report.txt")));
   }
   Run(staging,"--validate",Path.GetDirectoryName(output));
   if(File.Exists(output))File.Replace(staging,output,null);else File.Move(staging,output);
   Console.WriteLine(output);
  }finally{if(File.Exists(staging))File.Delete(staging);}
 }
 // Connected components are suggestions only. Eyes and pivots require visual inspection.
 static void Inspect(string file){
  using(var src=new Bitmap(file)){
   int w=src.Width,h=src.Height;
   if((long)w*h>16777216)throw new Exception("请使用不超过 1600 万像素的图集。");
   var bits=src.LockBits(new Rectangle(0,0,w,h),ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);
   var pixels=new byte[w*h*4];
   for(int y=0;y<h;y++)Marshal.Copy(IntPtr.Add(bits.Scan0,y*bits.Stride),pixels,4*y*w,4*w);
   src.UnlockBits(bits);
   int count=0;var queue=new int[w*h];var found=new List<int[]>();
   for(int i=0;i<w*h;i++){
    if(pixels[4*i+3]<80)continue;
    int l=w,r=0,t=h,b=0,tail=1;queue[0]=i;pixels[4*i+3]=0;
    for(int j=0;j<tail;j++){
     int n=queue[j],x=n%w,y=n/w;
     l=Math.Min(l,x);r=Math.Max(r,x);t=Math.Min(t,y);b=Math.Max(b,y);
     for(int v=Math.Max(0,y-1);v<=Math.Min(h-1,y+1);v++)
      for(int u=Math.Max(0,x-1);u<=Math.Min(w-1,x+1);u++){
       int q=u+v*w;
       if(pixels[4*q+3]<80)continue;
       pixels[4*q+3]=0;queue[tail++]=q;
      }
    }
    count+=tail;if(tail>=Math.Max(32,w*h/6500))found.Add(new[]{l,t,r-l+1,b-t+1});
   }
   if(count==w*h||count==0)throw new Exception("没有识别出透明通道或有效部件。");
   Console.WriteLine(Path.GetFileName(file)+" "+w+" x "+h+"  "+new JavaScriptSerializer().Serialize(found));
  }
 }
 public static int Main(string[] args){
  try{
   tools=Path.GetFullPath(args[0]);
   compiler=RuntimeEnvironment.GetRuntimeDirectory();
   if(args.Length>1&&args[1]=="--inspect"){
    if(args.Length<3)throw new Exception("请指定 PNG 路径。");
    for(int i=2;i<args.Length;i++)Inspect(Path.GetFullPath(args[i]));return 0;
   }
   string root=Directory.GetParent(tools).FullName;
   project=args.Length>1?Path.GetFullPath(args[1]):Path.Combine(root,"project");
   string output=args.Length>2?Path.GetFullPath(args[2]):Path.Combine(root,"成品-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));
   Build(output,Array.IndexOf(args,"--single")>=0,Array.IndexOf(args,"--ui")>=0);
   return 0;
  }catch(Exception e){Console.Error.WriteLine(e.Message);return 1;}
 }
}
