# Coastal Sorcerer（海岸术士）未实装蓝卡能力与白卡 Prompt 合集

> **最新同步提醒**：本文件中仍未实装的 7 张卡（`吸纳`、`海风`、`会心一手`、`法术防备`、`简短咒语`、`疏浚`、`信风`）已全部升级/改思路并统一收录至 **[卡牌美术Prompt_终版补全V3.md](./卡牌美术Prompt_终版补全V3.md)**，生图时请直接以该终版文件为准。

> **蓝卡能力（第一节）已全面升级至 V3 项目锚定标准**（遵循 [卡牌与美术设计标准_Prompt规范.md](./卡牌与美术设计标准_Prompt规范.md) V3，以 `anchor_browse.jpg` 与 `anchor_overflow.jpg` 为风格锚点）：
> 1. **渲染与线条**：干净的 2D 平涂赛璐珞、2~3 阶硬边色块、细深色外轮廓、内部几乎无线，无笔刷/纹理/渐变喷枪。
> 2. **角色固定固有色**：深海军蓝帽与斗篷（浅灰锯齿滚边）、浅灰层叠围巾、黑洞脸 + 发光青眼、蓝灰手 + 灰绷带、木杖 + 黄铜钩（每张卡保持一致）。
> 3. **背景与配色**：背景为简单平面图形（斜条纹 / 放射爆发 / 漩涡 / 单一大形），单一背景色相 + 亮青色特效 + 最多 1 个辅助色。
> 4. **上传参考图**：每次生成必须上传 `art_refs/style_refs/anchor_browse.jpg` 与 `art_refs/style_refs/anchor_overflow.jpg`（冷色卡把浏览放第一张，暖色/放射卡把溢流放第一张）。
> 5. **进度说明**：蓝卡能力共 8 张，**已全部实装完毕**！

---

## 一、其余 4 张蓝卡能力（3 张已实装 + 1 张待生成，V3 项目锚定标准）

### 1. 粗韧皮肤（`CallousedSkin` / *Calloused Skin*，蓝卡能力）`[已实装]`
- **机制**：“海风”诅咒无法对你造成伤害（升级后每次失去生命少失 1 点）；每消耗一张诅咒或状态牌，获得临时魔力强度。
- **V3 视觉设计（背面回眸 + 龟壳挡风刃｜配色 `C4 海风`｜背景 `B1 斜条纹`）**：
  - 海岸术士侧背对着镜头、回眸从宽檐帽下斜睨观众，神态从容；斗篷背后稳稳背着一面简洁几何六边形深海大龟壳。
  - 一道苍白薄荷绿的“海风”弯月风刃从右侧劈在龟壳弧面上，毫无损伤地崩碎成几片青色魔力光片弹开。
- **推荐参考图顺序**：`anchor_browse.jpg`（第 1 张） + `anchor_overflow.jpg`（第 2 张）
- **Prompt**：
```text
Match the art style, rendering, outline quality and the character design of the attached reference images exactly.
Slay the Spire style card illustration, clean 2D flat cel-shaded digital art. Bold simple shapes, 2-3 flat tones per surface with hard shadow edges, a thin dark outer outline and almost no interior lines, smooth flat fills with no texture. Expressive cartoon acting and a strong, readable silhouette.
The Coastal Sorcerer: an oversized floppy deep navy wide-brimmed pointed wizard hat with a bent tip and jagged brim, the face is a dark void with two glowing cyan eyes, a thick layered light grey scarf wrapped over the lower face, a deep navy cloak with pale grey jagged trim, pale blue-grey hands with grey bandaged forearms, a crooked wooden staff topped with a brass question-mark-shaped hook.
Chest-up back-three-quarter view: the sorcerer wears a large, chunky, simple hexagonal deep-sea turtle shell strapped across their back and calmly glances back over one shoulder toward the viewer. A sweeping pale mint green crescent wind blade slashes from the right and shatters harmlessly against the turtle shell, popping into a few bright cyan diamond shards.
Effects are bold stylized flat shapes in bright cyan, with pale mint green as the only secondary accent.
Background: three wide flat diagonal bands in shades of dark teal and near-black green.
The character fills about half to two-thirds of the frame, focal point in the upper-center; keep the top-left corner and the bottom corners simple. 4:3 horizontal, full-bleed, no frame, no text.
```

---

### 2. 经验汇总（`ExperienceSummary` / *Compendium*，蓝卡能力）`[已实装]`
- **机制**：战斗结束时，获得额外附魔奖励（为牌组中一张牌附魔：伶俐 `2→3`）。
- **V3 视觉设计（躺椅仰睡 + 脸盖魔法书｜配色 `C3 星紫` · 辅助色金色｜背景 `B1 斜条纹`）**：
  - 海岸术士舒舒服服仰躺在木制沙滩躺椅上睡大觉，一本摊开成“人”字形的深蓝金边魔法书稳稳盖在整张脸上，大海军蓝巫师帽向后推歪靠在椅背上，一只蓝灰绷带手懒洋洋垂在扶手旁；几缕亮青色附魔光波和金色小星芒正从书页底下悄悄飘出。
