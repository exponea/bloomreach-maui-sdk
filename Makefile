# Entry points for developers and CI; each target runs a script in scripts/ (see CONTRIBUTING.md).
# The scripts find the .NET SDK installed by `make setup` themselves (scripts/env.sh), so no shell setup is needed.

.PHONY: help setup check build build-android build-ios example-android example-ios example-android-release \
        example-ios-release test test-dotnet test-android test-ios lint lint-fix pack publish clean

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

clean: ## remove build output of all projects and the native wrappers
	find . -type d \( -name bin -o -name obj \) -not -path './BloomreachSDKMauiAndroid/*' -prune -exec rm -rf {} +
	rm -rf artifacts BloomreachSDKMauiAndroid/build BloomreachSDKMauiAndroid/lib/build BloomreachSDKMauiIOS/build BloomreachSDKMauiIOS/frameworks
