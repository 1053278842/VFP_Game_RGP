# VFP_Game_RGP

**VFP 6 写的 2D 射击小游戏：鼠标瞄准、放技能、躲弹幕、打 Boss。**

高三时用 Visual FoxPro 6.0 做的小游戏，灵感来自《元气骑士》。整个游戏是一个 VFP 表单 + 一个类库（`ai.vcx`），2026 年补了可移植化路径、缺失的图标，以及一个自带运行时的 exe。

![VFP](https://img.shields.io/badge/Visual%20FoxPro-6.0%20%2F%209.0-blue)
![Windows](https://img.shields.io/badge/platform-Windows-lightgrey)
![Package](https://img.shields.io/badge/package-exe-success)

![主界面](images/hero.png)

## 这是什么

- 一个 880 × 625 的 VFP 表单：左边是等级/攻击/血量/速度面板和技能按钮，右边是战斗区。
- 玩家用鼠标瞄准、按 `F` 开火；敌人由 `ai.vcx` 里的类实例化，靠 Timer 驱动移动、弹幕和 Boss 行为。
- 原本写死在 `E:\new!\`、`F:\new!\new!\` 的路径已经改成相对路径，整个文件夹可以搬到任意位置运行。

## 能干什么

- **想玩一局**：Release 里的 exe 自带 VFP 9 运行时，解压即玩，不用装 FoxPro。
- **想读代码**：`start.prg` 是入口，`fire.scx` 是主表单，`ai.vcx` 是敌人/子弹类库。
- **想改数值**：血量、攻击、速度、冷却都是表单 Load 里的 `PUBLIC` 变量，改完重新编译即可。
- **想加敌人**：在 `ai.vcx` 里复制一个类、改贴图和 AI 计时器，再在 `fire.scx` 里挂一个 Timer。
- **想控场**：技能 6（`jn_st`）是「时停」，触发后屏幕变暗、所有 AI 和子弹冻结 5 秒。
- **想重新打包**：`docs/getting-started.md` 写了用 VFP 9 重新 BUILD EXE 的完整步骤。

## Quick Start

**推荐：直接下载 exe**

1. 下载 [Release](https://github.com/1053278842/VFP_Game_RGP/releases) 里的 `RGP_Game-1.0.0.exe`
2. 双击，选一个空文件夹解压并运行
3. 看到标题为 `Microsoft Visual FoxPro` 的窗口，中间是 `RGP` 表单即可开玩

**从源码运行（需要 VFP 9）**

```powershell
# 需要 VFP 9（安装版或绿色版都行）
powershell -ExecutionPolicy Bypass -File scripts\run.ps1 -Vfp9 "C:\Program Files (x86)\Microsoft Visual FoxPro 9\vfp9.exe"
```

`scripts/run.ps1` 会生成带绝对路径的 `config.fpw`，执行 `run.prg`：设置默认目录 → 加载 `ai.vcx` → `DO FORM fire`。

## 怎么玩

| 操作 | 说明 |
| --- | --- |
| 移动鼠标 | 瞄准，准星位置决定射击方向 |
| `F` | 开火（基础弹幕，可升级为多发/狙击） |
| 界面 `u` / `l` / `d` / `r` 按钮 | 上/左/下/右移动 |
| 技能按钮（`W` 等） | 点击释放对应技能，有冷却 |
| 技能 6（`jn_st`） | 时停 5 秒：画面变暗，敌人和子弹全部冻结 |
| 手动/自动 | 切换自动开火 |

目标：清掉不断刷新的小怪，撑到 Boss，打掉 Boss 的血条。

## 怎么实现的

```mermaid
flowchart LR
    A["Timer 驱动"] --> B["玩家输入<br/>鼠标瞄准 + F 开火"]
    B --> C["生成子弹<br/>p1_zd 实例"]
    A --> D["AI 类实例<br/>dog / magic / tms / boss"]
    C --> E["碰撞与扣血"]
    D --> E
    E --> F["刷新界面<br/>LV / HP / SP"]
```

- 游戏循环不是一个主循环，而是表单上十几个 `Timer`：移动、刷怪、子弹、技能冷却、Boss 行为各管一摊。
- 敌人是 `ai.vcx` 里的 `image` 类：`ai_dog`、`ai_magic`、`ai_tms`、`ai_boss_slm`，每个类带自己的移动/攻击方法。
- 子弹用 `AddObject("p1_zd", "p1_zd")` 动态创建，速度方向由鼠标坐标和玩家坐标算出，`Tag` 里存速度分量。

## 打包

| 方式 | 说明 | 产物 |
| --- | --- | --- |
| 已打包 | 7-Zip 自解压 + VFP 9 运行时 | `RGP_Game-1.0.0.exe`（约 5.6 MB） |
| 源码运行 | 需要 VFP 9 | `vfp9.exe -c config.fpw` |
| 重新编译 | VFP 9 里 `BUILD EXE` | `dist\rgp.exe` + 运行时 DLL |

## 文档

| 文档 | 内容 |
| --- | --- |
| [docs/getting-started.md](docs/getting-started.md) | 环境、运行、重新编译、目录结构 |
| [docs/architecture.md](docs/architecture.md) | 表单结构、Timer、类库、数据流 |
| [docs/usage.md](docs/usage.md) | 操作、技能、胜负条件 |
| [docs/troubleshooting.md](docs/troubleshooting.md) | 常见报错与排查 |
| [docs/changes.md](docs/changes.md) | 2026 年相对原版的改动 |
| [docs/performance.md](docs/performance.md) | 性能优化记录（去空转、去宏、实体上限） |

## 说明

- 原项目写于高三，VFP 6.0 工程，只有源码和少量素材，**大部分敌人/技能贴图没有提交**。运行时缺图的位置会显示 VFP 的红色占位框，这是原仓库素材缺失，不是程序错误。
- 已补的素材：主角 `贴图\主角色贴图.bmp`、子弹 `贴图\未标题-1.bmp`、技能图标 `精灵.png`。
- 游戏窗口是 VFP 的“在屏幕中”表单，因此 exe 启动后先看到 VFP 主窗口，中间才是游戏；这是 VFP 6 工程的原始形态，随包的启动器提供托盘/热键退出。
- 只支持 Windows；exe 自带运行时，不需要安装 FoxPro。
- 退出：解压包里的 `RGP_Launcher.exe` 会在托盘放一个图标，按 `Ctrl+Alt+Q` 或右键托盘「退出游戏」即可结束；如果用 `rgp.exe` 直接启动，VFP 主窗口是 in-screen 表单的外框，关闭表单后进程会结束。

<details>
<summary>English</summary>

A small 2D shooter written in Visual FoxPro 6.0 (a high-school project inspired by Soul Knight). One form (`fire.scx`) plus a class library (`ai.vcx`) with dog / magic / turret / boss AI classes, driven by VFP timers. The 2026 update makes paths portable, restores a few sprites, and ships a self-contained Windows exe with the VFP 9 runtime.

</details>