---
name: sts2-loneswordknight-dev
description: >-
  Architecture standard, API notes, art prompt index, and handoff runbook for
  the Slay the Spire 2 Lone Sword Knight (孤剑爵士 / internal ID LoneSwordKnight)
  character mod (pure BaseLib on STS2 v0.113.1). Use this skill whenever creating,
  modifying, localizing, testing, generating card/relic/potion art for, or
  planning LoneSwordKnight cards, powers, relics, potions, commands, hooks, or
  patches.
---

# LoneSwordKnight（孤剑爵士）Mod 开发与交接指南（BaseLib / STS2 v0.113.1）

本 Skill 为 **LoneSwordKnight（孤剑爵士）** 独立角色 Mod 的开发与美工入口。执行任何编码、改牌、写 Prompt 或合图任务前，**先读取以下文档**：
1. [开发与交接文档.md](../../../LoneSwordKnight/docs/开发与交接文档.md)（当前进度、全 88 卡 / 10 遗物 / 3 药水映射、美术缺口、已验证 API、踩坑清单与构建发布命令）
2. [孤剑爵士_角色与架构设计文档.md](../../../LoneSwordKnight/docs/孤剑爵士_角色与架构设计文档.md)（角色视觉锚点、核心机制定稿与 M1~M5 路线图）
3. 美工批量出图时，按分类查阅 `LoneSwordKnight/docs/` 下的 **V4.1** 卡面 Prompt 文档（详见 [开发与交接文档.md](../../../LoneSwordKnight/docs/开发与交接文档.md) 第四节索引）。

## Project Token Guardrails
- **Hard Ignore:** Never search, list, or read `LoneSwordKnight/.godot/`, `LoneSwordKnight/dist/`, `*.import`, or bulk PNGs under `images/` unless explicitly requested.
- **Sibling Isolation:** Never modify `ShoreMagician/`, `SpearGuard/`, or `Liadrin/` during LoneSwordKnight tasks.
- **Zero Third-Party Installs:** Do not run `pip install` or `npm install` for image processing; use PowerShell `.NET System.Drawing` (C# 5 syntax only) or Godot headless scripts.
- **Loop Circuit Breaker:** Stop after at most 2 consecutive build/test fix attempts for the same error; summarize root cause and ask.

## 一、不可违反的硬性规则

1. **仅用纯 BaseLib，严禁混用 RitsuLib**：基类统一用 `LoneSwordCardModel`（加 `[Pool(typeof(LoneSwordKnightCardPool))]`）、`LoneSwordPowerModel`、`LoneSwordRelicModel`、`LoneSwordPotionModel`。
2. **唯一指令入口（`LoneSwordCmd`）**：姿态切换必须走 `LoneSwordCmd.EnterStance` / `ExitStance`；标记施加与触发必须走 `LoneSwordCmd.ApplyMark` / `TriggerMark`（保留 `CurrentMarkApplyBatchId` 语义供 `BountyList` 等按批次触发）。
3. **核心机制红线**：
   - **三姿态互斥**：`ForehandStancePower`（正手，下张攻击牌 `-1` 费）、`BackhandStancePower`（侧手，下次卡牌格挡 `×2`）、`TwoHandedStancePower`（双手，下张牌打击/格挡 `×2`），触发后退出（触发 `IOnStanceChanged`）。
   - **跨角色全局词条**：`LoneSwordKeywords.Cautious`（谨慎：每回合限主动 1 张，被动打出如惊逃/傻瓜/倾泻/奇巧不受限也不耗次）与 `LoneSwordKeywords.Retrieve`（寻回：洗牌时直接移入手牌不占抽牌），由 `LoneSwordModel`（`SpireField<PlayerCombatState, TurnTracker>`）驱动。
   - **巅峰形态（`GrandmasterFormPower`）**：通过 `RareMechanicsPatch` 的 4 个 Prefix 保护敌人身上的 `VulnerablePower`、`WeakPower`、`PoisonPower`、`MarkPower` 不被递减、减少或移除。
   - **先古遗物升级**：`TouchOfOrobas.RefinementUpgrades` 通过 `RareMechanicsPatch` 将 `LionCrest` 映射为 `HereditaryInsignia`。
4. **本地化与美术打包铁律**：
   - `LoneSwordKnight/localization/zhs/*.json` 与 `eng/*.json` 必须 100% 键位对齐（`STS001` 分析器强校验）。
   - `CopyToModsFolderOnBuild` 在所有非 Debug 配置都会拷贝 DLL 到游戏 `mods/LoneSwordKnight/`：**必须先跑 `-c Testing`（或 `test.ps1`），最后再跑 `-c Release`**。
   - `build/pack_mod.gd` 跳过裸 `.png`、仅打包 `.import` 与 `.godot/imported/*.ctex`：**写入任何新图片后必须先执行 Godot `--import --quit`，再打包 `.pck`**。
   - `LoneSwordKnightCode/Tests/` 仅非 Debug/Release 配置编译，严禁在 `Tests/` 定义不带 `[Pool]` 的 `CardModel` 子类。
5. **V4.1 卡面 Prompt 规范**：默认仅传 1~2 张原版 STS2 卡图（`_dev_archive/art_refs/sts2_vanilla_card_refs/`）作参考，**默认不传设定图**；常规卡 `500×380`（4:3）、能力卡居中适配圆形裁切、先古卡 `500×702`（竖幅 5:7）；英文 Prompt 禁止出现剑术术语、作品名与图内文字。

## 二、标准命令速查

```powershell
$dotnet = Join-Path $env:LOCALAPPDATA 'Microsoft\dotnet\dotnet.exe'
$godot  = 'D:\download\Godot_v4.5.1-stable_win64.exe\Godot_v4.5.1-stable_win64_console.exe'
$root   = 'd:\experiment\sts2_shoremagician\LoneSwordKnight'
$outPck = 'd:\driver\steam\steamapps\common\Slay the Spire 2\mods\LoneSwordKnight\LoneSwordKnight.pck'

# 1. 新图片写入后刷新 .import / .ctex
& $godot --headless --path $root --import --quit

# 2. 编译 Testing（含 Tests/ 与 STS001 校验）
& $dotnet build "$root\LoneSwordKnight.csproj" -c Testing --no-restore

# 3. 编译 Release（必须最后执行！排除 Tests/ 并部署 DLL/JSON 至 mods/）
& $dotnet build "$root\LoneSwordKnight.csproj" -c Release --no-restore

# 4. 打包 PCK 至游戏 mods 目录
& $godot --headless --path $root -s build/pack_mod.gd -- $outPck LoneSwordKnight

# 5. 运行无头自动化测试 / 导出测试玩家 zip
powershell -ExecutionPolicy Bypass -File "$root\build\test.ps1"
powershell -ExecutionPolicy Bypass -File "$root\build\export_playtest.ps1" -RunTests
```

完成新批次美工合入、卡牌或机制调整后，同步更新 `LoneSwordKnight/docs/开发与交接文档.md`、`LoneSwordKnight/docs/孤剑爵士_角色与架构设计文档.md` 与 `LoneSwordKnight/README.md`。
