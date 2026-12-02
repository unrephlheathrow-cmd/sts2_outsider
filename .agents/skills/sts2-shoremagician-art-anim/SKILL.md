---
name: sts2-shoremagician-art-anim
description: >-
  Art production, image cutout, card/UI/relic asset integration, and Godot 4.5
  Skeleton2D+Polygon2D rigging & animation runbook for the Slay the Spire 2
  Coastal Sorcerer (海岸术士 / ShoreMagician) mod. Use this skill whenever
  designing prompts, cutting out transparent sprites, implementing card/relic/
  hand/UI art, building or tuning combat/char-select/rest-site/merchant
  animations, running Godot GPU visual QA, or packing ShoreMagician.pck.
---

# Coastal Sorcerer（海岸术士）美术实装与骨骼动效开发指南

本 Skill 汇总了 `ShoreMagician` Mod 在 **卡面/UI/角色美术实装**、**图像抠图与修补**、**Godot 4.5 原生 `Skeleton2D + Polygon2D` 骨骼蒙皮动画** 及 **实机 GPU 逐帧验收** 中的核心技巧、避坑经验与全部操作接口。代码与机制规则请配合兄弟 Skill [sts2-shoremagician-dev](../sts2-shoremagician-dev/SKILL.md) 使用。

---

## 一、硬性安全与工程铁律

1. **零第三方依赖（系统安全红线）**：
   - **禁止**安装任何 `pip`、`npm`、`npx` 包或调用外部脚本/网络下载工具。
   - 全程仅使用本机已有工具：
     - **图像处理 / 网格与 `.tscn` 生成**：Windows PowerShell + 内置 `.NET System.Drawing`（注意 `Add-Type` 为 **C# 5 语法**：禁止 `$"..."`、`using var`、目标类型 `new()`）。
     - **WebP 解码 / GPU 渲染验收 / 资源导入 / `.pck` 打包**：本机 Godot `D:\download\Godot_v4.5.1-stable_win64.exe\Godot_v4.5.1-stable_win64_console.exe`。
     - **C# Release 编译**：`& "$env:LOCALAPPDATA\Microsoft\dotnet\dotnet.exe" build "d:\experiment\sts2_shoremagician\ShoreMagician\ShoreMagician.csproj" -c Release --no-restore`。
2. **高清原图严禁经聊天框传输**：
   - 聊天框上传图片会被自动压缩降采样为 `1024px` 宽有损 JPG（如 `5504×3072` 会被压成 `1024×571` / `98 KB`），导致选人界面等大图发糊。
   - **标准交接法**：请用户直接把高清原图放进 `_dev_archive/art_refs/` 对应子目录并告知文件名，再由本机直接读取处理。
3. **修改前必备份、临时文件不污染工程**：
   - 替换任何现有 `.tscn` 或美术图层前，先备份至 `_dev_archive/old_assets/`。
   - 所有一次性脚本、坐标网格图、GPU 验收拼图放在当前对话的 `scratch/` 目录，**严禁**留在 `ShoreMagician/` 中被 `pack_mod.gd` 打进 `.pck`。
