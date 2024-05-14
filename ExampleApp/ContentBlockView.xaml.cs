namespace ExampleApp;
#if IOS
using Foundation;
using UIKit;
using static System.Net.Mime.MediaTypeNames;
#endif

public partial class ContentBlockView : ContentPage
{

#if IOS
    InAppContentBlockPlaceholder contentBlock = new InAppContentBlockPlaceholder("example_top");
#endif

    public ContentBlockView()
	{
		InitializeComponent();

#if IOS
        contentBlock.heightCompletion = (f) => setContentBlockHeight(f);
        stack.Add(contentBlock);
#endif
    }

    void setContentBlockHeight(float height)
    {
#if IOS
        contentBlock.HeightRequest = height;
#endif
    }

}
