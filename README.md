# 狐小D V3 · Windows 动态光标

[**下载 V3 完整试用包**](https://github.com/jinferth/foxd-cursors/releases/download/v3.0.0/FoxD-Cursors-v3.0.0.zip) · [使用说明](使用说明.txt) · [V2 发布页](https://github.com/jinferth/foxd-cursors/releases/tag/v2.0.0)

![狐小D V3 全部 15 款动态光标](preview/foxd-v3.gif)

## 薛之谦 · 红衣日记与银夜舞台

[下载双主题互动预览（约 35 MB）](https://github.com/jinferth/foxd-cursors/raw/refs/heads/main/preview/joker/duo.html) · [红衣日记动图](preview/joker/day.gif) · [银夜舞台动图](preview/joker/night.gif)

用浏览器打开下载的 HTML，点击顶部按钮切换主题。每套有 15 款动态光标，可在页面内试用。

🎁 快速连点标题三次，打开当前主题的隐藏相册。用左右方向键翻页，按 Esc 退出。

## 李荣浩 · 巡演四季

[下载离线互动预览](https://github.com/jinferth/foxd-cursors/raw/refs/heads/main/preview/ronghao/seasons.html) · [查看 15 款动态光标](preview/ronghao/seasons.gif)

🎁 **隐藏彩蛋**　打开互动预览，快速连点标题「李荣浩 · 巡演四季」三次，解锁 13 张巡演插画。用左右方向键翻页，按 Esc 退出。

下载 HTML 后，用浏览器打开。选中一款光标，移入试用区，点击靶心测试落点。试用仅在页面内生效。

![巡演四季的 15 款动态光标](preview/ronghao/seasons.gif)

## V3 试用与安装

沿用狐小D的王冠、白狐头套和披风。新版加大双耳与披风的动作，强化浅色外沿，在彩虹光剑旁加入三色星光。每轮 2 秒、40 帧，支持 32、40、48 和 64 像素。

1. 完整解压上方 ZIP。双击「完整体验15款.exe」，从左侧选择光标后移入右侧区域试用。
2. 用浏览器打开包里的 HTML，可逐款对比 V2 和 V3。
3. 打开「安装与恢复.exe」选择「安装并试用」。推荐 48 像素，可勾选点击反馈。需要切回原方案时点「恢复原光标」。

安装器应用 13 个系统位置。15 号光剑与 01 号抱箭头共用主指针位置，14 号为备用。程序未签名，随包附有 [C# 源码](源码/)。

## V2 历史版本

| 功能 | V1 | V2 |
| --- | --- | --- |
| 动画 | 24 帧，2.4 秒循环（10 FPS） | 40 帧，2 秒循环（20 FPS） |
| 狐小D | 眨眼、局部颜色变化 | 耳朵与披风摆动、表情变化 |
| 彩虹光剑 | 彩虹渐变 | 晶面流光、金属护手、星光跃动 |
| 忙碌 | 进度弧依次亮起 | 金色进度弧旋转、小鸡摇摆 |
| 鼠标交互 | 系统光标状态切换 | 可选点击反馈，支持左右键、连击及拖动 |

## V2 Windows 11 实机演示

在安装 V2 后使用 Windows 测试窗口点击靶心，屏幕捕获记录了实际光剑和金色点击光环。测试时基础指针尺寸为 48 像素。

[![V2 彩虹光剑命中靶心，金色星光环绕点击点](preview/windows/v2-click.png)](preview/windows/v2-click.png)

## V2 交互预览

从 V2 下载包解压后，用 Edge 或 Chrome 打开 **狐小D V2 完整交互预览.html**。可以逐项比较 V1、V2 动效，在浅色与深色背景中选择 32、48、64 像素，体验左键、右键、连击和拖动反馈。页面支持离线运行。

[![V2 的 15 款光标与交互测试区](preview/v2-preview.png)](preview/v2-preview.png)

## 在 Windows 11 中使用

1. 将下载包完整解压到长期保留的位置。应用后移动文件会影响光标加载。
2. 按 **Win + R**，输入 `main.cpl`，回车，打开「指针」选项卡。记下原方案，有自定义方案时可以先另存一份。
3. 双击「正常选择」，打开 `ANI` 文件夹，选择 **15 彩虹光剑 - Arrow.ani** 或 **01 正常选择 - Arrow.ani**。
4. 按下表替换光标，点「另存为」给新方案命名，再点「应用」。建议基础指针尺寸设置为 48 像素。需要还原时选回先前的方案。

| 编号 | 系统位置 | 定位提示 |
| --- | --- | --- |
| 15 或 01 | 正常选择 | 剑尖或箭头尖 |
| 02 | 文本选择 | 黑色竖线中间 |
| 03 | 链接选择 | 抬起的食指指尖 |
| 04、05 | 不可用、忙 | 禁止标志圆心、进度弧中心附近 |
| 06 | 移动 | 抬起的小爪中心 |
| 07、08 | 水平、垂直调整大小 | 箭杆中间 |
| 09、10 | 帮助选择、精确选择 | 问号顶端、爪心十字 |
| 11 | 候选 | 右上方箭头尖 |
| 12、13 | 沿对角线调整大小 ↖↘、↙↗ | 箭杆中间 |
| 14 | 备用，可自行指定 | 加号中心 |

15 款图案中有两款共用「正常选择」，另有一款备用。按上表可替换 13 个系统位置。后台运行、手写、位置选择和人员选择可保留原设置。

## 点击反馈（可选）

双击下载包里的 **点击反馈.exe** 即可体验桌面点击反馈。

- 左键点击出现暖金色光环和星光，右键出现紫色光环。
- 快速连击会加强星光。按住移动时提示环跟随鼠标，松开后散发星光。
- 系统托盘图标右键可以暂停或退出。每次手动运行后生效。

此工具是单独的 Windows Forms 程序，通过鼠标事件触发透明反馈窗口。鼠标事件仅用于即时绘制特效，程序不保存点击坐标记录、不读取键盘输入。ANI 文件本身按循环播放动画。

[查看点击反馈 C# 源码](源码/ClickEffect.cs)

## 文件与源码

| 路径 | 内容 |
| --- | --- |
| [ANI](ANI/) | 15 个 V3 Windows 动态光标，40 帧，2 秒循环，内置 32、40、48、64 像素 |
| [SVG](SVG/) | V2 矢量动画参考文件 |
| [源码](源码/) | 点击反馈 C# 程序源码 |
| [CUR](CUR/) | V1 静态备用光标 |
| [使用说明 V3](使用说明.txt) | 完整安装及恢复说明 |

SVG 可以在支持 SMIL 的浏览器中播放，部分设计软件只显示第一帧。少数应用会使用自己的鼠标光标。

点击反馈可以使用 Windows .NET Framework 4.x 的 C# 编译器构建，在源码目录运行以下命令。

```powershell
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /optimize+ /out:ClickEffect.exe /r:System.Drawing.dll /r:System.Windows.Forms.dll ClickEffect.cs
```

## 历史版本

V1 的下载包和发布说明仍然可以从 [v1.0.0](https://github.com/jinferth/foxd-cursors/releases/tag/v1.0.0) 获取。

<details>
<summary>查看 V1 Windows 11 实机测试截图</summary>



在本地测试窗口中直接加载已安装的 `.ani` 文件，使用 Windows 窗口捕获记录操作。截图保留了当时的动态光标，点击图片可查看原图。

| ① 光剑点击 | ② 文本输入 |
| :--- | :--- |
| [![光剑点击靶心，窗口记录第 10 次命中](preview/windows/arrow.png)](preview/windows/arrow.png) | [![狐小D 文本指针位于深色输入框中，右上角显示 17 个字符](preview/windows/text.png)](preview/windows/text.png) |
| 剑尖命中靶心。图中这一次的落点在中心左侧 1 像素。 | 在末尾输入感叹号，字符计数从 16 变为 17。 |
| **③ 链接点击** | **④ 水平拖动** |
| [![指尖点击链接后，右侧显示套装详情](preview/windows/link.png)](preview/windows/link.png) | [![狐小D 横向双箭头停在移动后的分隔条上](preview/windows/resize.png)](preview/windows/resize.png) |
| 点击链接可展开或收起详情。图中右侧已列出三种格式。 | 拖动分隔条后，左栏宽 541 像素，右栏宽 331 像素。 |


</details>
