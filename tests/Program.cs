using System;
using System.Collections.Generic;
using System.Reflection;
namespace System.Windows.Forms {
 class Timer {public int Interval; public event Action<object,object> Tick; public void Start(){} public void Stop(){} public void Dispose(){}}
 class Screen {public string DeviceName="A",Bounds="A";}
}
namespace Poliekran {
class Guard {public IntPtr Pane; public DateTime ExitKey,RClick; public Guard(IntPtr h,object o){} public void Fit(){} public void Enforce(){} public void Release(){}}
static class Hook {public static event Action<IntPtr,bool> Input; public static void On(){} public static void Off(){}}
static class W {public const int GA_ROOT=2,VK_LEFT=1,VK_RIGHT=2,WM_KEYDOWN=1,WM_KEYUP=2; public static List<IntPtr> Tops()=>new(); public static void CursorOn(){} public static bool IsWindow(IntPtr h)=>true; public static bool IsWindowVisible(IntPtr h)=>true; public static string Cls(IntPtr h)=>""; public static string Txt(IntPtr h)=>""; public static IntPtr GetAncestor(IntPtr h,int x)=>h; public static void PostMessage(params object[] o){}}
static class UiText {public static string PreviousShowStarting="",InvalidSyncMaster=""; public static string ShowRestarting(string x)=>x;}
static class L {public static void W(string a)=>Console.WriteLine(a); public static void E(string a,Exception e)=>Console.WriteLine(e);}
class Fake {
 public Fake View=>this; public Fake Slide=>this; public Fake Slides=>this; public Fake SlideShowSettings=>this;
 public int SlideIndex=1,Count=10,HWND,ShowType,ShowPresenterView,ShowScrollbar,LoopUntilStopped,RangeType,AdvanceMode,PointerType;
 public bool fail;
 public Fake Presentations=>this;
 public Fake candidate; public Fake Open(string file,int x,int y,int z)=>candidate;
 public int Saved; public bool closed; public void Close()=>closed=true;
 public Fake Run(){if(fail)throw new Exception("simulated Run failure"); SlideIndex=1;return this;}
 public void Exit(){} public void Next()=>SlideIndex++; public void GotoSlide(int n){if(fail)throw new Exception("simulated");SlideIndex=n;}
}
class Program {
 static void Check(bool ok,string name){
    if (!ok) throw new Exception(name);
    Console.WriteLine("PASS: "+name);
 }
 static void Main(){
    var app=new Fake();
    var mgr=new ShowManager(app,false);
    var a=new Fake{HWND=1}; var b=new Fake{HWND=2};
    var m=new Show{Path="master",Pres=a,Win=a,Hwnd=1,Size=20};
    var f=new Show{Path="second",Pres=b,Win=b,Hwnd=2,Master=m};
    mgr.Shows.AddRange(new[]{m,f});
    void Invoke(string method,params object[] args) =>
        typeof(ShowManager).GetMethod(method,BindingFlags.NonPublic|BindingFlags.Instance).Invoke(mgr,args);
    void Beat()=>Invoke("Heartbeat");
    void Reload(Fake next){
        app.candidate=next;
        Invoke("DoReload",m,new Probe{N=100});
    }
    foreach(var sh in ShowManager.NavigationTargets(new[]{m,f})) mgr.Next(sh);
    Check(a.SlideIndex==2 && b.SlideIndex==2,"one step per group");
    Beat(); b.fail=true; a.Next(); Beat(); b.fail=false; Beat();
    Check(b.SlideIndex==3,"retry missed transition");
    f.Pending=true; a.Next(); Beat(); f.Pending=false; mgr.Restart(f);
    Check(b.SlideIndex==4,"restart follows master");
    a.SlideIndex=8; b.Count=3; Beat();
    Check(b.SlideIndex==1,"short deck");
    Reload(new Fake{fail=true});
    Check(!a.closed && m.Win==a && m.Size==20 && a.SlideIndex==8,"Run rollback");
    Reload(new Fake());
    for(int i=0;i<12;i++) Beat();
    Check(!a.closed && m.Win==a && m.Size==20,"missing window rollback");
    var next=new Fake{HWND=3};
    Reload(next);
    Check(a.closed && m.Win==next && m.Size==100,"commit replacement");
 }
}
}
