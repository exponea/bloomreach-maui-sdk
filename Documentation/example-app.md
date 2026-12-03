---
title: Example app for MAUI SDK
slug: maui-sdk-example-app
category:
  uri: /branches/2/categories/guides/Developers
parent:
  uri: maui-sdk
content:
  excerpt: Build and run the Bloomreach MAUI SDK example app on Android and iOS, set up push notifications and signing, explore its screens, and fix common build errors.
---

The {user.br} MAUI SDK includes an example app you can use as a reference implementation. Build and run the app to test {user.mkg} features. Then compare the code and behavior of your implementation with the code and expected behavior of the example app.

## Prerequisites

To build and run the example app, install the following software:

- The .NET 10 SDK version pinned in [`global.json`](https://github.com/exponea/bloomreach-maui-sdk/blob/main/global.json) with the `maui-android` and `maui-ios` workloads. After you clone the repository, `make setup` installs what's missing and prints how to add the SDK to your `PATH`. It installs the SDK user-locally in `~/.dotnet`.
- [Java JDK](https://learn.microsoft.com/en-us/java/openjdk/download) 17 or 21.
- [Git](https://git-scm.com/).
- [Android Studio](https://developer.android.com/studio) with Android SDK platform 36 and a virtual or physical device to run the app on Android.
- [Xcode](https://developer.apple.com/xcode/) 26 with a virtual or physical device to run the app on iOS (macOS only).
- Optionally an IDE: Visual Studio Code with the .NET MAUI extension, or JetBrains Rider.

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

The repository's `Makefile` wraps these steps. `make setup` installs the .NET SDK and the MAUI workloads. `make example-android` and `make example-ios` build the app without running it. For details, see [`CONTRIBUTING.md`](https://github.com/exponea/bloomreach-maui-sdk/blob/main/CONTRIBUTING.md).

> 📘 Note
>
> Huawei push is disabled by default. The `Huawei.Hms.*` NuGet packages still depend on the Android Support libraries, which .NET 9 and later reject. Once a .NET 10-compatible HMS binding is available, build with `-p:EnableHuaweiPush=true`.

To enable push notifications in the example app, you must also configure an integration in the {user.mkg} web app:

- iOS: the [Apple Push Notification Service integration](https://documentation.bloomreach.com/engagement/docs/ios-sdk-configure-apns).
- Android: the [Firebase integration](https://documentation.bloomreach.com/engagement/docs/android-sdk-firebase) or the [Huawei integration](https://documentation.bloomreach.com/engagement/docs/android-sdk-huawei).

### Configuration files and signing

- `ExampleApp/Platforms/Android/google-services.json` is the Firebase config of the {user.br} example apps, which share the app id `com.exponea.sdk.example`. To receive push notifications from your own {user.mkg} project, replace it with the file of your own Firebase project. Then configure the Firebase integration there.
- `ExampleApp/Platforms/Android/Assets/agconnect-services.json` is the Huawei AppGallery Connect config, which HMS push requires. It's git-ignored, so you must supply it locally.
- Android builds are signed with the demo key `ExampleApp/Platforms/Android/Exponea.jks`, which the {user.br} example apps share. This way, the app links of the example apps host verify. To sign with your own keystore, set these environment variables before building: `EXAMPLE_ANDROID_KEYSTORE` (path to the `.jks` file), `EXAMPLE_ANDROID_KEY_ALIAS`, `EXAMPLE_ANDROID_KEYSTORE_PASS`, and `EXAMPLE_ANDROID_KEY_PASS`.
- iOS device builds use automatic signing with your own `Apple Development` identity and need provisioning profiles. For details, see [Troubleshooting](#error-could-not-find-any-available-provisioning-profiles-for-exampleapp-on-ios). Simulator builds need neither.

## Navigate the example app

The example app has the same screens as the other {user.br} example apps. The views use the same automation IDs. For details, see [`AutomationIds.cs`](https://github.com/exponea/bloomreach-maui-sdk/blob/main/ExampleApp/AutomationIds.cs).

![Example app configuration screen for a project and for an event stream on Android and iOS](https://raw.githubusercontent.com/exponea/bloomreach-maui-sdk/main/Documentation/images/example-app-maui-config.png)

**Configuration screen** ([`Pages/AuthPage.cs`](https://github.com/exponea/bloomreach-maui-sdk/blob/main/ExampleApp/Pages/AuthPage.cs)). Choose **Project Config** and enter your [project token, API key, and API base URL](https://documentation.bloomreach.com/engagement/docs/mobile-sdks-api-access-management). Optionally, add an advanced authorization public key for [customer token authorization](https://documentation.bloomreach.com/engagement/docs/maui-sdk-authorization).

Or choose **Stream Config** and enter an event stream ID with a JWT key ID and secret. The app uses them to sign SDK auth tokens locally. A registered ID identifies the customer at configuration.

- **Start** [initializes the SDK](https://documentation.bloomreach.com/engagement/docs/maui-sdk-setup#initialize-the-sdk).
- **Clear local data** deletes customer data while the SDK isn't running.

The app remembers the values.

> ❗️ Demonstration only
>
> Signing SDK auth tokens in the app is for demonstration only. A production app gets tokens from your backend and never contains the signing secret.

After configuration, five tabs are available. The header has three controls:

- The {user.br} logo opens the SDK configuration overview.
- The dot shows whether the SDK is running (green) or stopped (red).
- The logs icon opens a viewer with app and native SDK logs.

The tabs offer the following:

- **Fetching**: fetch consents, recommendations, and segments, and open the App Inbox. Results appear in the Result panel. ✕ clears the panel.
- **Tracking**: show the customer cookie, identify the customer (hard IDs and properties, for streams also with an SDK auth token), track custom events (with presets that trigger the in-app message test campaigns), payments, and page views, and handle push notification permission, token, delivery, and click.
- **Flushing**: get and set the flush mode, flush period, and log level, and flush data.
- **Anonymize**: anonymize the customer, optionally switching to another project or event stream, and stop the SDK integration.
- **In-app CB**: in-app content block placeholders, carousels, and a lab. The placeholders include a platform-specific one and one inside a recycled list. The carousels are default, customized with filter and sort, and platform-specific. The lab runs the runtime controller (`Prefetch`, `Availability`, `Invalidate`) through common app scenarios.

![Example app on Android: Fetching, Tracking, Flushing, Anonymize and In-app CB tabs](https://raw.githubusercontent.com/exponea/bloomreach-maui-sdk/main/Documentation/images/example-app-maui-android.png)

![Example app on iOS: Fetching, Tracking, Flushing, Anonymize and In-app CB tabs](https://raw.githubusercontent.com/exponea/bloomreach-maui-sdk/main/Documentation/images/example-app-maui-ios.png)

The app also shows how to:

- handle push notifications that are opened or received ([`Services/ExampleSdk.cs`](https://github.com/exponea/bloomreach-maui-sdk/blob/main/ExampleApp/Services/ExampleSdk.cs)).
- handle in-app message actions itself, including a GDPR consent message and a message that stops the SDK ([`Services/ExampleInAppMessageCallback.cs`](https://github.com/exponea/bloomreach-maui-sdk/blob/main/ExampleApp/Services/ExampleInAppMessageCallback.cs)).
- route app links (`https://mobile-sdk-example-apps.web.app/exponea/...`) and `exponea://` links to screens ([`Services/DeepLinkRouter.cs`](https://github.com/exponea/bloomreach-maui-sdk/blob/main/ExampleApp/Services/DeepLinkRouter.cs)). The links `track`, `flush`, `fetch`, `anonymize`, and `inappcb` open the tab. The links `stopAndContinue` and `stopAndRestart` stop the SDK. For example: `adb shell am start -a android.intent.action.VIEW -d "exponea://track"` or `xcrun simctl openurl booted "exponea://track"`.

> 📘 Note
>
> Verified app links (Android) and universal links (iOS) also need the example app's package or app ID in the association files of `mobile-sdk-example-apps.web.app`. Without them, Android asks which app should open the link. iOS opens the link in Safari.

Try out the different features in the app. Then find the customer profile in the {user.mkg} web app (under **Data & Assets** > **Customers**) to see the properties and events tracked by the SDK.

By default, the app tracks the customer anonymously using a cookie soft ID, which the Tracking tab displays. You can find the corresponding profile in the {user.mkg} web app.

Use **Identify customer** in the app to set the registered hard ID, using an email address as the value. The customer is then identified and you can find them in the {user.mkg} web app by their email address.

> 📘 Note
>
> For more information on soft IDs and hard IDs, see [Customer Identification](https://documentation.bloomreach.com/engagement/docs/customer-identification).

## Troubleshooting

### Error APT2260: resource mipmap/appicon_example (aka com.exponea.sdk.example:mipmap/appicon_example) not found

This happens occasionally. The build runs in parallel steps, and sometimes compilation finishes before resource processing.

Clean the build output with `dotnet clean ExampleApp/ExampleApp.csproj -f net10.0-android`, then build and run the app again.

### Error: Could not find any available provisioning profiles for ExampleApp on iOS

Simulator builds need no provisioning profile, so this error only occurs when you build for a physical device. A device build signs the app and its two notification extensions with your `Apple Development` identity and their entitlements (push notifications, app group, associated domains). It needs provisioning profiles from your Apple Developer account for their bundle IDs.

The example app's bundle ID (`com.exponea.sdk.example`) belongs to the SDK development team, so you must use your own:

1. Add your Apple Developer account to Xcode. Select **Xcode** > **Settings** > **Accounts**, add your account, and select the appropriate team (if applicable). If you don't have an `Apple Development` certificate yet, create one with **Manage Certificates**.
2. Set `ApplicationId` in `ExampleApp/ExampleApp.csproj` to a unique bundle ID of your own.
3. Set `ApplicationId` in `ExamplePushServiceExtension/ExamplePushServiceExtension.csproj` and `ExamplePushContentExtension/ExamplePushContentExtension.csproj` to your bundle ID followed by `.notification-service` and `.notification-content`. Extension bundle IDs must start with the app's bundle ID.
4. Register an app group in your Apple Developer account and use it instead of `group.com.exponea.sdk.example` in `ExampleApp/Platforms/iOS/Entitlements.Device.plist`, `ExamplePushServiceExtension/Entitlements.plist`, `ExampleApp/Services/ExampleSdk.cs`, and `ExamplePushServiceExtension/ExampleNotificationService.cs`.
5. In your Apple Developer account, register the three bundle IDs and create development provisioning profiles for them. The app needs the **Push Notifications**, **App Groups**, and **Associated Domains** capabilities. The notification service extension needs **App Groups**. Then select **Download Manual Profiles** in **Xcode** > **Settings** > **Accounts**.
6. Follow the iOS steps in [Build and run the example app](#build-and-run-the-example-app) and add `-r ios-arm64` to the command to build for a connected device.