# 孤剑爵士（LoneSwordKnight）· 白卡未画卡面 Prompt（V4.1 · 少画人、多讲动作）

> **适用**：尚未出图的 **10 张白卡**（攻击 `5` + 技能 `5`），全面由旧版 V3 升级至 **V4.1 标准**｜**目标模型**：Nano Banana
> **已出图（10 张，无需重画）**：`DampenSpirit`（打击气焰）、`FlourishTricks`（花招）、`ForehandCleave`（正劈）、`HighGuard`（高位架势）、`HookCut`（勾手）、`KeenSense`（察觉）、`PinpointStrike`（定点打击）、`RecklessAdvance`（冒进）、`SweepingSlash`（大开大合）、`WristFlick`（翻腕）。
> **通用规范**（出镜等级、身份锚点、剑的固定写法、P1~P6 配色与描边、局部修图指令、验收清单）同 [蓝卡技能 V4](./孤剑爵士_蓝卡技能卡面Prompt_V4.md)。默认仅附 1~2 张原版 STS2 卡图（`_dev_archive/art_refs/sts2_vanilla_card_refs/`），**默认不附设定图**；仅在颜色反复跑偏时临时将设定图作第 3 张（`use the third image only for colors`）。

---

## 零、本批速览

| # | 卡牌 | 类名 | 等级 | 配色（背景 / 描边） | 图 1 / 图 2 |
|---:|---|---|---|---|---|
| 1 | 反手劈 | `BackhandCleave` | B 局部（单手 + 披风角） | P1 午夜蓝 / 橙金 | `regent_parry.png` / `colorless_flash_of_steel.png` |
| 2 | 先攻 | `FirstStrike` | B 局部（腰侧拔剑） | P6 暗碳灰 / 暖金 | `colorless_flash_of_steel.png` / `silent_cloak_and_dagger.png` |
| 3 | 箭步 | `Lunge` | C 剪影（全身弓步） | P5 古铜褐 / 冰青 | `sts2_reaper_form.png` / `silent_footwork.png` |
| 4 | 突刺 | `PiercingThrust` | A 物件（双刺线） | P1 午夜蓝 / 橙金 | `colorless_flash_of_steel.png` / `ironclad_pommel_strike.png` |
| 5 | 甩腕抽击 | `WristSnap` | B 局部（手甩牌成鞭） | P2 深酒红 / 亮黄 | `silent_hand_trick.png` / `colorless_flash_of_steel.png` |
| 6 | 后撤步 | `Backstep` | B 局部（双靴后退） | P4 暗青绿 / 猩红 | `silent_footwork.png` / `regent_parry.png` |
| 7 | 借力 | `BorrowForce` | 敌人戏（盛碗虫互砸） | P5 古铜褐 / 冰青 | `silent_noxious_fumes.png` / `ironclad_pommel_strike.png` |
| 8 | 铁门势 | `IronGateGuard` | A 物件（低位斜剑 + 盾门） | P6 暗碳灰 / 暖金 | `regent_parry.png` / `ironclad_taunt.png` |
| 9 | 长尾势 | `LongTailGuard` | C 剪影（背影拖剑） | P3 深靛紫 / 亮青 | `sts2_reaper_form.png` / `silent_cloak_and_dagger.png` |
| 10 | 羞辱 | `Taunt` | 敌人戏（盛碗虫壳刻 X） | P2 深酒红 / 亮黄 | `silent_noxious_fumes.png` / `colorless_flash_of_steel.png` |

---

## 一、白卡 · 攻击（待画 5 张）

