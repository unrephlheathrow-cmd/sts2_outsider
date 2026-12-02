# Slay the Spire 2 选人界面美术标准与生成规范（原型图 → 动态选人底图）

> **适用范围**：将角色全身静态设定图/原型图（Character Prototype）转化为符合《杀戮尖塔 2》（STS2）原版视觉基因的 **`1920×1080`（16:9）角色选择界面主视觉图（`char_select_bg`）**，并适配游戏内肢体/手部微摆动（Idle 微动态）效果。
> **重要区分**：本规范与 [卡牌与美术设计标准_Prompt规范.md](./卡牌与美术设计标准_Prompt规范.md)（V3 无内勾线平涂赛璐珞卡面）**严格独立**——STS2 原版选人界面采用的是**手绘暗色钢笔/炭笔勾线 + 哑光水粉干笔颗粒肌理 + 单色调强环境光浸染**的厚涂插画体系。

---

## 第一部分：从「角色原型图」生成「STS2 原版选人界面图」的通用标准

通过对原版选人界面（铁甲战士、静默猎手、亡灵契约师）及同画风高还原度角色（愚者）的拆解，任何 Mod 角色从「灰底全身设定图」转化为「原版级选人界面」必须遵循以下 **六大核心标准**：

### 1. 画风与笔触标准：手绘炭线 × 哑光水粉颗粒（核心画风 DNA）
| 维度 | 原型设定图常见形态 | STS2 选人界面原版标准 | Prompt 关键词锚定 |
|---|---|---|---|
| **线条（Linework）** | 均匀干净的细设定线 | **外粗内细的手绘暗色炭笔/钢笔线**：角色与核心剪影外缘有明确且略带手绘顿挫感的中粗深色压边线（把主体从同色雾气中稳稳剥离）；内部衣褶、绷带、木纹、骨缝用克制的细暗线刻画结构 | `hand-drawn organic dark ink and charcoal outlines with subtle line-weight variation, bold dark outer contour` |
| **上色与肌理（Shading & Texture）** | 光滑数码平涂或柔和喷枪 | **哑光水粉（Gouache）+ 粉彩干笔颗粒感（Chalky Dry-Brush Grain）**：所有大色块内部均带有细腻的粗纹水彩纸颗粒与干笔扫刷质感；明暗分面清晰（2~3 阶体块），交界处呈半硬边水粉笔触过渡，绝无油腻高光、3D 塑胶感或二次元柔光喷枪 | `matte gouache and chalk-pastel dry-brush painterly texture, subtle paper grain tooth, semi-hard cel-gouache planar shading` |
| **体积与打光（Lighting）** | 中性顶侧光，全身平均受光 | **戏剧性侧逆轮廓光 + 局部灵魂发光点**：大面积身体沉入环境暗部，受光侧给出厚重水粉亮面；全图高光极度克制，**仅在「眼部」与「核心武器/法术媒介」处释放高饱和荧光** | `dramatic moody rim lighting, glowing focal eyes and weapon aura, zero glossy specular highlights` |

### 2. 色彩统合标准：单一专属主色调 + 强环境光浸染
- **一角一色（Monochromatic Signature Atmosphere）**：原版每个角色独占 **1 个高辨识度的全屏主导情绪色**（铁甲：凝血熔炉暗红；静默：丛林毒雾橄榄绿；亡灵：冥界洋红紫；愚者：林冠暖金赭黄）。
- **环境色强浸染（Ambient Color Cast）**：与卡面 V3“保持固有色不变”相反，选人界面中角色的灰色布料、金属、骨骼、皮肤暗部**必须被背景主色调强烈浸染统一**，形成电影海报般的整体感，仅靠局部撞色微光（如荧光眼眸、法术光晕）点睛。
- **海岸术士专属主色调定案**：**深渊风暴普鲁士靛蓝 / 幽暗夜海深青（Deep Abyssal Storm Indigo & Midnight Prussian Teal，`#071826` → `#143952`）**——既与原版现有角色色相完全错开，又能完美衬托帽檐下的**青绿荧光双眸**、**古旧黄铜海钩**与**冰青色海雾**。

### 3. 构图与机位重构标准：右重左轻 16:9 黄金分割 + 左向视觉延展
从原型图到选人图，**严禁直接把全身小人缩小贴在右边**，必须进行机位重构：
1. **转向与景别升级**：无论原型图朝向哪边，选人图统一改为 **身体与头部 3/4 侧面朝左（3/4 view facing left）**；机位拉近至 **腰胯以上的中近景/七分身特写（Waist-up / Mid-thigh Medium Close-up）**：
   - **下边缘**：从腰带/大腿根部自然出画；
   - **上边缘**：帽尖、兽角、高举的手掌或长柄武器顶端**顶满甚至微微穿出画面上边界（Top-edge bleed）**，营造强烈的临场压迫感。
