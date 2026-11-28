using Microsoft.Maui.Controls.PlatformConfiguration;
using Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific;

namespace ExampleApp.Pages;

/// <summary>Full-screen overlay with a dark header (title and white icons), like the RN status and log screens.</summary>
public abstract class OverlayPage : ContentPage
{
    private readonly HorizontalStackLayout _icons = new() { Spacing = 14, VerticalOptions = LayoutOptions.Center };

    protected OverlayPage(string title, string closeAutomationId)
    {
        BackgroundColor = Theme.Dark;
        On<iOS>().SetModalPresentationStyle(UIModalPresentationStyle.FullScreen);
#if IOS
        SafeAreaEdges = new SafeAreaEdges(SafeAreaRegions.Container);
#endif
        AddIcon("ic_clear.png", closeAutomationId, () => Navigation.PopModalAsync());
        Header = new Grid
        {
            Padding = new Thickness(16, 8, 16, 12),
            ColumnDefinitions = { new(GridLength.Star), new(GridLength.Auto) }
        };
        Header.Add(new Label { Text = title, TextColor = Theme.White, FontSize = 18, FontAttributes = FontAttributes.Bold, VerticalOptions = LayoutOptions.Center });
        Header.Add(_icons, 1);
    }

    protected Grid Header { get; }

    /// <summary>Header icons are added right to left of the close icon.</summary>
    protected void AddIcon(string source, string automationId, Func<Task> onTap)
    {
        var icon = new Image { Source = source, WidthRequest = 24, HeightRequest = 24, AutomationId = automationId };
        icon.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(async () => await onTap()) });
        _icons.Insert(Math.Max(0, _icons.Count - 1), icon);
    }

    protected void SetBody(View body, Color background)
    {
        var layout = new Grid { RowDefinitions = { new(GridLength.Auto), new(1), new(GridLength.Star) } };
        layout.Add(Header, 0, 0);
        layout.Add(new BoxView { Color = Theme.DarkBorder }, 0, 1);
        layout.Add(new ContentView { BackgroundColor = background, Content = body }, 0, 2);
        Content = layout;
    }
}
