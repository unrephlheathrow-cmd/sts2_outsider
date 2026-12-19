# 孤剑爵士（LoneSwordKnight）· 金卡技能卡面 Prompt（V4 · 典故版）

> **适用**：8 张金卡技能（Rare Skill，全部待画）｜**目标模型**：Nano Banana｜**当前标准**：**V4.1**
> **通用规范**（出镜等级、身份锚点、剑的固定写法、P1~P6 配色与描边、V4.1 参考图分工与纠偏句、局部修图追问表、验收清单）同 [蓝卡技能 V4](./孤剑爵士_蓝卡技能卡面Prompt_V4.md)。

## 零、金卡专属要点

### 1. 每张金卡加一个「典故」
金卡要和白卡、蓝卡拉开档次。每张在 V4 的「一个动作」之上，再挂一个**能一眼认出的典故**，来源只有三类：
- **中世纪决斗道具与礼俗**：掷手套、沙上划线、决斗前的酒杯、半披风当盾
- **古典剑术手稿与传说**：Fiore 手稿里的四美德兽、Thibault《剑术学院》的神秘圆、亚瑟王湖中仙女
- **梗与名作**：金蝉脱壳 / 忍者替身术、《少女革命》玫瑰决斗、科米蛙喝茶

典故只决定**画什么**，画风仍然是 STS2 平涂。

### 2. 英文 Prompt 不写作品名
写《少女革命》《Kermit》这类作品名，模型会把画风一起拉过去（变成动漫或布偶质感）。所以英文里**只描述画面**，作品名只写在中文备注里。传说类（亚瑟王）可以点到为止。

### 3. 仍然遵守 V4 减负规则
- 不出现脸；剪影都不用。8 张全部是物件、手、靴子或胸口局部。
- 不画怪物。需要「被攻击」的地方只画白色斩击线或一截暗色刀尖。
- 每张最多 3 个元素，剑用固定写法或把护手裁出画外。
- 每张附一个**备选梗**，主方案退回两次以上就换备选。

### 配色与参考图
| 卡牌 | 典故 | 配色（背景 / 描边） | 图 1 |
|---|---|---|---|
| 全身而退 | 金蝉脱壳：空披风 | P6 暗碳灰 / 暖金 | `silent_cloak_and_dagger.png` |
| 迫近 | Thibault 神秘圆 | P4 暗青绿 / 猩红 | `silent_footwork.png` |
| 无瑕 | 《少女革命》玫瑰决斗 | P1 午夜蓝 / 橙金 | `regent_parry.png` |
| 威慑 | 沙上划线 | P5 古铜褐 / 冰青 | `colorless_flash_of_steel.png` |
| 举剑 | 湖中仙女授剑 | P3 深靛紫 / 亮青 | `ironclad_pommel_strike.png` |
| 喝斥 | 手套掌掴 | P2 深酒红 / 亮黄 | `silent_hand_trick.png` |
| 打量 | Fiore 猞猁与圆规 | P1 午夜蓝 / 橙金 | `silent_hand_trick.png` |
| 以逸待劳 | 科米蛙喝茶 | P3 深靛紫 / 亮青 | `ironclad_taunt.png` |

画到手套、靴子、披风或胸口时，V4.1 **默认不再附设定图**（`lone_sword_canonical_design.jpg`），图 2 改用同色调原版卡（如 `colorless_flash_of_steel.png` 或 `silent_cloak_and_dagger.png`）；仅在颜色反复跑偏时临时将设定图作第 3 张（`use the third image only for colors`）。

---

## 一、金卡 · 技能（8 张）

### 1. 全身而退（`CleanRetreat`）
- **机制**：X 费｜获得格挡 X 次。
- **典故**：**金蝉脱壳 / 忍者替身术**。敌人砍中的只是一件空披风，人早已沿着脚印离场。
- **动作创意**：半披风悬在半空、还保持着肩膀的形状，**里面没有人**。三道斩击打在披风上，被三层金色护盾逐层挡住（X 次格挡）；一串白色虚线脚印走出画外。
- **等级**：A 物件｜**备选梗**：卡通里的「人跑了，只剩一个人形烟圈」。
```text
Use the first reference image only for art style and rendering; use the second only for clean flat slash-and-cloth contrast.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Shapes are separated by flat color, not by black ink lines; metal and leather are two or three flat planes with no shine, no glow and no glossy highlights. Few big shapes, one bold diagonal, readable at thumbnail size.
An empty black half-cloak with gold-embroidered trim hangs in mid-air in the center, still holding the shape of a man's shoulders, but there is nobody inside it. Three sharp white strike streaks hit it from the right, and each one stops against a curved gold shield layer stacked inside the cloak, three layers in total, with a small white spark at every hit. A trail of white dotted footprints leads away from the cloak toward the upper left and out of the frame.
Only the empty cloak gets a thick bright warm gold rim outline; everything else stays darker with no rim.
Background: a flat dark charcoal-to-cool slate grey gradient with a few large, soft, darker abstract shapes of the same hue; no scenery.
Landscape 4:3, full-bleed, focal point in the upper-center, top-left and bottom corners kept simple, no frame, no text.
```

