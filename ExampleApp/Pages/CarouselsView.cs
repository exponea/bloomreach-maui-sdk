using Bloomreach;
using Bloomreach.View;
using ExampleApp.Controls;
using ExampleApp.Services;

namespace ExampleApp.Pages;

/// <summary>Carousels: default, customized (delay, limit, filter and sort) and platform specific.</summary>
public class CarouselsView : ScrollView
{
#if IOS
    private const string PlatformCarouselId = "example_carousel_ios";
    private const string PlatformName = "iOS";
#else
    private const string PlatformCarouselId = "example_carousel_and";
    private const string PlatformName = "Android";
#endif

    public CarouselsView()
    {
        var status = new Label { FontSize = 14, TextColor = Theme.Black, AutomationId = AutomationIds.CarouselStatus, Text = StatusText("", -1, 0) };
        var stack = new VerticalStackLayout { Padding = new Thickness(0, 0, 0, 40) };
        stack.Add(new ExponeaContainer(hint: "Default Carousel: example_carousel").With(
            Identified(new InAppContentBlockCarousel("example_carousel", callback: new StatusCarouselCallback(status)), AutomationIds.CbCarouselDefault),
            status));
        stack.Add(new ExponeaContainer(hint: "Customized Carousel: example_carousel").With(
            Identified(new InAppContentBlockCarousel("example_carousel", maxMessagesCount: 5, scrollDelay: 10, callback: new FilteredCarouselCallback()),
                AutomationIds.CbCarouselFiltered)));
        stack.Add(new ExponeaContainer(hint: $"{PlatformName} Carousel: {PlatformCarouselId}").With(
            Identified(new InAppContentBlockCarousel(PlatformCarouselId, callback: new LoggingCarouselCallback()), AutomationIds.CbCarouselPlatform)));
        Content = stack;
    }

    // the id sits on a wrapper: iOS leaves an empty native carousel out of the accessibility tree
    private static View Identified(View carousel, string automationId) =>
        new Border { StrokeThickness = 0, Padding = 0, MinimumHeightRequest = 1, AutomationId = automationId, Content = carousel };

    // same wording as the other example apps, including the initial "Showing  as 0 of 0"
    private static string StatusText(string name, int index, int count) => $"Showing {name} as {index + 1} of {count}";

    private class LoggingCarouselCallback : ContentBlockCarouselCallback
    {
        public override void OnMessageShown(string placeholderId, InAppContentBlock contentBlock, int index, int count) =>
            MemoryLogger.Info($"Carousel {placeholderId} shows '{contentBlock.Name}' ({index + 1}/{count})");

        public override void OnMessagesChanged(int count, IList<InAppContentBlock> contentBlocks) =>
            MemoryLogger.Info($"Carousel content changed: {count} blocks");

        public override void OnNoMessageFound(string placeholderId) =>
            MemoryLogger.Info($"Carousel {placeholderId} has no content blocks");

        public override void OnError(string placeholderId, InAppContentBlock? contentBlock, string errorMessage) =>
            MemoryLogger.Error($"Carousel {placeholderId} error: {errorMessage}");

        public override void OnCloseClicked(string placeholderId, InAppContentBlock contentBlock) =>
            MemoryLogger.Info($"Carousel {placeholderId}: '{contentBlock.Name}' closed");

        public override void OnActionClicked(string placeholderId, InAppContentBlock contentBlock, InAppContentBlockAction action) =>
            MemoryLogger.Info($"Action {action.Name} has been clicked in carousel {placeholderId}");
    }

    private class StatusCarouselCallback : LoggingCarouselCallback
    {
        private readonly Label _status;

        public StatusCarouselCallback(Label status) => _status = status;

        public override void OnMessageShown(string placeholderId, InAppContentBlock contentBlock, int index, int count)
        {
            base.OnMessageShown(placeholderId, contentBlock, index, count);
            MainThread.BeginInvokeOnMainThread(() => _status.Text = StatusText(contentBlock.Name ?? "", index, count));
        }

        public override void OnMessagesChanged(int count, IList<InAppContentBlock> contentBlocks)
        {
            base.OnMessagesChanged(count, contentBlocks);
            if (contentBlocks.Count == 0)
            {
                MainThread.BeginInvokeOnMainThread(() => _status.Text = StatusText("", -1, count));
            }
        }
    }

    private class FilteredCarouselCallback : LoggingCarouselCallback
    {
        public override IList<InAppContentBlock> FilterContentBlocks(IList<InAppContentBlock> source) =>
            source.Where(block => block.Name?.Contains("discarded", StringComparison.OrdinalIgnoreCase) == true).ToList();

        public override IList<InAppContentBlock> SortContentBlocks(IList<InAppContentBlock> source) =>
            source.Reverse().ToList();
    }
}
