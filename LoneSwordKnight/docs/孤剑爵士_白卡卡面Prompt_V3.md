# 孤剑爵士（LoneSwordKnight）· 白卡全集卡面 Prompt（V3 差异化改版）

> **完全对标海岸术士 V3 卡面美术标准** + **强差异化构图策略**：
> 1. **渲染铁律**：干净 2D 平涂赛璐珞、每面 2~3 阶锐利硬边色块、内部完全无勾线（`completely lineless interiors`）、仅最外轮廓保留极细暗色边、零纹理、无禁词（禁用 `vector / neon / glossy / painterly / brush texture / realistic`），末尾统一 `4:3 horizontal, full-bleed, no frame, no text.`。
> 2. **两大角色外观铁律（严防 AI 画错）**：
>    - **宽黑眼罩完全蒙住双眼与鼻子（绝不露出鼻子）**，眼罩下方只露出暖棕肤色的嘴唇与下颌轮廓。
>    - **黑金半披风仅披挂在角色左半边身体/左肩**，**金狮头搭扣严格扣在左前肩**并用短金链横连至右领口小金扣——**绝对不出现在背后**！
> 3. **五大视角拉开 20 张白卡差异**（不再千篇一律“半身挥剑”）：
>    - **敌人反应 / STS2 怪物戏（4 张）**：`借力`（盛碗虫大石互砸）、`打击气焰`（《功夫》二指夹巨刃让怪物瞬间泄气）、`羞辱`（《佐罗》剑尖在盛碗虫壳/脸刻 X 气炸敌人）、`大开大合`（巨幅横斩炸飞三只带标怪物）。
>    - **极近局部特写（6 张）**：`先攻`（腰间拔剑出鞘）、`勾手`（手与花篮护手）、`定点打击`（大透视剑尖点靶心）、`翻腕`（纯手腕白蕾丝剑花）、`后撤步`（马靴步法特写，致敬原版《灵动步法》）、`察觉`（蒙眼遮鼻侧脸听声波）。
>    - **电影/贵族趣味玩梗（3 张）**：`甩腕抽击`（《牌皇》甩牌成刃+鞭抽）、`花招`（单指转剑成盾）、`突刺`（双连破风刺影）。
>    - **欧洲细剑史实架势三部曲（3 张）**：`高位架势`（双重剑影）、`铁门势`（钢银铁门光障）、`长尾势`（侧身拖尾诱敌）。
>    - **核心正/侧手大动作剑技（4 张）**：`反手劈`、`正劈`、`箭步`（标准全身击剑弓步）、`冒进`（斜倾俯冲旋斩）。

---

## 零、孤剑爵士 V3 通用锚定规范（全 88 张卡复用）

### 1. 推荐垫图组合
- **图 1（角色立绘锚）**：孤剑爵士战斗立绘（凡角色露脸/露身必传）。
- **图 2（画风渲染锚）**：
  - 攻击/挥斩/标记卡优先叠 **`loneswordheadcleave.webp`**（锁定纯白配猩红标志剑气 + 钢蓝平面色带）。
  - 防御/斗篷/火花/敌人吃瘪反应卡优先叠 **`lonesworddefence.png`**（锁定金绣边黑披风褶皱 + 金橙猩红硬边火花 + 咬牙表情平涂）。
- **图 3（可选怪物锚）**：画到**盛碗虫（Bowlbug）**或原版怪物（如邪教徒/虱虫）的反应卡，可直接顺手把游戏里的怪物截图附作第 3 张参考图，还原度拉满；不附也能靠 Prompt 里的外形描述直接出图。

### 2. 修正后的角色固有色块（严禁篡改）
- **全身 / 半身通用块（正面/三四分侧）**：
  > `The Lone Sword Knight: wavy black hair in a low ponytail, a wide black cloth blindfold completely covering both his eyes and nose (no nose visible, only his tanned mouth and jaw showing below) with two trailing black ribbons, a dark charcoal doublet with white lace collar and cuffs, a diagonal brown leather chest strap, a crimson waist sash, a black half-cloak with ornate gold embroidered trim draped strictly over his left shoulder and left side, fastened by a gold lion-head brooch on the front of his left shoulder with a short gold chain across his upper chest (never on his back), dark brown flared gauntlet gloves, and a silver swept-hilt rapier with a black tassel.`
- **背侧视角条款（如《长尾势》）**：强调 `the black half-cloak drapes over his left shoulder with its gold lion brooch hidden on the front chest (no brooch on the back)`，杜绝背后长出狮子头。
- **暗底防融边条款**（深酒红/深靛紫/暗碳灰底必加）：`A thin crisp warm gold outline separates the character from the background.`（冷色调暗底用 `pale silver outline`）。

### 3. 配色菜单（`L1~L5`）与背景菜单（`B1~B4`）
- **`L1 钢蓝冷锋`**（钢蓝/石板青/午夜深蓝）｜**`L2 猩红决斗`**（深酒红/暗绯红/近黑褐）｜**`L3 暗金荣耀`**（暗古铜褐/暖琥珀金/深焦糖）｜**`L4 幽紫诡锋`**（深靛紫/暗梅子紫/暗紫灰）｜**`L5 寒霜暗银`**（深碳灰/冷银灰/暗钢蓝）。
- **`B1 斜条纹`**（3~4 道宽大斜切色带）｜**`B2 放射`**（宽大放射光束）｜**`B3 漩涡`**（宽大旋转流带）｜**`B4 单一大形`**（单一巨型圆盘/靶环/聚光）。

---

## 一、白卡 · 攻击（Common Attack，共 11 张）

### 1. 反手劈（`BackhandCleave` / *Backhand Cleave*）
- **机制**：1 费｜获得格挡，造成伤害；在**侧手**姿态下打出时，此牌的格挡翻倍。
- **归类**：核心侧手剑技｜**构图**：胸上侧身咬牙回旋，左侧金边黑半披风（金狮扣稳稳在左前肩）向前一卷挡成护盾弧幕，右手反手由左向右甩劈纯白猩红弯月斩，披风外缘炸开暖金格挡火星。
- **配色 / 背景**：`L1 钢蓝冷锋` + 暖金火星 ｜ `B3 漩涡`
- **推荐参考图**：立绘 + `lonesworddefence.png` + `loneswordheadcleave.webp`
```text
Match the art style, rendering, outline quality and the character design of the attached reference images exactly.
Slay the Spire style card illustration, clean 2D flat cel-shaded digital art. Bold simple shapes, 2-3 flat tones per surface with razor-sharp hard shadow edges, completely lineless interiors where flat color blocks meet directly without ink lines or hatching, only a minimal thin dark outer edge on the outermost silhouette, smooth flat fills with no texture. Intense dynamic cartoon acting and a strong, readable silhouette.
The Lone Sword Knight: wavy black hair in a low ponytail, a wide black cloth blindfold completely covering both his eyes and nose (no nose visible, only his fierce clenched tanned jaw showing below) with flying ribbons, dark charcoal doublet with white lace collar and cuffs, brown leather chest strap, crimson waist sash, black half-cloak with gold embroidered trim draped strictly over his left shoulder with the gold lion brooch on the front of his left shoulder and a short gold chain across his chest (never on his back), brown flared gauntlets, silver swept-hilt rapier with black tassel.
Chest-up turning pose executing a textbook Italian rapier Roverso (backhand diagonal cut): sweeping his left-side gold-trimmed black half-cloak low across his front as a protective cape-parry, he rotates his shoulders open and extends his right sword arm cleanly from his left hip diagonally outward to the right—turning his wrist from pronation into supination (palm rotating upward) so the true edge carves a sweeping pure-white and vivid crimson crescent arc while sharp golden sparks burst along the cloak guard.
Effects are bold stylized flat shapes in pure white and vivid crimson, with warm gold sparks as the only secondary accent.
Background: wide flat swirling spiral bands in steel blue, slate teal, and deep midnight navy.
The turning duelist and backhand arc fill about two-thirds of the frame, focal point in the upper-center; keep the top-left corner and the bottom corners simple. 4:3 horizontal, full-bleed, no frame, no text.
```

