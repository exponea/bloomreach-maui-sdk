---
title: In-app messages for MAUI SDK
slug: maui-sdk-in-app-messages
category:
  uri: /branches/2/categories/guides/Developers
parent:
  uri: maui-sdk-in-app-personalization
content:
  excerpt: Show native in-app messages in your MAUI app with the Bloomreach MAUI SDK. Track message events, customize click and close actions, and fix display issues.
---

Use the SDK to display native in-app messages in your app based on definitions set up in {user.mkg}.

In-app messages work out of the box once the [SDK is installed and configured](https://documentation.bloomreach.com/engagement/docs/maui-sdk-setup) in your app. No development work is required. You can customize the behavior to meet your specific requirements.

> 📘 Note
>
> To create in-app messages in the {user.mkg} web app, see the [In-app messages](https://documentation.bloomreach.com/engagement/docs/in-app-messages) user guide.
>
> Also see [In-app messages FAQ](https://support.bloomreach.com/hc/en-us/articles/18152718785437-In-App-Messages-FAQ) at {user.br} Support Help Center.

## Tracking

The SDK automatically tracks `banner` events for in-app messages with the following values for the `action` event property:

- `show`: In-app message displayed to user.
- `click`: User clicked on action button inside in-app message. The event also contains the corresponding `text` and `link` properties.
- `close`: User clicked on close button inside in-app message.
- `error`: Displaying in-app message failed. The event contains an `error` property with an error message.

> 🚧 Important
>
> The tracking consent feature may affect in-app message tracking. When enabled, it requires explicit consent for tracking. For details, see the [tracking consent documentation](https://documentation.bloomreach.com/engagement/docs/maui-sdk-tracking-consent).

## Customization

### Customize in-app message actions

You can react to in-app message events and override the SDK's default behavior by passing an `InAppMessageCallback` to `Bloomreach.BloomreachSDK.SetInAppMessageCallback`. Override the methods you need:

- `InAppMessageShown`: the message was displayed.
- `InAppMessageClickAction`: the user clicked a button. `button` contains its text and URL.
- `InAppMessageCloseAction`: the message was closed.
  - `interaction` is `true` when the user closed the message.
  - `interaction` is `false` when the message closed by itself, for example, after a timeout.
  - `button` contains the close button, if the message has one.
- `InAppMessageError`: displaying the message failed.

If `overrideDefaultBehavior` is `true`, the SDK doesn't perform the default in-app action (for example, resolving a deep link).

If `trackActions` is `false`, the SDK doesn't track click and close in-app message events automatically.

We recommend setting up the callback as early as possible, ideally right after `Configure`. Callback methods may run on a background thread.

```cs
using Bloomreach;

public class MyInAppMessageCallback : InAppMessageCallback
{
    // overrideDefaultBehavior: true - the SDK does not open links itself
    // trackActions: false - the SDK does not track click and close events
    public MyInAppMessageCallback() : base(overrideDefaultBehavior: true, trackActions: false) { }

    public override void InAppMessageShown(InAppMessage message)
    {
        // message is now visible
    }

    public override void InAppMessageClickAction(InAppMessage message, InAppMessageButton button)
    {
        Bloomreach.BloomreachSDK.TrackInAppMessageClick(message, button.Text, button.Url);
        // open button.Url in your app
    }

    public override void InAppMessageCloseAction(InAppMessage message, InAppMessageButton? button, bool interaction)
    {
        Bloomreach.BloomreachSDK.TrackInAppMessageClose(message, interaction, button?.Text);
    }

    public override void InAppMessageError(InAppMessage? message, string errorMessage)
    {
        // log the error
    }
}

Bloomreach.BloomreachSDK.SetInAppMessageCallback(new MyInAppMessageCallback());
```

To restore the SDK's default behavior, call `Bloomreach.BloomreachSDK.RemoveInAppMessageCallback()`.

If you set `trackActions` to `false` but still want to track click or close events under some circumstances, call `TrackInAppMessageClick` or `TrackInAppMessageClose` from the callback.

> 🚧 Important
>
> `SetInAppMessageActionCallback(overrideDefaultBehavior, trackActions, listener)` from SDK 1.x still works but is deprecated. It only reports clicks and closes.

The method `TrackInAppMessageClose` tracks a `close` event. Without the optional parameter `isUserInteraction`, the event's `interaction` value depends on the platform:

- **Android:** `true`.
- **iOS:** `false`.

Pass `isUserInteraction` to track the same value on both platforms, and `buttonText` to record which close button was used.

> 🚧 Important
>
> The tracking consent feature may affect `TrackInAppMessageClick` and `TrackInAppMessageClose`. When enabled, it requires explicit consent for tracking. For details, see the [tracking consent documentation](https://documentation.bloomreach.com/engagement/docs/maui-sdk-tracking-consent).

## Troubleshooting

Use these pointers to troubleshoot in-app message issues.

> 📘 Set Verbose Log Level
>
> The SDK logs a lot of information at `Verbose` level while loading in-app messages. When troubleshooting in-app message issues, make sure to [set the SDK's log level](https://documentation.bloomreach.com/engagement/docs/maui-sdk-setup#log-level) at least to `Verbose`.

### In-app message not displayed

To troubleshoot why an in-app message didn't display on your device, first make sure the message was preloaded to the device. Then troubleshoot message display.

#### Troubleshoot in-app message preloading issues

- The SDK requests in-app messages from the {user.mkg} platform any time one of the following occurs:
  - `Bloomreach.BloomreachSDK.IdentifyCustomer` is called.
  - `Bloomreach.BloomreachSDK.Anonymize` is called.
  - Any event (except push notification clicked or opened, or session ends) is tracked **and** the in-app messages cache is older than 30 minutes.
- The SDK should subsequently receive a response from the {user.mkg} platform containing all available in-app messages targeted at the current customer. The SDK preloads these messages in a local cache.
- The SDK caches in-app messages. When you create or modify an in-app message in {user.mkg}, the changes typically reach the SDK after 30 minutes. To reflect changes immediately, call `Bloomreach.BloomreachSDK.IdentifyCustomer` or `Bloomreach.BloomreachSDK.Anonymize` to trigger reloading.
- Analyze the [log messages](#log-messages) to determine whether the SDK requested and received in-app messages and preloaded your message.
- If the SDK requested and received in-app messages but didn't preload your message, check these causes:
  - The local cache may be outdated. Wait for or trigger the next preload.
  - The current customer may not match the audience targeted by the in-app message. Verify the message's audience in {user.mkg}.

> 🚧 Important
>
> Invoking `Bloomreach.BloomreachSDK.Anonymize` triggers fetching in-app messages immediately. `Bloomreach.BloomreachSDK.IdentifyCustomer` must first be flushed to the backend successfully, because the backend must know the customer to assign in-app messages with a matching audience. If you set [flush mode](https://documentation.bloomreach.com/engagement/docs/maui-sdk-data-flushing#flushing-modes) to anything other than `FlushMode.Immediate`, call `await Bloomreach.BloomreachSDK.FlushData()`. This finalizes the `IdentifyCustomer` process and triggers an in-app messages fetch.

#### Troubleshoot in-app message display issues

If your app is successfully requesting and receiving in-app messages but they're not displayed, consider the following causes.

- In-app messages are triggered when an event is tracked, based on conditions set up in {user.mkg}. Once a message passes those filters, the SDK tries to present the message.

- The SDK hooks into the app lifecycle.
  - On iOS, the SDK presents the message in the top-most `presentedViewController`. Slide-in messages are an exception, because they use `UIWindow` directly.
  - On Android, the SDK presents the message in a new Activity. Slide-in messages are an exception, because the SDK injects them directly into the currently running Activity.

- Your app may present another `UIViewController` (iOS) or start a new `Activity` (Android) at the same time as the message. The message might then be displayed and immediately dismissed, because its parent leaves the screen. Keep this in mind if the [logs](#log-messages) show that your message was displayed but you don't see it.

- In-app messages configured to show on `App load` are displayed when a `session_start` event is tracked.
  - If you close and quickly reopen the app, the session may not have timed out, so the message isn't displayed.
  - If you use manual session tracking, the message isn't displayed unless you track a `session_start` event yourself.

- An in-app message can only be displayed if it's loaded, including its images. If the message isn't fully loaded yet, the SDK registers a request-to-show for it. The SDK then displays the message once it's fully loaded. The request-to-show has a timeout of 3 seconds. In case of unpredicted behavior, such as image loading taking too long, the message may not be displayed directly.

- If in-app message loading hits the timeout of 3 seconds, the SDK displays the message the next time its trigger event is tracked. For example, a `session_start` event triggers an in-app message, but loading that message times out. The SDK doesn't display the message directly. Once the message is loaded, the SDK displays it the next time a `session_start` event is tracked.

- Image downloads are limited to 10 seconds per image. If an in-app message contains a large image that can't be downloaded within this limit, the message isn't displayed.
  - For an HTML in-app message that contains multiple images, the limit applies per image.
  - Failure of any image download prevents the HTML in-app message from being displayed.

### In-app message shows incorrect image

To reduce the number of API calls and fetching time of in-app messages, the SDK caches the images contained in messages. Once the SDK downloads an image, an image with the same URL may not be downloaded again.

If a message contains a new image with the same URL as a previously used image, the SDK displays the previous image because it was already cached. For this reason, we recommend always using different URLs for different images.

### In-app message actions not tracked

If you have set a custom `InAppMessageCallback` using `Bloomreach.BloomreachSDK.SetInAppMessageCallback`, the SDK only tracks actions automatically if `trackActions` is `true`. If `trackActions` is `false`, you must manually track the actions. For details, see [Customize in-app message actions](#customize-in-app-message-actions).

### Log messages

The SDK logs the process of requesting, receiving, preloading, and displaying in-app messages at verbose log level. Use these logs to troubleshoot in-app message issues.

See the [Android](https://documentation.bloomreach.com/engagement/docs/android-sdk-in-app-messages#log-messages) and [iOS](https://documentation.bloomreach.com/engagement/docs/ios-sdk-in-app-messages#log-messages) SDK documentation for the relevant log messages for each platform.