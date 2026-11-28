#!/usr/bin/env bash
# Creates the NuGet package BloomreachSDK (the Android and iOS bindings are inside it) into artifacts/nuget. The version comes from BloomreachSdkVersion in Directory.Build.props;
# SDK_VERSION overrides it (CI builds of a release branch). Runs on macOS only (the iOS binding needs Xcode).
#
# Usage: scripts/pack.sh [-c Release|Debug]   (default: Release)
set -euo pipefail
cd "$(dirname "$0")/.."
. scripts/env.sh

CONFIG=Release
while [ $# -gt 0 ]; do
  case "$1" in
    -c|--configuration) CONFIG="$2"; shift ;;
    *) echo "usage: $0 [-c Release|Debug]" >&2; exit 2 ;;
  esac
  shift
done
OUT="$PWD/artifacts/nuget"
rm -rf "$OUT" && mkdir -p "$OUT"
VERSION_ARG=()
[ -n "${SDK_VERSION:-}" ] && VERSION_ARG=("-p:BloomreachSdkVersion=$SDK_VERSION")

for project in BloomreachSDK/BloomreachSDK.csproj; do
  echo "== dotnet pack $project -c $CONFIG ${VERSION_ARG[*]:-}"
  # ${arr[@]+"${arr[@]}"} expands an empty array safely under set -u in bash 3.2 (macOS /bin/bash)
  dotnet pack "$project" -c "$CONFIG" -o "$OUT" ${VERSION_ARG[@]+"${VERSION_ARG[@]}"}
done
echo "== packages"
ls -la "$OUT"/*.nupkg