### 1. 反手劈（`BackhandCleave`）
- **机制**：1 费（升加 `Sly` 奇巧）｜获得格挡，造成伤害；在**侧手**姿态下打出时，此牌的格挡翻倍。
- **等级**：B 局部（单手 + 披风角）｜**配色**：P1 午夜蓝 / 橙金｜**图 1**：`regent_parry.png`｜**图 2**：`colorless_flash_of_steel.png`
- **动作创意**：前景一只手套从左向右反手挥出大弯月斩，身前一道金边黑披风角顺势展开成弧盾，挡住飞溅火花。
- **补救**：护手画乱 → `simplify the sword guard into one small round silver cup`。
```text
Use the first reference image only for art style and rendering; use the second only for the flat slash shape and color rhythm.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Shapes are separated by flat color, not by black ink lines; metal and leather are two or three flat planes with no shine, no glow and no glossy highlights. Few big shapes, one bold diagonal, readable at thumbnail size.
Close-up of one hand and a cloak edge, no head shown: from the lower left, a dark brown flared leather gauntlet with a white lace cuff sweeps a simple rapier (one long thin straight silver blade, a small round silver cup guard and a black tassel) outward to the right in a wide backhand swing, carving a bold white-and-crimson crescent slash. At the left side, a flat gold-trimmed corner of a black cloak curves forward as a protective shield arc blocking three flat golden sparks.
Only the gauntlet and the sweeping white-and-crimson crescent get a thick bright orange-gold rim outline; everything else stays darker with no rim.
Background: a flat midnight blue-to-deep navy gradient with a few large, soft, darker swirl shapes of the same hue; no scenery.
Landscape 4:3, full-bleed, focal point in the upper-center, top-left and bottom corners kept simple, no frame, no text.
```

---

### 2. 先攻（`FirstStrike`）
- **机制**：0 费（固有、消耗）｜造成伤害，给予**标记**。
- **等级**：B 局部（腰侧拔剑）｜**配色**：P6 暗碳灰 / 暖金｜**图 1**：`colorless_flash_of_steel.png`｜**图 2**：`silent_cloak_and_dagger.png`
- **动作创意**：不画人脸，紧贴腰侧猩红腰带与剑鞘——手套猛然抽剑出鞘，笔直白线闪电般在右上角钉出一枚猩红 X 标记。
- **补救**：冒出上半身 → `crop below the chest, only waist, sash, scabbard and hand`。
```text
Use the first reference image only for art style and rendering; use the second only for the crisp flat hand-and-weapon framing.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Shapes are separated by flat color, not by black ink lines; metal and leather are two or three flat planes with no shine, no glow and no glossy highlights. Few big shapes, one bold diagonal, readable at thumbnail size.
Tight hip-and-hand close-up cropped below the chest, no head shown: a dark charcoal waist wrapped in a flat crimson sash, where a dark brown flared leather gauntlet with a white lace cuff whips a simple rapier (one long thin straight silver blade, a small round silver cup guard and a black tassel) straight out of a dark scabbard. The sudden draw leaves one razor-straight white speed streak stabbing diagonally to the upper right and stamping a sharp vivid crimson X mark at the tip.
Only the drawn blade and crimson X mark get a thick bright warm gold rim outline; everything else stays darker with no rim.
Background: a flat dark charcoal-to-cool slate grey gradient with three wide flat slanted bands of the same hue; no scenery.
Landscape 4:3, full-bleed, focal point in the upper-center, top-left and bottom corners kept simple, no frame, no text.
```

---

### 3. 箭步（`Lunge`）
- **机制**：2 费｜获得格挡，造成伤害，进入**正手**姿态。
- **等级**：C 剪影（全身大弓步）｜**配色**：P5 古铜褐 / 冰青｜**图 1**：`sts2_reaper_form.png`｜**图 2**：`silent_footwork.png`
- **动作创意**：侧身逆光剪影，前膝直屈 90°、后腿完全蹬直，手臂与细剑连成一条笔直水平刺线，前方撞开锐利白红光锥与一圈风环。
- **补救**：剪影露脸 → `make the face completely dark with no facial features`。
```text
Use the first reference image only for art style and rendering; use the second only for clean flat silhouette leg proportions.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Shapes are separated by flat color, not by black ink lines; metal and leather are two or three flat planes with no shine, no glow and no glossy highlights. Few big shapes, one bold horizontal line, readable at thumbnail size.
Full-body back-lit figure from left to right, drawn as a dark flat silhouette with his face lost in shadow: a duelist leaps into a deep wide fencing forward step, front knee bent straight above his ankle, back leg locked straight behind, left arm thrown back with the gold-trimmed edge of a black half-cloak flaring behind him, only two trailing black blindfold ribbons and his crimson waist sash catching color. His extended right arm holds a simple rapier (one long thin straight silver blade, a small round silver cup guard and a black tassel) level along one straight line, driving a sharp white-and-crimson piercing cone through a single flat pale wind ring.
Only the lunging figure's silhouette gets a thick bright icy cyan rim outline; everything else stays darker with no rim.
Background: a flat warm bronze-to-dark-amber gradient with three wide flat slanted bands of the same hue; no scenery.
Landscape 4:3, full-bleed, focal point in the upper-center, top-left and bottom corners kept simple, no frame, no text.
```

