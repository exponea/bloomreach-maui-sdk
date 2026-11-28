using Microsoft.Maui.Controls.Shapes;

namespace ExampleApp.Controls;

public record SegmentOption(string Label, string AutomationId);

/// <summary>Segmented control (bordered row, active segment light yellow) used on the configuration screen.</summary>
public class SegmentedControl : Border
{
    private readonly List<(Border Segment, Label Text)> _segments = new();
    public event Action<int>? SelectedChanged;
    public int Selected { get; private set; }

    public SegmentedControl(IReadOnlyList<SegmentOption> options, int selected = 0)
    {
        Stroke = Theme.InputBorder;
        StrokeThickness = 1;
        StrokeShape = new RoundRectangle { CornerRadius = 4 };
        Margin = new Thickness(10);
        Padding = 0;
        var grid = new Grid { ColumnSpacing = 0 };
        for (var i = 0; i < options.Count; i++)
        {
            var index = i;
            grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            var text = new Label { Text = options[i].Label, FontSize = 14, TextColor = Theme.DarkBorder, HorizontalOptions = LayoutOptions.Center };
            var segment = new Border { StrokeThickness = 0, Padding = new Thickness(0, 10), Content = text, AutomationId = options[i].AutomationId };
            segment.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(() => Select(index)) });
            grid.Add(segment, i);
            if (i > 0)
            {
                grid.Add(new BoxView { WidthRequest = 1, Color = Theme.InputBorder, HorizontalOptions = LayoutOptions.Start }, i);
            }
            _segments.Add((segment, text));
        }
        Content = grid;
        Select(selected, notify: false);
    }

    public void Select(int index, bool notify = true)
    {
        Selected = index;
        for (var i = 0; i < _segments.Count; i++)
        {
            _segments[i].Segment.BackgroundColor = i == index ? Theme.SegmentActive : Theme.White;
            _segments[i].Text.FontAttributes = i == index ? FontAttributes.Bold : FontAttributes.None;
        }
        if (notify) SelectedChanged?.Invoke(index);
    }
}

/// <summary>Row of rounded sub-tabs (active one yellow) used on the Flushing and In-app CB screens.</summary>
public class SubTabs : Grid
{
    private readonly List<Border> _tabs = new();
    public event Action<int>? SelectedChanged;

    public SubTabs(IReadOnlyList<SegmentOption> options, int selected = 0)
    {
        Margin = new Thickness(0, 10);
        for (var i = 0; i < options.Count; i++)
        {
            var index = i;
            ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            var tab = new Border
            {
                Stroke = Theme.InputBorder,
                StrokeThickness = 1,
                StrokeShape = new RoundRectangle { CornerRadius = Theme.Radius },
                MinimumHeightRequest = 48,
                Margin = new Thickness(5, 0),
                Padding = new Thickness(6, 0),
                AutomationId = options[i].AutomationId,
                Content = new Label
                {
                    Text = options[i].Label,
                    FontSize = 14,
                    FontAttributes = FontAttributes.Bold,
                    TextColor = Theme.Black,
                    HorizontalTextAlignment = TextAlignment.Center,
                    VerticalOptions = LayoutOptions.Center
                }
            };
            tab.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(() => Select(index)) });
            this.Add(tab, i);
            _tabs.Add(tab);
        }
        Select(selected, notify: false);
    }

    public void Select(int index, bool notify = true)
    {
        for (var i = 0; i < _tabs.Count; i++)
        {
            _tabs[i].BackgroundColor = i == index ? Theme.Yellow : Theme.White;
        }
        if (notify) SelectedChanged?.Invoke(index);
    }
}
