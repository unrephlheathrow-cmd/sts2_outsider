# 孤剑爵士（LoneSwordKnight）· 蓝卡技能卡面 Prompt（V4 · 少画人、多讲动作）

> **适用**：14 张蓝卡技能（Uncommon Skill）｜**目标模型**：Nano Banana（Gemini 图像生成/编辑）｜**当前标准**：**V4.1**
> **出图进度**：**已画 10 张**（`AllDustRises`、`BindBlade`、`ClashingSteel`、`DeepReserve`、`DynamicRead`、`FeintStep`、`FightingRetreat`、`FocusMind`、`Hawkeye`、`Maneuver`）｜**待画 4 张**（`DuelEtiquette`、`SandInEyes`、`StalkingGaze`、`Standoff`）。
> **V4 目的**：降低退回率。V3 每张都要正确画出眼罩、狮扣、半披风、花篮护手、史实剑术姿势，模型一次画对的概率很低。V4 把这些硬指标尽量移出画面，把创意放在**一个能看懂的动作**上。

---

## 零、为什么改：V3 退回原因与原版画风对照

| V3 退回高发点 | 原版 STS2 卡面的做法（据 `art_refs/sts2_vanilla_card_refs` 拆解） | V4 对策 |
|---|---|---|
| 眼罩画成眼镜/露鼻/露眼 | 7 张原版卡里 5 张是**手/拳/物件特写**；脸几乎不出现，最多露一对发光眼缝 | 14 张里 **13 张不露脸**；唯一露头的《鹰眼》裁到只剩眼罩布条 |
| 花篮护手画成乱线圈 | 武器都是**扁平剪影**：直楔形剑身 + 厚实护手，零装饰 | 剑统一简化为「细直银剑身 + 小圆杯护手 + 黑流苏」；能裁出画外就裁掉 |
| 史实剑术术语（Passata Sotto 等）让姿势崩坏 | 动作只靠**一条强对角线 + 一个冲击点**（星芒/X 闪光） | 英文 Prompt 不写术语，只写日常动作词；术语留在中文备注 |
| 元素太多（碎片、披风、怪、剑气、卡牌…） | 每张 **1~3 个元素**，一个主形占画面 40~70% | 每张最多 3 个元素 |
| 风格跑成 AI 插画/水墨（旧锚图 `lonesworddefence` / `headcleave`） | 饱和平涂、硬边块面阴影；**只有焦点主体有一圈亮色描边**，颜色和背景对比 | 不再把这两张旧图当风格锚；改用原版卡作图 1 |

---

## 一、V4 通用规范

### 1. 出镜等级（每张卡先定等级，再写动作）
| 等级 | 画什么 | 张数 | 规避的难点 |
|---|---|---|---|
| **A 物件** | 只有剑身、敌人武器、敌人；不画主角身体 | 1 | 眼罩、服装、护手 |
| **B 局部** | 手/前臂/靴子从画框边缘伸入，裁在手腕到膝盖 | 7 | 眼罩、披风方向 |
| **C 剪影 / 背影** | 全身**逆光暗色剪影**，脸在阴影里，只有飘带/腰带/金边/剑身有颜色；或**背对镜头**，只看到后脑的眼罩结 | 3 | 五官、眼罩细节；靠轮廓表演动作 |
| **D 裁头** | 只画眼罩那一条，嘴和下巴裁到画外 | 1（鹰眼） | 露鼻、露眼 |
| **敌人戏** | 盛碗虫当主角，主角只露靴子/披风尾 | 2 | 同 B |

### 2. 身份锚点（每张只挑 1~2 个，不全上）
- 深棕喇叭口皮手套 + 白蕾丝袖口 → `a dark brown flared leather gauntlet with a white lace cuff`
- 黑色翻口马靴 → `a black cuffed riding boot`
- 黑金边半披风的一角 → `the gold-trimmed edge of a black cloak`
- 眼罩的两条黑飘带（剪影卡用它代替整个眼罩） → `two trailing black blindfold ribbons`
- 猩红腰带 → `crimson waist sash`
- 机制符号：猩红 X 标记 → `a glowing crimson X mark`

