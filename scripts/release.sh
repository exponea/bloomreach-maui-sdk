#!/usr/bin/env bash
# Release steps of the Bitrise `release` workflow, runnable locally. Everything that changes something outside the
# checkout (tag push, mirror push, GitHub release) only prints what it would do unless RELEASE_PUBLISH=true, and the
# checks that only matter for a real release are warnings then. The NuGet push is scripts/publish-nuget.sh.
#
# Usage: scripts/release.sh check|tag|mirror|github-release
#   check           the version in Directory.Build.props matches its copies, the release notes and PackageReleaseNotes
#                   and is not on NuGet.org yet; a publishing run must be on master with a clean tree and have
#                   NUGET_API_KEY set. Prints the version and hands it to the next Bitrise steps as SDK_VERSION.
#   tag             tag HEAD with the version and push the tag to origin
#   mirror          push HEAD to main of the public repository (fast-forward only, no force)
#   github-release  create the GitHub release on the public repository with publish_github.js of sdk-release-scripts
#
# Publishing needs GITHUB_TOKEN: a token of the release bot (GITHUB_USER, default mobile-sdk-bot) that can push to
# this repository and to the public one. RELEASE_TITLE names the GitHub release (default "Version <version>").
set -euo pipefail
cd "$(dirname "$0")/.."

PUBLIC_REPO="${PUBLIC_REPO:-exponea/bloomreach-maui-sdk}"
RELEASE_SCRIPTS_REPO="${RELEASE_SCRIPTS_REPO:-exponea/sdk-release-scripts}"
GITHUB_USER="${GITHUB_USER:-mobile-sdk-bot}"
PUBLISH="${RELEASE_PUBLISH:-false}"
NUGET_ID=bloomreachsdk
WARNINGS=0

die() { echo "error: $*" >&2; exit 1; }
# a problem that stops a publishing run; a dry run reports it and goes on
fail() { if [ "$PUBLISH" = true ]; then die "$@"; else echo "warning: $*" >&2; WARNINGS=$((WARNINGS + 1)); fi; }
run() { if [ "$PUBLISH" = true ]; then echo "+ $*"; "$@"; else echo "dry-run: $*"; fi; }

version() {
  sed -nE 's/.*<BloomreachSdkVersion>([0-9]+\.[0-9]+\.[0-9]+)<\/BloomreachSdkVersion>.*/\1/p' Directory.Build.props | head -1
}

# git pushes over https to github.com authenticate with the bot's token through ~/.netrc
git_auth() {
  [ -n "${GITHUB_TOKEN:-}" ] || die "GITHUB_TOKEN is not set"
  if ! grep -qs '^machine github.com' "$HOME/.netrc"; then
    (umask 077; printf 'machine github.com\nlogin %s\npassword %s\n' "$GITHUB_USER" "$GITHUB_TOKEN" >> "$HOME/.netrc")
  fi
}

