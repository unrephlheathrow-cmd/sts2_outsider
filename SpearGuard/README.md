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

## 当前进度（M3 第七批：单人卡池 86/86 齐平 + 灰青色卡框调校）

- **内容**：**86 张卡牌**（基础 `4` 张 + 白卡攻击 `11` 张 [含 `乱刺` X 费重做、新增 `上前`] + 白卡技能 `9` 张 + 蓝卡攻击 `12` 张 + 蓝卡技能 `14` 张 + 蓝卡能力 `9` 张 + 金卡能力 `10` 张 + 金卡技能 `8` 张 + 金卡攻击 `7` 张 + 先古卡 `2` 张）、**34 个能力**、**10 件遗物**（初始 `蒙尘勋章` + 欧洛巴斯升级 `终身编制` + 普通 `1` / 罕见 `3` / 稀有 `3` / 商店 `1`）、**3 瓶药水**（`对峙药水` / `褪黑素` / `滋补药酒`）、**3 个词条**（`LINKED`、`CAUTIOUS`、`RETRIEVE` [后两者跨 Mod/原版全局统一，已由 `上前` 启用]）、**7 个补丁**（`UnarmedDamagePatch`、`TargetFilterPatch`、`GrantedLinkedDrawDescriptionPatch`、`BattleTestedPlatingPatch`、`SimplifyPatch`、`RelicMechanicsPatch`、`SharedKeywordUnifyPatch`），`zhs` / `eng` 双语键位 100% 对齐。
- **底座与测试**：跨回合全局计数器与节奏判定（支持扣除与清零、打出前倍数判定）、跨回合上张牌类型记忆（`神奇肩甲`）、手牌被动增伤与塞 `晕眩`（`过劳`）、对峙跨牌堆联动（`憎恨`）、先古卡与遗物接入（`古老牙齿` → `冲阵`、`尘封魔典` → `神奇肩甲`、`欧洛巴斯之触` → `终身编制`、`种子图鉴` 常驻“哇”旋律与愚者奖励卡、`修车手册` 故障机器人能力奖励卡、`工资卡` / `再生护手` / `终身编制` 战后快照结算）、打出一刻锁定连携（支持优先级、轮次、首张连携标记与累计张数、动态赋予连携抽牌、`简化` 主动转连携且零冲突兼容 `RitsuLib`、不计出牌数、连携后结束回合）、对峙（`+75%` / `+75%`，仅对着甲侍卫自身生效、`反侦察` 可降非目标增伤至 `+25%`、`步步为营` 独立乘区 `+50%`）、空手、默认覆甲上限 `15`（可经 `PreserveArmorPower` 提升）、盔甲银灰色卡框色盘（`H=0.59, S=0.14, V=1.42`）、跨 Mod 统一全局词条（`SharedKeywordRuntime`）及外部软兼容只读扩展；无头测试 **`153 passed, 0 failed`**（`Seed V1XH54ME5KZY`, `3.1s`）。
- **美术**：已完成 **5 个矛头角色指代图标**（`char_icon`、`char_icon_outline`、`map_marker`、`energy_icon`、`text_energy_icon` 与 `char_icon.tscn` / `energy_counter.tscn`）及 **10 / 10 件矢量扁平风遗物图标**（`64×64` + `256×256` + `64×64` 白色轮廓）；卡图、能力/药水图标与正式骨骼立绘/矛回手动画规划于 M4。