### 3. 剑的固定写法（画到剑时原样复制）
> `a simple rapier: one long thin straight silver blade, a small round silver cup guard and a black tassel`

能裁掉护手时直接写 `its hilt out of frame`，这是退回率最低的写法。

### 4. 动作写法
- 一句话、一个动词主干，写**身体在做什么**（flings / points / hops backward / crouches），不写剑术名词。
- 必须有**一条对角线**（手臂、剑、飞出的东西）和**一个冲击点**（白色四角星芒、X 闪光、碰撞火花）。
- 缩到 140px 宽还能看懂动作，才算合格。

### 5. 配色 × 焦点描边（背景单色相，描边取对比色，**只描焦点主体**）
| 编号 | 背景色相 | 焦点描边色 | 本批用卡 |
|---|---|---|---|
| **P1** | 午夜蓝 / 深海军蓝 | 橙金 `bright orange-gold` | 铮铮、游移、凝神 |
| **P2** | 深酒红 / 暗绯红 | 亮黄 `bright yellow` | 厚积、鹰眼 |
| **P3** | 深靛紫 / 暗梅紫 | 亮青 `bright cyan` | 绞剑、且战且退、虎视 |
| **P4** | 暗青绿 / 近黑墨绿 | 猩红 `bright crimson` | 动态预测、周旋 |
| **P5** | 古铜褐 / 暗琥珀 | 冰青 `icy cyan` | 尘嚣俱上、决斗礼仪、扬沙障目、相持 |
| **P6** | 暗碳灰 / 冷石板灰 | 暖金 `warm gold` | （本批暂无） |

背景统一采用原版做法：**单色相渐变 + 几块同色系的大块暗色抽象形状**，不画场景。

### 6. 参考图（Nano Banana 要写清每张图的用途）
- **图 1（必传，风格）**：每张卡指定的原版卡（`_dev_archive/art_refs/sts2_vanilla_card_refs/`）。
- **图 2（V4.1 修订：默认改为第二张原版卡）**：实测《相持》附了设定图 `lone_sword_canonical_design.jpg` 后，画风被它带偏：粗黑描边、皮革高光、手游图标感，还照搬了设定图里多环的花篮护手。所以**默认不再附设定图**，服装颜色全靠文字描述，图 2 改附一张同色调的原版卡。只有手套或披风颜色反复画错时，才临时把设定图作为图 3 附上，并写明 `use the third image only for colors`。
- 不再使用 `lonesworddefence.png`、`loneswordheadcleave.webp` 作风格锚。
- **风格纠偏句（V4.1 新增，画风跑偏时加在风格段末尾）**：`Shapes are separated by flat color, not by black ink lines; metal and leather are two or three flat planes with no shine, no glow and no glossy highlights.`
- 敌人戏的图 1 用 `silent_noxious_fumes.png`，它同时提供盛碗虫的造型。

### 7. Prompt 骨架（下列 14 条都按这个顺序写，每条约 120~150 词）
```text
[参考图分工] Use the first reference image only for art style and rendering[; use the second only for costume colors, not its pose].
[风格] Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Few big shapes, one bold diagonal, readable at thumbnail size.
[画面] 出镜等级 + 一句动作 + 冲击点
[描边] Only <焦点> gets a thick bright <色> rim outline; everything else stays darker with no rim.
[背景] Background: a flat <色相> gradient with a few large, soft, darker abstract shapes of the same hue; no scenery.
[收尾] Landscape 4:3, full-bleed, focal point in the upper-center, top-left and bottom corners kept simple, no frame, no text.
```

---

## 二、蓝卡 · 技能（14 张）

