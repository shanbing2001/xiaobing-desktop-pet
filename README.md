<h1 align="center">小冰桌宠</h1>

<p align="center">一只戴蓝围巾的小白狐，陪你专注，也陪你歇一会儿。</p>

<p align="center">
  <a href="https://github.com/shanbing2001/xiaobing-desktop-pet/releases/download/v10.6.1/Xiaobing-10.6.1-Windows.zip"><strong>下载 Windows 免安装版</strong></a>
  · <a href="https://github.com/shanbing2001/xiaobing-desktop-pet/releases/latest">版本与升级</a>
  · <a href="https://github.com/shanbing2001/xiaobing-desktop-pet/issues">反馈问题</a>
</p>

<p align="center"><img src="screenshots/welcome.png" width="610" alt="小冰的新手引导，左侧是戴蓝围巾的小白狐，右侧有互动、试衣间和桌面菜单入口"></p>

写论文或敲代码时，右键点小冰，给自己留一段安静的时间。休息时，摸摸它的头，去甜点厨房烤一盘饼干，或者看看信箱里有没有小冰写给你的信。

**Windows · .NET Framework 4.8 · v10.6.1**　日常互动、专注计时、换装和小游戏都可以离线使用，无需配置 AI。

## 第一次见面

1. 下载 [Xiaobing-10.6.1-Windows.zip](https://github.com/shanbing2001/xiaobing-desktop-pet/releases/download/v10.6.1/Xiaobing-10.6.1-Windows.zip)（约 61.4 MiB）。GitHub 自动生成的「Source code」压缩包只包含本页文档和截图。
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

## 已经养了一只小冰？

先从托盘进入 **存档与备份 → 立即备份**，保存想保留的聊天内容，等专注结束后退出旧版。原版 10.5.0 至 10.5.3 和 10.6.0 可使用 [离线升级包](https://github.com/shanbing2001/xiaobing-desktop-pet/releases/download/v10.6.1/Xiaobing-10.6.1-Upgrade.exe)。核对旧程序路径，确认升级后从原入口启动。其他版本请先保留原目录，避免直接覆盖。

- **迁移进度**　退出后连同「小冰的记忆」和「本机设置」一起备份。换到另一台电脑或另一个 Windows 账户后，加密配置可能需要重新填写。
- **检查更新**　10.6.1 的自动检查默认开启，连接原有的 GitHub 更新地址，在托盘中可以关闭。当前请以[本仓库的发布页](https://github.com/shanbing2001/xiaobing-desktop-pet/releases)为准。
- **核对文件**　此版本未使用 Windows 代码签名。可在下载目录运行以下 PowerShell 命令，将结果与 [SHA-256 清单](checksums/v10.6.1.txt) 对照。文件名对应的完整校验值应一致。

```powershell
Get-FileHash -Algorithm SHA256 -LiteralPath .\Xiaobing-10.6.1-Windows.zip
```

## 可选的 AI 聊天

如需聊天，可在「陪伴中心 → 聊天」配置兼容 Chat Completions 的服务。使用远程服务时，连接测试和对话会请求你配置的服务地址。开启连续对话或允许参考记忆后，请求可能包含相关上下文或获准使用的记忆。服务商可能另行计费。

## 反馈与许可

[提交问题](https://github.com/shanbing2001/xiaobing-desktop-pet/issues/new)时，请附上小冰版本、Windows 版本、复现步骤和实际现象。截图前请遮住用户名、私人对话和密钥，不要上传存档或配置文件。

小冰桌宠供个人免费下载和使用。欢迎分享[本仓库链接](https://github.com/shanbing2001/xiaobing-desktop-pet)。源码与素材原件暂不单独公开，转售、再分发及素材复用未获授权。详见[使用许可](LICENSE.md)。