---

### 2. 先攻（`FirstStrike` / *First Strike*）
- **机制**：0 费｜造成伤害，给予**标记**。
- **归类**：局部特写（腰间居合拔剑）｜**构图**：不画人脸！极近中景聚焦孤剑爵士腰侧（炭灰衣摆、猩红布腰带与左侧飘扬的金边黑披风角）——棕皮宽口手套猛然从深色剑鞘中疾抽银细剑，剑锋出鞘瞬间拉出一道极细极快的纯白闪电刺线，直接在右侧虚空烙下一枚锐利猩红十字标记！
- **配色 / 背景**：`L5 寒霜暗银` + 猩红标记 ｜ `B1 斜条纹`
- **推荐参考图**：`loneswordheadcleave.webp`（第 1 张） + 立绘
```text
Match the art style, rendering, outline quality and the character design of the attached reference images exactly.
Slay the Spire style card illustration, clean 2D flat cel-shaded digital art. Bold simple shapes, 2-3 flat tones per surface with razor-sharp hard shadow edges, completely lineless interiors where flat color blocks meet directly without ink lines or hatching, only a minimal thin dark outer edge on the outermost silhouette, smooth flat fills with no texture. Explosive lightning-fast focus and a strong, readable silhouette.
Tight hip-and-hand quick-draw close-up (no head shown): focusing on the Lone Sword Knight's dark charcoal doublet waist wrapped with the crimson fabric sash, a trailing corner of his left-side gold-trimmed black cloak, and his dark brown flared leather gauntlet glove with white lace cuff snapping the silver swept-hilt rapier (black pommel tassel whipping) out of its dark scabbard.
Instant draw-strike action: bursting diagonally from lower left to upper right, the drawn silver blade leaves a needle-sharp pure-white lightning flash line that stamps a glowing vivid crimson X-mark sigil right at the upper-right tip.
Effects are bold stylized flat shapes in pure white flash streaks and a vivid crimson X-mark, with icy silver sparks as the only secondary accent.
Background: three wide flat razor-slanted speed bands in dark charcoal grey and cool slate silver.
The gauntlet, whipping sash and quick-draw blade flash fill about two-thirds of the frame, focal point in the upper-center; keep the top-left corner and the bottom corners simple. 4:3 horizontal, full-bleed, no frame, no text.
```

---

### 3. 正劈（`ForehandCleave` / *Forehand Cleave*）
- **机制**：1 费｜造成伤害；在**正手**姿态下打出时，伤害翻倍。
- **归类**：核心正手剑技（意大利细剑 `Mandritto Fendente` 正手劈斩）｜**构图**：真实欧剑单手正劈姿态——重心前压、右脚迈步对齐，非持剑左臂后扬保持平衡，右手持银细剑从右肩外侧全力伸直右臂、手腕内旋（掌心朝下/半俯掌）由右上向左下全力劈出厚重纯白配猩红弯月斩痕，外缘迸出耀金正手剑芒。
- **配色 / 背景**：`L2 猩红决斗` + 耀金剑芒 ｜ `B2 放射`
- **推荐参考图**：立绘 + `loneswordheadcleave.webp`
```text
Match the art style, rendering, outline quality and the character design of the attached reference images exactly.
Slay the Spire style card illustration, clean 2D flat cel-shaded digital art. Bold simple shapes, 2-3 flat tones per surface with razor-sharp hard shadow edges, completely lineless interiors where flat color blocks meet directly without ink lines or hatching, only a minimal thin dark outer edge on the outermost silhouette, smooth flat fills with no texture. Fierce powerful cartoon acting and a strong, readable silhouette.
The Lone Sword Knight: wavy black hair in a low ponytail, a wide black cloth blindfold completely covering both his eyes and nose (no nose visible, only his gritted tanned jaw showing below) with whipping ribbons, dark charcoal doublet with white lace collar and cuffs, brown leather chest strap, crimson waist sash, black half-cloak with gold embroidered trim draped strictly over his left shoulder with the gold lion brooch on the front of his left shoulder and short gold chain across his chest (never on his back), brown flared gauntlets, silver swept-hilt rapier with black tassel. A thin crisp warm gold outline separates the character from the background.
Dynamic overhead forehand pose executing a textbook Italian rapier Mandritto Fendente: lunging forward from the upper left with his non-sword left arm angled back for balance, he drives his fully extended right sword arm straight down from his right shoulder—wrist pronated, knuckles leading the true edge—splitting the frame with a massive pure-white and vivid crimson downward diagonal crescent slash ringed by sharp blazing gold sparks.
Effects are bold stylized flat shapes in pure white and vivid crimson, with blazing gold as the only secondary accent.
Background: wide flat radial burst rays in deep burgundy red, dark crimson, and near-black shadow.
The cleaving duelist and towering vertical slash fill about two-thirds of the frame, focal point in the upper-center; keep the top-left corner and the bottom corners simple. 4:3 horizontal, full-bleed, no frame, no text.
```

---

### 4. 勾手（`HookCut` / *Hook Cut*）
- **机制**：1→0 费｜造成伤害，**触发目标的标记**。
- **归类**：局部特写（意大利细剑 `Filo Falso` 反刃腕部勾切，致敬参考图 2）｜**构图**：紧贴棕皮宽口手套、白蕾丝袖口与银色花篮护手（带飞舞黑流苏），真实反刃勾切动作——前臂相对稳定，仅靠手腕自仰掌急转为俯掌向内猛扣，利用细剑前段反刃（剑背近尖端）绕过格挡刁钻向上反勾，精准撕爆一枚悬浮猩红十字标记！
- **配色 / 背景**：`L1 钢蓝冷锋` + 纯白猩红碎晶 ｜ `B1 斜条纹`
- **推荐参考图**：`loneswordheadcleave.webp`（第 1 张） + 立绘
```text
Match the art style, rendering, outline quality and the character design of the attached reference images exactly.
Slay the Spire style card illustration, clean 2D flat cel-shaded digital art. Bold simple shapes, 2-3 flat tones per surface with razor-sharp hard shadow edges, completely lineless interiors where flat color blocks meet directly without ink lines or hatching, only a minimal thin dark outer edge on the outermost silhouette, smooth flat fills with no texture. Crisp razor-sharp action focus and a strong, readable silhouette.
Extreme close-up of the Lone Sword Knight's forearm and hand (no head or torso): a dark charcoal sleeve with white lace ruffle cuff and dark brown flared leather gauntlet glove gripping the ornate silver swept-hilt rapier with its black pommel tassel whipping upward.
Tight diagonal close-up from the lower left executing a real rapier false-edge wrist hook cut (Filo Falso): holding his forearm steady while snapping his gauntleted wrist sharply from supination into pronation so the narrow foible back-edge hooks upward around an invisible guard, the silver blade carves a tight curved pure-white and vivid crimson hook arc that snags and rips apart a hovering vivid crimson X-mark sigil in the upper-right center into crisp angular red and white shards.
Effects are bold stylized flat shapes in pure white and vivid crimson, with crisp icy white shards as the only secondary accent.
Background: four wide flat slanted diagonal bands in steel blue, muted slate teal, and deep midnight navy.
The gauntlet, hooked rapier and shattering crimson mark fill about two-thirds of the frame, focal point in the upper-center; keep the top-left corner and the bottom corners simple. 4:3 horizontal, full-bleed, no frame, no text.
```

