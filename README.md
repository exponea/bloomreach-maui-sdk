
# MAUI Bloomreach SDK

MAUI Bloomreach SDK allows your application to interact with the [Bloomreach Engagement](https://bloomreach.com/) Customer Data & Experience Platform. Bloomreach empowers B2C marketers to raise conversion rates, improve acquisition ROI, and maximize customer lifetime value.

The MAUI SDK is created as a .NET wrapper for binding libraries of the [native Android SDK](https://github.com/exponea/exponea-android-sdk) and the [native iOS SDK](https://github.com/exponea/exponea-ios-sdk).


## Getting started

 - Add the `BloomreachSDK` NuGet package as a dependency (`dotnet add package BloomreachSDK`); it contains the
   native Android and iOS SDKs, no other package is needed.
 - Use BloomreachSDK methods by calling

 ```csharp
   Bloomreach.BloomreachSDK.Configure(yourConfig);
 ```

Bloomreach SDK for multi-platform App UI (.NET MAUI) requires .NET 10 (`net10.0-android`, `net10.0-ios`) and supports the following platforms:
  * Android 6.0 (API 23) or higher
  * iOS 15.0 or higher

See [Initial SDK setup](https://documentation.bloomreach.com/engagement/docs/maui-sdk-setup) for the full setup, and [CONTRIBUTING.md](./CONTRIBUTING.md) to build and test the SDK itself.

## Documentation

- [Initial SDK setup](https://documentation.bloomreach.com/engagement/docs/maui-sdk-setup)
  - [Configuration](https://documentation.bloomreach.com/engagement/docs/maui-sdk-configuration)
  - [Authorization](https://documentation.bloomreach.com/engagement/docs/maui-sdk-authorization)
  - [Data flushing](https://documentation.bloomreach.com/engagement/docs/maui-sdk-data-flushing)
  - [Project mapping](https://documentation.bloomreach.com/engagement/docs/maui-sdk-project-mapping)
- [Tracking](https://documentation.bloomreach.com/engagement/docs/maui-sdk-tracking)
  - [Tracking consent](https://documentation.bloomreach.com/engagement/docs/maui-sdk-tracking-consent)
- [Links](https://documentation.bloomreach.com/engagement/docs/maui-sdk-links)
- [Push notifications](https://documentation.bloomreach.com/engagement/docs/maui-sdk-push-notifications)
  - [Android push notifications](https://documentation.bloomreach.com/engagement/docs/maui-sdk-push-android)
  - [iOS push notifications](https://documentation.bloomreach.com/engagement/docs/maui-sdk-push-ios)
- [Fetch data](https://documentation.bloomreach.com/engagement/docs/maui-sdk-fetch-data)
- [In-app personalization](https://documentation.bloomreach.com/engagement/docs/maui-sdk-in-app-personalization)
  - [In-app messages](https://documentation.bloomreach.com/engagement/docs/maui-sdk-in-app-messages)
  - [In-app content blocks](https://documentation.bloomreach.com/engagement/docs/maui-sdk-in-app-content-blocks)
- [App Inbox](https://documentation.bloomreach.com/engagement/docs/maui-sdk-app-inbox)
- [Example app](https://documentation.bloomreach.com/engagement/docs/maui-sdk-example-app)
- [Release notes](https://documentation.bloomreach.com/engagement/docs/maui-sdk-release-notes)

## Release Notes

[Release notes](https://documentation.bloomreach.com/engagement/docs/maui-sdk-release-notes) for the SDK.

## Support

Are you a Bloomreach customer and dealing with some issues on mobile SDK? You can reach the official Marketing Support [via these recommended ways](https://documentation.bloomreach.com/engagement/docs/engagement-support#contacting-the-support).

Note that Github repository issues and PRs will also be considered but with the lowest priority and without guaranteed output.

- [Mobile SDK tracking FAQ](https://support.bloomreach.com/hc/en-us/articles/18153058904733-Mobile-SDK-tracking-FAQ) at Bloomreach Support Help Center
- [Mobile push notifications FAQ](https://support.bloomreach.com/hc/en-us/articles/18152713374877-Mobile-Push-Notifications-FAQ) at Bloomreach Support Help Center
- [In-app messages FAQ](https://support.bloomreach.com/hc/en-us/articles/18152718785437-In-App-Messages-FAQ) at Bloomreach Support Help Center
