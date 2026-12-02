using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using System.Reflection;
using WinRarKeygenGui;
using WinRarKeygenGui.ViewModels;
class Verify {
 static void Pump(int ms) { var frame=new DispatcherFrame();var timer=new DispatcherTimer {Interval=TimeSpan.FromMilliseconds(ms)};timer.Tick+=(_,_)=>{timer.Stop();frame.Continue=false;};timer.Start();Dispatcher.PushFrame(frame); }
 static void Check(bool value,string msg) {if(!value)throw new Exception(msg);Console.WriteLine("PASS: "+msg);}
 static void Snapshot(Window w,string name) {System.IO.Directory.CreateDirectory("obj/UiVerification");w.UpdateLayout();var image=new RenderTargetBitmap((int)w.ActualWidth,(int)w.ActualHeight,96,96,PixelFormats.Pbgra32);image.Render(w);var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(image));using var f=System.IO.File.Create(System.IO.Path.Combine("obj/UiVerification",name+".png"));png.Save(f);}
 [STAThread] static int Main() {
  var app=new App();app.InitializeComponent();typeof(Application).GetField("_startupUri",BindingFlags.NonPublic|BindingFlags.Instance)!.SetValue(app,null);app.ShutdownMode=ShutdownMode.OnExplicitShutdown;var w=new MainWindow();var vm=(MainViewModel)w.DataContext;
  try {
   vm.CheckForUpdates=false;vm.RememberSettings=true;vm.SelectedLanguageMode="zh-HK";
   w.Show();w.Activate();Pump(350);vm.SelectedEncoding=0;vm.Username="";vm.SelectedEncoding=1;vm.Username="香港用戶";Pump(250);
   Console.WriteLine($"Active={w.IsActive}, Front={((FrameworkElement)w.FindName("FrontPanel")).Visibility}, Warning={vm.UsernameWarningVisible}");
   Check(vm.UsernameWarningVisible,"Warning appears for non-ASCII input");
   var layer=(Canvas)w.FindName("WarningOverlayLayer");var bubble=(FrameworkElement)w.FindName("UsernameWarningOverlay");
   Check(VisualTreeHelper.GetParent(bubble)==layer,"Warning belongs to the owner visual tree");
   Check(vm.Text.Saved=="已儲存" && vm.LanguageOptions.Any(x=>x.Value=="zh-HK"),"Hong Kong UI selected");
   Snapshot(w,"hong-kong-warning-light");
   w.Left+=30;Pump(100);Check(Canvas.GetLeft(bubble)>=0,"Warning stays aligned when moved");
   var cover=new Window {Width=200,Height=160,Left=w.Left+80,Top=w.Top+100,Content="Other application window"};cover.Show();cover.Activate();Pump(200);
   Check(!vm.UsernameWarningVisible,"Warning hides when another window is activated");cover.Close();w.Activate();Pump(200);Check(!vm.UsernameWarningVisible,"Warning does not reopen on return");
   vm.Username="另一用戶";Pump(100);
   typeof(MainWindow).GetMethod("FlipToBack",BindingFlags.NonPublic|BindingFlags.Instance)!.Invoke(w,null);Pump(450);
   vm.SelectedLanguageMode="en-US";vm.SelectedLanguageMode="zh-HK";Pump(200);
   Check(!vm.UsernameWarningVisible,"Settings language changes cannot reopen front-panel warnings");Snapshot(w,"hong-kong-settings");
   foreach(var language in new[]{"en-US","zh-CN","zh-HK"}) { vm.SelectedLanguageMode=language;Pump(100);Check(vm.Text.Saved.Length>0,"Language switch "+language); }
   vm.SelectedThemeMode="Dark";Pump(200);Snapshot(w,"hong-kong-settings-dark");
   w.WindowState=WindowState.Minimized;Pump(150);Check(!vm.UsernameWarningVisible,"Minimizing keeps warnings hidden");
   Console.WriteLine("WPF checks passed");return 0;
  }catch(Exception e){Console.Error.WriteLine(e);return 1;}finally{w.Close();app.Shutdown();}
 }
}
