# Contributing

This guide covers the developer workflow: toolchain setup, building the SDK and the example app, tests, and linting.
Integrators use the [documentation](https://documentation.bloomreach.com/engagement/docs/maui-sdk) instead.

Every step has a `make` target that runs a script in [`scripts/`](scripts). The scripts set up their own
environment ([`scripts/env.sh`](scripts/env.sh)), so they work the same in a shell, in an IDE terminal, and in
continuous integration (CI). Run `make help` for the list.

## Repository layout

| Path | Content |
|---|---|
| `BloomreachSDK/` | The public .NET API (`net10.0`, `net10.0-android`, `net10.0-ios`). It includes the bindings for the Kotlin and Swift wrappers and for the compiled-in native SDKs, and it builds the single NuGet package `BloomreachSDK`. `Transforms/` holds the Android binding metadata. |
| `BloomreachSDKMauiAndroid/` | Kotlin wrapper around the native Android SDK (Gradle project) and its unit tests. |
| `BloomreachSDKMauiIOS/` | Swift wrapper around the native iOS SDK (Xcode project, Swift Package Manager (SwiftPM) dependencies) and its unit tests. |
| `BloomreachTests/` | NUnit tests of the public .NET API. |
| `ExampleApp/` | Example app, with `ExamplePushServiceExtension` and `ExamplePushContentExtension` on iOS. |
| `Documentation/` | Integrator documentation. The ReadMe workflows sync it to the documentation site (`documentation.bloomreach.com`). |
| `scripts/`, `Makefile` | Build, test, lint, pack, and publish commands for developers and CI. |

## Set up the toolchain

Install the following first:

- macOS with Xcode (the iOS wrapper and binding need it)
- JDK 17 or newer
- Android SDK with its command-line tools (`sdkmanager`)
- Homebrew, for SwiftLint

Then run:

```sh
make setup     # installs the .NET SDK and the workload set pinned in global.json into ~/.dotnet, the Android
               # platform and build-tools the build needs and SwiftLint; checks Xcode and the JDK
make check     # the same checks without installing anything
```

`make setup` installs the .NET SDK with Microsoft's official `dotnet-install` script into `DOTNET_ROOT` (default
`~/.dotnet`). It needs no administrator rights, so the same command works on a CI machine. The scripts put the SDK
on their `PATH` themselves. To use `dotnet` directly in your shell, add the two `export` lines that `make setup`
prints to your shell profile.

`global.json` pins the exact SDK version (`rollForward: latestPatch` accepts a newer patch of the same feature band)
and the workload set (`workloadVersion`). Every machine then builds with the same MAUI, Android, and iOS SDK packs.
Bump both values in `global.json` when you update .NET.

The Android packages that `make setup` installs are the `compileSdk` platform of the Kotlin wrapper
(`BloomreachSDKMauiAndroid/lib/build.gradle`) and the build-tools version that the installed .NET Android SDK
defaults to.

`nuget.config` fixes the package sources to NuGet.org. The Android and Java locations come from `ANDROID_HOME` and
`JAVA_HOME`, and `scripts/env.sh` derives defaults for a developer Mac.

JetBrains Rider and Visual Studio Code with the .NET MAUI extension open `ExampleApp.sln`. If your IDE doesn't find
the SDK, point it to the SDK in `~/.dotnet`.

## Build the SDK and the example app

```sh
make build             # SDK for Android and iOS (make build-android / make build-ios for one platform)
make example-android   # example app APK, assemblies embedded: ExampleApp/bin/Debug/net10.0-android/com.exponea.sdk.example-Signed.apk
make example-ios       # example app for the iOS simulator: ExampleApp/bin/Debug/net10.0-ios/iossimulator-arm64/ExampleApp.app
make example-android-release   # signed Release APK for testers: artifacts/example/com.exponea.sdk.example-Signed.apk
make example-ios-release       # signed Release IPA for testers: artifacts/example/ExampleApp.ipa
```

The two `-release` targets (`scripts/publish-example.sh`) build what testers get: version `<SDK version> MAUI` and
build number `BUILD_NUMBER` (the build number on CI, default 1).

Android builds are signed with the demo key `ExampleApp/Platforms/Android/Exponea.jks`, which the example apps of
the other SDKs share. The key signs every build, so the app links of the example apps verify against their host and
the push setup of the demo project matches.

iOS builds are signed with your own `Apple Development` identity and automatic provisioning. The exception is when
`EXAMPLE_IOS_PROFILE_APP`, `EXAMPLE_IOS_PROFILE_SERVICE`, `EXAMPLE_IOS_PROFILE_CONTENT`, and
`EXAMPLE_IOS_CODESIGN_KEY` name the provisioning profiles and the identity. CI sets them with the profiles of the SDK
team, and `ExampleApp.csproj` and the two extension projects read them.

The first build of a platform also builds its native wrapper. Later builds rebuild it only when its sources change
(the targets `BuildNativeAndroidWrapper` and `BuildNativeIOSWrapper` in `BloomreachSDK.csproj`):