---

### 5. 箭步（`Lunge` / *Lunge*）
- **机制**：2 费｜获得格挡，造成伤害，进入**正手**姿态。
- **归类**：核心剑技（标准西洋击剑大弓步 `Fencing Lunge` 全身教科书姿态！）｜**构图**：严格还原真实击剑弓步发力几何——**身体彻底侧对目标、脊背挺直不驼背**；前（右）腿大跨步深屈且**前小腿严格垂直地面（膝盖呈 90° 正对脚踝、绝不前倾超脚尖）**，前脚尖笔直指向目标；后（左）腿完全蹬直绷紧、**后脚掌严格与前脚呈 90° 垂直平踏地面蹬地发力**；右持剑臂与细剑在肩高连成**一条笔直水平直线**向前猛刺，左臂向后上方舒展伸直平衡并甩开左肩黑金半披风护体！
- **配色 / 背景**：`L3 暗金荣耀` + 纯白猩红光锥 ｜ `B1 斜条纹`
- **推荐参考图**：立绘 + `loneswordheadcleave.webp`
```text
Match the art style, rendering, outline quality and the character design of the attached reference images exactly.
Slay the Spire style card illustration, clean 2D flat cel-shaded digital art. Bold simple shapes, 2-3 flat tones per surface with razor-sharp hard shadow edges, completely lineless interiors where flat color blocks meet directly without ink lines or hatching, only a minimal thin dark outer edge on the outermost silhouette, smooth flat fills with no texture. Elegant athletic cartoon acting and a strong, readable silhouette.
The Lone Sword Knight: wavy black hair in a low ponytail, a wide black cloth blindfold completely covering both his eyes and nose (no nose visible, only his focused tanned smirk below) with trailing ribbons, dark charcoal doublet with white lace collar and cuffs, brown leather chest strap, crimson waist sash, black half-cloak with gold embroidered trim draped strictly over his left shoulder with the gold lion brooch on the front of his left shoulder and short gold chain across his chest (never on his back), brown flared gauntlets, black trousers, cuffed charcoal boots, silver swept-hilt rapier with black tassel. A thin crisp warm gold outline separates the character from the background.
Full-body textbook classical fencing Lunge from left to right: torso strictly upright and turned sideways in narrow profile; front right leg lunging deeply forward with the front shin strictly vertical at a 90-degree knee bend directly above the ankle and front boot pointing dead straight right; rear left leg locked completely straight behind with the rear boot planted flat sideways at a perpendicular 90-degree angle; his left balance arm thrown straight back and slightly upward sweeping his left-side gold-trimmed cloak dynamically behind, while his fully extended right sword arm and silver rapier align shoulder-high in one unbroken straight horizontal thrust line driving a pure-white and vivid crimson piercing cone ringed by warm gold air bursts.
Effects are bold stylized flat shapes in pure white and vivid crimson, with warm gold wind rings as the only secondary accent.
Background: three wide flat slanted bands in warm bronze-brown, dark amber shadow, and muted ochre.
The lunging fencer and thrust cone fill about two-thirds of the frame, focal point in the upper-center; keep the top-left corner and the bottom corners simple. 4:3 horizontal, full-bleed, no frame, no text.
```

---

### 6. 突刺（`PiercingThrust` / *Piercing Thrust*）
- **机制**：1 费｜造成伤害 **2 次**，抽牌。
- **归类**：高速击剑复刺特写（击剑术语 `Redoublement / Remise` 直线二连突刺）｜**构图**：标准侧身实战架势中快速直线复刺——爵士躯干窄身侧对、右持剑臂沿肩线笔直伸缩（拇指朝上对准 12 点钟标准六分位/四分位握法，绝不乱挥），前景银细剑极速连点出**两道一上一下平行并排的笔直纯白猩红穿透刺芒**与双破风圆环！
- **配色 / 背景**：`L1 钢蓝冷锋` + 冰白双环 ｜ `B2 放射`
- **推荐参考图**：立绘 + `loneswordheadcleave.webp`
```text
Match the art style, rendering, outline quality and the character design of the attached reference images exactly.
Slay the Spire style card illustration, clean 2D flat cel-shaded digital art. Bold simple shapes, 2-3 flat tones per surface with razor-sharp hard shadow edges, completely lineless interiors where flat color blocks meet directly without ink lines or hatching, only a minimal thin dark outer edge on the outermost silhouette, smooth flat fills with no texture. Sharp rapid cartoon acting and a strong, readable silhouette.
The Lone Sword Knight: wavy black hair in a low ponytail, a wide black cloth blindfold completely covering both his eyes and nose (no nose visible, only his clenched tanned jaw below) with streaming ribbons, dark charcoal doublet with white lace collar and cuffs, brown leather chest strap, crimson waist sash, black half-cloak with gold embroidered trim draped strictly over his left shoulder with the gold lion brooch on the front of his left shoulder (never on his back), brown flared gauntlets, silver swept-hilt rapier with black tassel.
Side-profile fencing Remise double-thrust from the left: keeping his torso narrow in classic en garde, he snaps his right sword arm straight out along the shoulder line (thumb upward in crisp sixte alignment) in a blinding twin linear stab, shooting two parallel pure-white and vivid crimson piercing lance streaks toward the right, each punched through a sharp flat pale-steel shockwave ring with crisp white four-point star glints.
Effects are bold stylized flat shapes in pure white and vivid crimson, with cool pale steel-white shock rings as the only secondary accent.
Background: wide flat radial speed rays in cool steel blue, slate blue, and deep midnight navy.
The thrusting duelist and twin piercing streaks fill about two-thirds of the frame, focal point in the upper-center; keep the top-left corner and the bottom corners simple. 4:3 horizontal, full-bleed, no frame, no text.
```

---