4. **发布目录双校验**：
   - 每次资源或代码更新后，游戏目录 `d:\driver\steam\steamapps\common\Slay the Spire 2\mods\ShoreMagician\` 与上传目录 `d:\experiment\sts2_shoremagician\SteamUpload\` **必须且仅包含完全一致的 3 个文件**（`ShoreMagician.dll`、`ShoreMagician.pck`、`ShoreMagician.json`），并用 SHA256 校验 `[MATCH]`。

---

## 二、三大标准作业流

### 流程 A：卡面 / 遗物 / 能力 / 联机手势等静态美术实装
1. **写 Prompt**：生成任何卡图或角色配套图前，先读 [卡牌与美术设计标准_Prompt规范.md](../../../_dev_archive/docs/卡牌与美术设计标准_Prompt规范.md)，严守 **V3 标准**（2~3 阶平涂赛璐珞、细深色外轮廓、固定角色描述块、背景纯平面图形 + 青色主特效 + ≤1 辅助色；需透明底的资源统一要求 **`solid uniform flat neutral mid-grey background, no ground shadow, no scenery`**，避免绿/紫幕溢色）。
2. **格式解码与抠图**：
   - 遇到 `.webp` 上传图，先用 Godot headless `Image.load()` 转无损 PNG（`.NET System.Drawing` 不原生支持 WebP）。
   - 用四角采样灰底 + 外部 BFS 泛洪（必要时补种闭合镂空种子点，如法杖弯钩与手臂内侧）+ `2px` 边缘反预乘去灰边；遇到半透明青色雾气时，按相对局部背景的青色增量提取平滑 Alpha 并反预乘还原纯青色。
3. **按 STS2 精确规格输出 & 生成轮廓**：具体尺寸、画布锚点与 `ShoreMagician.cs` 属性接口见 [美术规格与接口手册](./references/asset-specs-and-interfaces.md)。
4. **视觉验收 → 编译（若改 C#）→ Godot `--import --quit` → `pack_mod.gd` → 同步 `SteamUpload`**。

### 流程 B：角色 2D 骨骼蒙皮与动作实装（`Skeleton2D + Polygon2D`）
1. **先打坐标网格再动手**：对原画生成带像素刻度线的网格图并用 `read_file` 目视确认所有关节、轮廓与裁切边坐标，严禁盲猜坐标。
2. **先拆层、再补底、再绑骨**：
   - 将会相互错动的部分拆成独立透明层（如战斗 4 层：`cloak`/`body`/`head`/`staff_arms`；选人 5 层：`bg`/`cloak`/`torso`/`head`/`staff_arm`；火堆 2 层：`rest_body`/`rest_staff`）。
   - **被遮挡层必须补底修补**：如法杖后方的胸腹衣褶、角色背后的选人背景（推荐 4× 降采样多尺度调和扩散 + 精细边缘松弛，彻底消除重影）。
   - 每拆完一层立刻生成棋盘格拼图用 `read_file` 验收，确认无黑边、无残影、无漏洞再生成 `.tscn`。
3. **权重与动画关键原则**（详见 [骨骼蒙皮与动作设计手册](./references/rigging-and-animation-guide.md)）：
   - 武器法杖保持 100% 刚性不弯曲，双袖在 `chest` 与 `staff_grip` 间平滑插值模拟双臂 IK；
   - 战斗双脚贴地锚定 `root`，选人界面底部/右边缘裁切像素平滑锚定 `hips` 防露白边；
   - `AnimationPlayer` 所有非循环动画在末尾以 `0.12s` 混合切回 `idle`（`die` 除外），且所有动作碰过的轨道必须在 `idle` 都有关键帧防切态卡死。
4. **强制 Godot OpenGL3 实机 GPU 渲染验收**：用本地 Godot 加载 `.tscn` 逐关键帧截图拼成对照表，肉眼检查零撕裂、零穿帮、构图精准后再打包！

### 流程 C：与用户的「GIF 动作参考」协作工作流
1. 用户先提供或审定各动作 GIF 参考（哪怕是火柴人/剪影草图，重点明确 **预备 Anticipation → 极值 Impact → 缓冲收招 Follow-through** 的节奏与挥杖弧度）。
2. Agent 按 GIF 时间轴与姿态在 `shore_magician.tscn`（或对应场景）的 `AnimationPlayer` 编写骨骼关键帧；如需拆分独立动作（如 `defend`、`attack_heavy`、`low_health`），在 `ShoreMagicianCardModel` / 角色脚本通过 `CreatureCmd.TriggerAnim` 或 `BaseLib.Utils.CustomAnimation` 分流触发。
3. Agent 用 Godot OpenGL3 渲染关键帧拼图（及可选预览帧）交用户复审，过关后再打包并同步 `SteamUpload`。

---

## 三、按需查阅的参考文档

- **具体像素尺寸、BaseLib / STS2 场景契约节点、容器偏移数学公式、`ShoreMagician.cs` 全量视觉属性**：读取 [references/asset-specs-and-interfaces.md](./references/asset-specs-and-interfaces.md)。
- **Godot 4.5 `Skeleton2D + Polygon2D` 蒙皮规范、实战踩坑集、动作触发机制、GPU 渲染验收脚本与打包命令**：读取 [references/rigging-and-animation-guide.md](./references/rigging-and-animation-guide.md)。
