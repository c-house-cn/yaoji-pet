# 窑鸡模拟器

打一会儿字，攒几块土，亲手搭一座小土窑。三黄母鸡盯着你的鼠标，等你决定今天吃盐焗、蜜汁还是麻辣。

**[下载 Windows 便携版](https://github.com/c-house-cn/yaoji-pet/releases/download/v1.0.0/YaojiPet.exe)**　·　[版本与校验值](https://github.com/c-house-cn/yaoji-pet/releases/tag/v1.0.0)　·　[母鸡视线演示](docs/hen.mp4)

![从打字掉土到手拖搭窑、控火和解锁图鉴的实机渲染画面](docs/preview.png)

## 安装

适用 Windows 10 / 11 x64 和 .NET Framework 4.8。无需管理员权限。便携版下载后双击即可运行，所有游戏素材都在一个文件里。

### 用豆包工作安装

在豆包电脑版的「工作」模式发送这句话。

```text
豆包你好，帮我把 GitHub 上 c-house-cn/yaoji-pet 的窑鸡模拟器安装到我的 Windows 电脑，按仓库里的 SKILL.md 校验并启动，在桌面创建快捷方式。
```

### 用 PowerShell 安装

在 PowerShell 粘贴下面一行。命令从固定版本下载脚本并校验 SHA-256，脚本会再核对可执行文件，创建桌面快捷方式并启动。若设备限制运行脚本，可直接用上方的便携版。

```powershell
& { $p = Join-Path $env:TEMP ("yaoji-" + [guid]::NewGuid() + ".ps1"); Invoke-WebRequest -UseBasicParsing 'https://github.com/c-house-cn/yaoji-pet/releases/download/v1.0.0/install.ps1' -OutFile $p -ErrorAction Stop; if ((Get-FileHash -LiteralPath $p -Algorithm SHA256).Hash -ne '9E5ADBEB8BF1AE1F7D86F662A66C54900D660C91D5BCDC4224CBC3DEC0A7382C') { throw 'SHA-256 mismatch' }; & $p }
```

脚本默认装到 `%LOCALAPPDATA%\Programs\YaojiPet\v1.0.0`。已下载源码时，在仓库根目录运行 `.\install.ps1` 即可。按需加 `-NoShortcut`、`-NoLaunch` 或 `-InstallDir "D:\Games\YaojiPet"`。安装需要访问 GitHub，桌宠运行时可离线使用。

## 怎么玩

1. **打字掉土**　母鸡会抬头、低头和转身看鼠标。打字会随机掉落 12 种土团，桌边最多留 6 块。点一下母鸡，接下来 6 秒加速掉土。
2. **手拖搭窑**　按住土团拖到左侧窑址，虚线变绿后松手。每次砌 1 块，攒够 20 块封顶。只打字不会自动搭窑。
3. **开火控温**　点母鸡切换盐焗、蜜汁、麻辣，点窑开火。接下来 12 秒，打字和点窑会加热，点鸡能降温。让游标尽量留在绿区，解锁 3 种口味 × 4 种火候的图鉴。
4. **搬家和退出**　拖动母鸡或底座换位置。右键可调大小、暂停、关闭打字掉土，或选择「收摊退出」。

**收不到土？** 看看是否暂停、打开了图鉴或已关闭打字掉土。桌边有 6 块或剩余土团已够封顶时也会停掉。搭窑期间还可以右键「空投一块土」。

<details>
<summary>查看 12 种土团和母鸡的视线动作</summary>

![十二种不规则土团](docs/soil.png)
![六个方向的母鸡姿态](docs/gaze.png)

</details>

## 隐私与存档

桌宠使用 Windows 原始输入感知按键按下和抬起，不解析或记录键名、字符和输入内容。关闭打字掉土、暂停或打开图鉴时停止接收键盘输入。没有开机自启动。

存档位于 `%LOCALAPPDATA%\ClayKilnPet\save-v1.txt`。卸载时右键收摊，再删除本程序和对应的快捷方式即可。保留存档可以继续上一次的进度。

## 从源码构建

在 Windows PowerShell 5.1 中进入仓库根目录，运行 `.\构建.ps1`，输出位于 `便携版\窑鸡模拟器.exe`。构建使用本机 .NET Framework 4.x 的 64 位 C# 编译器。可选 `-Soil` 重绘土团或 `-Art` 重绘全部程序化素材。

程序支持 `--verify` 绘制与玩法检查、`--probe` 独立存档的窗口与拖放检查。建议在空白测试目录中运行。下载的发布文件可用以下命令验证内嵌的 47 项素材及 SHA-256。重新编译的文件可能有不同的哈希值。

```powershell
.\tests\check.ps1 -Exe .\YaojiPet.exe -Sha256 '8C44506A7CC64767419DDA767D19F12690567502D0D8F80C794C422E2118F065'
```

母鸡图片来源见 [素材说明](THIRD_PARTY_NOTICES.md)。
