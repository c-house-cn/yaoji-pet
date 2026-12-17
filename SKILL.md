---
name: yaoji-pet
description: 在 Windows 上安装或启动窑鸡模拟器桌宠，校验官方发布文件，并按需创建桌面快捷方式。
---

# 窑鸡模拟器

适用于用户要求安装或启动 c-house-cn/yaoji-pet 的场景。仅需 Windows 10 / 11 x64 和 .NET Framework 4.8，无需管理员权限。

1. 从 [项目 v1.0.0](https://github.com/c-house-cn/yaoji-pet/tree/v1.0.0) 获取仓库根目录的 `install.ps1`，核对内容和 SHA-256。保留脚本原始字节，勿转换编码或换行。
2. 在脚本所在目录用 Windows PowerShell 运行下方命令。用户不需要快捷方式或不需要立即运行时，分别给脚本加 `-NoShortcut` 或 `-NoLaunch`。
3. 脚本从 GitHub Release 下载单文件程序，先校验再安装。校验失败立即停止。保留已有的无关文件，不更改永久执行策略。若设备限制脚本，可下载 [便携程序](https://github.com/c-house-cn/yaoji-pet/releases/download/v1.0.0/YaojiPet.exe) 并核对下方程序哈希后使用。
4. 核对程序路径、实际创建的快捷方式和运行状态。已有实例时不重复启动。向用户说明真实安装结果，提醒打字掉土后需要亲手拖到左侧窑址，右键可收摊。

```powershell
if ((Get-FileHash -LiteralPath .\install.ps1 -Algorithm SHA256).Hash -ne '9E5ADBEB8BF1AE1F7D86F662A66C54900D660C91D5BCDC4224CBC3DEC0A7382C') { throw 'SHA-256 mismatch' }
.\install.ps1
```

程序 SHA-256 为 `8C44506A7CC64767419DDA767D19F12690567502D0D8F80C794C422E2118F065`。默认安装到 `%LOCALAPPDATA%\Programs\YaojiPet\v1.0.0`。请保留 `%LOCALAPPDATA%\ClayKilnPet` 下的存档。
