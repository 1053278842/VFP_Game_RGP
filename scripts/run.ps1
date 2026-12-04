# 用 VFP 9 从源码启动游戏（不需要安装 VFP，绿色版也可以）
param(
    [string]$Vfp9 = ''
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot

# 1. 找 vfp9.exe
$candidates = @(
    $Vfp9,
    $env:VFP9,
    'C:\Program Files (x86)\Microsoft Visual FoxPro 9\vfp9.exe',
    'C:\Program Files\Microsoft Visual FoxPro 9\vfp9.exe'
)
$exe = $null
foreach ($c in $candidates) {
    if ($c -and (Test-Path $c)) { $exe = (Resolve-Path $c).Path; break }
}
if (-not $exe) {
    throw '找不到 vfp9.exe。请用 -Vfp9 参数指定，或设置环境变量 VFP9。'
}

# 2. 生成带绝对路径的启动配置（VFP 只认 config.fpw 这个文件名）
$config = Join-Path $root 'config.fpw'
$run = (Resolve-Path (Join-Path $root 'run.prg')).Path
[System.IO.File]::WriteAllText($config, "COMMAND=DO $run`r`n", [System.Text.Encoding]::ASCII)

Write-Host "VFP:  $exe"
Write-Host "游戏: $root"
& $exe "-c$config"