- **推荐参考图顺序**：`anchor_browse.jpg`（第 1 张） + `anchor_overflow.jpg`（第 2 张）
- **Prompt**：
```text
Match the art style, rendering, outline quality and the character design of the attached reference images exactly.
Slay the Spire style card illustration, clean 2D flat cel-shaded digital art. Bold simple shapes, 2-3 flat tones per surface with hard shadow edges, a thin dark outer outline and almost no interior lines, smooth flat fills with no texture. Expressive cartoon acting and a strong, readable silhouette.
The Coastal Sorcerer: an oversized floppy deep navy wide-brimmed pointed wizard hat with a bent tip and jagged brim, a thick layered light grey scarf wrapped around the neck, a deep navy cloak with pale grey jagged trim, pale blue-grey hands with grey bandaged forearms. A thin warm gold outline separates the character from the background.
Relaxed comedic sleeping pose: leaning far back sound asleep in a simple wooden beach lounge chair, the sorcerer has a thick, open dark-blue gold-trimmed spellbook resting face-down like a tent directly over their entire face, with their oversized navy wizard hat tilted back behind the book and one bandaged arm dangling lazily off the armrest. Gentle bright cyan enchantment wisps and a few tiny golden stars drift upward from beneath the open pages.
Effects are bold stylized flat shapes in bright cyan, with gold as the only secondary accent.
Background: three wide flat diagonal bands in shades of violet and deep indigo purple.
The sleeping sorcerer in the lounge chair fills about two-thirds of the frame, focal point in the upper-center; keep the top-left corner and the bottom corners simple. 4:3 horizontal, full-bleed, no frame, no text.
```

---

### 3. 法术规范（`SpellDiscipline` / *Arcane Discipline*，蓝卡能力）`[已实装]`
- **机制**：虚无；打出获得 `2` 点魔力强度；每回合开始时多抽 `1` 张牌。
- **V3 视觉设计（扶正帽子特写｜配色 `C3 星紫` · 辅助色金色｜背景 `B2 放射爆发`）**：
  - 紧贴头部与双手的近景特写，画面核心是那顶宽大的深海军蓝巫师帽：术士一手牵扯拉平宽大帽檐，另一只手抬高扶正弯曲的尖帽顶，令帽子端正挺拔，帽檐下露出沉稳发光的青色双眼，帽周沿着校准轨迹亮起简洁的亮青色对齐线与几颗金色小星芒。
- **推荐参考图顺序**：`anchor_browse.jpg`（第 1 张） + `anchor_overflow.jpg`（第 2 张）
- **Prompt**：
```text
Match the art style, rendering, outline quality and the character design of the attached reference images exactly.
Slay the Spire style card illustration, clean 2D flat cel-shaded digital art. Bold simple shapes, 2-3 flat tones per surface with hard shadow edges, a thin dark outer outline and almost no interior lines, smooth flat fills with no texture. Expressive cartoon acting and a strong, readable silhouette.
The Coastal Sorcerer: an oversized floppy deep navy wide-brimmed pointed wizard hat with a bent tip and jagged brim, the face is a dark void with two glowing cyan eyes, a thick layered light grey scarf wrapped over the lower face, a deep navy cloak with pale grey jagged trim, pale blue-grey hands with grey bandaged forearms. A thin warm gold outline separates the character from the background.
Tight head-and-hands close-up centered on the oversized navy wizard hat: one pale blue-grey bandaged hand neatly tugs and levels the wide hat brim straight while the other hand reaches up to steady and straighten the pointed hat tip into tidy alignment, glowing cyan eyes peering calmly from under the brim as crisp bright cyan alignment lines and small golden sparks gleam along the straightened hat.
Effects are bold stylized flat shapes in bright cyan, with gold as the only secondary accent.
Background: a symmetrical radial burst of wide rays with concentric rings in shades of violet and deep indigo purple.
The oversized wizard hat and both hands fill about two-thirds of the frame, focal point in the upper-center; keep the top-left corner and the bottom corners simple. 4:3 horizontal, full-bleed, no frame, no text.
```

---

### 4. 逢凶化吉（`TurnIllToGood` / *Silver Lining*，蓝卡能力）`[已实装]`
- **机制**：升级后固有；每回合首次抽到诅咒牌时，获得 `2` 点魔力强度。
- **V3 视觉设计（掰开诅咒牌现明珠｜配色 `C5 熔金`｜背景 `B3 漩涡`）**：
  - 海岸术士胸以上近景，帽檐下两只发光青眼微微弯起、神态胸有成竹（暖色背景加一圈细暖黄外描边，同「溢流」将角色干净剥离）。
  - 术士双手在胸前像撬开蚌壳般把一张暗紫带刺的诅咒牌生生掰成两半，裂缝正中升起一颗饱满耀眼的亮青色魔力明珠，把两瓣暗紫诅咒壳向外弹开并散出几片青白光屑。
