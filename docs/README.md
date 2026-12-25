# Outsider 文档中心

本目录集中存放 **Outsider** 仓库（`ShoreMagician` / `LoneSwordKnight` / `SpearGuard`）全部面向开发与协作的设计文档、交接手册与测试说明，方便开发者与 Agent 统一查阅。

> 当前目标游戏版本基线：**Slay the Spire 2 v0.115.0** + **BaseLib ≥ 3.4.8**（.NET 9.0 / C# 13）。

## 按角色导航

### 海岸术士（`ShoreMagician` / Coastal Sorcerer）
- [开发架构标准.md](./ShoreMagician/开发架构标准.md) — 工程规范、核心架构与构建发布标准
- [角色与卡牌设定.md](./ShoreMagician/角色与卡牌设定.md) — 角色设定、机制与全卡牌数值文档
- [新卡逻辑审查与实装报告.md](./ShoreMagician/新卡逻辑审查与实装报告.md) — 卡牌实装审查与行为核验报告

### 孤剑爵士（`LoneSwordKnight` / Lone Sword Knight）
- [开发与交接文档.md](./LoneSwordKnight/开发与交接文档.md) — 单一技术真相源、源码速查、全 88 卡 / 10 遗物 / 3 药水映射与美术完成度
- [孤剑爵士_角色与架构设计文档.md](./LoneSwordKnight/孤剑爵士_角色与架构设计文档.md) — 角色视觉锚点、核心机制定稿与路线图
- [孤剑爵士_卡牌名称汇总.md](./LoneSwordKnight/孤剑爵士_卡牌名称汇总.md) — 全 88 张卡中英文名校对表
- [PLAYTEST_GUIDE.txt](./LoneSwordKnight/PLAYTEST_GUIDE.txt) — 测试玩家安装与测试说明模板

### 着甲侍卫（`SpearGuard` / Spear Guard）
- [开发与交接文档.md](./SpearGuard/开发与交接文档.md) — 当前进度、架构速查、全 86 卡 / 10 遗物 / 3 药水映射、矛头图标与 10/10 矢量遗物图标、已验证 API 与构建命令
- [着甲侍卫_角色与架构设计文档.md](./SpearGuard/着甲侍卫_角色与架构设计文档.md) — 玩法定稿、数值表与路线图
- [PLAYTEST_GUIDE.txt](./SpearGuard/PLAYTEST_GUIDE.txt) — 测试玩家安装与测试说明模板

> **跨角色全局词条**：`ShoreMagician`、`LoneSwordKnight`、`SpearGuard` 均内置 `SharedKeywordRuntime` + `SharedKeywordUnifyPatch`；任意安装其一或多个 Mod 时，`谨慎（CAUTIOUS）` 与 `寻回（RETRIEVE）` 自动统一为单一规范 `CardKeyword` 枚举，并对全部 Mod 角色与原版角色生效。

## 常用构建与测试命令

```powershell
# 统一发布打包（3 单选 + 1 三合一）
powershell -ExecutionPolicy Bypass -File build/release_all.ps1

# 跳过 Godot 资源导入快速打包
powershell -ExecutionPolicy Bypass -File build/release_all.ps1 -SkipGodotImport

# 单角色无头测试（必须在 Release 构建之前执行，或随后重新构建 Release）
powershell -ExecutionPolicy Bypass -File ShoreMagician/build/test.ps1
powershell -ExecutionPolicy Bypass -File LoneSwordKnight/build/test.ps1
powershell -ExecutionPolicy Bypass -File SpearGuard/build/test.ps1
```

## Agent 开发规范入口

- `.agents/skills/sts2-shoremagician-dev/SKILL.md`
- `.agents/skills/sts2-shoremagician-art-anim/SKILL.md`
- `.agents/skills/sts2-loneswordknight-dev/SKILL.md`
- `.agents/skills/sts2-spearguard-dev/SKILL.md`
