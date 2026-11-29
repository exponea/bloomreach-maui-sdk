#!/usr/bin/env bash
# Release steps of the Bitrise `release` workflow, runnable locally. Everything that changes something outside the
# checkout (tag push, mirror push, GitHub release) only prints what it would do unless RELEASE_PUBLISH=true, and the
# checks that only matter for a real release are warnings then. The NuGet push is scripts/publish-nuget.sh.
#
# Usage: scripts/release.sh check|tag|mirror|github-release
#   check           the version in Directory.Build.props matches its copies, the release notes and PackageReleaseNotes
#                   and is not on NuGet.org yet; a publishing run must be on master with a clean tree, have
#                   NUGET_API_KEY set and the two GitHub tokens with the access the later steps need (asked from
#                   GitHub with a GET, nothing is written). Prints the version and hands it to the next Bitrise steps
#                   as SDK_VERSION.
#   tag             tag HEAD with the version and push the tag to origin
#   mirror          push HEAD to main of the public repository (fast-forward only, no force)
#   github-release  create the GitHub release on the public repository with publish_github.js of sdk-release-scripts
#
# Publishing authenticates like the React Native release: GIT_HTTP_PASSWORD, the one-time token of the Bitrise GitHub
# App that bitrise.io sets in every build (on a developer Mac: a token that can push here and read the private
# sdk-release-scripts), goes into ~/.netrc for the tag push and the clone of sdk-release-scripts; GITHUB_TOKEN, the
# Bitrise secret with a token of the release bot (GITHUB_USER, default mobile-sdk-bot), pushes to the public repository
# and creates the GitHub release there. RELEASE_TITLE names the GitHub release (default "Version <version>").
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

# git over https to github.com (the tag push, the clone of sdk-release-scripts) authenticates with GIT_HTTP_PASSWORD
# through ~/.netrc; the login is a placeholder for a GitHub App token
git_auth() {
  [ -n "${GIT_HTTP_PASSWORD:-}" ] || die "GIT_HTTP_PASSWORD is not set"
  if ! grep -qs '^machine github.com' "$HOME/.netrc"; then
    (umask 077; printf 'machine github.com\nlogin %s\npassword %s\n' "$GITHUB_USER" "$GIT_HTTP_PASSWORD" \
      >> "$HOME/.netrc")
  fi
}

# owner/name of the origin repository, from its ssh or https URL
origin_repo() {
  git remote get-url origin | sed -E 's#^.*github\.com[:/]##; s#\.git$##'
}

# git with GIT_HTTP_PASSWORD as the https credential for the checks: no ~/.netrc, no credential helper of the machine
git_with_token() {
  GIT_TERMINAL_PROMPT=0 GITHUB_USER="$GITHUB_USER" GIT_HTTP_PASSWORD="$GIT_HTTP_PASSWORD" \
    git -c credential.helper= \
      -c 'credential.helper=!f() { echo "username=$GITHUB_USER"; echo "password=$GIT_HTTP_PASSWORD"; }; f' "$@"
}

# fail unless GitHub accepts GITHUB_TOKEN; sets GITHUB_ACCOUNT to the account it belongs to
github_token_account() {
  local answer code
  answer="$(curl -s -w '\n%{http_code}' -H "Authorization: token $GITHUB_TOKEN" https://api.github.com/user || true)"
  code="${answer##*$'\n'}"
  case "$code" in
    200) GITHUB_ACCOUNT="$(awk -F'"' '/^ *"login": "/ { print $4; exit }' <<<"$answer")" ;;
    401) fail "GitHub rejects GITHUB_TOKEN (HTTP 401)"; return 1 ;;
    *) fail "GitHub did not answer the token check (HTTP $code)"; return 1 ;;
  esac
}

