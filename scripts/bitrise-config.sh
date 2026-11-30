#!/usr/bin/env bash
# The Bitrise configuration of this repository lives on bitrise.io (Workflow Editor > Configuration YAML), not in
# the repository, so the public mirror shows nothing of the build infrastructure. This script moves it between
# bitrise.io and a local file: `make ci` runs the workflows from that file with the Bitrise CLI.
#
# Usage: scripts/bitrise-config.sh download|diff|upload [--yes]
#   download  write the configuration of the project to BITRISE_CONFIG (default .bitrise/bitrise.yml, git-ignored)
#   diff      show how BITRISE_CONFIG differs from the configuration on bitrise.io
#   upload    validate BITRISE_CONFIG and make it the configuration on bitrise.io (asks first; --yes skips the question)
# Environment: BITRISE_TOKEN     a personal access token of bitrise.io (Account settings > Personal access tokens)
#              BITRISE_APP_SLUG  the slug of the Bitrise project (the id in the project's URL on bitrise.io)
#              BITRISE_CONFIG    the local file (default .bitrise/bitrise.yml)
set -euo pipefail
cd "$(dirname "$0")/.."

CONFIG="${BITRISE_CONFIG:-.bitrise/bitrise.yml}"

die() { echo "error: $*" >&2; exit 1; }
need() {
  [ -n "${BITRISE_TOKEN:-}" ] || die "BITRISE_TOKEN is not set (a personal access token of bitrise.io)"
  [ -n "${BITRISE_APP_SLUG:-}" ] || die "BITRISE_APP_SLUG is not set (the slug of the project on bitrise.io)"
}
# the configuration endpoint of the Bitrise API; extra curl options first
api() { curl -sSf -H "Authorization: $BITRISE_TOKEN" "$@" "https://api.bitrise.io/v0.1/apps/$BITRISE_APP_SLUG/bitrise.yml"; }

case "${1:-}" in
  download)
    need
    mkdir -p "$(dirname "$CONFIG")"
    api -o "$CONFIG"
    echo "== configuration of $BITRISE_APP_SLUG written to $CONFIG"
    ;;
  diff)
    need
    [ -f "$CONFIG" ] || die "$CONFIG does not exist (make ci-download)"
    tmp="$(mktemp)"
    trap 'rm -f "$tmp"' EXIT
    api -o "$tmp"
    if diff -u --label bitrise.io --label "$CONFIG" "$tmp" "$CONFIG"; then
      echo "== $CONFIG equals the configuration on bitrise.io"
    fi
    ;;
  upload)
    need
    [ -f "$CONFIG" ] || die "$CONFIG does not exist"
    bitrise validate --config "$CONFIG"
    if [ "${2:-}" != "--yes" ]; then
      read -r -p "Replace the configuration of project $BITRISE_APP_SLUG on bitrise.io with $CONFIG? [y/N] " answer
      case "$answer" in y|Y) ;; *) die "not uploaded" ;; esac
    fi
    python3 -c 'import json, sys; print(json.dumps({"app_config_datastore_yaml": open(sys.argv[1]).read()}))' \
      "$CONFIG" | api -X POST -H "Content-Type: application/json" --data-binary @- -o /dev/null
    echo "== $CONFIG is now the configuration of $BITRISE_APP_SLUG on bitrise.io"
    ;;
  *) echo "usage: $0 download|diff|upload [--yes]" >&2; exit 2 ;;
esac
