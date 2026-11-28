using Bloomreach;
using Bloomreach.View;
using ExampleApp.Controls;
using ExampleApp.Services;

namespace ExampleApp.Pages;

/// <summary>In-app content blocks: placeholders (including inside a recycled list), carousels and the runtime controller lab.</summary>
public class ContentBlocksPage : TabPage
{
    public const string TopPlaceholderId = "example_top";
    public const string ListPlaceholderId = "example_list";
#if IOS
    public const string PlatformPlaceholderId = "ph_x_example_iOS";
#else
    public const string PlatformPlaceholderId = "ph_x_example_Android";
#endif
    private const int Products = 999;
    private const int ContentBlockFrequency = 5;

    private readonly ContentView _body = new();
    private readonly View _basic;

    public ContentBlocksPage() : base("In-app CB", Theme.AltScreenBackground)
    {
        var tabs = new SubTabs(new[]
        {
            new SegmentOption("Basic", AutomationIds.CbTabClassic),
            new SegmentOption("Runtime Control", AutomationIds.CbTabRuntimeLab)
        });
        _basic = BuildBasic();
        // a fresh lab each time, like the other example apps unmount it: its log starts empty
        tabs.SelectedChanged += index => _body.Content = index == 1 ? new RuntimeControllerLabView() : _basic;
        _body.Content = _basic;
        var layout = new Grid { Padding = new Thickness(12, 0, 12, 0), RowDefinitions = { new(GridLength.Auto), new(GridLength.Star) } };
        layout.Add(tabs, 0, 0);
        layout.Add(_body, 0, 1);
        Body = layout;
    }

    private static View BuildBasic()
    {
        var content = new ContentView();
        var placeholders = BuildPlaceholderList();
        View? carousels = null;
        var toggle = new Switch { OnColor = Theme.Yellow, ThumbColor = Color.FromArgb("#F4F3F4"), AutomationId = AutomationIds.ToggleCarousels };
        toggle.Toggled += (_, e) => content.Content = e.Value ? carousels ??= new CarouselsView() : placeholders;
        var row = new Grid { ColumnDefinitions = { new(GridLength.Star), new(GridLength.Auto) } };
        row.Add(new Label { Text = "Show Carousels", FontSize = 14, TextColor = Theme.Black, VerticalOptions = LayoutOptions.Center });
        row.Add(toggle, 1);
        content.Content = placeholders;
        var layout = new Grid { RowDefinitions = { new(GridLength.Auto), new(GridLength.Star) } };
        layout.Add(new ExponeaContainer().With(row), 0, 0);
        layout.Add(content, 0, 1);
        return layout;
    }

    private record ListRow(string Kind, int Index = 0);

    // One recycled list: the two placeholder panels, the list panel hint, then products with an inline content block
    private static CollectionView BuildPlaceholderList()
    {
        var rows = new List<ListRow> { new("top"), new("platform"), new("listHint") };
        for (var i = 1; i <= Products; i++)
        {
            rows.Add(new ListRow("product", i));
            if (i % ContentBlockFrequency == 0)
            {
                rows.Add(new ListRow("contentBlock", i));
            }
        }
        return new CollectionView { ItemsSource = rows, ItemTemplate = new RowTemplateSelector() };
    }

    public static View Placeholder(string placeholderId, string? automationId = null)
    {
        var placeholder = new InAppContentBlockPlaceholder(placeholderId, new LoggingContentBlockCallback());
        placeholder.HeightCompletion = height => MainThread.BeginInvokeOnMainThread(() => placeholder.HeightRequest = height);
        // the id sits on a wrapper: iOS leaves an empty native placeholder out of the accessibility tree,
        // and UI tests look the placeholder up whether or not a content block is showing
        return new Border { StrokeThickness = 0, Padding = 0, MinimumHeightRequest = 1, AutomationId = automationId, Content = placeholder };
    }

    private class RowTemplateSelector : DataTemplateSelector
    {
        private static readonly string[] Icons = { "ic_dialog_map.png", "ic_media_route.png", "ic_menu_search.png", "ic_star.png" };
        private const string Lorem = "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua.";

