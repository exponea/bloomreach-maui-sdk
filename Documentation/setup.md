---
title: Initial setup for MAUI SDK
slug: maui-sdk-setup
category:
  uri: /branches/2/categories/guides/Developers
parent:
  uri: maui-sdk
content:
  excerpt: Install and configure the MAUI SDK
---

## Install the SDK

The {user.br} MAUI SDK is distributed as the [NuGet](https://learn.microsoft.com/en-us/nuget/what-is-nuget) package `BloomreachSDK`, which contains the native Android and iOS SDKs; no other package is needed.

### Requirements

- .NET 10 SDK with the MAUI workload (`dotnet workload install maui`). Your app targets `net10.0-android` and/or `net10.0-ios`.
- Android: minimum API level 23 (Android 6.0). Set `SupportedOSPlatformVersion` for Android to `23.0` or higher in your project file.
- iOS: minimum iOS 15.0. Set `SupportedOSPlatformVersion` for iOS to `15.0` or higher. Starting with iOS 27, apps must adopt the UIScene lifecycle, and iOS then delivers universal links to the scene delegate instead of the app delegate; see [Links](https://documentation.bloomreach.com/engagement/docs/maui-sdk-links).

> 📘
>
> Refer to https://github.com/exponea/bloomreach-maui-sdk/releases for the latest {user.br} MAUI SDK release.

### Add NuGet package

From the command line, in your app's project folder:

```shell
dotnet add package BloomreachSDK
```

Or in Visual Studio, select `Project` > `Manage NuGet Packages`, search for `BloomreachSDK` on the `Browse` tab, optionally select the version, and click `Install`.

![Add the BloomreachSDK NuGet package.](https://files.readme.io/6a9d200-nuget-bloomreachsdk.png)

### Register the SDK views

If you use [in-app content blocks](https://documentation.bloomreach.com/engagement/docs/maui-sdk-in-app-content-blocks) (`InAppContentBlockPlaceholder`, `InAppContentBlockCarousel`), register their handlers in `MauiProgram.cs`:

```csharp
using Bloomreach.View;

builder.ConfigureMauiHandlers(handlers =>
{
    handlers.AddHandler<InAppContentBlockPlaceholder, InAppContentBlockPlaceholderHandler>();
    handlers.AddHandler<InAppContentBlockCarousel, InAppContentBlockCarouselHandler>();
});
```

### Platform setup

Push notifications need platform-specific setup: [Android push notifications](https://documentation.bloomreach.com/engagement/docs/maui-sdk-push-android) (Firebase or Huawei) and [iOS push notifications](https://documentation.bloomreach.com/engagement/docs/maui-sdk-push-ios) (APNs, notification service extension). Everything else works after installing the package.

## Initialize the SDK

Now that you have installed the SDK in your project, you must import, configure, and initialize the SDK in your application code.

The required configuration parameters are `ProjectToken`, `Authorization`, and `BaseUrl`. You can find these in the {user.mkg} web app under `Project settings` > `Access management` > `API`.

> 📘
>
> Refer to [Mobile SDKs API access management](https://documentation.bloomreach.com/engagement/docs/mobile-sdks-api-access-management) for details.

Import the SDK:

```csharp
using Bloomreach;
```

Initialize the SDK:

```csharp
var config = new Configuration("YOUR_PROJECT_TOKEN", "YOUR_API_KEY", "YOUR_API_BASE_URL");
Bloomreach.BloomreachSDK.Configure(config);
```

> ❗️ Use the full class name
>
> Always call the SDK as `Bloomreach.BloomreachSDK`, even with `using Bloomreach;`. In the Android build, `BloomreachSDK` alone refers to a namespace the .NET Android tooling generates for the package's resources, so a call such as `BloomreachSDK.Configure(config)` fails to compile with error CS0234 there.

`Configure` doesn't change a running integration: while the SDK is configured, another call only logs an error (on iOS with [safe mode](#safe-mode) off, it throws). To check whether the SDK is configured, use `IsConfigured`:

```csharp
if (!Bloomreach.BloomreachSDK.IsConfigured())
{
    Bloomreach.BloomreachSDK.Configure(config);
}
```

### Done!

At this point, the SDK is active and should now be tracking sessions in your app.

## Other SDK configuration

### Advanced configuration

The SDK can be further configured by setting additional properties of the `Configuration` object. For a complete list of available configuration parameters, refer to the [Configuration](https://documentation.bloomreach.com/engagement/docs/maui-sdk-configuration) documentation.

### Log level

The SDK supports the following log levels defined in `LogLevel`:

| Log level | Description |
| ----------| ----------- |
| `Off`     | Disables all logging |
| `Error`   | Serious errors or breaking issues |
| `Warn`    | Warnings and recommendations + `Error` |
| `Info`    | Informative messages + `Warn` + `Error` |
| `Debug`   | Debugging information + `Info` + `Warn` + `Error`  |
| `Verbose` | Information about all SDK actions + `Debug` + `Info` + `Warn` + `Error`. |

The default log level depends on the platform:

- **Android:** `Info`.
- **iOS:** `Warn`. The native iOS SDK has fewer levels: `Info` and `Debug` set `Verbose`, which `GetLogLevel` then returns.

While developing or debugging, setting the log level to `Debug` or `Verbose` can be helpful.

You can set the log level at runtime as follows:

```csharp
Bloomreach.BloomreachSDK.SetLogLevel(LogLevel.Verbose);
```

To read the current log level, use `GetLogLevel`:

```csharp
var level = Bloomreach.BloomreachSDK.GetLogLevel();
```

### Receive SDK logs in your app

To forward SDK logs to your own logging or crash reporting, register a logger callback. It receives the entries the SDK writes at or above the current log level:

```csharp
void OnSdkLog(LogEntry entry)
{
    // entry.Level, entry.Message, and on Android entry.Throwable (stack trace of a related exception)
    MyLogger.Log(entry.Level.ToString(), entry.Message);
}

Bloomreach.BloomreachSDK.RegisterLoggerCallback(OnSdkLog);
// ...
Bloomreach.BloomreachSDK.UnregisterLoggerCallback(OnSdkLog);
```

Callbacks can be called on a background thread and must return quickly. On iOS, `Message` is the full formatted log line.

### Safe mode

Safe mode is on by default. If an SDK call fails, for example because of invalid input or an error in the native SDK, the SDK writes the error to the console and the call doesn't throw: it returns a default value, and asynchronous methods such as `FetchConsents` complete with an empty result or `false`. While developing, you can turn safe mode off to get the exceptions instead:

```csharp
#if DEBUG
Bloomreach.BloomreachSDK.SetSafeMode(false);
#endif
```

`IsSafeMode` returns the current setting. Keep safe mode on in release builds so that an SDK error can't crash your app.

### Data flushing

Read [Data flushing](https://documentation.bloomreach.com/engagement/docs/maui-sdk-data-flushing) to learn more about how the SDK uploads data to the {user.mkg} API and how to customize this behavior.

## Stop the SDK integration

If your app needs to turn the SDK off completely, for example when a user withdraws consent, call `StopIntegration`. It stops tracking, flushing, push notification handling, in-app messages, in-app content blocks and App Inbox, and deletes the data the SDK stored locally. Events that have not been flushed yet are discarded.

```csharp
bool stopped = await Bloomreach.BloomreachSDK.StopIntegration();
```

The task returns `false` if the SDK was not configured. You can call `Bloomreach.BloomreachSDK.Configure` again later to start a new integration. On Android, track the push token again after that, see [Push notification token is missing after StopIntegration](https://documentation.bloomreach.com/engagement/docs/maui-sdk-push-android#push-notification-token-is-missing-after-stopintegration).

### Upload tracked data before stopping

To keep the events tracked so far, flush them before you stop the SDK:

```csharp
bool flushed = await Bloomreach.BloomreachSDK.FlushData();
// flushed is false if the upload failed, for example without a network connection.
// StopIntegration then discards the events that weren't uploaded.
await Bloomreach.BloomreachSDK.StopIntegration();
```

### Clear local customer data without configuring

If the SDK is not running (before `Configure`, or after `StopIntegration`), you can delete all customer data it stored locally on the device:

```csharp
// iOS needs the app group used by your app and notification extensions; Android ignores it.
Bloomreach.BloomreachSDK.ClearLocalCustomerData("group.com.example.app");
```

`ClearLocalCustomerData` fails while the SDK integration is running. On iOS it also fails without an app group.