- **推荐参考图顺序**：`anchor_overflow.jpg`（第 1 张） + `anchor_browse.jpg`（第 2 张）
- **Prompt**：
```text
Match the art style, rendering, outline quality and the character design of the attached reference images exactly.
Slay the Spire style card illustration, clean 2D flat cel-shaded digital art. Bold simple shapes, 2-3 flat tones per surface with hard shadow edges, a thin dark outer outline and almost no interior lines, smooth flat fills with no texture. Expressive cartoon acting and a strong, readable silhouette.
The Coastal Sorcerer: an oversized floppy deep navy wide-brimmed pointed wizard hat with a bent tip and jagged brim, the face is a dark void with two glowing cyan eyes, a thick layered light grey scarf wrapped over the lower face, a deep navy cloak with pale grey jagged trim, pale blue-grey hands with grey bandaged forearms. A thin warm yellow outline separates the character from the background.
Chest-up close-up with eyes happily narrowed: holding a dark thorny purple-magenta cursed card in front of their chest like a clam shell, the sorcerer cracks it cleanly in half with both hands as a large, round, blazing bright cyan mana pearl rises out of the split center, pushing the two dark card halves apart with a few chunky cyan shards.
Effects are bold stylized flat shapes in bright cyan, with deep purple-magenta as the only secondary accent.
Background: a few wide flat swirling spiral bands in shades of golden orange and warm brown-red.
The character fills about half to two-thirds of the frame, focal point in the upper-center; keep the top-left corner and the bottom corners simple. 4:3 horizontal, full-bleed, no frame, no text.
```

---

## 二、未实装白卡（9 张）+ 初始卡（1 张）

> 当前白卡攻击共 8 张，其中 **7 张已实装**（`魔导`、`溢流`、`竭尽打击`、`魔力打击`、`凝滞飞弹`、`升华提取`、`报应`），仅剩 **1 张待生成**（`会心一手`）；**未实装白卡技能共 4 张** + **未实装初始卡 1 张（`吸纳`）**。
> **A 组白卡攻击已升级至 V3 项目锚定标准**（极简 3~5 大形状、姿势/视角各不相同、支持非角色核心构图）；B 组白卡技能仍为旧 V1 草稿待后续升级。

---

### A. 白卡攻击（V3 项目锚定标准）

### 1. 魔力打击（`ManaStrike` / *Arcane Strike*，白卡攻击）`[已实装]`
- **机制**：1 费｜造成 `10→13` 伤害；手牌中每有一张其他附魔牌，额外造成 `4` 点伤害。
- **V3 视觉设计（角色腾空斜向俯冲重斩｜配色 `C2 赤潮` · 辅助色洋红｜背景 `B1 斜条纹`）**：
  - 极简 3 要素：侧身跃起俯冲的海岸术士 + 划过前景的一道巨型亮青弯月斩光 + 紧扣在黄铜杖钩正中的 **1 张发光洋红边附魔牌**。区别于「溢流」的正面展开与「竭尽打击」的垂直砸地，采用强烈倾斜的腾空挥砍剪影。
- **上传参考图**：`anchor_overflow.jpg`（第 1 张） + `anchor_browse.jpg`（第 2 张）
```text
Match the art style, rendering, outline quality and the character design of the attached reference images exactly.
Slay the Spire style card illustration, clean 2D flat cel-shaded digital art. Bold simple shapes, 2-3 flat tones per surface with hard shadow edges, a thin dark outer outline and almost no interior lines, smooth flat fills with no texture. Expressive cartoon acting and a strong, readable silhouette.
The Coastal Sorcerer: an oversized floppy deep navy wide-brimmed pointed wizard hat with a bent tip and jagged brim, the face is a dark void with two glowing cyan eyes, a thick layered light grey scarf wrapped over the lower face, a deep navy cloak with pale grey jagged trim, pale blue-grey hands with grey bandaged forearms, a crooked wooden staff topped with a brass question-mark-shaped hook. A thin warm yellow outline separates the character from the background.
Dynamic mid-air side lunge: twisting sharply in mid-air from the upper right, the sorcerer swings the hooked staff downward in a violent diagonal cleave, carving one huge, sweeping bright cyan crescent slash across the foreground with a single glowing magenta-rimmed enchanted card locked inside the brass hook.
Effects are bold stylized flat shapes in bright cyan, with magenta as the only secondary accent.
Background: three wide flat diagonal bands in shades of vermilion orange and deep crimson red.
The character and slash fill about two-thirds of the frame, focal point in the upper-center; keep the top-left corner and the bottom corners simple. 4:3 horizontal, full-bleed, no frame, no text.
```

---

### 2. 凝滞飞弹（`StagnantMissile` / *Stasis Bolt*，白卡攻击）`[已实装]`
- **机制**：2 费｜给予目标缓慢（Slow），造成 `15→17` 伤害。
- **V3 视觉设计（无主角 · 飞弹贯通古铜沙漏定格时空｜配色 `C5 熔金` · 背景 `B1 斜条纹`）**：
  - 极简 3 要素，干净帅气：一枚锋利高速的**亮青色魔力晶弹**从左下向右上斜穿贯入一只**倾斜的古黄铜沙漏**正中央；沙漏被瞬间击裂，但飞溅的几片碎玻璃与流沙却被**两道发光金色凝滞光环**彻底**冻停定格**在半空中（一眼秒懂“凝滞 + 飞弹”）。