cmd_check() {
  local v; v="$(version)"
  [ -n "$v" ] || die "no <BloomreachSdkVersion> in Directory.Build.props"
  grep -q "\"BloomreachMauiSDKVersion\", Value = \"$v\"" BloomreachSDK/Properties/AssemblyInfo.cs \
    || die "BloomreachSDK/Properties/AssemblyInfo.cs does not report $v"
  grep -q "\"$v\"" BloomreachSDKMauiIOS/BloomreachSDKMauiIOS/BloomreachSdkIOS.swift \
    || die "BloomreachSdkIOS.swift does not report $v"
  grep -q "^## Release Notes for $v\$" Documentation/release-notes.md \
    || fail "Documentation/release-notes.md has no block for $v"
  # the block of this version must carry a date, not the placeholder of a version in development
  awk -v v="$v" '$0 == "## Release Notes for " v { f = 1; next } f && /^## Release Notes for/ { exit } f && /^#### Unreleased/ { found = 1 } END { exit found }' \
    Documentation/release-notes.md || fail "the release notes of $v are still marked Unreleased"
  grep -q "## Release Notes for $v" BloomreachSDK/BloomreachSDK.csproj \
    || fail "PackageReleaseNotes in BloomreachSDK.csproj is not for $v"
  local index code
  index="$(curl -s -w '\n%{http_code}' "https://api.nuget.org/v3-flatcontainer/$NUGET_ID/index.json")"
  code="${index##*$'\n'}"
  case "$code" in
    200) printf '%s' "$index" | grep -q "\"$v\"" && fail "BloomreachSDK $v is already on NuGet.org" ;;
    404) ;;
    *) fail "NuGet.org did not answer the version check (HTTP $code)" ;;
  esac
  local branch; branch="${BITRISE_GIT_BRANCH:-$(git rev-parse --abbrev-ref HEAD)}"
  [ "$branch" = master ] || fail "releases are published from master, this is $branch"
  [ -z "$(git status --porcelain)" ] || fail "the working tree is not clean"
  # the NuGet push runs after the tag and the mirror push, so a missing key has to stop the run here
  [ -n "${NUGET_API_KEY:-}" ] || fail "NUGET_API_KEY is not set (create a 30-day NuGet.org key for this release)"
  if git rev-parse -q --verify "refs/tags/$v^{commit}" >/dev/null \
     && [ "$(git rev-parse "refs/tags/$v^{commit}")" != "$(git rev-parse HEAD)" ]; then
    die "tag $v exists on another commit"
  fi
  if [ "$WARNINGS" -gt 0 ]; then echo "== release $v: dry run, $WARNINGS warning(s) would stop a publishing run"; else echo "== release $v: checks passed"; fi
  echo "$v"
  if command -v envman >/dev/null 2>&1; then envman add --key SDK_VERSION --value "$v"; fi
}

cmd_tag() {
  local v; v="$(version)"
  if git rev-parse -q --verify "refs/tags/$v^{commit}" >/dev/null; then
    [ "$(git rev-parse "refs/tags/$v^{commit}")" = "$(git rev-parse HEAD)" ] || die "tag $v exists on another commit"
    echo "== tag $v is already on HEAD"
  else
    run git tag "$v"
  fi
  [ "$PUBLISH" = true ] && git_auth
  run git push origin "refs/tags/$v"
}

cmd_mirror() {
  [ "$PUBLISH" = true ] && git_auth
  echo "== mirror $(git rev-parse --short HEAD) to $PUBLIC_REPO main"
  run git push "https://github.com/$PUBLIC_REPO.git" "HEAD:refs/heads/main"
}

cmd_github_release() {
  local v; v="$(version)"
  local title="${RELEASE_TITLE:-Version $v}"
  git tag --points-at HEAD | grep -qx "$v" || fail "HEAD is not tagged $v (run 'make release-tag' first)"
  if [ "$PUBLISH" != true ]; then
    echo "dry-run: GitHub release \"$title\" for tag $v on $PUBLIC_REPO (publish_github.js maui from $RELEASE_SCRIPTS_REPO)"
    return
  fi
  git_auth
  # publish_github.js wants the branch to be master; a CI checkout of the master commit may be detached
  [ "$(git rev-parse --abbrev-ref HEAD)" = master ] || git checkout -q -B master
  local dir; dir="$(mktemp -d)"
  git clone -q --depth 1 "https://github.com/$RELEASE_SCRIPTS_REPO.git" "$dir"
  node "$dir/publish_github.js" maui "$PWD" "$GITHUB_TOKEN" "$title"
  rm -rf "$dir"
  # publish_github.js only prints the API answer; make sure the release exists
  curl -sSf -H "Authorization: token $GITHUB_TOKEN" "https://api.github.com/repos/$PUBLIC_REPO/releases/tags/$v" >/dev/null \
    || die "the GitHub release $v was not created on $PUBLIC_REPO"
  echo "== GitHub release $v created on $PUBLIC_REPO"
}

case "${1:-}" in
  check) cmd_check ;;
  tag) cmd_tag ;;
  mirror) cmd_mirror ;;
  github-release) cmd_github_release ;;
  *) echo "usage: $0 check|tag|mirror|github-release" >&2; exit 2 ;;
esac
