## In-app content blocks

In-app content blocks provide a way to display campaigns within your mobile applications that seamlessly blend with the overall app design. Unlike [in-app messages](./IN_APP_MESSAGES.md) that appear as overlays or pop-ups demanding immediate attention, in-app content blocks display inline with the app's existing content.

You can strategically position placeholders for in-app content blocks within your app. You can customize the behavior and presentation to meet your specific requirements.

> 📘
>
> Refer to the [In-App Content Blocks](https://documentation.bloomreach.com/engagement/docs/in-app-content-blocks) user guide for instructions on how to create in-app content blocks in Engagement.

## Integration

You can integrate in-app content blocks by adding one or more placeholder views in your app. Each in-app content block must have a `Placeholder ID` specified in its [settings](https://documentation.bloomreach.com/engagement/docs/in-app-content-blocks#3-fill-the-settings) in Engagement. The SDK will display an in-app content block in the corresponding placeholder in the app if the current app user matches the target audience.

### Add a Placeholder View

Get a placeholder view for the specified `placeholderId` from the API using the `InAppContentBlockPlaceholder` view:

```csharp
var placeholderView = new InAppContentBlockPlaceholder("placeholder")
```

Then, place the placeholder view at the desired location by adding it to your layout:

```csharp
stack.Add(placeholderView);
```

After the SDK [initializes](./CONFIG.md#Example), it will identify any in-app content blocks with matching placeholder ID and select the one with the highest priority to display within the placeholder view.

> 👍
>
> Always us descriptive, human-readable placeholder IDs. They are tracked as an event property and can be used for analytics within Engagement.

## Tracking

The SDK automatically tracks `banner` events for in-app content blocks with the following values for the `action` event property:

- `show`
  In-app content block displayed to user.
- `click`
  User clicked on action button inside in-app content block. The event also contains the corresponding `text` and `link` properties.
- `close`
  User clicked on close button inside in-app content block.
- `error`
  Displaying in-app content block failed. The event contains an `error` property with an error message.

> ❗️
>
> The behavior of in-app content block tracking may be affected by the tracking consent feature, which in enabled mode requires explicit consent for tracking. Refer to the [consent documentation](./TRACKING_CONSENT.md) documentation for details.

## Customization

### Prefetch In-App Content Blocks

The SDK can only display an in-app content block after it has been fully loaded (including its content, any images, and its height). Therefore, the in-app content block may only show in the app after a delay.

You may prefetch in-app content blocks for specific placeholders to make them display as soon as possible.

```csharp
var config = new Configuration(ProjectToken, Authorization, Url)
{
    // your configuration goes here
};
config.InAppContentBlockPlaceholdersAutoLoad = new List<string> { "example_top" };
Bloomreach.BloomreachSDK.Configure(config);
```

### Display In-App Content Block After Content Has Loaded

You may want to render your app's UI differently depending on whether an in-app content block is available. For example, your layout may depend on the exact dimensions of the in-app content block, which are only known once it has been loaded.

In such use cases you can use the `OnContentReady` callback on the placeholder view to get notified when an in-app content block has been successfully loaded or no content was found.

```csharp
placeholderView.OnContentReady = delegate(bool contentLoaded)
{
    if (contentLoaded)
    {
        // you now know the exact dimensions for the loaded content block
        Console.WriteLine($"InApp CB has dimens width {placeholderView.Width}px height {placeholderView.Height}px");
    }
    else
    {
        // you can hide this view because no in-app content block is available right now
        placeholderView.IsVisible = false;
    }
};
```

### Customize Action Behavior

When an in-app content block action (show, click, close, error) is performed, by default, the SDK tracks the appropriate event and, in case of a button click, opens a link.

You can override or customize this behavior by setting `behaviorCallback` while the `InAppContentBlockPlaceholder` view creation.

The callback behavior object must implement `InAppContentBlockCallback`.

```csharp
public class CustomInAppContentBlockCallback : InAppContentBlockCallback
{
    // Creates instance of InAppContentBlockCallback
    // Allowed input parameter 'invokeDefault' has behaviour:
    // TRUE -> SDK tracks event and invokes action
    // FALSE -> SDK does nothing, developer has to track event and handle action
    public ExampleInAppContentBlockCallback() : base(true) { }

    public override void OnMessageShown(string placeholderId, InAppContentBlock contentBlock)
    {
        // track message 'show' event
        BloomreachSDK.TrackInAppContentBlockShown(placeholderId, contentBlock);
    }

    public override void OnNoMessageFound(string placeholderId)
    {
        // no message found to be shown to user, placeholder view may be hide.
    }

    public override void OnError(string placeholderId, InAppContentBlock? contentBlock, string errorMessage)
    {
        // track 'error' event
        BloomreachSDK.TrackInAppContentBlockError(placeholderId, contentBlock, errorMessage);
    }

    public override void OnCloseClicked(string placeholderId, InAppContentBlock contentBlock)
    {
        // track message 'close' event
        BloomreachSDK.TrackInAppContentBlockClose(placeholderId, contentBlock);
    }

    public override void OnActionClicked(string placeholderId, InAppContentBlock contentBlock, InAppContentBlockAction action)
    {
        // track message 'click' event
        BloomreachSDK.TrackInAppContentBlockClick(placeholderId, action, contentBlock);
        // handle action URL
        HandleUrlByYourApp(action.Url);
    }
}
```

You have to add the instance of your `CustomInAppContentBlockCallback` into `InAppContentBlockPlaceholder` constructor.

```csharp
var placeholderView = new InAppContentBlockPlaceholder("placeholder", new ExampleInAppContentBlockCallback())
```

## Troubleshooting

This section provides helpful pointers for troubleshooting in-app content blocks issues.

> 👍 Enable Verbose Logging
> The SDK logs a lot of information in verbose mode while loading in-app content blocks. When troubleshooting in-app content block issues, first ensure to set the SDK's log level to `Verbose` BloomreachSDK.SetLogLevel(LogLevel.Verbose);

### In-App Content Block Not Displayed

- The SDK can only display an in-app content block after it has been fully loaded (including its content, any images, and its height). Therefore, the in-app content block may only show in the app after a delay.
- Always ensure that the placeholder IDs in the in-app content block configuration (in the Engagement web app) and in your mobile app match.

### In-App Content Block Shows Incorrect Image

- To reduce the number of API calls and fetching time of in-app content blocks, the SDK caches the images contained in content blocks. Once the SDK downloads an image, an image with the same URL may not be downloaded again. If a content block contains a new image with the same URL as a previously used image, the previous image is displayed since it was already cached. For this reason, we recommend always using different URLs for different images.

### Log Messages

While troubleshooting in-app content block issues, you can find useful information in the messages logged by the SDK at verbose log level. Look for messages similar to the ones below:

1. ```
    InAppCB: Placeholder ["placeholder"] has invalid state - action or message is invalid.
    ```
   Data for the message is empty. Try to call `.refreshContent()` method over InAppContentBlockPlaceholderView.

2. ```
    [HTML] Unknown action URL: ["url"]
    ```
   Invalid action URL. Verify the URL for the content block in the Engagement web app.
3. ```
    InAppCB: Manual action ["actionUrl"] invoked on placeholder ["placeholder"]
    ```
   This log message informs you which action/URL was called.
4. ```
    Invoking InApp Content Block action 'actionName'
    ```
   Everything is set up correctly.










In-app content block will be shown exactly where you'll place a InAppContentBlockPlaceholder. You can get a placeholder view from API:

Setup in YourProgram.cs - you have to configure handler for InAppContentBlockPlaceholder
```c#
        .ConfigureMauiHandlers(handlers =>
        {
            handlers.AddHandler(typeof(InAppContentBlockPlaceholder), typeof(StaticViewHandler));
        }); 
```

Before you use InAppContentBlocks, you need to call:

```c#
    LoadInAppContentBlocks() from BloomreachSDK - ideally after configure.
```

For everywhere in XAML view.
```c#
    InAppContentBlockPlaceholder("placeholder")
```

For correct behavior you need to use heightCompletion action in .cs file:
 
```c#
    InAppContentBlockPlaceholder contentBlock = new InAppContentBlockPlaceholder("placeholder");
    contentBlock.heightCompletion = (height) => setContentBlockHeight(height);
    
    void setContentBlockHeight(float height)
    {
        contentBlock.HeightRequest = height;
    }
``` 

In-app content blocks are shown within placeholder view by its ID automatically based on conditions setup on the Exponea backend. Once a message passes those filters, the SDK will try to present the message.

### If displaying In-app content blocks has delay

In-app content block is able to be shown only if it is fully loaded (content and height) and also its images are loaded too. In case that In-app content block is not yet fully loaded (including its images) then you may experience delayed showing.