- **上传参考图**：`anchor_overflow.jpg`（第 1 张） + `anchor_browse.jpg`（第 2 张）
```text
Match the art style, rendering, and outline quality of the attached reference images exactly.
Slay the Spire style card illustration, clean 2D flat cel-shaded digital art. Bold simple shapes, 2-3 flat tones per surface with hard shadow edges, a thin dark outer outline and almost no interior lines, smooth flat fills with no texture. Strong, readable silhouette and frozen bullet-time impact.
No character: a sleek, razor-sharp bright cyan crystal missile shoots diagonally from lower left to upper right, punching cleanly straight through the center of a tilted antique brass hourglass. Two crisp flat golden stasis rings lock tightly around the impact, freezing a few shattered glass shards and bright golden sand clumps completely motionless in mid-air.
Effects are bold stylized flat shapes in bright cyan, with gold as the only secondary accent.
Background: three wide flat diagonal bands in shades of warm amber orange and deep burnt-red.
The pierced hourglass and missile fill about two-thirds of the frame, focal point in the upper-center; keep the top-left corner and the bottom corners simple. 4:3 horizontal, full-bleed, no frame, no text.
```

---

### 3. 会心一手（`Masterstroke` / *Masterstroke*，白卡攻击）`[V3 重设思路 · 闪光一闪破敌]`
- **机制**：2 费｜造成 `14→19` 伤害；若本回合内变化出过攻击牌，获得 `2` 点能量。
- **V3 视觉设计（闪光一击 + 压帽青眼一闪爆裂十字星芒｜配色 `C2 赤潮` · 辅助色金白闪光｜背景 `B2 放射爆发`）**：
  - 极简高反差「一闪（Flash Strike）」：深暗酒红高反差背景中，海岸术士压低宽檐帽处于凌厉挥斩后的收招侧影，帽檐阴影下**一只锐利发光青眼迸出长长的锋利光尾（眼神闪光）**，法杖斜收于身后；前方横贯画幅斜劈过**一道刺眼纯白带亮青边的细长一闪斩线**，在焦点击碎处爆开一颗**巨大锐利的纯白配耀金四角十字闪光星芒**（同时呼应“闪光帅气一击”与触发回能的金光特征）。
- **上传参考图**：`anchor_overflow.jpg`（第 1 张） + `anchor_browse.jpg`（第 2 张）
```text
Match the art style, rendering, outline quality and the character design of the attached reference images exactly.
Slay the Spire style card illustration, clean 2D flat cel-shaded digital art. Bold simple shapes, 2-3 flat tones per surface with hard shadow edges, a thin dark outer outline and almost no interior lines, smooth flat fills with no texture. Expressive cartoon acting and a strong, readable silhouette.
The Coastal Sorcerer: an oversized floppy deep navy wide-brimmed pointed wizard hat with a bent tip and jagged brim, the face is a dark void with glowing cyan eyes, a thick layered light grey scarf wrapped over the lower face, a deep navy cloak with pale grey jagged trim, pale blue-grey hands with grey bandaged forearms, a crooked wooden staff topped with a brass question-mark-shaped hook. A thin bright gold outline separates the character from the background.
Dramatic anime-style flash-cut follow-through pose: swept in deep shadow on the left with hat brim pulled low and cloak flaring behind after a lightning-fast dash, one glowing cyan eye flares with a razor-sharp light glint streak while the hooked staff sweeps back cleanly. Across the right foreground, one blinding, ultra-crisp pure-white and bright-cyan diagonal slash line erupts at its center into a colossal, sharp four-point pure-white and golden flash starburst with crisp radial light needles.
Effects are bold stylized flat shapes in dazzling white-cyan, with blazing gold as the only secondary accent.
Background: a high-contrast radial burst of wide rays in shades of near-black wine red and deep fiery crimson.
The sorcerer silhouette and blazing flash starburst fill about two-thirds of the frame, focal point in the upper-center; keep the top-left corner and the bottom corners simple. 4:3 horizontal, full-bleed, no frame, no text.
```

---

### 4. 升华提取（`SublimationExtract` / *Sublimate*，白卡攻击）`[已实装]`
- **机制**：1 费｜造成 `10` 伤害；清除手牌中一张牌的附魔或升级，你的下 `1→2` 张附魔牌耗能变为 `0`。
- **V3 视觉设计（无角色 · 垂直向上炼金提纯光枪｜配色 `C3 星紫` · 辅助色金色｜背景 `B4 单一大形`）**：
  - 极简 3 要素：画幅中下方一张水平横置、逐渐褪色的深灰卡牌 + 贴着牌面向上挑起的黄铜海钩 + 一道从卡牌表面被彻底抽离、垂直冲天锐化成笔直锋利光枪的亮青金色升华能量柱（纯垂直升腾张力，干净克制）。
- **上传参考图**：`anchor_browse.jpg`（第 1 张） + `anchor_overflow.jpg`（第 2 张）
```text
Match the art style, rendering, and outline quality of the attached reference images exactly.
Slay the Spire style card illustration, clean 2D flat cel-shaded digital art. Bold simple shapes, 2-3 flat tones per surface with hard shadow edges, a thin dark outer outline and almost no interior lines, smooth flat fills with no texture. Strong, readable silhouette.
No character: a single dull dark-grey card lies flat across the lower center as an antique brass question-mark-shaped sea hook lifts upward off its surface, peeling away a radiant bright cyan and gold essence ribbon that condenses vertically upward into one razor-sharp, blazing cyan-and-gold spear beam shooting straight toward the top edge.
Effects are bold stylized flat shapes in bright cyan, with gold as the only secondary accent.
Background: one huge abstract glowing golden ring halo set against deep violet and dark indigo.
The card, hook and rising spear beam fill about two-thirds of the frame, focal point in the upper-center; keep the top-left corner and the bottom corners simple. 4:3 horizontal, full-bleed, no frame, no text.
```

