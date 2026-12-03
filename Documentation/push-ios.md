---
title: iOS push notifications for MAUI SDK
slug: maui-sdk-push-ios
category:
  uri: /branches/2/categories/guides/Developers
parent:
  uri: maui-sdk-push-notifications
content:
  excerpt: "Set up iOS push notifications with the Bloomreach MAUI SDK: enable capabilities, implement app delegate methods, add rich push extensions, and show alerts."
---

The MAUI SDK relies on the native iOS SDK to handle push notifications on iOS. These shortened instructions cover iOS within the context of the MAUI SDK. For details, see the [push notifications documentation for the iOS SDK](https://documentation.bloomreach.com/engagement/docs/ios-sdk-push-notifications).

## Prerequisites

To send push notifications to iOS devices from {user.mkg}, you must:

- Obtain an Apple Push Notification service (APNs) authentication token signing key.
- Add and configure the Apple Push Notification Service integration in the {user.mkg} web app.

> 📘 Note
>
> Follow the instructions in [Configure Apple Push Notification Service](https://documentation.bloomreach.com/engagement/docs/ios-sdk-configure-apns) in the native iOS SDK documentation if you haven't set this up yet.

## Integration

Add the minimum push notification functionality (receive alert notifications) to your app.

### Step 1: Enable push capabilities

A MAUI app has no Xcode target, so you declare the capabilities in your project's files:

- **Push Notifications**: the `aps-environment` entitlement.
   Required for alert push notifications.
- **App Groups**: the `com.apple.security.application-groups` entitlement with a new app group for your app.
   Required for app extensions that handle push notification delivery and rich content.
- **Background Modes** with **Remote notifications**: the `remote-notification` value in `UIBackgroundModes` in `Platforms/iOS/Info.plist`.
   Required for silent push notifications.

Add the entitlements to `Platforms/iOS/Entitlements.plist`. MAUI uses this file automatically when it exists. Use `development` as the `aps-environment` value for development builds and `production` for distribution builds.

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0">
<dict>
    <key>aps-environment</key>
    <string>development</string>
    <key>com.apple.security.application-groups</key>
    <array>
        <string>group.your.app.group</string>
    </array>
</dict>
</plist>
```

The example app names this file `Entitlements.Device.plist` and sets `CodesignEntitlements` only for device builds, so simulator builds don't need a provisioning profile. See [`ExampleApp.csproj`](https://github.com/exponea/bloomreach-maui-sdk/blob/main/ExampleApp/ExampleApp.csproj).

Add the background mode to `Platforms/iOS/Info.plist`:

```xml
<key>UIBackgroundModes</key>
<array>
    <string>remote-notification</string>
</array>
```

> 🚧 Apple developer account
>
> An Apple developer account with a paid membership is required for the **Push Notifications** capability. Enable the **Push Notifications** and **App Groups** capabilities for your app ID in your Apple developer account, and use a provisioning profile that includes them.

### Step 2: Implement application delegate methods

For your app to respond to push notification-related events, its `AppDelegate` must implement several methods. For details, see the [native iOS SDK documentation](https://documentation.bloomreach.com/engagement/docs/ios-sdk-push-notifications#step-3-implement-application-delegate-methods). The methods are:

- `RegisteredForRemoteNotifications` is called when your app registers for push notifications.
- `DidReceiveRemoteNotification` is called for silent push notifications and alert push notifications while your app is open.
- `DidReceiveNotificationResponse` is called when a user opens an alert push notification.

```cs
using Bloomreach;
using Foundation;
using UIKit;
using UserNotifications;

namespace YourNamespace;

[Register("AppDelegate")]
public class AppDelegate : MauiUIApplicationDelegate, IUNUserNotificationCenterDelegate
{
    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

    public override bool FinishedLaunching(UIApplication application, NSDictionary? launchOptions)
    {
        UNUserNotificationCenter.Current.Delegate = this;
        return base.FinishedLaunching(application, launchOptions);
    }

    [Export("application:didReceiveRemoteNotification:fetchCompletionHandler:")]
    public void DidReceiveRemoteNotification(UIApplication application, NSDictionary userInfo, Action<UIBackgroundFetchResult> completionHandler)
    {
        // Notification is automatically 'opened' if not shown:
        // - is silent push
        // - foreground app is not showing notification (default 'willPresentNotification' behaviour)
        Bloomreach.BloomreachSDK.HandlePushNotificationOpened(NotificationAction.Parse(userInfo));
        completionHandler(UIBackgroundFetchResult.NewData);
    }

    [Export("userNotificationCenter:didReceiveNotificationResponse:withCompletionHandler:")]
    public void DidReceiveNotificationResponse(UNUserNotificationCenter center, UNNotificationResponse response, Action completionHandler)
    {
        // Notification is opened by user interaction
        Bloomreach.BloomreachSDK.HandlePushNotificationOpened(NotificationAction.Parse(response));
        completionHandler();
    }

    [Export("application:didRegisterForRemoteNotificationsWithDeviceToken:")]
    public void RegisteredForRemoteNotifications(UIApplication application, NSData deviceToken)
    {
        Bloomreach.BloomreachSDK.HandlePushToken(deviceToken);
    }
}
```

Make sure that:

- Your `RegisteredForRemoteNotifications` delegate method calls `HandlePushToken`.
- Your `DidReceiveRemoteNotification` and `DidReceiveNotificationResponse` methods call `HandlePushNotificationOpened`.
- You call `UNUserNotificationCenter.Current.Delegate = this;`.

### Step 3: Configure app group

When you [initialize the SDK](https://documentation.bloomreach.com/engagement/docs/maui-sdk-setup#initialize-the-sdk), you must set the `AppGroup` property to the app group you created in [step 1](#step-1-enable-push-capabilities):

```cs
var config = new Configuration("YOUR_PROJECT_TOKEN", "YOUR_API_KEY", "YOUR_API_BASE_URL")
{
    AppGroup = "group.your.app.group"
};
Bloomreach.BloomreachSDK.Configure(config);
```

### Step 4: Request notification permission

Your app requires explicit permission from the user to receive "alert" notifications that are visible to the user.

Request it with the SDK method:

```cs
var granted = await Bloomreach.BloomreachSDK.RequestPushAuthorization();
```

The SDK asks the user to allow alerts, badges, and sounds, and returns whether the user allowed them. If the user did, the SDK also registers your app for remote notifications. iOS then passes the push token to `RegisteredForRemoteNotifications` in your app delegate. For details, see [step 2](#step-2-implement-application-delegate-methods).

> 📘 Push token tracking
>
> The SDK tracks the push token in a `notification_state` event. Its `valid` and `description` properties show whether the user allowed notifications. See [Token tracking via notification_state event](https://documentation.bloomreach.com/engagement/docs/ios-sdk-push-notifications#token-tracking-via-notification_state-event) in the iOS SDK documentation.

### Checklist

 - [ ] {user.mkg} should now be able to send push notifications to iOS devices. For instructions, see the [Creating a new notification](https://documentation.bloomreach.com/engagement/docs/mobile-push-notifications#create-and-configure-notifications) guide.
 - [ ] At this point, your app doesn't show images or actions in push notifications. Follow the instructions to implement [rich push notifications](#rich-push-notifications) if you want to support this.

## Customization

After you integrate the minimum push notification functionality, you can implement the following customizations.

### Handle received push notifications

The SDK provides methods to handle push notification data and invoke actions.

```cs
using Bloomreach;
using Foundation;
using UIKit;
using UserNotifications;

namespace YourNamespace;

[Register("AppDelegate")]
public class AppDelegate : MauiUIApplicationDelegate, IUNUserNotificationCenterDelegate
{
    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

    public override bool FinishedLaunching(UIApplication application, NSDictionary? launchOptions)
    {
        UNUserNotificationCenter.Current.Delegate = this;
        return base.FinishedLaunching(application, launchOptions);
    }

    [Export("application:didReceiveRemoteNotification:fetchCompletionHandler:")]
    public void DidReceiveRemoteNotification(UIApplication application, NSDictionary userInfo, Action<UIBackgroundFetchResult> completionHandler)
    {
        // Notification is automatically 'opened' if not shown:
        // - is silent push
        // - foreground app is not showing notification (default 'willPresentNotification' behaviour)
        Bloomreach.BloomreachSDK.HandlePushNotificationOpened(NotificationAction.Parse(userInfo));
        completionHandler(UIBackgroundFetchResult.NewData);
    }

    [Export("userNotificationCenter:didReceiveNotificationResponse:withCompletionHandler:")]
    public void DidReceiveNotificationResponse(UNUserNotificationCenter center, UNNotificationResponse response, Action completionHandler)
    {
        // Notification is opened by user interaction
        Bloomreach.BloomreachSDK.HandlePushNotificationOpened(NotificationAction.Parse(response));
        completionHandler();
    }
}
```

### Silent push notifications

Silent push notifications don't trigger any visible or audible notifications on the device. They wake up the app so it can perform tasks in the background.

The app must track the push token to the {user.mkg} backend to receive push notifications. The SDK does this automatically only when two conditions are met. Push notification tracking must be enabled and properly implemented, and the app must be [authorized](#step-4-request-notification-permission) to receive alert push notifications.

Silent push notifications don't require authorization. To track the push token even when the app isn't authorized, set the configuration variable `RequirePushAuthorization` to `false`. The SDK then registers for push notifications and tracks the push token at app startup. Until the user allows notifications, the `notification_state` event reports the token with `valid` set to `false`.

``` cs
var config = new Configuration("YOUR_PROJECT_TOKEN", "YOUR_API_KEY", "YOUR_API_BASE_URL")
{
    AppGroup = "group.your.app.group",
    RequirePushAuthorization = false
};
Bloomreach.BloomreachSDK.Configure(config);
```

Silent push notifications require the `remote-notification` background mode in `Info.plist` (see [step 1](#step-1-enable-push-capabilities)).

> 🚧 Important
>
> The [official Apple documentation](https://developer.apple.com/documentation/usernotifications/setting_up_a_remote_notification_server/pushing_background_updates_to_your_app) states that you shouldn't try to send more than two or three notifications per hour.

### Rich push notifications

Rich push notifications can contain images and buttons. To enable this functionality, you must add two app extensions: a **Notification Service Extension** and a **Notification Content Extension**.

Create each extension as a separate .NET iOS project, for example with the .NET templates:

```shell
dotnet new ios-notification-service-extension -o YourPushServiceExtension
dotnet new ios-notification-content-extension -o YourPushContentExtension
```

> 🚧 Same minimum iOS version
>
> Set `SupportedOSPlatformVersion` in each extension project to the same value as in your app's project.

Both extensions use the same `BloomreachSDK` package as your app to process notifications and handle timeouts. Add it to each extension project, for example by running `dotnet add package BloomreachSDK` in the extension's folder.

#### Step 1: Create a Notification Service Extension

This type of extension lets you customize the content of a push notification before it's displayed to the user.

Create a new Notification Service Extension. Add the app group you created in [step 1 of the integration](#step-1-enable-push-capabilities) to its entitlements. To do so, create an `Entitlements.plist` in the extension project with the `com.apple.security.application-groups` entitlement, and set `CodesignEntitlements` to it in the extension's project file.

See [`ExamplePushServiceExtension.csproj`](https://github.com/exponea/bloomreach-maui-sdk/blob/main/ExamplePushServiceExtension/ExamplePushServiceExtension.csproj) in the example app.

Implement the extension as follows:

```cs
using Bloomreach;
using Foundation;
using ObjCRuntime;
using UserNotifications;

namespace ExamplePushServiceExtension
{
    [Register("NotificationService")]
    public class NotificationService : UNNotificationServiceExtension
    {

        #region Constructors
        protected NotificationService(NativeHandle handle) : base(handle)
        {
            // Note: this .ctor should not contain any initialization logic.
        }
        #endregion

        #region Override Methods
        public override void DidReceiveNotificationRequest(UNNotificationRequest request, Action<UNNotificationContent> contentHandler)
        {
            if (!Bloomreach.BloomreachSDK.HandleRemoteMessage("group.your.app.group", request, contentHandler))
            {
                Console.WriteLine("Remote Message received without Bloomreach content");
            }
        }

        public override void TimeWillExpire()
        {
            Bloomreach.BloomreachSDK.HandleRemoteMessageTimeWillExpire();
        }
        #endregion
    }
}
```

> 📘 Note
>
> For a reference implementation, see [`ExampleNotificationService.cs`](https://github.com/exponea/bloomreach-maui-sdk/blob/main/ExamplePushServiceExtension/ExampleNotificationService.cs) in the [example app](https://documentation.bloomreach.com/engagement/docs/maui-sdk-example-app).

#### Step 2: Create a Notification Content Extension

This type of extension lets you customize the way a push notification is presented to the user.

The template creates a `MainInterface.storyboard` file. Delete it. You don't need it.

Now modify the default view controller implementation.

The service extension you created in the previous step changes the notification `categoryIdentifier` to `EXPONEA_ACTIONABLE`. You must configure the content extension to display push notifications with that category.

Open `Info.plist` in the content extension project and make these changes:

1. Under `NSExtension` > `NSExtensionAttributes`, set `UNNotificationExtensionCategory` to `EXPONEA_ACTIONABLE`.
2. Under `NSExtension`, remove `NSExtensionMainStoryboard`.
3. Under `NSExtension`, add `NSExtensionPrincipalClass` and set its value to the name in your view controller's `[Register]` attribute, for example, `NotificationViewController`.

```xml
<key>NSExtension</key>
<dict>
    <key>NSExtensionAttributes</key>
    <dict>
        <key>UNNotificationExtensionCategory</key>
        <string>EXPONEA_ACTIONABLE</string>
        <key>UNNotificationExtensionInitialContentSizeRatio</key>
        <real>0</real>
        <key>UNNotificationExtensionUserInteractionEnabled</key>
        <true/>
        <key>UNNotificationExtensionDefaultContentHidden</key>
        <true/>
    </dict>
    <key>NSExtensionPointIdentifier</key>
    <string>com.apple.usernotifications.content-extension</string>
    <key>NSExtensionPrincipalClass</key>
    <string>NotificationViewController</string>
</dict>
```

Notice the parameter `UNNotificationExtensionInitialContentSizeRatio`, which has the default value `1`. It specifies the ratio between the width and height of the content in the push notification. By default, the content is as high as it's wide. This setting isn't part of the SDK, but it can cause unwanted blank space when no image is present.

To make the height dynamic, change this value to `0`. The notification then scales to the correct height if an image is present, and shows no blank space if there isn't one.

We also recommend setting `UNNotificationExtensionUserInteractionEnabled` and `UNNotificationExtensionDefaultContentHidden` attributes to `true`.

Your view controller class should forward the notification to the SDK, which renders the rich notification:

```cs
using System;
using Foundation;
using ObjCRuntime;
using UIKit;
using UserNotifications;
using UserNotificationsUI;

namespace ExamplePushContentExtension
{

    [Register("NotificationViewController")]
    public class NotificationViewController : UIViewController, IUNNotificationContentExtension
    {

        protected internal NotificationViewController(NativeHandle handle) : base(handle)
        {
            // Note: this .ctor should not contain any initialization logic.
        }

        public override void ViewDidLoad()
        {
            base.ViewDidLoad();
            // Do any required interface initialization here.
        }

        public void DidReceiveNotification(UNNotification notification)
        {
            Bloomreach.BloomreachSDK.HandleNotificationReceived(notification, ExtensionContext, this);
        }
    }
}
```

> 📘 Note
>
> For a reference implementation, see [`NotificationViewController.cs`](https://github.com/exponea/bloomreach-maui-sdk/blob/main/ExamplePushContentExtension/NotificationViewController.cs) in the [example app](https://documentation.bloomreach.com/engagement/docs/maui-sdk-example-app).

#### Step 3: Embed the extensions in your app

Reference both extension projects from your app's project file with `IsAppExtension`, as the example app does in [`ExampleApp.csproj`](https://github.com/exponea/bloomreach-maui-sdk/blob/main/ExampleApp/ExampleApp.csproj):

```xml
<ItemGroup Condition="$(TargetFramework.Contains('-ios'))">
    <ProjectReference Include="..\YourPushServiceExtension\YourPushServiceExtension.csproj">
        <IsAppExtension>true</IsAppExtension>
        <IsWatchApp>false</IsWatchApp>
    </ProjectReference>
    <ProjectReference Include="..\YourPushContentExtension\YourPushContentExtension.csproj">
        <IsAppExtension>true</IsAppExtension>
        <IsWatchApp>false</IsWatchApp>
    </ProjectReference>
</ItemGroup>
```

Without these references, your app builds and runs, but it doesn't contain the extensions. Push notifications show without images and buttons, and their delivery isn't tracked.

Also check the following:

- The `ApplicationId` of each extension starts with your app's `ApplicationId` followed by a suffix, for example `com.example.app.notification-service`. iOS doesn't install an app whose extension IDs don't start with the app's ID.
- `NSExtensionPrincipalClass` in each extension's `Info.plist` matches the name in the `[Register]` attribute of its class, for example `NotificationService` for `[Register("NotificationService")]`. Otherwise, iOS can't start the extension.
- The app ID of the service extension has the **App Groups** capability with the same app group in your Apple developer account.

#### Checklist

- [ ] Check that push notifications with images and buttons sent from {user.mkg} are correctly displayed on your device. Push delivery tracking should work.
- [ ] If you don't see buttons in the expanded push notification, the content extension is **not** running. Double-check `UNNotificationExtensionCategory` in `Info.plist`. Notice the placement inside `NSExtensionAttributes`. Check that:
    - `SupportedOSPlatformVersion` is the same for the extensions and the main app.
    - The extensions are embedded as described in [step 3](#step-3-embed-the-extensions-in-your-app).

### Track delivered notifications

To track the delivery of push notifications, implement a **Notification Service Extension** as described in [Rich push notifications](#rich-push-notifications).

> 🚧 Important
>
> The behavior of push notification delivery and click tracking may be affected by the tracking consent feature, which, if enabled, requires explicit consent for tracking. For details, see the [tracking consent](https://documentation.bloomreach.com/engagement/docs/maui-sdk-tracking-consent) documentation.

### Show foreground notifications

If your app is in the foreground when a notification arrives, the shared user notification center calls `userNotificationCenter:willPresentNotification:withCompletionHandler`. This method asks the delegate how to handle the notification. For more information, see the [Apple documentation](https://developer.apple.com/documentation/usernotifications/unusernotificationcenterdelegate/1649518-usernotificationcenter?language=objc).

If you want to show a notification in foreground mode, override the behavior as follows:

```cs
[Export("userNotificationCenter:willPresentNotification:withCompletionHandler:")]
public void WillPresentNotification(UNUserNotificationCenter notificationCenter, UNNotification notification,Action<UNNotificationPresentationOptions> completionHandler)
{
    completionHandler(
        UNNotificationPresentationOptions.Banner
        | UNNotificationPresentationOptions.List
        | UNNotificationPresentationOptions.Sound
    );
}
```

## Advanced use cases

### Multiple push notification sources

The SDK only handles push notifications sent from the {user.mkg} platform. If you use platforms other than {user.mkg} to send push notifications, you must implement some of the notification handling logic yourself.

#### Conditional processing

[Step 2 (Implement application delegate methods)](#step-2-implement-application-delegate-methods) describes the delegate methods that {user.mkg} push notification handling requires. In your delegate implementations, you can use the `Bloomreach.BloomreachSDK.IsBloomreachNotification(NotificationPayload.Parse(userInfo))` method to check whether an incoming notification comes from {user.mkg}. If it doesn't, process the notification with an implementation for a different notification source.

#### Manual tracking

On iOS, there's no switch to turn off push notification tracking. `AutomaticPushNotification` and `SetAutoPushNotification` have no effect. The SDK tracks push notifications through the calls you make. These are `HandlePushToken` and `HandlePushNotificationOpened` in your app delegate, and `HandleRemoteMessage` in the notification service extension.

To track push notification events manually instead, replace these calls with `Bloomreach.BloomreachSDK.TrackPushToken`, `Bloomreach.BloomreachSDK.TrackDeliveredPush`, and `Bloomreach.BloomreachSDK.TrackClickedPush`. You can always track a `campaign` event manually with `TrackEvent(Event evt)` and any payload you need.