---

### 2. 迫近（`CloseIn`）
- **机制**：2 费｜将目标的**标记**层数翻倍（升级后：每次打出耗能 −1）。
- **典故**：**Gérard Thibault《剑术学院》（1630）的神秘圆**。西班牙「真正的剑术」（La Verdadera Destreza）在地面画几何圆，按弦线步步逼近对手。
- **动作创意**：地面画着金色几何圆（圆内套方形和弦线），一只马靴**踩上内圈弦线**逼向圆心；圆心的 X 标记一分为二（翻倍）。
- **等级**：B 局部（单靴）｜**备选梗**：JoJo「哦？你正在接近我吗？」——两道剪影互相逼近，背景画紫色锯齿气场。会出现对手剪影，所以只作备选。
- **退回风险**：地面出现文字和注释。补救：追问「remove all letters and numbers from the diagram」。
```text
Use the first reference image for art style, rendering and the low legs-only framing; use the second only for crisp flat geometric shapes.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Shapes are separated by flat color, not by black ink lines; metal and leather are two or three flat planes with no shine, no glow and no glossy highlights. Few big shapes, one bold diagonal, readable at thumbnail size.
Low view across a dark floor painted with a large, simple gold geometric diagram: a big circle with a square and a few straight chords drawn inside it, like the floor circles of old Spanish fencing schools, with no letters or numbers. A single black cuffed riding boot steps firmly onto an inner chord, advancing toward the center. At the exact center of the circle, a glowing crimson X mark splits into two overlapping X marks.
Only the boot gets a thick bright crimson rim outline; everything else stays darker with no rim.
Background: a flat dark teal-to-near-black green gradient with a few large, soft, darker abstract shapes of the same hue; no scenery.
Landscape 4:3, full-bleed, focal point in the upper-center, top-left and bottom corners kept simple, no frame, no text.
```

---

### 3. 无瑕（`Flawless`）
- **机制**：2 费｜进入**正手**姿态，获得格挡。
- **典故**：**《少女革命》玫瑰决斗**：胸前插一朵玫瑰，花被打落就算输。也呼应「决斗者胸前佩花」的浪漫传统。
- **动作创意**：画面裁在领口以下。胸前别着一朵完美的红玫瑰，剑笔直前指（正手）；几道斩击撞在玫瑰前的金色圆盾上弹开，**一片花瓣都没掉**。
- **等级**：B 局部（胸口 + 剑）｜**备选梗**：《巨蟒与圣杯》黑骑士「只是皮肉伤」的反转——全身完好、一尘不染的白蕾丝袖口。
- **退回风险**：模型补出头部。补救：追问「crop at the collar, no head」。
```text
Use the first reference image only for art style and rendering; use the second only for crisp flat color separation, not its pose.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Shapes are separated by flat color, not by black ink lines; metal and leather are two or three flat planes with no shine, no glow and no glossy highlights. Few big shapes, one bold diagonal, readable at thumbnail size.
Close-up of a chest, cropped just below a white lace collar, no head: a dark charcoal doublet with a diagonal brown leather strap and one perfect crimson rose pinned over the heart. A dark brown gauntlet with a white lace cuff holds a simple rapier straight forward in guard (a long thin straight silver blade, a small round silver cup guard and a black tassel). Several white strike streaks bounce off a round gold shield floating just in front of the rose, and not a single petal is touched.
Only the rose and the gold shield get a thick bright orange-gold rim outline; everything else stays darker with no rim.
Background: a flat midnight blue-to-deep navy gradient with a few large, soft, darker abstract shapes of the same hue; no scenery.
Landscape 4:3, full-bleed, focal point in the upper-center, top-left and bottom corners kept simple, no frame, no text.
```

---

