using Bloomreach;
using Bloomreach.View;

namespace ExampleApp;
#if IOS
using Foundation;
using UIKit;
using static System.Net.Mime.MediaTypeNames;
#endif

public partial class ContentBlockView : ContentPage
{

    InAppContentBlockPlaceholder contentBlock = new InAppContentBlockPlaceholder("example_top", new ExampleInAppContentBlockCallback());

    public ContentBlockView()
	{
		InitializeComponent();
        contentBlock.HeightCompletion = (f) => setContentBlockHeight(f);
        contentBlock.OnContentReady = delegate(bool contentLoaded)
        {
            if (contentLoaded)
            {
                // you now know the exact dimensions for the loaded content block
                Console.WriteLine($"InApp CB has dimens width {contentBlock.Width}px height {contentBlock.Height}px");
            }
            else
            {
                // you can hide this view because no in-app content block is available right now
                contentBlock.IsVisible = false;
            }
        };
        stack.Add(contentBlock);
    }

    void setContentBlockHeight(float height)
    {
        contentBlock.HeightRequest = height;
    }

    public class ExampleInAppContentBlockCallback : InAppContentBlockCallback
    {
        public ExampleInAppContentBlockCallback() : base(true) { }

        public override void OnMessageShown(string placeholderId, InAppContentBlock contentBlock)
        {
            BloomreachSDK.TrackInAppContentBlockShown(placeholderId, contentBlock);
        }

        public override void OnNoMessageFound(string placeholderId)
        {
            // no message found to be shown to user, placeholder view may be hide.
        }

        public override void OnError(string placeholderId, InAppContentBlock? contentBlock, string errorMessage)
        {
            BloomreachSDK.TrackInAppContentBlockError(placeholderId, contentBlock, errorMessage);
        }

        public override void OnCloseClicked(string placeholderId, InAppContentBlock contentBlock)
        {
            BloomreachSDK.TrackInAppContentBlockClose(placeholderId, contentBlock);
        }

        public override void OnActionClicked(string placeholderId, InAppContentBlock contentBlock, InAppContentBlockAction action)
        {
            BloomreachSDK.TrackInAppContentBlockClick(placeholderId, action, contentBlock);
        }
    }
}
