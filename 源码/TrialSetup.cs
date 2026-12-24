using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Xml.Linq;
using Microsoft.Win32;

namespace FoxDTrial
{
    internal static class Installer
    {
        private const string CursorKey = @"Control Panel\Cursors";
        private const string Scheme = "狐小D V3 · 体验";
        private static readonly string Package = AppDomain.CurrentDomain.BaseDirectory;
        internal static readonly string InstallDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FoxDTrial", "v3");
        private static readonly string Backup = Path.Combine(InstallDir,"before.xml");
        private static readonly string[] Order = ("Arrow Help AppStarting Wait Crosshair IBeam NWPen No SizeNS SizeWE SizeNWSE SizeNESW SizeAll UpArrow Hand Pin Person").Split(' ');
        private static readonly Dictionary<string,int> Map = new Dictionary<string,int> {
            {"Arrow",15},{"IBeam",2},{"Hand",3},{"No",4},{"Wait",5},{"SizeAll",6},{"SizeWE",7},{"SizeNS",8},{"Help",9},{"Crosshair",10},{"UpArrow",11},{"SizeNWSE",12},{"SizeNESW",13}
        };
        [DllImport("user32.dll",SetLastError=true)] private static extern bool SystemParametersInfoW(uint action,uint p,IntPtr value,uint flags);
        [DllImport("user32.dll",EntryPoint="SystemParametersInfoW",SetLastError=true)] private static extern bool ReadSystemSize(uint action,uint p,out uint value,uint flags);
        [DllImport("user32.dll",CharSet=CharSet.Unicode,SetLastError=true)] private static extern IntPtr LoadImageW(IntPtr inst,string file,uint kind,int width,int height,uint flags);
        [DllImport("user32.dll")] private static extern bool DestroyCursor(IntPtr handle);
        internal static bool CanRestore { get { return File.Exists(Backup); } }
        internal static uint Size{get{uint s;if(ReadSystemSize(0x2028,0,out s,0)&&s>=16&&s<=512)return s;using(RegistryKey k=Registry.CurrentUser.OpenSubKey(CursorKey)){return Convert.ToUInt32(k.GetValue("CursorBaseSize",32));}}}
        private static XElement GetValue(RegistryKey key,string name)
        {
            var v=new XElement("value",new XAttribute("name",name));
            if(key==null||!key.GetValueNames().Any(n=>string.Equals(n,name,StringComparison.OrdinalIgnoreCase)))return v;
            var kind=key.GetValueKind(name);
            if(kind!=RegistryValueKind.String&&kind!=RegistryValueKind.ExpandString&&kind!=RegistryValueKind.DWord)throw new InvalidOperationException("暂不支持的光标注册表类型。");
            v.SetAttributeValue("kind",(int)kind);
            v.Value=Convert.ToString(key.GetValue(name,null,RegistryValueOptions.DoNotExpandEnvironmentNames),System.Globalization.CultureInfo.InvariantCulture);
            return v;
        }
        private static XElement Snapshot()
        {
            using(RegistryKey key=Registry.CurrentUser.OpenSubKey(CursorKey))
            using(RegistryKey schemes=Registry.CurrentUser.OpenSubKey(CursorKey+"\\Schemes"))
            {
                string[] names=Map.Keys.Concat(new[]{"","Scheme Source","CursorBaseSize"}).ToArray();
                return new XElement("backup",new XAttribute("size",Size),new XElement("cursor",names.Select(n=>GetValue(key,n))),new XElement("scheme",GetValue(schemes,Scheme)));
            }
        }
        private static void WriteValue(RegistryKey key,XElement value)
        {
            string name=(string)value.Attribute("name");
            var kind=value.Attribute("kind");
            if(kind==null){key.DeleteValue(name,false);return;}
            RegistryValueKind type=(RegistryValueKind)(int)kind;
            object val=type==RegistryValueKind.DWord?(object)int.Parse(value.Value,System.Globalization.CultureInfo.InvariantCulture):value.Value;
            key.SetValue(name,val,type);
        }
        private static void Refresh(uint size)
        {
            if(!SystemParametersInfoW(0x2029,0,new IntPtr((int)size),3))throw new InvalidOperationException("Windows 无法更新指针大小。");
            if(!SystemParametersInfoW(0x57,0,IntPtr.Zero,2))throw new InvalidOperationException("Windows 无法重新加载光标。");
        }
        private static void ApplySnapshot(XElement snap)
        {
            using(var key=Registry.CurrentUser.OpenSubKey(CursorKey,true))
            using(var schemes=Registry.CurrentUser.CreateSubKey(CursorKey+"\\Schemes"))
            {
                foreach(XElement v in snap.Element("cursor").Elements("value"))WriteValue(key,v);
                WriteValue(schemes,snap.Element("scheme").Element("value"));
                key.Flush();
                uint size=(uint)snap.Attribute("size");
                Refresh(size);
                // Preserve the original registry entry and its value type as well as the effective size.
                WriteValue(key,snap.Element("cursor").Elements("value").Single(v=>(string)v.Attribute("name")=="CursorBaseSize"));
            }
        }
        private static string FindAni(int num,string role)
        {
            string pattern=num.ToString("00")+" * - "+role+".ani";
            string[] choices=Directory.GetFiles(Path.Combine(Package,"ANI"),pattern);
            if(choices.Length!=1)throw new FileNotFoundException("缺少或重复光标文件 "+pattern);
            return choices[0];
        }
        private static void ValidateCursor(string p)
        {
            foreach(int size in new[]{32,48,64})
            {
                IntPtr h=LoadImageW(IntPtr.Zero,p,2,size,size,16);
                if(h==IntPtr.Zero)throw new InvalidOperationException("Windows 无法加载 "+Path.GetFileName(p));
                DestroyCursor(h);
            }
        }
        internal static string Install(bool use48,bool feedback)
        {
            var files=Map.ToDictionary(kv=>kv.Key,kv=>FindAni(kv.Value,kv.Key));
            string tool=Path.Combine(Package,"点击反馈.exe");
            if(feedback&&!File.Exists(tool))throw new FileNotFoundException("请完整解压试用包后再运行。");
            foreach(string p in files.Values)ValidateCursor(p);
            Directory.CreateDirectory(InstallDir);
            XElement before=Snapshot();
            bool saved=File.Exists(Backup);
            if(!saved)
            {
                string pending=Backup+".tmp";before.Save(pending);File.Move(pending,Backup);
            }
            try
            {
                foreach(var file in files)File.Copy(file.Value,Path.Combine(InstallDir,file.Key+".ani"),true);
                File.Copy(FindAni(1,"Arrow"),Path.Combine(InstallDir,"Arrow-Fox.ani"),true);
                File.Copy(FindAni(14,"Spare"),Path.Combine(InstallDir,"Spare.ani"),true);
                using(var key=Registry.CurrentUser.OpenSubKey(CursorKey,true))
                using(var schemes=Registry.CurrentUser.CreateSubKey(CursorKey+"\\Schemes"))
                {
                    var targets=Map.Keys.ToDictionary(n=>n,n=>Path.Combine(InstallDir,n+".ani"));
                    schemes.SetValue(Scheme,string.Join(",",Order.Select(n=>targets.ContainsKey(n)?targets[n]:Convert.ToString(key.GetValue(n,"",RegistryValueOptions.DoNotExpandEnvironmentNames)))),RegistryValueKind.String);
                    foreach(var t in targets)key.SetValue(t.Key,t.Value,RegistryValueKind.String);
                    key.SetValue("",Scheme,RegistryValueKind.String);
                    key.SetValue("Scheme Source",1,RegistryValueKind.DWord);
                    uint size=use48?48:Size;
                    key.SetValue("CursorBaseSize",(int)size,RegistryValueKind.DWord);
                    key.Flush();
                    Refresh(size);
                }
            }
            catch
            {
                ApplySnapshot(before);
                if(!saved)File.Move(Backup,Path.Combine(InstallDir,"failed-"+DateTime.UtcNow.Ticks+".xml"));
                throw;
            }
            if(feedback)
            {
                try
                {
                    string dst=Path.Combine(InstallDir,"ClickEffect.exe");
                    // A running copy already has the desired interaction effect.
                    if(!IsFeedbackRunning(dst)){File.Copy(tool,dst,true);using(Process started=Process.Start(new ProcessStartInfo(dst){UseShellExecute=true,WorkingDirectory=InstallDir})){if(started==null)throw new InvalidOperationException("无法启动反馈工具。");if(started.WaitForExit(600)&&started.ExitCode!=0)throw new InvalidOperationException("反馈工具退出，错误代码 "+started.ExitCode);}}
                    return "已启用狐小D，点击反馈已启动。";
                }
                catch(Exception e){return "光标已安装。点击反馈启动失败，可单独运行点击反馈.exe。\n"+e.Message;}
            }
            return "已启用狐小D动态光标。";
        }
        private static bool IsFeedbackRunning(string exact)
        {
            foreach(Process p in Process.GetProcessesByName("ClickEffect"))using(p)
            {
                try{if(string.Equals(p.MainModule.FileName,exact,StringComparison.OrdinalIgnoreCase))return true;}catch{}
            }
            return false;
        }
        private static void StopFeedback()
        {
            string file=Path.Combine(InstallDir,"ClickEffect.exe");
            foreach(Process p in Process.GetProcessesByName("ClickEffect"))using(p)
            {
                try{if(string.Equals(p.MainModule.FileName,file,StringComparison.OrdinalIgnoreCase)){p.Kill();p.WaitForExit(2000);}}catch{}
            }
        }
        internal static string Restore()
        {
            if(!CanRestore)return "当前没有需要恢复的试用前方案。";
            XElement backup=XElement.Load(Backup),before=Snapshot();
            try{ApplySnapshot(backup);}catch{ApplySnapshot(before);throw;}
            File.Move(Backup,Path.Combine(InstallDir,"restored-"+DateTime.UtcNow.Ticks+".xml"));
            StopFeedback();
            return "已恢复试用之前的鼠标光标和尺寸。";
        }
    }
    internal sealed class Setup : Form
    {
        private readonly CheckBox size = new CheckBox();
        private readonly CheckBox feedback = new CheckBox();
        private readonly Label status = new Label();
        private readonly Button install = new Button(),restore = new Button();
        private readonly Color Ink=Color.FromArgb(40,36,60),Accent=Color.FromArgb(108,79,157);
        public Setup()
        {
            Text="狐小D V3 · 试用安装";
            StartPosition=FormStartPosition.CenterScreen;FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;
            Font=new Font("Microsoft YaHei UI",10f);ClientSize=new Size(460,430);BackColor=Color.FromArgb(249,245,239);ForeColor=Ink;
            var header=new Label{Text="狐小D  V3",Font=new Font("Microsoft YaHei UI",26,FontStyle.Bold),AutoSize=true,Location=new Point(24,20),ForeColor=Accent};
            var caption=new Label{Text="15 款动态光标 · 彩虹光剑 · 星光反馈",AutoSize=true,Location=new Point(27,77)};
            size.Text="把光标调整为 48 像素（推荐）";size.Checked=true;size.AutoSize=true;size.Location=new Point(28,172);
            feedback.Text="开启鼠标点击星光反馈";feedback.Checked=true;feedback.AutoSize=true;feedback.Location=new Point(28,208);
            install.Text="安装并试用";install.SetBounds(27,247,198,48);install.BackColor=Accent;install.ForeColor=Color.White;install.FlatStyle=FlatStyle.Flat;install.FlatAppearance.BorderSize=0;
            restore.Text="恢复原光标";restore.SetBounds(235,247,198,48);restore.BackColor=Color.White;restore.FlatStyle=FlatStyle.Flat;restore.Enabled=Installer.CanRestore;
            status.SetBounds(28,307,404,75);status.Text="当前基础尺寸 "+Installer.Size+" 像素。安装前会保存你现在的鼠标方案。";
            var bottom=new Label{Text="点击反馈可从系统托盘暂停或退出。",AutoSize=true,Location=new Point(28,397),ForeColor=Color.FromArgb(101,91,117)};
            install.Click+=delegate{Run(()=>Installer.Install(size.Checked,feedback.Checked));};
            restore.Click+=delegate{Run(()=>Installer.Restore());};
            var experience=new Button{Text="先体验全部 15 款",Bounds=new Rectangle(27,113,406,43),BackColor=Color.FromArgb(235,226,249),ForeColor=Accent,FlatStyle=FlatStyle.Flat};
            experience.FlatAppearance.BorderSize=0;
            experience.Click+=delegate{try{string file=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"完整体验15款.exe");Process.Start(new ProcessStartInfo(file){UseShellExecute=true,WorkingDirectory=AppDomain.CurrentDomain.BaseDirectory});}catch(Exception e){MessageBox.Show(this,e.Message,"狐小D");}};
            Controls.AddRange(new Control[]{header,caption,experience,size,feedback,install,restore,status,bottom});
        }
        private void Run(Func<string> action)
        {
            install.Enabled=false;restore.Enabled=false;
            try{status.Text=action();}
            catch(Exception e){status.Text="操作未完成，请保留当前窗口并联系制作者。\n"+e.Message;MessageBox.Show(this,e.Message,"狐小D",MessageBoxButtons.OK,MessageBoxIcon.Warning);}
            finally{install.Enabled=true;restore.Enabled=Installer.CanRestore;}
        }
        [STAThread] private static void Main(string[] args)
        {
            if(args.Length==1&&(args[0]=="--install-test"||args[0]=="--restore-test"))
            {
                try{if(args[0]=="--install-test")Installer.Install(true,false);else Installer.Restore();Environment.ExitCode=0;}
                catch(Exception){Environment.ExitCode=2;}
                return;
            }
            Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Setup());
        }
    }
}