### 7. 定点打击（`PinpointStrike` / *Pinpoint Strike*）
- **机制**：1 费｜造成伤害，给予**标记**。
- **归类**：局部特写（超夸张纵深剑尖点靶心）｜**构图**：整幅画面主打近大远小的冷峻银剑尖端直指镜头前景正中，一点刺目纯白四角微芒稳稳钉死在一枚巨大的**猩红同心靶心十字标记**圆心上；后景仅虚化/缩小带出爵士微微歪头、蒙住眼鼻露出一抹从容冷笑的剪影。
- **配色 / 背景**：`L5 寒霜暗银` + 猩红靶心 ｜ `B4 单一大形`
- **推荐参考图**：`loneswordheadcleave.webp` + 立绘
```text
Match the art style, rendering, outline quality and the character design of the attached reference images exactly.
Slay the Spire style card illustration, clean 2D flat cel-shaded digital art. Bold simple shapes, 2-3 flat tones per surface with razor-sharp hard shadow edges, completely lineless interiors where flat color blocks meet directly without ink lines or hatching, only a minimal thin dark outer edge on the outermost silhouette, smooth flat fills with no texture. Poised surgical tension and a strong, readable silhouette.
Extreme foreshortened weapon close-up: filling the center foreground, the slender gleaming tip of the Lone Sword Knight's silver rapier points almost straight at the viewer, tapping dead center into a large hovering vivid crimson target crosshair sigil where a blinding pure-white four-point spark blooms; set smaller behind the ornate swept hilt, the duelist's blindfolded face (wide black blindfold covering both eyes and nose, only his cool smirking tanned mouth showing) tilts calmly with two flying ribbons. A thin crisp pale silver outline separates the silhouette from the background.
Effects are bold stylized flat shapes in vivid crimson target rings and pure white pinpoint flash, with cool silver highlights as the only secondary accent.
Background: one huge smooth flat dark steel-grey target halo disc set against near-black charcoal.
The foreshortened blade tip and crimson target sigil fill about two-thirds of the frame, focal point in the upper-center; keep the top-left corner and the bottom corners simple. 4:3 horizontal, full-bleed, no frame, no text.
```

---

### 8. 冒进（`RecklessAdvance` / *Reckless Advance*）
- **机制**：2 费｜对所有敌人造成伤害，进入**侧手**姿态。
- **归类**：核心剑技（真实击剑绝招 `Flèche` 飞刺冲锋！）｜**构图**：用击剑最“赌命式冒进”的真实高危技法 **`Flèche`（飞刺/交叉步狂冲）** 精准诠释卡名！孤剑爵士重心极度前倾越过前脚、**后腿腾空高速交叉跨过前腿疾冲向前**（双脚离地奔袭的爆发失衡感！），右臂完全平伸直刺同时借狂冲动势横掠宽阔的纯白猩红疾斩浪，左肩黑金半披风在狂风中完全向后拉平卷起金火花！
- **配色 / 背景**：`L2 猩红决斗` + 耀金火花 ｜ `B3 漩涡`
- **推荐参考图**：立绘 + `lonesworddefence.png` + `loneswordheadcleave.webp`
```text
Match the art style, rendering, outline quality and the character design of the attached reference images exactly.
Slay the Spire style card illustration, clean 2D flat cel-shaded digital art. Bold simple shapes, 2-3 flat tones per surface with razor-sharp hard shadow edges, completely lineless interiors where flat color blocks meet directly without ink lines or hatching, only a minimal thin dark outer edge on the outermost silhouette, smooth flat fills with no texture. Wild reckless cartoon acting and a strong, readable silhouette.
The Lone Sword Knight: wavy black hair in a low ponytail, a wide black cloth blindfold completely covering both his eyes and nose (no nose visible, only his daring tanned grin below) with wildly flying ribbons, dark charcoal doublet with white lace collar and cuffs, brown leather chest strap, crimson waist sash, black half-cloak with gold embroidered trim draped strictly over his left shoulder with the gold lion brooch on the front of his left shoulder (never on his back), brown flared gauntlets, silver swept-hilt rapier with black tassel. A thin crisp warm gold outline separates the character from the background.
Explosive textbook fencing Flèche (all-out running cross-step charge): pitching his entire body steeply forward past his balance point, his rear booted leg surges explosively across in front of his lead leg in an airborne running cross-step while his left-side gold-trimmed cloak whips horizontally behind and his fully extended right arm drives the silver rapier forward into a sweeping pure-white and vivid crimson charge-slash blasting across the foreground with flying golden sparks.
Effects are bold stylized flat shapes in pure white and vivid crimson, with bright gold sparks as the only secondary accent.
Background: wide flat aggressive swirling spiral ribbons in dark crimson, deep burgundy, and near-black red.
The plunging duelist, swirling cloak and wide slash fill about two-thirds of the frame, focal point in the upper-center; keep the top-left corner and the bottom corners simple. 4:3 horizontal, full-bleed, no frame, no text.
```

---

### 9. 大开大合（`SweepingSlash` / *Sweeping Slash*）
- **机制**：2 费｜对所有敌人造成伤害，**触发所有敌人的标记**。
- **归类**：敌人反应群像（AOE 齐爆标记！）｜**构图**：以敌人惨状作为画面主角！画面中三只风格化的尖塔怪物——左侧一只圆滚滚的**盛碗虫**（背壳如碗、里面滚落的石头被震飞）、中间一只戴鸟嘴面具的黑袍**邪教徒**、右侧一只张牙舞爪的**甲虫/虱虫**——胸口原本亮着的三枚猩红十字标记同时被一道贯通整个画幅的巨型纯白猩红横斩拦腰斩爆，三只怪物集体被红白碎星炸得四仰八叉向后弹飞！
- **配色 / 背景**：`L2 猩红决斗` + 纯白猩红三连爆碎 ｜ `B2 放射`
- **推荐参考图**：`loneswordheadcleave.webp`（第 1 张） +（可选）盛碗虫/邪教徒游戏截图
```text
Match the art style, rendering, outline quality and the character design of the attached reference images exactly.
Slay the Spire style card illustration, clean 2D flat cel-shaded digital art. Bold simple shapes, 2-3 flat tones per surface with razor-sharp hard shadow edges, completely lineless interiors where flat color blocks meet directly without ink lines or hatching, only a minimal thin dark outer edge on the outermost silhouette, smooth flat fills with no texture. Explosive comedic enemy-reaction cartoon acting and a strong, readable silhouette.
Enemy-focused AOE impact scene (no hero shown): one colossal horizontal pure-white and vivid crimson rapier slash wave slices cleanly across the entire foreground from left to right, simultaneously detonating glowing vivid crimson X-mark sigils on three startled Spire monsters—a chubby crimson-red angular-shelled Bowlbug beetle (its bowl-shaped back tossing a heavy grey rock into the air in panic), a blue bird-masked robed Cultist throwing its arms wide, and a bristling spiky bug—blasting all three backward in a shower of razor-sharp red and white shards.
Effects are bold stylized flat shapes in pure white and vivid crimson, with crisp white shatter shards as the only secondary accent.
Background: wide flat dramatic radial burst bands in deep wine red, dark crimson, and near-black maroon.
The giant horizontal slash wave and three blasted monsters fill about two-thirds of the frame, focal point in the upper-center; keep the top-left corner and the bottom corners simple. 4:3 horizontal, full-bleed, no frame, no text.
```

---

