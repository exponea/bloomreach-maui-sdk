#!/usr/bin/env bash
# Builds the example app the way the UI test suites (test-hub) and CI consume it.
#   android: APK with the assemblies embedded (the suites wipe app data with `pm clear`, which would delete
#            fast-deployed assemblies); output ExampleApp/bin/<Config>/net10.0-android/com.exponea.sdk.example-Signed.apk
#   ios:     simulator build (arm64), no signing; output ExampleApp/bin/<Config>/net10.0-ios/iossimulator-arm64/ExampleApp.app
#            --device builds for a device instead (needs an Apple Development identity and provisioning profile)
#
# Usage: scripts/build-example.sh <android|ios> [-c Debug|Release] [--device]
# The artefact path is printed last; with BITRISE_DEPLOY_DIR set, the artefact is copied there as well.
set -euo pipefail
cd "$(dirname "$0")/.."
. scripts/env.sh

PLATFORM=""
CONFIG=Debug
DEVICE=0
while [ $# -gt 0 ]; do
  case "$1" in
    android|ios) PLATFORM="$1" ;;
    -c|--configuration) CONFIG="$2"; shift ;;
    --device) DEVICE=1 ;;
    *) echo "usage: $0 <android|ios> [-c Debug|Release] [--device]" >&2; exit 2 ;;
  esac
  shift
done
[ -n "$PLATFORM" ] || { echo "usage: $0 <android|ios> [-c Debug|Release] [--device]" >&2; exit 2; }

PROJECT=ExampleApp/ExampleApp.csproj
case "$PLATFORM" in
  android)
    TFM="$DOTNET_TFM-android"
    echo "== dotnet build $PROJECT -f $TFM -c $CONFIG (assemblies embedded)"
    dotnet build "$PROJECT" -f "$TFM" -c "$CONFIG" -p:EmbedAssembliesIntoApk=true
    ARTEFACT="ExampleApp/bin/$CONFIG/$TFM/com.exponea.sdk.example-Signed.apk"
    ;;
  ios)
    TFM="$DOTNET_TFM-ios"
    if [ "$DEVICE" = 1 ]; then
      RID=ios-arm64
      echo "== dotnet build $PROJECT -f $TFM -c $CONFIG -r $RID (device)"
      dotnet build "$PROJECT" -f "$TFM" -c "$CONFIG" -r "$RID"
    else
      RID=iossimulator-arm64
      # ValidateXcodeVersion=false and MtouchLink=SdkOnly let an Xcode older than the one the Microsoft.iOS workload
      # was built against produce a simulator build (the "don't link" default needs that SDK's headers, MT0180).
      echo "== dotnet build $PROJECT -f $TFM -c $CONFIG -r $RID (simulator)"
      dotnet build "$PROJECT" -f "$TFM" -c "$CONFIG" -r "$RID" -p:ValidateXcodeVersion=false -p:MtouchLink=SdkOnly
    fi
    ARTEFACT="ExampleApp/bin/$CONFIG/$TFM/$RID/ExampleApp.app"
    ;;
esac

[ -e "$ARTEFACT" ] || { echo "build finished but $ARTEFACT is missing" >&2; exit 1; }
if [ -n "${BITRISE_DEPLOY_DIR:-}" ]; then
  mkdir -p "$BITRISE_DEPLOY_DIR"
  if [ -d "$ARTEFACT" ]; then
    (cd "$(dirname "$ARTEFACT")" && zip -qry "$BITRISE_DEPLOY_DIR/$(basename "$ARTEFACT").zip" "$(basename "$ARTEFACT")")
  else
    cp "$ARTEFACT" "$BITRISE_DEPLOY_DIR/"
  fi
fi
echo "$ARTEFACT"