---

### 5. 报应（`Retribution` / *Retribution*，白卡攻击）`[已实装]`
- **机制**：1 费｜造成 `15→18` 伤害；将抽牌堆中的一张牌变化为海风。
- **V3 视觉设计（无角色 · 环形回旋重斩与海风反噬｜配色 `C2 赤潮` · 辅助色苍白薄荷绿｜背景 `B3 漩涡`）**：
  - 极简 2 要素构成极致因果张力：一道横贯画面的巨大 `C` 字形回旋轨迹——前半段是黄铜海钩卷着炽烈亮青斩击光弧凶猛劈过右上角，后半段同一条尾迹顺势急转回卷至左下角，蜕变为一道锋利的苍白薄荷绿“海风”弯月风刃呼啸反扑（整张画只讲“劈出重击、招回海风”的一体回旋，绝无多余元素）。
- **上传参考图**：`anchor_overflow.jpg`（第 1 张） + `anchor_browse.jpg`（第 2 张）
```text
Match the art style, rendering, and outline quality of the attached reference images exactly.
Slay the Spire style card illustration, clean 2D flat cel-shaded digital art. Bold simple shapes, 2-3 flat tones per surface with hard shadow edges, a thin dark outer outline and almost no interior lines, smooth flat fills with no texture. Dynamic sweeping motion and a strong, readable silhouette.
No character: a brass question-mark-shaped sea hook whips through the air along one huge, continuous C-shaped boomerang arc—its leading edge carving a fierce, broad bright cyan slash across the upper right, while the curving wake loops tightly back toward the lower left and sharpens into a sinister pale mint green crescent wind blade whipping backward in recoil.
Effects are bold stylized flat shapes in bright cyan, with pale mint green as the only secondary accent.
Background: a few wide flat swirling vortex bands in shades of deep wine red and dark crimson.
The sweeping boomerang arc fills about two-thirds of the frame, focal point in the upper-center; keep the top-left corner and the bottom corners simple. 4:3 horizontal, full-bleed, no frame, no text.
```

---

### B. 白卡技能（4 张）+ 初始技能（1 张）

### 6. 法术防备（`SpellWard` / *Spellward*，白卡技能）
- **机制**：1 费｜获得 `6→8` 格挡；为手牌中的一张技能牌附魔：灵巧 `3`（Nimble）。
```text
Official Slay the Spire card illustration art style, minimalist 2D vector-like flat cel-shaded digital art.
CRITICAL SHADING & NO-MEANINGLESS-OUTLINES RULE: Use large, unified, contiguous flat color blocks (strictly 2 flat tones per surface: one broad lit plane and one single connected shadow mass). Do NOT generate meaningless outlines! NEVER draw internal black lines inside water barriers, linen wraps, or feather-wing runes. Keep all internal shading boundaries 100% lineless (pure flat color-block meets pure flat color-block directly like cut-paper vector art), reserving bold outer contours and a crisp pure-white outer rim-light outline ONLY for the outermost silhouettes. Flat graphic comic deflection sparks (solid unshaded cream-white and bright orange shards).
BACKGROUND & PALETTE: Vibrant high-saturation electric-cyan and deep Prussian ocean-blue graphic background patterned with bold flat diagonal bands.
80%+ FILL RATIO & EDGE-BLEEDING ZOOM: Extreme tight 4:3 close-up filling 85% of the canvas, bleeding off the left, right, and bottom edges, leaving less than 15% visible background.
COMPOSITION & STRICT PHYSICAL LOGIC (SINGLE UNIFIED ACTION): Curving prominently across the right side is a thick, flat-shaded translucent aqua geometric water-shield dome deflecting incoming bright-orange sparks strictly outward to the right. Sheltered directly behind the water dome at the left-center, the Coastal Sorcerer's pale blue-grey hand wrapped in 2-3 broad grey bands holds the antique brass sea-hook and touches its curved tip straight onto the center of a crisp navy skill card gripped in the lower sleeve cuff, plating the card with sleek, glowing emerald-aqua feather-wing runes and outward cream-white comic sparks.
Full-bleed 4:3 horizontal illustration.
Negative Constraints: NO meaningless outlines, NO decorative internal linework, NO black lines inside water shapes, NO full standing figure, NO disconnected floating cards, NO soft airbrushing, NO card frame, NO borders, NO text, NO watermarks.
```

---

