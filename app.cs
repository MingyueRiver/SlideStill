using System;
using System.IO;
using System.IO.Compression;
using System.Xml.Linq;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Diagnostics;
using System.Runtime.InteropServices;
using D=System.Drawing;
using I=System.Drawing.Imaging;
class Still {
Window win;
Button pick,go,show;
ComboBox format;
TextBlock title,info,status;
ProgressBar bar;
RadioButton small,large;
StackPanel settings;
string file,result;
volatile bool busy,cancel;
T Find<T>(string n) where T:class{return win.FindName(n) as T;}
Still(){
var asm=typeof(Still).Assembly;
using(var stream=asm.GetManifestResourceStream("Glass.xaml"))win=(Window)XamlReader.Load(stream);
var canvas=Find<Grid>("canvas");
BitmapFrame wave;
using(var stream=asm.GetManifestResourceStream("Wave.png"))wave=BitmapFrame.Create(stream,BitmapCreateOptions.None,BitmapCacheOption.OnLoad);
using(var stream=asm.GetManifestResourceStream("SlideStill.ico"))Find<Image>("logo").Source=new IconBitmapDecoder(stream,BitmapCreateOptions.None,BitmapCacheOption.OnLoad).Frames.OrderByDescending(f=>f.PixelWidth).First();
canvas.Background=new ImageBrush(wave){Stretch=Stretch.Fill};
var visual=new DrawingVisual();
using(var ctx=visual.RenderOpen())ctx.DrawImage(wave,new Rect(-12,-12,424,524));
visual.Effect=new System.Windows.Media.Effects.BlurEffect{Radius=13};
var soft=new RenderTargetBitmap(400,500,96,96,PixelFormats.Pbgra32);
soft.Render(visual);soft.Freeze();
foreach(var panel in new[]{Find<Border>("lens"),Find<Border>("pane")}){
var brush=new ImageBrush(soft){Stretch=Stretch.Fill};
panel.Background=brush;
Action refresh=delegate{
if(canvas.ActualWidth<1||canvas.ActualHeight<1)return;
var p=panel.TranslatePoint(new Point(),canvas);
double w=panel.ActualWidth/canvas.ActualWidth,h=panel.ActualHeight/canvas.ActualHeight;
if(w>0 && h>0)brush.Viewbox=new Rect(p.X/canvas.ActualWidth+w*.03,p.Y/canvas.ActualHeight+h*.03,w*.94,h*.94);
};
panel.SizeChanged+=delegate{refresh();};
canvas.SizeChanged+=delegate{refresh();};
Find<ScrollViewer>("scroll").ScrollChanged+=delegate{refresh();};
}
var glow=new RadialGradientBrush(Color.FromArgb(92,255,255,255),Colors.Transparent){RadiusX=.45,RadiusY=.85};
var film=new DrawingGroup();
using(var ctx=film.Open()){
ctx.DrawRectangle((Brush)win.Resources["ice"],null,new Rect(0,0,1,1));
ctx.DrawRectangle(glow,null,new Rect(0,0,1,1));
}
var target=Find<Button>("pick");
target.Background=new DrawingBrush(film);
target.MouseMove+=(s,e)=>{var pos=e.GetPosition(target);glow.Center=glow.GradientOrigin=new Point(pos.X/target.ActualWidth,pos.Y/target.ActualHeight);};
target.MouseLeave+=delegate{glow.Center=glow.GradientOrigin=new Point(.5,.5);};
pick=Find<Button>("pick");go=Find<Button>("go");show=Find<Button>("show");title=Find<TextBlock>("title");info=Find<TextBlock>("info");status=Find<TextBlock>("status");bar=Find<ProgressBar>("bar");format=Find<ComboBox>("format");small=Find<RadioButton>("small");large=Find<RadioButton>("large");settings=Find<StackPanel>("settings");
win.Height=Math.Min(720,SystemParameters.WorkArea.Height);
var engine=Find<ComboBox>("engine");
engine.SelectionChanged+=delegate{if(file==null)status.Text=Describe(engine.SelectedIndex);};
status.Text=Describe(0);
var video=Find<CheckBox>("video");
var hint=Find<TextBlock>("hint");
string initial=hint.Text;
video.Checked+=delegate{hint.Text="视频页将定格，无法播放。仅含 GIF 动图的页面仍保留。";};
video.Unchecked+=delegate{hint.Text=initial;};
pick.Click+=delegate{Choose();};
show.Click+=delegate{Process.Start("explorer.exe","/select,\""+result+"\"");};
win.Drop+=(s,e)=>{var a=e.Data.GetData(DataFormats.FileDrop) as string[];if(!busy && a!=null && a.Length==1)Select(a[0]);};
win.Closing+=(s,e)=>{if(busy){e.Cancel=true;Stop();}};
go.Click+=delegate{
if(busy){Stop();return;}
if(file==null){Choose();return;}
var d=new Microsoft.Win32.SaveFileDialog{Filter="PowerPoint (*.pptx)|*.pptx",InitialDirectory=Path.GetDirectoryName(file),FileName=Path.GetFileNameWithoutExtension(file)+"_图片版.pptx"};
if(d.ShowDialog(win)!=true)return;
if(!Path.GetExtension(d.FileName).Equals(".pptx",StringComparison.OrdinalIgnoreCase)||string.Equals(d.FileName,file,StringComparison.OrdinalIgnoreCase)){MessageBox.Show(win,"请另选一个 .pptx 文件名。");return;}
result=d.FileName;int px=small.IsChecked==true?1920:large.IsChecked==true?3840:2560;int mode=format.SelectedIndex;
flattenVideo=video.IsChecked==true;
engineIndex=engine.SelectedIndex;
busy=true;cancel=false;settings.IsEnabled=pick.IsEnabled=false;show.Visibility=Visibility.Collapsed;bar.Value=0;go.Content="取消转换";status.Text="正在读取演示文稿…";
var t=new Thread(RunWorker(mode,px));t.SetApartmentState(ApartmentState.STA);t.Start();
};
}
ThreadStart RunWorker(int mode,int px){return delegate{
string err=null;
try{ConvertDeck(file,result,px,mode);}catch(OperationCanceledException){err="已取消转换";}catch(Exception ex){err="转换失败";UI(()=>MessageBox.Show(win,ex.Message,"定格"));}
UI(()=>{busy=false;settings.IsEnabled=pick.IsEnabled=go.IsEnabled=true;go.Content="另存为图片版 PPT";if(err!=null){status.Text=err;bar.Value=0;}else{bar.Value=100;status.Text="已转图片 "+flat+" 页  ·  保留原页 "+kept+" 页  ·  "+Size(result);show.Visibility=Visibility.Visible;}});
};}
void Stop(){cancel=true;go.IsEnabled=false;status.Text="正在取消…";}
void UI(Action a){win.Dispatcher.Invoke(a);}
string Size(string f){return (new FileInfo(f).Length/1048576.0).ToString("0.00")+" MB";}
void Choose(){var d=new Microsoft.Win32.OpenFileDialog{Filter="PowerPoint|*.pptx;*.ppt"};if(d.ShowDialog(win)==true)Select(d.FileName);}
void Select(string f){
if(!File.Exists(f)||!System.Text.RegularExpressions.Regex.IsMatch(f,@"(?i)\.pptx?$")){MessageBox.Show(win,"请选择一个 PPT 或 PPTX 文件。");return;}
file=f;title.Text=Path.GetFileName(f);info.Text=Size(f)+"  ·  更换文件";bar.Value=0;show.Visibility=Visibility.Collapsed;go.Content="另存为图片版 PPT";status.Text="点击下方按钮选择保存位置";
}
static void Release(object o){if(o!=null && Marshal.IsComObject(o))Marshal.ReleaseComObject(o);}
void Check(){if(cancel)throw new OperationCanceledException();}
int kept,flat;
bool flattenVideo;
int engineIndex;
static string[] Engines(int index){
if(index==1)return new[]{"PowerPoint.Application"};
if(index==2)return new[]{"KWPP.Application","WPP.Application"};
return new[]{"PowerPoint.Application","KWPP.Application","WPP.Application"};
}
static string Describe(int index){
foreach(string name in Engines(index))if(Type.GetTypeFromProgID(name)!=null)
return (index==0?"自动选择  ·  ":"已选择  ·  ")+(name=="PowerPoint.Application"?"PowerPoint":"WPS 演示");
return index==0?"未检测到 PowerPoint 或 WPS 演示":"未检测到所选引擎，请切换到自动选择";
}
static object StartEngine(int index){
string error=null;
foreach(string name in Engines(index)){
Type typ=Type.GetTypeFromProgID(name);
if(typ==null)continue;
try{return Activator.CreateInstance(typ);}catch(Exception ex){error=ex.Message;}
}
throw new Exception(error??(index==0?"请安装支持自动化的 WPS 演示或 PowerPoint 桌面版。":"所选引擎不可用，请切换到自动选择。"));
}
static XDocument Xml(ZipArchive z,string path){
using(var stream=z.GetEntry(path).Open())return XDocument.Load(stream);
}
static string Resolve(string part,string target){
return Uri.UnescapeDataString(new Uri(new Uri("http://package/"+part),target).AbsolutePath.TrimStart('/'));
}
static bool Animated(ZipArchive z,string path){
var entry=z.GetEntry(path);if(entry==null)return true;
try{
using(var ms=new MemoryStream()){
using(var stream=entry.Open())stream.CopyTo(ms);
ms.Position=0;
using(var im=D.Image.FromStream(ms))return im.GetFrameCount(I.FrameDimension.Time)>1;
}
}catch(ArgumentException){return true;}
}
bool Media(ZipArchive z,string part,Dictionary<string,bool> cache,bool videoOnly=false){
if(cache.ContainsKey(part))return cache[part];
cache[part]=false;
var doc=Xml(z,part);
if(doc.Descendants().Any(n=>n.Name.LocalName=="videoFile"||n.Name.LocalName=="webVideoPr"||n.Name.LocalName=="video"))return cache[part]=true;
int pos=part.LastIndexOf('/')+1;
string rel=part.Substring(0,pos)+"_rels/"+part.Substring(pos)+".rels";
if(z.GetEntry(rel)==null)return false;
foreach(var r in Xml(z,rel).Root.Elements()){
string kind=((string)r.Attribute("Type")).Split('/').Last();
string target=(string)r.Attribute("Target");
bool external=(string)r.Attribute("TargetMode")=="External";
if(kind=="video")return cache[part]=true;
if(!videoOnly && kind=="image" && target.Split('?','#')[0].EndsWith(".gif",StringComparison.OrdinalIgnoreCase)){
if(external||Animated(z,Resolve(part,target)))return cache[part]=true;
}
if(!external && (kind=="slideLayout"||kind=="slideMaster") && !part.StartsWith("ppt/slideMasters/") && Media(z,Resolve(part,target),cache,videoOnly))return cache[part]=true;
}
return false;
}
bool[] Scan(string path){
using(var fs=File.OpenRead(path))
using(var z=new ZipArchive(fs,ZipArchiveMode.Read)){
var cache=new Dictionary<string,bool>();
var videos=new Dictionary<string,bool>();
var map=Xml(z,"ppt/_rels/presentation.xml.rels").Root.Elements().ToDictionary(n=>(string)n.Attribute("Id"),n=>(string)n.Attribute("Target"));
var flags=new List<bool>();
foreach(var id in Xml(z,"ppt/presentation.xml").Descendants().Where(n=>n.Name.LocalName=="sldId" && n.Parent.Name.LocalName=="sldIdLst" && n.Parent.Parent.Name.LocalName=="presentation")){
Check();
string key=id.Attributes().First(a=>a.Name.LocalName=="id" && a.Name.NamespaceName!="").Value;
string part=Resolve("ppt/presentation.xml",map[key]);
flags.Add((!flattenVideo || !Media(z,part,videos,true)) && Media(z,part,cache));
}
return flags.ToArray();
}}
void ConvertDeck(string src,string dest,int px,int mode){
string tmp=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"))).FullName;
string stage=Path.Combine(Path.GetDirectoryName(dest),Guid.NewGuid().ToString("N")+".pptx");
dynamic app=null,input=null,output=null;
try{
app=StartEngine(engineIndex);
int sec=(int)app.AutomationSecurity;
try{app.AutomationSecurity=3;input=app.Presentations.Open(src,-1,0,0);}finally{app.AutomationSecurity=sec;}
float w=input.PageSetup.SlideWidth,h=input.PageSetup.SlideHeight;
int count=input.Slides.Count;if(count==0)throw new Exception("文件内没有幻灯片。");
int x=(int)Math.Round(px*w/Math.Max(w,h)),y=(int)Math.Round(px*h/Math.Max(w,h));
UI(()=>status.Text="正在检查视频和 GIF 动图…");
string copy=Path.Combine(tmp,"content.pptx");
input.SaveCopyAs(copy,24,0);
var keep=Scan(copy);
if(keep.Length!=count)throw new Exception("无法确认页序，已停止转换。");
kept=keep.Count(v=>v);flat=count-kept;
if(kept>0){
try{app.AutomationSecurity=3;output=app.Presentations.Open(copy,-1,0,0);}finally{app.AutomationSecurity=sec;}
}else{output=app.Presentations.Add(0);output.PageSetup.SlideWidth=w;output.PageSetup.SlideHeight=h;}
for(int i=1;i<=count;i++){
Check();UI(()=>{status.Text="正在转换第 "+i+" / "+count+" 页  ·  "+x+" × "+y;bar.Value=95.0*(i-1)/count;});
if(keep[i-1])continue;
string img=Path.Combine(tmp,i+".png");
dynamic slide=input.Slides[i];slide.Export(img,"PNG",x,y);
if(mode!=2){
using(var bmp=new D.Bitmap(img)){
var codec=Array.Find(I.ImageCodecInfo.GetImageEncoders(),v=>v.MimeType=="image/jpeg");
using(var pars=new I.EncoderParameters(1)){pars.Param[0]=new I.EncoderParameter(I.Encoder.Quality,mode==0?92L:78L);img=Path.ChangeExtension(img,"jpg");bmp.Save(img,codec,pars);}
}}
dynamic page=output.Slides.Add(i,12);
if(kept>0)output.Slides[i+1].Delete();
page.DisplayMasterShapes=0;
dynamic pic=page.Shapes.AddPicture(img,0,-1,0f,0f,w,h);
page.SlideShowTransition.Hidden=slide.SlideShowTransition.Hidden;
Release(pic);Release(page);Release(slide);
}
Check();UI(()=>status.Text="正在保存图片版 PPT…");
output.SaveAs(stage,24,0);output.Close();Release(output);output=null;
Check();if(File.Exists(dest))File.Replace(stage,dest,null);else File.Move(stage,dest);
}finally{
try{if(output!=null){output.Saved=-1;output.Close();}}catch{}
try{if(input!=null)input.Close();}catch{}
Release(output);Release(input);Release(app);
try{File.Delete(stage);Directory.Delete(tmp,true);}catch{}
GC.Collect();GC.WaitForPendingFinalizers();
}}
[STAThread]static void Main(string[] args){
var s=new Still();
if(args.Length==1)s.Select(args[0]);s.win.ShowDialog();
}
}

