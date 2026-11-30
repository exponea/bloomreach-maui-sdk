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
| `scripts/`, `Makefile`, `bitrise.yml` | Build, test, lint, pack and publish commands for developers and CI |

## Setup

Prerequisites: macOS with Xcode (the iOS wrapper and binding need it), a JDK 17 or newer, the Android SDK with its
command-line tools (`sdkmanager`) and Homebrew for SwiftLint and the Bitrise CLI. Then:

```sh
make setup     # installs the .NET SDK and the workload set pinned in global.json into ~/.dotnet, the Android
               # platform and build-tools the build needs, SwiftLint and the Bitrise CLI; checks Xcode and the JDK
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

The two `-release` targets (`scripts/publish-example.sh`) build what testers get through Firebase App Distribution:
version "<SDK version> MAUI", build number `BUILD_NUMBER` (the Bitrise build number on CI). Android is signed with
the demo key `ExampleApp/Platforms/Android/Exponea.jks` the Bloomreach example apps share (every build, so the app
links of the example apps host verify and Firebase knows the certificate). iOS is signed with your own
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

The `Lint` GitHub workflow (`.github/workflows/lint.yml`) and the Bitrise `lint` workflow run the same checks on
pull requests and on `develop` / `master`.

## UI tests

The example app exposes the automation IDs shared by all Bloomreach example apps
(`ExampleApp/AutomationIds.cs`), so Bloomreach's mobile UI test suites (Appium + Robot Framework, repository
`test-hub`) drive it like the native, Flutter and React Native example apps. The suites are not part of this
repository; with a checkout that contains the MAUI runner (`local_runners/maui`):

```sh
export TEST_HUB_DIR=/path/to/test-hub       # default: ../test-hub
make testhub-android ARGS="--smoke"         # tests tagged smoke-quick on the emulator ANDROID_DEVICE_NAME (default emulator-5554)
make testhub-ios ARGS="--smoke"             # on the simulator IOS_UDID
make testhub-android                        # the full suite; ARGS="--skip-build" reuses the last build
```

The runner builds the example app with `dotnet build` (the same way as `make example-*`), starts Appium when
port 4723 is free, and writes the reports to `results/<platform>-maui` in the test-hub checkout. Its README lists
the prerequisites (Appium with the `uiautomator2` and `xcuitest` drivers, `uv`, `direnv`, a booted device and the
`SDK_*` project variables).

## Release

A release is the version in `Directory.Build.props`, tagged `X.Y.Z` on `master`, mirrored to the public repository
`exponea/bloomreach-maui-sdk`, published to NuGet.org as the one package `BloomreachSDK` and announced as a GitHub
release there. The version bump and the release notes come from the `sdk-release-scripts` repository, as for the
other mobile SDKs; the Bitrise `release` workflow does the rest.

1. Version and release notes: on a clean `develop`, run `node prepare_release.js maui <this checkout> X.Y.Z` from a
   checkout of `sdk-release-scripts`. It creates the branch `feat/version_X.Y.Z` with one commit that bumps
   `BloomreachSdkVersion` in `Directory.Build.props` and its two copies the native SDKs report
   (`BloomreachMauiSDKVersion` in `BloomreachSDK/Properties/AssemblyInfo.cs`, `BloomreachMauiVersion` in
   `BloomreachSDKMauiIOS/BloomreachSDKMauiIOS/BloomreachSdkIOS.swift`), adds a dated `## Release Notes for X.Y.Z`
   template at the top of `Documentation/release-notes.md` and replaces `PackageReleaseNotes` in
   `BloomreachSDK/BloomreachSDK.csproj` (shown on NuGet.org) with a template. Amend the commit with the real notes.
   Notes written on `develop` during development sit under `#### Unreleased`: keep that block, give it the template's
   date, drop the template and restore the written `PackageReleaseNotes` from `develop`
   (`git checkout develop -- BloomreachSDK/BloomreachSDK.csproj`); `make release-check` refuses a block still marked
   Unreleased. Open a pull request to `develop`. Native SDK versions are pinned separately, in `BloomreachSDK.csproj`
   (`com.exponea.sdk:sdk`) and in the SwiftPM dependency of `BloomreachSDKMauiIOS.xcodeproj` (`exponea-ios-sdk`).
2. Verify: `make lint test`, `make example-android example-ios`, and the UI test suites on both platforms.
   `make release-check` runs the checks of the release workflow (version copies, release notes, NuGet.org and, with
   `GIT_HTTP_PASSWORD` and `GITHUB_TOKEN` set, what the tokens may do on GitHub).
3. Merge the release branch into `develop`, then `develop` into `master`.
4. Start the Bitrise `release` workflow on `master` with the environment variable `RELEASE_PUBLISH=true`
   (`RELEASE_TITLE` optionally names the GitHub release, default "Version X.Y.Z"). It runs
   `make release-check lint test pack`, uploads the package as a build artifact, then `make release-tag` (tag `X.Y.Z`
   pushed to this repository), `make release-mirror` (`master` pushed to `main` of the public repository, fast-forward
   only), `make publish` (NuGet.org) and `make release-github` (the GitHub release on the public repository through
   `publish_github.js` of `sdk-release-scripts`, with the notes of the version from `Documentation/release-notes.md`).
   Without `RELEASE_PUBLISH=true` the same workflow is a dry run that still builds the artifact; the same holds for
   the `make release-*` targets on a developer Mac. The push to the public `main` triggers the `ReadMe Production`
   workflow there, which publishes `Documentation/` to documentation.bloomreach.com (`develop` of this repository
   syncs to the sandbox). After the GitHub release, `make example-android-release example-ios-release` build the
   signed example apps (build artifacts) and, with `RELEASE_PUBLISH=true`, upload them to Firebase App Distribution
   for the groups bloomreach-pm, bloomreach-qa and bloomreach-qa-team-distribution-group; a failure there fails the
   build but does not undo the release. The workflow `example_app_distribution` makes the same upload outside a
   release (see CI), so the upload can be tried before the first release.
