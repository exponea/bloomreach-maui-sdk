---
title: Release notes for MAUI SDK
slug: maui-sdk-release-notes
category:
  uri: /branches/2/categories/guides/Developers
parent:
  uri: maui-sdk
content:
  excerpt: Exponea MAUI SDK release notes
---

## Release Notes

## Release Notes for 2.0.0
#### Unreleased
* Breaking changes
  * Requires .NET 10 or later: target `net10.0-android` and `net10.0-ios`. .NET 6/7/8/9 are no longer supported.
  * Minimum Android version is 6.0 (API 23), required by current AndroidX libraries. Minimum iOS version is 15.0.
  * Native SDKs updated to {user.br} Android SDK 5.5.0 and iOS SDK 5.1.0.
  * Default session timeout is now 60 seconds on both platforms (previously 20 seconds on Android and 6 seconds on iOS). Set `SessionTimeout` to keep the previous behavior.
  * The App Inbox button from `GetAppInboxButton` is now yellow (`#FFD500`) with dark text (`#262626`) by default, as in the App Inbox docs of the other {user.br} SDKs, instead of purple with white text. To keep the previous colors, set `BackgroundColor = "#3F06CA"` and `TextColor = "#FFFFFF"` in the `AppInboxButton` style of `SetAppInboxProvider`.
  * iOS: starting with iOS 27, apps must adopt the UIScene lifecycle. Universal links are delivered to the scene delegate; see [App Links](https://documentation.bloomreach.com/engagement/docs/maui-sdk-links).
  * iOS: `AutomaticPushNotification` no longer enables native push swizzling. Your `AppDelegate` must call `HandlePushNotificationOpened` and `HandlePushToken` (as the documentation always described); previously push opens were tracked twice. The option still controls automatic push handling on Android.
  * Opened push callbacks (`SetOpenedPushCallback`) receive the same `NotificationAction` on both platforms: `ActionType` is `app`, `deeplink` or `web`, with `Url` and the push `Attributes`. `ActionName` and `Url` are nullable.
  * Received push callbacks (`SetReceivedPushCallback`) keep non-string payload values instead of failing.
  * `SetInAppMessageActionCallback` is deprecated in favor of `SetInAppMessageCallback`.
  * `Configure` now fails (or throws when safe mode is off) when the project authorization is missing, the configuration is invalid, or the SDK is already configured.
  * With safe mode off, async calls rejected by the native SDK now fail their `Task` instead of completing with a default value.
* Features
  * New configuration options: `ManualSessionAutoClose`, `ApplicationId` and `RegenerateDeviceIdOnAnonymize`.
  * `StopIntegration` stops the SDK and deletes its local data; `ClearLocalCustomerData` deletes local customer data while the SDK is not running.
  * Real-time segments: `GetSegments` and `RegisterSegmentationDataCallback`/`UnregisterSegmentationDataCallback`.
  * `RegisterLoggerCallback`/`UnregisterLoggerCallback` forward native SDK log entries to your app on both platforms.
  * Event streams ({user.dh}): `Configuration.ForStream`, SDK auth tokens via `Customer.WithSdkAuthToken` and `SetSdkAuthToken`, and `SetSdkAuthErrorCallback` to refresh tokens.
  * In-app content blocks: `InAppContentBlockPlaceholder` view with callbacks and tracking, and `InAppContentBlockCarousel` that rotates through all content blocks of a placeholder.
  * `Bloomreach.BloomreachSDK.InAppContentBlocks` runtime controller to prefetch, query and invalidate in-app content blocks.
  * In-app content block actions report a new `Unknown` action type for unrecognized actions.
  * `SetInAppMessageCallback` with `InAppMessageCallback` reports shown messages, clicks, closes and errors; `RemoveInAppMessageCallback` restores the default behavior. `TrackInAppMessageClose` accepts the close button text.
  * `Configure` accepts an optional `Customer` to identify the customer (and set the initial SDK auth token for event streams) at initialization.
  * `AnonymizeToStream` anonymizes and switches tracking to an event stream.
  * `RemoveOpenedPushCallback` and `RemoveReceivedPushCallback`.
  * Carousel content can be filtered and sorted by overriding `FilterContentBlocks` and `SortContentBlocks` in `ContentBlockCarouselCallback`.
  * Android: `SetAutoPushNotification` and `SetCampaignTTL` change these options at runtime, and the `PushAccentColorRGBA`, `PushAccentColorName` and `AllowWebViewCookies` configuration options. `PushIcon` also finds `mipmap` resources.
* Bug fixes
  * Android: opened push callbacks were never called.
  * iOS: opened and received push callbacks were never called, and registering one replaced the other.
  * iOS: options not set in `Configuration` disabled automatic session tracking, flush retries and push authorization instead of using the SDK defaults.
  * iOS: `ProjectRouteMap` and `DefaultProperties` in `Configuration` were ignored.
  * iOS: `Anonymize(project)` without a project mapping did not switch the project.
  * Android: projects in `ProjectRouteMap` and `Anonymize` were sent without the `Token` authorization prefix.
  * Android: `SetSessionTimeout`/`GetSessionTimeout` used seconds instead of milliseconds.
  * Android: `RequestPushAuthorization` could hang on Android 14 and later and did not track the push token after permission was granted.
  * Android: App Inbox tracking used stale message data; in-app message tracking failed for messages without a frequency or trigger.
  * iOS: in-app message tracking ignored the message's tracking consent flag.
  * iOS: `SetAutomaticSessionTracking(true)` reset the session timeout to the default.
  * Async calls rejected by the native layer never completed.
  * Android: push payload string values were trimmed.
  * iOS: `HandlePushNotificationOpenedWithoutTrackingConsent` failed as an unsupported method.
  * iOS: `SetSessionTimeout` dropped fractions of a second.
  * iOS: `FlushData` returned `false` while another flush was running; it now waits for that flush.
* Improvements
  * The iOS native library is now an XCFramework built with Swift Package Manager, so iOS Simulator builds work on Apple Silicon Macs. CocoaPods is no longer used.
  * Android native dependencies are resolved from Maven and NuGet instead of bundled copies.

### Upgrading from 1.x
1. Change your app's target frameworks to `net10.0-android;net10.0-ios` and update the `BloomreachSDK` package to 2.0.0.
2. Set `SupportedOSPlatformVersion` to at least `23.0` for Android and `15.0` for iOS.
3. iOS: add a `UIApplicationSceneManifest` and a `SceneDelegate`, and move universal link handling from `AppDelegate` to the scene delegate.
4. If you relied on the old session timeout, set `SessionTimeout` explicitly in your `Configuration`.
5. iOS: make sure your `AppDelegate` calls `Bloomreach.BloomreachSDK.HandlePushNotificationOpened` and `Bloomreach.BloomreachSDK.HandlePushToken`; the SDK no longer swizzles the push delegate.
6. Replace `SetInAppMessageActionCallback` with `SetInAppMessageCallback` and an `InAppMessageCallback` subclass.
7. If your opened push callback compared `ActionType` with iOS values such as `browser`, use `web` instead.
8. The SDK tracks the push token in `notification_state` events instead of the customer properties `google_push_notification_id`, `huawei_push_notification_id` and `apple_push_notification_id`. Make sure your {user.mkg} project allows creating `notification_state` events; if it blocks new event types, token registration fails silently. If several apps share the project, set `ApplicationId` in your `Configuration`. See [Token tracking via notification_state event](https://documentation.bloomreach.com/engagement/docs/android-sdk-push-notifications#token-tracking-via-notification_state-event).

## Release Notes for 1.0.0
#### October 2, 2023
* Features
  * App Inbox support added
  * Fetch Consents and Recommendations support added

## Release Notes for 0.2.0
#### September 28, 2023
* Features
  * In-app messages support added
  * PUSH notifications support added

## Release Notes for 0.1.0
#### September 14, 2023
* Features
    * Added base API
    * Added tracking API