### 14. 尘嚣俱上（`AllDustRises`）
- **机制**：2 费｜选若干张手牌**消耗**，其余手牌加**虚无**并丢弃。
- **等级**：B 局部（单手）｜**配色**：P5 古铜褐 + 冰青描边｜**图 1**：`silent_hand_trick.png` ｜**图 2**：设定图
- **动作创意**：张开手把整把牌**撒进风沙**。近处两张烧成余烬（消耗），远处三张变透明飘走（虚无）。
- **退回风险**：牌太多太乱。补救：追问「只保留 5 张牌」。
```text
Use the first reference image only for art style and rendering; use the second only for costume colors, not its pose.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Few big shapes, one bold diagonal, readable at thumbnail size.
Close-up of one hand only, reaching in from the lower left: a dark brown flared leather gauntlet with a white lace cuff snaps open and flings a fan of five cards into a swirling ribbon of ochre dust. The two nearest cards crumble into crimson embers; the three farther cards fade into pale translucent ghosts as the wind carries them to the upper right.
Only the gauntlet gets a thick bright icy cyan rim outline; everything else stays darker with no rim.
Background: a flat warm bronze-to-dark-amber gradient with a few large, soft, darker abstract swirl shapes of the same hue; no scenery.
Landscape 4:3, full-bleed, focal point in the upper-center, top-left and bottom corners kept simple, no frame, no text.
```

---

### 15. 绞剑（`BindBlade`）
- **机制**：1 费｜本回合目标失去力量；**正手**：给予**易伤**。
- **等级**：A 物件（两把剑，不画人）｜**配色**：P3 深靛紫 + 亮青描边｜**图 1**：`regent_parry.png`
- **动作创意**：细剑像蛇一样**缠住大砍刀往下一拧**，砍刀从敌人爪子里脱手歪倒（失去力量）。交叉点炸出白色 X 闪光（易伤）。
- **退回风险**：模型给细剑补上复杂护手。V4 直接把护手裁出画外。
```text
Use the reference image only for art style and rendering.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Few big shapes, one bold diagonal, readable at thumbnail size.
Weapons-only close-up, no people: from the lower left, one long thin straight silver rapier blade, its hilt out of frame, coils a spiraling crimson motion trail around a heavy, dark, notched enemy cleaver and wrenches it down and sideways, so the big cleaver tips over and slips out of a dim clawed enemy hand at the right edge. A sharp white X-shaped flash bursts where the two blades cross.
Only the silver rapier blade gets a thick bright cyan rim outline; everything else stays darker with no rim.
Background: a flat deep indigo-to-dark-plum gradient with a few large, soft, darker abstract shapes of the same hue; no scenery.
Landscape 4:3, full-bleed, focal point in the upper-center, top-left and bottom corners kept simple, no frame, no text.
```

---

### 16. 铮铮（`ClashingSteel`）
- **机制**：X 费（消耗）｜获得 **3 层覆甲** X 次（有上限）。
- **等级**：B 局部（前臂 + 拳）｜**配色**：P1 午夜蓝 + 橙金描边｜**图 1**：`ironclad_pommel_strike.png` ｜**图 2**：设定图
- **动作创意**：竖剑格挡，**每响一声「铮」，前臂就扣上一片钢甲**，三声叠三层，像鱼鳞。
- **退回风险**：甲片变成全身盔甲。补救：追问「armor plates only on the forearm」。
```text
Use the first reference image only for art style and rendering; use the second only for costume colors, not its pose.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Few big shapes, one bold diagonal, readable at thumbnail size.
Close-up of a forearm and fist raised in guard from the bottom of the frame: a dark brown flared leather gauntlet with a white lace cuff grips a simple rapier with a small round silver cup guard, its thin straight blade pointing up and out of frame. Three white clang stars burst along the blade, and with each clang a curved steel-silver armor plate snaps onto the forearm, stacking into three overlapping layers like scales.
Only the fist and the armor plates get a thick bright orange-gold rim outline; everything else stays darker with no rim.
Background: a flat midnight blue-to-deep navy gradient with a few large, soft, darker abstract shapes of the same hue; no scenery.
Landscape 4:3, full-bleed, focal point in the upper-center, top-left and bottom corners kept simple, no frame, no text.
```