2. **主体锚点坐标**：人物躯干占据 **右半屏（`x = 48% ~ 98%`）**，头部核心视觉中心严格落在 **`x = 60% ~ 78%, y = 15% ~ 45%`**。
3. **左向延展的“第二视觉元素”（Leftward Secondary Motif）**：
   - 为避免左半屏空洞，原版均设计了一个**从角色身上向左半屏（`x = 5% ~ 50%`）横跨延展的大体块动态元素或低对比度剪影**，垫在半透明角色介绍框正后方：
     - *原版范例*：静默猎手向左狂舞的绿斗篷与丛林叶影、亡灵契约师环抱文字框的巨大鬼手、铁甲战士竖劈中线的巨剑与暗红烟霭、愚者指向左上的发光长箭。
     - *海岸术士对应设计*：**竖擎/斜指中上方的浮木黄铜问号海钩杖 + 向左翻涌横贯左屏的幽暗深海巨浪剪影、飞扬披风边角与缕缕幽青色海雾**。

### 4. 游戏 UI 遮挡与安全区铁律（`1920×1080` 像素级避让）
```text
┌──────────────────────────────────────────────────────────────────────┐
│ [左上远景延展区]                      [帽尖/武器顶端可微穿出上沿]     │
│  低对比剪影/海雾流动                   ┌──────────────────────────┐  │
│  ┌──────────────────────────────┐      │  ★ 角色头部与发光双眸     │  │
│  │  【UI：角色名/血量/简介框】   │ <─── │    (x:60%~78%, y:15%~45%)│  │
│  │  x: 10% ~ 47%, y: 30% ~ 66%  │ 视线 │                          │  │
│  │  ※ 底图须暗沉概括，禁刺眼亮斑 │ 朝左 │  ★ 前景持杖手/微摆肢体    │  │
│  └──────────────────────────────┘      │    (x:46%~68%, y:20%~66%)│  │
│ [←返回]         ┌────────────────────┐ │                          │[√]│
│                 │ 【UI：进阶条】      │ │    深蓝长袍与披风下摆     │  │
│            ┌────┴────────────────────┴─┴───────────┐              │  │
│            │ 【UI：底部角色小头像栏 y: 80% ~ 95%】  │              │  │
└────────────┴───────────────────────────────────────┴──────────────┴──┘
```
- **左侧文字安全区（`x = 10% ~ 47%, y = 30% ~ 66%`）**：上方将叠加半透明黑框与白字简介，底图必须保持**中低明度、大色块软边缘剪影或迷雾**，严禁在此区域画刺眼白光或碎乱高反差线条。
- **底部 UI 遮挡区（`y = 68% ~ 96%`）**：上方将叠加进阶火焰条与一排角色头像框，**手部关键动作、法杖顶端的黄铜问号钩、腰间核心亮部绝不能低于 `y = 66%`**（腰带贝壳可隐约露在 `y = 68%~75%` 作为被半遮挡的自然细节）。

### 5. 「手与肢体微微摆动」的动态友好设计标准
结合 STS2 / Godot 4（`Skeleton2D` + `Polygon2D` 网格骨骼或图生视频循环）的实现机制：
- **悬停蓄势姿态（Poised Idle Tension）**：绝不画僵直垂手站姿，必须让**至少一只前臂/手部处于抬起持握武器或施法蓄势的悬停状态**（呼吸起伏 `3°~6°` 时最自然生动）。
- **轮廓可分离性（Clean Silhouette Separation）**：需要微动的部件——**① 持握浮木海钩杖的前伸手臂、② 向后弯折的宽大帽尖与左侧扬起的锯齿滚边披风、③ 钩尖升腾的青色海雾**——在构图上应与躯干主轮廓保持清晰的层级区分，避免手指死死遮挡眼部或法杖与脸部十字交叉，便于后续切层绑定骨骼或生成无畸变的微动循环。

### 6. 垫图防污染铁律（极重要！）
原版游戏截图带有**文字面板、红蓝按钮与底部 8 个角色头像框**。若直接将完整截图喂给生图模型作为风格参考，AI 极易在生成图中伪造乱码 UI 框或底部小头像！
- **标准操作**：使用本目录已为你裁切好的**无 UI 纯画风切片**（位于 `art_refs/char_select_refs/`）作为画风参考（Style Ref），配合原型图作为角色参考（Character Ref），并在 Prompt 中显式声明 `PURE FULL-BLEED ARTWORK ONLY, NO UI`。

---

## 第二部分：海岸术士（Coastal Sorcerer）选人界面生成 Prompt

