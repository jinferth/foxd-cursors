using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace FoxD
{
    internal sealed class ClickEffect : Form
    {
        private const int SizePx = 156;
        private const int MouseLeft = 0x01;
        private const int MouseRight = 0x02;
        private const int MouseHook = 14;
        private IntPtr hook = IntPtr.Zero;
        private HookProc hookProc;
        private readonly Timer timer = new Timer();
        private readonly Stopwatch time = Stopwatch.StartNew();
        private readonly List<Burst> bursts = new List<Burst>();
        private readonly NotifyIcon tray;
        private readonly MenuItem enabled;
        private bool active = true, left, right;
        private Point lastPosition;
        private double lastClick = -10;
        private bool preview;
        private bool demoFired;
        private bool clickTest;
        private bool presented;
        private readonly Bitmap canvas = new Bitmap(SizePx, SizePx, PixelFormat.Format32bppArgb);

        [DllImport("user32.dll")] private static extern short GetAsyncKeyState(int key);
        private delegate IntPtr HookProc(int code,IntPtr message,IntPtr payload);
        [DllImport("user32.dll",SetLastError=true)] private static extern IntPtr SetWindowsHookEx(int id,HookProc proc,IntPtr module,uint thread);
        [DllImport("user32.dll")] private static extern bool UnhookWindowsHookEx(IntPtr handle);
        [DllImport("user32.dll")] private static extern IntPtr CallNextHookEx(IntPtr handle,int code,IntPtr message,IntPtr payload);
        [DllImport("kernel32.dll",CharSet=CharSet.Unicode)] private static extern IntPtr GetModuleHandle(string name);
        [DllImport("user32.dll")] private static extern bool GetCursorPos(out POINT point);
        [DllImport("user32.dll")] private static extern bool SetProcessDpiAwarenessContext(IntPtr value);
        [DllImport("user32.dll")] private static extern IntPtr GetDC(IntPtr hwnd);
        [DllImport("user32.dll")] private static extern int ReleaseDC(IntPtr hwnd, IntPtr dc);
        [DllImport("gdi32.dll")] private static extern IntPtr CreateCompatibleDC(IntPtr dc);
        [DllImport("gdi32.dll")] private static extern IntPtr SelectObject(IntPtr dc, IntPtr obj);
        [DllImport("gdi32.dll")] private static extern bool DeleteObject(IntPtr obj);
        [DllImport("gdi32.dll")] private static extern bool DeleteDC(IntPtr dc);
        [DllImport("user32.dll")] private static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr screen, ref POINT dst, ref SIZE sz, IntPtr src, ref POINT origin, int colorKey, ref BLEND blend, int flags);
        [DllImport("user32.dll")] private static extern bool ShowWindow(IntPtr hwnd, int cmd);
        [StructLayout(LayoutKind.Sequential)] private struct POINT { public int X,Y; public POINT(int x,int y){X=x;Y=y;} }
        [StructLayout(LayoutKind.Sequential)] private struct SIZE { public int X,Y; public SIZE(int x,int y){X=x;Y=y;} }
        [StructLayout(LayoutKind.Sequential,Pack=1)] private struct BLEND { public byte Op, Flags, Alpha, Format; }
        private sealed class Burst
        {
            public Point Origin;
            public double Start;
            public bool Right;
            public bool Strong;
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams p=base.CreateParams;
                p.ExStyle |= 0x80000 | 0x20 | 0x80 | 0x08000000; // layered, click-through, tool window, no activation
                return p;
            }
        }
        protected override bool ShowWithoutActivation { get { return true; } }

        public ClickEffect(bool demonstration,bool test=false)
        {
            preview=demonstration;clickTest=test;
            FormBorderStyle=FormBorderStyle.None;
            ShowInTaskbar=false;
            TopMost=true;
            Size=new Size(SizePx,SizePx);
            StartPosition=FormStartPosition.Manual;
            Location=new Point(-300,-300);
            Text="FoxD 点击反馈";
            enabled=new MenuItem("启用点击反馈",delegate { Toggle(); }) { Checked=true };
            tray=new NotifyIcon {
                Text="狐小D · 点击反馈",
                Icon=SystemIcons.Information,
                ContextMenu=new ContextMenu(new[]{enabled,new MenuItem("退出",delegate { Close(); })}),
                Visible=!preview&&!clickTest
            };
            tray.DoubleClick+=delegate { Toggle(); };
            timer.Interval=12;
            timer.Tick+=Tick;
            left=Pressed(MouseLeft);
            right=Pressed(MouseRight);
            timer.Start();
            if(!preview){hookProc=OnMouse;hook=SetWindowsHookEx(MouseHook,hookProc,GetModuleHandle(null),0);if(hook==IntPtr.Zero)throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());}
        }
        private void Toggle()
        {
            active=!active;
            enabled.Checked=active;
            bursts.Clear();
            ShowWindow(Handle,0);
        }
        private static bool Pressed(int key){return (GetAsyncKeyState(key)&0x8000)!=0;}
        private static Point CursorPosition(){POINT p;GetCursorPos(out p);return new Point(p.X,p.Y);}
        private void Trigger(Point p,bool secondary,double now)
        {
            bool strong=now-lastClick<.36 && Math.Abs(p.X-lastPosition.X)<24 && Math.Abs(p.Y-lastPosition.Y)<24;
            bursts.Clear();
            bursts.Add(new Burst{Origin=p,Start=now,Right=secondary,Strong=strong});
            lastPosition=p;lastClick=now;
        }
        private IntPtr OnMouse(int code,IntPtr message,IntPtr payload)
        {
            if(code>=0)
            {
                long msg=message.ToInt64();
                if(msg==0x201||msg==0x202||msg==0x204||msg==0x205)
                {
                    POINT native=(POINT)Marshal.PtrToStructure(payload,typeof(POINT));
                    Point p=new Point(native.X,native.Y);
                    bool isRight=msg==0x204||msg==0x205;
                    bool down=msg==0x201||msg==0x204;
                    if(isRight)right=down;else left=down;
                    double now=time.Elapsed.TotalSeconds;
                    if(active&&(down||now-lastClick>.22))Trigger(p,isRight,now);
                }
            }
            return CallNextHookEx(hook,code,message,payload);
        }
        private void Tick(object sender,EventArgs args)
        {
            double now=time.Elapsed.TotalSeconds;
            Point p=CursorPosition();
            if(preview)
            {
                if(now>2.3){Environment.ExitCode=presented?0:2;Close();return;}
                if(!demoFired){demoFired=true;Trigger(p,false,now);}
            }
            if(clickTest&&now>20){Environment.ExitCode=presented?0:2;Close();return;}
            if(!active){return;}
            bursts.RemoveAll(b=>now-b.Start>.58);
            bool held=(left||right)&&now-lastClick>.20&&!preview;
            if(bursts.Count==0 && !held){ShowWindow(Handle,0);return;}
            Point center=held?p:bursts[bursts.Count-1].Origin;
            Render(now,center,held);
            Present(center);presented=true;
            if(clickTest){Environment.ExitCode=0;Close();}
        }

        private static Color Alpha(Color col,double a){return Color.FromArgb((int)Math.Max(0,Math.Min(255,a*255)),col);}
        private static GraphicsPath Spark(float x,float y,float radius)
        {
            var pts=new PointF[8];
            for(int i=0;i<8;i++)
            {
                double a=i*Math.PI/4;
                double r=i%2==0?radius:radius*.21;
                pts[i]=new PointF(x+(float)(Math.Cos(a)*r),y+(float)(Math.Sin(a)*r));
            }
            var path=new GraphicsPath(); path.AddPolygon(pts);return path;
        }
        private void Render(double now,Point center,bool held)
        {
            using(Graphics g=Graphics.FromImage(canvas))
            {
                g.Clear(Color.Transparent);g.SmoothingMode=SmoothingMode.AntiAlias;
                float mid=SizePx/2f;
                if(held)
                {
                    float radius=20+(float)(3*Math.Sin(now*9));
                    using(Pen hold=new Pen(Color.FromArgb(195,255,205,102),2.6f))
                    {
                        hold.DashStyle=DashStyle.Dash;g.DrawEllipse(hold,mid-radius,mid-radius,2*radius,2*radius);
                    }
                }
                foreach(Burst b in bursts)
                {
                    double t=Math.Max(0,Math.Min(1,(now-b.Start)/.58));
                    double ease=1-Math.Pow(1-t,3);
                    float x=mid+b.Origin.X-center.X,y=mid+b.Origin.Y-center.Y;
                    float radius=(float)(5+40*ease+(b.Strong?10*ease:0));
                    double fade=Math.Pow(1-t,1.5);
                    Color main=b.Right?Color.FromArgb(179,125,255):Color.FromArgb(255,191,66);
                    using(Pen outer=new Pen(Alpha(Color.White,fade*.88),4.5f))g.DrawEllipse(outer,x-radius,y-radius,2*radius,2*radius);
                    using(Pen inner=new Pen(Alpha(main,fade),2.6f))g.DrawEllipse(inner,x-radius,y-radius,2*radius,2*radius);
                    Color[] colors={Color.FromArgb(255,198,79),Color.FromArgb(255,122,172),Color.FromArgb(116,210,255),Color.FromArgb(191,145,255)};
                    int count=b.Strong?9:6;
                    for(int i=0;i<count;i++)
                    {
                        double angle=i*2*Math.PI/count+(b.Right?.38:.11);
                        double dist=11+ease*(b.Strong?50:39);
                        float px=x+(float)(dist*Math.Cos(angle)),py=y+(float)(dist*Math.Sin(angle));
                        float size=(float)((i%3==0?7:4.7)*(1-.45*t));
                        using(GraphicsPath spark=Spark(px,py,size))
                        using(SolidBrush brush=new SolidBrush(Alpha(colors[i%colors.Length],fade)))
                        using(Pen edge=new Pen(Alpha(Color.White,fade*.85),1.5f))
                        {g.DrawPath(edge,spark);g.FillPath(brush,spark);}
                    }
                }
            }
        }
        private void Present(Point center)
        {
            IntPtr screen=GetDC(IntPtr.Zero),dc=CreateCompatibleDC(screen),bitmap=canvas.GetHbitmap(Color.FromArgb(0)),previous=SelectObject(dc,bitmap);
            try
            {
                POINT dst=new POINT(center.X-SizePx/2,center.Y-SizePx/2),src=new POINT(0,0);
                SIZE size=new SIZE(SizePx,SizePx);
                BLEND blend=new BLEND {Alpha=255,Format=1};
                if(!UpdateLayeredWindow(Handle,screen,ref dst,ref size,dc,ref src,0,ref blend,2))
                    throw new InvalidOperationException("Windows layered window could not render.");
                ShowWindow(Handle,4);
            }
            finally{SelectObject(dc,previous);DeleteObject(bitmap);DeleteDC(dc);ReleaseDC(IntPtr.Zero,screen);}
        }
        protected override void Dispose(bool disposing)
        {
            if(disposing){if(hook!=IntPtr.Zero){UnhookWindowsHookEx(hook);hook=IntPtr.Zero;}timer.Stop();timer.Dispose();tray.Visible=false;tray.Dispose();canvas.Dispose();}
            base.Dispose(disposing);
        }
        internal static void SelfTest(string output)
        {
            using(ClickEffect effect=new ClickEffect(true))
            {
                effect.timer.Stop();
                Point p=new Point(100,100);
                effect.Trigger(p,false,0);
                effect.Render(.25,p,false);
                effect.canvas.Save(output,ImageFormat.Png);
                effect.Trigger(p,true,.27);
                effect.Render(.5,p,false);
                effect.canvas.Save(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(output),"right.png"),ImageFormat.Png);
                effect.Render(.6,p,true);
                effect.canvas.Save(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(output),"hold.png"),ImageFormat.Png);
            }
        }
        [STAThread] private static void Main(string[] args)
        {
            SetProcessDpiAwarenessContext(new IntPtr(-4));
            if(args.Length==2 && args[0]=="--self-test"){SelfTest(args[1]);return;}
            bool demo=args.Length==1 && args[0]=="--demo";
            bool checkClick=args.Length==1 && args[0]=="--check-click";
            bool created;
            using(var mutex=new System.Threading.Mutex(true,@"Local\FoxDClickEffect-v2",out created))
            {
                if(!created)return;
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                using(var effect=new ClickEffect(demo,checkClick))
                {
                    // Create the window before starting the message loop; remain invisible until a click.
                    IntPtr handle=effect.Handle;
                    Application.Run(effect);
                }
            }
        }
    }
}


