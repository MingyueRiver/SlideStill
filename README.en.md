<p align="center">
  <img src="docs/icon.png" width="94" alt="SlideStill app icon">
</p>

<h1 align="center">SlideStill · 定格</h1>

<p align="center"><strong>Turn slides into images. Keep the videos you need.</strong></p>

<p align="center">
  <a href="README.md">简体中文</a> · <strong>English</strong>
</p>

<p align="center">
  <img alt="Windows" src="https://img.shields.io/badge/Windows-0078D4?style=flat-square">
  <img alt="PowerPoint or WPS" src="https://img.shields.io/badge/PowerPoint%20%7C%20WPS-C74B24?style=flat-square">
  <a href="LICENSE"><img alt="MIT + NO CLAUDE" src="https://img.shields.io/badge/MITNC--1.0-NO%20CLAUDE-51489E?style=flat-square"></a>
</p>

A missing font on the presentation computer can wrap a title or shift a table. SlideStill uses PowerPoint or WPS Presentation on your PC to render each ordinary slide as a single full-slide image in a new `.pptx` file. By default, slides with videos or animated GIFs stay intact.

<p align="center">
  <img src="docs/preview.png" width="460" alt="SlideStill in Chinese with 2560 pixels and balanced JPEG selected, and video flattening off">
</p>

**[Download for Windows](https://github.com/MingyueRiver/SlideStill/releases/latest/download/SlideStill.exe)** · [Release notes and checksums](https://github.com/MingyueRiver/SlideStill/releases)

## Quick start

You need Windows and **either desktop PowerPoint or a desktop version of WPS Presentation that supports COM automation**. A compatible WPS installation is enough. SlideStill processes presentations locally without uploading them.

1. Run `SlideStill.exe` and drop a `.ppt` or `.pptx` file onto the window, or click **选择演示文稿** (Choose presentation).
2. Start with the defaults. **自动选择** (Auto) tries PowerPoint first, then WPS Presentation if PowerPoint cannot start.
3. Click **另存为图片版 PPT** (Save as image-based PPT) and choose a new filename. Open the result to check hidden slides, typography and video playback.

> [!TIP]
> If you designed your deck in WPS, select **WPS 演示** under **转换引擎** (Rendering engine). Open the original in that application first to check fonts and line breaks.

## Choose image quality

| Use case | Long edge in pixels | Format |
| --- | ---: | --- |
| Sharing smaller files by email or chat | 1920 | JPEG · 更小体积 (Smaller file) |
| Classroom presentations and project pitches | 2560 | JPEG · 均衡 (Balanced) |
| Fine lines, equations and small text | 3840 | PNG · 无损 (Lossless) |

SlideStill preserves the aspect ratio. At a **long edge** of 2560 pixels, a 16∶9 slide renders at 2560 × 1440 and a 4∶3 slide at 2560 × 1920. Higher resolutions cannot restore missing detail in the original images.

## Videos and animated GIFs

**视频页也转为图片** (Flatten video slides too) is off by default. The switch applies to the **entire slide**, including its text, shapes and media.

| Slide content | Off (default) | On |
| --- | --- | --- |
| Text, charts, static GIFs or ordinary animations | Flatten | Flatten |
| Animated GIF without video | Keep intact | Keep intact |
| Video, with or without an animated GIF | Keep intact | Flatten |

For example, take a 20-slide deck with a video on slide 6, an animated GIF on slide 12 and no other media. By default, SlideStill flattens 18 slides and keeps two intact. With the switch on, it flattens 19 and keeps only slide 12 intact.

> [!IMPORTANT]
> Text in flattened slides is no longer directly editable or searchable. Animations and videos on those slides no longer play. Preserved slides remain editable and may include speaker notes. Hidden slides are retained. Check for sensitive content before sharing. Flattening provides neither encryption nor redaction.

## Build from source

On 64-bit Windows with .NET Framework 4.x and WPF, extract the complete source tree and run this command from the project root.

```powershell
.\build.cmd
```

The script uses the system C# compiler and embeds `Glass.xaml`, `Wave.png` and `SlideStill.ico` in `SlideStill.exe`. Running the application still requires one of the presentation engines listed above. The current executable is unsigned.

## License

SlideStill uses the **[MIT + NO CLAUDE License (MITNC-1.0)](LICENSE)**, which includes additional restrictions concerning Anthropic and Claude. Read the full terms before using, modifying or redistributing the project.