### 10. 翻腕（`WristFlick` / *Wrist Flick*）
- **机制**：1 费｜造成伤害，**触发目标的标记**，给予**虚弱**。
- **归类**：局部特写（击剑术语 `Cavazione / Flick` 绕剑翻腕抖刺）｜**构图**：紧贴前臂、白蕾丝袖口、棕皮手套与银色花篮护手——真实击剑翻腕绕刺发力：**手肘与前臂保持稳固不动，仅靠拇指与食指扣在花篮护手内侧剑柄（Ricasso）灵巧捻转剑尾**，让柔韧细剑尖端绕出紧凑小巧的“8字/环形”绕剑轨迹并猛地向下/斜前抖尖甩击，一击震碎猩红标记并荡开幽紫虚弱波纹！
- **配色 / 背景**：`L4 幽紫诡锋` + 猩红碎晶与幽紫涟漪 ｜ `B3 漩涡`
- **推荐参考图**：`loneswordheadcleave.webp`（第 1 张） + 立绘
```text
Match the art style, rendering, outline quality and the character design of the attached reference images exactly.
Slay the Spire style card illustration, clean 2D flat cel-shaded digital art. Bold simple shapes, 2-3 flat tones per surface with razor-sharp hard shadow edges, completely lineless interiors where flat color blocks meet directly without ink lines or hatching, only a minimal thin dark outer edge on the outermost silhouette, smooth flat fills with no texture. Effortless sly precision and a strong, readable silhouette.
Tight wrist-and-rapier close-up executing a textbook fencing Cavazione disengage-and-flick (no head or torso): holding his charcoal-sleeved forearm and elbow rock-steady from the lower right, the Lone Sword Knight rolls his thumb and index finger tightly around the grip inside the ornate silver swept hilt (ruffled white lace cuff and brown leather gauntlet crisp, black tassel looping), whipping the flexible rapier tip in a tight compact figure-8 circular disengage ribbon of pure white and vivid crimson.
Right through the center of the S-curve, the rapier tip casually snaps a hovering vivid crimson X-mark sigil into sharp red-and-white fragments as a stylized pale violet weakening ripple expands outward.
Effects are bold stylized flat shapes in pure white and vivid crimson, with muted pale violet ripples as the only secondary accent.
Background: wide flat curving spiral bands in deep indigo purple, muted dusk violet, and dark plum.
The flicking gauntlet, tight S-shaped flourish and shattering mark fill about two-thirds of the frame, focal point in the upper-center; keep the top-left corner and the bottom corners simple. 4:3 horizontal, full-bleed, no frame, no text.
```

---

### 11. 甩腕抽击（`WristSnap` / *Wrist Snap*）
- **机制**：2 费｜抽牌，丢弃牌；每丢弃一张攻击牌，对目标造成伤害。
- **归类**：电影玩梗（《X 战警》牌皇飞牌 + 甩剑鞭抽！）｜**构图**：潇洒的赌徒式甩牌名场面——爵士侧身坏笑（宽黑眼罩遮住眼鼻、下颌微扬），左手戴着棕皮手套如牌皇般潇洒一甩，将三张燃着猩红锋芒的简洁卡牌如飞刀般呈扇形甩向前景；右手紧随其后抖腕挥剑，拉出一道纯白配猩红的凌厉鞭影抽击弧线！
- **配色 / 背景**：`L3 暗金荣耀` + 猩红飞牌与纯白鞭斩 ｜ `B1 斜条纹`
- **推荐参考图**：立绘 + `loneswordheadcleave.webp`
```text
Match the art style, rendering, outline quality and the character design of the attached reference images exactly.
Slay the Spire style card illustration, clean 2D flat cel-shaded digital art. Bold simple shapes, 2-3 flat tones per surface with razor-sharp hard shadow edges, completely lineless interiors where flat color blocks meet directly without ink lines or hatching, only a minimal thin dark outer edge on the outermost silhouette, smooth flat fills with no texture. Dashing theatrical cartoon acting and a strong, readable silhouette.
The Lone Sword Knight: wavy black hair in a low ponytail, a wide black cloth blindfold completely covering both his eyes and nose (no nose visible, only his playful tanned grin below) with trailing ribbons, dark charcoal doublet with white lace collar and cuffs, brown leather chest strap, crimson waist sash, black half-cloak with gold embroidered trim draped strictly over his left shoulder with the gold lion brooch on the front of his left shoulder and short gold chain across his chest (never on his back), brown flared gauntlets, silver swept-hilt rapier with black tassel. A thin crisp warm gold outline separates the character from the background.
Showy mid-body card-flick pose: snapping his left gauntleted hand forward like a gambler to fling three glowing vivid crimson-edged cards slicing ahead like throwing knives, he simultaneously whips his right wrist to crack the silver rapier in a sharp pure-white and vivid crimson whiplash arc right behind the flying cards.
Effects are bold stylized flat shapes in pure white and vivid crimson, with warm gold rims on the flung cards as the only secondary accent.
Background: three wide flat diagonal bands in warm dark bronze, muted amber-brown, and deep shadow.
The duelist, flying crimson cards and whiplash slash fill about two-thirds of the frame, focal point in the upper-center; keep the top-left corner and the bottom corners simple. 4:3 horizontal, full-bleed, no frame, no text.
```

---

## 二、白卡 · 技能（Common Skill，共 9 张）

### 12. 后撤步（`Backstep` / *Backstep*）
- **机制**：1 费｜获得格挡，进入**侧手**姿态。
- **归类**：局部特写（标准西洋击剑后撤步 `Rompre / Retreat` 马靴步法特写，致敬原版《灵动步法》！）｜**构图**：严格还原真实击剑后撤步法几何（绝不画成普通交叉跑步！）——超低贴地视角只拍黑色长裤与翻口马靴：**双脚严格保持击剑标准“丁字形/L 形 90° 垂直站位”（前右脚尖笔直指向右侧敌人，后左脚严格横向垂直 90°）**；双膝微屈保持低重心，**后脚率先轻抬向后撤出一步、前脚紧随顺滑向后拉收且双脚绝不交叉**，原地留下平涂钢蓝 L 形靴影残像与两道暖金滑步风痕！
- **配色 / 背景**：`L1 钢蓝冷锋` + 暖金风弧 ｜ `B1 斜条纹`
- **推荐参考图**：立绘 + `lonesworddefence.png`
```text
Match the art style, rendering, outline quality and the character design of the attached reference images exactly.
Slay the Spire style card illustration, clean 2D flat cel-shaded digital art. Bold simple shapes, 2-3 flat tones per surface with razor-sharp hard shadow edges, completely lineless interiors where flat color blocks meet directly without ink lines or hatching, only a minimal thin dark outer edge on the outermost silhouette, smooth flat fills with no texture. Agile graceful cartoon motion and a strong, readable silhouette.
Low-angle footwork close-up (legs and boots only, no head or torso): focusing on the Lone Sword Knight's black trousers, cuffed dark charcoal leather riding boots, and the swirling hem of his gold-trimmed black cloak sweeping across the top edge.
Textbook classical fencing Retreat (Rompre) footwork: knees softly bent in low balance, his cuffed boots maintain the authentic perpendicular L-shaped fencing stance—front right boot pointing strictly straight toward the right, rear left boot angled strictly 90 degrees perpendicular sideways—with the rear boot stepping swiftly backward first as the front boot glides smoothly back without ever crossing feet, leaving one crisp flat translucent slate-blue boot afterimage and two sleek curving warm gold swoosh trails.
Effects are bold stylized flat shapes in pale steel-blue afterimages, with warm gold motion arcs as the only secondary accent.
Background: three wide flat slanted diagonal bands in cool steel blue, slate teal, and deep midnight navy.
The gliding boots, afterimage and gold swoosh arcs fill about two-thirds of the frame, focal point in the upper-center; keep the top-left corner and the bottom corners simple. 4:3 horizontal, full-bleed, no frame, no text.
```

---

