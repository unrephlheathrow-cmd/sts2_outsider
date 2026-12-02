# Coastal Sorcerer（海岸术士）卡面美术标准 V3（项目锚定版）

> **定位**：海岸术士全部卡图（`500×380` 普通卡 / `500×702` 先古卡）、遗物与事件插画的强制美术标准。
> **V3 变更原因**：经实际比对，团队最认可的是已入库的 **浏览（`Browse`）** 与 **溢流（`Overflow`）** 两张卡图。V3 以这两张为**风格锚点**重订，取代 V2 中「角色被场景光染色、手绘粗糙笔触」等方向。
> 历史版本：[V1 存档](./art_refs/卡牌与美术设计标准_Prompt规范_V1存档.md) ｜ [V2 存档](./art_refs/卡牌与美术设计标准_Prompt规范_V2存档.md)

**风格锚点图（每次生成必须上传）**：
- `art_refs/style_refs/anchor_browse.jpg`（浏览：冷色、半身表演、斜条纹背景）
- `art_refs/style_refs/anchor_overflow.jpg`（溢流：暖色、全身动势、放射背景 + 前景特效包裹）

---

## 一、锚点图拆解：我们要的是什么

| 维度 | 浏览 / 溢流 的共同做法 | 写进 Prompt 的要点 |
|---|---|---|
| **渲染方式** | 干净的 2D 平涂赛璐珞；每个面 2~3 阶硬边色块；无纹理、无笔刷感、无渐变喷枪 | `clean flat cel-shaded`, `2-3 flat tones`, `hard shadow edges` |
| **线条** | 主体外圈一条**细而干净的深色外轮廓**；内部几乎不勾线（围巾褶皱、绷带都用色块分隔） | `thin dark outer outline, almost no interior lines` |
| **角色是主角** | 术士占画面约 **50%~65%**，帽子、发光眼、围巾、绷带手清晰可辨；用**表演/姿态**讲卡牌功能（手指划走卡牌、张臂召浪） | 写清楚一个有表情的动作 |
| **角色固有色固定** | 深海军蓝帽子与斗篷 + 浅灰锯齿滚边、浅灰层叠围巾、蓝灰皮肤、灰色绷带、木杖 + 黄铜钩——**每张卡都一样**，这是角色辨识度 | 固定角色描述块，原样复制 |
| **脸** | 帽檐下纯黑空洞 + 两只发光青色眼，没有任何五官 | `face is a dark void with two glowing cyan eyes` |
| **背景** | **简单的平面图形**：同一色相 2~3 个明度的宽斜条纹（浏览）或放射光芒 + 同心环（溢流）；不画场景、不画景物 | 从背景菜单中选一种 |
| **配色** | 背景 1 个色相（与海军蓝角色形成对比）+ 特效固定用**亮青色**（角色招牌色）+ 最多 1 个辅助色（浏览的洋红卡牌光、溢流的橙色火花） | 只点名背景色相 + 辅助色 |
| **特效** | 大而简洁的平涂造型（青色光环、带奶油色浪尖的螺旋浪）；发光只用于少数关键物体（眼睛、手中卡牌） | `bold stylized flat shapes` |
| **纵深** | 特效与角色**前后交叠**（溢流的浪从角色身前缠绕而过；浏览的手指穿过光环） | 写明特效在角色前方/包裹角色 |
| **细节量** | 少量几何碎片作点缀，整体仍是 3~5 个大形状 | `few small chunky shards` |

### 与 V2 的主要区别

- **角色不再被场景光染色**，始终保持固定固有色（海军蓝/浅灰/蓝灰），场景色只出现在背景与特效里。
- **不追求手绘粗糙感**，改为干净的平涂；但仍保持「大形状、少细节、限色」。
- **参考图改为项目自己的锚点图**，原版观者图（`sts1_watcher_*`）仅在需要参考构图/梗时选用，不再默认上传。

---

## 二、固定角色描述块（含角色的卡原样复制，不要改词）

```text
The Coastal Sorcerer: an oversized floppy deep navy wide-brimmed pointed wizard hat with a bent tip and jagged brim, the face is a dark void with two glowing cyan eyes, a thick layered light grey scarf wrapped over the lower face, a deep navy cloak with pale grey jagged trim, pale blue-grey hands with grey bandaged forearms, a crooked wooden staff topped with a brass question-mark-shaped hook.
```

