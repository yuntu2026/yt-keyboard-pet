#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")/.."
src=${1:-project}
id=${2:-cat}
out=${3:-build/mac}
[[ $id =~ ^[a-z0-9-]+$ ]]
mkdir -p "$out"
name="YT-$id"
target="$out/$name.app"
test ! -e "$target"
c="$target/Contents"
mkdir -p "$c/MacOS" "$c/Resources"
for f in parts.png rig.json hands.png faces.png;do
  if [[ -f "$src/$f" ]]; then cp "$src/$f" "$c/Resources/";fi
done
cp LICENSE.txt "$c/Resources/"
swiftc -O -target arm64-apple-macos13.0 macos/main.swift -o "$c/MacOS/KeyboardPet"
cat > "$c/Info.plist" <<PLIST
<?xml version="1.0" encoding="UTF-8"?>
<plist version="1.0"><dict>
<key>CFBundleExecutable</key><string>KeyboardPet</string>
<key>CFBundleIdentifier</key><string>cn.yuntuagi.pet.$id</string>
<key>CFBundleName</key><string>$name</string>
<key>CFBundleIconFile</key><string>Pet.icns</string>
<key>CFBundleVersion</key><string>1</string>
<key>CFBundleShortVersionString</key><string>1.0.0</string>
<key>LSMinimumSystemVersion</key><string>13.0</string>
<key>LSUIElement</key><true/>
<key>NSHighResolutionCapable</key><true/>
<key>CFBundlePackageType</key><string>APPL</string>
</dict></plist>
PLIST
codesign -s - --force "$target"
codesign --verify --deep --strict "$target"
"$c/MacOS/KeyboardPet" --check "$out/$id.png"
icons="$out/$id.iconset"
mkdir "$icons"
for n in 16 32 128 256 512; do
  for r in 1 2; do
    size=$((n*r));suffix=""
    if [[ $r == 2 ]]; then suffix="@2x";fi
    sips -Z "$size" --padToHeightWidth "$size" "$size" "$out/$id.png" --out "$icons/icon_${n}x${n}$suffix.png" >/dev/null
  done
done
iconutil -c icns "$icons" -o "$c/Resources/Pet.icns"
codesign -s - --force "$target"
codesign --verify --deep --strict "$target"
ditto -c -k --keepParent "$target" "$out/yt-keyboard-pet-$id-mac-arm64.zip"
