using ExampleApp.Controls;
using ExampleApp.Services;
using Microsoft.Maui.Controls.Shapes;

namespace ExampleApp.Pages;

/// <summary>
/// Base of the tab screens. Header like the other Bloomreach example apps: Bloomreach logo (opens the SDK status),
/// SDK status dot and logs icon; plus a snackbar for successful actions.
/// </summary>
public abstract class TabPage : ContentPage
{
    private readonly Border _statusIndicator = new()
    {
        WidthRequest = 18,
        HeightRequest = 18,
        Stroke = Theme.White,
        StrokeThickness = 1,
        StrokeShape = new Ellipse(),
        AutomationId = AutomationIds.StatusSdkIndicator,
        VerticalOptions = LayoutOptions.Center,
        Margin = new Thickness(0, 0, 18, 0)
    };
    private readonly Snackbar _snackbar = new();
    private readonly Grid _root = new();

    protected TabPage(string title, Color? background = null)
    {
        Title = title;
        BackgroundColor = background ?? Theme.ScreenBackground;
        // named, so UI tests that look for an unnamed in-app close button cannot hit it
        var logo = new Image { Source = "ic_br_mini.png", WidthRequest = 24, HeightRequest = 24, AutomationId = AutomationIds.OpenStatus, VerticalOptions = LayoutOptions.Center, HorizontalOptions = LayoutOptions.Start };
        logo.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(async () => await Navigation.PushModalAsync(new StatusOverlayPage())) });
        var logs = new Image { Source = "ic_logs.png", WidthRequest = 24, HeightRequest = 24, AutomationId = AutomationIds.OpenLogs, VerticalOptions = LayoutOptions.Center };
        logs.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(async () => await Navigation.PushModalAsync(new LogOverlayPage())) });
        var right = new HorizontalStackLayout { HorizontalOptions = LayoutOptions.End, VerticalOptions = LayoutOptions.Center };
        right.Add(_statusIndicator);
        right.Add(logs);
        var header = new Grid { Padding = new Thickness(8, 0, 16, 0), ColumnDefinitions = { new(GridLength.Star), new(GridLength.Auto) } };
        header.Add(logo);
        header.Add(right, 1);
        Shell.SetTitleView(this, header);
        Content = _root;
    }

    /// <summary>The screen content, below the header.</summary>
    protected View Body
    {
        set
        {
            _root.Clear();
            _root.Add(value);
            _root.Add(_snackbar);
        }
    }

    protected void ShowSnackbar(string message) => _snackbar.Show(message);

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ExampleSdk.StateChanged += UpdateStatus;
        UpdateStatus();
    }

    protected override void OnDisappearing()
    {
        ExampleSdk.StateChanged -= UpdateStatus;
        base.OnDisappearing();
    }

    protected virtual void UpdateStatus()
    {
        _statusIndicator.BackgroundColor = Bloomreach.BloomreachSDK.IsConfigured() ? Theme.StatusOn : Theme.StatusOff;
    }

    /// <summary>Scrollable column with the screen padding used by the tab screens.</summary>
    protected static ScrollView Column(double padding, params View[] children)
    {
        var stack = new VerticalStackLayout { Padding = new Thickness(padding, padding, padding, 40) };
        foreach (var child in children) stack.Add(child);
        return new ScrollView { Content = stack };
    }

    protected static Label Text(string text, string? automationId = null, double fontSize = 14) => new()
    {
        Text = text,
        AutomationId = automationId,
        FontSize = fontSize,
        TextColor = Theme.Black,
        LineBreakMode = LineBreakMode.WordWrap
    };

    /// <summary>Equal-width row, like RN's flex row of buttons.</summary>
    protected static Grid Row(params View[] children)
    {
        var grid = new Grid();
        for (var i = 0; i < children.Length; i++)
        {
            grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            grid.Add(children[i], i);
        }
        return grid;
    }
}
