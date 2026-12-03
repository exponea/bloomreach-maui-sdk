---
title: In-app content blocks for MAUI SDK
slug: maui-sdk-in-app-content-blocks
category:
  uri: /branches/2/categories/guides/Developers
parent:
  uri: maui-sdk-in-app-personalization
content:
  excerpt: Add in-app content block placeholders and carousels to your MAUI app with the Bloomreach MAUI SDK. Prefetch content, customize actions, and fix display issues.
---

In-app content blocks display campaigns within your mobile apps in a way that blends with the overall app design. [In-app messages](https://documentation.bloomreach.com/engagement/docs/maui-sdk-in-app-messages) appear as overlays or pop-ups that demand immediate attention. In-app content blocks display inline with the app's existing content.

You can position placeholders for in-app content blocks within your app. A placeholder can show a single content block or a carousel that rotates through several of them.

> 📘 Note
>
> To create in-app content blocks in {user.mkg}, see the [In-app content blocks](https://documentation.bloomreach.com/engagement/docs/in-app-content-blocks) user guide.

## Integration

Each in-app content block must have a **Placeholder ID** specified in its [settings](https://documentation.bloomreach.com/engagement/docs/in-app-content-blocks#configure-settings) in {user.mkg}. If the current app user matches the target audience, the SDK displays the in-app content block in the corresponding placeholder view in the app.

### Register the view handlers

In `MauiProgram.cs`, register the handlers for the views you use:

```csharp
using Bloomreach;
using Bloomreach.View;

builder
    .UseMauiApp<App>()
    .ConfigureMauiHandlers(handlers =>
    {
        handlers.AddHandler(typeof(InAppContentBlockPlaceholder), typeof(InAppContentBlockPlaceholderHandler));
        handlers.AddHandler(typeof(InAppContentBlockCarousel), typeof(InAppContentBlockCarouselHandler));
    });
```

### Add a placeholder view

`InAppContentBlockPlaceholder` shows the in-app content block with the highest priority for its placeholder ID:

```csharp
var placeholderView = new InAppContentBlockPlaceholder("example_top");
placeholderView.HeightCompletion = height => placeholderView.HeightRequest = height;
stack.Add(placeholderView);
```

The content block's height is only known after it has loaded. Use `HeightCompletion` to size the view.

**Android:** add placeholder and carousel views to the screen only after you [initialize the SDK](https://documentation.bloomreach.com/engagement/docs/maui-sdk-setup#initialize-the-sdk). A view added before the SDK is configured stays empty, even after `Configure`.

> 📘 Note
>
> Always use descriptive, human-readable placeholder IDs. The SDK tracks them as an event property, and you can use them for analytics within {user.mkg}.

### Add a carousel view

`InAppContentBlockCarousel` shows all in-app content blocks for its placeholder ID and rotates through them automatically. It sizes itself to the content block it shows.

```csharp
var carousel = new InAppContentBlockCarousel(
    "example_carousel",
    maxMessagesCount: 5, // 0 for no limit
    scrollDelay: 5       // seconds per content block; 0 for the default of 3 seconds
);
stack.Add(carousel);
```

To react to carousel events, pass a `ContentBlockCarouselCallback`:

```csharp
public class MyCarouselCallback : ContentBlockCarouselCallback
{
    public override void OnMessageShown(string placeholderId, InAppContentBlock contentBlock, int index, int count)
    {
        // content block at position index (0-based) of count is now visible
    }

    public override void OnNoMessageFound(string placeholderId)
    {
        // nothing to show; you may hide the carousel
    }
}

var carousel = new InAppContentBlockCarousel("example_carousel", callback: new MyCarouselCallback());
```

The callback also provides `OnMessagesChanged`, `OnError`, `OnCloseClicked`, `OnActionClicked` and `OnHeightUpdate`. Callback methods may run on a background thread.

#### Filter and sort carousel content

Override `FilterContentBlocks` to choose which content blocks the carousel shows, and `SortContentBlocks` to change their order. `SortContentBlocks` receives the content blocks in the default order (by priority, then name).

The SDK calls both methods synchronously while the carousel loads, so they must return quickly. Return content blocks from the list you received. The SDK ignores any other content blocks.

```csharp
public class FilteredCarouselCallback : ContentBlockCarouselCallback
{
    public override IList<InAppContentBlock> FilterContentBlocks(IList<InAppContentBlock> source)
    {
        // e.g. hide content blocks the user already dismissed
        return source.Where(block => !DismissedIds.Contains(block.Id)).ToList();
    }

    public override IList<InAppContentBlock> SortContentBlocks(IList<InAppContentBlock> source)
    {
        return source.OrderBy(block => block.Name).ToList();
    }
}
```

`maxMessagesCount` is applied after filtering and sorting.

## Tracking

The SDK automatically tracks `banner` events for in-app content blocks with the following values for the `action` event property:

- `show`: In-app content block displayed to user.
- `click`: User clicked on an action button inside the in-app content block. The event also contains the corresponding `text` and `link` properties.
- `close`: User clicked on the close button inside the in-app content block.
- `error`: Displaying the in-app content block failed. The event contains an `error` property with an error message.

> 🚧 Important
>
> In-app content block tracking may be affected by the [tracking consent](https://documentation.bloomreach.com/engagement/docs/maui-sdk-tracking-consent) feature, which, when enabled, requires explicit consent for tracking.

## Customization

### Prefetch in-app content blocks

The SDK can only display an in-app content block after it has been fully loaded, including its content, any images, and its height. As a result, the in-app content block may only show in the app after a delay.

You can prefetch in-app content blocks for specific placeholders so they display as soon as possible:

```csharp
var config = new Configuration(projectToken, authorization, baseUrl)
{
    InAppContentBlockPlaceholdersAutoLoad = new List<string> { "example_top" }
};
Bloomreach.BloomreachSDK.Configure(config);
```

### Control content at runtime

`Bloomreach.BloomreachSDK.InAppContentBlocks` lets you warm content before showing a placeholder, wait for the content, or evict it after a known content change. Rendering and tracking stay with the placeholder and carousel views. The SDK must be configured.

```csharp
// Warm content for screens the user is likely to open next
var availability = await Bloomreach.BloomreachSDK.InAppContentBlocks.Prefetch(new[] { "example_top", "example_carousel" });
if (availability["example_top"] == InAppContentBlockAvailability.Empty)
{
    // no content for this customer; skip the placeholder
}

// Wait at most 300 ms for one placeholder before deciding on the layout
var decision = await Bloomreach.BloomreachSDK.InAppContentBlocks.Availability("example_top", TimeSpan.FromMilliseconds(300));
var showBanner = decision.Status == InAppContentBlockAvailabilityStatus.Resolved
    && decision.Availability == InAppContentBlockAvailability.Ready;

// Content changed (for example after the customer's cart changed): evict and reload
Bloomreach.BloomreachSDK.InAppContentBlocks.Invalidate(new[] { "example_top" }, "cart changed");
```

- `Prefetch` waits until each placeholder is `Ready` or `Empty`.
  - With a deadline, `Prefetch` returns a snapshot when the deadline expires.
  - Placeholders that are still loading at that point are reported as `Loading` on iOS and `Empty` on Android.
  - Loading continues in the background.
- `Availability` returns `TimedOut` when the deadline expires first. Loading continues, and a later call or a placeholder view can use the content.
- `Invalidate` reloads content according to the mode you pass.
  - `InAppContentBlockInvalidateMode.Eager` (default) reloads immediately.
  - `Lazy` reloads on next access.
  - Don't invalidate right after a successful prefetch, because it discards the warmed content.
- `Invalidate` doesn't refresh placeholder and carousel views that are already displayed. They keep showing the content they loaded.
  - To show the reloaded content, replace the view with a new `InAppContentBlockPlaceholder` or `InAppContentBlockCarousel`.
  - The new view loads the content again and tracks a new `show` event.
- The SDK resets loaded content when the customer changes. Call `Prefetch` after `IdentifyCustomer` or `Anonymize`, not before, so that the content is loaded for the current customer.

### Display an in-app content block after its content has loaded

Your layout may depend on whether an in-app content block is available, or on its exact dimensions. Both are only known once the content block has loaded. Use the `OnContentReady` callback of the placeholder view:

```csharp
placeholderView.OnContentReady = contentLoaded =>
{
    if (!contentLoaded)
    {
        // no in-app content block is available right now
        placeholderView.IsVisible = false;
    }
};
```

### Customize action behavior

By default, the SDK tracks the appropriate event when an in-app content block is shown or an action (click, close) is performed. For a button click, the SDK also opens the link.

For a placeholder view, pass an `InAppContentBlockCallback`. With `overrideDefaultBehavior: true`, the SDK neither tracks the events nor handles the actions. Your callback is responsible for both:

```csharp
public class CustomInAppContentBlockCallback : InAppContentBlockCallback
{
    public CustomInAppContentBlockCallback() : base(overrideDefaultBehavior: true) { }

    public override void OnMessageShown(string placeholderId, InAppContentBlock contentBlock)
    {
        Bloomreach.BloomreachSDK.TrackInAppContentBlockShown(placeholderId, contentBlock);
    }

    public override void OnError(string placeholderId, InAppContentBlock? contentBlock, string errorMessage)
    {
        // The SDK tracks an error only together with the content block it belongs to
        if (contentBlock is { } block)
        {
            Bloomreach.BloomreachSDK.TrackInAppContentBlockError(placeholderId, block, errorMessage);
        }
    }

    public override void OnCloseClicked(string placeholderId, InAppContentBlock contentBlock)
    {
        Bloomreach.BloomreachSDK.TrackInAppContentBlockClose(placeholderId, contentBlock);
    }

    public override void OnActionClicked(string placeholderId, InAppContentBlock contentBlock, InAppContentBlockAction action)
    {
        Bloomreach.BloomreachSDK.TrackInAppContentBlockClick(placeholderId, action, contentBlock);
        HandleUrlInYourApp(action.Url);
    }
}

var placeholderView = new InAppContentBlockPlaceholder("example_top", new CustomInAppContentBlockCallback());
```

To track these events regardless of [tracking consent](https://documentation.bloomreach.com/engagement/docs/maui-sdk-tracking-consent), use `TrackInAppContentBlockShownWithoutTrackingConsent`, `TrackInAppContentBlockClickWithoutTrackingConsent`, `TrackInAppContentBlockCloseWithoutTrackingConsent`, and `TrackInAppContentBlockErrorWithoutTrackingConsent`. They take the same parameters.

For a carousel, set the options on `ContentBlockCarouselCallback` instead. `overrideDefaultBehavior: true` stops the SDK from handling actions. `trackActions: false` stops automatic click and close tracking.

```csharp
public class CustomCarouselCallback : ContentBlockCarouselCallback
{
    public CustomCarouselCallback() : base(overrideDefaultBehavior: true, trackActions: true) { }

    public override void OnActionClicked(string placeholderId, InAppContentBlock contentBlock, InAppContentBlockAction action)
    {
        HandleUrlInYourApp(action.Url);
    }
}
```

## Troubleshooting

The SDK logs detailed information while loading in-app content blocks at the verbose log level. When troubleshooting, set `Bloomreach.BloomreachSDK.SetLogLevel(LogLevel.Verbose)` first.

### In-app content block not displayed

- Make sure you registered the view handlers in `MauiProgram.cs`.
- **Android:** make sure you add the views to the screen after the SDK is configured. A view added before `Configure` stays empty.
- The SDK can only display an in-app content block after it has been fully loaded, including its content, any images, and its height. As a result, the content block may appear after a delay.
- Make sure the placeholder IDs in the in-app content block configuration in {user.mkg} and in your app match.

### In-app content block shows an incorrect image

To reduce API calls and loading time, the SDK caches the images contained in content blocks. Once the SDK downloads an image, an image with the same URL may not be downloaded again.

If a content block contains a new image with the same URL as a previously used image, the SDK displays the cached image. Always use different URLs for different images.