---

### 4. 突刺（`PiercingThrust`）
- **机制**：1 费（谨慎）｜造成伤害 **2 次**，抽牌。
- **等级**：A 物件（双刺线，护手裁出画外）｜**配色**：P1 午夜蓝 / 橙金｜**图 1**：`colorless_flash_of_steel.png`｜**图 2**：`ironclad_pommel_strike.png`
- **动作创意**：不画人！只画极速连点的两道平行银剑尖（护手裁在左画框外），上下并排穿透两个冲击圆环，顺带挑飞一张牌。
- **补救**：剑尖数量超过 2 道 → `keep only two parallel blade streaks`。
```text
Use the first reference image only for art style and rendering; use the second only for bold impact flash rhythm.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Shapes are separated by flat color, not by black ink lines; metal and leather are two or three flat planes with no shine, no glow and no glossy highlights. Few big shapes, one bold diagonal, readable at thumbnail size.
Weapon-and-effect close-up, no people: shooting in parallel from the lower left, two long thin straight silver blade tips, their hilts out of frame, pierce sharply toward the upper right through two flat pale-blue shockwave rings, trailing crisp white-and-crimson piercing streaks with a sharp white four-point star at each tip. One simple card flutters upward from the rush of air between the two lines.
Only the two piercing streaks and star tips get a thick bright orange-gold rim outline; everything else stays darker with no rim.
Background: a flat midnight blue-to-deep navy gradient with wide soft radiating shapes of the same hue; no scenery.
Landscape 4:3, full-bleed, focal point in the upper-center, top-left and bottom corners kept simple, no frame, no text.
```

---

### 5. 甩腕抽击（`WristSnap`）
- **机制**：2 费｜抽牌，丢弃牌；每丢弃一张攻击牌，对目标造成伤害。
- **等级**：B 局部（手腕甩牌成鞭）｜**配色**：P2 深酒红 / 亮黄｜**图 1**：`silent_hand_trick.png`｜**图 2**：`colorless_flash_of_steel.png`
- **动作创意**：一只手猛甩手腕，丢出的三张牌排成弧线连成一条红白鞭影，最前面那张锋利旋转切开空气。
- **补救**：卡牌超过 4 张 → `keep only three spinning cards along one arc`。
```text
Use the first reference image only for art style and rendering; use the second only for the sweeping flat motion curve.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Shapes are separated by flat color, not by black ink lines; metal and leather are two or three flat planes with no shine, no glow and no glossy highlights. Few big shapes, one bold S-curve, readable at thumbnail size.
Close-up of one hand only, entering from the lower left: a dark brown flared leather gauntlet with a white lace cuff snaps sharply outward, whipping three playing cards along a tight white-and-crimson curved motion trail like a cracking lash. The leading card slices diagonally across the upper center with a sharp white four-point impact star bursting off its edge.
Only the gauntlet and the leading card get a thick bright yellow rim outline; everything else stays darker with no rim.
Background: a flat deep wine red-to-dark crimson gradient with a few large, soft, darker swirl shapes of the same hue; no scenery.
Landscape 4:3, full-bleed, focal point in the upper-center, top-left and bottom corners kept simple, no frame, no text.
```

---

## 二、白卡 · 技能（待画 5 张）