### 13. 借力（`BorrowForce` / *Borrow Force*）
- **机制**：0 费｜给予**虚弱**，随后对目标以外的所有敌人造成等同于目标意图攻击总伤害的伤害。
- **归类**：敌人反应喜剧（STS2 盛碗虫名场面！）｜**构图**：纯喜剧怪物互动！左侧一只鼓足力气的**盛碗虫**（圆胖深色甲壳虫、凹碗形背壳上顶着一块沉重巨石）正猛力把石头朝前砸出；画底仅伸出孤剑爵士一柄银细剑的剑脊与一角金边黑披风，四两拨千斤地顺势斜贴一拨（擦出一簇金橙火星），整块巨石连同猩红冲击波被优雅拐了一个大弯，结结实实砸在右侧另一只毫无防备、眼珠瞪圆吓呆的**盛碗虫**脑门上！
- **配色 / 背景**：`L4 幽紫诡锋` + 猩红折返轨迹与金火星 ｜ `B3 漩涡`
- **推荐参考图**：`lonesworddefence.png`（第 1 张） +（可选）盛碗虫游戏截图
```text
Match the art style, rendering, outline quality and the character design of the attached reference images exactly.
Slay the Spire style card illustration, clean 2D flat cel-shaded digital art. Bold simple shapes, 2-3 flat tones per surface with razor-sharp hard shadow edges, completely lineless interiors where flat color blocks meet directly without ink lines or hatching, only a minimal thin dark outer edge on the outermost silhouette, smooth flat fills with no texture. Hilarious slapstick enemy-reaction cartoon acting and a strong, readable silhouette.
Enemy-focused deflection comedy (only the Knight's silver rapier blade and a corner of his gold-trimmed black cloak enter from the bottom): on the left, a chubby crimson-red angular-shelled Bowlbug beetle (with stubby dark legs and a bowl-shaped back) hurls a heavy jagged grey boulder forward in a red attack streak; the angled silver rapier effortlessly slides beneath the flying boulder—kicking up bright golden sparks—and redirects it along a sweeping curved vivid crimson trajectory straight into the head of a second stunned, wide-eyed red Bowlbug on the right as the first bug stumbles off balance.
Effects are bold stylized flat shapes in a sweeping vivid crimson redirect arc, with bright golden sparks as the only secondary accent.
Background: wide flat curving spiral ribbons in deep indigo purple, muted dusk violet, and dark shadow.
The two Bowlbugs, curved boulder trail and deflecting rapier fill about two-thirds of the frame, focal point in the upper-center; keep the top-left corner and the bottom corners simple. 4:3 horizontal, full-bleed, no frame, no text.
```

---

### 14. 打击气焰（`DampenSpirit` / *Dampen Spirit*）
- **机制**：2 费｜使一名敌人永久失去力量。
- **归类**：电影名梗《功夫》火云邪神“二指夹巨刃” + 怪物瞬间泄气！｜**构图**：绝杀级电影梗特写！左侧一只嚣张鼓起大块头、原本浑身燃着狂暴红焰的粗犷尖塔蛮兵/带刺怪物（或举刀重甲怪）正狰狞全力劈下一把巨大锯齿大刀，结果画面右侧孤剑爵士仅凭**深棕宽口皮手套配白蕾丝袖口的食指与中指（经典《功夫》二指夹刃手势！）**极其轻描淡写地稳稳夹死刀刃！巨刃瞬间震出裂纹，原本熊熊燃烧的嚣张猩红力量火焰当场“噗呲”熄灭成一缕蔫巴巴的淡紫青烟，怪物瞪大双眼、冷汗直冒、彻底泄气傻眼！
- **配色 / 背景**：`L4 幽紫诡锋` + 熄灭的暗红残焰与冷银冲击环 ｜ `B4 单一大形`
- **推荐参考图**：`lonesworddefence.png`（第 1 张） + 立绘
```text
Match the art style, rendering, outline quality and the character design of the attached reference images exactly.
Slay the Spire style card illustration, clean 2D flat cel-shaded digital art. Bold simple shapes, 2-3 flat tones per surface with razor-sharp hard shadow edges, completely lineless interiors where flat color blocks meet directly without ink lines or hatching, only a minimal thin dark outer edge on the outermost silhouette, smooth flat fills with no texture. Hilarious deadpan martial-arts movie parody cartoon acting and a strong, readable silhouette.
Classic kung-fu two-finger blade-catch gag (only the Knight's gloved hand enters from the right): on the left, a hulking, muscle-bound dark-shelled Spire brute monster swings a massive jagged cleaver downward with all its might, only for the Lone Sword Knight's dark brown leather gauntlet glove (with white lace cuff) to casually pinch the giant blade dead-stop between just two fingers! Cracks spiderweb from the pinched spot as the monster's fierce red power aura instantly deflates and snuffs out into a pathetic tiny curl of pale violet smoke, leaving the brute wide-eyed, sweating, and utterly stunned.
Effects are bold stylized flat shapes in a crisp white impact ring and dying crimson embers, with pale violet puff smoke as the only secondary accent.
Background: one huge flat dark plum spotlight circle set against deep shadowed indigo.
The two-finger catch, giant cleaver and stunned deflated monster fill about two-thirds of the frame, focal point in the upper-center; keep the top-left corner and the bottom corners simple. 4:3 horizontal, full-bleed, no frame, no text.
```

---

### 15. 花招（`FlourishTricks` / *Flourish Tricks*）
- **机制**：1 费｜你手牌中每有一张带有词条的牌，获得格挡。
- **归类**：贵族炫技玩花活（《夺宝奇兵/佐罗》转剑成盾）｜**构图**：爵士嘴角扬起超得意的坏笑（宽黑眼罩完全遮住眼鼻），右臂漫不经心抬起、单指勾着花篮护手把银细剑在身前飞速旋转成一个耀眼的纯白配耀金圆盘“风扇剑盾”，三张简洁的发亮决斗卡牌沿着金色光环欢快绕飞护体。
- **配色 / 背景**：`L3 暗金荣耀` + 耀金纯白剑轮 ｜ `B4 单一大形`
- **推荐参考图**：立绘 + `lonesworddefence.png`
```text
Match the art style, rendering, outline quality and the character design of the attached reference images exactly.
Slay the Spire style card illustration, clean 2D flat cel-shaded digital art. Bold simple shapes, 2-3 flat tones per surface with razor-sharp hard shadow edges, completely lineless interiors where flat color blocks meet directly without ink lines or hatching, only a minimal thin dark outer edge on the outermost silhouette, smooth flat fills with no texture. Playful showy cartoon acting and a strong, readable silhouette.
The Lone Sword Knight: wavy black hair in a low ponytail, a wide black cloth blindfold completely covering both his eyes and nose (no nose visible, only his cocky playful tanned grin below) with fluttering ribbons, dark charcoal doublet with white lace collar and cuffs, brown leather chest strap, crimson waist sash, black half-cloak with gold embroidered trim draped strictly over his left shoulder with the gold lion brooch on the front of his left shoulder and short gold chain across his chest (never on his back), brown flared gauntlets, silver swept-hilt rapier with black tassel. A thin crisp warm gold outline separates the character from the background.
Flamboyant chest-up trick pose: casually twirling his silver swept-hilt rapier on one gloved finger right in front of his chest, the fast-spinning blade blurs into a dazzling pure-white and golden circular shield disc while three simple glowing cards orbit playfully around the golden ring.
Effects are bold stylized flat shapes in bright gold and pure white spinning arcs, with vivid crimson flecks as the only secondary accent.
Background: one huge smooth flat warm amber-gold halo disc set against deep bronze-brown shadow.
The grinning duelist, spinning blade disc and orbiting cards fill about two-thirds of the frame, focal point in the upper-center; keep the top-left corner and the bottom corners simple. 4:3 horizontal, full-bleed, no frame, no text.
```

