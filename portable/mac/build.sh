set -euo pipefail
app="dist/SlideStill.app/Contents"
mkdir -p "$app"/{MacOS,Resources} icon.iconset
for s in 16 32 128 256 512; do
 sips -z $s $s ../docs/icon.png --out "icon.iconset/icon_${s}x${s}.png" >/dev/null
 sips -z $((2*s)) $((2*s)) ../docs/icon.png --out "icon.iconset/icon_${s}x${s}@2x.png" >/dev/null
done
iconutil -c icns icon.iconset -o "$app/Resources/icon.icns"
cp assets/* "$app/Resources/"
for arch in arm64 x86_64; do
 xcrun swiftc -swift-version 5 -O -target "$arch-apple-macos13.0" mac/Main.swift -o "$arch"
done
lipo -create arm64 x86_64 -output "$app/MacOS/SlideStill"
lipo "$app/MacOS/SlideStill" -archs
lipo "$app/MacOS/SlideStill" -verify_arch arm64 x86_64
cat > "$app/Info.plist" <<'PLIST'
<?xml version="1.0" encoding="UTF-8"?>
<plist version="1.0"><dict>
<key>CFBundleExecutable</key><string>SlideStill</string>
<key>CFBundleIconFile</key><string>icon.icns</string>
<key>CFBundleIdentifier</key><string>io.github.mingyueriver.slidestill</string>
<key>CFBundleName</key><string>SlideStill</string>
<key>CFBundlePackageType</key><string>APPL</string>
<key>CFBundleShortVersionString</key><string>1.0.1</string>
<key>CFBundleVersion</key><string>10001</string>
<key>LSMinimumSystemVersion</key><string>13.0</string>
<key>NSHighResolutionCapable</key><true/>
</dict></plist>
PLIST
plutil -lint "$app/Info.plist"
codesign --force --sign - dist/SlideStill.app
codesign --verify --strict dist/SlideStill.app
ln -s /Applications dist/Applications
hdiutil create -volname SlideStill -srcfolder dist -format UDZO SlideStill-macOS.dmg
hdiutil verify SlideStill-macOS.dmg
