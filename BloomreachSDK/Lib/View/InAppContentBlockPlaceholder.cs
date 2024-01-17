using System;
using Microsoft.Maui.Handlers;
using Bloomreach;
#if IOS
using UIKit;
#endif

public class InAppContentBlockPlaceholder : View
{
    public Action<float> heightCompletion { get; set; }
    public string placeholder;

    public InAppContentBlockPlaceholder(string placeholder)
    {
        this.placeholder = placeholder;
    }
}

public partial class StaticViewHandler {}

#if IOS

public partial class StaticViewHandler : ViewHandler<InAppContentBlockPlaceholder, UIView>
{

    public StaticViewHandler() : base(PropertyMapper) {}

    UIView contentBlock = new UIView();

    public static IPropertyMapper<InAppContentBlockPlaceholder, StaticViewHandler> PropertyMapper =
        new PropertyMapper<InAppContentBlockPlaceholder, StaticViewHandler>(ViewHandler.ViewMapper)
        {

        };

    public override void SetVirtualView(IView view)
    {
        base.SetVirtualView(view);
    }

    protected override UIView CreatePlatformView()
    {
        var data = (MethodMauiResultForView)Bloomreach.BloomreachSDK.GetNativeStaticContentBlockView(VirtualView.placeholder, (result, exception) =>
        {
            var data = result.Data;
            float height = (float)Convert.ToDouble(data);
            VirtualView.heightCompletion.Invoke(height);
        });
        contentBlock = (UIView)data.Data;
        return contentBlock;
    }
}

#endif