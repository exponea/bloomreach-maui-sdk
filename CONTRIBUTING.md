# Contributing

This guide covers the developer workflow: toolchain setup, building the SDK and the example app, tests, linting,
the UI test suites and releasing. Integrators use the [documentation](https://documentation.bloomreach.com/engagement/docs/maui-sdk) instead.

Every step has a `make` target that runs a script in [`scripts/`](scripts); the scripts set up their own
environment ([`scripts/env.sh`](scripts/env.sh)), so they work the same in a shell, in an IDE terminal and in CI.
Run `make help` for the list.

## Repository layout

| Path | Content |
|---|---|
| `BloomreachSDK/` | The public .NET API (`net10.0`, `net10.0-android`, `net10.0-ios`) with the bindings of the Kotlin and Swift wrappers and of the native SDKs compiled in; the one NuGet package `BloomreachSDK` (`Transforms/` holds the Android binding metadata) |
| `BloomreachSDKMauiAndroid/` | Kotlin wrapper around the native Android SDK (Gradle project) and its unit tests |
| `BloomreachSDKMauiIOS/` | Swift wrapper around the native iOS SDK (Xcode project, SwiftPM dependencies) and its unit tests |
| `BloomreachTests/` | NUnit tests of the public .NET API |
| `ExampleApp/` | Example app (with `ExamplePushServiceExtension` and `ExamplePushContentExtension` on iOS) |
| `Documentation/` | Integrator documentation, synced to documentation.bloomreach.com by the ReadMe workflows |
| `scripts/`, `Makefile` | Build, test, lint, pack and publish commands for developers and CI |

## Setup

Prerequisites: macOS with Xcode (the iOS wrapper and binding need it), a JDK 17 or newer, the Android SDK with its
command-line tools (`sdkmanager`) and Homebrew for SwiftLint. Then:

```sh
make setup     # installs the .NET SDK and the workload set pinned in global.json into ~/.dotnet, the Android
               # platform and build-tools the build needs and SwiftLint; checks Xcode and the JDK
make check     # the same checks without installing anything
```

The .NET SDK is installed with Microsoft's official `dotnet-install` script into `DOTNET_ROOT` (default `~/.dotnet`),
without administrator rights, so the same command works on a CI machine. The scripts put it on their `PATH`
themselves; to use `dotnet` directly in your shell, add the two `export` lines `make setup` prints to your shell
profile. `global.json` pins the exact SDK version (`rollForward: latestPatch` accepts a newer patch of the same
feature band) and the workload set (`workloadVersion`), so every machine builds with the same MAUI, Android and iOS
SDK packs; bump both there when updating .NET. The Android packages `make setup` installs are the `compileSdk`
platform of the Kotlin wrapper (`BloomreachSDKMauiAndroid/lib/build.gradle`) and the build-tools version the
installed .NET Android SDK defaults to.

Package sources are fixed to NuGet.org in `nuget.config`. The Android and Java locations come from `ANDROID_HOME`
and `JAVA_HOME` (`scripts/env.sh` derives defaults for a developer Mac).

IDEs: JetBrains Rider and Visual Studio Code with the .NET MAUI extension open `ExampleApp.sln`; point them at the
SDK in `~/.dotnet` when they do not find it.

## Build

```sh
make build             # SDK for Android and iOS (make build-android / make build-ios for one platform)
make example-android   # example app APK, assemblies embedded: ExampleApp/bin/Debug/net10.0-android/com.exponea.sdk.example-Signed.apk
make example-ios       # example app for the iOS simulator: ExampleApp/bin/Debug/net10.0-ios/iossimulator-arm64/ExampleApp.app
make example-android-release   # signed Release APK for testers: artifacts/example/com.exponea.sdk.example-Signed.apk
make example-ios-release       # signed Release IPA for testers: artifacts/example/ExampleApp.ipa
```

The two `-release` targets (`scripts/publish-example.sh`) build what testers get: version "<SDK version> MAUI",
build number `BUILD_NUMBER` (the build number on CI, default 1). Android is signed with the demo key
`ExampleApp/Platforms/Android/Exponea.jks` the Bloomreach example apps share (every build, so the app links of the
example apps host verify and the push setup of the demo project matches). iOS is signed with your own
`Apple Development` identity and automatic provisioning unless `EXAMPLE_IOS_PROFILE_APP`, `EXAMPLE_IOS_PROFILE_SERVICE`,
`EXAMPLE_IOS_PROFILE_CONTENT` and `EXAMPLE_IOS_CODESIGN_KEY` name the provisioning profiles and the identity, as CI
does with the profiles of the SDK team (`ExampleApp.csproj` and the two extension projects read them).

The first build of a platform also builds its native wrapper, and later builds rebuild it only when its sources
changed (the targets `BuildNativeAndroidWrapper` and `BuildNativeIOSWrapper` in `BloomreachSDK.csproj`):

- Android: `./gradlew :lib:assembleRelease` in `BloomreachSDKMauiAndroid` produces `lib/build/outputs/aar/lib-release.aar`.
  The native Android SDK and its dependencies are resolved on the .NET side (`AndroidMavenLibrary` and `Xamarin.*`
  packages in the Android item groups of `BloomreachSDK.csproj`), so keep those in step when the native SDK version changes.
- iOS: `BloomreachSDKMauiIOS/buildFramework.sh` archives the wrapper for devices and simulators with `xcodebuild` and
  creates `frameworks/BloomreachSDKMauiIOS.xcframework`, with the native iOS SDK (SwiftPM) linked statically. After a
  change of the Swift API, run it with `--sharpie` and merge the generated definitions into `MauiApiDef/ApiDefinitions.cs`.

To run the example app on a connected device or a running emulator / simulator, use the `Run` target of the .NET
build, for example `dotnet build ExampleApp/ExampleApp.csproj -f net10.0-android -t:Run`. See
[Documentation/example-app.md](Documentation/example-app.md) for the app itself and its local configuration files
(Firebase, Huawei, signing), which are not committed.

Smaller Android APK: the Debug APK contains the arm64 and x86_64 runtimes (about 100 MB). For an emulator or device
with little free storage, build one runtime only, which halves it:
`dotnet build ExampleApp/ExampleApp.csproj -f net10.0-android -c Debug -r android-arm64 -p:EmbedAssembliesIntoApk=true`
(output in `ExampleApp/bin/Debug/net10.0-android/android-arm64/`).

Xcode version: each Microsoft.iOS workload is built against one iOS SDK and reports `MT0180` when the installed Xcode
is older (the message names the SDK it wants). `make example-ios` builds for the simulator anyway by passing
`ValidateXcodeVersion=false` and `MtouchLink=SdkOnly` (link framework SDKs only); device builds and the Swift
wrapper build (`xcodebuild`) are unaffected. Upgrade Xcode to drop the workaround.

## Tests

```sh
make test            # all three suites
make test-dotnet     # NUnit tests in BloomreachTests, TRX report in artifacts/test-results/unit.trx
make test-android    # Kotlin wrapper tests (JUnit, Robolectric), JUnit XML in artifacts/test-results/android
make test-ios        # Swift wrapper tests (XCTest, Quick/Nimble) on a simulator (IOS_SIMULATOR to pick one),
                     # result bundle in artifacts/test-results/ios.xcresult
```

The .NET tests run the public API against a recorded method channel (`BloomreachTests/MethodInvokeCollector.cs`)
instead of a platform: a test registers the native answer for a method name, calls the API and verifies the method
name and the JSON input that reached the channel, or emits further native results to a registered callback.
No test talks to the network. Every behavior change or bug fix comes with a test that fails without it.

The Kotlin and Swift tests cover the wrappers with the native SDKs mocked (MockK, a fake Exponea instance).

Set `DOTNET_ROLL_FORWARD=Major` if you run `dotnet test` with only a newer runtime installed.

## Linting

```sh
make lint        # check
make lint-fix    # apply dotnet format and ktlintFormat
```

The C# projects use the Roslyn analyzers (`AnalysisLevel` in `Directory.Build.props`) and the code style in
`.editorconfig`; both report as build warnings, and the lint job builds the shared SDK code and tests with
warnings as errors. Keep the build free of warnings.

The Kotlin wrapper is linted with [ktlint](https://pinterest.github.io/ktlint/) (Android Studio style, rules in
`.editorconfig`) through Gradle. The Swift wrapper is linted with [SwiftLint](https://github.com/realm/SwiftLint)
(`BloomreachSDKMauiIOS/.swiftlint.yml`); its Xcode build runs it as well when `swiftlint` is installed.

CI runs the same checks on every pull request and on `develop` / `master`.

## UI tests

The example app exposes the automation IDs shared by all Bloomreach example apps (`ExampleApp/AutomationIds.cs`),
so Bloomreach's cross-platform mobile UI test suites (Appium + Robot Framework) drive it like the native, Flutter and
React Native example apps. The suites are not part of this repository; they build the app the same way as
`make example-android` (assemblies embedded, as a wiped app data directory needs them) and `make example-ios`. Keep
the IDs in `AutomationIds.cs` stable and give new controls an ID from the same catalogue.

## Release

Releases are made by the Bloomreach SDK team from `master`. The version is `BloomreachSdkVersion` in
`Directory.Build.props`, with the copies the native SDKs report in `BloomreachSDK/Properties/AssemblyInfo.cs` and
`BloomreachSDKMauiIOS/BloomreachSDKMauiIOS/BloomreachSdkIOS.swift`; the release notes are the newest block of
`Documentation/release-notes.md` and `PackageReleaseNotes` in `BloomreachSDK/BloomreachSDK.csproj` (shown on
NuGet.org). A change merged into `develop` adds its notes under the `#### Unreleased` heading of the next version.
`make pack` builds the NuGet packages into `artifacts/nuget` and `make publish` pushes them to NuGet.org (needs
`NUGET_API_KEY`; `scripts/publish-nuget.sh --dry-run` only lists them). The tag, the mirror to the public repository
and the GitHub release are made by the team's release tooling outside this repository.

## CI

CI builds every pull request and every push to `develop` and `master` with the same `make` targets as this guide
(`make setup lint test example-android example-ios`), so a green local run is a green CI run. The CI configuration is
not part of this repository; the steps it runs are all `make` targets, and the scripts read `CI_ARTIFACTS_DIR`,
`CI_TEST_RESULTS_DIR` and `BUILD_NUMBER` when CI sets them (artifacts, test reports and the build number).