---

### 17. 厚积（`DeepReserve`）
- **机制**：2 费（敲前消耗，敲后去消耗）｜本回合**保留**手牌，进入**双手**姿态。
- **等级**：B 局部（双手）｜**配色**：P2 深酒红 + 亮黄描边｜**图 1**：`ironclad_taunt.png` ｜**图 2**：设定图
- **动作创意**：剑尖朝下立在身前，**双手叠按在剑首上**静待（双手姿态的最稳写法）；四张牌整齐别在袖口下发金光（保留）。
- **退回风险**：V3 写双手正握剑柄，手指和护手经常画崩。叠手按剑首是模型最熟悉的「骑士静立」姿势。
```text
Use the first reference image only for art style and rendering; use the second only for costume colors, not its pose.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Few big shapes, one bold diagonal, readable at thumbnail size.
Close-up of both hands at chest height, no face shown: two dark brown flared leather gauntlets with white lace cuffs rest calmly stacked on the round pommel of a simple rapier planted point-down in front of him, its small round silver cup guard just below the hands, black tassel hanging, thin blade running down out of frame. Four cards are tucked neatly under the cuffs, glowing warm gold, held in reserve, while a slow golden aura gathers around the hands.
Only the two gauntlets get a thick bright yellow rim outline; everything else stays darker with no rim.
Background: a flat deep wine red-to-dark crimson gradient with a few large, soft, darker abstract shapes of the same hue; no scenery.
Landscape 4:3, full-bleed, focal point in the upper-center, top-left and bottom corners kept simple, no frame, no text.
```

---

### 18. 决斗礼仪（`DuelEtiquette`）
- **机制**：X 费｜之后 X(+1) 个回合开始时进入**正手**姿态。
- **等级**：C 剪影｜**配色**：P5 古铜褐 + 冰青描边｜**图 1**：`sts2_reaper_form.png`（`style_refs/`）｜**图 2**：`silent_cloak_and_dagger.png`（V4.1：默认不附设定图）
- **动作创意**：全身逆光剪影行**击剑礼**：护手举到下巴前，剑身笔直朝天。身份只靠飘带、腰带、金边和竖直的银剑。
- **退回风险**：剪影里又画出脸。补救：追问「make the face completely dark, no facial features」。
```text
Use the first reference image only for art style and rendering; use the second only for flat cloak and blade edge clarity, not its pose.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Shapes are separated by flat color, not by black ink lines; metal and leather are two or three flat planes with no shine, no glow and no glossy highlights. Few big shapes, one bold vertical line, readable at thumbnail size.
Full-body back-lit figure, slightly right of center: a duelist stands tall in a formal fencer's salute, drawn as a dark flat silhouette with his face lost in shadow. Only a few things catch color: two trailing black blindfold ribbons, his crimson waist sash, the gold trim of the black half-cloak on his left shoulder, and a simple rapier held perfectly vertical, its small round silver cup guard raised in front of his chin and the thin blade pointing straight up. His free hand rests behind his hip.
Only the figure's outline gets a thick bright icy cyan rim; everything else stays darker with no rim.
Background: a flat warm bronze-to-dark-amber gradient with one large soft golden spotlight disc behind him; no scenery.
Landscape 4:3, full-bleed, focal point in the upper-center, top-left and bottom corners kept simple, no frame, no text.
```

---

