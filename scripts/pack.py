"""Prepare a Windows source project when the assistant cannot compile WPF."""
import json
import struct
import sys
import zipfile
from pathlib import Path

SCRIPTS = ("make.cmd", "Maker.cs", "Pet.cs", "Motion.cs", "Outfit.cs", "Studio.cs", "PetMenu.cs")


def check(ok, message):
    if not ok:
        raise ValueError(message)


def pack(project, output):
    base = Path(__file__).resolve().parent
    rig = json.loads((project / "rig.json").read_text(encoding="utf-8-sig"))
    check(rig.get("title") and rig.get("anatomy") in ("human", "cat", "paw"), "请填写 title 和 anatomy")
    sizes = {}

    def boxes(sheet, label, rows, count):
        check(sheet in ("parts", "props", "hands", "faces"), "不支持该图集名称")
        if sheet not in sizes:
            with (project / (sheet + ".png")).open("rb") as f:
                header = f.read(26)
            check(header.startswith(b"\x89PNG\r\n\x1a\n") and len(header) == 26, sheet + ".png 不是有效 PNG")
            sizes[sheet] = struct.unpack(">II", header[16:24])
        w, h = sizes[sheet]
        check(isinstance(rows, list) and len(rows) == count, label + " 裁框数错误")
        for row in rows:
            check(isinstance(row, list) and len(row) == 4 and all(type(v) is int for v in row), label + " 裁框应为四个整数")
            x, y, a, b = row
            check(x >= 0 and y >= 0 and a > 0 and b > 0 and x + a <= w and y + b <= h, label + " 超出图集边界")

    for key in ("head", "joy", "body"):
        boxes("parts", key, [rig[key]], 1)
    for key in ("spirit", "mark"):
        if rig.get(key) is not None:
            boxes("parts", key, [rig[key]], 1)
    if rig["anatomy"] in ("cat", "paw"):
        boxes("parts", "arm", [rig["arm"]], 1)
        check(rig["root"] != rig["tip"], "肩部与趾尖重合")
    if rig["anatomy"] == "human":
        boxes("hands", "hands", rig["hands"], 2)
    else:
        check(not rig.get("hands"), "不要给猫咪配置人手")
    if rig.get("expressions") is not None:
        target = rig.get("facesSheet", "faces")
        check(target in ("parts", "faces"), "请检查 facesSheet")
        boxes(target, "expressions", rig["expressions"], 4)
    if rig.get("props") is not None:
        boxes("props", "props", rig["props"], 3)
    names = set()
    for item in rig.get("accessories", []):
        name = item["name"]
        check(name and name not in names and len(name) <= 12, "配饰名重复、为空或太长")
        names.add(name)
        check(item["mode"] in ("head", "body", "buddy", "flutter", "fall"), name + " 的 mode 无效")
        sheet = item.get("sheet", "props")
        check(sheet in ("parts", "props"), "请检查 sheet")
        boxes(sheet, name, [item["rect"]], 1)
    files = {**{"scripts/" + f: base / f for f in SCRIPTS},
             **{"project/" + f: project / f for f in ["rig.json"] + [k + ".png" for k in sizes]}}
    for path in files.values():
        check(path.is_file() and not path.is_symlink(), "缺少普通文件 " + str(path))
    output.parent.mkdir(parents=True, exist_ok=True)
    with zipfile.ZipFile(output, "x", zipfile.ZIP_DEFLATED) as z:
        for rel, path in files.items():
            z.write(path, "keyboard-pet/" + rel)
        z.writestr("keyboard-pet/制作说明.txt", ("请先完整解压到 Windows 可写目录。双击 scripts 文件夹里的 make.cmd，等待窗口提示。\r\n"
            "需要 Windows x64 和 .NET Framework 4.8。生成成功后在新建的成品目录中打开桌宠.exe。\r\n"
            "此包是待本机编译的工程，尚未验证桌面交互。若系统策略不允许执行，请保留报错。").encode("utf-8-sig"))
    with zipfile.ZipFile(output) as z:
        check(z.testzip() is None, "工程包损坏")
    print("已生成待编译的 Windows 工程包", output)


if __name__ == "__main__":
    for stream in (sys.stdout, sys.stderr):
        if hasattr(stream, "reconfigure") and not stream.isatty():
            stream.reconfigure(encoding="utf-8")
    if len(sys.argv) != 3:
        sys.exit("pack.py 工程目录 新的输出.zip")
    try:
        pack(Path(sys.argv[1]), Path(sys.argv[2]))
    except (OSError, KeyError, TypeError, ValueError) as exc:
        sys.exit("工程打包失败，请检查配置和图集。 " + str(exc))
