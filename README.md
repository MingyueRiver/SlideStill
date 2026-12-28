<p align="center"><img src="docs/icon.png" width="88" alt="定格图标"></p>

# 定格 · SlideStill

把 PPT 或 PPTX 另存为图片版 PPTX。适合答辩、路演和跨电脑放映。普通页面每页只留一张图片，含视频或 GIF 动图的页面默认保留原样。

**[下载 Windows 版](https://github.com/MingyueRiver/SlideStill/releases/latest/download/SlideStill.exe)** · [查看所有版本](https://github.com/MingyueRiver/SlideStill/releases)

<p align="center"><img src="docs/preview.png" width="460" alt="定格的文件选择、转换引擎、分辨率和视频设置"></p>

## 使用方法

1. 在 Windows 上运行 `SlideStill.exe`，拖入演示文稿。程序调用本机的 PowerPoint 或支持 COM 自动化的 WPS 演示桌面版，需要至少安装其中之一。
2. 选择长边像素和图片格式。默认 2560 像素搭配 JPEG 均衡，细小文字较多时可试 3840 像素和 PNG。
3. 点击「另存为图片版 PPT」，选择新文件名。转换后检查字体、隐藏页与媒体播放效果。

| 设置 | 可选项 |
| --- | --- |
| 转换引擎 | 自动选择（优先 PowerPoint）、PowerPoint、WPS 演示 |
| 长边像素 | 1920、2560、3840，按原比例输出 |
| 图片格式 | JPEG 均衡、JPEG 更小体积、PNG 无损 |

## 哪些页面会保留？

| 页面内容 | 默认 | 开启「视频页也转为图片」 |
| --- | --- | --- |
| 文字、图表、静态图片或普通动画 | 转为整页图片 | 转为整页图片 |
| GIF 动图 | 保留整页 | 保留整页 |
| 视频，包括同时含 GIF 的页面 | 保留整页 | 转为整页图片 |

转成图片后，动画和视频无法播放，文字不能直接编辑或搜索。保留的页面仍可编辑，可能包含备注。此工具不提供加密或脱敏功能。对外分享前请检查文件内容。

## 从源码构建

在安装了 .NET Framework 4.x 和 WPF 的 64 位 Windows 上，下载并解压仓库源码，在项目根目录运行 `build.cmd`。构建脚本使用系统的 C# 编译器，将界面、背景和图标嵌入同目录生成的 `SlideStill.exe`。

## 许可

[MIT + NO CLAUDE (MITNC-1.0)](LICENSE)
