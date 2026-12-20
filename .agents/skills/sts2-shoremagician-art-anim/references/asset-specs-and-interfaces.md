# 美术规格、场景契约与 BaseLib 接口手册（STS2 v0.115.0）

> 所有尺寸、节点名、容器偏移和属性名均已直接核实自 `SlayTheSpire2.pck`（静默猎手/铁甲战士实包）、`sts2.dll`、`BaseLib 3.4.8` 与当前 `ShoreMagician` 工程。

---

## 一、全量美术资源规格与接口速查表

| 资产类型 | 目标路径（`res://ShoreMagician/...`） | 规范尺寸 / 格式 | 对应代码接口 / 备注 | 当前状态 |
|---|---|---|---|---|
| **普通卡图** | `images/cards/<id>.png` | `500×380`（4:3 裁切） | `ShoreMagicianCardModel` + `StringExtensions.CardImagePath`（缺图回退 `todo.png`） | 已接入 |
| **先古卡图** | `images/cards/<id>.png` | `500×702`（竖幅） | 同上，构图注意上下安全区 | 已接入 |
| **能力图标** | `images/powers/<id>.png` & `_big.png` | `64×64` + `256×256` | `PowerImagePath` / `BigPowerImagePath` | 已接入 |
| **遗物图标** | `images/relics/<id>.png` / `_big.png` / `_outline.png` | `64×64` + `256×256` + `64×64` 轮廓 | `_outline` 为**纯白实心剪影**（原图 Alpha 向外扩张 `~1.8px` 平滑羽化） | 已接入 |
| **美味饼干（角色定制）** | `images/relics/shoremagician_cookie{_big,,_outline}.png` | 同遗物 3 件套 | `ShoreMagician.CustomYummyCookie => new RelicIconData(big, packed, outline)`；**必须带 `res://`**（`RelicImageOverridePatch` 不会自动补前缀） | ✅ 已实装 |
| **联机 4 手势** | `images/character/hands/multiplayer_hand_{point,rock,paper,scissors}.png` | **`422×1200`** 透明竖图 | `CustomArmPointing/Rock/Paper/ScissorsTexturePath`；指尖贴近顶边（`point` `y≈18`、`scissors` `y≈28`、`paper` `y≈36`、`rock` `y≈118` 对齐手腕），袖口向下延伸至 `y=1180` 并在 `y=1030..1180` 垂直渐隐 | ✅ 4 套齐备 |
| **选人背景 5 层** | `images/character/char_select_layer_{bg,cloak,torso,head,staff_arm}.png` | **`2560×1440`** 无损 PNG | `CustomCharacterSelectBg => "res://ShoreMagician/scenes/char_select_bg.tscn"`（原生 2K 超采样，对标静默猎手 `2561×1201`） | ✅ 已实装 |
| **战斗蒙皮 4 层** | `images/character/rig/combat_{cloak,body,head,staff_arms}.png` | `960×900` 透明 PNG | `CustomVisualPath => "res://ShoreMagician/scenes/shore_magician.tscn"` | ✅ 已实装 |
| **商店放松立绘** | `images/character/shore_magician_merchant.png` | `960×960` 透明 PNG | `CustomMerchantAnimPath => "res://ShoreMagician/scenes/merchant.tscn"` | ✅ 已实装 |
| **火堆端坐 2 层** | `images/character/shore_magician_rest_{body,staff}.png` | `640×720` 透明 PNG | `CustomRestSiteAnimPath => "res://ShoreMagician/scenes/rest_site.tscn"` | ✅ 已实装 |
| **选人头像 & 锁定** | `images/character/char_select_{icon,locked}.png` | `264×390` | `CustomCharacterSelectIconPath` / `LockedIconPath` | ✅ 已实装 |
| **顶栏头像 & 轮廓** | `images/character/char_icon{_outline,}.png` | `128×128` | `CustomIconPath`（`char_icon.tscn`）/ `CustomIconTexturePath` / `Outline` | ✅ 已实装 |
| **大地图棋子** | `images/character/map_marker.png` | `128×128`（原版 `43×60` 竖棋子） | `CustomMapMarkerPath`（可后续升级为独立巫师帽棋子） | ⚠️ 暂复用头像 |
| **牌面迷你能量标** | `images/character/text_energy_icon.png` | `24×24` | 牌面内嵌 `[E]` 能量图标 | ✅ 已实装 |
| **战斗能量球** | `scenes/energy_counter.tscn` + `images/character/energy_icon.png` | `128×128`（原版拆 5 层） | `CustomEnergyCounterPath`；`NEnergyCounter.cs` 自动旋转 `%RotationLayers` 下子节点，可拆出旋转水纹内环 + 前后粒子 | ⚠️ 待升动效 |
| **选人转场遮罩** | `materials/transitions/..._transition_mat.tres` | `2560×1200` **纯黑白灰度图** | `CustomCharacterSelectTransitionPath`（Shader 按 `threshold` 从白到黑扫屏） | ⬜ 待补（可选） |
| **出牌轨迹拖尾** | `scenes/vfx/card_trail_*.tscn` | Ribbon/Particle 场景 | `CustomTrailPath` | ⬜ 待补（可选） |
| **Mod 图标 & 创意工坊封面** | `ShoreMagician/mod_image.png` / `_dev_archive/steam_assets/workshop_preview.png` | `256×256` / `512×512` | Mod 列表缩略图与 Steam 封面（`workshop_preview.png` 不放入 `SteamUpload/`） | ✅ 已实装 |

