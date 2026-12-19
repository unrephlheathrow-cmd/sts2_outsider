# 孤剑爵士（LoneSwordKnight）· 蓝卡能力卡面 Prompt（V4 · 少画人、多讲动作）

> **适用**：8 张蓝卡能力（Uncommon Power，全部待画）｜**目标模型**：Nano Banana｜**当前标准**：**V4.1**
> **通用规范**（出镜等级、身份锚点、剑的固定写法、P1~P6 配色与描边、V4.1 参考图分工与纠偏句、局部修图追问表、验收清单）同 [蓝卡技能 V4](./孤剑爵士_蓝卡技能卡面Prompt_V4.md)。

## 零、能力卡专属要点
1. **不画敌人**：8 张全部不出现敌人或怪物，画面只有主角局部、剑和象征物。
2. **圆形卡框**：STS2 能力卡裁成圆形，所以主体**居中、紧凑**，四角只放背景。收尾句统一改为：
   > `Landscape 4:3, full-bleed, main subject centered and compact so it still reads when cropped to a circle, no frame, no text.`
3. **图腾感而非瞬间**：能力是持续生效的被动，画面用「一直在发生的小动作」或「居中悬浮的象征物」，不用攻击卡那种大爆发。
4. **零露脸**：V3 有 3 张露脸（喘息、死盯、剑气），这次全部改为手、剑或物件。

### 等级与配色
| 卡牌 | 等级 | 配色（背景 / 描边） | 图 1 |
|---|---|---|---|
| 喘息 | B 双手 | P3 深靛紫 / 亮青 | `silent_hand_trick.png` |
| 死盯 | A 剑尖正对镜头 | P2 深酒红 / 亮黄 | `ironclad_taunt.png` |
| 调遣 | B 单手 | P4 暗青绿 / 猩红 | `silent_hand_trick.png` |
| 钢铁手腕 | B 拳腕 | P6 暗碳灰 / 暖金 | `ironclad_pommel_strike.png` |
| 密令 | A 物件 | P5 古铜褐 / 冰青 | `silent_cloak_and_dagger.png` |
| 剑气 | A 悬浮剑 | P5 古铜褐 / 冰青 | `sts2_reaper_form.png` |
| 三尖放血 | A 符号 | P1 午夜蓝 / 橙金 | `colorless_flash_of_steel.png` |
| 有备无患 | B 手 + 披风 | P2 深酒红 / 亮黄 | `silent_cloak_and_dagger.png` |

画到手套、靴子或披风时，V4.1 **默认不再附设定图**（`lone_sword_canonical_design.jpg`），图 2 改为同色调原版卡（如 `silent_cloak_and_dagger.png` 或 `colorless_flash_of_steel.png`）；仅在颜色反复跑偏时临时将设定图作第 3 张（`use the third image only for colors`）。

---

## 一、蓝卡 · 能力（8 张）

### 28. 喘息（`CatchBreath`）
- **机制**：2→1 费｜每回合首次切换姿态时，获得能量。
- **等级**：B 双手｜**配色**：P3
- **动作创意**：**把剑从一只手抛到另一只手**（换手就是切换姿态），剑在半空翻转，抛物线顶点点亮一颗金色能量星。V3 的侧脸吐雾改成了手部动作。
- **退回风险**：剑在空中被画成两把。补救：追问「only one rapier, in mid-air」。
```text
Use the first reference image only for art style and rendering; use the second only for flat centered silhouette clarity, not its pose.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Shapes are separated by flat color, not by black ink lines; metal and leather are two or three flat planes with no shine, no glow and no glossy highlights. Few big shapes, readable at thumbnail size.
Close-up of two hands at the bottom left and bottom right of the frame, both dark brown flared leather gauntlets with white lace cuffs. One hand has just tossed a single simple rapier (a long thin straight silver blade, a small round silver cup guard and a black tassel) to the other, and the sword spins through the air along a curved white dotted arc. At the top of the arc, right in the center, one bright gold four-point energy star lights up.
Only the spinning rapier and the energy star get a thick bright cyan rim outline; everything else stays darker with no rim.
Background: a flat deep indigo-to-dark-plum gradient with a few large, soft, darker swirl shapes of the same hue; no scenery.
Landscape 4:3, full-bleed, main subject centered and compact so it still reads when cropped to a circle, no frame, no text.
```

---

