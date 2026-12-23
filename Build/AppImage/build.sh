#!/bin/bash
# Makes dnSpy-net-linux64.AppImage in the current directory from the output of 'build.ps1 linux-x64'
set -euo pipefail

files=$(dirname "$(realpath "$0")")
outdir=$files/../../dnSpy/dnSpy/bin/Release/net10.0/linux-x64
work=$outdir/appimage

rm -rf "$work"
mkdir -p "$work"

appimagetool=$work/appimagetool
runtime=$work/runtime
curl -fsSL -o "$appimagetool" https://github.com/AppImage/appimagetool/releases/download/1.9.1/appimagetool-x86_64.AppImage
curl -fsSL -o "$runtime" https://github.com/AppImage/type2-runtime/releases/download/20251108/runtime-x86_64
sha256sum -c --quiet <<EOF
ed4ce84f0d9caff66f50bcca6ff6f35aae54ce8135408b3fa33abfc3cb384eb0  $appimagetool
2fca8b443c92510f1483a883f60061ad09b46b978b2631c807cd873a47ec260d  $runtime
EOF
chmod +x "$appimagetool"

appdir=$work/AppDir
cp -r "$outdir/publish" "$appdir"
cp "$files/dnSpy.desktop" "$files/dnSpy.png" "$appdir"
# Not a script that sets variables: the programs dnSpy debugs would inherit them
ln -s dnSpy "$appdir/AppRun"

# Without --runtime-file, appimagetool downloads the latest runtime
ARCH=x86_64 "$appimagetool" --appimage-extract-and-run --runtime-file "$runtime" "$appdir" dnSpy-net-linux64.AppImage
