# 打包和验收

## 可本机编译

在可写空目录用 make.cmd 运行。需要 Windows x64 和 .NET Framework 4.8 自带的 C# 编译器及 WPF，不需要安装开发套件。make.cmd 使用系统临时目录，完成后清理本次生成的辅助程序。若本机限制运行，请保留报错，改交工程包，不要调整执行策略或关闭防护。

- 核对桌宠.exe、透明预览.png、使用说明.txt 和预览/report.txt。只需交付单文件程序时无需把图集和源文件放在程序旁边。表情图片、用户自定义设置在本机按 title 单独保存，复测建议用新名字。
- 检查 small.png、011.png、046.png、117.png、reach-8.png、reach-71.png、reach-78.png。键盘朝角色，空格靠角色，鼠标在观众左侧。待机一手或爪握鼠，另一只搭键盘。左右手分区，组合键不交叉。人物肩袖连续、手指不残缺。猫猫领口或胸毛遮住肩头，左爪回到鼠标不脱节，双爪远近自然。出现圆形断口、浮空或横爪时，优先核对 shoulder、root、tip、pawJoint 和 pawCover，必要时重画该部件。
- 检查 face-0 至 face-5、sleep、orbit-0 至 orbit-7、decor 各 PNG。检查身份和表情一致、闭眼嘴部不重影、眼珠不出眼眶、配饰位置与角色相符。报告中的八向检查只验证数值方向，不能代替看图。
- 加 --ui 时程序短暂显示窗口、测试输入解码、设置回读、菜单和管理台，在预览目录生成 panel.png 和 menu.png。查看两图，配饰名与实际配置匹配，空配饰时不显示占位。
- 修改交互实现后，在不影响用户使用的可交互桌面复测。用测试副本，其他窗口在前台，右键点桌宠并松开，等 5 秒后连续点三次配色，菜单仍可操作，点顶部进入管理台。另测双击角色直达管理台。避免动用户原实例。未做这项测试就只报告程序自检。
- 若用户要视频，运行桌宠.exe --movie 加新目录路径，生成 30 fps 的 000.png 到 239.png 及 gaze-000.png 到 gaze-119.png。按环境使用视频工具，导出 H.264 时尺寸取偶数。早期脚本调用可用 scripts/build.ps1 的 -Project 和 -Output 参数，仅编译及校验单文件。

## 不能在当前助手运行 Windows

有 Python 3 时用 scripts/pack.py 打包。它检查裁框和引用关系，不运行桌宠或验证绘制效果。没有 Python 时用本机已有文件工具复制到下面的结构并压缩，丢失任一引擎文件都会影响编译。

~~~
keyboard-pet/
  scripts/
    make.cmd
    Maker.cs
    Pet.cs
    Motion.cs
    Outfit.cs
    Studio.cs
    PetMenu.cs
  project/
    rig.json
    parts.png
    hands.png     仅人物
    faces.png     仅独立表情图集
    props.png     仅独立配饰图集
~~~

保留源文件原始编码、文件名和目录大小写。不要带入参考照片、旧图标、用户设置、调试临时文件或其他项目素材。完整解压到可写目录后双击 scripts/make.cmd，在同级新建的成品目录中双击桌宠.exe。未执行前明确写“工程包，待 Windows 本机编译”。