- Android: `./gradlew :lib:assembleRelease` in `BloomreachSDKMauiAndroid` produces `lib/build/outputs/aar/lib-release.aar`.
  The .NET side resolves the native Android SDK and its dependencies (`AndroidMavenLibrary` and `Xamarin.*`
  packages in the Android item groups of `BloomreachSDK.csproj`), so keep those in step when the native SDK version changes.
- iOS: `BloomreachSDKMauiIOS/buildFramework.sh` archives the wrapper for devices and simulators with `xcodebuild` and
  creates `frameworks/BloomreachSDKMauiIOS.xcframework`, with the native iOS SDK (SwiftPM) linked statically. After you
  change the Swift API, run it with `--sharpie` and merge the generated definitions into `MauiApiDef/ApiDefinitions.cs`.

To run the example app on a connected device or a running emulator or simulator, use the `Run` target of the .NET
build, for example `dotnet build ExampleApp/ExampleApp.csproj -f net10.0-android -t:Run`. For the app itself and its
configuration files (Firebase, Huawei, signing), see the [example app documentation](Documentation/example-app.md).
The Huawei file `agconnect-services.json` isn't committed, so you must supply it locally.

To get a smaller Android APK, build one runtime only. The Debug APK contains the arm64 and x86_64 runtimes (about
100 MB). For an emulator or device with little free storage, a single runtime halves the size:
`dotnet build ExampleApp/ExampleApp.csproj -f net10.0-android -c Debug -r android-arm64 -p:EmbedAssembliesIntoApk=true`
(output in `ExampleApp/bin/Debug/net10.0-android/android-arm64/`).

Each `Microsoft.iOS` workload is built against one iOS SDK. It reports `MT0180` when the installed Xcode is older,
and the message names the SDK it wants. `make example-ios` builds for the simulator anyway by passing
`ValidateXcodeVersion=false` and `MtouchLink=SdkOnly` (link framework SDKs only). Device builds and the Swift
wrapper build (`xcodebuild`) aren't affected. Upgrade Xcode to remove the workaround.

## Run tests

```sh
make test            # all three suites
make test-dotnet     # NUnit tests in BloomreachTests, TRX report in artifacts/test-results/unit.trx
make test-android    # Kotlin wrapper tests (JUnit, Robolectric), JUnit XML in artifacts/test-results/android
make test-ios        # Swift wrapper tests (XCTest, Quick/Nimble) on a simulator (IOS_SIMULATOR to pick one),
                     # result bundle in artifacts/test-results/ios.xcresult
```

The .NET tests run the public API against a recorded method channel (`BloomreachTests/MethodInvokeCollector.cs`)
instead of a platform. A test registers the native answer for a method name, calls the API, and verifies the method
name and the JSON input that reached the channel. A test can also emit further native results to a registered
callback. No test talks to the network. Every behavior change or bug fix comes with a test that fails without it.

The Kotlin and Swift tests cover the wrappers with the native SDKs mocked (MockK, a fake Exponea instance).

Set `DOTNET_ROLL_FORWARD=Major` if you run `dotnet test` with only a newer runtime installed.

## Lint the code

```sh
make lint        # check
make lint-fix    # apply dotnet format and ktlintFormat
```

The C# projects use the Roslyn analyzers (`AnalysisLevel` in `Directory.Build.props`) and the code style in
`.editorconfig`. Both report as build warnings, and the lint job builds the shared SDK code and tests with
warnings as errors. Keep the build free of warnings.

[ktlint](https://ktlint.github.io/) lints the Kotlin wrapper through Gradle (Android Studio style, rules in
`.editorconfig`). [SwiftLint](https://github.com/realm/SwiftLint) lints the Swift wrapper
(`BloomreachSDKMauiIOS/.swiftlint.yml`), and the Xcode build of the wrapper runs it as well when `swiftlint` is
installed.

CI runs the same checks on every pull request and on `develop` and `master`.

## Automation IDs

The views of the example app carry automation IDs (`ExampleApp/AutomationIds.cs`) that UI tests use to find them.
They're the same IDs as in the example apps of the other SDKs. Keep the IDs stable, and give new controls an ID from
the same catalog.

## Version and release notes

The version is `BloomreachSdkVersion` in `Directory.Build.props`. The copies of it that the native SDKs report live in
`BloomreachSDK/Properties/AssemblyInfo.cs` and `BloomreachSDKMauiIOS/BloomreachSDKMauiIOS/BloomreachSdkIOS.swift`.

The release notes live in two places: the newest block of `Documentation/release-notes.md`, and
`PackageReleaseNotes` in `BloomreachSDK/BloomreachSDK.csproj` (shown on NuGet.org). A change merged into `develop`
adds its notes under the `### Unreleased` heading of the next version. `make pack` builds the NuGet package into
`artifacts/nuget`.

## Continuous integration

Continuous integration (CI) builds every pull request and every push to `develop` and `master` with the same `make`
targets as this guide (`make setup lint test example-android example-ios`), so a green local run is a green CI run.
The CI configuration isn't part of this repository. The steps it runs are all `make` targets. The scripts read
`CI_ARTIFACTS_DIR`, `CI_TEST_RESULTS_DIR`, and `BUILD_NUMBER` when CI sets them (artifacts, test reports, and the
build number).