---

### 16. 高位架势（`HighGuard` / *High Guard*）
- **机制**：1 费｜抽牌；你的下一张牌将被额外打出一次，且无视**谨慎**。
- **归类**：欧剑史实架势三部曲（1/3 · 意大利细剑 `Prima / Guardia Alta` 第一式高位防反架势！）｜**构图**：严格还原古典意大利细剑高位第一式几何（绝不画成扛棒球棍或竖举光剑！）——爵士侧身昂首、**右持剑手高举至右太阳穴/额前上方并完全内旋俯掌（手背朝上外侧、拇指朝下、高抬手肘护住头部高线）**，银色细剑剑身自高举的花篮护手**斜向前下方锋利指压中线**（随时可劈可刺！）；高斜前指的剑身上下叠映出**两道纯白耀金双生剑影**，直观暗示“下张牌打两次”！
- **配色 / 背景**：`L3 暗金荣耀` + 双重耀金剑影 ｜ `B2 放射`
- **推荐参考图**：立绘 + `loneswordheadcleave.webp`
```text
Match the art style, rendering, outline quality and the character design of the attached reference images exactly.
Slay the Spire style card illustration, clean 2D flat cel-shaded digital art. Bold simple shapes, 2-3 flat tones per surface with razor-sharp hard shadow edges, completely lineless interiors where flat color blocks meet directly without ink lines or hatching, only a minimal thin dark outer edge on the outermost silhouette, smooth flat fills with no texture. Noble high-tension cartoon acting and a strong, readable silhouette.
The Lone Sword Knight: wavy black hair in a low ponytail, a wide black cloth blindfold completely covering both his eyes and nose (no nose visible, only his poised serious tanned jaw below) with trailing ribbons, dark charcoal doublet with white lace collar and cuffs, brown leather chest strap, crimson waist sash, black half-cloak with gold embroidered trim draped strictly over his left shoulder with the gold lion brooch on the front of his left shoulder and short gold chain across his chest (never on his back), brown flared gauntlets, silver swept-hilt rapier with black tassel. A thin crisp warm gold outline separates the character from the background.
Heroic low-angle chest-up stance executing the textbook Italian rapier High Guard (Prima / Guardia Alta): standing profiled with his left-side gold-trimmed cloak hanging regally, he raises his right gauntleted sword hand high above his right temple in full pronation (palm turned outward, elbow raised high to shield his head), angling the slender silver rapier blade sharply forward and slightly downward across the high centerline—projecting twin crisp overlapping pure-white and blazing gold double-blade afterimages along the poised blade.
Effects are bold stylized flat shapes in pure white and blazing gold twin blade echoes, with vivid crimson glint at the hilt as the only secondary accent.
Background: wide flat heroic radial burst rays in warm antique gold, dark bronze, and deep umber shadow.
The poised duelist and high twin-gleam blade fill about two-thirds of the frame, focal point in the upper-center; keep the top-left corner and the bottom corners simple. 4:3 horizontal, full-bleed, no frame, no text.
```

---

### 17. 铁门势（`IronGateGuard` / *Iron Gate Guard*）
- **机制**：1 费｜获得格挡，进入**正手**姿态，抽牌。
- **归类**：欧剑史实架势三部曲（2/3 · 意大利细剑 `Porta di Ferro` 铁门势！）｜**构图**：严格还原 Fiore / Marozzo / Capo Ferro 史实铁门势（**低手高尖**！）——爵士重心稳沉、双膝微屈侧身站稳（右脚在前、左脚垂直），**右持剑手沉稳放低紧靠右膝外侧/大腿前侧（手腕半仰掌、沉稳如铁门门闩）**，而修长银细剑则自低垂的护手**大角度斜向上方直指对手咽喉中线**，空着的左手微抬守于胸前准备格挡；剑身前方竖起一道厚重几何钢银铁门光障，高指剑尖凝着一颗随时正手突刺的猩红寒星！
- **配色 / 背景**：`L1 钢蓝冷锋` + 钢银铁门障与猩红剑尖星 ｜ `B4 单一大形`
- **推荐参考图**：立绘 + `lonesworddefence.png`
```text
Match the art style, rendering, outline quality and the character design of the attached reference images exactly.
Slay the Spire style card illustration, clean 2D flat cel-shaded digital art. Bold simple shapes, 2-3 flat tones per surface with razor-sharp hard shadow edges, completely lineless interiors where flat color blocks meet directly without ink lines or hatching, only a minimal thin dark outer edge on the outermost silhouette, smooth flat fills with no texture. Steady immovable cartoon acting and a strong, readable silhouette.
The Lone Sword Knight: wavy black hair in a low ponytail, a wide black cloth blindfold completely covering both his eyes and nose (no nose visible, only his calm determined tanned jaw below) with steady ribbons, dark charcoal doublet with white lace collar and cuffs, brown leather chest strap, crimson waist sash, black half-cloak with gold embroidered trim draped strictly over his left shoulder with the gold lion brooch on the front of his left shoulder and short gold chain across his chest (never on his back), brown flared gauntlets, silver swept-hilt rapier with black tassel.
Grounded three-quarter textbook Italian rapier Iron Gate Guard (Porta di Ferro): knees bent low in a solid side-profile en garde with his left empty gloved hand poised defensively near his upper chest, he drops his right gauntleted sword hand LOW beside his front right knee in steady half-supination while angling the silver rapier blade diagonally UPWARD and FORWARD with the tip aimed dead-center at throat level—projecting a bold angular flat steel-silver gate barrier along the angled blade as one crisp vivid crimson star glints at the threatening tip.
Effects are bold stylized flat shapes in cool steel-silver barrier planes, with vivid crimson tip glint as the only secondary accent.
Background: one huge flat slate-blue geometric arch halo set against deep midnight navy.
The grounded duelist and iron-gate blade guard fill about two-thirds of the frame, focal point in the upper-center; keep the top-left corner and the bottom corners simple. 4:3 horizontal, full-bleed, no frame, no text.
```

---