### 19. 动态预测（`DynamicRead`）
- **机制**：1 费｜给予**标记**；弃牌堆一张牌添加**寻回**。
- **等级**：B 局部（单手）｜**配色**：P4 暗青绿 + 猩红描边｜**图 1**：`silent_cloak_and_dagger.png` ｜**图 2**：设定图
- **动作创意**：**两指一点**，白色虚线像预判轨迹一样飞出去钉成 X 标记；另一条虚线绕回来，把一张牌**像回旋镖一样带回手里**（寻回）。
- **退回风险**：虚线变成复杂图表。补救：追问「only two dotted lines」。
```text
Use the first reference image only for art style and rendering; use the second only for costume colors, not its pose.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Few big shapes, one bold diagonal, readable at thumbnail size.
Close-up of one hand reaching in from the left: a dark brown flared leather gauntlet with a white lace cuff points two fingers forward, and a bright white dotted line shoots from the fingertips, curving through the air to stamp a glowing crimson X mark on the right. A second dotted line loops back from the X toward the hand, carrying one glowing card along it like a boomerang.
Only the gauntlet gets a thick bright crimson rim outline; everything else stays darker with no rim.
Background: a flat dark teal-to-near-black green gradient with a few large, soft, darker abstract shapes of the same hue; no scenery.
Landscape 4:3, full-bleed, focal point in the upper-center, top-left and bottom corners kept simple, no frame, no text.
```

---

### 20. 游移（`FeintStep`）
- **机制**：1 费｜手牌每有一种词条，给予目标若干层**标记**。
- **等级**：敌人戏（主角只露披风尾）｜**配色**：P1 午夜蓝 + 橙金描边｜**图 1**：`silent_noxious_fumes.png`（含盛碗虫造型）
- **动作创意**：盛碗虫原地转圈找人、头顶冒问号，**壳上已经被贴了三个 X**。画面边缘只剩一截披风尾和剑尖闪走。
- **退回风险**：V3 三个残影人形容易画乱。V4 主角只留一截披风尾。
```text
Use the reference image only for art style, rendering and the look of the red rock-carrying bug.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Few big shapes, one bold diagonal, readable at thumbnail size.
Enemy comedy scene: in the center, a chubby red-shelled Bowlbug beetle with stubby dark legs and a grey rock on its back spins around in confusion, looking the wrong way, with cartoon question marks above its head. Three glowing crimson X marks have already appeared on its shell. At the left edge, only the gold-trimmed tail of a black cloak and a thin silver blade tip vanish in a streak of pale blue motion lines.
Only the Bowlbug gets a thick bright orange-gold rim outline; everything else stays darker with no rim.
Background: a flat midnight blue-to-deep navy gradient with a few large, soft, darker abstract shapes of the same hue; no scenery.
Landscape 4:3, full-bleed, focal point in the upper-center, top-left and bottom corners kept simple, no frame, no text.
```

---

### 21. 且战且退（`FightingRetreat`）
- **机制**：1 费｜获得**格挡**；给予所有带**标记**的敌人更多**标记**。
- **等级**：C 剪影｜**配色**：P3 深靛紫 + 亮青描边｜**图 1**：`regent_parry.png` ｜**图 2**：设定图
- **动作创意**：**身体轻跳后撤，剑却一动不动指着前方**。身体往后、剑往前的反差就是这张卡的看点。身前浮一道金色弧形护盾（格挡），前方两个 X 被剑尖点亮。
- **中文备注**：原型为击剑撤步定剑 Point-in-Line，英文里不写术语。
```text
Use the first reference image only for art style and rendering; use the second only for costume colors, not its pose.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Few big shapes, one bold horizontal line, readable at thumbnail size.
Full-body back-lit figure on the left: a duelist hops lightly backward, drawn as a dark flat silhouette with his face lost in shadow; only two trailing black blindfold ribbons, his crimson sash and the gold-trimmed half-cloak on his left shoulder catch color. While his body retreats, his sword arm stays perfectly straight, a thin straight silver rapier pointing forward to the right like an arrow. A curved gold guard arc floats in front of him, and two crimson X marks ahead on the right flare brighter.
Only the figure's outline gets a thick bright cyan rim; everything else stays darker with no rim.
Background: a flat deep indigo-to-dark-plum gradient with a few large, soft, darker abstract shapes of the same hue; no scenery.
Landscape 4:3, full-bleed, focal point in the upper-center, top-left and bottom corners kept simple, no frame, no text.
```

