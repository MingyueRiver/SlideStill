@echo off
set fx=%windir%\Microsoft.NET\Framework64\v4.0.30319
"%fx%\csc.exe" /nologo /target:winexe /resource:SlideStill.ico /resource:Wave.png /resource:Glass.xaml /win32icon:SlideStill.ico /out:SlideStill.exe /codepage:65001 /r:"%fx%\WPF\PresentationFramework.dll" /r:"%fx%\WPF\PresentationCore.dll" /r:"%fx%\WPF\WindowsBase.dll" /r:System.Xaml.dll /r:Microsoft.CSharp.dll /r:System.Drawing.dll /r:System.IO.Compression.dll /r:System.Xml.Linq.dll app.cs

