# Outsider — Slay the Spire 2 角色合集 Mod（BaseLib）

**Outsider** 是一个面向 *Slay the Spire 2*（v0.115.0 + BaseLib ≥ 3.4.8）的多角色 Mod 合集仓库，包含 3 个完全独立的角色 Mod。

底层构建始终保持为 **3 个独立的 Mod 产物**（各自拥有独立的 `.dll` / `.pck` / `.json`、前缀与本地化），因此可以同时支持 **三合一（全装）** 与 **单选（任选 1~2 个）** 两种游玩形式，不存在重复 ID 冲突或存档分裂问题。

## 包含角色

| 目录 / Mod ID | 中文名 | 英文名 | 核心机制 |
| :--- | :--- | :--- | :--- |
| `ShoreMagician` | 海岸术士 | Coastal Sorcerer | 附魔 / 变化 / 魔力强度 / 海风诅咒 / 谨慎 & 寻回（全局统一） |
| `LoneSwordKnight` | 孤剑爵士 | Lone Sword Knight | 正手·侧手·双手姿态 / 标记 / 谨慎 & 寻回（全局统一） |
| `SpearGuard` | 着甲侍卫 | Spear Guard | 跨回合节奏计数 / 对峙（仅限自身）/ 连携 / 空手 / 谨慎 & 寻回（全局统一） |

> 任意安装上述 **1 个或多个**角色 Mod，通用词条 **谨慎（`CAUTIOUS`）** 与 **寻回（`RETRIEVE`）** 都会通过 `SharedKeywordRuntime` + `SharedKeywordUnifyPatch` 自动统一为单一规范枚举，并对全部 Mod 角色与原版角色全局生效（无重复触发）。

## 安装说明

> 所有角色均依赖前置 Mod：**BaseLib**（≥ 3.4.8）。

### Steam 创意工坊
- **单选**：在 3 个独立 Mod 页面按需订阅任意角色。
- **三合一**：通过官方 Steam 创意工坊合集（Collection）一键订阅 `BaseLib` + 全部 3 个角色；订阅后仍可在游戏内 Mod 列表中随时单独开启或关闭某个角色。

### 离线压缩包安装
- **三合一包**（`Outsider_AllInOne_v*.zip`）：将压缩包内的 `ShoreMagician/`、`LoneSwordKnight/`、`SpearGuard/` 三个文件夹直接解压到 `<Slay the Spire 2>/mods/` 目录下即可同时启用 3 个角色；删除不需要的子文件夹即可切换为单选。
- **单选包**（`ShoreMagician_v*.zip`、`LoneSwordKnight_v*.zip`、`SpearGuard_v*.zip`）：按需解压对应角色文件夹到 `<Slay the Spire 2>/mods/`。

## 构建与发布

仓库根目录提供了统一发布脚本 `build/release_all.ps1`，一次运行即可同时产出 **3 个单选 zip 包** 与 **1 个三合一 zip 包**（输出至 `dist/`）：

```powershell
# 完整发布构建（执行 Godot 资源导入 + Release 编译 + 产出 3 单选 + 1 三合一）
powershell -ExecutionPolicy Bypass -File build/release_all.ps1

# 贴图/资源未改动时快速重打包（跳过 Godot 资源导入）
powershell -ExecutionPolicy Bypass -File build/release_all.ps1 -SkipGodotImport

# 发布前先运行各角色的无头自动化测试
powershell -ExecutionPolicy Bypass -File build/release_all.ps1 -RunTests

# 构建同时将 Release 产物直接部署到本机游戏 mods/ 目录
powershell -ExecutionPolicy Bypass -File build/release_all.ps1 -DeployToMods
```

各子项目均需本机自行准备 `local.props`（已被 `.gitignore` 忽略），配置 `<Sts2Path>` 与 `<GodotPath>`。

### 目录结构

```text
Outsider/
├── .agents/skills/        # 三个角色的开发规范 Skill
├── docs/                  # 集中存放的角色设计、架构交接文档与测试说明
│   ├── ShoreMagician/     # 海岸术士文档
│   ├── LoneSwordKnight/   # 孤剑爵士文档
│   └── SpearGuard/        # 着甲侍卫文档
├── build/
│   └── release_all.ps1    # 统一发布打包脚本（3 单选 + 1 三合一）
├── ShoreMagician/         # 海岸术士（独立 .csproj / .json / .pck）
├── LoneSwordKnight/       # 孤剑爵士（独立 .csproj / .json / .pck）
└── SpearGuard/            # 着甲侍卫（独立 .csproj / .json / .pck）
```

文档总索引见 [docs/README.md](./docs/README.md)。
