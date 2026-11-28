---
title: Example app
excerpt: Build, run, and navigate the example app included with the MAUI SDK
slug: maui-sdk-example-app
categorySlug: integrations
parentDocSlug: maui-sdk
---

The Bloomreach MAUI SDK includes an example application you can use as a reference implementation. You can build and run the app, test Engagement features, and compare the code and behavior of your implementation with the expected behavior and code in the example app.

## Prerequisites

You must have the following software installed to be able to build and run the example app:

- [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) (or newer) with the MAUI workload: `dotnet workload install maui`
- [Java JDK](https://learn.microsoft.com/en-us/java/openjdk/download) 17 or 21
- [Git](https://git-scm.com/)
- [Android Studio](https://developer.android.com/studio) with Android SDK platform 36 and a virtual or physical device to run the app on Android
- [Xcode](https://developer.apple.com/xcode/) 26 with a virtual or physical device to run the app on iOS (macOS only)
- Optionally an IDE: Visual Studio Code with the .NET MAUI extension, or JetBrains Rider

CocoaPods is no longer needed. The iOS native SDK is resolved with Swift Package Manager.

## Build and run the example app

1. Clone the [bloomreach-maui-sdk](https://github.com/exponea/bloomreach-maui-sdk) repository on GitHub:
   ```shell
   git clone https://github.com/exponea/bloomreach-maui-sdk.git
   cd bloomreach-maui-sdk/
   ```
2. Build and run the app. The first build also builds the native wrappers: Gradle for Android, and `BloomreachSDKMauiIOS/buildFramework.sh` for iOS.
   - Android:
     ```shell
     dotnet build ExampleApp/ExampleApp.csproj -f net10.0-android -t:Run
     ```
   - iOS simulator:
     ```shell
     dotnet build ExampleApp/ExampleApp.csproj -f net10.0-ios -t:Run
     ```
3. After changing native Kotlin or Swift code, the .NET build rebuilds the native wrapper automatically.

The repository's `Makefile` wraps these steps: `make setup` installs the .NET SDK and the MAUI workloads, and `make example-android` / `make example-ios` build the app without running it (see [CONTRIBUTING.md](https://github.com/exponea/bloomreach-maui-sdk/blob/main/CONTRIBUTING.md)).

> 📘
>
> Huawei push is disabled by default because the `Huawei.Hms.*` NuGet packages still depend on the Android Support libraries, which .NET 9 and later reject. Build with `-p:EnableHuaweiPush=true` once a .NET 10-compatible HMS binding is available.

> 📘
>
> To enable push notifications in the example app, you must also configure the [Apple Push Notification Service integration](https://documentation.bloomreach.com/engagement/docs/ios-sdk-configure-apns) (for iOS) or the [Firebase integration](https://documentation.bloomreach.com/engagement/docs/android-sdk-configure-firebase) or [Huawei integration](https://documentation.bloomreach.com/engagement/docs/android-sdk-configure-huawei) (for Android) in the Exponea web app.

### Configuration files and signing

- `ExampleApp/Platforms/Android/google-services.json` is the Firebase config of the Bloomreach example apps (they share the app id `com.exponea.sdk.example`). To receive push notifications from your own Engagement project, replace it with the file of your own Firebase project and configure the Firebase integration there.
- `ExampleApp/Platforms/Android/Assets/agconnect-services.json` (Huawei AppGallery Connect config, required for HMS push) is git-ignored and must be supplied locally.
- Android builds are signed with the demo key `ExampleApp/Platforms/Android/Exponea.jks` the Bloomreach example apps share, so the app links of the example apps host verify. To sign with your own keystore, set these environment variables before building: `EXAMPLE_ANDROID_KEYSTORE` (path to the `.jks` file), `EXAMPLE_ANDROID_KEY_ALIAS`, `EXAMPLE_ANDROID_KEYSTORE_PASS` and `EXAMPLE_ANDROID_KEY_PASS`.
- iOS builds use automatic signing with your own `Apple Development` identity. See [Troubleshooting](#error-could-not-find-any-available-provisioning-profiles-for-exampleapp-on-ios) for provisioning.

## Navigate the example app

![Example app screens (Android)](https://files.readme.io/98cd196-example-app-maui-android.png)

The example app has the same screens as the other Bloomreach example apps, and the views use the same automation IDs (see [`AutomationIds.cs`](https://github.com/exponea/bloomreach-maui-sdk/blob/main/ExampleApp/AutomationIds.cs)), so UI tests can drive all of them the same way.

**Configuration screen** ([`Pages/AuthPage.cs`](https://github.com/exponea/bloomreach-maui-sdk/blob/main/ExampleApp/Pages/AuthPage.cs)). Choose `Project` and enter your [project token, API key and API base URL](https://documentation.bloomreach.com/engagement/docs/mobile-sdks-api-access-management), optionally with an advanced authorization public key ([customer token authorization](https://documentation.bloomreach.com/engagement/docs/maui-sdk-authorization)). Or choose `Stream` and enter an event stream ID with a JWT key ID and secret, which the app uses to sign SDK auth tokens locally. A registered ID identifies the customer at configuration. `Start` [initializes the SDK](https://documentation.bloomreach.com/engagement/docs/maui-sdk-setup#initialize-the-sdk); `Clear local data` deletes customer data while the SDK is not running. The values are remembered.

> ❗️
>
> Signing SDK auth tokens in the app is for demonstration only. A production app gets tokens from your backend and never contains the signing secret.

After configuration, five tabs are available. In the header, the Bloomreach logo opens the SDK configuration overview, the dot shows whether the SDK is running (green) or stopped (red), and the logs icon opens a viewer with app and native SDK logs.

- **Fetching**: fetch consents, recommendations and segments, and open the App Inbox. Results appear in the Result panel; ✕ clears it.
- **Tracking**: the customer cookie, identify the customer (hard IDs and properties, for streams also with an SDK auth token), track custom events (with presets that trigger the in-app message test campaigns), payments and page views, and push notification permission, token, delivery and click.
- **Flushing**: get and set the flush mode, flush period and log level, and flush data.
- **Anonymize**: anonymize the customer, optionally switching to another project or event stream, and stop the SDK integration.
- **In-app CB**: in-app content block placeholders (including a platform-specific one and one inside a recycled list), carousels (default, customized with filter and sort, and platform-specific), and a lab that runs the runtime controller (`Prefetch`, `Availability`, `Invalidate`) through common app scenarios.

The app also shows how to:

- handle push notifications that are opened or received ([`Services/ExampleSdk.cs`](https://github.com/exponea/bloomreach-maui-sdk/blob/main/ExampleApp/Services/ExampleSdk.cs)),
- handle in-app message actions itself, including a GDPR consent message and a message that stops the SDK ([`Services/ExampleInAppMessageCallback.cs`](https://github.com/exponea/bloomreach-maui-sdk/blob/main/ExampleApp/Services/ExampleInAppMessageCallback.cs)),
- route app links (`https://mobile-sdk-example-apps.web.app/exponea/...`) and `exponea://` links to screens ([`Services/DeepLinkRouter.cs`](https://github.com/exponea/bloomreach-maui-sdk/blob/main/ExampleApp/Services/DeepLinkRouter.cs)). The links `track`, `flush`, `fetch`, `anonymize` and `inappcb` open the tab; `stopAndContinue` and `stopAndRestart` stop the SDK. For example: `adb shell am start -a android.intent.action.VIEW -d "exponea://track"` or `xcrun simctl openurl booted "exponea://track"`.

> 📘
>
> Verified app links (Android) and universal links (iOS) also need the example app's package or app ID in the association files of `mobile-sdk-example-apps.web.app`. Without them, Android asks which app should open the link, and iOS opens the link in Safari.

Try out the different features in the app, then find the customer profile in the Engagement web app (under `Data & Assets` > `Customers`) to see the properties and events tracked by the SDK.

By default, the customer is tracked anonymously using a cookie soft ID, displayed on the Tracking tab. You can find the corresponding profile in the Engagement web app.

Once you use `Identify customer` in the app to set the registered hard ID (use an email address as value), the customer is identified and can be found in Engagement web app by their email address.

> 📘
>
> Refer to [Customer Identification](https://documentation.bloomreach.com/engagement/docs/customer-identification) for more information on soft IDs and hard IDs.

![Example app screens (iOS)](https://files.readme.io/4ea4386-example-app-maui-ios.png)

## Troubleshooting

### Error APT2260: resource mipmap/appicon_example (aka com.exponea.sdk.example:mipmap/appicon_example) not found

This happens occasionally because building is done in parallel steps and sometimes compilation finishes sooner than resource processing.

Repeat the steps `Restore NuGet Packages`, `Build` > `Clean All`, run ExampleApp.

### Error: Could not find any available provisioning profiles for ExampleApp on iOS

To be able to run the app on iOS from Visual Studio, you need to have a valid Apple Developer Account and a provisioning profile for the app's Bundle ID linked to the account. The default Bundle ID of the example app (`com.exponea.sdk.example`) is already assigned to the SDK development team, you must create a new unique Bundle ID for your account and use that for the example app.

1. Add your Apple Developer Account to Xcode. Select `Xcode` > `Settings` > `Accounts`, add your Apple Developer Account and select the appropriate team (if applicable).
2. Create a new dummy iOS app in Xcode. Select the app and on the `Signing & Capabilities` tab, make sure that:
   1. `Automatically manage signing` is checked
   2. The appropriate `Team` is selected.
   3. The `Bundle Identifier` is something unique and available.
3. Run the dummy app on the iOS simulator. This will create the provisioning profile for the Bundle ID.
4. Add your Apple Developer Account to Visual Studio. Select `Visual Studio` > `Preferences` > `Publishing` > `Apple Developer Accounts`, add your Apple Developer Account and select the appropriate team (if applicable).
5. Open `ExampleApp.sln` in Visual Studio. Open `ExampleApp/Platforms/iOS/Info.plist` and change the `Bundle identifier` to the same one you used for the dummy app in Xcode.
6. Follow the steps for iOS in [](#build-and-run-the-example-app). The app should now run on the iOS simulator.