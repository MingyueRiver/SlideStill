set -euo pipefail
mkdir -p deb/DEBIAN deb/usr/{bin,share/{slidestill,applications,pixmaps}}
cp assets/* deb/usr/share/slidestill/
install -m755 linux/slidestill deb/usr/bin/
cp ../docs/icon.png deb/usr/share/pixmaps/slidestill.png
cat > deb/DEBIAN/control <<'END'
Package: slidestill
Version: 1.0.1
Architecture: all
Maintainer: MingyueRiver <119946866+MingyueRiver@users.noreply.github.com>
Depends: python3, python3-gi, gir1.2-gtk-3.0, gir1.2-webkit2-4.1 (>= 2.42)
Description: SlideStill - local PPTX to image-based presentation converter
END
cat > deb/usr/share/applications/slidestill.desktop <<'END'
[Desktop Entry]
Type=Application
Name=SlideStill
Name[zh_CN]=定格
Exec=slidestill
Icon=slidestill
Terminal=false
Categories=Office;Presentation;
END
dpkg-deb --build --root-owner-group deb SlideStill-Linux.deb
dpkg-deb --info SlideStill-Linux.deb