# fail unless GITHUB_ACCOUNT has the access $2 (pull or push) to the repository $1 (owner/name). A GET on the
# repository answers with the permissions of the account and changes nothing. With a fine-grained token the role of
# the account is not the whole story: the token itself must also list the repository with "Contents: read and write".
github_access() {
  local answer code
  answer="$(curl -s -w '\n%{http_code}' -H "Authorization: token $GITHUB_TOKEN" "https://api.github.com/repos/$1" \
    || true)"
  code="${answer##*$'\n'}"
  case "$code" in
    200) ;;
    404) fail "$GITHUB_ACCOUNT cannot read $1 with GITHUB_TOKEN"; return ;;
    *) fail "GitHub did not answer the access check for $1 (HTTP $code)"; return ;;
  esac
  # only the first "permissions" block is the one of the repository itself (a fork also lists those of its parent)
  awk -v p="$2" '/"permissions": \{/ { f = 1 } f && $0 ~ "\"" p "\": *true" { ok = 1 } f && /\}/ { exit }
    END { exit !ok }' <<<"$answer" || fail "$GITHUB_ACCOUNT has no $2 access to $1 with GITHUB_TOKEN"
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
  # the tag push and the clone of sdk-release-scripts authenticate with GIT_HTTP_PASSWORD through ~/.netrc, the
  # mirror push and the GitHub release with GITHUB_TOKEN; a dry run tries none of that, so both tokens are checked
  # here, before anything is pushed (a token that cannot would otherwise fail after the tag, or after the NuGet push)
  if [ -n "${GIT_HTTP_PASSWORD:-}" ]; then
    # the same git operations as later, without their effect: a push --dry-run asks GitHub for write access and
    # sends nothing, ls-remote reads one ref (a GitHub App token cannot answer the account query of the API)
    local repo out; repo="$(origin_repo)"
    if out="$(git_with_token push --dry-run "https://github.com/$repo.git" HEAD:refs/tags/release-check-dry-run \
        2>&1)"; then
      echo "== GIT_HTTP_PASSWORD can push to $repo"
    else
      fail "GIT_HTTP_PASSWORD cannot push to $repo: ${out##*$'\n'}"
    fi
    if out="$(git_with_token ls-remote --exit-code "https://github.com/$RELEASE_SCRIPTS_REPO.git" HEAD 2>&1)"; then
      echo "== GIT_HTTP_PASSWORD can read $RELEASE_SCRIPTS_REPO"
    else
      fail "GIT_HTTP_PASSWORD cannot read $RELEASE_SCRIPTS_REPO: ${out##*$'\n'}"
    fi
  else
    fail "GIT_HTTP_PASSWORD is not set (bitrise.io sets it in every build; locally a token that can push here" \
      "and read $RELEASE_SCRIPTS_REPO)"
  fi
  if [ -n "${GITHUB_TOKEN:-}" ]; then
    if github_token_account; then
      echo "== GITHUB_TOKEN belongs to $GITHUB_ACCOUNT"
      github_access "$PUBLIC_REPO" push
    fi
  else
    fail "GITHUB_TOKEN is not set (a token of $GITHUB_USER that can push to $PUBLIC_REPO)"
  fi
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
  echo "== mirror $(git rev-parse --short HEAD) to $PUBLIC_REPO main"
  if [ "$PUBLISH" != true ]; then
    run git push "https://github.com/$PUBLIC_REPO.git" "HEAD:refs/heads/main"
    return
  fi
  [ -n "${GITHUB_TOKEN:-}" ] || die "GITHUB_TOKEN is not set"
  # the token travels in the URL, as in the React Native release, so this push uses neither ~/.netrc nor the Bitrise
  # GitHub App that cloned the checkout (it may not push workflow files); the echoed command leaves the token out
  echo "+ git push https://x-access-token:...@github.com/$PUBLIC_REPO.git HEAD:refs/heads/main"
  git push "https://x-access-token:$GITHUB_TOKEN@github.com/$PUBLIC_REPO.git" "HEAD:refs/heads/main"
}

cmd_github_release() {
  local v; v="$(version)"
  local title="${RELEASE_TITLE:-Version $v}"
  git tag --points-at HEAD | grep -qx "$v" || fail "HEAD is not tagged $v (run 'make release-tag' first)"
  if [ "$PUBLISH" != true ]; then
    echo "dry-run: GitHub release \"$title\" for tag $v on $PUBLIC_REPO (publish_github.js maui from $RELEASE_SCRIPTS_REPO)"
    return
  fi
  [ -n "${GITHUB_TOKEN:-}" ] || die "GITHUB_TOKEN is not set"
  # the clone of the private sdk-release-scripts authenticates through ~/.netrc, the release itself with GITHUB_TOKEN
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