5. Secrets on Bitrise, the same as in the React Native project. `GITHUB_TOKEN` is a token of the release bot
   (`mobile-sdk-bot`) that pushes to the public repository (`workflow` scope, the mirror also pushes
   `.github/workflows`) and creates the GitHub release there. The private side needs no secret: `GIT_HTTP_PASSWORD` is
   the one-time token of the Bitrise GitHub App that bitrise.io sets in every build (the Git Clone step uses it too),
   and `scripts/release.sh` puts it into `~/.netrc` for the tag push to this repository and the clone of the private
   `sdk-release-scripts`. That token may push and may read `sdk-release-scripts` only with two project settings on
   Bitrise (Project settings, Repository): "Extend GitHub App permissions to builds" on, and
   `exponea/sdk-release-scripts` linked under "Additional repositories". On a developer Mac, set `GIT_HTTP_PASSWORD`
   to a personal token that can push here and read `sdk-release-scripts` to run those steps and checks.
   `NUGET_API_KEY` is a key of an owner of `BloomreachSDK` on NuGet.org that may push new versions of that package.
   NuGet.org keys live 30 days at most and its Trusted Publishing does not cover Bitrise, so create a key for the
   release (owner `Bloomreach-mSDK`, scope "Push only new package versions", package `BloomreachSDK`), add it as a
   protected secret before the publishing run and delete it afterwards; `make release-check` warns while it is missing
   and stops a publishing run. It also checks what each token may do (`GIT_HTTP_PASSWORD`: a `git push --dry-run`
   here and a `git ls-remote` of `sdk-release-scripts`; `GITHUB_TOKEN`: a GET of the public repository; nothing is
   written) and stops a publishing run on a token that cannot, so the dry run on `master` proves the tokens and the
   NuGet key before the first publishing run. Published versions cannot be changed, only unlisted;
   `scripts/publish-nuget.sh --dry-run` lists what would be pushed, `NUGET_SOURCE` selects another feed. For the
   example apps: `SERVICE_ACCOUNT_KEY` (the JSON key of a Firebase service account with the App Distribution role in
   the Firebase project of the Bloomreach example apps; their app ids are the `FIREBASE_*_APP_ID` env vars of
   `bitrise.yml`), plus the code signing files of the project (the development certificate of the SDK team and its
   three provisioning profiles "Exponea SDK Example App", "... Notification Service" and "... Notification Content").

## CI

Bitrise builds the repository; `bitrise.yml` in the repository root is the configuration (the Bitrise project reads
it from the repository, not from a copy on the website). Every step is one of the `make` targets of this guide, so a
green local run is a green CI run, and the same file runs on a developer Mac with the Bitrise CLI:

```sh
make ci                        # the primary workflow: make setup, lint, test, example-android, example-ios
make ci WORKFLOW=test          # one workflow: lint | test | example_apps | example_app_builds | example_app_distribution | check_commits | release
make ci-validate               # check bitrise.yml after editing it
```

The steps that only exist on bitrise.io (clone, caches, artifact upload) are gated with `run_if: .IsCI`, so the local
run executes exactly the steps of a CI build minus those. Locally the toolchain is already installed, so `make setup`
only verifies it; on a build machine it installs the pinned .NET SDK, workloads and Android packages.

Workflows:

| Workflow | Runs | Trigger |
|---|---|---|
| `primary` | `make setup lint test example-android example-ios` | every pull request, pushes to `develop` and `master` |
| `lint`, `test`, `example_apps` | one part of `primary` | manual |
| `example_app_builds` | `make setup example-android-release example-ios-release`: the signed example apps as build artifacts | manual, and nightly through the pipeline |
| `example_app_distribution` | `example_app_builds` plus Firebase App Distribution of both apps to the tester groups bloomreach-pm, bloomreach-qa and bloomreach-qa-team-distribution-group, or to the groups in the env var `FIREBASE_GROUPS` when the build is started with it (a trial upload to one group), outside a release, like `publish_example_app_build_to_firebase` in the React Native project | manual |
| `example_app_nightly_builds` (pipeline) | `check_commits`, then `example_app_builds` when `develop` had a commit that day. The test-hub UI suites install the artifacts of the latest `example_app_builds` build of `develop`, as for the other SDKs | scheduled build on bitrise.io, nightly on `develop` |
| `release` | `make setup release-check lint test pack`, then `make release-tag release-mirror publish release-github` (a dry run unless the build is started with `RELEASE_PUBLISH=true`), then `make example-android-release example-ios-release` and their Firebase App Distribution (only when publishing) | manual, on `master` |

Build machine: the Xcode stack is pinned in `meta` (the one the Microsoft.iOS workload in `global.json` is built
against; the Bitrise stack also ships the JDK, the Android SDK, SwiftLint and Homebrew) together with the machine
type. Caches: `~/.dotnet` keyed on `global.json` (SDK and workloads, saved right after `make setup`), NuGet and
Gradle packages keyed on the project files. Artifacts: the example APK, the zipped simulator app, the signed APK and
IPA of `example_app_builds` and `release`, the NuGet packages of a release build and `test-results.zip`; the Kotlin JUnit reports and the Swift `.xcresult` also show
up in the Tests tab (Test Reports add-on). The C# results are TRX files in the zip only. Secrets: `NUGET_API_KEY`
and `GITHUB_TOKEN` for the release workflow (see Release; `GIT_HTTP_PASSWORD` comes from the GitHub App connection).
The `Lint` GitHub workflow runs the same linters without the native builds.
