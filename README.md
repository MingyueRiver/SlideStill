<p align="center">
  <img src="docs/icon.png" width="94" alt="定格应用图标">
</p>

<h1 align="center">定格 · SlideStill</h1>

<p align="center"><strong>把幻灯片定格成图片，留下需要播放的视频。</strong></p>

<p align="center">
  <strong>简体中文</strong> · <a href="README.en.md">English</a>
</p>

<p align="center">
  <img alt="Windows" src="https://img.shields.io/badge/Windows-0078D4?style=flat-square">
  <img alt="PowerPoint or WPS" src="https://img.shields.io/badge/PowerPoint%20%7C%20WPS-C74B24?style=flat-square">
  <a href="LICENSE"><img alt="MIT + NO CLAUDE" src="https://img.shields.io/badge/MITNC--1.0-NO%20CLAUDE-51489E?style=flat-square"></a>
</p>

换一台电脑放映时，缺少字体可能让标题换行、表格错位。定格调用本机的 PowerPoint 或 WPS 演示，把普通页面渲染成整页图片，再另存为 `.pptx`。含视频或 GIF 动图的页面默认整页保留。

<p align="center">
  <img src="docs/preview.png" width="460" alt="定格主界面，默认选择 2560 像素、JPEG 均衡，关闭视频页转图片">
</p>

**[下载 Windows 版 EXE](https://github.com/MingyueRiver/SlideStill/releases/latest/download/SlideStill.exe)** · [版本记录与校验值](https://github.com/MingyueRiver/SlideStill/releases)

## 快速上手

运行环境为 Windows，需安装 **PowerPoint 或支持 COM 自动化的 WPS 演示桌面版**。装有兼容的 WPS 即可使用。定格使用本机引擎处理文件，无需上传演示文稿。

1. 双击 `SlideStill.exe`，拖入一个 `.ppt` 或 `.pptx` 文件，也可以点击「选择演示文稿」。
2. 首次使用可保留默认设置。自动模式优先启动 PowerPoint，无法启动时尝试 WPS 演示。
3. 点击「另存为图片版 PPT」，选择新文件名。完成后打开输出文件，检查隐藏页、字体和视频播放效果。

> [!TIP]
> 如果在 WPS 中排好了版，可以把「转换引擎」指定为 WPS 演示。转换前先在该引擎中打开原稿，确认字体和换行正确。

## 怎么选清晰度？

| 使用场景 | 长边像素 | 图片格式 |
| --- | ---: | --- |
| 邮件或群聊分享，优先控制体积 | 1920 | JPEG · 更小体积 |
| 课堂展示、答辩投影 | 2560 | JPEG · 均衡 |
| 细线图表、公式和小字号文字 | 3840 | PNG · 无损 |

分辨率按**长边**设置，保留原始宽高比。例如，长边设为 2560 时，16∶9 页面输出 2560 × 1440，4∶3 页面输出 2560 × 1920。提高分辨率无法补回原图缺失的细节。

## 视频和动图怎么处理？

「视频页也转为图片」默认关闭。开关作用于**整页**，同一页里的文字、图形和媒体一起处理。

| 页面内容 | 关闭（默认） | 开启 |
| --- | --- | --- |
| 文字、图表、静态 GIF 或普通动画 | 转为图片 | 转为图片 |
| 有 GIF 动图，无视频 | 保留原页 | 保留原页 |
| 有视频，包括同时含 GIF 动图 | 保留原页 | 转为图片 |

例如，一份 20 页的演示文稿中，第 6 页有视频，第 12 页有 GIF 动图，其余都是普通页。默认会转换 18 页，保留 2 页。打开开关后会转换 19 页，只保留第 12 页。

> [!IMPORTANT]
> 图片页上的文字无法直接编辑或搜索，动画和视频也无法播放。保留页仍可编辑，可能含有备注。定格会保留隐藏页，请在分享前检查敏感内容。图片化不能代替加密或脱敏。

## 从源码构建

在装有 .NET Framework 4.x 和 WPF 的 64 位 Windows 上，解压完整源码，在项目根目录运行：

```powershell
.\build.cmd
```

脚本使用系统自带的 C# 编译器，将 `Glass.xaml`、`Wave.png` 和 `SlideStill.ico` 嵌入 `SlideStill.exe`。运行时仍需安装上述演示软件之一。当前程序未做代码签名。

## 许可证

本项目使用 **[MIT + NO CLAUDE（MITNC-1.0）](LICENSE)**，包含针对 Anthropic 和 Claude 的额外限制。使用、修改或分发前请阅读完整条款。
