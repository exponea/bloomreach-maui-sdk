namespace ExampleApp;
#if IOS
using Foundation;
using UIKit;
using static System.Net.Mime.MediaTypeNames;
#endif

public partial class ContentBlockView : ContentPage
{

    InAppContentBlockPlaceholder contentBlock = new InAppContentBlockPlaceholder("example_top");

    public ContentBlockView()
	{
		InitializeComponent();

        contentBlock.heightCompletion = (f) => setContentBlockHeight(f);
        stack.Add(contentBlock);
    }

    void setContentBlockHeight(float height)
    {
        contentBlock.HeightRequest = height;
    }

}
