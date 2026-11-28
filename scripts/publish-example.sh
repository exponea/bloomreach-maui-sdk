#!/usr/bin/env bash
# Builds the example app for testers (Firebase App Distribution, Bitrise artifacts): a signed Release APK (Google
# services; Huawei push is compile-time off, see ExampleApp.csproj) or a signed Release IPA with both notification
# extensions. The version shown on the device is "<SDK version> MAUI" (BloomreachSdkVersion in Directory.Build.props,
# SDK_VERSION overrides it) and the build number is BUILD_NUMBER (default BITRISE_BUILD_NUMBER, else 1).
#
# Usage: scripts/publish-example.sh <android|ios>
#   android  signs with the demo key of the Bloomreach example apps (ExampleApp/Platforms/Android/Exponea.jks) unless
#            EXAMPLE_ANDROID_KEYSTORE, EXAMPLE_ANDROID_KEY_ALIAS, EXAMPLE_ANDROID_KEYSTORE_PASS and EXAMPLE_ANDROID_KEY_PASS
#            name another one; output artifacts/example/com.exponea.sdk.example-Signed.apk (arm64)
#   ios      signs with the identity EXAMPLE_IOS_CODESIGN_KEY (default "Apple Development") and the provisioning profiles
#            EXAMPLE_IOS_PROFILE_APP, EXAMPLE_IOS_PROFILE_SERVICE and EXAMPLE_IOS_PROFILE_CONTENT (names or UUIDs; default:
#            automatic provisioning with your own identity); output artifacts/example/ExampleApp.ipa
# With BITRISE_DEPLOY_DIR set, the artefact is copied there as well.
set -euo pipefail
cd "$(dirname "$0")/.."
. scripts/env.sh

PLATFORM="${1:-}"
case "$PLATFORM" in
  android|ios) ;;
  *) echo "usage: $0 <android|ios>" >&2; exit 2 ;;
esac

VERSION="${SDK_VERSION:-$(sed -nE 's/.*<BloomreachSdkVersion>([0-9]+\.[0-9]+\.[0-9]+)<\/BloomreachSdkVersion>.*/\1/p' Directory.Build.props | head -1)}"
[ -n "$VERSION" ] || { echo "BloomreachSdkVersion not found in Directory.Build.props" >&2; exit 1; }
BUILD_NUMBER="${BUILD_NUMBER:-${BITRISE_BUILD_NUMBER:-1}}"
DISPLAY_VERSION="$VERSION MAUI"
OUT="$PWD/artifacts/example"
mkdir -p "$OUT"

PROJECT=ExampleApp/ExampleApp.csproj
# ExampleApp.csproj turns these two into ApplicationDisplayVersion and ApplicationVersion; passed directly, the display
# version would reach every project and become the (NuGet) version of the SDK and extension projects.
VERSION_ARGS=("-p:ExampleDisplayVersion=$DISPLAY_VERSION" "-p:ExampleBuildNumber=$BUILD_NUMBER")
case "$PLATFORM" in
  android)
    TFM="$DOTNET_TFM-android"
    echo "== dotnet publish $PROJECT -f $TFM -c Release, arm64 (version '$DISPLAY_VERSION', build $BUILD_NUMBER)"
    # Release publishes an .aab by default; testers install the .apk. The runtime identifier goes through a property of
    # ExampleApp.csproj: a global RuntimeIdentifier would also apply to the iOS extension projects during restore.
    dotnet publish "$PROJECT" -f "$TFM" -c Release "${VERSION_ARGS[@]}" -p:AndroidPackageFormats=apk \
      -p:ExampleAndroidRuntimeIdentifiers=android-arm64
    ARTEFACT="ExampleApp/bin/Release/$TFM/publish/com.exponea.sdk.example-Signed.apk"
    ;;
  ios)
    TFM="$DOTNET_TFM-ios"
    RID=ios-arm64
    echo "== dotnet publish $PROJECT -f $TFM -c Release -r $RID (version '$DISPLAY_VERSION', build $BUILD_NUMBER)"
    echo "   identity: ${EXAMPLE_IOS_CODESIGN_KEY:-Apple Development}, profiles: ${EXAMPLE_IOS_PROFILE_APP:-automatic} / ${EXAMPLE_IOS_PROFILE_SERVICE:-automatic} / ${EXAMPLE_IOS_PROFILE_CONTENT:-automatic}"
    dotnet publish "$PROJECT" -f "$TFM" -c Release -r "$RID" "${VERSION_ARGS[@]}" -p:ArchiveOnBuild=true
    ARTEFACT="ExampleApp/bin/Release/$TFM/$RID/publish/ExampleApp.ipa"
    ;;
esac

[ -f "$ARTEFACT" ] || { echo "publish finished but $ARTEFACT is missing" >&2; exit 1; }
cp "$ARTEFACT" "$OUT/"
if [ -n "${BITRISE_DEPLOY_DIR:-}" ]; then
  mkdir -p "$BITRISE_DEPLOY_DIR"
  cp "$ARTEFACT" "$BITRISE_DEPLOY_DIR/"
fi
echo "$OUT/$(basename "$ARTEFACT")"
