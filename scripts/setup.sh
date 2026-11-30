#!/usr/bin/env bash
# Installs or verifies the toolchain for the SDK and the example app. Re-runnable; CI runs it too (the Bitrise workflows),
# so a developer Mac and a build machine end up with the same versions:
#   - .NET SDK: the exact version pinned in global.json, user-local in DOTNET_ROOT (default ~/.dotnet, no sudo),
#     through Microsoft's official dotnet-install script
#   - .NET workloads maui-android and maui-ios from the workload set pinned in global.json (workloadVersion)
#   - Android SDK: the platform the Kotlin wrapper compiles against and the build-tools the .NET Android SDK
#     expects, installed with sdkmanager when missing
#   - checks Xcode and a JDK 17+; installs SwiftLint and the Bitrise CLI with Homebrew when missing
#
# Usage: scripts/setup.sh [--check]
#   --check   only report what is missing, install nothing (exit 1 when something is missing)
# Environment: DOTNET_ROOT, ANDROID_HOME, JAVA_HOME (see scripts/env.sh)
set -euo pipefail
cd "$(dirname "$0")/.."
. scripts/env.sh

CHECK=0
[ "${1:-}" = "--check" ] && CHECK=1
FAILED=0
ok()   { printf '  ok    %s\n' "$*"; }
warn() { printf '  warn  %s\n' "$*"; }
fail() { printf '  FAIL  %s\n' "$*" >&2; FAILED=1; }
global_json() { sed -nE "s/.*\"$1\"[[:space:]]*:[[:space:]]*\"([^\"]+)\".*/\1/p" global.json | head -1; }

SDK_VERSION="$(global_json version)"
WORKLOAD_SET="$(global_json workloadVersion)"
echo "== .NET SDK $SDK_VERSION (global.json)"
installed_sdk() {
  command -v dotnet >/dev/null 2>&1 || return 0
  dotnet --list-sdks 2>/dev/null | awk '{print $1}' | grep -E "^${DOTNET_SDK_CHANNEL//./\\.}\." | sort -V | tail -1
}
INSTALLED="$(installed_sdk || true)"
if [ -n "$INSTALLED" ] && [ "$(printf '%s\n%s\n' "$SDK_VERSION" "$INSTALLED" | sort -V | head -1)" = "$SDK_VERSION" ]; then
  ok ".NET SDK $INSTALLED at $(command -v dotnet)"
elif [ "$CHECK" = 1 ]; then
  fail ".NET SDK $SDK_VERSION not found; run scripts/setup.sh"
else
  echo "  installing .NET SDK $SDK_VERSION into $DOTNET_ROOT"
  TMP="$(mktemp -d)"
  curl -fsSL https://dot.net/v1/dotnet-install.sh -o "$TMP/dotnet-install.sh"
  bash "$TMP/dotnet-install.sh" --version "$SDK_VERSION" --install-dir "$DOTNET_ROOT" --no-path
  rm -rf "$TMP"
  hash -r
  ok ".NET SDK $(installed_sdk) installed"
fi

echo "== .NET workloads (workload set ${WORKLOAD_SET:-not pinned})"
if command -v dotnet >/dev/null 2>&1; then
  # header: "Workload version: X" (no pin), "Using workload version X, which was specified in ..." (pin installed) or
  # "Workload version X, which was specified in ..., was not found" (pin not installed)
  WORKLOADS="$(dotnet workload list 2>&1 || true)"
  CURRENT_SET="$(printf '%s\n' "$WORKLOADS" | sed -nE 's/^(Using workload version|Workload version:?) *([0-9.]+).*/\2/p' | head -1)"
  printf '%s\n' "$WORKLOADS" | grep -q "was not found" && CURRENT_SET=""
  NEEDED=""
  for w in maui-android maui-ios; do
    printf '%s\n' "$WORKLOADS" | grep -qE "^$w " && ok "workload $w" || NEEDED="$NEEDED $w"
  done
  if [ -n "$WORKLOAD_SET" ] && [ "$CURRENT_SET" != "$WORKLOAD_SET" ]; then
    warn "workload set ${CURRENT_SET:-none} installed, global.json pins $WORKLOAD_SET"
    NEEDED=" maui-android maui-ios"
  elif [ -n "$CURRENT_SET" ]; then
    ok "workload set $CURRENT_SET"
  fi
  if [ -n "$NEEDED" ]; then
    if [ "$CHECK" = 1 ]; then
      fail "workloads to install:$NEEDED (dotnet workload install$NEEDED)"
    else
      # with workloadVersion in global.json this installs that workload set
      # shellcheck disable=SC2086
      dotnet workload install $NEEDED
      ok "workloads installed:$NEEDED (workload set $(dotnet workload list 2>&1 | sed -nE 's/^(Using workload version|Workload version:?) *([0-9.]+).*/\2/p' | head -1))"
    fi
  fi
fi

echo "== Xcode"
if [ "$(uname)" = Darwin ] && xcode-select -p >/dev/null 2>&1; then
  ok "$(xcodebuild -version 2>/dev/null | tr '\n' ' ') at $(xcode-select -p)"
