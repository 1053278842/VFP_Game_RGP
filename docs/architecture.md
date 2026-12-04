# 原理与结构

## 一句话

一个 VFP 表单 + 一个类库：表单上的十几个 Timer 各管一摊（移动、刷怪、子弹、技能冷却、Boss 行为），类库提供敌人和子弹的“预制件”。

## 文件分工

| 文件 | 作用 |
| --- | --- |
| `fire.scx` / `.SCT` | 主表单：UI、玩家、技能、碰撞、胜负 |
| `ai.vcx` / `.vct` | 类库：`p1_zd`、`ai_dog`、`ai_magic`、`ai_magic_zd`、`ai_tms`、`ai_boss_slm` |
| `start.prg` | 编译后的 EXE 入口 |
| `run.prg` | 源码运行入口（加载类库） |
| `skill.dbf` | 技能数据，表单数据环境的 `Cursor1` |
| `贴图\` | 主角、子弹位图 |

## 表单里的对象

| 对象 | 类型 | 作用 |
| --- | --- | --- |
| `Form1` | form | 880 × 625，`AlwaysOnTop`，鼠标瞄准 |
| `p1` | image | 玩家，`贴图\主角色贴图.bmp` |
| `u` / `l` / `d` / `r` | checkbox | 四个方向的移动按钮 |
| `List1` | listbox | 技能列表（来自 `skill.dbf`） |
| `move_P1` | timer | 玩家移动 / 边界处理 |
| `ZD_BASIC` | timer | 基础子弹飞行与命中 |
| `ai_d` / `ai_dog_move` | timer | 刷狗、狗移动 |
| `ai_m` / `ai_magic_move` | timer | 刷法师、弹幕 |
| `ai_t` / `ai_tms_move` | timer | 刷炮台 |
| `ai_boss` / `AI_SLM_MOVE` | timer | Boss 行为 |
| `BASIC_cd` / `P1_BLOOD_HF` / `p1_hzl` | timer | 射速冷却、回血、后坐力 |
| `XLT` / `CDT` / `jyt` | shape | 血条、冷却条、经验条 |

## 全局变量

表单 `Load` 里定义了一大批 `PUBLIC` 变量：

```
P1_BLOOD=40        && 玩家血量
P1_ATK=5           && 玩家攻击
sp1=5, speed1=5    && 移动速度
n_zd_basic / speed_zd_basic   && 子弹数量 / 速度
AI_DOG_ATK=5, ai_dog_blood=10 && 狗
AI_magic_ATK=10, ai_magic_blood=15 && 法师
AI_tms_ATK=1,  ai_tms_blood=50  && 炮台
AI_SLM_ATK=15, ai_slm_blood=200 && Boss
jy / lv / jysx                  && 经验 / 等级 / 升级所需
```

改数值只需要改这些常量。

## 子弹怎么飞

`KeyPress` 里按 `F`：

1. 用鼠标坐标 `XC/YC` 减去玩家坐标，得到方向向量；
2. `Z = SQRT(X^2 + Y^2)`，除以 `speed_zd_basic` 得到每帧位移分量；
3. `AddObject("n_zd_basicN", "p1_zd")` 动态创建子弹；
4. 把 `INT(x/bs)`、`INT(y/bs)` 拼进 `Tag`，`ZD_BASIC` 计时器每帧从 `Tag` 里取速度移动并做碰撞。

## 敌人怎么动

`ai.vcx` 里的类都是 `image`，实例带自己的 `Tag`（方向）和血量。以 `ai_dog` 为例：

- `ai_d` 计时器按随机间隔 `AddObject` 一只狗；
- `ai_dog_move` 每帧让所有狗朝玩家移动，并检测与玩家/子弹的碰撞；
- 命中扣血，血量 ≤ 0 就 `Release` 并加经验。

Boss 多一个阶段计时器（`zd_pz_s`、`AI_SLM_MOVE`），按血量切换弹幕。

## 数据流

```mermaid
flowchart TD
    K["KeyPress (F)"] --> B["生成 p1_zd 子弹"]
    T1["move_P1"] --> P["玩家坐标 / 边界"]
    T2["ai_* 计时器"] --> E["敌人移动 / 弹幕"]
    B --> C{"命中?"}
    E --> C
    C -- 是 --> D["扣血 / 死亡 / 加经验"]
    C -- 否 --> T1
    D --> UI["刷新 LV / HP / SP / 冷却条"]
```

## 为什么看起来“只有一个窗口”

VFP 6 的表单默认 `ShowWindow = 0`（在屏幕中），所以 EXE 运行时是 VFP 主窗口里嵌着 `RGP` 表单。这是原工程的形态；2026 年尝试过改成顶层表单（`ShowWindow = 2`），但 VFP 9 运行时仍按 in-screen 处理，最终保留原样。

## 素材与占位框

原仓库只提交了主角、子弹两张位图和几张参考图，敌人/技能的贴图没有进来。VFP 的 `Image` 控件找不到图片时会画一个红叉占位框，所以运行时会看到大量红叉——这是素材缺失，不是逻辑错误。

已经补上的：

- `贴图\主角色贴图.bmp`：玩家
- `贴图\未标题-1.bmp`：子弹
- `精灵.png`：技能图标
- `底纹.jpg`：表单背景