### 7. 简短咒语（`BriefIncantation` / *Cantrip*，白卡技能）
- **机制**：`1→0` 费｜你的下一张附魔牌的附魔效果翻倍。
```text
Official Slay the Spire card illustration art style, minimalist 2D vector-like flat cel-shaded digital art.
CRITICAL SHADING & NO-MEANINGLESS-OUTLINES RULE: Use large, unified, contiguous flat color blocks (strictly 2 flat tones per surface: one broad lit plane and one single connected shadow mass). Do NOT generate meaningless outlines! NEVER draw internal black ink crease lines on the hat, scarf, wrist wraps, or diamond frames. Keep all internal shading boundaries 100% lineless (pure flat color-block meets pure flat color-block directly like cut-paper vector art), reserving bold outer contours and a glowing electric-cyan rim-light outline ONLY for the outermost silhouettes. Flat graphic comic impact effects (solid unshaded cream-white starburst flash).
BACKGROUND & PALETTE: Intense deep twilight-indigo and royal-violet graphic background patterned with bold flat diagonal bands.
80%+ FILL RATIO & EDGE-BLEEDING ZOOM: Extreme macro close-up filling 85% of the canvas, bleeding off all four edges, leaving less than 15% visible background.
COMPOSITION & STRICT PHYSICAL LOGIC (FINGER-SNAP TWIN RESONANCE): Filling the upper half in tight Z-axis overlap behind the foreground hand are the Coastal Sorcerer's wide-brimmed deep navy wizard hat, broad lineless grey scarf bands, and two playfully narrowed glowing electric-cyan eyes. In the center foreground, their pale blue-grey bandaged hand snaps thumb and middle finger together. Directly at the thumb-finger friction point ignites a crisp flat cream-white and sunny-yellow starburst that projects TWO massive, identical, twin-stacked glowing electric-cyan and neon-magenta diamond arcane frames expanding radially outward.
Full-bleed 4:3 horizontal illustration.
Negative Constraints: NO meaningless outlines, NO decorative internal crease lines, NO letters or numbers, NO symbols inside rings, NO fragmented small shadows, NO soft airbrushing, NO card frame, NO borders, NO watermarks.
```

---

### 8. 疏浚（`Dredge` / *Scour*，白卡技能）
- **机制**：1 费｜抽 `3→4` 张牌；变化 `3` 张手牌；消耗。
```text
Official Slay the Spire card illustration art style, minimalist 2D vector-like flat cel-shaded digital art.
CRITICAL SHADING & NO-MEANINGLESS-OUTLINES RULE: Use large, unified, contiguous flat color blocks (strictly 2 flat tones per surface: one broad lit plane and one single connected shadow mass). Do NOT generate meaningless outlines! NEVER draw internal black ink lines inside splashing wave ribbons, bandages, sea-mud, or burning ash wisps. Keep all internal shading boundaries 100% lineless (pure flat color-block meets pure flat color-block directly like cut-paper vector art), reserving a bold dark outer contour and a crisp pure-white + electric-cyan rim-light outline ONLY for the outermost silhouettes. Flat graphic comic splash droplets and cream-white spray shards.
BACKGROUND & PALETTE: Vibrant high-saturation electric-cyan and deep Prussian ocean-blue graphic background patterned with bold flat diagonal speed-line bands.
80%+ FILL RATIO & EDGE-BLEEDING ZOOM: Extreme tight 4:3 macro close-up filling 85% of the canvas, bleeding off the lower-left and upper-right edges, leaving less than 15% visible background.
COMPOSITION & STRICT PHYSICAL LOGIC (DREDGING UP FROM THE SEABED + TRANSMUTATION & EXHAUST): Plunging aggressively from the upper-left, the Coastal Sorcerer's pale blue-grey bandaged hand drives the curved antique brass sea-hook deep down into a swirling flat dark-indigo seabed silt vortex at the lower-center, hauling upward a dramatic fan of FOUR glowing slate-blue cards bursting upward out of a violent electric-cyan splash. STRICT TRANSFORMATION & EXHAUST PHYSICS: Three of the hauled cards are visibly warping mid-air at their upper edges along the brass hook's glowing purple-teal swirl—shifting into neon-magenta and seafoam-cyan new forms—while the worn outer wooden dredge-scoop / burnt grey parchment edge at the lower-right cleanly dissolves upward into thin pale-ash geometric exhaust embers.
Full-bleed 4:3 horizontal illustration.
Negative Constraints: NO meaningless outlines, NO decorative internal linework, NO black lines inside water splashes, NO disconnected floating cards outside the hook/water arc, NO fragmented small shadows, NO soft airbrushing, NO card frame, NO borders, NO text, NO watermarks.
```

---

### 9. 信风（`TradeWind` / *Trade Wind*，白卡技能）
- **机制**：`1→0` 费｜所有敌人在本回合失去 `4` 点力量；往手牌中加入 `1` 张海风。
```text
Official Slay the Spire card illustration art style, minimalist 2D vector-like flat cel-shaded digital art.
CRITICAL SHADING & NO-MEANINGLESS-OUTLINES RULE: Use large, unified, contiguous flat color blocks (strictly 2 flat tones per surface: one broad lit plane and one single connected shadow mass). Do NOT generate meaningless outlines! NEVER draw internal black ink lines around wind ribbons, cloth wraps, or weapon shards. Keep all internal shading boundaries 100% lineless (pure flat color-block meets pure flat color-block directly like cut-paper vector art), reserving bold outer contours and a glowing seafoam-cyan rim-light outline ONLY for the outermost silhouettes. Flat graphic wind speed-slashes (solid unshaded icy-white and pale seafoam ribbons).
BACKGROUND & PALETTE: Vibrant high-saturation deep ocean-blue and electric-aqua graphic background patterned with bold flat diagonal gale bands.
80%+ FILL RATIO & EDGE-BLEEDING ZOOM: Extreme tight 4:3 close-up filling 85% of the canvas and bleeding off the left, right, and upper-right edges, leaving less than 15% visible background.
COMPOSITION & STRICT PHYSICAL LOGIC (OVERPOWERING GALE + SEA BREEZE RESIDUE): From the bottom-left, the Coastal Sorcerer's bandaged hand hooks the curved antique brass sea-hook sideways into a rushing, sweeping ribbon of pale seafoam-green and icy-white gale-force trade winds blasting rightward. STRICT PHYSICS: The howling gale slams head-on into two shadowy, heavy dark-maroon clawed gauntlets and spiked maces lunging from the right, instantly knocking them backward in defeat and stripping their fiery strength sparks cleanly away toward the right edge, while a single trailing dark-teal ghost-wind crescent peels straight off the brass hook into a crisp card held securely in the sorcerer's lower hand.
Full-bleed 4:3 horizontal illustration.
Negative Constraints: NO meaningless outlines, NO black outlines around wind streaks, NO internal black crease lines, NO small full-body standing figure, NO fragmented small shadows, NO soft airbrushing, NO card frame, NO borders, NO text, NO watermarks.
```

