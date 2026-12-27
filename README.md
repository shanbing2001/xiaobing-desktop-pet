<h1 align="center">小冰桌宠</h1>

<p align="center">一只戴蓝围巾的小白狐，陪你专注，也陪你歇一会儿。</p>

<p align="center">
  <a href="https://github.com/shanbing2001/xiaobing-desktop-pet/releases/download/v10.6.2/Xiaobing-10.6.2-Windows.zip"><strong>下载 Windows 免安装版</strong></a>
  · <a href="https://github.com/shanbing2001/xiaobing-desktop-pet/releases/download/v10.6.2/Xiaobing-10.6.2-Upgrade.exe">旧版离线升级</a>
  · <a href="https://github.com/shanbing2001/xiaobing-desktop-pet/archive/refs/tags/source-v10.6.2.zip">下载源码与素材</a>
  · <a href="docs/BUILD.md">编译指南</a>
  · <a href="LICENSE.md">非商业许可</a>
  · <a href="https://github.com/shanbing2001/xiaobing-desktop-pet/issues">反馈问题</a>
</p>

<p align="center"><img src="screenshots/welcome.png" width="610" alt="小冰的新手引导，左侧是戴蓝围巾的小白狐，右侧有互动、试衣间和桌面菜单入口"></p>

**源码与素材公开，仅限非商业使用。** 欢迎读代码、画新衣服、改动作，或做一只自己的小狐狸。分享时请保留署名和许可，注明你改了哪里。请勿转售、用于广告变现或集成到商业产品中。[查看完整许可](LICENSE.md)

写论文或敲代码时，右键点小冰，给自己留一段安静的时间。休息时，摸摸它的头，去甜点厨房烤一盘饼干，或者看看信箱里有没有小冰写给你的信。

**Windows · .NET Framework 4.8 · v10.6.2**　日常互动、专注计时、换装和小游戏都可以离线使用，无需配置 AI。

