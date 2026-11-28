#!/usr/bin/env bash
# Environment shared by the scripts in this folder. Source it: `. scripts/env.sh`
#
# - DOTNET_ROOT: the .NET SDK installed by scripts/setup.sh (user-local, default ~/.dotnet)
# - DOTNET_TFM:  the target framework prefix of the projects (net10.0), derived from global.json
# - Android SDK and JDK locations, also exported as the MSBuild properties AndroidSdkDirectory / JavaSdkDirectory
#   so `dotnet build` finds them without extra arguments.
# Every variable can be preset in the shell (or as a CI secret/variable) and is then left untouched.

export DOTNET_ROOT="${DOTNET_ROOT:-$HOME/.dotnet}"
export DOTNET_CLI_TELEMETRY_OPTOUT="${DOTNET_CLI_TELEMETRY_OPTOUT:-1}"
export DOTNET_NOLOGO="${DOTNET_NOLOGO:-1}"
export DOTNET_SKIP_FIRST_TIME_EXPERIENCE="${DOTNET_SKIP_FIRST_TIME_EXPERIENCE:-1}"
case ":$PATH:" in
  *":$DOTNET_ROOT:"*) ;;
  *) export PATH="$DOTNET_ROOT:$DOTNET_ROOT/tools:$PATH" ;;
esac

_repo_root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
_sdk_version="$(sed -nE 's/.*"version"[[:space:]]*:[[:space:]]*"([^"]+)".*/\1/p' "$_repo_root/global.json" | head -1)"
export DOTNET_SDK_CHANNEL="${_sdk_version%.*}"      # 10.0.100 -> 10.0
export DOTNET_TFM="net${DOTNET_SDK_CHANNEL}"         # -> net10.0

export ANDROID_HOME="${ANDROID_HOME:-${ANDROID_SDK_ROOT:-$HOME/Library/Android/sdk}}"
export ANDROID_SDK_ROOT="${ANDROID_SDK_ROOT:-$ANDROID_HOME}"
if [ -z "${JAVA_HOME:-}" ]; then
  if [ -x /usr/libexec/java_home ]; then
    JAVA_HOME="$(/usr/libexec/java_home -v 17 2>/dev/null || /usr/libexec/java_home 2>/dev/null || true)"
  fi
  [ -z "$JAVA_HOME" ] && [ -d "$HOME/.sdkman/candidates/java/current" ] && JAVA_HOME="$HOME/.sdkman/candidates/java/current"
  export JAVA_HOME
fi
# MSBuild reads environment variables as properties
export AndroidSdkDirectory="${AndroidSdkDirectory:-$ANDROID_HOME}"
[ -n "${JAVA_HOME:-}" ] && export JavaSdkDirectory="${JavaSdkDirectory:-$JAVA_HOME}"
unset _repo_root _sdk_version
