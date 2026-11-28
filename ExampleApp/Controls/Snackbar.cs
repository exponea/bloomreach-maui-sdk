using Microsoft.Maui.Controls.Shapes;

namespace ExampleApp.Controls;

/// <summary>Dark toast at the bottom of the screen for successful actions; hides itself after 2.2 s.</summary>
public class Snackbar : Border
{
    private static readonly TimeSpan Duration = TimeSpan.FromMilliseconds(2200);
    private readonly Label _text = new() { TextColor = Theme.White, FontSize = 14 };
    private CancellationTokenSource? _hide;

    public Snackbar()
    {
        BackgroundColor = Theme.Snackbar;
        StrokeThickness = 0;
        StrokeShape = new RoundRectangle { CornerRadius = 8 };
        Padding = new Thickness(14, 12);
        Margin = new Thickness(16, 0, 16, 20);
        VerticalOptions = LayoutOptions.End;
        InputTransparent = true;
        IsVisible = false;
        Opacity = 0;
        Content = _text;
    }

    public void Show(string message) => MainThread.BeginInvokeOnMainThread(async () =>
    {
        _hide?.Cancel();
        var hide = _hide = new CancellationTokenSource();
        _text.Text = message;
        IsVisible = true;
        TranslationY = 20;
        await Task.WhenAll(this.FadeToAsync(1, 180), this.TranslateToAsync(0, 0, 180));
        try
        {
            await Task.Delay(Duration, hide.Token);
        }
        catch (TaskCanceledException)
        {
            return;
        }
        await Task.WhenAll(this.FadeToAsync(0, 160), this.TranslateToAsync(0, 20, 160));
        IsVisible = false;
    });
}