### 6. 后撤步（`Backstep`）
- **机制**：1 费（`Sly` 奇巧）｜获得格挡，进入**侧手**姿态。
- **等级**：B 局部（低机位双靴）｜**配色**：P4 暗青绿 / 猩红｜**图 1**：`silent_footwork.png`｜**图 2**：`regent_parry.png`
- **动作创意**：画面裁在膝盖以下，两只翻口黑靴轻点后跃退开，一道敌人白色斩击正好劈在空地前方；后靴上方掠过一角金边披风。
- **补救**：出现上半身 → `crop at the knees, show only boots, cloak hem and floor`。
```text
Use the first reference image for art style, rendering and the low legs-only framing; use the second only for crisp shield-and-slash contrast.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Shapes are separated by flat color, not by black ink lines; metal and leather are two or three flat planes with no shine, no glow and no glossy highlights. Few big shapes, one bold diagonal, readable at thumbnail size.
Low close-up cropped at the knees: two black cuffed riding boots hop briskly backward toward the left edge, the gold-trimmed hem of a black cloak whipping lightly behind them. Just in front of where the boots stood, a sharp white downward enemy slash misses empty air with a curved flat pale shield arc flickering between the slash and the retreating boots.
Only the retreating boots get a thick bright crimson rim outline; everything else stays darker with no rim.
Background: a flat dark teal-to-near-black green gradient with a few large, soft, darker diagonal shapes of the same hue; no scenery.
Landscape 4:3, full-bleed, focal point in the upper-center, top-left and bottom corners kept simple, no frame, no text.
```

---

### 7. 借力（`BorrowForce`）
- **机制**：0 费（升加 `Retrieve` 寻回）｜给予虚弱，随后对目标以外的所有敌人造成等同于目标意图攻击总伤害的伤害。
- **等级**：敌人戏（盛碗虫大石互砸）｜**配色**：P5 古铜褐 / 冰青｜**图 1**：`silent_noxious_fumes.png`｜**图 2**：`ironclad_pommel_strike.png`
- **动作创意**：主角只露一根剑尖轻轻拨偏盛碗虫背上的大石头——石头顺势飞出去撞翻旁边另一只盛碗虫！整张图全是喜剧张力。
- **补救**：画成主角全身出招 → `no hero body, show only the silver blade tip nudging the falling boulder`。
```text
Use the first reference image only for art style, rendering and the look of the red rock-carrying bugs; use the second only for flat impact shapes.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Shapes are separated by flat color, not by black ink lines; metal and leather are two or three flat planes with no shine, no glow and no glossy highlights. Few big shapes, one bold diagonal, readable at thumbnail size.
Enemy comedy scene, no hero body shown: from the bottom left, the tip of a thin straight silver blade, its hilt out of frame, lightly nudges the edge of a heavy grey boulder swinging off a startled red-shelled Bowlbug beetle on the left (pale violet dizzy swirl above its head). Guided along a flat white motion arc, the boulder slams sideways into a second red-shelled Bowlbug on the right, sending it tumbling back in a crisp white four-point impact burst.
Only the flying boulder and blade tip get a thick bright icy cyan rim outline; everything else stays darker with no rim.
Background: a flat warm bronze-to-dark-amber gradient with a few large, soft, darker abstract shapes of the same hue; no scenery.
Landscape 4:3, full-bleed, focal point in the upper-center, top-left and bottom corners kept simple, no frame, no text.
```

---

### 8. 铁门势（`IronGateGuard`）
- **机制**：1 费｜获得格挡，进入**正手**姿态，抽牌。
- **等级**：A 物件（低垂细剑 + 铁门护盾轮廓）｜**配色**：P6 暗碳灰 / 暖金｜**图 1**：`regent_parry.png`｜**图 2**：`ironclad_taunt.png`
- **动作创意**：不画人！细剑低垂斜横在正中，剑身前立起一座简洁扁平的银灰拱形「铁门」几何护障，门后浮起一张被抽出的牌。
- **补救**：铁门画成复杂写实城堡门 → `keep the iron gate a simple flat arched silhouette of three straight bars`。
```text
Use the first reference image only for art style and rendering; use the second only for bold flat geometric weight.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Shapes are separated by flat color, not by black ink lines; metal and leather are two or three flat planes with no shine, no glow and no glossy highlights. Few big shapes, one bold diagonal, readable at thumbnail size.
Object close-up, no people: a simple rapier (one long thin straight silver blade, a small round silver cup guard and a black tassel) sits angled low across the center pointing diagonally downward, guarding the front of a flat stylized arched iron gate shield made of three clean silver-grey bars. Behind the gate bars, one simple card lifts softly out into the light.
Only the arched iron gate bars and rapier blade get a thick bright warm gold rim outline; everything else stays darker with no rim.
Background: a flat dark charcoal-to-cool slate grey gradient with one large soft lighter disc behind the gate; no scenery.
Landscape 4:3, full-bleed, focal point in the upper-center, top-left and bottom corners kept simple, no frame, no text.
```

