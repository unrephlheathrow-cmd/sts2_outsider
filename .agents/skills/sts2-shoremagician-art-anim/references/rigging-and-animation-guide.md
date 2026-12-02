# Godot 4.5 骨骼蒙皮（Skeleton2D + Polygon2D）与动作设计手册

---

## 一、为什么用原生 `Skeleton2D + Polygon2D` 替代逐帧切图

- **60fps 丝滑插值**：动作间可用 `AnimationPlayer.play(&"idle", 0.12, 1.0, false)` 做无缝混合过渡，彻底告别 12fps 逐帧跳变。
- **显著瘦身 `.pck`**：用 4 张蒙皮图层替代 15~30 张逐帧图，实测 `ShoreMagician.pck` 直接缩减 **5.25 MB**（`25.33 MB → 20.08 MB`）。
- **粒子随骨骼实时拖尾**：将 `GPUParticles2D`（设 `local_coords = false`）直接挂在末端 `Bone2D`（如 `staff_hook`）下，挥杖或举杖时自动在空中划出丝滑海雾轨迹。

---

## 二、Godot 4.5 蒙皮网格（`.tscn`）最小可运行规范

经本地 Godot 4.5.1 OpenGL3 实机验证，稳定零报错的蒙皮写法如下：
1. **网格生成（规则网格三角化 + 1 格膨胀）**：
   - 扫描透明 PNG 的非透明像素包围盒（`A > 6`），按网格步长切分（`960×900` 战斗图用 `24~28px`，`2560×1440` 选人图用 `52~64px`）。
   - 标记命中非透明像素的格子并向外膨胀 1 格（防边缘抗锯齿像素被裁切），每格拆成 2 个三角形。
   - `Polygon2D` 属性设置：`antialiased = true`、`uv = polygon`（直接用画布像素坐标，零 UV 换算误差）、`skeleton = NodePath("../../Skeleton2D")`。
2. **骨骼与归一化权重**：
   - `Skeleton2D` 与 `Meshes` 为同级兄弟节点，位于同一 `(0, 0)` 原点。
   - 每个 `Bone2D` 的 `position` 必须与 `rest = Transform2D(1, 0, 0, 1, x, y)` 严格一致；末端叶骨骼显式写 `auto_calculate_length_and_angle = false` + `length` + `bone_angle`。
   - `bones = ["bone/path", PackedFloat32Array(...), ...]` 中每个顶点在所有骨骼上的权重之和必须严格归一化为 **`1.0`**。

---

## 三、实战中踩过并彻底解决的 6 个核心坑点

1. **刚性武器防「面条化」+ 双袖自动 IK 混合（战斗 `StaffArmsMesh`）**：
   - **坑**：把长木杖分成上下两根串联骨骼，挥杖时木杖会像橡胶一样弯折。
   - **解**：将 `staff_grip` 直接挂在 `chest` 下（同时控 `position` 和 `rotation`）。沿杖身中轴线把整根木杖、黄金弯钩与双握拳全部设 **`100% staff_grip`**（绝对刚性！）；前袖按横坐标从肩部（`chest`）向袖口（`staff_grip`）做 `SmoothStep` 过渡，后小臂从腋下（`chest`）向手腕（`staff_grip`）做 `SmoothStep` 过渡——挥击和举杖时双袖自动贴合躯干平滑拉伸，杖身笔直如铁。
2. **脚底贴地防滑步（战斗 `BodyMesh`）**：
   - 根据左右靴底实际 `y` 坐标（右靴底略高 `~780..816`，左靴底 `~805..842`），用 `SmoothStep` 将靴底顶点权重平滑锁到 `root`；下蹲蓄力或前踏突刺时膝盖与袍摆自然弯折，双脚纹丝不动。
3. **画布裁切边锚定防「露直线」（选人 `CloakMesh` / `TorsoMesh`）**：
   - **坑**：贴着画布底边（`y=1440`）或右边（`x=2560`）被裁平的衣摆，在披风向上翻卷时会把平直的裁切边抬入视野形成穿帮。
   - **解**：在距底边/右边约 `80~100px` 范围内用 `SmoothStep` 把顶点平滑混合到 **`100% hips`**（静止根骨），让披风上缘的银边自由做波浪起伏，而裁切底边始终死锁在画布边界外。
4. **Godot 2D 旋转方向口诀（Y 轴向下，顺时针为正）**：
   - 指向**左侧或左下**的披风骨骼（如 `cloak_0..3`）：**正角度（`+θ`）= 顺时针 = 向上/向后扬起**；**负角度（`-θ`）= 逆时针 = 向下垂落**！
   - 施法唤潮、前冲挥击时给披风链正角度即可产生迎风猎猎后扬的效果，阵亡时给负角度即可自然摊落地面。
5. **`AnimationPlayer` 切态防卡骨铁律**：
   - `attack` / `cast` / `hurt` / `die` / `revive` 中改动过的**每一条骨骼与节点轨道**，都必须在 `idle` 动画中显式打上关键帧，否则战斗中动作被打断切回 `idle` 时，未设关键帧的骨骼会永久卡在上个动作的极值姿态。
   - 非循环动作末尾加方法轨道调用 `AnimationPlayer.play(&"idle", 0.12, 1.0, false)`；唯独 `die` 不切回 `idle`（定格倒地态）。
