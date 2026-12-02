---
title: Android push notifications for MAUI SDK
slug: maui-sdk-push-android
category:
  uri: /branches/2/categories/guides/Developers
parent:
  uri: maui-sdk-push-notifications
content:
  excerpt: Enable push notifications on Android using the MAUI SDK
---

The MAUI SDK relies on the [native Android SDK](https://documentation.bloomreach.com/engagement/docs/android-sdk) to handle push notifications on Android. This guide provides shortened instructions for Android within the context of the MAUI SDK and refers to the [push notifications documentation for the Android SDK](https://documentation.bloomreach.com/engagement/docs/android-sdk-push-notifications) for details.

> ❗️
>
> The behaviour of push notification delivery and click tracking may be affected by the tracking consent feature, which, if enabled, requires explicit consent for tracking. Refer to the [tracking consent documentation](https://documentation.bloomreach.com/engagement/docs/maui-sdk-tracking-consent) for details.

## Integration

Exponea Android SDK supports the following integrations:

- [Standard (Firebase) integration](#standard-firebase-integration)
- [Huawei integration](#huawei-integration)

### Standard (Firebase) integration

To be able to send [push notifications](https://documentation.bloomreach.com/engagement/docs/maui-sdk-push-notifications) from the {user.mkg} platform and receive them in your app on Android devices, you must:

1. Set up a Firebase project.
2. Implement Firebase messaging in your app.
3. Configure the Firebase Cloud Messaging integration in the {user.mkg} web app.

> 👍
>
> Google removed the FCM legacy API in June 2024, and {user.mkg} is now using Firebase HTTP v1 API.

#### Set up Firebase

1. Create a Firebase project and register your Android app in it with your app's package name (the `ApplicationId` in your project file). See [Add Firebase to your Android project](https://firebase.google.com/docs/android/setup#console) in the official Firebase documentation.
2. Download the generated `google-services.json` file and add it to your app, for example as `Platforms/Android/google-services.json`.
3. In your project file, include `google-services.json` with the `GoogleServicesJson` build action and reference the `Xamarin.Firebase.Messaging` NuGet package. The example app does it in [`ExampleApp.csproj`](https://github.com/exponea/bloomreach-maui-sdk/blob/main/ExampleApp/ExampleApp.csproj):

   ```xml
   <ItemGroup Condition="'$(TargetFramework)' == 'net10.0-android'">
       <GoogleServicesJson Include="Platforms\Android\google-services.json" />
       <PackageReference Include="Xamarin.Firebase.Messaging" Version="126.0.1" />
   </ItemGroup>
   ```

These steps replace the Gradle steps in [Set up Firebase](https://documentation.bloomreach.com/engagement/docs/android-sdk-firebase#set-up-firebase) of the Android SDK documentation, which don't apply to a MAUI app.

#### Implement Firebase messaging in your app

To handle incoming push messages, you must create and register a service that extends `FirebaseMessagingService`, which calls the SDK method `HandleRemoteMessage` when the message is received and `HandlePushToken` when the token is obtained from the Firebase:

```cs
...
using Android.App;
using Bloomreach;
using Firebase.Messaging;

namespace YourNameSpace
{
    [Service(Name = "yournamespace.ExampleFirebaseMessageService", Exported = false)]
    [IntentFilter(new[] { "com.google.firebase.MESSAGING_EVENT" })]
    public class ExampleFirebaseMessageService : FirebaseMessagingService {

            public override void OnMessageReceived(RemoteMessage message)
            {
                if (!Bloomreach.BloomreachSDK.HandleRemoteMessage(NotificationPayload.Parse(message.Data)))
                {
                    Console.WriteLine("Remote Message received without Bloomreach content");
                }
            }

            public override void OnNewToken(string token)
            {
                Bloomreach.BloomreachSDK.HandlePushToken(token);
            }
    }
}
```

`OnNewToken` is called only when Firebase creates a new token or changes it. To make sure the SDK has the current token, get it when your app starts and track it, as the example app does in [`MainActivity.cs`](https://github.com/exponea/bloomreach-maui-sdk/blob/main/ExampleApp/Platforms/Android/MainActivity.cs):

```cs
using Android.Content;
using Android.Gms.Common;
using Android.Gms.Extensions;
using Firebase.Messaging;
using Task = System.Threading.Tasks.Task;

public class MainActivity : MauiAppCompatActivity
{
    protected override void AttachBaseContext(Context? context)
    {
        base.AttachBaseContext(context);
        if (GoogleApiAvailability.Instance.IsGooglePlayServicesAvailable(this) == ConnectionResult.Success)
        {
            Task.Run(async () =>
            {
                var token = await FirebaseMessaging.Instance.GetToken();
                Bloomreach.BloomreachSDK.TrackPushToken(token.ToString()!);
            });
        }
    }
}
```

`TrackPushToken` tracks the token immediately, regardless of `TokenTrackFrequency`. To track it according to the configured frequency, call `HandlePushToken` instead.

#### Configure the Firebase Cloud Messaging integration in {user.mkg}

Follow the instructions in [Configure the Firebase Cloud Messaging integration](https://documentation.bloomreach.com/engagement/docs/android-sdk-firebase#configure-the-firebase-cloud-messaging-integration-in-usermkg) for the Android SDK.

### Huawei integration

> ❗️ Huawei push on .NET 10
>
> The `Huawei.Hms.*` NuGet packages still depend on the Android Support libraries, which .NET 9 and later reject (build error `XA1039`). Until a .NET 10-compatible HMS binding is available, you can't build the HMS message service below with them. The SDK's HMS methods (`HandleHmsPushToken`, `TrackHmsPushToken`, and `HandleRemoteMessage`) work once you have such a binding.

To be able to send [push notifications](https://documentation.bloomreach.com/engagement/docs/maui-sdk-push-notifications) from the {user.mkg} platform and receive them in your app on Huawei devices, you must:

1. Set up Huawei Mobile Services (HMS)
2. Implement HMS in your app.
3. Configure the Huawei Push Service integration in the {user.mkg} web app.

#### Set up Huawei Mobile Services

First, you must set up Huawei Mobile Services:

1. Register and set up a [Huawei Developer account](https://developer.huawei.com/consumer/en/console).
2. Create a Project and App in AppGallery Connect.
3. Generate and configure a Signing Certificate.
4. Enable Push Kit in AppGallery Connect APIs.
5. Add the generated `agconnect-services.json` to your app. The example app loads it from `Platforms/Android/Assets` with [`HmsLazyInputStream.cs`](https://github.com/exponea/bloomreach-maui-sdk/blob/main/ExampleApp/Platforms/Android/HmsLazyInputStream.cs).
6. Configure the Signing Information in your app.

> 📘
>
> For detailed instructions, see [Preparations for Integrating HUAWEI HMS Core](https://developer.huawei.com/consumer/en/codelab/HMSPreparation/index.html#0) in the official HMS documentation.

We also recommend adding this attribute to a C# file in your Android platform code, for example `Platforms/Android/MainApplication.cs`:

```cs
[assembly: MetaData("push_kit_auto_init_enabled", Value = "true")]
```

#### Implement HMS Message Service in your app

To handle incoming push messages, you must create and register a service that extends HmsMessageService, which calls the SDK method `HandleRemoteMessage` when the message is received and `HandleHmsPushToken` when the token is obtained from the Huawei Messaging Service.

``` csharp
...
using Android.App;
using Bloomreach;
using Huawei.Hms.Push;

namespace YourNameSpace
{
[Service(Name = "yournamespace.ExampleHuaweiMessageService", Exported = false)]
    [IntentFilter(new[] { "com.huawei.push.action.MESSAGING_EVENT" })]
    public class ExampleHuaweiMessageService : HmsMessageService {

            public override void OnMessageReceived(RemoteMessage message)
            {
                if (!Bloomreach.BloomreachSDK.HandleRemoteMessage(NotificationPayload.Parse(message.DataOfMap)))
                {
                    Console.WriteLine("Remote Message received without Bloomreach content");
                }
            }

            public override void OnNewToken(string token)
            {
                Bloomreach.BloomreachSDK.HandleHmsPushToken(token);
            }
    }
}
```

The SDK will only handle push notification messages sent from the {user.mkg} platform. A helper method `IsBloomreachNotification()` is also provided.

#### Configure the Huawei Push Service integration in {user.mkg}

Follow the instructions in [Configure the Huawei Push Service integration](https://documentation.bloomreach.com/engagement/docs/android-sdk-huawei#configure-the-huawei-push-service-integration-in-usermkg) for the Android SDK.

### Request notification permission

As of Android 13 (API level 33), the user must grant the runtime permission `POST_NOTIFICATIONS` for your app to show push notifications. The SDK declares the permission in its manifest, but your app must ask the user for it. Use the SDK method:

```cs
var granted = await Bloomreach.BloomreachSDK.RequestPushAuthorization();
```

The result is as follows:

- Below Android 13, no permission is needed and the method returns `true`.
- On Android 13 and higher, the method shows the system dialog and returns the user's decision. If the user already granted the permission, it returns `true` without showing the dialog.

#### Notification permission and token validity

On Android 13 and higher, your app can't show push notifications until the user grants the permission, even if its push token is valid. The same applies on any Android version when the user turns off notifications for your app in the system settings.

The SDK tracks the push token regardless of the permission. Every `notification_state` event reports the current state in its `valid` and `description` properties:

- `valid: true`, `description: "Permission granted"`: you can send both alert and silent push notifications to the token.
- `valid: false`, `description: "Permission denied"`: the user denied or hasn't granted the permission yet, or notifications are turned off for your app. You can send only silent push notifications to the token.

For details, see [Token tracking via notification_state event](https://documentation.bloomreach.com/engagement/docs/android-sdk-push-notifications#token-tracking-via-notification_state-event) in the Android SDK documentation.

## Customization

### Configure automatic push notification tracking

By default, the SDK tracks push notifications automatically. In the [SDK configuration](https://documentation.bloomreach.com/engagement/docs/maui-sdk-configuration), you can set the desired frequency using the `TokenTrackFrequency` property (default value is `TokenTrackFrequency.OnTokenChange`). `GetTokenTrackFrequency()` returns the frequency in use. You can also disable automatic push notification tracking by setting the Boolean value of the `AutomaticPushNotification` property to `false`.

To change this setting while the app runs, call `SetAutoPushNotification(false)` (or `true`). `IsAutoPushNotification()` returns the current value. Both are Android only: iOS ignores `SetAutoPushNotification`, and `IsAutoPushNotification` returns `false` there.

If `AutomaticPushNotification` is enabled, the SDK will display push notifications from {user.mkg} and track a "campaign" event for every delivered/opened push notification with the relevant properties.

> ❗️
>
> The behaviour of push notification delivery and click tracking may be affected by the tracking consent feature, which, if enabled, requires explicit consent for tracking. Refer to the [tracking consent documentation](https://documentation.bloomreach.com/engagement/docs/maui-sdk-tracking-consent) for details.

### Respond to push notifications

When [creating a push notification](https://documentation.bloomreach.com/engagement/docs/mobile-push-notifications#create-and-configure-notifications) in the {user.mkg} web app, you can choose from three different actions to be performed when tapping the notification or additional buttons displayed with the notification.

#### Open app

The "Open app" action opens your app's launcher activity; no code is required. To read the push notification's data, set a listener with `SetOpenedPushCallback` as described in [Respond to push notification interactions](https://documentation.bloomreach.com/engagement/docs/maui-sdk-push-notifications#respond-to-push-notification-interactions). The SDK calls it with `ActionType` `app`, and `Attributes` contains the push notification's additional data.

#### Deep link

The "Deep link" action creates a "view" intent that contains the URL specified when setting up the action in {user.mkg}. To respond to this intent, create an intent filter on the activity that handles it:

```cs
[IntentFilter(new[] { Intent.ActionView },
        Categories = new[] { Intent.CategoryDefault, Intent.CategoryBrowsable },
        DataScheme = "your_scheme",
        DataHost = "your_host",
        DataPathPattern = "your_path_pattern",
        AutoVerify = true
    )]
    public class MainActivity : MauiAppCompatActivity
    {
        ...
```

Set `LaunchMode = LaunchMode.SingleTask` on this activity so that a link opened while your app runs reaches the running activity, and read the link in both `OnCreate` and `OnNewIntent`, as shown in [Track Android App Links](https://documentation.bloomreach.com/engagement/docs/maui-sdk-links#track-android-app-links). The listener set with `SetOpenedPushCallback` also receives the link in `Url`, with `ActionType` `deeplink`.

#### Open web browser

The "Open web browser" action is handled automatically by the SDK and no work is required from the developer to handle it.

### Campaign data of clicked push notifications

When the user clicks a push notification, the SDK keeps its campaign data (the UTM parameters) and adds it to the next `session_start` event if that event is tracked within the time set by `CampaignTTL` (10 seconds by default, see [Android-specific configuration parameters](https://documentation.bloomreach.com/engagement/docs/maui-sdk-configuration#android-specific-configuration-parameters)). To change this time while the app runs, call `SetCampaignTTL`. It's available on Android only; iOS ignores it.

```cs
Bloomreach.BloomreachSDK.SetCampaignTTL(TimeSpan.FromSeconds(30));
```

### Handle additional data payload

When [creating a push notification](https://documentation.bloomreach.com/engagement/docs/mobile-push-notifications#create-and-configure-notifications) in the {user.mkg} web app, you can set it up to contain additional data. Whenever a notification with additional data arrives, the SDK calls the listener you set with `Bloomreach.BloomreachSDK.SetReceivedPushCallback`. The additional data is in `payload.RawData`, an `IDictionary<string, object>`.

```cs
Bloomreach.BloomreachSDK.SetReceivedPushCallback(payload =>
{
    IDictionary<string, object> extra = payload.RawData;
    // handle extra values
});
```

If additional data arrives while no listener is set, the SDK keeps the latest data and passes it to the listener as soon as you set one.

### Silent push notifications

The {user.mkg} web app allows you to set up silent push notifications, which aren't displayed to the user. The SDK tracks a `campaign` event when a silent push notification is delivered. Silent push notifications can't be opened, but if you have set up extra data in the payload, the SDK calls the listener set with `SetReceivedPushCallback` as described in [Handle additional data payload](#handle-additional-data-payload).

### Manually track push notifications

If you disable [automatic push notification tracking](#configure-automatic-push-notification-tracking) or if you want to track push notifications from other providers, you can manually track events related to push notifications.

#### Track push token (FCM)

Use the `TrackPushToken` method to manually track the FCM push token:

```cs
Bloomreach.BloomreachSDK.TrackPushToken("382d4221-3441-44b7-a676-3eb5f515157f");
```

Invoking this method will track the push token immediately regardless of the [SDK configuration](https://documentation.bloomreach.com/engagement/docs/maui-sdk-configuration) for `TokenTrackFrequency`.

#### Track push token (HMS)

Use the `TrackHmsPushToken` method to manually track the HMS push token. Like `TrackPushToken`, it tracks the token immediately regardless of `TokenTrackFrequency`. It's available on Android only.

```cs
Bloomreach.BloomreachSDK.TrackHmsPushToken("382d4221-3441-44b7-a676-3eb5f515157f");
```

#### Track delivered push notification

Use the `TrackDeliveredPush` method to manually track a delivered push notification:

```cs
Bloomreach.BloomreachSDK.TrackDeliveredPush(NotificationPayload.Parse(data));
```

#### Track clicked push notification

Use the `TrackClickedPush` method to manually track a clicked push notification:

```cs
Bloomreach.BloomreachSDK.TrackClickedPush(new NotificationAction("action", "name", "url").WithAttributes(data));
```

The SDK tracks the action's `ActionName` as the `cta` property and its `Url` as the `url` property of the clicked `campaign` event.

`HandlePushNotificationOpened` tracks a clicked push notification in the same way on Android. `HandlePushNotificationOpenedWithoutTrackingConsent` does the same regardless of tracking consent, like `TrackClickedPushWithoutTrackingConsent`.

> ❗️
>
> The behaviour of push notification delivery and click tracking may be affected by the tracking consent feature, which, if enabled, requires explicit consent for tracking. Refer to the [tracking consent documentation](https://documentation.bloomreach.com/engagement/docs/maui-sdk-tracking-consent) for details.

## Troubleshooting

### Push notification token is missing after StopIntegration

`StopIntegration` clears the push token the SDK stored. If you call `Configure` again later while the app is running, the SDK starts without a token, although Firebase still holds a valid one and doesn't call `OnNewToken` for it again. Track the token again after each new `Configure`:

```cs
using Android.Gms.Extensions;
using Firebase.Messaging;

Bloomreach.BloomreachSDK.Configure(config);
var token = await FirebaseMessaging.Instance.GetToken();
Bloomreach.BloomreachSDK.TrackPushToken(token.ToString()!);
```

With Huawei Mobile Services, call `TrackHmsPushToken` with the HMS token instead.

`Anonymize` keeps the stored token and tracks it for the new anonymous customer, so you don't need to track it again after `Anonymize`. For details, see [Re-tracking the push token after stopIntegration()](https://documentation.bloomreach.com/engagement/docs/android-sdk-tracking#re-tracking-the-push-token-after-stopintegration) in the Android SDK documentation.
