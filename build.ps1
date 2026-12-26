param(
    [switch]$Run,
    [switch]$AutoStart
)

$ErrorActionPreference = "Stop"
$BaseDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$Src = Join-Path $BaseDir "HoverDict.cs"
$Out = Join-Path $BaseDir "HoverDict.exe"

# Stop existing instance if running
Stop-Process -Name HoverDict -Force -ErrorAction SilentlyContinue
Start-Sleep -Milliseconds 250

$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$wpf = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\WPF"
$wm  = "C:\Windows\System32\WinMetadata"
$rt  = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\System.Runtime.WindowsRuntime.dll"

$speech = (Get-ChildItem "C:\Windows\Microsoft.NET\assembly" -Recurse -Filter "System.Speech.dll" -ErrorAction SilentlyContinue | Select-Object -First 1).FullName
if (-not $speech) {
    $speech = (Get-ChildItem "C:\Windows\Microsoft.NET" -Recurse -Filter "System.Speech.dll" -ErrorAction SilentlyContinue | Select-Object -First 1).FullName
}

if (-not (Test-Path $csc)) { throw "Missing .NET Framework 4.x compiler: $csc" }
if (-not $speech)          { throw "Could not locate System.Speech.dll" }

Write-Host "Compiling HoverDict.cs -> HoverDict.exe ..."
& $csc /nologo /target:winexe /platform:x64 /optimize+ `
    /out:"$Out" `
    /r:System.dll `
    /r:System.Core.dll `
    /r:System.Runtime.dll `
    /r:System.Drawing.dll `
    /r:System.Windows.Forms.dll `
    /r:"$speech" `
    /r:"$wpf\UIAutomationClient.dll" `
    /r:"$wpf\UIAutomationTypes.dll" `
    /r:"$wpf\WindowsBase.dll" `
    /r:"$rt" `
    /r:"$wm\Windows.Foundation.winmd" `
    /r:"$wm\Windows.Globalization.winmd" `
    /r:"$wm\Windows.Graphics.winmd" `
    /r:"$wm\Windows.Media.winmd" `
    /r:"$wm\Windows.Storage.winmd" `
    "$Src"

if ($LASTEXITCODE -ne 0) {
    throw "Compilation failed with exit code $LASTEXITCODE"
}

Write-Host "Build succeeded: $Out"

if ($AutoStart) {
    $startupDir = [Environment]::GetFolderPath("Startup")
    $lnkPath = Join-Path $startupDir "HoverDict.lnk"
    $ws = New-Object -ComObject WScript.Shell
    $sc = $ws.CreateShortcut($lnkPath)
    $sc.TargetPath = $Out
    $sc.WorkingDirectory = $BaseDir
    $sc.Description = "HoverDict - Bilingual Hover Dictionary"
    $sc.Save()
    Write-Host "Added to Windows Startup: $lnkPath"
}

if ($Run) {
    if (-not (Test-Path (Join-Path $BaseDir "ecdict.db"))) {
        Write-Warning "ecdict.db not found yet. Run 'python build_db.py' first before launching."
    } else {
        explorer.exe "$Out"
        Write-Host "Launched HoverDict.exe"
    }
}