6. **战斗攻防动作幅度克制准则**：
   - `attack` 挥杖累计总转角（`chest.rotation + staff_grip.rotation`）控制在 **`+28° ~ +34°`**（约 `0.50 rad`）最利落且袖口绝不过度拉伸；超过 `+43°` 容易让前臂袖口拉长显假。

---

## 四、STS2 战斗动作触发矩阵与设计节奏

### 1. 引擎与 BaseLib 默认触发（基础必做 6 组）
- `idle`（循环，`autoplay`）：2.8s 呼吸起伏 + 4 节相移披风海风波浪 + 帽尖/帽檐延迟柔摆 + 钩口/眼部呼吸微光。
- `attack`（0.52s）：`0.11s` 蓄力回撤 → `0.21s` 前踏突刺挥杖 + 披风后甩 + 爆发雾效 → `0.34s` 缓冲收招 → `0.52s` 混合回 `idle`。
- `cast`（0.72s，**STS2 原版防御/技能/能力牌默认共用**）：`0.16s` 下蹲聚能 → `0.34s` 挺身高举钩杖唤潮 + 披风高扬 + 青蓝提亮与爆发粒子 → `0.52s` 余韵 → `0.72s` 回 `idle`。
- `hurt`（0.38s）：`0.08s` 后仰闪红回缩 → `0.20s` 回弹 → `0.38s` 回 `idle`。
- `die`（0.85s，不循环、不回 `idle`）：`0.22s` 踉跄后倾、停海雾 → `0.85s` 瘫倒垂帽渐暗定格。
- `revive`（0.56s）：从低伏半透明姿态伴青光爆发起身复原 → 回 `idle`。

### 2. 进阶扩展动作（配合用户 GIF 审查后落入 `AnimationPlayer`）
- `defend`（独立防御水幕姿态，在格挡牌中主动触发）
- `attack_heavy`（重攻/高费终结大挥击）
- `low_health`（低血量疲惫喘息待机，对标静默猎手 `low_health_loop`）
- `relaxed`（放松待机，商店/非战斗复用）
- 专属牌特写动作（类似静默猎手 `shiv`，由卡牌代码调用 `CreatureCmd.TriggerAnim` 触发）

---

## 五、本地 Godot 4.5.1 GPU 实机渲染验收与打包命令

### 1. 实机渲染验收（`--rendering-driver opengl3`）
- 在本机 GPU 上直接实例化场景并 `anim.seek(t, true)` + `await process_frame` × 2 后保存 `root.get_texture().get_image().save_png(...)`：
  ```powershell
  $godot = 'D:\download\Godot_v4.5.1-stable_win64.exe\Godot_v4.5.1-stable_win64_console.exe'
  & $godot --path 'd:\experiment\sts2_shoremagician\ShoreMagician' --rendering-driver opengl3 --resolution 1280x720 -s '<scratch>\capture_scene.gd' -- 'res://ShoreMagician/scenes/char_select_bg.tscn' '<out_dir>' char_select
  ```
- **选人场景验收必加外框**：`capture_scene.gd` 中必须把 `char_select_bg.tscn` 包在 1:1 复刻的 `AnimatedBg`（`PRESET_FULL_RECT`, `offset=(-388,-80,+252,+40)`, `pivot=(1280,600)`, `scale=(1.1,1.1)`）里，渲染结果才与游戏内完全一致！
- **预期无害日志提示**：独立 Godot 进程加载 `shore_magician.tscn` / `merchant.tscn` / `rest_site.tscn` 时，会提示找不到游戏本体脚本 `res://src/Core/Nodes/.../*.cs` 或 `res://scenes/ui/selection_reticle.tscn`（它们在运行时位于 `sts2.dll` / `SlayTheSpire2.pck` 中）；Godot 仍会完整渲染全部节点与 `AnimationPlayer`，不影响实机画面验收。

### 2. 标准编译、导入、打包与 `SteamUpload` 同步校验闭环
```powershell
$dotnet   = "$env:LOCALAPPDATA\Microsoft\dotnet\dotnet.exe"
$godot    = 'D:\download\Godot_v4.5.1-stable_win64.exe\Godot_v4.5.1-stable_win64_console.exe'
$proj     = 'd:\experiment\sts2_shoremagician\ShoreMagician'
$modsDir  = 'd:\driver\steam\steamapps\common\Slay the Spire 2\mods\ShoreMagician'
$steamDir = 'd:\experiment\sts2_shoremagician\SteamUpload'

# 1. C# 编译（若改动了 .cs）
& $dotnet build "$proj\ShoreMagician.csproj" -c Release --no-restore

# 2. Godot Headless 资源重导入（新增或替换任意 PNG 后必跑！）
& $godot --headless --audio-driver Dummy --path $proj --import --quit

# 3. 打包 PCK
& $godot --headless --audio-driver Dummy --path $proj -s build/pack_mod.gd -- ($modsDir.Replace('\','/') + '/ShoreMagician.pck') ShoreMagician

# 4. 同步到 SteamUpload 并校验仅 3 文件 + SHA256 一致
Copy-Item -Force "$modsDir\ShoreMagician.dll","$modsDir\ShoreMagician.pck","$modsDir\ShoreMagician.json" $steamDir
```
