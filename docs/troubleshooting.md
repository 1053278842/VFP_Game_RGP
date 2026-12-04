# 常见问题

## 双击 exe 后一闪而过

exe 是 7-Zip 自解压包，需要一个可写目录。如果解压到 `C:\Program Files` 这类受保护目录，可能失败。换一个普通文件夹（如 `D:\RGP`）再试。

## 提示 `Visual FoxPro cannot start. Could not load resources.`

VFP 9 启动时找不到资源 DLL。检查 exe 同目录是否有：

- `vfp9r.dll`
- `vfp9renu.dll`（英文）或 `vfp9rchs.dll`（中文）
- `vfp9t.dll`
- `msvcr71.dll`、`msvcp71.dll`

缺一个都会报这个错。Release 的 exe 已经全部带上。

## 窗口里全是红叉

这是**贴图缺失**，不是程序错误。原仓库只提交了主角和子弹两张位图，敌人/技能的大部分贴图没有进来；VFP 的 Image 控件找不到图片就画红叉。

已补的素材：`贴图\主角色贴图.bmp`、`贴图\未标题-1.bmp`、`精灵.png`、`底纹.jpg`。想补全需要自己画同尺寸的 BMP 放进 `贴图\`，或改 `ai.vcx` 里对应类的 `Picture`。

## 报「文件不存在」/ 图片加载不出来

2026 年已把 `E:\new!\`、`F:\new!\new!\` 这类硬编码路径改成相对路径。如果你用的是旧代码，需要：

- 让工程位于 `E:\new!\`，类库位于 `F:\new!\new!\`；或者
- 用新版 `start.prg` / `run.prg`（自动设置默认目录）。

## 从源码运行时提示「找不到 ai.vcx」

`fire.scx` 的 `Init` 里原本写死了 `SET CLASSLIB TO f:\new!\new!\ai.vcx`，新版已改成注释，改由 `run.prg` 里的 `SET CLASSLIB TO (FULLPATH('ai.vcx')) ADDITIVE` 加载。

直接用 VFP 打开表单（不经过 `run.prg`）时，请先在命令窗口执行：

```foxpro
SET DEFAULT TO ("仓库目录")
SET CLASSLIB TO ai.vcx ADDITIVE
DO FORM fire
```

## 重新 BUILD EXE 时卡住 / 弹「Locate File: app.ico」

工程引用了 `app.ico`，缺这个文件时 VFP 会弹定位对话框。仓库已经带 `app.ico`；如果你换了目录，把它一起复制进去。

## EXE 启动后没有窗口、进程还在

`start.prg` 末尾必须有 `READ EVENTS`，表单的 `Destroy` 里要有 `CLEAR EVENTS`，否则 VFP 会在主程序结束后直接退出，或者关不掉。仓库里的版本已经加好。

## 高 DPI 下窗口模糊 / 显示不全

VFP 9 不是 DPI 感知程序，Windows 会整体缩放。可以在 exe 属性里设置「替代高 DPI 缩放行为 → 系统（增强）」，或把系统缩放调到 100%。

## 杀毒软件报毒

自解压 exe + 未签名，容易被误报。加白名单即可，或者用 7-Zip 手动解压后运行 `rgp.exe`。

## 想在没有装 VFP 的电脑上玩

用 Release 的 exe（自带运行时），或者把 `rgp.exe` 和上一节列的运行时 DLL 一起复制过去。