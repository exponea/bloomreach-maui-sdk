---
title: Push notifications for MAUI SDK
slug: maui-sdk-push-notifications
category:
  uri: /branches/2/categories/guides/Developers
parent:
  uri: maui-sdk
content:
  excerpt: Add push notifications to your MAUI app with the Bloomreach MAUI SDK. Run the push setup self-check and respond to opened and received push notifications.
---

{user.mkg} enables sending push notifications to your app users using [scenarios](https://documentation.bloomreach.com/engagement/docs/scenarios-1). The mobile app handles the push message using the SDK and renders the notification on the customer's device.

Push notifications can also be silent. Silent push notifications only update the app's interface or trigger a background task.

> 📘 Note
>
> To learn how to create push notifications in the {user.mkg} web app, see [Mobile push notifications](https://documentation.bloomreach.com/engagement/docs/mobile-push-notifications#create-and-configure-notifications).
>
> Also see [Mobile push notifications FAQ](https://support.bloomreach.com/hc/en-us/articles/18152713374877-Mobile-Push-Notifications-FAQ) at {user.br} Support Help Center.

## Integration

The MAUI SDK relies on the underlying native Android and iOS platforms to handle push notifications.

The following pages describe the steps to add the minimum push notification functionality (receive alert notifications) to your app on each platform:

- [Android push notifications](https://documentation.bloomreach.com/engagement/docs/maui-sdk-push-android)
- [iOS push notifications](https://documentation.bloomreach.com/engagement/docs/maui-sdk-push-ios)

### Push setup self-check

The SDK can check your push notification setup for you. The self-check tracks the push token and asks the {user.mkg} backend to send a silent push notification to the device. It then checks that the app is ready to open push notifications and shows the result in an alert.

To enable the self-check, call `SetCheckPushSetup(true)` **before** you [initialize the SDK](https://documentation.bloomreach.com/engagement/docs/maui-sdk-setup#initialize-the-sdk). `GetCheckPushSetup()` returns the current value.

```cs
Bloomreach.BloomreachSDK.SetCheckPushSetup(true);
Bloomreach.BloomreachSDK.Configure(config);
```

- **Android:** the self-check runs only in debug builds of your app.
- **iOS:** the self-check currently doesn't run. The MAUI SDK configures the native iOS SDK through a path that skips it, so `SetCheckPushSetup` has no effect. Send a test push notification from {user.mkg} to verify your setup instead.

We recommend turning the self-check on while you implement push notifications for the first time or while you troubleshoot them.

## Customization

After you integrate the minimum push notification functionality, you can implement the following customizations.

### Respond to push notification interactions

After you follow the integration steps for each platform, your app can receive push notifications.

To respond to a push notification interaction, set up a listener using `Bloomreach.BloomreachSDK.SetOpenedPushCallback()`:

```cs
Bloomreach.BloomreachSDK.SetOpenedPushCallback(action =>
{
    switch (action.ActionType)
    {
        case "app":
            // last push directed user to your app with no link
            // log data defined on Bloomreach backend
            Console.WriteLine(action.Attributes);
            break;
        case "deeplink":
            // last push directed user to your app with deeplink
            Console.WriteLine(action.Url);
            break;
        case "web":
            // last push directed user to web, nothing to do here
            Console.WriteLine(action.Url);
            break;
    }
});
```

The `NotificationAction` passed to the listener contains:

- `ActionType`: `app`, `deeplink`, or `web`.
- `Url`: the link of a `deeplink` or `web` action.
- `Attributes`: the additional data of the push notification.
- `ActionName`: the title of the action button the user tapped, if any. Android only; it's `null` on iOS.

`NotificationAction` also has an `ActionIdentifier` property. It's set only when you create the action on iOS with `NotificationAction.Parse(UNNotificationResponse)` in your app delegate. It contains the response's action identifier. That's the identifier of the tapped button, or the default action identifier if the user tapped the notification itself.

We recommend registering the listener as soon as possible to ensure proper app flow. However, the SDK holds the last push notification and calls the listener once you register it. To stop receiving opened push notifications, call `Bloomreach.BloomreachSDK.RemoveOpenedPushCallback()`.

### Respond to received push notifications

To respond to received push notifications, set up a listener using `Bloomreach.BloomreachSDK.SetReceivedPushCallback`. This is especially useful for silent push notifications.

```cs
Bloomreach.BloomreachSDK.SetReceivedPushCallback(payload =>
{
    foreach (var entry in payload.RawData)
    {
        Console.WriteLine($"Push Extra: {entry.Key} : {entry.Value} ");
    }
});
```

`payload.RawData` contains the additional data of the push notification. The platform determines when the SDK calls the listener:

- **Android:** for every push notification from {user.mkg} that contains additional data, whether it's shown or silent. If no listener is set when a push notification arrives, the SDK keeps only the latest data and passes it to the listener once you set one.
- **iOS:** only for silent push notifications. Your app delegate passes them to the SDK with `HandlePushNotificationOpened`. For details, see [iOS push notifications](https://documentation.bloomreach.com/engagement/docs/maui-sdk-push-ios#step-2-implement-application-delegate-methods). If no listener is set, the SDK keeps all of them and passes them to the listener once you set one.

We recommend registering the listener as soon as possible to ensure proper app flow. To stop receiving received push notifications, call `Bloomreach.BloomreachSDK.RemoveReceivedPushCallback()`.
