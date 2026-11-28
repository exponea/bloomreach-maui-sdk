#!/usr/bin/env bash
# Pushes the packages in artifacts/nuget (see scripts/pack.sh) to NuGet.org.
# Needs NUGET_API_KEY (a NuGet.org API key scoped to push the Bloomreach packages; a CI secret, never committed).
# NUGET_SOURCE overrides the feed (for example a staging feed). Already published versions are skipped.
#
# Usage: scripts/publish-nuget.sh [--dry-run]     --dry-run lists what would be pushed
set -euo pipefail
cd "$(dirname "$0")/.."
. scripts/env.sh

SOURCE="${NUGET_SOURCE:-https://api.nuget.org/v3/index.json}"
PACKAGES=(artifacts/nuget/*.nupkg)
[ -e "${PACKAGES[0]}" ] || { echo "no packages in artifacts/nuget; run scripts/pack.sh first" >&2; exit 1; }

if [ "${1:-}" = "--dry-run" ]; then
  echo "would push to $SOURCE:"
  printf '  %s\n' "${PACKAGES[@]}"
  exit 0
fi
[ -n "${NUGET_API_KEY:-}" ] || { echo "NUGET_API_KEY is not set" >&2; exit 1; }
for package in "${PACKAGES[@]}"; do
  echo "== dotnet nuget push $package"
  dotnet nuget push "$package" --source "$SOURCE" --api-key "$NUGET_API_KEY" --skip-duplicate
done
