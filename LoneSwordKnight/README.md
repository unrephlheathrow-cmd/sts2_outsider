# 孤剑爵士（Lone Sword Knight）

《杀戮尖塔 2》（STS2 v0.113.1 + BaseLib 3.4.8）自定义角色 Mod 开发工程。

## 目录结构

```text
LoneSwordKnight/
├─ LoneSwordKnight/          # Godot 资源目录（打包进 LoneSwordKnight.pck）
│  ├─ images/                # 卡图、角色、遗物、能力、药水贴图与 .import
│  ├─ localization/          # 中英文（zhs / eng）本地化 JSON
│  ├─ scenes/                # 角色、选人背景、能量球、头像场景
│  └─ mod_image.png
├─ LoneSwordKnightCode/      # C# 源码
│  └─ Tests/                 # 自动化无头测试（仅 ExportDebug 编译，Release 自动排除）
├─ build/
│  ├─ mod.build.props        # MSBuild 与 BaseLib / 游戏路径配置
│  ├─ pack_mod.gd            # PCK 打包脚本
│  ├─ test.ps1               # 启动 STS2 无头模式运行全部测试
│  └─ export_playtest.ps1    # 一键构建 Release、校验并导出测试玩家 zip
├─ docs/                     # 开发与交接文档、角色设计文档、V4.1 卡面 Prompt 与卡牌名称汇总
├─ dist/                     # 导出产物目录（已 .gitignore）
├─ LoneSwordKnight.csproj
├─ LoneSwordKnight.json
├─ project.godot
└─ local.props               # 本机 STS2 与 Godot 路径（已 .gitignore）
```

## 文档入口

- [开发与交接文档.md](./docs/开发与交接文档.md)（工程铁律、源码速查、88 卡 / 10 遗物 / 3 药水映射、V4.1 Prompt 索引与命令）
- [孤剑爵士_角色与架构设计文档.md](./docs/孤剑爵士_角色与架构设计文档.md)（角色视觉锚点、核心机制定稿与 M1~M5 路线图）
- [孤剑爵士_卡牌名称汇总.md](./docs/孤剑爵士_卡牌名称汇总.md)（全 88 张卡中英文名校对表）

## 常用命令

```powershell
# 运行无头自动化测试（使用 ExportDebug 构建）
powershell -ExecutionPolicy Bypass -File build/test.ps1

# 一键导出测试玩家压缩包（自动排除 Tests/、打包 Release DLL + PCK + 安装说明）
powershell -ExecutionPolicy Bypass -File build/export_playtest.ps1

# 先跑测试再导出
powershell -ExecutionPolicy Bypass -File build/export_playtest.ps1 -RunTests
```

导出结果位于 `dist/LoneSwordKnight_v<version>_playtest.zip`（同时保留同名解压目录 `dist/LoneSwordKnight_v<version>_playtest/`），玩家只需将里面的 `LoneSwordKnight` 文件夹放进游戏目录 `mods/` 即可。

## 当前进度

- **内容**：88 张卡牌、25 个有效能力（另保留 1 个遗留兼容类 `HighStancePower`）、10 件遗物（初始 `LionCrest` → 先古 `HereditaryInsignia`）、3 瓶药水，`eng` / `zhs` 双语键位 100% 对齐。
- **美术**：战斗骨骼立绘已实装（`960×900`），卡图已实装 `29 / 88`（基础 `4/4`、白卡 `10/20`、蓝卡攻击 `5/13`、蓝卡技能 `10/14`，余 `59` 张 V4.1 Prompt 已齐备），能力图标已实装 `5 / 25`，遗物图标已实装 `2 / 10`（`lime_pouch`、`hereditary_insignia`），药水 `3 / 3` 暂用原版 `liquid_bronze` 金色滤镜临时图；选人背景/头像/能量球/棋子及其余资源待正式替换。
