---
title: Configuration for MAUI SDK
slug: maui-sdk-configuration
category:
  uri: /branches/2/categories/guides/Developers
parent:
  uri: maui-sdk-setup
content:
  excerpt: Look up every Bloomreach MAUI SDK configuration parameter, including universal, Android-specific, and iOS-specific options, with defaults and notes on usage.
---

Configure the SDK with universal parameters and with Android-specific and iOS-specific parameters.

> 📘 Note
>
> For instructions, see [Initialize the SDK](https://documentation.bloomreach.com/engagement/docs/maui-sdk-setup#initialize-the-sdk).

## Configuration parameters

The following parameters are specified in a `Configuration` object. For the complete definition, see [`BloomreachSDK/Lib/Models/Configuration.cs`](https://github.com/exponea/bloomreach-maui-sdk/blob/main/BloomreachSDK/Lib/Models/Configuration.cs).

* `ProjectToken` **(required)**
   * Your project token. You can find this in the {user.mkg} web app under **Project Settings** > **Access management** > **API**.

* `Authorization` **(required)**
   * Your {user.mkg} API key.
   * The token must be an {user.mkg} **public** key. For details, see [Mobile SDKs API Access Management](https://documentation.bloomreach.com/engagement/docs/mobile-sdks-api-access-management).
   * For more information, see [API authentication](https://documentation.bloomreach.com/engagement/reference/authentication#public-api-access).

* `BaseUrl`
  * Your API base URL. You can find it in the {user.mkg} web app under **Project Settings** > **Access management** > **API**.
  * Default value: `https://api.exponea.com`
  * If you have a custom base URL, you must set this property.

* `StreamId`
  * ID of the event stream ({user.dh}) to send data to instead of an {user.mkg} project. Create the configuration with `Configuration.ForStream("your-stream-id")`.
  * When it's set, the SDK ignores `ProjectToken`, `Authorization`, `ProjectRouteMap` and `AdvancedAuthEnabled`.
  * For details, see [Event streams and SDK auth tokens](https://documentation.bloomreach.com/engagement/docs/maui-sdk-authorization#event-streams-and-sdk-auth-tokens).

* `ProjectRouteMap`
  * To track some events to a different {user.mkg} project, define a mapping between event types and {user.mkg} projects.
  * An event is always tracked to the default project and any projects it's mapped to.
  * For details, see [Project mapping](https://documentation.bloomreach.com/engagement/docs/maui-sdk-project-mapping).

* `DefaultProperties`
  * A list of properties to include in all tracking events.
  * You can change these properties at runtime by calling `Bloomreach.BloomreachSDK.SetDefaultProperties`.

* `AllowDefaultCustomerProperties`
  * If `true`, default properties are also applied to the customer properties tracked by `IdentifyCustomer`.
  * Default value: `true`

* `AutomaticSessionTracking`
  * Flag to control the automatic tracking of `session_start` and `session_end` events.
  * Default value: `true`

* `SessionTimeout`
  * The session is the actual time spent in the app. It starts when the app is launched and ends when the app goes into the background.
  * When the app goes into the background, the SDK doesn't track the end of the session right away. It waits briefly for the user to come back first. Set this property to configure that timeout.
  * For more information, see [tracking sessions](https://documentation.bloomreach.com/engagement/docs/maui-sdk-tracking#sessions).
  * Default value: `60` seconds. SDK 1.x defaulted to `20` seconds on Android and `6` seconds on iOS.

* `ManualSessionAutoClose`
  * If `AutomaticSessionTracking` is `false` and you call `TrackSessionStart` while a session is still open, this property determines whether the SDK automatically tracks `session_end` for that session.
  * Default value: `true`

* `ApplicationId`
  * Identifies your app when several apps send push notification tokens to the same {user.mkg} project.
  * Must match the app ID configured in {user.mkg} under **Project Settings** > **Campaigns** > **Channels** > **Push Notifications**. Use only lowercase letters, numbers, `-`, and `.`. The maximum length is 50 characters.
  * Default value: `default-application`

* `RegenerateDeviceIdOnAnonymize`
  * If `true`, calling `Bloomreach.BloomreachSDK.Anonymize` also generates a new device ID.
  * Default value: `false`

* `TokenTrackFrequency`
  * Indicates the frequency with which the SDK should track the push notification token to {user.mkg}.
  * Default value: `TokenTrackFrequency.OnTokenChange`
  * Possible values:
    * `OnTokenChange` - tracks push token if it differs from a previously tracked one.
    * `EveryLaunch` - always tracks push token.
    * `Daily` - tracks push token once per day.

* `MaxTries`
  * Controls how many times the SDK attempts to flush an event before aborting. This is useful, for example, if the API is down or another temporary error occurs.
  * If the number of attempts exceeds this value, the SDK considers the data flushed and deletes it from the queue.
  * Default value:
    * **Android:** `10`
    * **iOS:** `5`

* `AdvancedAuthEnabled`
  * If set, the SDK uses advanced authorization for communication with the {user.mkg} APIs listed in [Customer token authorization](https://documentation.bloomreach.com/engagement/docs/maui-sdk-authorization#customer-token-authorization).
  * For details, see the [authorization documentation](https://documentation.bloomreach.com/engagement/docs/maui-sdk-authorization).
  * Event stream integrations ignore this option.

* `InAppContentBlockPlaceholdersAutoLoad`
  * IDs of in-app content block placeholders whose content the SDK loads when it's configured, so that the placeholders display without delay.
  * To prefetch placeholders at runtime, see [In-app content blocks](https://documentation.bloomreach.com/engagement/docs/maui-sdk-in-app-content-blocks).

### Android-specific configuration parameters

Specify the following parameters in the same `Configuration` object. The SDK applies them only on Android.

* `AutomaticPushNotification`
  * By default, the SDK sets up a Firebase service and tries to process push notifications sent from the {user.mkg} platform automatically. To opt out, set this to `false`.
  * On iOS, this option has no effect. Your `AppDelegate` passes push notifications to the SDK (see [iOS push notifications](https://documentation.bloomreach.com/engagement/docs/maui-sdk-push-ios)).
  * Default value: `true`

* `PushIcon`
  * Name of the drawable (or mipmap) resource used as the push notification icon, for example `push_icon`.

* `PushAccentColor`
  * Accent color of push notification icon and buttons.
  * This is a color value, not a resource ID. For example, use `System.Drawing.Color.FromArgb(0, 0, 255).ToArgb()` for blue.

* `PushAccentColorRGBA`
  * Accent color as a `"red, green, blue, alpha"` string with values from 0 to 255, for example `"161, 226, 200, 220"`. Overrides `PushAccentColor`.

* `PushAccentColorName`
  * Name of a color resource used as the accent color. Overrides `PushAccentColor`.

* `AllowWebViewCookies`
  * Allows cookies in the web views that show in-app messages, in-app content blocks and App Inbox messages.
  * Default value: `false`

* `HttpLoggingLevel`
  * Level of logging of the SDK's HTTP requests and responses: `HttpLoggingLevel.NONE`, `BASIC`, `HEADERS` or `BODY`.
  * Default value: `HttpLoggingLevel.BODY`

* `CampaignTTL`
  * Time in seconds for which the SDK keeps the data of a clicked campaign link and adds it to the next `session_start` event.
  * You can change it at runtime with `Bloomreach.BloomreachSDK.SetCampaignTTL(TimeSpan)`.
  * Default value: `10`

* `PushChannelName`
  * Name of the channel to be created for the push notifications.
  * Only available for API level 26+. For details, see [Create and manage notification channels](https://developer.android.com/training/notify-user/channels).

* `PushChannelDescription`
  * Description of the channel to be created for the push notifications.
  * Only available for API level 26+. For details, see [Create and manage notification channels](https://developer.android.com/training/notify-user/channels).

* `PushChannelId`
  * Channel ID for push notifications.
  * Only available for API level 26+. For details, see [Create and manage notification channels](https://developer.android.com/training/notify-user/channels).

* `PushNotificationImportance`
  * Notification importance for the notification channel.
  * Only available for API level 26+. For details, see [Create and manage notification channels](https://developer.android.com/training/notify-user/channels).

### iOS-specific configuration parameters

Specify the following parameters in the same `Configuration` object. The SDK applies them only on iOS.

* `RequirePushAuthorization`
  * The SDK can check the push notification authorization status ([Apple documentation](https://developer.apple.com/documentation/usernotifications/unnotificationsettings/1648391-authorizationstatus)) and track the push token only if the user is authorized to receive push notifications.
  * When disabled, the SDK automatically registers for push notifications on app start and tracks the token to {user.mkg}. This lets your app receive silent push notifications.
  * When enabled, the SDK automatically registers for push notifications if the app is authorized to show push notifications to the user.
  * Unless you're only using silent notifications, keep the default value `true`.
  * **Android:** This option has no effect. The SDK tracks the push token regardless of the notification permission.

* `AppGroup`
  * App group used for communication between the main app and notification extensions. This field is required for rich push notification setup.