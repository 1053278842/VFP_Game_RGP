# 用 VFP 9 重新编译 dist\rgp.exe
# 需要 VFP 9（或兼容的 VFP 运行时开发环境），以及仓库根目录的 app.ico
param(
    [string]$Vfp9 = ''
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$dist = Join-Path $root 'dist'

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
if (-not $exe) { throw '找不到 vfp9.exe，请用 -Vfp9 指定。' }

New-Item -ItemType Directory -Force $dist | Out-Null
$rootFull = (Resolve-Path $root).Path

# 第一步：建工程（VFP 退出时才会把 .pjx 落盘）
$mk = Join-Path $env:TEMP 'rgp_mk.prg'
$config1 = Join-Path $env:TEMP 'rgp_mk.fpw'
$code = @"
SET SAFETY OFF
SET DEFAULT TO "$rootFull"
IF FILE("build.pjx")
  DELETE FILE build.pjx
ENDIF
CREATE PROJECT build NOWAIT
_VFP.Projects[1].Files.Add("start.prg")
_VFP.Projects[1].Files.Add("fire.scx")
_VFP.Projects[1].Files.Add("ai.vcx")
QUIT
"@
[System.IO.File]::WriteAllText($mk, $code, [System.Text.Encoding]::ASCII)
[System.IO.File]::WriteAllText($config1, "COMMAND=DO $mk`r`n", [System.Text.Encoding]::ASCII)
& $exe "-c$config"1
Start-Sleep -Seconds 2

# 第二步：BUILD EXE
$bld = Join-Path $env:TEMP 'rgp_build.prg'
$config2 = Join-Path $env:TEMP 'rgp_build.fpw'
$code2 = @"
SET SAFETY OFF
SET DEFAULT TO "$rootFull"
BUILD EXE "$dist\rgp.exe" FROM build.pjx
QUIT
"@
[System.IO.File]::WriteAllText($bld, $code2, [System.Text.Encoding]::ASCII)
[System.IO.File]::WriteAllText($config2, "COMMAND=DO $bld`r`n", [System.Text.Encoding]::ASCII)
& $exe "-c$config"2

if (Test-Path (Join-Path $dist 'rgp.exe')) {
    Write-Host "完成：$dist\rgp.exe"
    Write-Host '把 rgp.exe、运行时 DLL 和素材放在同一目录即可运行，见 docs/getting-started.md。'
} else {
    throw '编译失败：没有生成 dist\rgp.exe'
}