### 4. 威慑（`Intimidate`）
- **机制**：1 费｜给予所有带**标记**的敌人**虚弱**。
- **典故**：**「在沙上划一条线」**。阿拉莫传说、西部片和武侠片里的「越线者死」。
- **动作创意**：剑尖在沙地上**拖出一条发光的横线**；线另一侧的三个 X 标记缩着往后退、颜色变暗、滴下淡紫色（虚弱）。不画敌人，X 标记就代表被标记的敌人。
- **等级**：B 局部（手 + 剑尖）｜**备选梗**：把剑倒插在地上，剑的影子拉得巨长，盖住三个 X。
```text
Use the first reference image only for art style and rendering; use the second only for sharp flat glow-free contrast.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Shapes are separated by flat color, not by black ink lines; metal and leather are two or three flat planes with no shine, no glow and no glossy highlights. Few big shapes, one bold horizontal line, readable at thumbnail size.
Low close-up over warm sand: from the left edge, a dark brown gauntlet with a white lace cuff drags the tip of a thin straight silver rapier through the sand, carving one long glowing white line straight across the frame. On the far side of the line, three glowing crimson X marks shrink back and tremble, turning dull as pale violet drips run off them.
Only the glowing line and the blade tip get a thick bright icy cyan rim outline; everything else stays darker with no rim.
Background: a flat warm bronze-to-dark-amber gradient with a few large, soft, darker abstract shapes of the same hue; no scenery.
Landscape 4:3, full-bleed, focal point in the upper-center, top-left and bottom corners kept simple, no frame, no text.
```

---

### 5. 举剑（`RaiseBlade`）
- **机制**：1 费（敲前消耗，敲后取消消耗）｜**侧手**：进入**双手**姿态；**正手**：下一张攻击牌对所有敌人生效。
- **典故**：**亚瑟王传说·湖中仙女授剑**（一只手臂从湖中升起，高举圣剑）。顺带致敬《巨蟒与圣杯》「躺在池塘里的怪女人发剑」梗。
- **动作创意**：平静的夜湖中央**升起一只戴棕皮手套、白蕾丝袖口的手臂**，高举细剑；湖面一圈圈涟漪，剑身向全画面放出宽光束（下一击打全体）。把蓝卡技能里的伸手动作换成了从湖里升起，画面最有仪式感。
- **等级**：B 局部（手臂）｜**备选梗**：希曼「By the power of Grayskull!」双手举剑引雷（对应双手姿态）。
```text
Use the first reference image only for art style and rendering; use the second only for bold flat vertical silhouette mood.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Shapes are separated by flat color, not by black ink lines; metal and leather are two or three flat planes with no shine, no glow and no glossy highlights. Few big shapes, one bold vertical line, readable at thumbnail size.
Like the Arthurian legend: a single arm rises straight up out of a calm, dark lake in the center, wearing a dark brown flared leather gauntlet with a white lace cuff, and holds a simple rapier high toward the sky (a long thin straight silver blade, a small round silver cup guard and a black tassel). Rings of ripples spread across the water around the arm, and wide beams of white light fan out from the raised blade across the whole frame.
Only the arm and the raised rapier get a thick bright cyan rim outline; everything else stays darker with no rim.
Background: a flat deep indigo-to-dark-plum gradient with wide soft radiating shapes of the same hue; no scenery.
Landscape 4:3, full-bleed, focal point in the upper-center, top-left and bottom corners kept simple, no frame, no text.
```

---

### 6. 喝斥（`Rebuke`）
- **机制**：1 费｜抽牌，丢弃牌；每丢弃一张带词条的牌，所有敌人失去**力量**。
- **典故**：**手套掌掴**。贵族决斗前用脱下的手套抽对方脸，是最高级的羞辱和挑战。
- **动作创意**：一只手捏着**脱下的皮手套袖口**狠狠一抽，划出一道猩红掌掴冲击波；扇形手牌被抽飞三张（丢弃），每张飞走的牌都撞断一小截暗色剑刃，碎片落下（敌人失去力量）。不画被抽的人，冲击波本身就是动作。
- **等级**：B 局部（手 + 手套）｜**备选梗**：「Silence, peasant.」——手套食指一抬，三张牌像噤声的观众一样僵住。
- **退回风险**：模型把手套画在手上。补救：追问「the glove is taken off and held by its cuff, the hand is bare」。
```text
Use the first reference image only for art style and rendering; use the second only for bold flat shockwave shapes.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Shapes are separated by flat color, not by black ink lines; metal and leather are two or three flat planes with no shine, no glow and no glossy highlights. Few big shapes, one bold diagonal, readable at thumbnail size.
Close-up of a bare tanned hand swinging in from the left, holding a removed dark brown leather glove by its white lace cuff and whipping it through the air in a sharp slap. A big crimson slap shockwave cracks across the frame and knocks three cards out of a fan; as the cards spin away, each one snaps a small dark blade in half, and the broken pieces fall.
Only the swinging glove gets a thick bright yellow rim outline; everything else stays darker with no rim.
Background: a flat deep wine red-to-dark crimson gradient with a few large, soft, darker abstract shapes of the same hue; no scenery.
Landscape 4:3, full-bleed, focal point in the upper-center, top-left and bottom corners kept simple, no frame, no text.
```