- 手部特写卡只用后半句：`pale blue-grey hands with grey bandaged forearms` + 法杖描述。
- **角色禁止换色**：不论背景是什么色，帽子与斗篷都是深海军蓝。暖色背景下可加一圈细细的暖黄外描边（同溢流）把角色从背景中剥离。

---

## 三、配色菜单（背景色相 × 辅助色）

角色本身是冷色海军蓝，背景色相用来**定卡牌情绪并与角色拉开对比**。特效的主色永远是**亮青色**。

| 编号 | 背景色相（2~3 个明度） | 辅助色（≤ 1） | 倾向用途 | 锚点 |
|---|---|---|---|---|
| **C1 深海** | 暗青 + 深海军蓝 | 洋红 / 紫 | 技能、抽牌、过牌、冷静类 | 浏览 |
| **C2 赤潮** | 橙 + 朱红 + 深酒红 | 暖橙火花 | 攻击、爆发、群伤 | 溢流 |
| **C3 星紫** | 紫 + 深靛紫 | 金色 | 能力、附魔、法强 | — |
| **C4 海风** | 墨绿青 + 近黑青 | 苍白薄荷绿 | 诅咒、海风、消耗诅咒 | — |
| **C5 熔金** | 金橙 + 棕红 | 洋红 | 金卡爆发、伤害翻倍、能量 | — |

---

## 四、背景菜单（只选一种）

| 编号 | 背景图形 | 适用 |
|---|---|---|
| **B1 斜条纹** | 3~4 条宽大的平涂斜向色带（同一色相不同明度） | 技能、沉稳/思考类表演 |
| **B2 放射爆发** | 从角色身后放射的宽光芒 + 1~2 圈同心环 | 攻击、爆发、召唤 |
| **B3 漩涡** | 几条宽大的平涂螺旋色带围绕中心 | 能力、变化、诅咒、循环类 |
| **B4 单一大形** | 一个巨大的简洁形状（满月、巨浪剪影、巨大光环） | 需要特定意象时 |

背景中**不画具体场景**（海滩、房间、天空云朵等）；场景元素需要时，作为主体特效的一部分画在前景。

---

## 五、V3 Prompt 模板（约 120~160 词）

```text
Match the art style, rendering, outline quality and the character design of the attached reference images exactly.
Slay the Spire style card illustration, clean 2D flat cel-shaded digital art. Bold simple shapes, 2-3 flat tones per surface with hard shadow edges, a thin dark outer outline and almost no interior lines, smooth flat fills with no texture. Expressive cartoon acting and a strong, readable silhouette.
[角色块：含角色时粘贴第二节固定描述]
[动作：1~2 句，一个有表演感的动作，写清特效与角色的前后关系]
Effects are bold stylized flat shapes in bright cyan, with <辅助色> as the only secondary accent.
Background: <背景菜单描述> in shades of <背景色相>.
The character fills about half to two-thirds of the frame, focal point in the upper-center; keep the top-left corner and the bottom corners simple. 4:3 horizontal, full-bleed, no frame, no text.
```

**写作规则**
1. 风格段与角色块原样复制；不要加 `vector`、`neon`、`glossy`、`painterly`、`brush texture`、`realistic` 等词。
2. 动作 ≤ 2 句，只讲一个动作或一个视觉梗；用角色表演表达机制（参考浏览的「手指划走垃圾卡」）。
3. 颜色只点名：背景色相 + 1 个辅助色（青色已默认）。
4. 负面词只留 `no frame, no text`，其余用正面描述代替。
5. 无角色卡（纯物件/造物）删去角色块，并把构图句改为 `The main object fills about two-thirds of the frame`；为保持系列感，尽量让术士的**手或法杖**出镜。

### 示范：浏览（复现锚点，用于校验模板）
```text
Match the art style, rendering, outline quality and the character design of the attached reference images exactly.
Slay the Spire style card illustration, clean 2D flat cel-shaded digital art. Bold simple shapes, 2-3 flat tones per surface with hard shadow edges, a thin dark outer outline and almost no interior lines, smooth flat fills with no texture. Expressive cartoon acting and a strong, readable silhouette.
The Coastal Sorcerer: an oversized floppy deep navy wide-brimmed pointed wizard hat with a bent tip and jagged brim, the face is a dark void with two glowing cyan eyes, a thick layered light grey scarf wrapped over the lower face, a deep navy cloak with pale grey jagged trim, pale blue-grey hands with grey bandaged forearms, a crooked wooden staff topped with a brass question-mark-shaped hook.
Chest-up close-up: holding two glowing cards in one hand, the sorcerer casually flicks a finger through a cyan ring, swiping dull grey cards away like closing pop-up windows.
Effects are bold stylized flat shapes in bright cyan, with magenta as the only secondary accent.
Background: three wide flat diagonal bands in shades of dark teal and deep navy.
The character fills about half to two-thirds of the frame, focal point in the upper-center; keep the top-left corner and the bottom corners simple. 4:3 horizontal, full-bleed, no frame, no text.
```

