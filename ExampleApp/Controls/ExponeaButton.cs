namespace ExampleApp.Controls;

public enum ExponeaButtonStyle
{
    Primary,
    Secondary,
    Warn
}

/// <summary>Yellow (primary), outlined (secondary) or red outlined (warn) button, 40 high or 30 when compact.</summary>
public class ExponeaButton : Button
{
    private readonly ExponeaButtonStyle _style;

    public ExponeaButton(string title, Func<Task> onClick, ExponeaButtonStyle style = ExponeaButtonStyle.Primary, bool compact = false, string? automationId = null)
    {
        _style = style;
        Text = title;
        AutomationId = automationId;
        HeightRequest = compact ? 30 : 40;
        MinimumHeightRequest = HeightRequest;
        Margin = new Thickness(5);
        Padding = new Thickness(8, 0);
        CornerRadius = (int)Theme.Radius;
        FontSize = 16;
        FontAttributes = FontAttributes.Bold;
        Clicked += async (_, _) =>
        {
            try
            {
                await onClick();
            }
            catch (Exception e)
            {
                Services.MemoryLogger.Error($"{title} failed: {e.Message}");
                Services.Alerts.Show("Error", $"{title} failed: {e.Message}");
            }
        };
        PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(IsEnabled)) ApplyStyle();
        };
        ApplyStyle();
    }

    public ExponeaButton(string title, Action onClick, ExponeaButtonStyle style = ExponeaButtonStyle.Primary, bool compact = false, string? automationId = null)
        : this(title, () =>
        {
            onClick();
            return Task.CompletedTask;
        }, style, compact, automationId)
    {
    }

    private void ApplyStyle()
    {
        BackgroundColor = !IsEnabled ? Theme.DisabledBackground : _style == ExponeaButtonStyle.Primary ? Theme.Yellow : Theme.White;
        TextColor = !IsEnabled ? Theme.DisabledText : _style == ExponeaButtonStyle.Warn ? Theme.Warn : Theme.Black;
        BorderWidth = _style == ExponeaButtonStyle.Primary ? 0 : 1;
        BorderColor = _style == ExponeaButtonStyle.Warn ? Theme.Warn : Theme.Black;
    }
}
