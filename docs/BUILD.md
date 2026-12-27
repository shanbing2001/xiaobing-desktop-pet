# 从源码运行小冰

[项目首页](../README.md) · [素材与图集](ASSETS.md) · [非商业许可](../LICENSE.md)

## 先编译主程序

使用 64 位 Windows、.NET Framework 4.8 和 PowerShell。这里的脚本调用 Windows 自带的 .NET Framework C# 编译器，界面基于 WPF。下面的命令已在 PowerShell 7 环境中验证。主程序编译无需下载依赖，无需配置 API 地址、模型密钥或签名身份。

1. 下载并完整解压[源码与素材包](https://github.com/shanbing2001/xiaobing-desktop-pet/archive/refs/tags/source-v10.6.2.zip)，或克隆仓库。用普通用户权限，在含有 `build.ps1`、`app` 和 `worker` 的根目录打开 PowerShell。
2. 编译更新助手和主程序。

```powershell
.\build.ps1 -Part App
```

3. 若电脑已运行小冰，请先备份存档，从托盘正常退出它。再从源码目录启动自己的构建。

```powershell
.\app\bin\Xiaobing.exe
```

输出文件在 `app\bin`。程序默认将进度和本机配置保存在 EXE 旁边。建议用独立文件夹试运行，保留原安装目录及其存档。测试新素材时不要覆盖正在使用的正式版。

**遇到版本相同但校验值不同怎么办？** 本地编译的 EXE 通常与正式版字节不同。更新器会校验同版本的文件，遇到差异时保留本机版本。使用自定义构建可在托盘里关闭自动检查，避免以后用官方更新替换自己的修改。分发独立分支时，请改用自己的更新源和签名身份，或关闭更新入口。

## 代码在哪里

| 目录 | 作用 |
| --- | --- |
| [app/src](../app/src/) | 主程序、界面、动画、专注、小游戏、AI 聊天、存档和更新逻辑 |
| [app/art](../app/art/) | 构建实际使用的 26 张 PNG、4 个 WAV 和 1 个 ICO |
| [app/test](../app/test/) | 功能测试、画面检查和模拟服务 |
| [worker](../worker/) | 校验暂存文件、等待旧进程退出、替换程序以及失败恢复 |
| [checks](../checks/) | 独立的界面与回归测试工具 |
| [upgrade](../upgrade/) | 从旧版生成离线升级包，包含向导源码和差分生成程序 |
| [release](../release/) | 离线说明模板、便携包和校验清单打包脚本 |
| [publisher](../publisher/) | 签名清单格式、制作工具源码和校验工具 |

## 测试改动

在根目录执行。首次运行会生成检查程序、测试图片和日志，这些文件已在 Git 忽略清单中排除。AI 相关测试使用模拟请求，不需要付费服务。

```powershell
.\build.ps1 -Part Verify -Suite Quick
.\checks\Test-UpdateUi.ps1
```

完整回归会启动隔离的 Windows 测试桌面，运行时间较长。请使用本地物理目录，避免通过目录链接或映射驱动器运行。若系统策略不允许创建隔离桌面，可先执行上面的快速测试。

```powershell
.\checks\offscreen\Run-Offscreen.ps1 -SelfTest
.\build.ps1 -Part Verify -Suite Core
```

## 可选的离线升级包

这一步额外需要 Python 3.10 或更高版本，只用标准库。先完成主程序编译。打包时直接使用仓库里的演示截图。如果只想运行桌宠，可以跳过本节。

1. 从 [10.6.1 发布页](https://github.com/shanbing2001/xiaobing-desktop-pet/releases/tag/v10.6.1) 取得 Windows ZIP，核对[哈希清单](../checksums/v10.6.1.txt)。在根目录下新建 `baselines`，将解压出的主程序**副本**保存为 `baselines\10.6.1.exe`。不要放入存档或真实设置。
2. 运行以下命令。若 Python 不在 PATH，可为第一条命令添加 `-Python` 并指定解释器完整路径。

```powershell
.\upgrade\build.ps1
.\release\package.ps1
```

脚本只会为你提供且通过 SHA-256 校验的原版 EXE 生成差分。支持的文件名是 `10.5.0.exe`、`10.5.1.exe`、`10.5.2.exe`、`10.5.3.exe`、`10.6.0.exe` 和 `10.6.1.exe`。全部备齐时可用 `-TestBuild` 运行完整的六版本升级回归。历史版本的 EXE 不随仓库分发。

本地打包结果写入 `outputs`。分发修改版时请保留来源、[许可](../LICENSE.md)以及修改说明，明确标识为自行构建的版本。请勿分发 `app\bin` 整个文件夹。

## 可选的正式版离线校验

[验签公钥](../app/src/UpdateKey.g.cs) 用于检查官方更新。它不能为新包签名。发布私钥和本机账户信息不在仓库中。

1. 将 [v10.6.2](https://github.com/shanbing2001/xiaobing-desktop-pet/releases/tag/v10.6.2) 的六个发布附件原样放入空目录 `out\v10.6.2`，不放入 GitHub 自动生成的两个归档。将本版 Windows ZIP 中的原版 EXE 另存为 `out\10.6.2.exe`，并按上一节准备好 `baselines\10.6.1.exe`。
2. 从仓库根目录编译并运行工具。校验会在附件目录临时写入验证文件，请使用独立且可写的目录。

```powershell
.\publisher\build.ps1
.\bin\ChannelPack.exe verify .\out\v10.6.2 .\out\10.6.2.exe .\baselines\10.6.1.exe
```

工具核对签名、仓库、版本、ZIP、说明文件、增量包和 SHA-256。这里使用从发布包解压的原版 EXE。Windows 代码签名和项目更新签名是两种不同的验证方式。