---

### 22. 凝神（`FocusMind`）
- **机制**：0 费（**谨慎**；敲前消耗，敲后去消耗）｜将你的能量回复至上限。
- **等级**：B 局部（单掌）｜**配色**：P1 午夜蓝 + 橙金描边｜**图 1**：`silent_hand_trick.png` ｜**图 2**：设定图
- **动作创意**：画面全静，**一只摊开的手掌**，四周细环向掌心收缩，掌上点亮一颗白金四角能量星。和铮铮、厚积同属手部卡，但手势完全不同（握拳 / 叠手 / 摊掌）。
```text
Use the first reference image only for art style and rendering; use the second only for costume colors, not its pose.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Few big shapes, calm centered composition, readable at thumbnail size.
Close-up of a single open hand, palm up, rising from the bottom center: a dark brown flared leather gauntlet with a white lace cuff. Everything is perfectly still. Thin pale rings shrink inward toward the palm, where one brilliant white-and-gold four-point star of energy ignites and floats just above the fingers.
Only the hand and the star get a thick bright orange-gold rim outline; everything else stays darker with no rim.
Background: a flat midnight blue-to-deep navy gradient with a few large, soft, darker concentric shapes of the same hue; no scenery.
Landscape 4:3, full-bleed, focal point in the upper-center, top-left and bottom corners kept simple, no frame, no text.
```

---

### 23. 鹰眼（`Hawkeye`）
- **机制**：1 费｜给予**标记**；每次打出，此牌施加的**标记**永久增加。
- **等级**：D 裁头（全批唯一露头）｜**配色**：P2 深酒红 + 亮黄描边｜**图 1**：`ironclad_taunt.png`（同样是遮脸 + 发光眼缝）｜**图 2**：设定图
- **动作创意**：**蒙眼的人开鹰眼**。画面只有眼罩那一条，两道鹰形金光穿透黑布，前景投出猩红十字准星。画面裁在眼罩下缘，鼻、嘴、下巴都不进画，「露鼻」问题不会出现。
- **退回风险**：模型画出眼睛轮廓。补救：追问「the cloth stays solid black; only light shines through」。
```text
Use the first reference image only for art style and rendering; use the second only for hair and blindfold colors.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Few big shapes, readable at thumbnail size.
Extreme close-up of only the upper head: a wide solid black cloth blindfold fills the frame horizontally, with wavy black hair above it and the knotted ribbon tails flying to the side. The image is cropped right at the lower edge of the blindfold, so no nose, mouth or chin is visible. Two sharp golden hawk-shaped glows burn through the solid black cloth and project a glowing crimson crosshair X mark into the foreground.
Only the blindfolded head gets a thick bright yellow rim outline; everything else stays darker with no rim.
Background: a flat deep wine red-to-dark crimson gradient with a few large, soft, darker radiating shapes of the same hue; no scenery.
Landscape 4:3, full-bleed, focal point in the upper-center, top-left and bottom corners kept simple, no frame, no text.
```

---

### 24. 周旋（`Maneuver`）
- **机制**：0 费｜抽牌。
- **等级**：B 局部（双靴）｜**配色**：P4 暗青绿 + 猩红描边｜**图 1**：`silent_footwork.png`（直接致敬原版《灵动步法》的腿部构图）｜**图 2**：设定图
- **动作创意**：画面裁在膝盖，**双靴踮脚侧滑转步**，地上一道白色虚线圆弧，两张牌被步风带起（抽牌）。V3 的鸟瞰全身构图难度高，换成了这个。
```text
Use the first reference image for art style, rendering and the low legs-only framing; use the second only for costume colors.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Few big shapes, one bold diagonal, readable at thumbnail size.
Low close-up of legs only, cropped at the knees: two black cuffed riding boots pivot lightly on their toes in a quick sidestep, the hem of a gold-trimmed black cloak swishing above them. A curved white dotted arc on the floor marks their path, and two glowing cards flutter up from the floor in their wake.
Only the leading boot gets a thick bright crimson rim outline; everything else stays darker with no rim.
Background: a flat dark teal-to-near-black green gradient with a few large, soft, darker abstract shapes of the same hue; no scenery.
Landscape 4:3, full-bleed, focal point in the upper-center, top-left and bottom corners kept simple, no frame, no text.
```

