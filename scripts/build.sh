#!/usr/bin/env bash
# Builds the SDK project BloomreachSDK (the Android and iOS bindings are part of it). The first build of a platform also builds the native
# wrapper: Gradle for BloomreachSDKMauiAndroid, buildFramework.sh (xcodebuild + SwiftPM) for BloomreachSDKMauiIOS;
# later builds rebuild them only when their sources changed.
#
# Usage: scripts/build.sh [android|ios|all] [-c Debug|Release]   (default: all, Debug)
set -euo pipefail
cd "$(dirname "$0")/.."
. scripts/env.sh

PLATFORM=all
CONFIG=Debug
while [ $# -gt 0 ]; do
  case "$1" in
    android|ios|all) PLATFORM="$1" ;;
    -c|--configuration) CONFIG="$2"; shift ;;
    *) echo "usage: $0 [android|ios|all] [-c Debug|Release]" >&2; exit 2 ;;
  esac
  shift
done

build() {
  echo "== dotnet build BloomreachSDK -f $1 -c $CONFIG"
  dotnet build BloomreachSDK/BloomreachSDK.csproj -f "$1" -c "$CONFIG"
}
case "$PLATFORM" in
  android) build "$DOTNET_TFM-android" ;;
  ios)     build "$DOTNET_TFM-ios" ;;
  all)     build "$DOTNET_TFM-android"; build "$DOTNET_TFM-ios" ;;
esac
