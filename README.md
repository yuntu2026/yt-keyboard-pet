# 键鼠桌宠工坊 · yt-keyboard-pet

![神里绫华「花时来信」一手握着鼠标，一手搭在蓝金键盘上](docs/images/cover.png)

**用一张人物图或猫咪照片，在 Windows 上制作键鼠桌宠。Windows 和 Mac 都能试用下面三个示例。** 给 AI 助手一张清晰的参考图，从 [16 种画风](#选画风)里挑一种，就能把喜欢的 Q 版人物或猫猫放到桌面上。

移动鼠标，神里绫华的目光会跟着你走。敲几行字，她就把两只手都放到键盘上。停下来，一只手回到鼠标，另一只手还搭在键盘上。草帽上的小黄花，也出现在鼠标和空格键上。

## Mac 试用 · Apple 芯片

[神里绫华 · 花时来信](https://github.com/yuntu2026/yt-keyboard-pet/releases/download/mac-v1.0.0/yt-keyboard-pet-ayaka-mac-arm64.zip)　·　[胡桃 · 宿雪桃红](https://github.com/yuntu2026/yt-keyboard-pet/releases/download/mac-v1.0.0/yt-keyboard-pet-hutao-mac-arm64.zip)　·　[橘猫 · 糖栗](https://github.com/yuntu2026/yt-keyboard-pet/releases/download/mac-v1.0.0/yt-keyboard-pet-cat-mac-arm64.zip)

macOS 13 起，下载一个 ZIP，解压后打开应用。拖动换位置，单击换表情，右键或菜单栏爪印可播放演示、切换表情、调整大小、暂停、开启鼠标穿透或退出。穿透后从爪印菜单恢复。联动默认关闭，开启后只根据鼠标位置和最近的按键活动交替敲击，不读取字符或具体键位。未移植 Windows 管理台、配饰和自定义头图编辑。三个应用均为本机临时签名，未经 Apple 公证，系统可能限制运行。请核对[校验清单](https://github.com/yuntu2026/yt-keyboard-pet/releases/download/mac-v1.0.0/SHA256SUMS-MAC.txt)。

在 Apple 芯片 Mac 上安装 Xcode 命令行工具后，从源码根目录运行 `bash macos/build.sh`，用随附的原创糖栗工程构建到新的 `build/mac` 目录。另两套同人素材仅随对应试用包提供。

## Windows 试用与制作

**[下载神里绫华 EXE](https://github.com/yuntu2026/yt-keyboard-pet/releases/latest/download/yt-keyboard-pet-ayaka-win-x64.exe)** · **[下载胡桃 EXE](https://github.com/yuntu2026/yt-keyboard-pet/releases/latest/download/yt-keyboard-pet-hutao-win-x64.exe)** · [下载制作 Skill](https://github.com/yuntu2026/yt-keyboard-pet/releases/latest/download/yt-keyboard-pet.zip) · [在豆包工作中试用](#在豆包工作中试用) · [看小红书展示图](#小红书展示图) · [版本说明](https://github.com/yuntu2026/yt-keyboard-pet/releases/latest)

> **版权声明**
>
> 键鼠桌宠工坊由云途（yuntu2026）自主开发。胡桃和神里绫华两款桌宠均为非官方同人作品，仅供免费试用。两位《原神》角色的版权归米哈游所有。
>
> **个人学习和非商业使用免费，商业使用须事先取得书面授权。** 详见[云途非商业源码许可 1.1](LICENSE.txt)。

适用于 Windows x64。两个 EXE 都能单独运行，无需解压。程序未签名，运行前请[核对 SHA256 校验值](https://github.com/yuntu2026/yt-keyboard-pet/releases/latest/download/SHA256SUMS-EXE.txt)。输入密码前请关闭键鼠联动。

每个桌宠有 **6 种表情、3 套键鼠配色和 3 档大小**。下面是绫华「花时来信」的四段动作。轻点一下，她会随机换个表情。快速打字时她会变认真，闲下来一会儿就开始打盹。

![绫华看向鼠标、双手打字、开心一笑和困倦打盹](docs/images/motion.gif)

## 在豆包工作中试用

1. 下载上面的 `yt-keyboard-pet.zip`。在豆包桌面端打开「豆包工作」，到「插件·技能」里找到添加技能的入口。
2. 选择 ZIP。如果客户端要求选择文件夹，先解压，再选直接包含 `SKILL.md` 的 `yt-keyboard-pet` 文件夹。
3. 新建工作任务，选择「本地电脑」，附上能看清脸、服装和配饰的参考图。可以把下面这句话里的角色和画风换成你喜欢的。

> 请用 yt-keyboard-pet，按附件给《原神》神里绫华做一个「花时来信」Q 版键鼠桌宠，选 12 日系赛璐璐。保留草帽、蓝蝴蝶结和白披肩，把帽子上的黄花画到鼠标上。先给我看待机和双手打字的效果，再打包。

已在 Windows 本机验证制作和运行。豆包工作从导入到交付的完整流程还待实测，入口和权限可能随客户端版本变化。制作新角色需要助手能读图、生图和保存文件。如果助手能生成工程但不能编译，完整解压工程包后，在 Windows 上双击 `scripts\make.cmd` 即可制作。

## 在 Codex 中使用

解压 ZIP，把整个 `yt-keyboard-pet` 文件夹放进 `%USERPROFILE%\.codex\skills\`，重新打开 Codex。附上自家猫咪的照片后，可以这样说。

> $yt-keyboard-pet 把照片里的橘猫做成 Q 版桌宠，选 12 日系赛璐璐。保留额头的虎斑、白爪和薄荷绿水手领。让前爪从领口下自然伸出来，把铃铛画在空格键上。

人物有敲键、握鼠两种手型。猫猫用前爪分区轻拍键盘。配饰从参考图里挑，没有合适的也可以不加。Skill 压缩包只含制作说明、脚本和源码，想直接玩可以下载下面的[桌宠试用包](#试用和设置桌宠)。

## 选画风

同一个神里绫华「花时来信」，换一种画法，草帽和键帽的质感也会变。喜欢清晰的轮廓、分块的阴影，选 **12 日系赛璐璐**。想让蓝色蝴蝶结带点绣线的厚度，可以试试 **05 十字绣布贴风**。直接告诉助手画风名或编号就行。

[![神里绫华「花时来信」16 种画风，按行从左到右依次为 01 至 16](docs/images/styles.png)](docs/images/styles.png)

第 **12** 格取自[绫华桌宠](https://github.com/yuntu2026/yt-keyboard-pet/releases/latest/download/yt-keyboard-pet-ayaka-win-x64.zip)的透明预览。其余 15 格是选画风用的示意图。画风在制作时选定，运行中可以换表情、配色和配饰。

| 编号 | 画风 | 角色和键鼠怎么画 |
| --- | --- | --- |
| 01 | 水彩贴纸风 | 发梢用水彩晕染，键盘外沿留一圈白边 |
| 02 | 剪纸浮雕风 | 草帽纸片层层叠起，键帽下压一层窄阴影 |
| 03 | 浮世绘动漫风 | 用靛蓝墨线勾头发，键盘边框刻上波纹 |
| 04 | 孔版复古漫画风 | 红蓝双色叠印，脸颊和键盘暗部铺网点 |
| 05 | 十字绣布贴风 | 蝴蝶结用交叉针脚，鼠标垫四周锁边 |
| 06 | 黑光霓虹徽章风 | 深底衬亮色，发梢和键盘边缘透出荧光 |
| 07 | 油画软陶风 | 用厚涂表现草帽纹理，键帽圆润饱满 |
| 08 | 涂鸦潮玩风 | 高饱和喷绘色块，键帽带亮面反光 |
| 09 | 铅笔淡彩绘本风 | 铅笔线勾出发丝，键盘只铺一层薄彩 |
| 10 | 压花琉璃风 | 金边勾轮廓，透明鼠标里封一朵小黄花 |
| 11 | 柔粉彩贴纸风 | 淡粉和浅紫滚边，键帽加一小笔白色高光 |
| **12** | **日系赛璐璐** | **清晰深色线稿，头发和袖口分块上色，键帽明暗分明** |
| 13 | 奶油手绘风 | 暖白底色，辫子和键帽保留蜡笔笔触 |
| 14 | 粗线表情包风 | 夸张笑脸，粗线勾出手和键盘 |
| 15 | 像素风 | 发梢呈阶梯状，键帽用几格像素点亮 |
| 16 | 极简团子风 | 圆脸点眼，键鼠简化成大色块 |

## 试用和设置桌宠

绫华和胡桃可以直接下载 EXE，双击运行。想一起保存透明预览和使用说明，选 ZIP，完整解压后再打开里面的 EXE。试用无需安装 Skill 或登录 AI 账号。下图为动作演示，实际桌面上背景透明。

| 神里绫华 · 花时来信 | 胡桃 · 宿雪桃红 | 橘猫 · 糖栗 |
| :---: | :---: | :---: |
| ![绫华敲蓝金键盘](docs/images/ayaka.gif) | ![胡桃敲红金键盘](docs/images/hutao.gif) | ![糖栗用白爪拍键](docs/images/typing.gif) |
| **[直接下载 EXE](https://github.com/yuntu2026/yt-keyboard-pet/releases/latest/download/yt-keyboard-pet-ayaka-win-x64.exe)** · [ZIP](https://github.com/yuntu2026/yt-keyboard-pet/releases/latest/download/yt-keyboard-pet-ayaka-win-x64.zip) | **[直接下载 EXE](https://github.com/yuntu2026/yt-keyboard-pet/releases/latest/download/yt-keyboard-pet-hutao-win-x64.exe)** · [ZIP](https://github.com/yuntu2026/yt-keyboard-pet/releases/latest/download/yt-keyboard-pet-hutao-win-x64.zip) | [下载糖栗 ZIP](https://github.com/yuntu2026/yt-keyboard-pet/releases/latest/download/yt-keyboard-pet-cat-win-x64.zip) |
| 蓝金蝶、金盏花雨 | 小幽灵、梅花发簪 | 水手领、金鳍小鱼 |

**轻点桌宠**会随机换个表情，连续两次不重复。约 1.3 秒后回到当前动作对应的表情。想固定成笑脸，双击打开管理台，选「轻点角色」，再选「欢笑」。想恢复随机，在右键菜单或管理台打开「轻点随机表情」。

菜单和管理台的颜色跟着角色走。绫华用蓝紫和浅白，快捷菜单里能看到蓝金蝶。也可以看看[胡桃的管理台](docs/images/hutao-studio.png)和[糖栗的管理台](docs/images/studio.png)。

![绫华的桌宠管理台，可设置随机表情、专属装饰、键鼠配色和桌宠大小](docs/images/ayaka-studio.png)

- **试动作**，右键桌宠，在[快捷菜单](docs/images/ayaka-menu.png)点「播放演示」，看 8 秒完整动作。
- **调大小**，左键拖动换位置，滚轮微调大小。管理台可选迷你 240、标准 320、大号 418。
- **换表情**，先看[六种表情](docs/images/promo-catalog.png)，再导出对齐模板，按模板导入透明头图。自定义静态头图随头部移动，独立眼神跟随需要另外校准瞳孔和眼睑。
- **恢复操作**，开启鼠标穿透后，左键点任务栏托盘头像。右键头像可以暂停联动或退出。

**输入密码或共享屏幕前，请先关闭「键鼠联动」。** 桌宠会响应全局键鼠输入，动画在本机计算，不保存输入正文，不上传按键。旁人仍可能从手的位置和键帽高亮推测按键。

设置和导入的头图保存在 `%LOCALAPPDATA%\YuntuKeyboardPet`。退出后可以删除解压目录。想清除偏好时，只需删除对应角色的设置目录。

## 小红书展示图

下面三张 **1200 × 1600** 竖图用神里绫华「花时来信」的桌宠画面和动作帧制作。点击任一张查看原图。

| 主题封面 | 6 种表情图鉴 | 4 组动效分解 |
| :---: | :---: | :---: |
| [![神里绫华键鼠桌宠封面](docs/images/promo-cover.png)](docs/images/promo-cover.png) | [![绫华六种表情](docs/images/promo-catalog.png)](docs/images/promo-catalog.png) | [![四组动作分帧](docs/images/promo-motion.png)](docs/images/promo-motion.png) |

## 制作环境

- 适用于 Windows x64 和 .NET Framework 4.8。试用程序为本机编译的未签名 EXE，运行前请核对[下载来源和 SHA256 校验值](https://github.com/yuntu2026/yt-keyboard-pet/releases/latest)。如设备限制运行，请遵循设备策略。
- 桌宠采用二维分层动画，不含 Live2D Cubism 工程。神里绫华与胡桃为《原神》角色，试用包为非官方同人演示。制作和分享新桌宠时，请使用有权使用的素材。
- 源码仓库附有原创橘猫糖栗的 [PNG 图集](project/parts.png)和[定位配置](project/rig.json)。下载并解压源码，双击 `scripts\make.cmd` 即可重建糖栗。无需另装 Python 或 Node.js。

需要调试时，在仓库根目录用 PowerShell 运行下面两条命令。第二条会短暂显示窗口，检查 63 个键位、组合键、鼠标动作、表情、[快捷菜单](docs/images/menu.png)和管理台。输出请选择新的空目录。

~~~powershell
& .\scripts\make.cmd --inspect .\project\parts.png
& .\scripts\make.cmd .\project .\build --ui
~~~

[绘制和定位](references/rig.md) · [打包与验收](references/check.md) · [同系列的角色光标工坊](https://github.com/yuntu2026/yt-cursor-skin)

## 为什么采用非商业许可

我看到有人把我免费分享的 Skill 拿去卖。我把原版放在这里，大家可以直接免费下载。欢迎自己改，也欢迎把改进版免费分享给其他人。

分享时请保留署名、项目链接和许可全文。发布修改版请注明改动和日期。出售 Skill、打包进付费课程或会员资源、收费部署等商业用途，须事先取得书面授权。

[云途非商业源码许可 1.1](LICENSE.txt) 仅适用于云途有权许可的内容。本许可不授予《原神》角色或其他第三方素材的使用权。使用前请备份重要数据，留意许可第六条的担保和责任限制。
