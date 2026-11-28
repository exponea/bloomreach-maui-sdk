#!/usr/bin/env bash
# Lints the three code bases, the same checks as the Lint GitHub workflow and the Bitrise lint workflow:
#   C#      dotnet format (whitespace, every .cs file) and a warnings-as-errors build of the shared SDK code and tests
#           (Roslyn analyzers + .editorconfig code style, see Directory.Build.props)
#   Kotlin  ktlint through Gradle (BloomreachSDKMauiAndroid)
#   Swift   SwiftLint in strict mode (BloomreachSDKMauiIOS/.swiftlint.yml)
#
# Usage: scripts/lint.sh [--fix]     --fix applies dotnet format and ktlintFormat instead of checking
set -euo pipefail
cd "$(dirname "$0")/.."
. scripts/env.sh

FIX=0
[ "${1:-}" = "--fix" ] && FIX=1

echo "== C#"
if [ "$FIX" = 1 ]; then
  dotnet format whitespace --folder --exclude '**/obj/**' --exclude '**/bin/**'
  dotnet format ExampleApp.sln --exclude '**/obj/**'
else
  dotnet format whitespace --folder --verify-no-changes --exclude '**/obj/**' --exclude '**/bin/**'
  # --no-incremental: an up-to-date build skips the analyzers, so a cached test build would hide their errors
  dotnet build BloomreachTests -warnaserror --no-incremental
fi

echo "== Kotlin"
if [ "$FIX" = 1 ]; then
  (cd BloomreachSDKMauiAndroid && ./gradlew --no-daemon -q :lib:ktlintFormat)
else
  (cd BloomreachSDKMauiAndroid && ./gradlew --no-daemon -q :lib:ktlintCheck)
fi

echo "== Swift"
if command -v swiftlint >/dev/null 2>&1; then
  (cd BloomreachSDKMauiIOS && swiftlint lint --strict --quiet)
else
  echo "swiftlint not installed (brew install swiftlint), skipping" >&2
  [ "${CI:-}" != "true" ] || exit 1
fi
echo "lint ok"
