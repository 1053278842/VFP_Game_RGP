# 相对原版的改动

原项目只提交了 VFP 6 的源码（`fire.scx`、`ai.vcx`、`start.prg`）和少量素材，README 写着「需要 vfp6.0 运行环境。未打包」。2026 年为「能直接玩、能对外介绍」做了以下改动。

## 修复

| 问题 | 现象 | 处理 |
| --- | --- | --- |
| 硬编码 `E:\new!\` | 不在这个路径就报错 | `start.prg` / `run.prg` 用 `JUSTPATH(SYS(16))` 自动设置目录；表单 Load 里的 `SET DEFAULT` 改为注释 |
| 硬编码 `F:\new!\new!\ai.vcx` | 类库路径不存在，开表单报错 | 删掉表单 Init 里的 `SET CLASSLIB`，改由入口脚本 `SET CLASSLIB TO (FULLPATH('ai.vcx'))` 加载 |
| 缺 `app.ico` | `BUILD EXE` 卡在「Locate File」 | 补了一个 64×64 的 `app.ico` |
| 缺 `READ EVENTS` | 编译出的 EXE 一闪而过 | `start.prg` 末尾加 `READ EVENTS`，表单加 `Destroy → CLEAR EVENTS` |
| 设计期贴图指向作者桌面 | `..\vs\...loading.gif`、`..\鼠.ico` 全红叉 | 技能按钮改指 `精灵.png`，主角/子弹改相对路径 `贴图\...` |
| 类库 `image` 类没有 Picture | 敌人全是红叉 | 给 `p1_zd`、`ai_dog`、`ai_magic`、`ai_magic_zd`、`ai_tms`、`ai_boss_slm` 补 `Picture = "贴图\未标题-1.bmp"` |
| 默认窗口标题 `Form1` | 看不出是什么游戏 | 改成 `RGP` |
| 背景图多余 | 2026 版曾把 `底纹.jpg` 设成表单背景，实际是多余装饰 | 已从表单 `Picture` 移除，运行时为纯色背景 |

## 新增

| 文件 | 用途 |
| --- | --- |
| `run.prg` / `config.fpw` | 从源码一键运行（设置目录、加载类库、打开表单） |
| `app.ico` | 缺失的工程图标 |
| `images/` | 截图 |
| `docs/` | 本套文档 |
| `README.md` | 落地页 |

## 退出与窗口

- 原版 `start.prg` 用了 `SET SYSMENU OFF`，编译后 VFP 主窗口没有系统菜单，看起来「关不掉」。
- 新版去掉了 `SET SYSMENU OFF`，窗口恢复菜单栏；另外随包提供 `RGP_Launcher.exe`，托盘图标 + `Ctrl+Alt+Q` 可随时结束游戏。
- 表单仍是 VFP 6 的 in-screen 形态，所以外面仍有一层 VFP 主窗口，这是原工程的结构。

## 发布

- `RGP_Game-1.0.0.exe`：7-Zip 自解压包，内含 `rgp.exe` + VFP 9 运行时 + 素材，解压即玩。
- 没有把 VFP 运行时 DLL 提交进仓库（体积大且属于微软再分发组件），只放在 Release 附件里。

## 没有改的部分

- 游戏逻辑、数值、技能、Boss 行为保持原样。
- 表单仍然是 VFP 6 的 in-screen 形态（`ShowWindow = 0`），所以外面会有一层 VFP 主窗口。
- 原仓库缺失的敌人贴图没有补画，运行时仍是红叉占位框——这是素材问题，不是逻辑问题。

## v1.0.4 退出修复

- 启动器新增红色「退出游戏」按钮，位置在游戏窗口右上角。
- 退出时用 `Kill()` 结束 `rgp.exe`，失败回退到 `taskkill /F`；启动器进程异常退出时由 Job Object 带走游戏进程。
- 去掉了 VFP 主窗口的关闭按钮：VFP 6 的 in-screen 窗口不处理 WM_CLOSE，原来的 X 点了没反应。