### 29. 死盯（`DeadStare`）
- **机制**：1 费｜你施加**标记**时，额外施加层数。
- **等级**：A 剑尖正对镜头｜**配色**：P2
- **动作创意**：**剑尖死死指着你**。圆杯护手正对镜头成一个圆盘，剑尖在正中，外圈一层层猩红靶环收紧，中心叠着两层 X（额外层数）。V3 是蒙眼正脸，这里换成剑尖。剑尖正对镜头本身就是同心圆，正好适配圆形卡框。
- **退回风险**：透视画不出来，剑变成侧面。补救：追问「the blade points straight at the viewer, we see the round guard face-on」。
```text
Use the reference image only for art style and rendering.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Shapes are separated by flat color, not by black ink lines; metal and leather are two or three flat planes with no shine, no glow and no glossy highlights. Few big shapes, readable at thumbnail size.
A rapier pointed straight at the viewer, seen dead-on: the small round silver cup guard is a flat disc in the center of the frame, with the sharp blade tip coming right at us from its middle; a dark brown gauntlet with a white lace cuff holds it from behind. Around the tip, three crimson target rings tighten inward, and a glowing crimson X sits on the tip doubled into two overlapping layers.
Only the round guard and blade tip get a thick bright yellow rim outline; everything else stays darker with no rim.
Background: a flat deep wine red-to-dark crimson gradient with wide soft concentric shapes of the same hue; no scenery.
Landscape 4:3, full-bleed, main subject centered and compact so it still reads when cropped to a circle, no frame, no text.
```

---

### 30. 调遣（`Dispatch`）
- **机制**：2→1 费｜接下来的 **3 个回合（含本回合）** 结束时，选一张手牌添加**保留**和**寻回**。
- **等级**：B 单手｜**配色**：P4
- **动作创意**：**把一张王牌藏进袖口**，留着下回合用。手指捏着发光的牌往白蕾丝袖口里塞，一道金色回旋箭头绕牌一圈（保留 + 寻回）。
```text
Use the first reference image only for art style and rendering; use the second only for crisp flat hand-and-card rhythm, not its pose.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Shapes are separated by flat color, not by black ink lines; metal and leather are two or three flat planes with no shine, no glow and no glossy highlights. Few big shapes, one bold diagonal, readable at thumbnail size.
Close-up of one hand in the center of the frame: a dark brown flared leather gauntlet with a wide white lace cuff. Between two fingers it holds one glowing card and slyly slides it halfway into the lace cuff, hiding it up the sleeve for later. A single curved gold arrow loops once around the card.
Only the hand and the hidden card get a thick bright crimson rim outline; everything else stays darker with no rim.
Background: a flat dark teal-to-near-black green gradient with a few large, soft, darker abstract shapes of the same hue; no scenery.
Landscape 4:3, full-bleed, main subject centered and compact so it still reads when cropped to a circle, no frame, no text.
```

---

### 31. 钢铁手腕（`IronWrist`）
- **机制**：1 费｜你的攻击对拥有**格挡**的敌人额外造成伤害。
- **等级**：B 拳腕｜**配色**：P6
- **动作创意**：**手腕箍着三道铁环**，握剑稳如铁铸，剑尖顶在一块圆铁板上，铁板裂成蛛网。铁板是抽象的「格挡」象征，不画持盾的敌人。
```text
Use the first reference image only for art style and rendering; use the second only for bold flat metallic plane contrast, not its pose.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Shapes are separated by flat color, not by black ink lines; metal and leather are two or three flat planes with no shine, no glow and no glossy highlights. Few big shapes, one bold diagonal, readable at thumbnail size.
Close-up of a fist and wrist rising from the lower left: a dark brown flared leather gauntlet with a white lace cuff, its wrist locked in three thick bands of dark iron, grips a simple rapier with a small round silver cup guard. The thin straight blade presses its tip into a round thick iron plate floating in the center, and the plate cracks open in a white spiderweb with a few chunky iron chips flying off.
Only the iron-banded wrist and fist get a thick bright warm gold rim outline; everything else stays darker with no rim.
Background: a flat dark charcoal-to-cool slate grey gradient with a few large, soft, darker abstract shapes of the same hue; no scenery.
Landscape 4:3, full-bleed, main subject centered and compact so it still reads when cropped to a circle, no frame, no text.
```

---

### 32. 密令（`SecretOrder`）
- **机制**：1→0 费｜回合开始时，选一张手牌**升级**。
- **等级**：A 物件｜**配色**：P5
- **动作创意**：剑尖**挑开密信的狮子火漆**，信口迸出金光（升级）。V3 方向本来就简单，这里只删掉多余描述，元素压到三个：信、剑尖、金光。
```text
Use the reference image only for art style and rendering.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Shapes are separated by flat color, not by black ink lines; metal and leather are two or three flat planes with no shine, no glow and no glossy highlights. Few big shapes, one bold diagonal, readable at thumbnail size.
Object close-up, no people: a folded dark parchment letter floats tilted in the center, sealed with a round crimson wax seal stamped with a simple lion head. From the upper right, the tip of a thin straight silver blade, its hilt out of frame, flicks the seal open, and brilliant gold light with a few white four-point stars bursts out of the opening.
Only the letter gets a thick bright icy cyan rim outline; everything else stays darker with no rim.
Background: a flat warm bronze-to-dark-amber gradient with a few large, soft, darker abstract shapes of the same hue; no scenery.
Landscape 4:3, full-bleed, main subject centered and compact so it still reads when cropped to a circle, no frame, no text.
```

