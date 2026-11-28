#!/usr/bin/env bash
# Runs the Bloomreach mobile UI test suites (test-hub, Appium + Robot Framework) against this checkout's example app.
# test-hub is a separate internal repository; its MAUI runner (local_runners/maui/run.py) builds the example app with
# dotnet, starts Appium when needed and drives the configured emulator (ANDROID_DEVICE_NAME) or simulator (IOS_UDID).
#
# Usage: scripts/testhub.sh <android|ios> [runner options]
#   runner options: --smoke (tests tagged smoke-quick), --skip-build (reuse the last build), --suite "<name>" (repeatable)
# Environment: TEST_HUB_DIR  path to a test-hub checkout that contains local_runners/maui (default: ../test-hub)
set -euo pipefail
cd "$(dirname "$0")/.."
. scripts/env.sh

PLATFORM="${1:-}"
case "$PLATFORM" in android|ios) shift ;; *) echo "usage: $0 <android|ios> [--smoke] [--skip-build] [--suite NAME]" >&2; exit 2 ;; esac
TEST_HUB_DIR="${TEST_HUB_DIR:-$PWD/../test-hub}"
RUNNER="$TEST_HUB_DIR/local_runners/maui/run.py"
[ -f "$RUNNER" ] || { echo "MAUI runner not found at $RUNNER; set TEST_HUB_DIR to a test-hub checkout with the MAUI variant" >&2; exit 1; }
command -v uv >/dev/null 2>&1 || { echo "uv is required (brew install uv)" >&2; exit 1; }

echo "== test-hub $PLATFORM ($TEST_HUB_DIR) against $PWD $*"
cd "$TEST_HUB_DIR"
exec uv run --group mobile python local_runners/maui/run.py "$PLATFORM" --sdk-root "$OLDPWD" "$@"