        private readonly DataTemplate _top = new(() => new ExponeaContainer(hint: $"Placeholder: {TopPlaceholderId}")
            .With(Placeholder(TopPlaceholderId, AutomationIds.CbPlaceholderExampleTop)));

        private readonly DataTemplate _platform = new(() => new ExponeaContainer(hint: $"Placeholder: {PlatformPlaceholderId}")
            .With(Placeholder(PlatformPlaceholderId, AutomationIds.CbPlaceholderExamplePlatform)));

        private readonly DataTemplate _listHint = new(() =>
            // the list's id sits on its panel, as in the other example apps: inline rows exist only once scrolled into view
            new ExponeaContainer(hint: $"Inline placeholder: {ListPlaceholderId} (every {ContentBlockFrequency}th row)")
            {
                Margin = new Thickness(10, 10, 10, 0),
                AutomationId = AutomationIds.CbPlaceholderExampleList
            });

        private readonly DataTemplate _contentBlock = new(() => new ContentView
        {
            BackgroundColor = Theme.White,
            Padding = new Thickness(10, 0),
            Margin = new Thickness(10, 0),
            Content = Placeholder(ListPlaceholderId)
        });

        private readonly DataTemplate _product = new(() =>
        {
            var icon = new Image { WidthRequest = 28, HeightRequest = 28, Margin = new Thickness(0, 0, 8, 0), VerticalOptions = LayoutOptions.Start };
            icon.SetBinding(Image.SourceProperty, new Binding(nameof(ListRow.Index), converter: new FuncConverter(i => Icons[(int)i! % Icons.Length])));
            var name = new Label { TextColor = Theme.Black, FontSize = 14 };
            name.SetBinding(Label.TextProperty, new Binding(nameof(ListRow.Index), stringFormat: "Product {0}"));
            var text = new VerticalStackLayout { Margin = new Thickness(0, 0, 50, 0) };
            text.Add(name);
            text.Add(new Label { Text = Lorem, TextColor = Theme.Black, FontSize = 14, HorizontalTextAlignment = TextAlignment.Justify });
            var row = new Grid { ColumnDefinitions = { new(GridLength.Auto), new(GridLength.Star) }, Padding = new Thickness(0, 8) };
            row.Add(icon);
            row.Add(text, 1);
            var item = new Grid { RowDefinitions = { new(0.5), new(GridLength.Auto) }, BackgroundColor = Theme.White, Padding = new Thickness(10, 0), Margin = new Thickness(10, 0) };
            item.Add(new BoxView { Color = Color.FromArgb("#222222") }, 0, 0);
            item.Add(row, 0, 1);
            return item;
        });

        protected override DataTemplate OnSelectTemplate(object item, BindableObject container) => ((ListRow)item).Kind switch
        {
            "top" => _top,
            "platform" => _platform,
            "listHint" => _listHint,
            "contentBlock" => _contentBlock,
            _ => _product
        };
    }

    private class FuncConverter : IValueConverter
    {
        private readonly Func<object?, object?> _convert;
        public FuncConverter(Func<object?, object?> convert) => _convert = convert;
        public object? Convert(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture) => _convert(value);
        public object? ConvertBack(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture) => throw new NotSupportedException();
    }

    /// <summary>Default SDK behaviour (tracking and opening links) plus logging.</summary>
    private class LoggingContentBlockCallback : InAppContentBlockCallback
    {
        public override void OnMessageShown(string placeholderId, InAppContentBlock contentBlock) =>
            MemoryLogger.Info($"Content block '{contentBlock.Name}' shown in {placeholderId}");

        public override void OnNoMessageFound(string placeholderId) =>
            MemoryLogger.Info($"No content block for {placeholderId}");

        public override void OnError(string placeholderId, InAppContentBlock? contentBlock, string errorMessage) =>
            MemoryLogger.Error($"Content block error in {placeholderId}: {errorMessage}");

        public override void OnCloseClicked(string placeholderId, InAppContentBlock contentBlock) =>
            MemoryLogger.Info($"Content block '{contentBlock.Name}' closed in {placeholderId}");

        public override void OnActionClicked(string placeholderId, InAppContentBlock contentBlock, InAppContentBlockAction action) =>
            MemoryLogger.Info($"Content block action '{action.Name}' ({action.Url}) clicked in {placeholderId}");
    }
}
