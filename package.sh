#!/bin/sh
set -eu
cd "$(dirname "$0")"
out="$PWD/Widgets.Plandalf-1.0.0.zip"
stage=$(mktemp -d)
trap 'rm -rf "$stage"' EXIT
cp uploadedItems.json "$stage/"
for version in 4.80 4.90; do
    dir="$stage/$version/Widgets.Plandalf"
    mkdir -p "$dir"
    if [ "$version" = 4.80 ]; then
        refs="${Nop480Dir:-$PWD/.sandbox/4.80.9}"
    else
        refs="${NopDir:-$PWD/.sandbox/4.90.8}"
    fi
    dotnet build src -c Release --no-incremental -p:NopDir="$refs"
    cp -R src/bin/Release/net9.0/Nop.Plugin.Widgets.Plandalf.dll src/Views src/buy.css src/logo.png LICENSE README.md "$dir/"
    sed "s/\"4\.90\"/\"$version\"/" src/plugin.json >"$dir/plugin.json"
done
(cd "$stage" && zip -qr package.zip uploadedItems.json 4.90 4.80)
mv "$stage/package.zip" "$out"
