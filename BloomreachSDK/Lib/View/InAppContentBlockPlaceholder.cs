using System;
using Bloomreach;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Handlers;
#if IOS
using UIKit;
using NativeView = UIKit.UIView;
#elif ANDROID
using NativeView = Android.Views.View;
#endif

namespace Bloomreach.View;

public class InAppContentBlockPlaceholder : Microsoft.Maui.Controls.View
{
    public Action<float>? HeightCompletion { get; set; }
    public Action<bool>? OnContentReady { get; set; }
    public string PlaceholderId { get; }
    internal readonly InAppContentBlockCallback? BehaviourCallback;

    public InAppContentBlockPlaceholder(string placeholderId)
    {
        this.PlaceholderId = placeholderId;
        this.BehaviourCallback = null;
    }

    public InAppContentBlockPlaceholder(string placeholderId, InAppContentBlockCallback behaviourCallback)
    {
        this.PlaceholderId = placeholderId;
        this.BehaviourCallback = behaviourCallback;
    }

    internal object? CreateNativeView(Action<InAppContentBlockNativeData> onNativeAction) =>
        Bloomreach.BloomreachSDK.GetInAppContentBlocksPlaceholder(
            PlaceholderId,
            // the native bridges take the inverse flag
            !(BehaviourCallback?.OverrideDefaultBehavior ?? false),
            onNativeAction
        );
}

public partial class InAppContentBlockPlaceholderHandler { }

#if IOS || ANDROID
public partial class InAppContentBlockPlaceholderHandler : ViewHandler<InAppContentBlockPlaceholder, NativeView>
{

    public InAppContentBlockPlaceholderHandler() : base(PropertyMapper) { }

    private static readonly IPropertyMapper<InAppContentBlockPlaceholder, InAppContentBlockPlaceholderHandler> PropertyMapper =
        new PropertyMapper<InAppContentBlockPlaceholder, InAppContentBlockPlaceholderHandler>(ViewMapper);

    protected override NativeView CreatePlatformView()
    {
        // VirtualView should be ready
        // MauiContext should be ready
        var placeholderView = VirtualView.CreateNativeView(HandleNativeAction);
#if IOS
        return placeholderView as NativeView ?? new UIView();
#elif ANDROID
        return placeholderView as NativeView ?? new global::Android.Views.View(Platform.CurrentActivity ?? Platform.AppContext);
#endif
    }

    private void HandleNativeAction(InAppContentBlockNativeData nativeActionResult)
    {
        var methodName = nativeActionResult.MethodName;
        var placeholderId = nativeActionResult.PlaceholderId;
        var contentBlock = nativeActionResult.ContentBlock;
        var heightData = nativeActionResult.HeightUpdate ?? "0";
        var contentReady = nativeActionResult.ContentReadyUpdate ?? false;
        var errorMessage = nativeActionResult.ErrorMessage;
        var action = nativeActionResult.Action;
        switch (methodName.ToLowerInvariant())
        {
            case "onheightupdate":
                VirtualView.HeightCompletion?.Invoke((float)Convert.ToDouble(heightData, System.Globalization.CultureInfo.InvariantCulture));
                break;
            case "onmessageshown":
                if (contentBlock == null) {
                    BloomreachSDK.ThrowOrLog(new BloomreachException("InAppCB: Invalid data for Action method " + methodName));
                    return;
                }
                VirtualView.BehaviourCallback?.OnMessageShown(placeholderId, (InAppContentBlock)contentBlock);
                break;
            case "onnomessagefound":
                VirtualView.BehaviourCallback?.OnNoMessageFound(nativeActionResult.PlaceholderId);
                break;
            case "onerror":
                if (errorMessage == null) {
                    BloomreachSDK.ThrowOrLog(new BloomreachException("InAppCB: Invalid data for Action method " + methodName));
                    return;
                }
                VirtualView.BehaviourCallback?.OnError(placeholderId, contentBlock, errorMessage);
                break;
            case "oncloseclicked":
                if (contentBlock == null) {
                    BloomreachSDK.ThrowOrLog(new BloomreachException("InAppCB: Invalid data for Action method " + methodName));
                    return;
                }
                VirtualView.BehaviourCallback?.OnCloseClicked(placeholderId, (InAppContentBlock)contentBlock);
                break;
            case "onactionclicked":
                if (contentBlock == null || action == null) {
                    BloomreachSDK.ThrowOrLog(new BloomreachException("InAppCB: Invalid data for Action method " + methodName));
                    return;
                }
                VirtualView.BehaviourCallback?.OnActionClicked(placeholderId, (InAppContentBlock)contentBlock, (InAppContentBlockAction)action);
                break;
            case "oncontentready":
                VirtualView.OnContentReady?.Invoke(contentReady);
                break;
            default:
                BloomreachSDK.ThrowOrLog(new BloomreachException("InAppCB: Unknown Action method " + methodName));
                break;
        }
    }

    public override void SetVirtualView(IView view)
    {
        base.SetVirtualView(view);
        // PlatformView should be ready
        // VirtualView should be ready
    }

}
#endif
