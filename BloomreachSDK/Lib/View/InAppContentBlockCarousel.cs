using Microsoft.Maui.Handlers;
#if IOS
using UIKit;
using NativeView = UIKit.UIView;
#elif ANDROID
using NativeView = Android.Views.View;
#endif

namespace Bloomreach.View;

/// <summary>
/// Shows the in-app content blocks of a placeholder as an automatically rotating carousel.
/// Register <see cref="InAppContentBlockCarouselHandler"/> in your <c>MauiProgram</c>.
/// The view sets its own height from the displayed content.
/// </summary>
public class InAppContentBlockCarousel : Microsoft.Maui.Controls.View
{
    /// <param name="placeholderId">Placeholder ID of the content blocks.</param>
    /// <param name="maxMessagesCount">Maximum number of content blocks to rotate; 0 for no limit.</param>
    /// <param name="scrollDelay">Seconds each content block is shown; 0 for the default (3 seconds).</param>
    /// <param name="callback">Optional callback receiving carousel events.</param>
    public InAppContentBlockCarousel(string placeholderId, int maxMessagesCount = 0, int scrollDelay = 0, ContentBlockCarouselCallback? callback = null)
    {
        PlaceholderId = placeholderId;
        MaxMessagesCount = maxMessagesCount;
        ScrollDelay = scrollDelay;
        Callback = callback;
    }

    public string PlaceholderId { get; }
    public int MaxMessagesCount { get; }
    public int ScrollDelay { get; }
    public ContentBlockCarouselCallback? Callback { get; }
}

public partial class InAppContentBlockCarouselHandler { }

#if IOS || ANDROID
public partial class InAppContentBlockCarouselHandler : ViewHandler<InAppContentBlockCarousel, NativeView>
{
    public InAppContentBlockCarouselHandler() : base(PropertyMapper) { }

    private static readonly IPropertyMapper<InAppContentBlockCarousel, InAppContentBlockCarouselHandler> PropertyMapper =
        new PropertyMapper<InAppContentBlockCarousel, InAppContentBlockCarouselHandler>(ViewMapper);

    protected override NativeView CreatePlatformView()
    {
        var callback = VirtualView.Callback;
        var carousel = BloomreachSDK.GetInAppContentBlocksCarousel(
            VirtualView.PlaceholderId,
            VirtualView.MaxMessagesCount,
            VirtualView.ScrollDelay,
            callback?.OverrideDefaultBehavior ?? false,
            callback?.TrackActions ?? true,
            HandleNativeEvent,
            callback?.HasCustomFilter ?? false,
            callback?.HasCustomSort ?? false
        );
#if IOS
        return carousel as NativeView ?? new UIView();
#elif ANDROID
        return carousel as NativeView ?? new global::Android.Views.View(Platform.CurrentActivity ?? Platform.AppContext);
#endif
    }

    private void HandleNativeEvent(ContentBlockCarouselNativeData data)
    {
        var placeholderId = data.PlaceholderId ?? VirtualView?.PlaceholderId ?? "";
        if (data.MethodName == "onHeightUpdate" && data.Height is { } height)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                if (VirtualView == null) return;
#if ANDROID
                // the native host wraps its height around the carousel; a fixed HeightRequest would measure the
                // carousel at exactly that height, and it would stop reporting changes (taller blocks get cropped)
                VirtualView.InvalidateMeasure();
#else
                VirtualView.HeightRequest = height;
#endif
            });
        }
        var callback = VirtualView?.Callback;
        if (callback == null) return;
        switch (data.MethodName)
        {
            case "filterContentBlocks" or "sortContentBlocks" when data.RequestId != null:
                // answered synchronously: the native carousel reads the answer right after this call returns
                var source = (IList<InAppContentBlock>?)data.ContentBlocks ?? new List<InAppContentBlock>();
                IEnumerable<InAppContentBlock> chosen = source;
                try
                {
                    chosen = data.MethodName == "filterContentBlocks"
                        ? callback.FilterContentBlocks(source)
                        : callback.SortContentBlocks(source);
                }
                catch (Exception e)
                {
                    // always answer, so the carousel keeps the native default instead of waiting for a lost answer
                    BloomreachSDK.ThrowOrLog(new BloomreachException("InAppCB carousel: " + data.MethodName + " failed: " + e.Message));
                }
                finally
                {
                    BloomreachSDK.RespondToContentBlockCarouselSelector(data.RequestId, chosen.Select(block => block.Id));
                }
                break;
            case "onMessageShown" when data.ContentBlock != null:
                callback.OnMessageShown(placeholderId, data.ContentBlock.Value, data.Index ?? 0, data.Count ?? 0);
                break;
            case "onMessagesChanged":
                callback.OnMessagesChanged(data.Count ?? 0, (IList<InAppContentBlock>?)data.ContentBlocks ?? new List<InAppContentBlock>());
                break;
            case "onNoMessageFound":
                callback.OnNoMessageFound(placeholderId);
                break;
            case "onError":
                callback.OnError(placeholderId, data.ContentBlock, data.ErrorMessage ?? "");
                break;
            case "onCloseClicked" when data.ContentBlock != null:
                callback.OnCloseClicked(placeholderId, data.ContentBlock.Value);
                break;
            case "onActionClicked" when data.ContentBlock != null && data.Action != null:
                callback.OnActionClicked(placeholderId, data.ContentBlock.Value, data.Action.Value);
                break;
            case "onHeightUpdate" when data.Height != null:
                callback.OnHeightUpdate(placeholderId, data.Height.Value);
                break;
            default:
                BloomreachSDK.ThrowOrLog(new BloomreachException("InAppCB carousel: invalid data for event " + data.MethodName));
                break;
        }
    }
}
#endif
