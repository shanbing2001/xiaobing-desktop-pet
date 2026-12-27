# 小冰的素材索引

[项目首页](../README.md) · [31 个素材文件](../app/art/) · [编译指南](BUILD.md) · [非商业使用许可](../LICENSE.md)

这些是 10.6.2 构建时读取的原始资源，包括透明角色图集、道具、场景、图标和互动音效。部分图片由生成式工具辅助制作，保留了原文件所带的内容凭证。可在非商业作品中单独使用或改编，公开分享时请标注来源、许可和改动。

## 角色动作

| 经典小冰 | 日常动作 | 换装与配饰 |
| :---: | :---: | :---: |
| <a href="../app/art/fox.png"><img src="../app/art/fox.png" width="183" alt="小冰的基础动作图集"></a> | <a href="../app/art/life.png"><img src="../app/art/life.png" width="190" alt="日常动作图集"></a> | <a href="../app/art/wardrobe.png"><img src="../app/art/wardrobe.png" width="265" alt="围巾、眼镜和其他配饰"></a> |

11 张动作图集共 107 行，包含 650 个有效姿势。每格 **192 × 208 像素**，坐标原点在左上角，行列从 0 开始。程序把这 11 张图依次排列到同一份动作表。

| 图集 | 像素尺寸 | 程序行号 | 列数 | 有效姿势 |
| --- | ---: | ---: | ---: | ---: |
| [fox.png](../app/art/fox.png) | 1536 × 2288 | 0–10 | 8 | 74 |
| [extras.png](../app/art/extras.png) | 1152 × 624 | 11–13 | 6 | 18 |
| [friends.png](../app/art/friends.png) | 1152 × 1040 | 14–18 | 6 | 30 |
| [deluxe.png](../app/art/deluxe.png) | 1152 × 1664 | 19–26 | 6 | 48 |
| [seasons.png](../app/art/seasons.png) | 1152 × 1040 | 27–31 | 6 | 30 |
| [spirit.png](../app/art/spirit.png) | 1152 × 2288 | 32–42 | 6 | 66 |
| [hearth.png](../app/art/hearth.png) | 1152 × 1248 | 43–48 | 6 | 36 |
| [life.png](../app/art/life.png) | 1152 × 1248 | 49–54 | 6 | 36 |
| [soul.png](../app/art/soul.png) | 1152 × 2080 | 55–64 | 6 | 60 |
| [resonance.png](../app/art/resonance.png) | 1152 × 3328 | 65–80 | 6 | 96 |
| [dawn.png](../app/art/dawn.png) | 1152 × 5408 | 81–106 | 6 | 156 |

第一张图每行使用的格数有差异。请按 [Sprites.cs](../app/src/Sprites.cs) 中的 `Counts` 读取每行有效格数。`EnsureSheet` 负责按需加载，`AttachSheet` 负责切片。

**举例**　程序行号 82 对应 `dawn.png` 的第 2 行。取这一行的第 3 格时，局部行号为 1，列号为 2，裁切左上角是 (384, 208)，宽高是 192 和 208。动作工作室里的播放采样点还包含程序补帧，和原画格数分开计算。

## 道具与场景

| 文件 | 像素尺寸 | 使用位置 |
| --- | ---: | --- |
| [gifts.png](../app/art/gifts.png) | 2172 × 724 | 礼物道具 |
| [wardrobe.png](../app/art/wardrobe.png) | 2172 × 724 | 服饰配件 |
| [toys.png](../app/art/toys.png) | 2172 × 724 | 玩具与部分穿戴配件 |
| [nest.png](../app/art/nest.png) | 1536 × 1024 | 小窝 |
| [garden.png](../app/art/garden.png) | 1672 × 941 | 庭院 |
| [moon.png](../app/art/moon.png) | 1774 × 887 | 月亮场景 |
| [aurora.png](../app/art/aurora.png) | 1672 × 941 | 极光背景 |
| [furniture.png](../app/art/furniture.png) | 1280 × 1600 | 家具图集 |
| [room.png](../app/art/room.png) | 1672 × 941 | 小屋底图 |
| [room0.png](../app/art/room0.png) | 1672 × 941 | 小屋场景 0 |
| [room1.png](../app/art/room1.png) | 1672 × 941 | 小屋场景 1 |
| [room2.png](../app/art/room2.png) | 1672 × 941 | 小屋场景 2 |
| [room3.png](../app/art/room3.png) | 1672 × 941 | 小屋场景 3 |
| [room4.png](../app/art/room4.png) | 1672 × 941 | 小屋场景 4 |
| [room5.png](../app/art/room5.png) | 1672 × 941 | 小屋场景 5 |

这些图片有各自的裁切区域。服饰和小窝的定位见 [Wardrobe.cs](../app/src/Wardrobe.cs)，房间和家具见 [HouseArt.cs](../app/src/HouseArt.cs)。如果只换颜色，请保留原图的尺寸、透明边缘和图案位置。

## 互动音效与图标

| 文件 | 内容 | 时长 |
| --- | --- | ---: |
| [cue0.wav](../app/art/cue0.wav) | 呼噜声 | 2.3 秒 |
| [cue1.wav](../app/art/cue1.wav) | 脚步声 | 1.2 秒 |
| [cue2.wav](../app/art/cue2.wav) | 吃点心 | 1.4 秒 |
| [cue3.wav](../app/art/cue3.wav) | 打哈欠 | 1.9 秒 |

[Voice8.cs](../app/src/Voice8.cs) 根据动作选择音效，[Pages8.cs](../app/src/Pages8.cs) 提供试听入口。[xiaobing.ico](../app/art/xiaobing.ico) 用于主程序和托盘图标。

## 换一套自己的素材

1. 在个人工作副本里备份要改的图集或音效，保留原文件名和格式。若增删资源，同时修改 [app/build.ps1](../app/build.ps1) 和相应读取逻辑。
2. 回到仓库根目录，执行 `.\build.ps1 -Part App`。素材在编译时嵌入 EXE，单独替换 EXE 旁边的图片不会生效。
3. 从单独的测试目录启动新构建，打开动作工作室试穿或逐帧查看。修改版对外分享时，注明改动并保留[许可](../LICENSE.md)。
