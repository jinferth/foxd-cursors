using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Linq;
using System.IO;
using System.Runtime.InteropServices;
using System.Diagnostics;

class Experience:Form {
 [DllImport("user32.dll",CharSet=CharSet.Unicode,SetLastError=true)] static extern IntPtr LoadImageW(IntPtr inst,string file,uint kind,int width,int height,uint flags);
 [DllImport("user32.dll")] static extern bool DestroyCursor(IntPtr handle);
 [DllImport("user32.dll")] static extern bool DrawIconEx(IntPtr dc,int x,int y,IntPtr icon,int width,int height,uint step,IntPtr brush,uint flags);
 [DllImport("user32.dll")] static extern bool SetProcessDpiAwarenessContext(IntPtr context);
 [DllImport("user32.dll")] static extern uint GetDpiForSystem();
 static readonly string[] Names={"正常选择","文字输入","链接点击","不可用","忙碌中","移动画布","左右调整","上下调整","帮助选择","精确选择","候选","左上右下","右上左下","备用状态","彩虹光剑"};
 static readonly string[] Hints={"点击靶心，抱箭头可替换主指针","在输入框内打字，体验文本指针","点击链接展开和收起详情","点击灰色按钮，体验禁止状态","点击开始，体验忙碌动画","拖动卡片，在画布中移动","拖动竖线，改变左右两栏的宽度","拖动横线，改变上下两栏的高度","点击查看帮助","点击十字网格中的靶心","点击列表选择一个项目","拖动右下角，改变矩形大小","拖动右上角，改变矩形大小","点击添加一个标记（备用图案）","点击靶心，体验彩虹光剑主指针"};
 static Color Ink=ColorTranslator.FromHtml("#29243B"), Purple=ColorTranslator.FromHtml("#7955AA");
 static string[] Papers={"#F9E7EF","#E7EBFA","#E3F4EC","#EEE3F8","#FFF2DB"};
 readonly IntPtr[] handles=new IntPtr[15];
 readonly Cursor[] cursors=new Cursor[15];
 readonly Tile[] tiles=new Tile[15];
 readonly Timer timer=new Timer();
 readonly Stopwatch watch=Stopwatch.StartNew();
 readonly Label title=new Label(),hint=new Label(),status=new Label();
 readonly Surface pad;
 readonly TextBox edit;
 int current=14,frame=0,hits=0,add=0,splitX=265,splitY=177,dx=0,dy=0,selected=-1;
 bool open=false,drag=false;double progressStart=-1,burstAt=-10;Point lastClick;Rectangle movable=new Rectangle(145,113,164,110),resizable=new Rectangle(125,112,270,175);
 public Experience(){
   Text="狐小D V3 · 完整体验 15 款";StartPosition=FormStartPosition.CenterScreen;AutoScaleMode=AutoScaleMode.None;ClientSize=new Size(1080,620);FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;BackColor=C("#FBF7F0");ForeColor=Ink;Font=F(17);
   var heading=new Label{Text="狐小D V3  ·  完整体验",Location=new Point(20,13),Font=F(30,true),AutoSize=true,ForeColor=Purple};
   Controls.Add(heading);
   var instructions=new Label{Text="选择左侧任意一款，再把鼠标移进右侧体验区。",Location=new Point(22,54),Font=F(15),AutoSize=true,ForeColor=C("#746780")};Controls.Add(instructions);
   int s=(int)Math.Round(48*GetDpiForSystem()/96.0);
   for(int i=0;i<15;i++){
     int num=i+1;string file=Directory.GetFiles(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"ANI"),num.ToString("00")+" *.ani").Single();
     IntPtr handle=LoadImageW(IntPtr.Zero,file,2,s,s,16);if(handle==IntPtr.Zero)throw new InvalidOperationException("无法加载 "+Path.GetFileName(file));
     handles[i]=handle;cursors[i]=new Cursor(handle);
     var tile=new Tile(this,i){Bounds=new Rectangle(20+(i%3)*140,94+(i/3)*100,132,90)};
     int index=i;tile.Click+=delegate{SelectState(index);};tiles[i]=tile;Controls.Add(tile);
   }
   title.SetBounds(453,94,590,39);title.Font=F(26,true);Controls.Add(title);
   hint.SetBounds(454,140,598,29);hint.Font=F(16);hint.ForeColor=C("#746780");Controls.Add(hint);
   pad=new Surface(this){Bounds=new Rectangle(450,179,610,371)};Controls.Add(pad);
   edit=new TextBox{Multiline=true,BorderStyle=BorderStyle.None,BackColor=C("#22304B"),ForeColor=Color.White,Font=F(30,true),Bounds=new Rectangle(43,131,520,112),Text="Hello, FoxD!"};
   pad.Controls.Add(edit);edit.TextChanged+=delegate{status.Text="已输入 "+edit.TextLength+" 个字符";};
   edit.MouseDown+=delegate(object sender,MouseEventArgs e){Burst(new Point(e.X+edit.Left,e.Y+edit.Top));};
   status.SetBounds(452,565,608,34);status.Font=F(16,true);status.ForeColor=Purple;Controls.Add(status);
   timer.Interval=50;timer.Tick+=delegate{frame=(frame+1)%40;if(current==4&&progressStart>=0&&watch.Elapsed.TotalSeconds-progressStart>=3)status.Text="处理完成";pad.Invalidate();foreach(Tile t in tiles)t.Invalidate();};timer.Start();SelectState(14);
 }
 static Color C(string h){return ColorTranslator.FromHtml(h);}
 static Font F(float n,bool bold=false){return new Font("Microsoft YaHei UI",n,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel);}
 static void Label(Graphics g,string text,float x,float y,int size,Color color,bool bold=false){using(Font f=F(size,bold))TextRenderer.DrawText(g,text,f,new Point((int)x,(int)y),color,TextFormatFlags.NoPadding|TextFormatFlags.NoPrefix);}
 static void Box(Graphics g,int x,int y,int w,int h,int radius,Color color){using(GraphicsPath p=new GraphicsPath()){int d=radius*2;p.AddArc(x,y,d,d,180,90);p.AddArc(x+w-d,y,d,d,270,90);p.AddArc(x+w-d,y+h-d,d,d,0,90);p.AddArc(x,y+h-d,d,d,90,90);p.CloseFigure();using(var b=new SolidBrush(color))g.FillPath(b,p);}}
 static void Ring(Graphics g,int x,int y,int radius,Color color,int width=2){using(Pen p=new Pen(color,width))g.DrawEllipse(p,x-radius,y-radius,radius*2,radius*2);}
 static void Line(Graphics g,int x,int y,int x2,int y2,Color c,int w=2){using(Pen p=new Pen(c,w))g.DrawLine(p,x,y,x2,y2);}
 void SelectState(int i){
   current=i;frame=0;hits=0;add=0;open=false;drag=false;progressStart=-1;selected=-1;splitX=305;splitY=186;movable=new Rectangle(160,112,176,110);resizable=new Rectangle(140,93,280,190);
   title.Text=(i+1).ToString("00")+"   "+Names[i];
   hint.Text=Hints[i];edit.Visible=i==1;pad.Cursor=cursors[i];edit.Cursor=cursors[i];status.Text="移入体验区试试";
   foreach(Tile t in tiles)if(t!=null)t.Invalidate();pad.Invalidate();
 }
 class Tile:Control {
   Experience app;int index;
   public Tile(Experience a,int i){app=a;index=i;Cursor=Cursors.Hand;SetStyle(ControlStyles.OptimizedDoubleBuffer|ControlStyles.AllPaintingInWmPaint|ControlStyles.UserPaint,true);AccessibleRole=AccessibleRole.PushButton;AccessibleName=Names[i];TabStop=true;}
   protected override void OnPaint(PaintEventArgs e){Graphics g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;Box(g,0,0,Width-1,Height-1,15,C(Papers[index%5]));
     if(index==app.current){using(Pen p=new Pen(Purple,2.5f))g.DrawRectangle(p,1,1,Width-3,Height-3);}
     IntPtr dc=g.GetHdc();try{DrawIconEx(dc,(Width-54)/2,4,app.handles[index],54,54,(uint)app.frame,IntPtr.Zero,3);}finally{g.ReleaseHdc(dc);}
     Label(g,(index+1).ToString("00"),8,8,11,C("#9685A5"));
     using(Font f=F(16,true))TextRenderer.DrawText(g,Names[index],f,new Rectangle(0,60,Width,26),Ink,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPadding);
   }
   protected override void OnKeyDown(KeyEventArgs e){if(e.KeyCode==Keys.Enter||e.KeyCode==Keys.Space)OnClick(e);}
 }
 class Surface:Panel {
   Experience app;
   public Surface(Experience a){app=a;DoubleBuffered=true;BackColor=C("#F0EAF7");TabStop=true;}
   protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);app.PaintPad(e.Graphics);}
   protected override void OnMouseDown(MouseEventArgs e){base.OnMouseDown(e);app.Down(e.Location);if(app.drag)Capture=true;}
   protected override void OnMouseMove(MouseEventArgs e){base.OnMouseMove(e);app.DragMove(e.Location);}
   protected override void OnMouseUp(MouseEventArgs e){base.OnMouseUp(e);app.Up(e.Location);Capture=false;}
 }
 void Burst(Point p){lastClick=p;burstAt=watch.Elapsed.TotalSeconds;pad.Invalidate();}
 Point Target(){return new Point(hits%2==0?440:173,hits%3==2?127:188);}
 bool In(Point p,Rectangle r){return r.Contains(p);}
 void Down(Point p){
   Burst(p);
   switch(current){
    case 0:case 9:case 14:
     Point target=Target();if(Math.Pow(p.X-target.X,2)+Math.Pow(p.Y-target.Y,2)<44*44){hits++;status.Text="已命中 "+hits+" 次";}else status.Text="试着点击靶心中心";break;
    case 2:open=!open;status.Text=open?"已展开详情":"已收起详情";break;
    case 3:status.Text="此控件不可用";break;
    case 4:progressStart=watch.Elapsed.TotalSeconds;status.Text="正在处理…";break;
    case 5:if(movable.Contains(p)){drag=true;dx=p.X-movable.X;dy=p.Y-movable.Y;status.Text="正在移动卡片";}break;
    case 6:if(Math.Abs(p.X-splitX)<42){drag=true;status.Text="正在左右调整";}break;
    case 7:if(Math.Abs(p.Y-splitY)<42){drag=true;status.Text="正在上下调整";}break;
    case 8:open=!open;status.Text=open?"帮助说明已打开":"帮助已关闭";break;
    case 10:selected=Math.Max(0,Math.Min(2,(p.Y-103)/63));status.Text="已选择第 "+(selected+1)+" 项";break;
    case 11:case 12:drag=true;status.Text="正在调整大小";break;
    case 13:add++;status.Text="已添加 "+add+" 个标记";break;
   }
   pad.Invalidate();
 }
 void DragMove(Point p){
   if(!drag)return;
   if(current==5){movable.X=Math.Max(12,Math.Min(610-movable.Width-12,p.X-dx));movable.Y=Math.Max(12,Math.Min(371-movable.Height-12,p.Y-dy));}
   else if(current==6)splitX=Math.Max(110,Math.Min(500,p.X));
   else if(current==7)splitY=Math.Max(93,Math.Min(291,p.Y));
   else if(current==11){resizable.Width=Math.Max(80,Math.Min(410,p.X-resizable.X));resizable.Height=Math.Max(70,Math.Min(260,p.Y-resizable.Y));}
   else if(current==12){int bottom=283;resizable.Width=Math.Max(80,Math.Min(410,p.X-resizable.X));resizable.Height=Math.Max(70,Math.Min(260,bottom-p.Y));resizable.Y=bottom-resizable.Height;}
   pad.Invalidate();
 }
 void Up(Point p){if(drag){drag=false;status.Text="拖动完成";Burst(p);}}
 void PaintPad(Graphics g){
    g.SmoothingMode=SmoothingMode.AntiAlias;Color paper=C("#F0EAF8");g.Clear(paper);Color dark=C("#2D2747"),muted=C("#7E7593"),accent=C("#936AC8");int width=pad.Width,height=pad.Height;
    if(current==0||current==9||current==14){
      Point target=Target();Label(g,current==9?"精准定位":"点击靶心",28,25,34,Ink,true);Label(g,"试试光标的点击点",29,78,18,muted);
      for(int j=4;j>0;j--){int radius=j*25;using(var b=new SolidBrush(j%2==0?C("#D5C4F2"):Color.White))g.FillEllipse(b,target.X-radius,target.Y-radius,2*radius,2*radius);}
      using(var b=new SolidBrush(accent))g.FillEllipse(b,target.X-19,target.Y-19,38,38);
      using(var b=new SolidBrush(Color.White))g.FillEllipse(b,target.X-5,target.Y-5,10,10);
      if(current==9){Line(g,target.X-120,target.Y,target.X-33,target.Y,accent);Line(g,target.X+33,target.Y,target.X+120,target.Y,accent);Line(g,target.X,target.Y-120,target.X,target.Y-33,accent);Line(g,target.X,target.Y+33,target.X,target.Y+120,accent);}
    }else if(current==1){g.Clear(C("#17233C"));Label(g,"文字输入",28,22,34,Color.White,true);Box(g,27,110,556,159,17,C("#88B1F3"));Box(g,30,113,550,153,15,C("#22304B"));Label(g,"点击输入框并打字",28,300,18,C("#BBC8EE"));}
    else if(current==2){Label(g,"链接点击",28,25,34,Ink,true);Box(g,28,124,250,66,15,Color.White);Label(g,open?"收起详情 ↑":"展开详情 ↓",48,141,25,accent,true);Line(g,49,175,190,175,accent,2);if(open){Box(g,306,69,275,228,18,Color.White);Label(g,"狐小D V3",333,96,27,Ink,true);Label(g,"15 款 动态光标",335,153,21,muted);Label(g,"点击星光反馈",335,197,21,muted);}}
    else if(current==3){Label(g,"不可用",28,25,34,Ink,true);Box(g,151,130,308,84,18,C("#DBD6DF"));Label(g,"暂不可用",226,154,30,C("#8A8194"),true);}
    else if(current==4){Label(g,"忙碌中",28,25,34,Ink,true);double fraction=progressStart<0?0:Math.Min(1,(watch.Elapsed.TotalSeconds-progressStart)/3);Box(g,50,143,510,32,15,C("#DDD0EF"));if(fraction>0.07)Box(g,50,143,Math.Max(31,(int)(510*fraction)),32,15,accent);Label(g,fraction>=1?"处理完成":(int)(fraction*100)+"%",265,192,30,Ink,true);Box(g,225,253,160,51,14,Color.White);Label(g,"开始处理",259,268,20,accent,true);}
    else if(current==5){Label(g,"移动画布",28,25,32,Ink,true);for(int y=94;y<height;y+=20)for(int x=18;x<width;x+=20){using(var b=new SolidBrush(C("#D3C6E5")))g.FillEllipse(b,x,y,2,2);}Box(g,movable.X,movable.Y,movable.Width,movable.Height,17,accent);Label(g,"拖动我",movable.X+40,movable.Y+38,27,Color.White,true);}
    else if(current==6){Box(g,15,14,splitX-22,343,16,C("#E3D8F5"));Box(g,splitX+7,14,595-splitX,343,16,C("#F9DCEB"));Label(g,"左栏 "+(splitX-22)+"px",25,60,22,Ink,true);Label(g,"右栏 "+(595-splitX)+"px",splitX+20,60,22,Ink,true);Line(g,splitX,23,splitX,347,accent,6);}
    else if(current==7){Box(g,15,14,580,splitY-21,16,C("#E3D8F5"));Box(g,15,splitY+7,580,356-splitY,16,C("#DCEBF5"));Label(g,"上栏 "+(splitY-21)+"px",35,34,24,Ink,true);Label(g,"下栏 "+(356-splitY)+"px",35,splitY+19,24,Ink,true);Line(g,25,splitY,585,splitY,accent,6);}
    else if(current==8){Label(g,"帮助选择",28,25,34,Ink,true);Box(g,36,112,230,73,16,Color.White);Label(g,"？ 查看帮助",57,134,26,accent,true);if(open){Box(g,297,63,276,226,18,Color.White);Label(g,"光标体验说明",315,84,25,Ink,true);Label(g,"选择左侧图案",315,141,19,muted);Label(g,"体验右侧状态",315,180,19,muted);}}
    else if(current==10){Label(g,"候选选择",28,25,34,Ink,true);for(int i=0;i<3;i++){Box(g,51,103+i*63,509,51,13,i==selected?C("#C9B4EF"):Color.White);Label(g,(i+1)+"  选择项目",73,117+i*63,21,Ink,i==selected);}}
    else if(current==11||current==12){Label(g,"对角拉伸",28,25,32,Ink,true);Box(g,resizable.X,resizable.Y,resizable.Width,resizable.Height,12,C("#DBC9F1"));Label(g,resizable.Width+" × "+resizable.Height,resizable.X+18,resizable.Y+18,20,Ink,true);int hy=current==11?resizable.Bottom:resizable.Top;Ring(g,resizable.Right,hy,12,accent,3);}
    else if(current==13){Label(g,"备用图案",28,25,34,Ink,true);Box(g,167,132,270,80,15,Color.White);Label(g,"＋ 添加标记",203,155,27,accent,true);for(int i=0;i<Math.Min(add,12);i++){using(var b=new SolidBrush(accent))g.FillEllipse(b,117+(i%6)*65,246+(i/6)*38,18,18);}}
    double t=watch.Elapsed.TotalSeconds-burstAt;if(t>=0&&t<.55){int radius=8+(int)(43*t/.55);int alpha=(int)(215*(1-t/.55));Ring(g,lastClick.X,lastClick.Y,radius,Color.FromArgb(alpha,C("#F7C34D")),3);}
 }
 protected override void Dispose(bool disposing){
   if(disposing){timer.Stop();timer.Dispose();if(pad!=null)pad.Cursor=Cursors.Default;if(edit!=null)edit.Cursor=Cursors.Default;foreach(IntPtr h in handles)if(h!=IntPtr.Zero)DestroyCursor(h);}
   base.Dispose(disposing);
 }
 [STAThread] static void Main(string[] args){
    SetProcessDpiAwarenessContext(new IntPtr(-4));
    if(args.Length==1&&args[0]=="--verify"){
       string dir=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"ANI");
       for(int i=1;i<=15;i++){string f=Directory.GetFiles(dir,i.ToString("00")+" *.ani").Single();foreach(int n in new[]{32,48,64}){IntPtr h=LoadImageW(IntPtr.Zero,f,2,n,n,16);if(h==IntPtr.Zero){Environment.ExitCode=2;return;}DestroyCursor(h);}}
       return;
    }
    Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);Application.Run(new Experience());
 }
}