### 示范：溢流（复现锚点）
```text
Match the art style, rendering, outline quality and the character design of the attached reference images exactly.
Slay the Spire style card illustration, clean 2D flat cel-shaded digital art. Bold simple shapes, 2-3 flat tones per surface with hard shadow edges, a thin dark outer outline and almost no interior lines, smooth flat fills with no texture. Expressive cartoon acting and a strong, readable silhouette.
The Coastal Sorcerer: an oversized floppy deep navy wide-brimmed pointed wizard hat with a bent tip and jagged brim, the face is a dark void with two glowing cyan eyes, a thick layered light grey scarf wrapped over the lower face, a deep navy cloak with pale grey jagged trim, pale blue-grey hands with grey bandaged forearms, a crooked wooden staff topped with a brass question-mark-shaped hook. A thin warm yellow outline separates the character from the background.
The sorcerer throws both arms wide, staff raised high, as three huge cyan waves with cream foam crests swirl around and in front of their body.
Effects are bold stylized flat shapes in bright cyan, with warm orange sparks as the only secondary accent.
Background: a radial burst of wide rays with concentric rings in shades of orange, vermilion and deep wine red.
The character fills about half to two-thirds of the frame, focal point in the upper-center; keep the top-left corner and the bottom corners simple. 4:3 horizontal, full-bleed, no frame, no text.
```

---

## 六、工作流

1. **上传参考图**：`anchor_browse.jpg` + `anchor_overflow.jpg`（暖色卡把溢流放第一张，冷色卡把浏览放第一张）。如需原版构图参考，可额外附 1 张 `sts1_watcher_*`。
2. **一次生成 2~4 张**挑选；不满意时只改一项（动作 / 背景 / 配色）。
3. **扩充锚点**：新出现的满意作品加入 `art_refs/style_refs/`（命名 `anchor_<卡名>.jpg`），保持参考图 2~3 张、优先选与当前卡配色相近者。
4. **入库**：原图存 `art_refs/raw_cards/`，缩放裁切为 `500×380`（先古 `500×702`）存入 `ShoreMagician/ShoreMagician/images/cards/`。

---

## 七、验收清单

- [ ] 渲染与锚点图一致：干净平涂、2~3 阶硬边、细深色外轮廓、内部几乎无线
- [ ] 角色固有色正确：海军蓝帽/斗篷 + 浅灰滚边、浅灰围巾、蓝灰手、灰绷带、木杖黄铜钩；脸是黑洞 + 青眼
- [ ] 背景是简单平面图形（斜条纹 / 放射 / 漩涡 / 单一大形），不是具体场景
- [ ] 颜色：背景 1 个色相 + 青色特效 + 最多 1 个辅助色
- [ ] 角色有明确表演动作，特效与角色有前后交叠
- [ ] 缩到 `140px` 宽仍能看懂；左上角与底部两角无关键内容
- [ ] 无卡框、无文字、无水印

---

## 八、沿用的既有规则

- **单一动作**：一张卡只表现一个动作，双重机制用一个动作的结果融合。
- **玩梗传统**：浏览 = 划掉弹窗、开源节流 = 拧水阀、汲水 = Draw Water 画水、飞！弹！= 纸飞机轰炸等（见 [V1 存档](./art_refs/卡牌与美术设计标准_Prompt规范_V1存档.md) 3.3 节）。
- **Mod 专属符号**：附魔 = 绕物体旋转的青色几何光环/符文；变化 = 卡牌沿折线裂开、露出新颜色；海风 = 苍白薄荷绿弯月风刃。
- **画幅与安全区**：普通卡 `500×380`（生成 4:3），先古卡 `500×702`；焦点放在水平 `15%~85%`、垂直 `12%~78%`。
