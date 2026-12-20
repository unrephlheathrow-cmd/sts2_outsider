# 着甲侍卫（Spear Guard）

《杀戮尖塔 2》（STS2 v0.115.0 + BaseLib 3.4.8）自定义角色 Mod 开发工程。

## 目录结构

```text
SpearGuard/
├─ SpearGuard/               # Godot 资源目录（打包进 SpearGuard.pck）
│  ├─ images/                # 卡图、角色、遗物、能力、药水占位贴图与 .import
│  ├─ localization/          # 中英文（zhs / eng）本地化 JSON
│  └─ mod_image.png
├─ SpearGuardCode/           # C# 13 / .NET 9.0 源码（纯 BaseLib）
│  ├─ Abstract/              # 基类与 ILinkedCard 接口
│  ├─ Character/             # 角色、卡池、遗物池、药水池
│  ├─ Core/                  # SpearGuardModel（全局计数器/寻回/对峙光环）
│  ├─ Commands/              # SpearGuardCmd（对峙/空手/连携统一入口）
│  ├─ Keywords/              # Linked（连携）、Retrieve（寻回）
│  ├─ Powers/                # StandoffPower（对峙）、UnarmedPower（空手）
│  ├─ Cards/Basic/           # 基础打击 / 基础防御
│  ├─ Relics/                # TarnishedMedal（蒙尘勋章）
│  ├─ Patches/               # ModPatcher、UnarmedDamagePatch
│  ├─ Extensions/            # String/Player/外部软兼容只读扩展
│  └─ Tests/                 # 无头自动化测试（仅 ExportDebug 编译，Release 自动排除）
├─ build/
│  ├─ mod.build.props        # MSBuild 与 BaseLib / 游戏路径配置
│  ├─ pack_mod.gd            # PCK 打包脚本
│  ├─ test.ps1               # 启动 STS2 无头模式运行全部测试
│  └─ export_playtest.ps1    # 一键构建 Release、校验并导出测试玩家 zip
├─ SpearGuard.csproj
├─ SpearGuard.json
├─ project.godot
└─ local.props               # 本机 STS2 与 Godot 路径（已 .gitignore）
```

## 常用命令

```powershell
# 构建并打包 Release（自动排除 Tests/、更新游戏目录 mods/SpearGuard/）
dotnet publish SpearGuard.csproj -c Release --nologo

# 运行无头自动化测试（使用 ExportDebug 构建）
powershell -ExecutionPolicy Bypass -File build/test.ps1

# 一键导出测试玩家压缩包
powershell -ExecutionPolicy Bypass -File build/export_playtest.ps1 -RunTests
```

## 核心文档导航

- **新对话交接与代码开发规范**：[docs/SpearGuard/开发与交接文档.md](../docs/SpearGuard/开发与交接文档.md)（工作区已配 `.agents/skills/sts2-spearguard-dev/SKILL.md` 自动指引）
- **角色设计与全卡牌数值总表**：[docs/SpearGuard/着甲侍卫_角色与架构设计文档.md](../docs/SpearGuard/着甲侍卫_角色与架构设计文档.md)

## 当前进度（M3 第二批：6 张蓝卡能力完成）

- **内容**：**39 张卡牌**（基础 `4` 张 + 白卡攻击 `10` 张 + 白卡技能 `9` 张 + 蓝卡攻击 `10` 张 + 蓝卡能力 `6` 张，余 `3` 张待补）、**10 个能力**（`StandoffPower`、`UnarmedPower`、`StandoffDiscountPower`、`AddedHookPower`、`GrudgePower`、`YearsOnWatchPower`、`ConcealStrengthPower`、`ConcealStrengthPlusPower`、`StriveForPerfectionPower`、`PreserveArmorPower`）、**1 件初始遗物**（`TarnishedMedal`）、**2 个词条**（`LINKED`、`RETRIEVE`），`zhs` / `eng` 双语键位 100% 对齐。
- **底座与测试**：跨回合全局计数器与节奏判定、打出一刻锁定连携（支持优先级、轮次计数、不计出牌数、连携后结束回合）、本回合首攻判定、对峙（`+75%` / `+75%`、回合 `-1`、全死即解除）、空手（改基础伤为 `5`）、默认覆甲上限 `15`（可经 `PreserveArmorPower` 提升）、目标过滤（`ICustomTargetFilterCard`）、对峙施加牌减费（`IStandoffApplierCard`）、寻回及外部软兼容只读扩展；无头测试 **`68 passed, 0 failed`**。
- **美术**：暂用占位贴图与 `PlaceholderCharacterModel`，正式骨骼立绘/卡图/矛回手动画规划于 M4。
