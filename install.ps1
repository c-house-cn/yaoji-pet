#Requires -Version 5.1
[CmdletBinding()]
param(
    [switch]$NoShortcut,
    [switch]$NoLaunch,
    [string]$InstallDir = (Join-Path $env:LOCALAPPDATA 'Programs\YaojiPet\v1.0.0'),
    [string]$ShortcutDirectory = [Environment]::GetFolderPath('DesktopDirectory')
)
$ErrorActionPreference = 'Stop'
if ($env:OS -ne 'Windows_NT' -or ![Environment]::Is64BitOperatingSystem) { throw '需要 64 位 Windows。' }
$fx = (Get-ItemProperty -LiteralPath 'HKLM:\SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full' -Name Release -ErrorAction SilentlyContinue).Release
if ($fx -lt 528040) { throw '请先从 Microsoft 安装 .NET Framework 4.8 或更高版本。' }
$url = 'https://github.com/c-house-cn/yaoji-pet/releases/download/v1.0.0/YaojiPet.exe'
$expected = '8C44506A7CC64767419DDA767D19F12690567502D0D8F80C794C422E2118F065'
$install = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($InstallDir)
[void][IO.Directory]::CreateDirectory($install)
$exe = Join-Path $install '窑鸡模拟器.exe'
function Assert-YaojiHash([string]$Path) {
    if ((Get-FileHash -LiteralPath $Path -Algorithm SHA256).Hash -ne $expected) {
        throw "SHA-256 校验失败，安装已中止。请检查文件 $Path"
    }
}
if (!(Test-Path -LiteralPath $exe)) {
    $tempFile = Join-Path $install ([guid]::NewGuid().ToString('N') + '.part')
    $oldProtocol = [Net.ServicePointManager]::SecurityProtocol
    $ProgressPreference = 'SilentlyContinue'
    try {
        if ($PSVersionTable.PSVersion.Major -eq 5) {
            [Net.ServicePointManager]::SecurityProtocol = $oldProtocol -bor [Net.SecurityProtocolType]::Tls12
        }
        Invoke-WebRequest -UseBasicParsing -Uri $url -OutFile $tempFile -TimeoutSec 120
        Assert-YaojiHash $tempFile
        [IO.File]::Move($tempFile, $exe)
    } finally {
        [Net.ServicePointManager]::SecurityProtocol = $oldProtocol
        if ([IO.File]::Exists($tempFile)) { Remove-Item -LiteralPath $tempFile }
    }
}
Assert-YaojiHash $exe
Write-Output "程序已校验 $exe"
if (!$NoShortcut) {
    if (!$ShortcutDirectory -or !(Test-Path -LiteralPath $ShortcutDirectory -PathType Container)) {
        throw '找不到快捷方式目录。可指定 -ShortcutDirectory 或使用 -NoShortcut。'
    }
    $shell = New-Object -ComObject WScript.Shell
    $link = Join-Path $ShortcutDirectory '窑鸡模拟器.lnk'
    if (Test-Path -LiteralPath $link) {
        $sc = $shell.CreateShortcut($link)
        if ($sc.TargetPath -ne $exe -or $sc.Arguments) {
            Write-Warning "同名快捷方式指向其他程序或包含额外参数，已保留原文件。可直接运行 $exe"
        } else {
            Write-Output "已有快捷方式 $link"
        }
    } else {
        $sc = $shell.CreateShortcut($link)
        $sc.TargetPath = $exe
        $sc.WorkingDirectory = $install
        $sc.IconLocation = "$exe,0"
        $sc.Description = '窑鸡模拟器'
        $sc.Save()
        Write-Output "已创建快捷方式 $link"
    }
}
if (!$NoLaunch) {
    $mutex = $null
    if ([Threading.Mutex]::TryOpenExisting('Local\ClayPet-3f0a', [ref]$mutex)) {
        $mutex.Dispose()
        Write-Output '窑鸡模拟器已经在运行。若要切换版本，请先右键收摊，再打开新版。'
    } else {
        $pet = Start-Process -FilePath $exe -WorkingDirectory $install -PassThru
        if ($pet.WaitForExit(1600)) { throw '程序启动后退出，请检查是否已运行其他版本。' }
        Write-Output "窑鸡模拟器已启动，进程号 $($pet.Id)"
    }
}
