## In-app content blocks

Exponea SDK allows you to display native In-app content blocks based on definitions set up on the Exponea web application.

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