---

### 10. *(初始技能)* 吸纳（`Absorb` / *Absorb*，初始技能）
- **机制**：1 费｜为手牌中的一张牌附魔：伶俐 `4→6`（Adroit）。
```text
Official Slay the Spire card illustration art style, minimalist 2D vector-like flat cel-shaded digital art.
CRITICAL SHADING & NO-MEANINGLESS-OUTLINES RULE: Use large, unified, contiguous flat color blocks (strictly 2 flat tones per surface: one broad lit plane and one single connected shadow mass). Do NOT generate meaningless outlines! NEVER draw internal black lines around mist streams, card edges, or linen wraps. Keep all internal shading boundaries 100% lineless (pure flat color-block meets pure flat color-block directly like cut-paper vector art), reserving bold outer contours and an electric-cyan rim-light outline ONLY for the outermost silhouettes. Flat graphic comic absorption sparks (solid unshaded cream-white and bright cyan shards).
BACKGROUND & PALETTE: High-saturation deep Prussian-blue and dark ocean-teal graphic background patterned with bold flat diagonal bands.
80%+ FILL RATIO & EDGE-BLEEDING ZOOM: Extreme tight 4:3 close-up filling 85% of the canvas and bleeding off the lower-left and outer edges, leaving less than 15% visible background.
COMPOSITION & STRICT PHYSICAL LOGIC: From the lower-left, the Coastal Sorcerer's pale blue-grey hand wrapped in 2-3 broad lineless grey linen bands grips both the curved antique brass sea-hook AND the bottom edge of a large centered slate-blue card framed inside the brass hook arc. Broad, flat-shaded ribbons of glowing seafoam-cyan and neon-violet sea-mist spiral centripetally INWARD from all four edges straight through the brass hook into the face of the held card, igniting a sharp, sleek flat purple-cyan swift-wing rune emblem at its core.
Full-bleed 4:3 horizontal illustration.
Negative Constraints: NO meaningless outlines, NO decorative internal linework, NO disconnected floating cards without hand contact, NO fragmented small shadows, NO soft airbrushing, NO card frame, NO borders, NO text, NO watermarks.
```

---

## 三、蓝卡技能（2 张）与海风诅咒（1 张）（V3 项目锚定标准）

### 1. 海风（`SeaBreeze` / *Sea Breeze*，诅咒牌）
- **机制**：不可打出；回合结束时若在手牌中，失去 `1` 点生命。
- **V3 视觉设计（化作鬼手搔刮尖顶帽｜配色 `C4 海风` · 辅助色苍白薄荷绿｜背景 `B3 漩涡`）**：
  - 海岸术士近景，帽檐下两只发光青眼无奈又警惕地向上斜瞥；一阵苍白薄荷绿的“海风”气流在头顶上方凝出一只瘦长透明的鬼爪风手，正调皮又阴森地搔刮、拨弄着术士那顶深海军蓝尖顶巫师帽的折弯帽尖，刮起几缕锐利的亮青色风痕。
- **推荐参考图顺序**：`anchor_browse.jpg`（第 1 张） + `anchor_overflow.jpg`（第 2 张）
```text
Match the art style, rendering, outline quality and the character design of the attached reference images exactly.
Slay the Spire style card illustration, clean 2D flat cel-shaded digital art. Bold simple shapes, 2-3 flat tones per surface with hard shadow edges, a thin dark outer outline and almost no interior lines, smooth flat fills with no texture. Expressive cartoon acting and a strong, readable silhouette.
The Coastal Sorcerer: an oversized floppy deep navy wide-brimmed pointed wizard hat with a bent tip and jagged brim, the face is a dark void with two glowing cyan eyes, a thick layered light grey scarf wrapped over the lower face, a deep navy cloak with pale grey jagged trim.
Chest-up close-up: looking annoyed with narrowed glowing cyan eyes glancing upward, the sorcerer is pestered from above as a swirling gust of pale mint green sea breeze forms a long, wispy clawed ghostly hand reaching down to mischievously scratch and tug at the bent pointed tip of their navy wizard hat, kicking up a few sharp bright cyan wind streaks.
Effects are bold stylized flat shapes in bright cyan, with pale mint green as the only secondary accent.
Background: a few wide flat swirling spiral bands in shades of dark teal and near-black green.
The sorcerer and wind-hand scratching the hat fill about two-thirds of the frame, focal point in the upper-center; keep the top-left corner and the bottom corners simple. 4:3 horizontal, full-bleed, no frame, no text.
```