else
  fail "Xcode with command line tools is required for the iOS build (xcode-select --install, or select Xcode in Xcode > Settings > Locations)"
fi

echo "== JDK (17 or newer, for the Android wrapper and the Android binding)"
if [ -n "${JAVA_HOME:-}" ] && [ -x "$JAVA_HOME/bin/java" ]; then
  JAVA_VERSION="$("$JAVA_HOME/bin/java" -version 2>&1 | head -1 | sed -E 's/.*"([0-9]+)[^"]*".*/\1/')"
  if [ "${JAVA_VERSION:-0}" -ge 17 ] 2>/dev/null; then ok "JDK $JAVA_VERSION at $JAVA_HOME"; else fail "JDK 17+ required, found $JAVA_VERSION at $JAVA_HOME"; fi
else
  fail "no JDK found; set JAVA_HOME (for example to a Microsoft OpenJDK or Temurin 17)"
fi

echo "== Android SDK ($ANDROID_HOME)"
SDKMANAGER="$(ls "$ANDROID_HOME"/cmdline-tools/latest/bin/sdkmanager "$ANDROID_HOME"/cmdline-tools/*/bin/sdkmanager "$ANDROID_HOME"/tools/bin/sdkmanager 2>/dev/null | head -1 || true)"
android_package() {  # <package> <directory under ANDROID_HOME>: verify, or install with sdkmanager
  if [ -d "$ANDROID_HOME/$2" ]; then
    ok "$1"
  elif [ "$CHECK" = 1 ]; then
    fail "$1 missing: sdkmanager \"$1\""
  elif [ -n "$SDKMANAGER" ]; then
    echo "  installing $1"
    (set +o pipefail; yes 2>/dev/null | "$SDKMANAGER" --install "$1" >/dev/null) && ok "$1 installed" || fail "$1 could not be installed: sdkmanager \"$1\""
  else
    fail "$1 missing and no sdkmanager in $ANDROID_HOME (install the Android command-line tools): sdkmanager \"$1\""
  fi
}
COMPILE_SDK="$(sed -nE 's/^[[:space:]]*compileSdk[[:space:]]+([0-9]+).*/\1/p' BloomreachSDKMauiAndroid/lib/build.gradle | head -1)"
android_package "platforms;android-$COMPILE_SDK" "platforms/android-$COMPILE_SDK"
# the build-tools version the installed .NET Android SDK defaults to (Xamarin.Android.Common.props of the newest pack)
ANDROID_PROPS="$(ls "$DOTNET_ROOT"/packs/Microsoft.Android.Sdk.*/*/tools/Xamarin.Android.Common.props 2>/dev/null | sort -V | tail -1 || true)"
BUILD_TOOLS="$( [ -n "$ANDROID_PROPS" ] && sed -nE 's/.*<AndroidSdkBuildToolsVersion[^>]*>([0-9.]+)<.*/\1/p' "$ANDROID_PROPS" | head -1 || true)"
if [ -n "$BUILD_TOOLS" ]; then
  android_package "build-tools;$BUILD_TOOLS" "build-tools/$BUILD_TOOLS"
elif ls -d "$ANDROID_HOME"/build-tools/*/ >/dev/null 2>&1; then
  ok "build-tools $(ls "$ANDROID_HOME/build-tools" | sort -V | tail -1)"
else
  fail "build-tools missing: sdkmanager \"build-tools;$COMPILE_SDK.0.0\""
fi
[ -x "$ANDROID_HOME/platform-tools/adb" ] && ok "platform-tools (adb)" || warn "platform-tools missing (adb is needed to run the example app on a device)"

echo "== SwiftLint (scripts/lint.sh; the iOS wrapper build also runs it when installed)"
if command -v swiftlint >/dev/null 2>&1; then
  ok "swiftlint $(swiftlint version)"
elif [ "$CHECK" = 0 ] && command -v brew >/dev/null 2>&1; then
  brew install swiftlint >/dev/null && ok "swiftlint $(swiftlint version) installed"
else
  warn "swiftlint not installed (brew install swiftlint)"
fi

echo "== Bitrise CLI (make ci runs the Bitrise workflows locally)"
if command -v bitrise >/dev/null 2>&1; then
  ok "bitrise $(bitrise --version 2>/dev/null | head -1)"
elif [ "$CHECK" = 0 ] && command -v brew >/dev/null 2>&1; then
  brew install bitrise >/dev/null && ok "bitrise $(bitrise --version 2>/dev/null | head -1) installed"
else
  warn "bitrise CLI not installed (brew install bitrise); make ci is unavailable"
fi

echo
if [ "$FAILED" = 1 ]; then
  echo "Setup incomplete, see FAIL lines above." >&2
  exit 1
fi
cat <<MSG
Setup complete. Add the .NET SDK to your shell profile to use 'dotnet' directly (the scripts set it themselves):
  export DOTNET_ROOT="$DOTNET_ROOT"
  export PATH="\$DOTNET_ROOT:\$DOTNET_ROOT/tools:\$PATH"
MSG
