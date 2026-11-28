using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
static class Program {
[DllImport("user32.dll")] static extern bool PostMessage(IntPtr h,uint m,IntPtr w,IntPtr l);
[DllImport("user32.dll")] static extern bool GetClientRect(IntPtr h,out RECT r);
[StructLayout(LayoutKind.Sequential)] struct RECT {public int l,t,r,b;}
[STAThread] static void Main(){ApplicationConfiguration.Initialize(); Application.Run(new MainForm());}
class MainForm:Form {
ComboBox games=new(){Width=440,DropDownStyle=ComboBoxStyle.DropDownList}; TextBox log=new(){Multiline=true,ReadOnly=true,Width=440,Height=150}; NumericUpDown x=new(){Maximum=2000,Value=135},y=new(){Maximum=2000,Value=80}; CancellationTokenSource? cts; IntPtr h; bool running;
MainForm(){Text="Auto Dao - Background test"; Width=490;Height=430; var p=new FlowLayoutPanel{Dock=DockStyle.Fill,Padding=new Padding(12),AutoScroll=true}; Controls.Add(p);p.Controls.Add(games); Add(p,"Lam moi",()=>{games.Items.Clear();foreach(var q in Process.GetProcesses())if(q.MainWindowTitle.Contains("Chien Quoc",StringComparison.OrdinalIgnoreCase))games.Items.Add(q);games.DisplayMember="MainWindowTitle";if(games.Items.Count>0)games.SelectedIndex=0;}); Add(p,"Test Alt+E",()=>{if(SelectGame())Key(0x45,true);}); Add(p,"Test Alt+D",()=>{if(SelectGame())Key(0x44,true);}); Add(p,"Test hover o 1",()=>{if(SelectGame())Mouse(437,282,994,746,0);}); p.Controls.Add(new Label{Text="X / Y",AutoSize=true});p.Controls.Add(x);p.Controls.Add(y);Add(p,"Do tim 2 lan",async()=>{if(running||!SelectGame())return;running=true;cts=new();try{var t=cts.Token;Key(0x44,true);await Task.Delay(800,t);await Fill(454,708,x.Value.ToString(),t);await Fill(536,708,y.Value.ToString(),t);Mouse(489,732,987,747,1);await Task.Delay(500,t);Mouse(489,732,987,747,1);Log("Da gui lenh. Kiem tra game.");}catch(OperationCanceledException){Log("Da dung.");}finally{running=false;cts.Dispose();cts=null;}});Add(p,"Dung",()=>cts?.Cancel());p.Controls.Add(log);Log("Ban thu nghiem thao tac ngam. Chua co OCR hay tu dao.");}
void Add(FlowLayoutPanel p,string s,Action a){var b=new Button{Text=s,AutoSize=true};b.Click+=(o,e)=>a();p.Controls.Add(b);}
bool SelectGame(){if(games.SelectedItem is not Process q){Log("Chon cua so game.");return false;}h=q.MainWindowHandle;return h!=IntPtr.Zero;}
void Log(string s)=>log.AppendText(s+Environment.NewLine);
void Send(uint m,int w,int l=0){if(!PostMessage(h,m,(IntPtr)w,(IntPtr)l))Log("PostMessage failed: "+m);}
void Key(int k,bool alt=false){if(alt){Send(0x104,0x12,1);Send(0x104,k,0x20000001);Send(0x105,k,unchecked((int)0xE0000001));Send(0x105,0x12,unchecked((int)0xC0000001));}else{Send(0x100,k,1);Send(0x101,k,unchecked((int)0xC0000001));}}
void Mouse(int px,int py,int w,int ht,int click){if(!GetClientRect(h,out var r))return;int a=px*r.r/w,b=py*r.b/ht;int l=(b<<16)|(a&65535);Send(0x200,0,l);if(click==1){Send(0x201,1,l);Send(0x202,0,l);}}
async Task Fill(int px,int py,string s,CancellationToken t){Mouse(px,py,987,747,1);await Task.Delay(150,t);Key(0x24);for(int i=0;i<5;i++)Key(0x2E);foreach(char c in s){Send(0x102,c,1);await Task.Delay(80,t);}}
}
}
