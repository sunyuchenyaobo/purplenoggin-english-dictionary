param(
    [switch]$Run,
    [switch]$AutoStart
)

$ErrorActionPreference = "Stop"
$BaseDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$Src = Join-Path $BaseDir "HoverDict.cs"
$Out = Join-Path $BaseDir "HoverDict.exe"

# Compatibility pre-checks (Windows 10 1803+ / Windows 11 x64)
if (-not [Environment]::Is64BitOperatingSystem) {
    throw "Unsupported OS architecture: 64-bit Windows 10 (1803+) or Windows 11 is required."
}
$osBuild = [Environment]::OSVersion.Version.Build
if ($osBuild -lt 17134) {
    Write-Warning "Detected Windows build $osBuild. Windows 10 1803 (Build 17134) or later is required for built-in winsqlite3.dll and WinRT OCR."
}
if (-not (Test-Path "C:\Windows\System32\winsqlite3.dll")) {
    throw "Missing C:\Windows\System32\winsqlite3.dll. Please upgrade to Windows 10 1803+ / Windows 11."
}
if (-not (Test-Path "C:\Windows\System32\WinMetadata\Windows.Media.winmd")) {
    throw "Missing C:\Windows\System32\WinMetadata\Windows.Media.winmd (WinRT OCR metadata)."
}

# Check installed OCR language packs (non-fatal warning)
try {
    Add-Type -AssemblyName System.Runtime.WindowsRuntime
    [Windows.Media.Ocr.OcrEngine, Windows.Foundation, ContentType = WindowsRuntime] | Out-Null
    $ocrLangs = [Windows.Media.Ocr.OcrEngine]::AvailableRecognizerLanguages | ForEach-Object { $_.LanguageTag }
    $hasEn = ($ocrLangs | Where-Object { $_ -like "en-*" }).Count -gt 0
    $hasZh = ($ocrLangs | Where-Object { $_ -like "zh-*" }).Count -gt 0
    if (-not $hasEn -or -not $hasZh) {
        Write-Warning "Installed Windows OCR languages: $($ocrLangs -join ', '). For best bilingual OCR, install both English (US) and Chinese (Simplified) language packs in Windows Settings -> Time & language -> Language & region."
    }
} catch {
    Write-Warning "Could not query Windows OCR language packs: $($_.Exception.Message)"
}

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
    $sc.Description = "purplenoggin English Dictionary - Bilingual Hover Dictionary"
    $sc.Save()
    Write-Host "Added to Windows Startup: $lnkPath"
}

if ($Run) {
    if (-not (Test-Path (Join-Path $BaseDir "ecdict.db"))) {
        Write-Warning "ecdict.db not found yet. Run 'python build_db.py' first before launching."
    } else {
        Start-Process -FilePath $Out -WorkingDirectory $BaseDir
        Write-Host "Launched HoverDict.exe"
    }
}
