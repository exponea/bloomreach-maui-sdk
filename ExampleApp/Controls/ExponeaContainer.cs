using Microsoft.Maui.Controls.Shapes;

namespace ExampleApp.Controls;

/// <summary>White rounded panel with an optional bold title, hint and header action icon.</summary>
public class ExponeaContainer : Border
{
    private readonly VerticalStackLayout _children = new();
    private readonly Grid _layout;

    public ExponeaContainer(string? title = null, string? hint = null, string? actionIcon = null, Action? onAction = null, string? actionAutomationId = null)
    {
        BackgroundColor = Theme.White;
        StrokeThickness = 0;
        StrokeShape = new RoundRectangle { CornerRadius = Theme.Radius };
        Margin = new Thickness(10);
        Padding = new Thickness(10);
        _layout = new Grid { RowDefinitions = { new(GridLength.Auto), new(GridLength.Auto), new(GridLength.Star) } };
        if (title != null || actionIcon != null)
        {
            var header = new Grid
            {
                Padding = new Thickness(0, 10, 0, 0),
                ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) }
            };
            if (title != null)
            {
                header.Add(new Label { Text = title, FontSize = 14, FontAttributes = FontAttributes.Bold, TextColor = Theme.Black, Padding = new Thickness(0, 0, 0, 10) });
            }
            if (actionIcon != null)
            {
                var icon = new Image { Source = actionIcon, WidthRequest = 20, HeightRequest = 20, AutomationId = actionAutomationId, VerticalOptions = LayoutOptions.Start };
                icon.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(() => onAction?.Invoke()) });
                header.Add(icon, 1);
            }
            _layout.Add(header, 0, 0);
        }
        if (hint != null)
        {
            _layout.Add(new Label { Text = hint, FontSize = 14, TextColor = Theme.Black, Padding = new Thickness(0, 10, 0, 10) }, 0, 1);
        }
        _layout.Add(_children, 0, 2);
        Content = _layout;
    }

    public ExponeaContainer With(params View[] views)
    {
        foreach (var view in views)
        {
            _children.Add(view);
        }
        return this;
    }

    public void Add(View view) => _children.Add(view);

    public void Clear() => _children.Clear();

    /// <summary>Content that fills the remaining height of the panel (e.g. a scrolling result box).</summary>
    public ExponeaContainer Fill(View view)
    {
        _layout.Remove(_children);
        _layout.Add(view, 0, 2);
        return this;
    }
}