### 18. 察觉（`KeenSense` / *Keen Sense*）
- **机制**：0 费｜给予所有意图为攻击的敌人**标记**。
- **归类**：局部特写（盲眼侧脸与耳畔声波，电影级静谧压迫）｜**构图**：极近大头像侧脸特写（完全不画武器和躯干）！聚焦孤剑爵士微偏的头部——宽黑布眼罩严密蒙住双眼与整个鼻子（绝不露鼻），下方仅露出带着敏锐淡笑的暖棕嘴角与下颌线，耳后两条黑飘带被微风吹起；棕皮手套的两根指尖轻点耳畔，两道极简锐利的冰白声波弧环自耳侧荡开，精准锁定前景两枚发亮的猩红十字标记。
- **配色 / 背景**：`L5 寒霜暗银` + 冰白声波与双红标 ｜ `B4 单一大形`
- **推荐参考图**：立绘 + `loneswordheadcleave.webp`
```text
Match the art style, rendering, outline quality and the character design of the attached reference images exactly.
Slay the Spire style card illustration, clean 2D flat cel-shaded digital art. Bold simple shapes, 2-3 flat tones per surface with razor-sharp hard shadow edges, completely lineless interiors where flat color blocks meet directly without ink lines or hatching, only a minimal thin dark outer edge on the outermost silhouette, smooth flat fills with no texture. Quiet hyper-focused cinematic close-up and a strong, readable silhouette.
Extreme head-and-hand profile close-up (no sword or torso): focusing tightly on the Lone Sword Knight's tilted head—wavy black hair in a low ponytail, a wide black cloth blindfold completely covering both his eyes and his nose (no nose visible, only his tanned sharp mouth and jaw showing in a quiet knowing smirk below), two black ribbons drifting from the knot, and just the white lace collar edge below.
Resting two dark brown gloved fingertips lightly near his ear to listen, crisp concentric icy-white soundwave arcs ripple outward across the frame and lock onto two sharp hovering vivid crimson X-mark sigils gleaming in the foreground.
Effects are bold stylized flat shapes in icy-white pulse arcs and vivid crimson X-marks, with pure white highlights as the only secondary accent.
Background: one huge smooth flat dark slate-silver concentric ring set against deep charcoal black.
The extreme close-up blindfolded profile and locked crimson marks fill about two-thirds of the frame, focal point in the upper-center; keep the top-left corner and the bottom corners simple. 4:3 horizontal, full-bleed, no frame, no text.
```

---

### 19. 长尾势（`LongTailGuard` / *Long Tail Guard*）
- **机制**：1 费｜给予所有敌人**虚弱**，进入**侧手**姿态。
- **归类**：欧剑史实架势三部曲（3/3 · 意大利细剑 `Coda Lunga` 长尾势！）｜**构图**：严格还原 Marozzo / Manciolino 史实长尾势（**左肩前探诱敌 + 右剑低拖后胯如蝎尾**！）——爵士大侧身站位，**左脚微前、左肩与左棕皮手套从容前伸故意卖开中门诱敌**（左肩黑金半披风自然斜垂、金狮扣藏于前胸绝不上背！），而**右持剑臂则大幅向后压低收于右胯/右大腿外后侧，银色细剑顺势向斜后下方笔直拖出如蓄势待发的长尾**，淡紫与冷银陷阱雾带在前方无形蔓延！
- **配色 / 背景**：`L4 幽紫诡锋` + 幽紫流光与冷银锋芒 ｜ `B1 斜条纹`
- **推荐参考图**：立绘 + `lonesworddefence.png`
```text
Match the art style, rendering, outline quality and the character design of the attached reference images exactly.
Slay the Spire style card illustration, clean 2D flat cel-shaded digital art. Bold simple shapes, 2-3 flat tones per surface with razor-sharp hard shadow edges, completely lineless interiors where flat color blocks meet directly without ink lines or hatching, only a minimal thin dark outer edge on the outermost silhouette, smooth flat fills with no texture. Poised calculating cartoon acting and a strong, readable silhouette.
The Lone Sword Knight: wavy black hair in a low ponytail, a wide black cloth blindfold completely covering both his eyes and nose (no nose visible, only his calm unreadable tanned smirk below) with drifting ribbons, dark charcoal doublet with white lace collar and cuffs, crimson waist sash, black half-cloak with gold embroidered trim draped strictly over his left shoulder with the gold lion brooch hidden on his front chest (no lion brooch on his back), brown flared gauntlets, black trousers, silver swept-hilt rapier with black tassel. A thin crisp warm gold outline separates the character from the background.
Deep side-profile textbook Italian rapier Long Tail Guard (Coda Lunga Distesa): standing narrow with his left shoulder and left gloved hand extended calmly forward to bait the enemy into an exposed centerline, he withdraws his right sword arm low and far back beside his outer right hip/thigh so the silver rapier points straight back and downward behind his rear leg like a coiled scorpion tail, sending sleek muted violet and pale silver intimidating mist ribbons sweeping across the foreground.
Effects are bold stylized flat shapes in muted dusk violet mist ribbons, with pale silver glints as the only secondary accent.
Background: three wide flat slanted bands in deep indigo violet, dark plum, and shadowed charcoal.
The side-turned duelist and trailing rapier silhouette fill about two-thirds of the frame, focal point in the upper-center; keep the top-left corner and the bottom corners simple. 4:3 horizontal, full-bleed, no frame, no text.
```

---

### 20. 羞辱（`Taunt` / *Taunt*）
- **机制**：1 费｜给予**标记**；如果目标意图不是攻击，将一张「时机」加入你的手牌。
- **归类**：电影玩梗（《佐罗》剑尖留印挑衅！） + 怪物气急败坏反应｜**构图**：喜剧张力满分的《佐罗》式侮辱戏码！画面主角是一只原本悠闲缩壳的**盛碗虫**（或趾高气扬的鸟面**邪教徒**）——孤剑爵士的银色细剑尖从画角轻佻伸来，刚刚在它圆鼓鼓的脑门/碗壳正中潇洒划出一枚冒着红光的鲜红 **“X” 标记**，顺手把盛碗虫背碗里的石头（或邪教徒头顶一撮羽毛）轻蔑挑飞；怪物当场气得面红耳赤、青筋暴起、挥爪跳脚怒吼（彻底被激怒露出破绽！），画角只带出爵士被宽黑眼罩遮住眼鼻的欠揍歪笑下巴！
- **配色 / 背景**：`L2 猩红决斗` + 耀金挑衅微光与鲜红 X 印 ｜ `B4 单一大形`
- **推荐参考图**：`loneswordheadcleave.webp` + 立绘 +（可选）盛碗虫游戏截图
```text
Match the art style, rendering, outline quality and the character design of the attached reference images exactly.
Slay the Spire style card illustration, clean 2D flat cel-shaded digital art. Bold simple shapes, 2-3 flat tones per surface with razor-sharp hard shadow edges, completely lineless interiors where flat color blocks meet directly without ink lines or hatching, only a minimal thin dark outer edge on the outermost silhouette, smooth flat fills with no texture. Hilarious cheeky Zorro-style comedic cartoon acting and a strong, readable silhouette.
Enemy-reaction taunting scene: occupying the center-left, a chubby crimson-red angular-shelled Bowlbug beetle (with stubby dark legs and a bowl-shaped back) jumps up furiously—flushed bright red, puffing angry steam, waving its stubby legs in outrage—because the gleaming silver rapier tip entering from the right has just cheekily carved a glowing vivid crimson X-mark sigil right onto its shell while casually flicking a grey rock out of its back bowl with a playful golden sparkle; in the lower-right corner, only the Lone Sword Knight's cockily smirking tanned jaw beneath his wide black blindfold (nose completely covered) peeks in.
Effects are bold stylized flat shapes in a glowing vivid crimson X-mark and playful gold flick sparks, with crisp white anger puffs as the only secondary accent.
Background: one huge smooth flat crimson spotlight disc set against deep dark burgundy shadow.
The outraged Bowlbug, glowing crimson mark and taunting rapier tip fill about two-thirds of the frame, focal point in the upper-center; keep the top-left corner and the bottom corners simple. 4:3 horizontal, full-bleed, no frame, no text.
```