---

## 二、四大角色场景的 STS2 节点契约与精确对齐参数

### 1. 选人界面背景（`scenes/char_select_bg.tscn`）—— **最易踩坑的容器偏移！**
实查原版 `scenes/screens/character_select_screen.tscn`，游戏挂载背景的父容器 `AnimatedBg` 参数为：
```ini
anchors_preset = 15
offset_left = -388.0
offset_top = -80.0
offset_right = 252.0
offset_bottom = 40.0
scale = Vector2(1.1, 1.1)
pivot_offset = Vector2(1280, 600)
```
- **致命坑点**：`AnimatedBg` 实际尺寸是 **`2560 × 1200`** 并以 `(1280, 600)` 为中心放大 `1.1×`（给鼠标视差晃动留余量）。如果把角色锚定到 `AnimatedBg` 的右下角（`anchors_preset = 3`），角色会被直接挤出屏幕右侧 `~380px`、下侧 `~100px`！
- **精确反算结论**：在 `1920×1080` 可见视口中，`AnimatedBg` 内部的可见区域为 `x ∈ [469.1, 2214.5]`（宽 `1745.45`）、`y ∈ [127.3, 1109.1]`（高 `981.82`）。
- **标准正确结构（2K `2560×1440` 方案）**：
  - 根 `ShoreMagicianBg`：`anchors_preset = 15`，`clip_contents = true`。
  - `BgLayer`（`TextureRect`，`anchors_preset = 15`，`stretch_mode = 6`）：兜底超宽屏边缘。
  - `RigAnchor`（`Control`，**`anchors_preset = 8` 居中于 `(1280, 600)`**）：
    - `RigRoot`（`Node2D`，**`position = Vector2(-836, -482)`，`scale = Vector2(0.7, 0.7)`**）：
      - `BgSprite`（`Sprite2D`，`centered = false`，`texture = char_select_layer_bg.png`）—— **必须放在 `RigRoot` 内部与角色共用同一变换**，保证海浪螺旋与人物轮廓 100% 亚像素锁定！
      - `BgParticles` → `Meshes`（Z 序：`CloakMesh` → `TorsoMesh` → `StaffArmMesh` → `HeadMesh`）→ `Skeleton2D`。
  - 效果：右衣摆紧贴屏幕右缘（含 ~23px 视差余量），底缘紧贴屏幕底边，帽尖与腰带三枚贝壳完整入画。

### 2. 战斗角色场景（`scenes/shore_magician.tscn`）
- 根节点：`Node2D`（名 `ShoreMagician`），挂载 `script = ExtResource("res://src/Core/Nodes/Combat/NCreatureVisuals.cs")`。
- **必须保留 `unique_name_in_owner = true` 的契约节点**：
  - `%FormVfx`（`Control`）
  - `%Visuals`（`Node2D`）→ `BodyPivot` → `Rig`（`position = Vector2(-230, -430)`, `scale = Vector2(0.5, 0.5)`，精确等价原 `Sprite2D(offset=(-460,-860), scale=(0.5,0.5))`，脚底精确落在 `(0,0)`！）
  - `%Bounds`（`Control`，`offset_left=-105, offset_top=-335, offset_right=115, offset_bottom=0, mouse_filter=2`）
  - `%CenterPos`（`(5, -175)`）、`%IntentPos`（`(5, -365)`）、`%OrbPos`（`(-10, -230)`）、`%TalkPos`（`(85, -275)`）
- 根节点下挂 `AnimationPlayer`（`autoplay = "idle"`）。

