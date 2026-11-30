# Entry points for developers and CI; each target runs a script in scripts/ (see CONTRIBUTING.md).
# The scripts find the .NET SDK installed by `make setup` themselves (scripts/env.sh), so no shell setup is needed.
# `make ci` runs a Bitrise workflow with the Bitrise CLI, the same steps as a build on bitrise.io, from a local copy of
# the configuration (BITRISE_CONFIG, fetched with `make ci-download`); the configuration itself lives on bitrise.io.

WORKFLOW ?= primary
# the versioned copy of the configuration when this checkout sits next to it (../ci/maui-sdk in the SDK workspace),
# otherwise the git-ignored copy that `make ci-download` fetches from bitrise.io
BITRISE_CONFIG ?= $(firstword $(wildcard ../ci/maui-sdk/bitrise.yml) .bitrise/bitrise.yml)
export BITRISE_CONFIG

.PHONY: help setup check build build-android build-ios example-android example-ios example-android-release \
        example-ios-release test test-dotnet test-android test-ios \
        lint lint-fix pack publish release-check release-tag release-mirror release-github testhub-android testhub-ios \
        ci ci-download ci-diff ci-upload ci-validate clean

help: ## list the targets
	@grep -E '^[a-z-]+:.*## ' $(MAKEFILE_LIST) | awk -F ':.*## ' '{ printf "  %-18s %s\n", $$1, $$2 }'

setup: ## install or verify the toolchain (.NET SDK, MAUI workloads, Xcode, JDK, Android SDK, SwiftLint)
	scripts/setup.sh
check: ## verify the toolchain without installing anything
	scripts/setup.sh --check

build: ## build the SDK for Android and iOS (builds the native wrappers when their sources changed)
	scripts/build.sh all
build-android: ## build the SDK for Android only
	scripts/build.sh android
build-ios: ## build the SDK for iOS only
	scripts/build.sh ios

example-android: ## build the example app APK (assemblies embedded, as the UI tests need it)
	scripts/build-example.sh android
example-ios: ## build the example app for the iOS simulator
	scripts/build-example.sh ios
example-android-release: ## signed Release APK of the example app for testers (artifacts/example)
	scripts/publish-example.sh android
example-ios-release: ## signed Release IPA of the example app for testers (artifacts/example; needs an Apple identity)
	scripts/publish-example.sh ios

test: ## run all unit tests (C#, Kotlin wrapper, Swift wrapper)
	scripts/test.sh all
test-dotnet: ## run the C# unit tests (BloomreachTests)
	scripts/test.sh dotnet
test-android: ## run the Kotlin wrapper unit tests
	scripts/test.sh android
test-ios: ## run the Swift wrapper unit tests on a simulator
	scripts/test.sh ios

lint: ## check formatting and analyzers (C#), ktlint (Kotlin) and SwiftLint (Swift)
	scripts/lint.sh
lint-fix: ## apply dotnet format and ktlintFormat
	scripts/lint.sh --fix

pack: ## create the NuGet packages in artifacts/nuget (SDK_VERSION overrides the version)
	scripts/pack.sh
publish: ## push artifacts/nuget/*.nupkg to NuGet.org (needs NUGET_API_KEY)
	scripts/publish-nuget.sh
release-check: ## verify the version, release notes, NuGet.org and GitHub access before a release (prints the version)
	scripts/release.sh check
release-tag: ## tag HEAD with the version and push the tag (dry run unless RELEASE_PUBLISH=true)
	scripts/release.sh tag
release-mirror: ## push HEAD to main of the public repository (dry run unless RELEASE_PUBLISH=true)
	scripts/release.sh mirror
release-github: ## create the GitHub release on the public repository (dry run unless RELEASE_PUBLISH=true)
	scripts/release.sh github-release

testhub-android: ## run the test-hub UI suites on the Android emulator (TEST_HUB_DIR, ARGS="--smoke")
	scripts/testhub.sh android $(ARGS)
testhub-ios: ## run the test-hub UI suites on the iOS simulator (TEST_HUB_DIR, ARGS="--smoke")
	scripts/testhub.sh ios $(ARGS)

ci: ## run a Bitrise workflow locally from BITRISE_CONFIG (WORKFLOW=primary|lint|test|example_apps|example_app_builds|example_app_distribution|check_commits|release)
	bitrise run --config "$(BITRISE_CONFIG)" $(WORKFLOW)
ci-download: ## fetch the Bitrise configuration of the project into BITRISE_CONFIG (BITRISE_TOKEN, BITRISE_APP_SLUG)
	scripts/bitrise-config.sh download
ci-diff: ## compare BITRISE_CONFIG with the configuration on bitrise.io
	scripts/bitrise-config.sh diff
ci-upload: ## make BITRISE_CONFIG the configuration on bitrise.io (validates and asks first)
	scripts/bitrise-config.sh upload
ci-validate: ## validate BITRISE_CONFIG with the Bitrise CLI
	bitrise validate --config "$(BITRISE_CONFIG)"

clean: ## remove build output of all projects and the native wrappers
	find . -type d \( -name bin -o -name obj \) -not -path './BloomreachSDKMauiAndroid/*' -prune -exec rm -rf {} +
	rm -rf artifacts BloomreachSDKMauiAndroid/build BloomreachSDKMauiAndroid/lib/build BloomreachSDKMauiIOS/build BloomreachSDKMauiIOS/frameworks