### 垫图组合建议（Multi-Image Reference）
- **角色设定参考图（Character Reference，1 张）**：
  - `art_refs/char_select_refs/shore_magician_prototype.png`（即你的第五张原型图，锁定帽子、青绿眼、灰围巾、深蓝锯齿白边袍、绷带露指手、贝壳腰带、黄铜问号钩木杖）
- **原版画风参考图（Style Reference，任选 2~3 张无 UI 纯净切片）**：
  - `art_refs/char_select_refs/sts2_select_style_ironclad.png`
  - `art_refs/char_select_refs/sts2_select_style_silent.png`
  - `art_refs/char_select_refs/sts2_select_style_necrobinder.png`

---

### 方案 A（主推 · 经典原版压迫感构图：胸前斜擎海钩杖 + 暗海巨浪迷雾横贯左屏）
> **构图亮点**：复刻铁甲战士/愚者的黄金中线分割——角色立于右侧（`x = 52%~96%`），缠满灰绷带的手在 `x ≈ 48%~56%` 处斜擎浮木杖，黄铜问号钩高悬于中上方，钩尖青色海雾与深海暗影巨浪向左半屏翻涌铺底，完美避让所有 UI 且极易绑定手臂/法杖/披风微摆动！

```text
16:9 widescreen character select splash illustration in the exact official art style of Slay the Spire 2, pure full-bleed background artwork ONLY with absolutely NO UI, NO text, NO buttons, and NO portrait icons.

[Art Style & Brushwork]: Authentic Slay the Spire 2 character select splash art style: hand-drawn organic dark charcoal-ink outlines with subtle line-weight variation and a bold dark outer contour, combined with matte gouache and chalk-pastel dry-brush painterly shading, visible fine paper grain texture, semi-hard planar shadow steps, and zero glossy 3D rendering or airbrushed anime gradients.

[Character & Pose - Right Half of Frame (x: 50% to 96%)]: Waist-up medium close-up of the Coastal Sorcerer from the prototype reference, positioned on the right side in a dramatic 3/4 view facing left, cropped naturally just below the waist/hips at the bottom edge while the bent tip of his hat nearly grazes the top edge. He wears an oversized tattered deep Prussian-navy wide-brimmed pointed wizard hat pulled low; beneath the jagged brim, his face is completely hidden in pitch-black shadow with ONLY two small piercing bioluminescent cyan-green pupil-less glowing eyes staring left. A thick multi-layered slate-grey cloth scarf wraps tightly around his lower face, neck, and shoulders. He wears a layered deep Prussian-blue robe and weathered cloak with jagged pale grey-white trim, dark grey forearm bandages, and dark fingerless gloves exposing pale cold blue-grey fingers (a glimpse of his worn brown leather belt with small pale sea shells sits low near the bottom crop). Poised in a tense, animation-ready stance: his bandaged foreground hand is raised near center-right chest level, gripping his crooked gnarled dark driftwood staff angled slightly upward, positioning the antique tarnished brass question-mark-shaped sea-hook high in the upper-center-left area (above chest height), while his other bandaged hand is slightly raised near his cloak edge channeling subtle tidal energy, with his ragged pale-trimmed cloak billowing leftward in the sea wind.

[Atmosphere & Left-Side Composition (x: 0% to 50%)]: Unified under a moody, monochromatic signature palette of deep abyssal storm indigo and midnight Prussian teal (#081928 to #143A52) with strong ambient teal-blue shadow integration across the character's grey scarf and robes. Sweeping from the glowing brass sea-hook and his billowing cloak across into the left half of the screen is a vast, low-contrast silhouette of a cresting abyssal ocean wave and swirling ghostly Prussian-teal sea mist, punctuated by a few delicate wisps of bioluminescent cyan vapor near the upper-left. Keep the middle-left zone (x: 10% to 46%, y: 30% to 66%) dark, atmospheric, and low-contrast with soft painterly mist shapes so white UI text remains effortlessly legible over it.

[Negative Constraints]: NO game interface, NO text boxes, NO Chinese or English characters, NO numbers, NO bottom icon bar, NO arrows or checkmark buttons, NO human nose/mouth/skin tone on face, NO lineless flat vector art, NO glossy 3D CGI, NO bright white background in the left half.
```

---

### 方案 B（备选 · 致敬亡灵契约师/静默猎手张力构图：前伸横杖引潮 + 狂风斗篷）
> **构图亮点**：动态张力更外放——角色立于偏右侧（`x = 55%~98%`），左臂握持浮木法杖向画面左上方（`x = 20%~52%, y = 12%~38%`）斜指而出，黄铜问号海钩悬于左侧文字框正上方垂落青白海雾，残破锯齿白边深蓝大斗篷随海风向左侧横贯展开。

