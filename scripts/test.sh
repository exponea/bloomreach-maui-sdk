#!/usr/bin/env bash
# Runs the unit tests of the three code bases.
#   dotnet   BloomreachTests (NUnit, the C# API against a recorded method channel); TRX in artifacts/test-results
#   android  Kotlin wrapper tests (JUnit + Robolectric) in BloomreachSDKMauiAndroid
#   ios      Swift wrapper tests (XCTest/Quick) in BloomreachSDKMauiIOS on a simulator (IOS_SIMULATOR, default: first
#            available iPhone of the newest iOS runtime, picked by UDID)
# Under the Bitrise CLI (bitrise.yml, `make ci`) the JUnit and xcresult reports are also handed to the Test Reports
# add-on through BITRISE_TEST_RESULT_DIR, and artifacts/test-results is zipped into BITRISE_DEPLOY_DIR.
#
# Usage: scripts/test.sh [dotnet|android|ios|all]   (default: all)
set -euo pipefail
cd "$(dirname "$0")/.."
. scripts/env.sh

TARGET="${1:-all}"
RESULTS="$PWD/artifacts/test-results"
mkdir -p "$RESULTS"

export_report() {  # <name> <file or directory>...: one Test Reports entry (JUnit XML files or an .xcresult bundle)
  [ -n "${BITRISE_TEST_RESULT_DIR:-}" ] || return 0
  local dir="$BITRISE_TEST_RESULT_DIR/$1"
  shift
  rm -rf "$dir" && mkdir -p "$dir"
  cp -R "$@" "$dir/"
  printf '{"test-name":"%s"}\n' "$(basename "$dir")" > "$dir/test-info.json"
}

test_dotnet() {
  echo "== dotnet test BloomreachTests"
  dotnet test BloomreachTests --logger "trx;LogFileName=unit.trx" --results-directory "$RESULTS"
}

test_android() {
  echo "== gradle test (BloomreachSDKMauiAndroid)"
  (cd BloomreachSDKMauiAndroid && ./gradlew --no-daemon :lib:testReleaseUnitTest)
  rm -rf "$RESULTS/android" && cp -R BloomreachSDKMauiAndroid/lib/build/test-results/testReleaseUnitTest "$RESULTS/android"
  export_report android-wrapper "$RESULTS"/android/*.xml
}

# The first available iPhone of the newest iOS runtime, as "<udid> <name> (<runtime>)". A destination by name alone
# means that model on the latest runtime, which older models (kept for old runtimes) do not have.
newest_iphone_simulator() {
  xcrun simctl list devices available -j | python3 -I -c '
import json, re, sys
devices = json.load(sys.stdin)["devices"]
runtimes = sorted((k for k in devices if ".iOS-" in k), key=lambda k: [int(x) for x in re.findall(r"\d+", k.split(".iOS-")[1])])
for runtime in reversed(runtimes):
    for d in devices[runtime]:
        if d.get("isAvailable") and d["name"].startswith("iPhone"):
            print(d["udid"], d["name"], "(" + runtime.rsplit(".", 1)[1] + ")"); sys.exit(0)
'
}

test_ios() {
  local dest label
  if [ -n "${IOS_SIMULATOR:-}" ]; then
    case "$IOS_SIMULATOR" in
      *-*-*-*-*) dest="id=$IOS_SIMULATOR" ;;
      *) dest="name=$IOS_SIMULATOR" ;;
    esac
    label="$IOS_SIMULATOR"
  else
    local sim
    sim="$(newest_iphone_simulator)"
    [ -n "$sim" ] || { echo "no iPhone simulator available; set IOS_SIMULATOR to a name or UDID" >&2; exit 1; }
    dest="id=${sim%% *}"
    label="${sim#* }"
  fi
  echo "== xcodebuild test (BloomreachSDKMauiIOS on '$label')"
  rm -rf "$RESULTS/ios.xcresult"
  (cd BloomreachSDKMauiIOS && xcodebuild test \
      -project BloomreachSDKMauiIOS.xcodeproj -scheme BloomreachSDKMauiIOS \
      -destination "platform=iOS Simulator,$dest" \
      -derivedDataPath build/dd-tests -resultBundlePath "$RESULTS/ios.xcresult" \
      CODE_SIGNING_ALLOWED=NO -quiet)
  export_report ios-wrapper "$RESULTS/ios.xcresult"
}

deploy_results() {
  [ -n "${BITRISE_DEPLOY_DIR:-}" ] || return 0
  mkdir -p "$BITRISE_DEPLOY_DIR"
  rm -f "$BITRISE_DEPLOY_DIR/test-results.zip"
  (cd "$(dirname "$RESULTS")" && zip -qry "$BITRISE_DEPLOY_DIR/test-results.zip" "$(basename "$RESULTS")")
}
trap deploy_results EXIT

case "$TARGET" in
  dotnet)  test_dotnet ;;
  android) test_android ;;
  ios)     test_ios ;;
  all)     test_dotnet; test_android; test_ios ;;
  *) echo "usage: $0 [dotnet|android|ios|all]" >&2; exit 2 ;;
esac
