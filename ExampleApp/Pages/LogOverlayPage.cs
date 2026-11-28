using System.Collections.Specialized;
using Bloomreach;
using ExampleApp.Services;
using Microsoft.Maui.Controls.Shapes;

namespace ExampleApp.Pages;

/// <summary>App and native SDK logs (newest first) with level filters, opened from the logs icon in the header.</summary>
public class LogOverlayPage : OverlayPage
{
    private readonly CollectionView _list;
    private readonly Label _empty = new()
    {
        Text = "No log entries for selected level.",
        TextColor = Theme.MutedText,
        FontSize = 14,
        FontAttributes = FontAttributes.Italic,
        AutomationId = AutomationIds.LogsEmpty
    };
    private readonly List<Border> _pills = new();
    private LogLevel? _level;

    public LogOverlayPage() : base("SDK Logs", AutomationIds.LogsClose)
    {
        AddIcon("ic_copy.png", AutomationIds.LogsCopy, async () =>
            await Clipboard.Default.SetTextAsync(string.Join("\n", Visible().Select(line => $"{line.Meta} {line.Message}"))));
        AddIcon("ic_delete.png", AutomationIds.LogsClear, () =>
        {
            MemoryLogger.Clear();
            return Task.CompletedTask;
        });
        var filters = new Grid { BackgroundColor = Theme.White };
        var options = new (string Label, string Id, LogLevel? Level)[]
        {
            ("All", AutomationIds.LogsFilterAll, null),
            ("V", AutomationIds.LogsFilterVerbose, LogLevel.Verbose),
            ("D", AutomationIds.LogsFilterDebug, LogLevel.Debug),
            ("I", AutomationIds.LogsFilterInfo, LogLevel.Info),
            ("W", AutomationIds.LogsFilterWarn, LogLevel.Warn),
            ("E", AutomationIds.LogsFilterError, LogLevel.Error)
        };
        for (var i = 0; i < options.Length; i++)
        {
            var option = options[i];
            filters.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            var pill = new Border
            {
                Stroke = Theme.DarkBorder,
                StrokeThickness = 1,
                StrokeShape = new RoundRectangle { CornerRadius = 10 },
                Margin = new Thickness(5, 10),
                Padding = new Thickness(5),
                AutomationId = option.Id,
                Content = new Label { Text = option.Label, TextColor = Theme.Black, FontSize = 14, HorizontalOptions = LayoutOptions.Center }
            };
            pill.GestureRecognizers.Add(new TapGestureRecognizer
            {
                Command = new Command(() =>
                {
                    _level = option.Level;
                    Refresh();
                })
            });
            filters.Add(pill, i);
            _pills.Add(pill);
        }
        _list = new CollectionView
        {
            AutomationId = AutomationIds.ListLogs,
            ItemTemplate = new DataTemplate(() =>
            {
                var meta = new Label { FontSize = 12, FontFamily = Theme.Monospace, TextColor = Theme.MetaText, Margin = new Thickness(0, 0, 0, 2) };
                meta.SetBinding(Label.TextProperty, nameof(LogLine.Meta));
                var message = new Label { FontSize = 14, TextColor = Theme.Black };
                message.SetBinding(Label.TextProperty, nameof(LogLine.Message));
                var row = new VerticalStackLayout { Padding = new Thickness(0, 8) };
                row.Add(meta);
                row.Add(message);
                var item = new Grid { RowDefinitions = { new(GridLength.Auto), new(1) } };
                item.Add(row, 0, 0);
                item.Add(new BoxView { Color = Theme.LogRowBorder }, 0, 1);
                return item;
            })
        };
        var content = new Grid { Padding = new Thickness(16, 16, 16, 0), BackgroundColor = Theme.White };
        content.Add(_empty);
        content.Add(_list);
        var body = new Grid { RowDefinitions = { new(GridLength.Auto), new(GridLength.Star) } };
        body.Add(filters, 0, 0);
        body.Add(content, 0, 1);
        SetBody(body, Theme.White);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        MemoryLogger.Lines.CollectionChanged += OnLinesChanged;
        Refresh();
    }

    protected override void OnDisappearing()
    {
        MemoryLogger.Lines.CollectionChanged -= OnLinesChanged;
        base.OnDisappearing();
    }

    private void OnLinesChanged(object? sender, NotifyCollectionChangedEventArgs e) => Refresh();

    // a level filter shows exactly that level, like the other example apps
    private List<LogLine> Visible() =>
        MemoryLogger.Lines.Where(line => _level == null || line.Level == _level).Reverse().ToList();

    private void Refresh()
    {
        var levels = new LogLevel?[] { null, LogLevel.Verbose, LogLevel.Debug, LogLevel.Info, LogLevel.Warn, LogLevel.Error };
        for (var i = 0; i < _pills.Count; i++)
        {
            _pills[i].BackgroundColor = levels[i] == _level ? Theme.PillSelected : Theme.White;
        }
        var lines = Visible();
        _list.ItemsSource = lines;
        _list.IsVisible = lines.Count > 0;
        _empty.IsVisible = lines.Count == 0;
    }
}
