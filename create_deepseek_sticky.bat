@echo off
echo Creating DeepSeek Sticky Project...

:: Create project folder
mkdir DeepSeekSticky 2>nul
cd DeepSeekSticky

:: Create .csproj file
echo ^<Project Sdk="Microsoft.NET.Sdk"^> > DeepSeekSticky.csproj
echo. >> DeepSeekSticky.csproj
echo   ^<PropertyGroup^> >> DeepSeekSticky.csproj
echo     ^<OutputType^>WinExe^</OutputType^> >> DeepSeekSticky.csproj
echo     ^<TargetFramework^>net6.0-windows^</TargetFramework^> >> DeepSeekSticky.csproj
echo     ^<UseWindowsForms^>true^</UseWindowsForms^> >> DeepSeekSticky.csproj
echo     ^<ImplicitUsings^>enable^</ImplicitUsings^> >> DeepSeekSticky.csproj
echo   ^</PropertyGroup^> >> DeepSeekSticky.csproj
echo. >> DeepSeekSticky.csproj
echo   ^<ItemGroup^> >> DeepSeekSticky.csproj
echo     ^<PackageReference Include="Microsoft.Web.WebView2" Version="1.0.2365.46" /^> >> DeepSeekSticky.csproj
echo   ^</ItemGroup^> >> DeepSeekSticky.csproj
echo. >> DeepSeekSticky.csproj
echo ^</Project^> >> DeepSeekSticky.csproj

:: Create Program.cs
echo using System; > Program.cs
echo using System.Windows.Forms; >> Program.cs
echo. >> Program.cs
echo namespace DeepSeekSticky >> Program.cs
echo { >> Program.cs
echo     internal static class Program >> Program.cs
echo     { >> Program.cs
echo         [STAThread] >> Program.cs
echo         static void Main() >> Program.cs
echo         { >> Program.cs
echo             ApplicationConfiguration.Initialize(); >> Program.cs
echo             Application.Run(new Form1()); >> Program.cs
echo         } >> Program.cs
echo     } >> Program.cs
echo } >> Program.cs

:: Create simple Form1.cs (basic version)
echo using System; > Form1.cs
echo using System.Drawing; >> Form1.cs
echo using System.Windows.Forms; >> Form1.cs
echo using Microsoft.Web.WebView2.WinForms; >> Form1.cs
echo. >> Form1.cs
echo namespace DeepSeekSticky >> Form1.cs
echo { >> Form1.cs
echo     public partial class Form1 : Form >> Form1.cs
echo     { >> Form1.cs
echo         private WebView2 webView; >> Form1.cs
echo. >> Form1.cs
echo         public Form1() >> Form1.cs
echo         { >> Form1.cs
echo             InitializeComponent(); >> Form1.cs
echo             InitializeWebView(); >> Form1.cs
echo             SetupForm(); >> Form1.cs
echo         } >> Form1.cs
echo. >> Form1.cs
echo         private void SetupForm() >> Form1.cs
echo         { >> Form1.cs
echo             this.Text = "DeepSeek Sticky"; >> Form1.cs
echo             this.Size = new Size(400, 700); >> Form1.cs
echo             this.StartPosition = FormStartPosition.Manual; >> Form1.cs
echo             this.Location = new Point(Screen.PrimaryScreen.WorkingArea.Width - 420, 50); >> Form1.cs
echo             this.TopMost = true; >> Form1.cs
echo             this.MinimizeBox = true; >> Form1.cs
echo             this.MaximizeBox = true; >> Form1.cs
echo             this.FormBorderStyle = FormBorderStyle.Sizable; >> Form1.cs
echo         } >> Form1.cs
echo. >> Form1.cs
echo         private async void InitializeWebView() >> Form1.cs
echo         { >> Form1.cs
echo             webView = new WebView2(); >> Form1.cs
echo             webView.Dock = DockStyle.Fill; >> Form1.cs
echo             this.Controls.Add(webView); >> Form1.cs
echo             await webView.EnsureCoreWebView2Async(); >> Form1.cs
echo             webView.Source = new Uri("https://chat.deepseek.com"); >> Form1.cs
echo         } >> Form1.cs
echo. >> Form1.cs
echo         protected override void OnFormClosing(FormClosingEventArgs e) >> Form1.cs
echo         { >> Form1.cs
echo             webView?.Dispose(); >> Form1.cs
echo             base.OnFormClosing(e); >> Form1.cs
echo         } >> Form1.cs
echo     } >> Form1.cs
echo } >> Form1.cs

:: Create Form1.Designer.cs
echo namespace DeepSeekSticky > Form1.Designer.cs
echo { >> Form1.Designer.cs
echo     partial class Form1 >> Form1.Designer.cs
echo     { >> Form1.Designer.cs
echo         private System.ComponentModel.IContainer components = null; >> Form1.Designer.cs
echo. >> Form1.Designer.cs
echo         protected override void Dispose(bool disposing) >> Form1.Designer.cs
echo         { >> Form1.Designer.cs
echo             if (disposing && (components != null)) >> Form1.Designer.cs
echo             { >> Form1.Designer.cs
echo                 components.Dispose(); >> Form1.Designer.cs
echo             } >> Form1.Designer.cs
echo             base.Dispose(disposing); >> Form1.Designer.cs
echo         } >> Form1.Designer.cs
echo. >> Form1.Designer.cs
echo         private void InitializeComponent() >> Form1.Designer.cs
echo         { >> Form1.Designer.cs
echo             this.components = new System.ComponentModel.Container(); >> Form1.Designer.cs
echo             this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font; >> Form1.Designer.cs
echo             this.ClientSize = new System.Drawing.Size(800, 450); >> Form1.Designer.cs
echo             this.Text = "Form1"; >> Form1.Designer.cs
echo         } >> Form1.Designer.cs
echo     } >> Form1.Designer.cs
echo } >> Form1.Designer.cs

:: Create build scripts
echo dotnet build > build.bat
echo dotnet run > run.bat
echo dotnet clean > clean.bat

echo.
echo Project created successfully!
echo Files created:
dir /b
echo.
echo To build and run:
echo 1. Run 'build.bat'
echo 2. Run 'run.bat'
pause