---

### 25. 扬沙障目（`SandInEyes`）
- **机制**：1 费｜丢弃牌，给予目标**虚弱**，加一张「破绽」入手。
- **等级**：敌人戏（主角只露靴子）｜**配色**：P5 古铜褐 + 冰青描边｜**图 1**：`silent_noxious_fumes.png`
- **动作创意**：**一脚踢沙糊脸**。盛碗虫闭眼搓脸咳嗽（虚弱），壳上闪出一道猩红裂纹（破绽）。
```text
Use the reference image only for art style, rendering and the look of the red rock-carrying bug.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Shapes are separated by flat color, not by black ink lines; metal and leather are two or three flat planes with no shine, no glow and no glossy highlights. Few big shapes, one bold diagonal, readable at thumbnail size.
Slapstick scene: from the lower left, a black cuffed riding boot kicks forward along the ground, throwing a big curling wave of golden sand straight into the face of a chubby red-shelled Bowlbug beetle with a grey rock on its back. The bug squeezes its eyes shut and rubs its face with its stubby legs, coughing, a small pale violet dizzy swirl above it, while a crimson crack-shaped flaw spark glints on its exposed shell.
Only the Bowlbug gets a thick bright icy cyan rim outline; everything else stays darker with no rim.
Background: a flat warm bronze-to-dark-amber gradient with a few large, soft, darker abstract shapes of the same hue; no scenery.
Landscape 4:3, full-bleed, focal point in the upper-center, top-left and bottom corners kept simple, no frame, no text.
```

---

### 26. 虎视（`StalkingGaze`）
- **机制**：1 费｜进入**正手**姿态，加一张「破绽」入抽牌堆。
- **等级**：C 剪影 + 影子｜**配色**：P3 深靛紫 + 亮青描边｜**图 1**：`sts2_reaper_form.png` ｜**图 2**：`ironclad_taunt.png`（V4.1：默认不附设定图）
- **动作创意**：低伏蓄势的剪影，**投在背后的影子是一只伏虎**，两只金色虎眼。全图只有两个大形：人剪影和虎影。
```text
Use the first reference image only for art style and rendering; use the second only for stark flat glowing-eye shadow mood, not its pose.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Shapes are separated by flat color, not by black ink lines; metal and leather are two or three flat planes with no shine, no glow and no glossy highlights. Few big shapes, one bold diagonal, readable at thumbnail size.
In the lower left, a duelist crouches low like a hunter about to pounce, drawn as a dark flat silhouette with his face lost in shadow; only two trailing black blindfold ribbons, his crimson sash and a glint along the thin straight silver rapier drawn back at his hip catch color. Cast on the background behind him, his shadow stretches huge and takes the shape of a crouching tiger with two burning gold eyes.
Only the crouching figure gets a thick bright cyan rim outline; the tiger shadow stays dark with no rim.
Background: a flat deep indigo-to-dark-plum gradient; no scenery.
Landscape 4:3, full-bleed, focal point in the upper-center, top-left and bottom corners kept simple, no frame, no text.
```

---

