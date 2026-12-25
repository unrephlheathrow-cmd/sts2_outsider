---
name: sts2-spearguard-dev
description: >-
  Architecture standard, API notes, and handoff runbook for the Slay the Spire 2
  Spear Guard (着甲侍卫 / internal ID SpearGuard) character mod (pure BaseLib on STS2 v0.115.0).
  Use this skill whenever creating, modifying, localizing, testing, or planning SpearGuard
  cards, powers, relics, commands, hooks, or patches.
---

# SpearGuard（着甲侍卫）Mod 开发与交接指南（BaseLib / STS2 v0.115.0）

本 Skill 为 **SpearGuard（着甲侍卫）** 独立角色 Mod 的开发规范入口。执行任何编码或设计任务前，**先读取以下两份文档**：
1. [开发与交接文档.md](../../../docs/SpearGuard/开发与交接文档.md)（当前进度、架构速查、86 卡 / 10 遗物 / 3 药水映射表、已验证 API、踩坑清单与构建命令）
2. [着甲侍卫_角色与架构设计文档.md](../../../docs/SpearGuard/着甲侍卫_角色与架构设计文档.md)（玩法定稿、数值表与 M3~M4 路线图）

## Project Token Guardrails
- **Hard Ignore:** Never search, list, or read `SpearGuard/.godot/`, `SpearGuard/dist/`, `*.import`, or binary assets (`images/**/*.png`) unless explicitly requested.
- **Sibling Isolation:** Never modify `ShoreMagician/`, `LoneSwordKnight/`, or `Liadrin/` during SpearGuard tasks.
- **Loop Circuit Breaker:** Stop after at most 2 consecutive build/test fix attempts for the same error; summarize root cause and ask.

## 一、不可违反的硬性规则

1. **仅用纯 BaseLib，严禁混用 RitsuLib**：基类统一用 `SpearGuardCardModel`（加 `[Pool(typeof(SpearGuardCardPool))]`）、`SpearGuardPowerModel`、`SpearGuardRelicModel`、`SpearGuardPotionModel`。
2. **唯一指令入口**：对峙施加、空手施加、连携派发必须分别走 `SpearGuardCmd.ApplyStandoff`、`SpearGuardCmd.ApplyUnarmed`、`SpearGuardCmd.ResolveLockedLinkedCards`。
3. **四大机制红线**：
   - **计数器 / 节奏**：挂载于 `SpearGuardModel` 的 `SpireField<PlayerCombatState, CombatTracker>`，绝不绑死 `TarnishedMedal`；打出前计数用 `GetCrossTurnPlayCountBeforeCard`，回合内上张牌用 `WasPreviousCardTypeThisTurn`。
   - **连携（`LINKED`）**：`BeforeCardPlayed` 打出一刻锁定手牌其余连携牌（按 `ILinkedCard.LinkedPriority` 降序 + 左到右）→ 主动牌结算完后依次触发 → `CardCmd.Discard` 正常弃置（可触发奇巧）且不计入出牌数；`linkedCount` 不含源牌，新抽连携牌不参与当轮。
   - **对峙（`StandoffPower`）**：`+75%` / `+75%`、`Debuff` + `Counter` 每敌方回合结束 `-1`（敌方回合施加跳过该次），且**仅限 `Character.SpearGuard` 玩家自身**享增伤与承受非对峙敌惩罚（不影响其他队友）；非对峙敌惩罚由 `SpearGuardModel.ModifyDamageMultiplicative` 实时判定（零补丁）；施加对峙的牌必须实现 `IStandoffApplierCard`。
   - **跨 Mod 全局词条**：`CAUTIOUS`（谨慎）与 `RETRIEVE`（寻回）经 `SharedKeywordRuntime` + `SharedKeywordUnifyPatch`（`ModelDb.Init` Prefix `Priority.Low`）与兄弟 Mod 统一为单一规范 `CardKeyword` 枚举，并对全 Mod 角色与原版角色生效。
   - **空手（`UnarmedPower`）**：`PowerType.Buff`（防人工制品误挡）、`UnarmedDamagePatch` 改写 `Hook.ModifyDamage` 基础伤为 `5m`、`SkipCard` 豁免授予源卡；矛回手仅为美术表现。
4. **本地化与测试铁律**：
   - **文案规范（四行警戒线）**：对齐原版 STS2 简洁文风，卡牌描述超过 **4 行**必须精简；已在正文中出现的词条（如 `连携：...`）使用 `AutoKeywordPosition.None`，禁止再单独渲染一行词条名；禁止用括号罗列边界情况、互斥规则或实现细节（如不写 `（不足则不生效）`、`（不含主动打出牌）` 等）。
   - `SpearGuard/localization/zhs/*.json` 与 `eng/*.json` 必须 100% 键位对齐；SmartFormat 战斗条件块必须用 **`{InCombat:...|}`**。
   - 改 JSON 或新增 `.png` 后**必须先 `dotnet publish -c Release`（执行 Godot `--import` 并重打 `SpearGuard.pck`），再运行 `build/test.ps1`**。
   - `SpearGuardCode/Tests/` 仅 `ExportDebug` 编译，`Release` 排除；严禁在 `Tests/` 中定义不带 `[Pool]` 的 `CardModel` 子类。

## 二、标准命令速查

```powershell
$dotnet = Join-Path $env:LOCALAPPDATA 'Microsoft\dotnet\dotnet.exe'
$env:DOTNET_ROOT = Join-Path $env:LOCALAPPDATA 'Microsoft\dotnet'

# 构建 Release 并重新打包 SpearGuard.pck（排除 Tests/）
& $dotnet publish 'd:\experiment\sts2_outsider\SpearGuard\SpearGuard.csproj' -c Release --no-restore --nologo

# 运行全部无头自动化测试（ExportDebug）
powershell -ExecutionPolicy Bypass -File 'd:\experiment\sts2_outsider\SpearGuard\build\test.ps1'
```

完成新批次卡牌或机制并通过测试后，同步更新 `docs/SpearGuard/开发与交接文档.md`、`docs/SpearGuard/着甲侍卫_角色与架构设计文档.md` 与 `SpearGuard/README.md`。