---

### 2. 醒神（`Awaken` / *Awaken*，蓝卡技能）`[已实装]`
- **机制**：2 费消耗｜消耗手牌中所有（升级后任意数量）无附魔牌，每消耗一张获得 `4→5` 点格挡。
- **V3 视觉设计（致敬经典动画“床上猛然吓醒”｜配色 `C1 深海` · 辅助色暖黄惊吓芒｜背景 `B2 放射爆发`）**：
  - 致敬经典动漫“噩梦吓醒弹坐”名场面：海岸术士猛然从简单床铺上笔直弹坐起来，掀飞浅灰被子，两只蓝灰绷带手僵硬高举，原本软塌折弯的大海军蓝巫师帽被吓得微微惊飞、帽尖笔直竖起，帽檐下两只发光青眼瞬间瞪成巨大的滑稽圆盘，身周炸开锐利的亮青与暖黄惊吓闪电芒。
- **推荐参考图顺序**：`anchor_overflow.jpg`（第 1 张） + `anchor_browse.jpg`（第 2 张）
```text
Match the art style, rendering, outline quality and the character design of the attached reference images exactly.
Slay the Spire style card illustration, clean 2D flat cel-shaded digital art. Bold simple shapes, 2-3 flat tones per surface with hard shadow edges, a thin dark outer outline and almost no interior lines, smooth flat fills with no texture. Expressive cartoon acting and a strong, readable silhouette.
The Coastal Sorcerer: an oversized floppy deep navy wide-brimmed pointed wizard hat with a bent tip and jagged brim, the face is a dark void with two glowing cyan eyes, a thick layered light grey scarf wrapped over the lower face, a deep navy cloak with pale grey jagged trim, pale blue-grey hands with grey bandaged forearms. A thin bright cyan outline separates the character from the background.
Classic cartoon startled-awake tribute: bolting rigidly upright out of a simple bed in sudden shock, the sorcerer flings the rumpled grey blanket upward as both bandaged hands freeze stiffly raised in the air. The oversized navy wizard hat pops slightly up off their head with its tip standing stiffly upright in fright, and their two glowing cyan eyes widen into huge, comical shocked circles framed by sharp bright cyan and warm-yellow lightning jolt sparks.
Effects are bold stylized flat shapes in bright cyan, with warm yellow as the only secondary accent.
Background: a sharp radial burst of wide shock rays in shades of deep midnight blue and dark teal.
The startled sorcerer bolting up in bed fills about two-thirds of the frame, focal point in the upper-center; keep the top-left corner and the bottom corners simple. 4:3 horizontal, full-bleed, no frame, no text.
```

---

### 3. 静水流深（`StillWaterGrace` / *Still Water Grace*，蓝卡技能）`[已实装]`
- **机制**：1 费（升级保留）｜获得 `8→10` 点格挡；本回合保留所有带有附魔的手牌。
- **V3 视觉设计（致敬莫奈《睡莲》平涂宁静水面 + 角落静躺｜配色 `C1 深海` · 辅助色洋红睡莲｜背景平静水面）**：
  - 致敬莫奈《睡莲》的平涂赛璐珞演绎：如镜般宁静的深青蓝池面铺展画面，中上方漂浮着几片简洁光滑的大圆蓝绿睡莲叶与两朵盛开的洋红睡莲花；在画面右下方角落（避开底部裁切边），海岸术士双手交叠胸前、安详仰面静静漂浮在水面上，大海军蓝巫师帽压低，两只青眼闭成惬意的月牙，身周漾开两道极简亮青色静水涟漪。
- **推荐参考图顺序**：`anchor_browse.jpg`（第 1 张） + `anchor_overflow.jpg`（第 2 张）
```text
Match the art style, rendering, outline quality and the character design of the attached reference images exactly.
Slay the Spire style card illustration, clean 2D flat cel-shaded digital art. Bold simple shapes, 2-3 flat tones per surface with hard shadow edges, a thin dark outer outline and almost no interior lines, smooth flat fills with no texture. Calm, whimsical composition and a strong, readable silhouette.
The Coastal Sorcerer: an oversized floppy deep navy wide-brimmed pointed wizard hat with a bent tip and jagged brim, the face is a dark void with two glowing cyan eyes, a thick layered light grey scarf wrapped over the lower face, a deep navy cloak with pale grey jagged trim, pale blue-grey hands with grey bandaged forearms.
Playful flat cel-shaded homage to Monet's Water Lilies: a tranquil, mirror-still pond of deep teal and ocean blue fills the frame, dotted across the upper center with a few large, smooth blue-green lily pads and two simple magenta water lily blossoms. Floating serenely on their back in the lower-right area well inside the frame, the Coastal Sorcerer rests peacefully with bandaged arms folded over their chest, navy wizard hat resting low, and glowing cyan eyes closed into relaxed happy crescents as two thin crisp bright cyan ripples ring around them.
Effects are bold stylized flat shapes in bright cyan ripples, with magenta lily blossoms as the only secondary accent.
Background: broad calm flat horizontal bands of deep ocean blue and tranquil teal water surface.
The lily pond and floating sorcerer fill the frame harmoniously, keeping the top-left corner and bottom-left corner open and simple. 4:3 horizontal, full-bleed, no frame, no text.
```