---

### 33. 剑气（`SwordAura`）
- **机制**：1 费｜每当你打出原费用 ≥ 2 的牌时，对所有敌人造成伤害。
- **等级**：A 悬浮剑｜**配色**：P5
- **动作创意**：**一把剑独自竖立悬浮在正中嗡鸣**，向外一圈圈荡出月牙形剑气环。V3 要画半身剑圣，这里去掉人，只留剑，正好是圆框里的图腾。
```text
Use the reference image only for art style and rendering.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Shapes are separated by flat color, not by black ink lines; metal and leather are two or three flat planes with no shine, no glow and no glossy highlights. Few big shapes, one bold vertical line, readable at thumbnail size.
A single simple rapier floats upright in the exact center with no one holding it: a long thin straight silver blade pointing up, a small round silver cup guard and a black tassel. It hums with power, sending out three sharp concentric crescent rings of white and crimson that spread outward around it like ripples.
Only the floating rapier gets a thick bright icy cyan rim outline; everything else stays darker with no rim.
Background: a flat warm bronze-to-dark-amber gradient with wide soft radiating shapes of the same hue; no scenery.
Landscape 4:3, full-bleed, main subject centered and compact so it still reads when cropped to a circle, no frame, no text.
```

---

### 34. 三尖放血（`TriPointBleed`）
- **机制**：1 费｜每当你触发**标记**时，抽牌。
- **等级**：A 符号｜**配色**：P1
- **动作创意**：**三个 X 标记排成三角**，剑尖刺进三角中心，三个 X 同时迸裂，每个各弹出一张发光的牌（触发 → 抽牌）。V3 的「三棱剑截面 + 血槽」模型很难画对，换成了这个。
```text
Use the reference image only for art style and rendering.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Shapes are separated by flat color, not by black ink lines; metal and leather are two or three flat planes with no shine, no glow and no glossy highlights. Few big shapes, readable at thumbnail size.
Symbol close-up, no people: three glowing crimson X marks float in a neat triangle around the center. The tip of a thin straight silver blade, its hilt out of frame at the lower left, pierces the exact middle of the triangle in a sharp white four-point star, and all three X marks burst at once, each one flicking out a single glowing card.
Only the three X marks get a thick bright orange-gold rim outline; everything else stays darker with no rim.
Background: a flat midnight blue-to-deep navy gradient with wide soft concentric shapes of the same hue; no scenery.
Landscape 4:3, full-bleed, main subject centered and compact so it still reads when cropped to a circle, no frame, no text.
```

---

### 35. 有备无患（`WellPrepared`）
- **机制**：1 费｜回合结束时，手牌中每有一种词条，获得**格挡**。
- **等级**：B 手 + 披风（裁在胸下，不露脸和狮扣）｜**配色**：P2
- **动作创意**：手套掀开半披风，**内衬里整齐别着一排颜色各异的牌**，像随身百宝袋；一圈暖金圆形护盾随之亮起。和《调遣》区分：调遣是把一张牌藏进袖口，有备无患是亮出整排存货。
- **退回风险**：模型补出整个人和脸。补救：追问「crop at the chest, no head」。
```text
Use the first reference image only for art style and rendering; use the second only for bold flat color blocking, not its pose.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Shapes are separated by flat color, not by black ink lines; metal and leather are two or three flat planes with no shine, no glow and no glossy highlights. Few big shapes, readable at thumbnail size.
Close-up cropped below the chest, no head: a dark brown flared leather gauntlet with a white lace cuff pulls open a black cloak with gold-embroidered trim, revealing its dark lining. Inside, one neat row of five cards is tucked in place, each glowing a different color (gold, crimson, silver, blue, violet), and a round warm gold shield ring glows to life in front of them.
Only the open cloak edge and the row of cards get a thick bright yellow rim outline; everything else stays darker with no rim.
Background: a flat deep wine red-to-dark crimson gradient with a few large, soft, darker abstract shapes of the same hue; no scenery.
Landscape 4:3, full-bleed, main subject centered and compact so it still reads when cropped to a circle, no frame, no text.
```