> **已在使用 10.6.1 或更早版本？** 旧版检查的是原更新地址。请先按下方[升级指南](#已有小冰如何升级)操作一次，之后就能从托盘检查这个仓库的新版本。

## 第一次见面

1. 下载 [Xiaobing-10.6.2-Windows.zip](https://github.com/shanbing2001/xiaobing-desktop-pet/releases/download/v10.6.2/Xiaobing-10.6.2-Windows.zip)（约 61.45 MiB）。想直接使用小冰，请选文件名以 `Windows.zip` 结尾的成品。
2. 将整个 ZIP 解压到可写入的独立文件夹，双击 **小冰桌宠.exe**。同目录的「使用说明.html」可以离线阅读。
3. 右键点小冰打开菜单。找不到它时，展开任务栏右下角的托盘，单击小冰图标。

## 和小冰过一天

| 开一轮专注 | 去庭院玩一局 |
| :---: | :---: |
| <img src="screenshots/focus.png" width="300" alt="专注时长设置，当前选择 45 分钟"> | <img src="screenshots/garden.png" width="300" alt="冬日庭院里的八种小游戏"> |
| 默认 45 分钟，可自定 1 至 180 分钟。中途可以暂停，完成后计入当天记录。 | 追蝴蝶、接雪花、月湾钓鱼……庭院里有 8 种小游戏，随时可以回来。 |

| 走进甜点厨房 | 试试草莓甜心 |
| :---: | :---: |
| ![小镇甜点厨房](screenshots/town.png) | ![动作工作室同步对比经典小冰和草莓甜心的挥爪动作](screenshots/studio.png) |
| 在小镇的 12 处场景里，和小冰一起做蛋糕、去星空营地、坐森林小火车。 | 在动作工作室对比两套穿搭。119 个单独动作和 4 段连续动作支持慢放与回看。 |
| **练习雪球冰壶** | **收一封成长来信** |
| ![推动雪球，让它停在彩色靶圈里](screenshots/curling.png) | ![成长手账里小冰写的第三封信](screenshots/letter.png) |
| 拖动滑块调整推力，试试能不能把雪球送到靶心。 | 在成长手账里完成心愿、收集徽章。每升一级，小冰都会留下一封信。 |

截图使用演示存档。想看清小冰挥爪的过程，可以打开 **陪伴中心 → 动作 → 动作工作室**，把速度调到 0.25 倍，拖动时间轴，或按左右方向键逐帧看。

## 源码与素材

[下载 10.6.2 源码与素材 ZIP](https://github.com/shanbing2001/xiaobing-desktop-pet/archive/refs/tags/source-v10.6.2.zip) · [浏览主程序](app/src/) · [查看素材目录](app/art/) · [查看编译与测试步骤](docs/BUILD.md)

| 你想做什么 | 从这里开始 |
| --- | --- |
| 看小冰如何趴下、走路和挥爪 | [角色图集与切片规则](docs/ASSETS.md) · [图集加载](app/src/Sprites.cs) · [动作时序](app/src/Motion106.cs) |
| 设计新配饰或房间 | [配饰裁切与穿戴](app/src/Wardrobe.cs) · [小屋场景](app/src/HouseArt.cs) · [全部 31 个素材文件](app/art/) |
| 调整专注、聊天或存档 | [专注计时](app/src/FocusClock106.cs) · [聊天](app/src/IceChat.cs) · [存档写入](app/src/SaveTransactions.cs) |
| 研究更新流程 | [托盘入口](app/src/DesktopUpdates.cs) · [下载与校验](app/src/OnlineUpdate.cs) · [替换与回退](worker/Worker.cs) |

需要 Windows、64 位 .NET Framework 4.8 和 PowerShell。解压源码后，在仓库根目录执行 `.\build.ps1 -Part App`，生成的程序位于 `app\bin\Xiaobing.exe`。编译主程序无需 AI 密钥、签名私钥或旧版程序。

<details>
<summary>为什么发布页下方的 Source code 压缩包里找不到源码？</summary>

原来的两个正式版标签在源码公开前已经发布。为了让历史链接与更新校验继续有效，保留了这些标签。请使用上方的[源码与素材专用标签](https://github.com/shanbing2001/xiaobing-desktop-pet/tree/source-v10.6.2)，或直接下载本仓库的 main 分支。10.6.2 的程序与素材现另按[非商业许可](LICENSE.md)提供。

</details>

## 已有小冰如何升级

**从 10.5.0 至 10.5.3、10.6.0 或 10.6.1 升级**

1. 从托盘进入「存档与备份」，点「立即备份」。保存想保留的对话，完成专注后退出旧版。
2. 下载 [离线升级包（约 3.13 MiB）](https://github.com/shanbing2001/xiaobing-desktop-pet/releases/download/v10.6.2/Xiaobing-10.6.2-Upgrade.exe)，核对原程序路径，再点「确认升级」。只支持上面列出的原版程序。
3. 从原入口启动，右键托盘图标，选择「检查更新」。升级会备份旧主程序，保留原文件名、存档、设置与自启选项。

**从 10.6.2 开始**

<p align="center"><img src="screenshots/update.png" width="454" alt="小冰更新窗口显示本机版本、关联的 GitHub 仓库和检查结果"></p>

- **检查版本**　从本仓库的[最新正式版](https://github.com/shanbing2001/xiaobing-desktop-pet/releases/latest)读取签名清单。自动检查默认开启，每 6 小时一次，可以在托盘里关闭。手动检查随时可用。
- **下载与重启**　发现更新时会显示版本、改动与下载量，确认后才下载。可随时取消下载。新版会校验文件后再备份、替换和重启。重启会结束当前聊天并清除临时连接。
- **网络中断**　可以稍后重试，或点「查看发布页」获取离线升级包。若手动下载，只需选择适合自己的 ZIP 或升级 EXE。`channel.xbu` 和 `patch.xbd` 由程序处理。

迁移时先退出，连同「小冰的记忆」和「本机设置」一起备份。换到另一台电脑或另一个 Windows 账户后，加密配置可能需要重新填写。

<details>
<summary>如何核对下载文件？</summary>

内置更新使用项目签名清单和 SHA-256 校验。手动下载的程序未使用 Windows 代码签名。可在下载目录运行以下 PowerShell 命令，将结果与 [SHA-256 清单](checksums/v10.6.2.txt) 中同名文件的完整校验值对照。

```powershell
Get-FileHash -Algorithm SHA256 -LiteralPath .\Xiaobing-10.6.2-Windows.zip
```

</details>

## 可选的 AI 聊天

如需聊天，可在「陪伴中心 → 聊天」配置兼容 Chat Completions 的服务。使用远程服务时，连接测试和对话会请求你配置的服务地址。开启连续对话或允许参考记忆后，请求可能包含相关上下文或获准使用的记忆。服务商可能另行计费。

## 反馈与许可

[提交问题](https://github.com/shanbing2001/xiaobing-desktop-pet/issues/new)时，请附上小冰版本、Windows 版本、复现步骤和实际现象。截图前请遮住用户名、私人对话和密钥，不要上传存档或配置文件。

本项目采用[小冰桌宠非商业使用许可 1.0](LICENSE.md)。程序、源码、图片、图标、音效和文档可在许可范围内用于非商业学习、修改、二次创作和免费分享。部分图像由生成式工具辅助制作。第三方组件、运行环境和服务仍按各自条款使用。

分享时可以参考以下写法，并按实际情况列出改动。

> 基于 [小冰桌宠 · shanbing2001](https://github.com/shanbing2001/xiaobing-desktop-pet) 制作，遵循[小冰桌宠非商业使用许可 1.0](https://github.com/shanbing2001/xiaobing-desktop-pet/blob/main/LICENSE.md)。本次修改了围巾颜色和挥爪动作。
