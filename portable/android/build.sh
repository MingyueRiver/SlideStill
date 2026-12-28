set -euo pipefail
tools="$ANDROID_HOME/build-tools/35.0.0"
jar="$ANDROID_HOME/platforms/android-35/android.jar"
mkdir -p res/drawable-nodpi classes dex
cp ../docs/icon.png res/drawable-nodpi/icon.png
"$tools/aapt2" compile --dir res -o res.zip
"$tools/aapt2" link -I "$jar" -o base.apk --manifest android/AndroidManifest.xml -A assets res.zip
javac -encoding UTF-8 -source 8 -target 8 -bootclasspath "$jar" -d classes android/MainActivity.java
jar cf classes.jar -C classes .
"$tools/d8" --min-api 26 --lib "$jar" --output dex classes.jar
(cd dex && zip -q ../base.apk classes.dex)
"$tools/zipalign" -f 4 base.apk SlideStill-unsigned.apk
"$tools/aapt" dump badging SlideStill-unsigned.apk | head -n 16 || true