### 27. 相持（`Standoff`）
- **机制**：1 费｜获得**格挡**，进入**侧手**姿态。
- **等级**：A 物件（双剑轻触，左缘露手套）｜**配色**：P6 暗碳灰 + 暖金描边｜**图 1**：`regent_parry.png` ｜**图 2**：`colorless_flash_of_steel.png`（V4.1：默认不附设定图）
- **动作创意**：**两剑刚刚碰上、谁都没动**，接触点只有一粒紧绷的火花。和《绞剑》区分开：绞剑是旋拧倾倒的动态，相持是左右对称的水平静止。
```text
Use the first reference image only for art style and rendering; use the second only for flat metallic blade contrast.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Shapes are separated by flat color, not by black ink lines; metal and leather are two or three flat planes with no shine, no glow and no glossy highlights. Few big shapes, one bold horizontal line, readable at thumbnail size.
Weapons close-up, perfectly still and symmetric: from the left edge, a simple rapier with a small round silver cup guard and a thin straight silver blade, held by a dark brown gauntlet with a white lace cuff; from the right edge, a heavy dark enemy blade. The two blades barely touch in the exact center, frozen, with one tiny taut white-and-gold spark trembling at the contact point. A faint silver half-dome shield glows behind the rapier.
Only the silver rapier gets a thick bright warm gold rim outline; everything else stays darker with no rim.
Background: a flat dark charcoal-to-cool slate grey gradient with a few large, soft, darker abstract shapes of the same hue; no scenery.
Landscape 4:3, full-bleed, focal point in the upper-center, top-left and bottom corners kept simple, no frame, no text.
```

---

## 三、Nano Banana 局部修图指令（比整张重抽更省）

Nano Banana 擅长在上一张图上做对话式编辑。大体构图对了、只有一处错时，直接追问下面这些句子，不要重抽：

| 问题 | 追问句 |
|---|---|
| 剪影里出现五官 | `Keep everything the same, but make his face completely dark with no facial features.` |
| 护手画成乱线圈 | `Keep everything the same, but simplify the sword guard into one small round silver cup.` |
| 元素太多 | `Keep the composition, remove all the small shards and extra sparks, keep only the main flash.` |
| 风格偏写实/有纹理 | `Redraw in the same composition with flatter colors, fewer tones and no texture, like the first reference image.` |
| 描边加到了所有东西上 | `Keep the bright rim outline only on <焦点>, remove it from everything else.` |
| 鹰眼露出鼻子/眼睛 | `Crop the image higher so only the blindfold and hair are visible; the cloth stays solid black.` |
| 构图出到四角 | `Move the main subject toward the upper-center and leave the corners empty.` |
| 画风变成粗黑描边、带高光的手游图标 | `Redraw the same composition in the style of the reference card: no black outlines, flat color shapes, no shine or glow.` |
| 背影卡转头露出侧脸 | `Keep everything the same, but turn his head fully away from us so only the back of his head and the blindfold knot are visible.` |
| 虎视的虎和人分开了 | `Move the tiger onto the man so they overlap in the same pose, like a double exposure.` |

---

## 四、验收清单（V4）
- [ ] 出镜等级与本文一致；除《鹰眼》外不出现脸
- [ ] 元素 ≤ 3，一个主形占画面 40~70%
- [ ] 动作缩到 140px 宽仍能看懂：有一条对角线和一个冲击点
- [ ] 剑是细直剑身 + 小圆杯护手（或护手在画外），没有乱线圈
- [ ] 只有焦点主体有亮色描边，颜色与背景对比
- [ ] 背景为单色相渐变 + 大块暗形，无场景
- [ ] 平涂硬边、无纹理、无水墨线；无边框、无文字

## 五、等级分布速览
| 等级 | 卡牌 |
|---|---|
| A 物件 | 绞剑 |
| B 局部 | 尘嚣俱上（撒牌）、铮铮（握拳挂甲）、厚积（叠手按剑首）、动态预测（两指点）、凝神（摊掌）、周旋（双靴转步）、且战且退（后撤靴 + 锤落空） |
| C 剪影 / 背影 | 决斗礼仪（竖剑礼）、虎视（人虎叠影）、相持（背影对峙） |
| D 裁头 | 鹰眼 |
| 敌人戏 | 游移、扬沙障目 |