---

### 7. 打量（`SizeUp`）
- **机制**：1 费｜将抽牌堆中的若干张牌**变化**为「时机」（`Opening`）。
- **典故**：**Fiore dei Liberi《战斗之花》（约 1410）的四美德兽**之一：**手持圆规的猞猁**，代表审慎（Prudentia）——「没有谁比我猞猁看得更清，我永远用圆规与尺度安排一切」。
- **动作创意**：手套捏着一把**黄铜圆规**，两脚卡在一叠牌上丈量；被量到的两张牌翻成金色、印着钥匙孔符号（「时机」= 对手露出的空当）。背后一个巨大的猞猁头平涂剪影，耳尖簇毛、双眼发光。
- **等级**：B 局部（手 + 圆规）｜**备选梗**：裁缝量体——软尺绕着三张牌量一圈，量完的牌变金。
```text
Use the first reference image only for art style and rendering; use the second only for calm flat shadow contrast.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Shapes are separated by flat color, not by black ink lines; metal and leather are two or three flat planes with no shine, no glow and no glossy highlights. Few big shapes, readable at thumbnail size.
Close-up of a dark brown gauntlet with a white lace cuff holding a pair of brass measuring dividers, their two points resting on a small fanned stack of cards in the center. The two cards under the points flip over into glowing gold cards, each marked with a simple keyhole symbol. Behind them, a huge flat silhouette of a lynx head with tufted ears and two glowing eyes watches calmly, like the lynx holding dividers in a medieval fencing manual.
Only the hand, the dividers and the two gold cards get a thick bright orange-gold rim outline; the lynx stays dark with no rim.
Background: a flat midnight blue-to-deep navy gradient; no scenery.
Landscape 4:3, full-bleed, focal point in the upper-center, top-left and bottom corners kept simple, no frame, no text.
```

---

### 8. 以逸待劳（`WaitAtEase`）
- **机制**：1 费｜给予所有敌人**标记**；随后对**标记**值大于当前生命的敌人触发**标记**。
- **典故**：**科米蛙喝茶「But that's none of my business」**，换成中世纪版的银酒杯。也呼应《孙子兵法》「以逸待劳」。
- **动作创意**：前景一只手套**悠闲地端起银酒杯**，酒面纹丝不动；背景一排三个 X 标记，**最大的那个自己炸开**（标记 > 生命），另外两个继续亮着。主角一眼都不看，就是笑点。
- **等级**：B 局部（手 + 酒杯）｜**备选梗**：「还在等待」骷髅梗的反转——沙漏流尽，X 标记自己裂开。
```text
Use the first reference image only for art style and rendering; use the second only for sharp flat foreground-to-background separation.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Shapes are separated by flat color, not by black ink lines; metal and leather are two or three flat planes with no shine, no glow and no glossy highlights. Few big shapes, readable at thumbnail size.
Close-up in the lower left foreground: a dark brown gauntlet with a white lace cuff calmly lifts a silver goblet of dark red wine for a sip, the wine surface perfectly still. In the background, three glowing crimson X marks hang in a row; the largest one bursts apart by itself in a sharp white flash and chunky crimson shards, while the other two keep glowing quietly.
Only the hand and the goblet get a thick bright cyan rim outline; everything else stays darker with no rim.
Background: a flat deep indigo-to-dark-plum gradient with a few large, soft, darker abstract shapes of the same hue; no scenery.
Landscape 4:3, full-bleed, focal point in the upper-center, top-left and bottom corners kept simple, no frame, no text.
```

---

## 二、典故速查
| 卡牌 | 主典故 | 备选梗 |
|---|---|---|
| 全身而退 | 金蝉脱壳 / 忍者替身术 | 卡通人形烟圈 |
| 迫近 | Thibault《剑术学院》神秘圆 | JoJo「你正在接近我吗」 |
| 无瑕 | 《少女革命》玫瑰决斗 | 《巨蟒与圣杯》黑骑士反转 |
| 威慑 | 沙上划线 | 倒插剑的巨影 |
| 举剑 | 亚瑟王湖中仙女 | 希曼举剑引雷 |
| 喝斥 | 手套掌掴挑战 | 「Silence, peasant」 |
| 打量 | Fiore 猞猁与圆规 | 裁缝量体 |
| 以逸待劳 | 科米蛙喝茶 | 「还在等待」骷髅反转 |
