using Microsoft.Maui.Controls.PlatformConfiguration;
using Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific;
using Microsoft.Maui.Controls.Shapes;

namespace ExampleApp.Controls;

/// <summary>
/// Dialog shown over a dimmed screen: white rounded card with a ✖ close glyph in the top-right corner.
/// Open it with <see cref="ShowAsync"/>.
/// </summary>
public class ExponeaModal : ContentPage
{
    private readonly VerticalStackLayout _body = new();

    public ExponeaModal(string? closeAutomationId = null)
    {
        BackgroundColor = Theme.ModalOverlay;
        On<iOS>().SetModalPresentationStyle(UIModalPresentationStyle.OverFullScreen);
        var close = new Label
        {
            Text = "✖",
            FontSize = 18,
            FontAttributes = FontAttributes.Bold,
            TextColor = Theme.DarkBorder,
            Padding = new Thickness(5),
            HorizontalOptions = LayoutOptions.End,
            VerticalOptions = LayoutOptions.Start,
            AutomationId = closeAutomationId
        };
        close.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(async () => await CloseAsync()) });
        var card = new Grid();
        card.Add(_body);
        card.Add(close);
        // the card takes the height of its content; long content scrolls with the dimmed background
        Content = new Microsoft.Maui.Controls.ScrollView
        {
            VerticalOptions = LayoutOptions.Center,
            Content = new Border
            {
                BackgroundColor = Theme.White,
                StrokeThickness = 0,
                StrokeShape = new RoundRectangle { CornerRadius = Theme.Radius },
                Padding = new Thickness(10),
                Margin = new Thickness(20),
                MinimumWidthRequest = 300,
                MinimumHeightRequest = 100,
                Shadow = new Shadow { Brush = Colors.Black, Offset = new Point(0, 2), Opacity = 0.25f, Radius = 4 },
                Content = card
            }
        };
    }

    protected void Add(View view) => _body.Add(view);

    protected static Label TitleLabel(string text, bool bold = true, bool centered = true) => new()
    {
        Text = text,
        FontSize = 24,
        FontAttributes = bold ? FontAttributes.Bold : FontAttributes.None,
        TextColor = Theme.Black,
        HorizontalTextAlignment = centered ? TextAlignment.Center : TextAlignment.Start,
        Margin = new Thickness(30, 10, 30, 15)
    };

    protected static Label Subtitle(string text) => new()
    {
        Text = text,
        FontSize = 16,
        FontAttributes = FontAttributes.Italic,
        TextColor = Theme.Black,
        Margin = new Thickness(0, 10, 0, 5)
    };

    public Task ShowAsync(INavigation navigation) => navigation.PushModalAsync(this, animated: false);

    public Task CloseAsync() =>
        Navigation.ModalStack.Contains(this) ? Navigation.PopModalAsync(animated: false) : Task.CompletedTask;

    protected override bool OnBackButtonPressed()
    {
        _ = CloseAsync();
        return true;
    }
}
