---
title: Links for MAUI SDK
slug: maui-sdk-links
category:
  uri: /branches/2/categories/guides/Developers
parent:
  uri: maui-sdk
content:
  excerpt: Support and track Android App Links and iOS Universal Links in your MAUI app with the Bloomreach MAUI SDK, from intent filters and domains to link handling.
---

Android App Links and iOS Universal Links open the links you send through {user.mkg} directly in your mobile app. They avoid redirects that would hinder your users' experience. Use the MAUI SDK to support and track incoming App Links and Universal Links in your app.

For details on how App Links and Universal Links work and how they can improve your users' experience, see the [Universal Links](https://documentation.bloomreach.com/engagement/docs/universal-link) section in the Campaigns documentation.

## Android

### Enable Android App Links

To enable your app to handle App Links, you must do two things. Add an intent filter to your Android manifest, and host a Digital Asset Link JSON file on your domain.

For details, see [Android app links](https://learn.microsoft.com/en-us/dotnet/maui/android/app-links) in the MAUI documentation.

#### Add an intent filter to Android manifest

Because the `AndroidManifest.xml` file is auto-generated in MAUI, you must make these changes in your `MainActivity` instead.

Set `AutoVerify = true` so that the Android system can check your Digital Asset Link JSON and automatically handle App Links.

Also set `LaunchMode = LaunchMode.SingleTask`, as the example app does. The MAUI template uses the `SingleTop` launch mode. With `SingleTop`, Android can start a second instance of your activity for a link instead of passing the link to the running instance.

Example:

```csharp
using Android.App;
using Android.Content;
using Android.Content.PM;

[Activity(
    Theme = "@style/Maui.SplashTheme",
    MainLauncher = true,
    LaunchMode = LaunchMode.SingleTask,
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
[IntentFilter(new[] { Intent.ActionView },
    Categories = new[] { Intent.CategoryDefault, Intent.CategoryBrowsable },
    DataScheme = "https",
    DataHost = "www.your-domain.name",
    DataPathPattern = "/yourpath/.*",
    AutoVerify = true
)]
public class MainActivity : MauiAppCompatActivity
{
    ...
}
```

#### Add Digital Asset Links JSON to your domain

For detailed instructions, see [Verify App Links](https://developer.android.com/training/app-links/verify-android-applinks) in the official Google documentation.

The resulting file should be hosted at `https://your-domain.name/.well-known/assetlinks.json`.

Example:

```json
[{
  "relation": ["delegate_permission/common.handle_all_urls"],
  "target": {
    "namespace": "android_app",
    "package_name": "your.package.name",
    "sha256_cert_fingerprints":["SHA256 fingerprint of your app’s signing certificate"]
  }
}]
```

> 📘 Note
>
> To get the SHA256 certificate fingerprint, use `keytool -list -v -keystore my-release-key.keystore`.

### Track Android App Links

The SDK can automatically decide whether the Intent that opened your app is an App Link. To use this feature, call `Bloomreach.BloomreachSDK.HandleCampaignClick(new Uri(campaignUrl))`.

To track session events with App Link parameters, call `HandleCampaignClick` **before** your `Activity`'s `OnResume` method is called.

A link that starts your app arrives in your `MainActivity`'s `OnCreate` method. With the `SingleTask` launch mode, a link opened while your app is running arrives in `OnNewIntent`. Handle both methods, as the example app does in [`MainActivity.cs`](https://github.com/exponea/bloomreach-maui-sdk/blob/main/ExampleApp/Platforms/Android/MainActivity.cs).

Example:

```csharp
using Android.Content;
using Android.OS;

public class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        HandleLink(Intent);
    }

    protected override void OnNewIntent(Intent? intent)
    {
        base.OnNewIntent(intent);
        HandleLink(intent);
    }

    private static void HandleLink(Intent? intent)
    {
        if (intent?.Action == Intent.ActionView && intent.Data?.ToString() is { } url)
        {
            Bloomreach.BloomreachSDK.HandleCampaignClick(new Uri(url));
        }
    }
}
```

## iOS

### Enable Universal Links

To support universal links in your app, you must create a two-way association between your app and your website. You must also specify the URLs that your app handles.

Follow the instructions in [Apple universal links](https://learn.microsoft.com/en-us/dotnet/maui/macios/universal-links) in the MAUI documentation.

- Make sure you added the [Associated Domains Entitlement](https://developer.apple.com/documentation/bundleresources/entitlements/com_apple_developer_associated-domains) to your app, for example:
  ```
  applinks:example.com
  webcredentials:example.com
  ```
- Make sure you set up the `apple-app-site-association` file on your website and that it lists the app identifiers for your domain in the `applinks` service. For example:
  ```
  {
    "applinks": {
      "apps": [],
      "details": [
        {
          "appID": "ABCDE12345.com.example.ExampleApp",
          "paths": [
            "/engagement/*",
            "/*"
          ]
        }
      ]
    }
  }
  ```
  The file must be available on a URL matching the following format.
  ```
  https://<fully qualified domain>/.well-known/apple-app-site-association
  ```

Once the Associated Domains entitlement and the `apple-app-site-association` file are in place, universal links should open your app.

> 📘 Note
>
> To test the integration, send yourself an email containing a universal link and open it in your email client in a web browser. Universal links work correctly when a user taps or clicks a link to a different domain. Copy-pasting the URL into Safari doesn't work. Following a link to the current domain or opening the URL with JavaScript doesn't work either.

### Track Universal Links

When a user taps or clicks a universal link, the system opens your app. Your app receives an `NSUserActivity` object with an `activityType` value of `NSUserActivityTypeBrowsingWeb`. The activity object's `webpageURL` property contains the URL. Pass this URL to the SDK's `HandleCampaignClick` method.

> 🚧 Important
>
> Starting with iOS 27, apps must adopt the UIScene lifecycle. With scenes, iOS delivers universal links to your **scene delegate**. `AppDelegate.ContinueUserActivity` and `AppDelegate.OpenUrl` are no longer called.

#### Adopt the scene lifecycle

Declare a scene configuration in `Platforms/iOS/Info.plist`:

```xml
<key>UIApplicationSceneManifest</key>
<dict>
    <key>UIApplicationSupportsMultipleScenes</key>
    <false/>
    <key>UISceneConfigurations</key>
    <dict>
        <key>UIWindowSceneSessionRoleApplication</key>
        <array>
            <dict>
                <key>UISceneConfigurationName</key>
                <string>__MAUI_DEFAULT_SCENE_CONFIGURATION__</string>
                <key>UISceneDelegateClassName</key>
                <string>SceneDelegate</string>
            </dict>
        </array>
    </dict>
</dict>
```

#### Track universal links in the scene delegate

Create `Platforms/iOS/SceneDelegate.cs`. A link that launches the app arrives in `WillConnect`. A link opened while the app is running arrives in `ContinueUserActivity`:

```csharp
using Foundation;
using UIKit;

[Register("SceneDelegate")]
public class SceneDelegate : MauiUISceneDelegate
{
    private static NSUserActivity? _lastHandledActivity;

    public override void WillConnect(UIScene scene, UISceneSession session, UISceneConnectionOptions connectionOptions)
    {
        base.WillConnect(scene, session, connectionOptions);
        foreach (var activity in connectionOptions.UserActivities ?? new NSSet<NSUserActivity>())
        {
            HandleUserActivity(activity);
        }
        foreach (var context in connectionOptions.UrlContexts ?? new NSSet<UIOpenUrlContext>())
        {
            Bloomreach.BloomreachSDK.HandleCampaignClick(context.Url);
        }
    }

    public override bool ContinueUserActivity(UIScene scene, NSUserActivity userActivity)
    {
        var handled = base.ContinueUserActivity(scene, userActivity);
        return HandleUserActivity(userActivity) || handled;
    }

    private static bool HandleUserActivity(NSUserActivity userActivity)
    {
        // Avoid tracking the same click twice if the activity is delivered by both callbacks.
        if (ReferenceEquals(userActivity, _lastHandledActivity)) return true;
        if (userActivity.ActivityType != "NSUserActivityTypeBrowsingWeb" || userActivity.WebPageUrl?.AbsoluteString is not { } url)
        {
            return false;
        }
        _lastHandledActivity = userActivity;
        Bloomreach.BloomreachSDK.HandleCampaignClick(new Uri(url));
        return true;
    }
}
```

If your app also opens through a custom URL scheme while running, handle it with the `SceneOpenUrl` lifecycle event in `MauiProgram.cs`:

```csharp
builder.ConfigureLifecycleEvents(events =>
{
#if IOS
    events.AddiOS(ios => ios.SceneOpenUrl((scene, urlContexts) =>
    {
        foreach (var context in urlContexts)
        {
            Bloomreach.BloomreachSDK.HandleCampaignClick(context.Url);
        }
        return true;
    }));
#endif
});
```

See [`SceneDelegate.cs`](https://github.com/exponea/bloomreach-maui-sdk/blob/main/ExampleApp/Platforms/iOS/SceneDelegate.cs) and [`MauiProgram.cs`](https://github.com/exponea/bloomreach-maui-sdk/blob/main/ExampleApp/MauiProgram.cs) in the example app for a complete implementation.

> 📘 Note
>
> The SDK might not be initialized when `HandleCampaignClick` is called. In this case, the SDK sends the event to {user.br} servers only **after** it is [initialized](https://documentation.bloomreach.com/engagement/docs/maui-sdk-setup#initialize-the-sdk).