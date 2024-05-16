using System;
using Bloomreach;
using Microsoft.Maui.Handlers;

public partial class InAppContentBlockPlaceholderHandler : ViewHandler<InAppContentBlockPlaceholder, Android.Views.View>
{

    public InAppContentBlockPlaceholderHandler() : base(PropertyMapper) { }

    private static readonly IPropertyMapper<InAppContentBlockPlaceholder, InAppContentBlockPlaceholderHandler> PropertyMapper =
        new PropertyMapper<InAppContentBlockPlaceholder, InAppContentBlockPlaceholderHandler>(ViewMapper);

    protected override Android.Views.View CreatePlatformView()
    {
        MethodMauiResultForView? data = Bloomreach.BloomreachSDK.GetInAppContentBlocksPlaceholder(placeholer: VirtualView.placeholder, action: (result, exception) =>
        {
            var data = result?.Data ?? "0";
            var height = (float)Convert.ToDouble(data);
            VirtualView.heightCompletion.Invoke(height);
        }) as MethodMauiResultForView;
        return data?.Data as Android.Views.View ?? new Android.Views.View(Platform.CurrentActivity ?? Platform.AppContext);
    }
}

