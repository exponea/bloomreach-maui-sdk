#!/bin/bash
# Builds BloomreachSDKMauiIOS.xcframework (device arm64 + simulator arm64/x86_64).
# ExponeaSDK and its dependencies come from Swift Package Manager and are linked statically
# into the wrapper, so the single xcframework is all the .NET binding needs.
#
# Usage: ./buildFramework.sh [--sharpie]
#   --sharpie  also regenerate binding definitions with Objective Sharpie into ./frameworks/sharpie
#              (output must be reviewed and merged into MauiApiDef/ApiDefinitions.cs by hand)
set -euo pipefail
cd "$(dirname "$0")"

PROJECT="BloomreachSDKMauiIOS"
BUILD_DIR="build/xcframework"
OUTPUT_DIR="frameworks"

rm -rf "$BUILD_DIR" "$OUTPUT_DIR/$PROJECT.xcframework"
mkdir -p "$OUTPUT_DIR"

archive () {
  local destination="$1" name="$2"
  echo "Archiving $PROJECT for $destination"
  xcodebuild archive \
    -project "$PROJECT.xcodeproj" \
    -scheme "$PROJECT" \
    -configuration Release \
    -destination "$destination" \
    -archivePath "$BUILD_DIR/$name.xcarchive" \
    -derivedDataPath "$BUILD_DIR/dd" \
    SKIP_INSTALL=NO \
    BUILD_LIBRARY_FOR_DISTRIBUTION=YES \
    -quiet
  test -d "$BUILD_DIR/$name.xcarchive/Products/Library/Frameworks/$PROJECT.framework" \
    || { echo "Archive for $destination failed"; exit 1; }
}

archive "generic/platform=iOS" ios
archive "generic/platform=iOS Simulator" ios-simulator

echo "Creating $PROJECT.xcframework"
xcodebuild -create-xcframework \
  -framework "$BUILD_DIR/ios.xcarchive/Products/Library/Frameworks/$PROJECT.framework" \
  -framework "$BUILD_DIR/ios-simulator.xcarchive/Products/Library/Frameworks/$PROJECT.framework" \
  -output "$OUTPUT_DIR/$PROJECT.xcframework"

for slice in "$OUTPUT_DIR/$PROJECT.xcframework"/*/; do
  [ -f "$slice/$PROJECT.framework/$PROJECT" ] || continue
  echo "$(basename "$slice"): $(lipo -archs "$slice/$PROJECT.framework/$PROJECT")"
  # ExponeaSDK loads its Core Data model from this bundle via Bundle.module; a missing or symlinked
  # bundle crashes the app on Configure ("unable to find bundle named ExponeaSDK_ExponeaSDK").
  bundle="$slice/$PROJECT.framework/ExponeaSDK_ExponeaSDK.bundle"
  if [ -L "$bundle" ] || [ ! -d "$bundle/DatabaseModel.momd" ]; then
    echo "error: $bundle is missing, a symlink, or has no DatabaseModel.momd"; exit 1
  fi
done

if [ "${1:-}" = "--sharpie" ]; then
  HEADER="$OUTPUT_DIR/$PROJECT.xcframework/ios-arm64/$PROJECT.framework/Headers/$PROJECT-Swift.h"
  sharpie bind --sdk=iphoneos --output="$OUTPUT_DIR/sharpie" --namespace="BloomreachSdkNativeiOS" \
    --scope="$(dirname "$HEADER")" "$HEADER"
fi

echo "Done: $OUTPUT_DIR/$PROJECT.xcframework"
