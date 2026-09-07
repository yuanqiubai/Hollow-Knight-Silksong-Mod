# 丝之歌翻倍暴击率 (Silksong Critical Chance Plus)

基于 BepInEx 的《空洞骑士：丝之歌》MOD，用于增强「漫游者」(Wanderer) 的暴击属性，以及「工具大师」(Toolmaster) 的伤害与升级效果。

> ⚠️ 仅供个人学习与本地游玩，请勿公开分发游戏本体相关文件。

## 功能

通过 Harmony 修补 `Gameplay` 属性与 `PlayerData`，覆盖 / 放大相关数值。

### 漫游者 (Wanderer)

| 修补目标 | 效果 |
| --- | --- |
| `Gameplay.WandererCritChance` | 直接覆盖为配置的暴击率 |
| `Gameplay.WandererCritMultiplier` | 乘以暴击伤害倍率 |
| `Gameplay.WandererCritMagnitudeMult` | 乘以暴击伤害幅度倍率 |

### 工具大师 (Toolmaster)

| 修补目标 | 效果 |
| --- | --- |
| `Gameplay.ToolKitDamageIncrease` | 乘以工具包伤害增加倍数 |
| `PlayerData.ToolKitUpgrades` | 在 `Start` 时乘以工具包升级倍数 |

## 配置

配置文件由 BepInEx 首次加载时自动生成：`BepInEx/config/yuanqiubai.critical_chance_plus.cfg`，修改后重启游戏生效。

### [Wanderer]

| 键 | 默认值 | 说明 |
| --- | --- | --- |
| `CritChanceMultiplier` | 0.3 | 暴击率 |
| `CritDamageMultiplier` | 1.5 | 暴击伤害倍率 |
| `CritMagnitudeMult` | 1.0 | 暴击伤害幅度倍率 |

### [Toolmaster]

| 键 | 默认值 | 说明 |
| --- | --- | --- |
| `ToolKitDamageIncreaseMultiplier` | 2.0 | 工具包伤害增加倍数 |
| `ToolKitUpgradesMultiplier` | 2 | 工具包升级倍数 |

## 环境要求

- 游戏：Hollow Knight: Silksong
- BepInEx（含 Harmony / 0Harmony）
- .NET Framework 4.8（`net48`，C# 9.0）

## 构建

1. 将游戏目录下的 `Assembly-CSharp.dll` 以及 Unity / BepInEx 相关 DLL 放入 `_dll/`（参考 `Hollow Knight Silksong-Mod.csproj` 中的引用）。
2. 使用 Visual Studio 或 `dotnet build` 编译。
3. 将生成的 DLL 复制到游戏目录的 `BepInEx/plugins/` 下。

## 目录结构

```
Hollow Knight Silksong-Mod/
├── Hollow Knight Silksong-Mod.slnx          # 解决方案
└── Hollow Knight Silksong-Mod/              # 项目目录
    ├── Hollow Knight Silksong-Mod.csproj
    ├── Mod.cs                               # 插件入口（BepInEx）
    ├── Wanderer/                            # 漫游者暴击增强
    │   ├── EnhancedWanderer.cs              # Harmony 补丁
    │   ├── WandererConfig.cs                # 配置读取
    │   └── WandererData.cs                  # 运行时数据
    ├── Toolmaster/                          # 工具大师增强
    │   ├── EnhancedToolmaster.cs            # Harmony 补丁
    │   ├── ToolmasterConfig.cs              # 配置读取
    │   └── ToolmasterData.cs                # 运行时数据
    └── _dll/                                # 引用 DLL（已 gitignore）
```