---

### 9. 长尾势（`LongTailGuard`）
- **机制**：1 费｜给予所有敌人虚弱，进入**侧手**姿态。
- **等级**：C 剪影（背影拖剑）｜**配色**：P3 深靛紫 / 亮青｜**图 1**：`sts2_reaper_form.png`｜**图 2**：`silent_cloak_and_dagger.png`
- **动作创意**：完全背对镜头的剪影，细剑低低拖向身后地面拉出一条长长青紫尾迹，两圈淡紫色虚弱波纹向外荡开。背影天然回避五官和前胸狮扣。
- **补救**：转头露出侧脸 → `turn his head fully away from us so only the back of his head and blindfold knot are visible`。
```text
Use the first reference image only for art style and rendering; use the second only for flat cloak and silhouette edges.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Shapes are separated by flat color, not by black ink lines; metal and leather are two or three flat planes with no shine, no glow and no glossy highlights. Few big shapes, one bold diagonal, readable at thumbnail size.
Full-body back-view figure standing right of center, facing completely away so only the back of his dark hair and the knotted tails of a black blindfold are visible: drawn as a dark flat silhouette with a black half-cloak draped over his left shoulder (gold trim catching light, no brooch on the back) and a crimson sash. His right arm drops low behind him, trailing a simple rapier (one long thin straight silver blade, a small round silver cup guard and a black tassel) toward the lower left like a long tail, sending two broad flat pale violet ripples outward.
Only the trailing rapier and the figure's silhouette get a thick bright cyan rim outline; everything else stays darker with no rim.
Background: a flat deep indigo-to-dark-plum gradient with a few large, soft, darker swirl shapes of the same hue; no scenery.
Landscape 4:3, full-bleed, focal point in the upper-center, top-left and bottom corners kept simple, no frame, no text.
```

---

### 10. 羞辱（`Taunt`）
- **机制**：1 费｜给予**标记**；如果目标意图不是攻击，将一张「时机」加入你的手牌。
- **等级**：敌人戏（盛碗虫壳上被刻 X）｜**配色**：P2 深酒红 / 亮黄｜**图 1**：`silent_noxious_fumes.png`｜**图 2**：`colorless_flash_of_steel.png`
- **动作创意**：盛碗虫背壳被细剑尖随手划上一枚大大的猩红 X，虫子当场气得跳脚冒蒸汽；剑尖边弹出半张金光钥匙孔牌（「时机」）。不写字母，只用 X 和怒火符号。
- **补救**：画成英雄半身 → `no hero body, show only the silver blade tip carving the X`。
```text
Use the first reference image only for art style, rendering and the look of the red rock-carrying bug; use the second only for crisp flat flash shapes.
Slay the Spire 2 card illustration: clean flat cel-shaded digital art, hard-edged faceted shadow shapes with about 3 tones per material, saturated colors, smooth fills, no texture, no hatching, almost no interior lines. Shapes are separated by flat color, not by black ink lines; metal and leather are two or three flat planes with no shine, no glow and no glossy highlights. Few big shapes, one bold diagonal, readable at thumbnail size.
Enemy comedy scene, no hero body shown: a chubby red-shelled Bowlbug beetle with a grey rock on its back bounces in comical outrage with puffy white steam icons rising beside it. From the upper left, the tip of a thin straight silver blade, its hilt out of frame, flicks cleanly away after carving a bold glowing crimson X mark across the beetle's shell, flipping a single small gold card marked with a simple keyhole symbol into the corner of the frame.
Only the Bowlbug and the glowing crimson X mark get a thick bright yellow rim outline; everything else stays darker with no rim.
Background: a flat deep wine red-to-dark crimson gradient with a few large, soft, darker abstract shapes of the same hue; no scenery.
Landscape 4:3, full-bleed, focal point in the upper-center, top-left and bottom corners kept simple, no frame, no text.
```