```text
16:9 widescreen character select splash illustration in the exact official art style of Slay the Spire 2, pure full-bleed background artwork ONLY with absolutely NO UI, NO text, NO buttons, and NO portrait icons.

[Art Style & Brushwork]: Authentic Slay the Spire 2 character select splash art style: hand-drawn organic dark ink and charcoal linework with expressive outer contours and fine interior fold lines, paired with matte gouache and chalky dry-brush texture, subtle watercolor-paper grain, 2-to-3 value steps of semi-hard painterly shading, moody rim lighting, no glossy rendering or smooth digital airbrush.

[Character & Pose - Right Half of Frame (x: 54% to 98%)]: Waist-up 3/4 view close-up of the Coastal Sorcerer on the right side facing left, cropped below the waist. Identical costume to the character reference: oversized battered deep Prussian-navy wide-brimmed pointed wizard hat with a bent tip, pitch-black void under the brim with two small glowing cyan-green eyes, thick layered grey cloth scarf wrapping lower face and neck, deep navy-blue layered robes with jagged pale grey-white trim, grey bandaged forearms, dark fingerless gloves with pale blue-grey fingers, and a hint of his shell-hung leather belt near the lower edge. Dynamic poised stance: he extends his bandaged left arm diagonally toward the upper-left, thrusting his crooked driftwood staff forward so the antique brass question-mark sea-hook hovers in the upper-left quadrant (around x: 25%, y: 20%), trailing curling wisps of glowing pale cyan sea mist. Simultaneously, his ragged pale-trimmed Prussian-blue cloak sweeps dramatically across into the mid-left background in the coastal gale.

[Atmosphere & Left-Side Safe Zone]: Dominated by a rich monochromatic midnight storm-blue and murky abyssal teal palette (#071726 to #163E56) with dark vignette corners and ghostly silhouettes of jagged sea cliffs and towering dark waves in the far mist. The mid-left region (x: 10% to 47%, y: 30% to 66%) is filled only by dark, low-contrast billowing cloak shadow and murky teal sea fog, ensuring clean readability for white UI text.

[Negative Constraints]: NO UI overlays, NO text panels, NO character portraits at bottom, NO buttons, NO visible human face or pupils, NO glossy oil paint, NO flat lineless vector style.
```

---

## 第三部分：微动态（手与肢体微微摆动）实现指南与衍生 Prompt

生成满意的 `1920×1080` 选人底图后，有两种方式实现原版同款「肢体/手部微微摆动」效果：

### 路径 1：Godot 原生 `Skeleton2D` + `Polygon2D` 骨骼呼吸微动（最轻量、零糊图、STS2 Mod 原生方案）
项目中可直接在 `ShoreMagician/scenes/char_select_bg.tscn` 内用 `Skeleton2D` + `AnimationPlayer`（4 秒无缝正弦循环）驱动：
1. **拆层建议**（可在 PS 抠图或由 AI 补全纯背景后实装）：
   - `char_select_bg_back.png`：不含人物的纯深海风暴巨浪迷雾背景（`1920×1080`）；
   - `char_select_body.png`：人物主体躯干、头部与后披风（绑定 `chest`、`head`、`cloak` 骨骼，做 `1.5°~3°` 缓慢呼吸起伏与帽尖/披风轻摆）；
   - `char_select_staff_arm.png`：前景持杖手臂 + 浮木黄铜问号海钩杖（绑定 `shoulder` -> `arm` -> `hand` 骨骼，做 `3°~5°` 悬停微晃）；
   - 海雾粒子节点：在黄铜问号钩尖挂载柔和青色微光雾气缓动。
2. 如需单独生成一张配套纯背景底图用于拆层，可使用以下垫图擦除指令：
   > `Remove the Coastal Sorcerer character and his staff completely, filling the right side seamlessly with matching Slay the Spire 2 matte gouache midnight Prussian-teal storm mist and dark ocean wave silhouettes, keeping the exact lighting, paper grain, and composition of the left side. 16:9, no UI.`

### 路径 2：图生视频（I2V）无缝循环微动 Prompt（适用于可灵 / Runway / Veo / Seedance 等导出循环动画）
若使用图生视频工具将生成的静态图转为 4 秒无缝循环动态图，复制以下动作控制词（严禁镜头推拉以防 UI 错位）：

```text
Static locked camera, zero camera pan or zoom. Subtle seamless idle loop animation for a 2D hand-drawn game character select screen: the Coastal Sorcerer breathes slowly; his raised bandaged forearm and the crooked driftwood staff with the brass question-mark hook gently sway up and down by a few millimeters; pale cyan bioluminescent sea mist wisps drift and curl softly from the brass hook; the jagged pale-trimmed deep blue cloak and bent wizard hat tip subtly billow in a gentle coastal breeze; his two small cyan eyes pulse faintly in the shadow under his hat brim. Preserve crisp 2D hand-drawn gouache texture with zero morphing or facial distortion.
```
