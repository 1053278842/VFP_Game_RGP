# 快速开始

## 环境要求

| 用途 | 要求 |
| --- | --- |
| 直接玩 | Windows 10 / 11，无需安装 VFP（exe 自带运行时） |
| 从源码运行 | Visual FoxPro 9.0（或 6.0） |
| 重新编译 | Visual FoxPro 9.0 + `app.ico`（仓库已带） |

## 直接玩 exe

1. 从 [Release](https://github.com/1053278842/VFP_Game_RGP/releases) 下载 `RGP_Game-1.0.0.exe`
2. 双击，选择一个空文件夹（例如 `D:\RGP`）解压
3. 解压完成后会自动运行 `rgp.exe`

启动后会看到标题为 `Microsoft Visual FoxPro` 的主窗口，中间是 `RGP` 表单。关闭表单即可退出。

## 从源码运行

VFP 工程不依赖注册表也能跑（把 VFP 9 的安装目录当成绿色版即可）：

```powershell
powershell -ExecutionPolicy Bypass -File scripts\run.ps1 -Vfp9 "C:\Program Files (x86)\Microsoft Visual FoxPro 9\vfp9.exe"
```

`run.ps1` 会生成带绝对路径的 `config.fpw`（`COMMAND=DO <仓库>\run.prg`），再以 `-c<路径>` 启动 VFP。

`run.prg` 做三件事：把默认目录切到脚本所在目录、加载 `ai.vcx`、`DO FORM fire`。

> VFP 的 `-c` 开关必须把路径紧跟在 `-c` 后面（`-cC:\...\config.fpw`），不能写成 `-c C:\...`，否则 VFP 会把配置当脚本执行。

## 重新编译 EXE

在 VFP 9 里：

1. 新建一个空目录，把 `start.prg`、`fire.scx`、`fire.SCT`、`ai.vcx`、`ai.vct`、`app.ico` 复制进去
2. 启动 VFP，命令窗口依次执行：

```foxpro
SET DEFAULT TO ("你的目录")
CREATE PROJECT build NOWAIT
_VFP.Projects[1].Files.Add("start.prg")
_VFP.Projects[1].Files.Add("fire.scx")
_VFP.Projects[1].Files.Add("ai.vcx")
QUIT
```

3. 重新启动 VFP，继续执行：

```foxpro
SET DEFAULT TO ("你的目录")
BUILD EXE rgp.exe FROM build.pjx
```

4. 把 `rgp.exe` 和下面这些运行时文件放在同一目录：

| 文件 | 作用 |
| --- | --- |
| `vfp9r.dll` | VFP 运行时核心 |
| `vfp9renu.dll` / `vfp9rchs.dll` | 英文 / 中文资源 |
| `vfp9t.dll` | 线程化运行时 |
| `msvcr71.dll` / `msvcp71.dll` | VC++ 7.1 运行库 |
| `gdiplus.dll` | GDI+ |
| `MSXML3*.dll` / `MSXML4*.dll` | XML（VFP 启动时可能用到） |

5. 数据文件也要一起带：`skill.dbf`、`贴图\`、`精灵.png`、`底纹.jpg`、`app.ico`

## 目录结构

```
VFP_Game_RGP/
├── start.prg        # 入口：设置目录 → DO FORM fire
├── run.prg          # 从源码运行时的入口（额外加载 ai.vcx）
├── config.fpw       # VFP 启动配置（COMMAND=DO run.prg）
├── fire.scx/.SCT    # 主表单（界面 + 游戏逻辑）
├── ai.vcx/.vct      # 类库：子弹、敌人、Boss
├── skill.dbf        # 技能表（表单数据环境）
├── app.ico          # 窗口/EXE 图标
├── 贴图/            # 主角、子弹素材
├── 精灵.png         # 技能图标
├── 底纹.jpg         # 背景
├── images/          # README 截图
├── docs/            # 本文档
└── README.md
```

## 常见目录问题

- 默认目录由 `run.prg` / `start.prg` 自动设置，不再依赖 `E:\new!\` 或 `F:\new!\new!\`。
- 图片使用相对路径（`贴图\主角色贴图.bmp`），整个文件夹可以随意移动。
- `fire.scx` 的 `Load` 里已删掉 `SET DEFAULT TO e:\new!\`，改为由入口脚本设置。