### 3. 火堆端坐场景（`scenes/rest_site.tscn`）
- 宿主位置：`RestSiteRoom/BgContainer/Character_1`（单人左木桩，父级自带 `scale = Vector2(0.5, 0.5)`）。
- 根节点：`Node2D`（`scale = Vector2(0.9, 0.9)`），挂载 `script = ExtResource("res://src/Core/Nodes/RestSite/NRestSiteCharacter.cs")`。
- **实机验证过的精确落位与缩放**（基于 `640×720` 双层贴图、`offset = (-320, -574)`）：
  - `BodyPivot`：`position = Vector2(105, 145)`，`Visuals.scale = Vector2(0.88, 0.88)`（实测端坐躯干占屏高约 `42~44%`，臀部稳坐紫木桩正中、双靴轻落木桩前缘地面）。
  - `StaffLayer`：`position = Vector2(175, 182)`，`StaffSprite.scale = Vector2(0.88, 0.88)`（平放于双脚与青色火堆之间的暗色地面上，钩口叠加微弱飘升青雾）。
- **必须保留的契约节点**（都在 `ControlRoot` 下，`unique_name_in_owner = true`）：`%SelectionReticle`（`res://scenes/ui/selection_reticle.tscn`）、`%Hitbox`、`%ThoughtBubbleRight`、`%ThoughtBubbleLeft`（`ControlRoot` 同步偏移 `(105, 145)`）。
- **动效克制原则**：营地与商店的静态整图**严禁**做整体缩放/旋转摇晃（放大后极易显假）；保持人物图层完全静止，仅保留眼部与法杖弯钩的极轻柔光脉冲及细腻青雾粒子即可。

### 4. 商店角色场景（`scenes/merchant.tscn`）
- 根节点：`Node2D`，挂载 `script = ExtResource("res://src/Core/Nodes/Screens/Shops/NMerchantCharacter.cs")`。
- **实机对标铁甲战士身高**：原版铁甲战士在商店中占屏高约 **`64%`**（靴底落于圆地毯中线 `y ≈ 75.5%`）。基于 `960×960`（脚底在 `y=910`、身高 `860px`）的立绘，`BodyPivot` 设 `position = Vector2(0, 34)`、`Visuals.scale = Vector2(0.62, 0.62)` 即可与铁甲战士等高且稳立圆毯正中；保持角色完全静止，仅在 `AnimationPlayer`（`autoplay = "relaxed_loop"`）做眼部与弯钩青光呼吸。

---

## 三、抠图、去溢色与补底实战技巧

1. **中性灰底零白边抠图（手势 / 遗物 / 商店立绘）**：
   - 取图片四角 `20×20` 均值作为精确 `bgRGB`，用外部 BFS 泛洪（**严格控制在 `dist < 22 && chroma < 14`**，防止啃穿深色描边误伤浅灰银边滚边！）；
   - **闭合镂空必补种**：如商店立绘的「弯钩内孔」「手臂与法杖间空隙」「衣摆与法杖间空隙」，在对应相对坐标直接 `seed()` 注入 BFS；
   - **暗底零白边核心技法（内色外溢 Defringe）**：计算每像素到背景的距离 `distBg`，对最外圈 `distBg == 1` 像素按 `SmoothStep(32, 78, colDist)` 削去浅灰抗锯齿毛边，并把 `distBg == 1`（以及泛灰的 `distBg == 2`）的 **RGB 替换为邻近纯内部像素（`distBg >= 2`）的均值**——即使铺在深红/深黑商店背景上也能做到 **0% 白边灰边**！
2. **半透明青雾提取（法杖弯钩 / 指向指尖光带）**：
   - 在局部天空色/暗地色之上，计算青色超额值 `cyanExcess = (G - bgG) * 0.65 + (B - bgB) * 0.35`，结合椭圆软包络得到平滑 `aMist`，再反预乘还原纯青 RGB，渲染回背景上零黑框、零晕边。
3. **背景无重影补底（选人背景 `char_select_layer_bg.png`）**：
   - 对角色并集掩码膨胀 `10px` 形成待补洞；
   - 先降采样到 `1/4` 分辨率（`640×360`），按同行左右未遮挡边缘像素初始化，执行 **300 次 Gauss-Seidel 调和扩散**（仅耗时 `~0.15s`），再双线性上采样回 `2560×1440` 并做 `18` 次全分辨率边界松弛——彻底消除帽子/法杖重影且保留未遮挡区域 100% 原生清晰度！
4. **深色复杂场景抠图（如从带背景火堆图中提取坐姿人物）**：
   - 先放大 `3×` 绘 `20px` 坐标网格目视精准描点多边形，再在帽顶/底边 `2~3px` 过渡带按亮度阈值柔和裁剪暗背景，并将地面法杖拆到独立层。
