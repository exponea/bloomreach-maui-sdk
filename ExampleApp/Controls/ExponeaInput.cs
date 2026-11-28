using Microsoft.Maui.Controls.Shapes;

namespace ExampleApp.Controls;

/// <summary>Bordered white text input, 45 high or 30 when compact; grey when disabled.</summary>
public class ExponeaInput : Border
{
    public Entry Entry { get; }

    public ExponeaInput(string placeholder, string? automationId = null, string text = "", bool compact = false, Keyboard? keyboard = null)
    {
        Entry = new Entry
        {
            Placeholder = placeholder,
            Text = text,
            AutomationId = automationId,
            Keyboard = keyboard ?? Keyboard.Plain,
            IsSpellCheckEnabled = false,
            IsTextPredictionEnabled = false,
            FontSize = 14,
            TextColor = Theme.Black,
            BackgroundColor = Colors.Transparent,
            VerticalOptions = LayoutOptions.Center
        };
        Stroke = Theme.InputBorder;
        StrokeThickness = 1;
        StrokeShape = new RoundRectangle { CornerRadius = Theme.Radius };
        BackgroundColor = Theme.White;
        HeightRequest = compact ? 30 : 45;
        Margin = new Thickness(compact ? 5 : 10);
        Padding = new Thickness(compact ? 5 : 10, 0);
        Content = Entry;
        Entry.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(IsEnabled)) ApplyEnabled();
        };
    }

    public string Text
    {
        get => Entry.Text?.Trim() ?? "";
        set => Entry.Text = value;
    }

    public bool IsPassword
    {
        set => Entry.IsPassword = value;
    }

    public new bool IsEnabled
    {
        get => Entry.IsEnabled;
        set => Entry.IsEnabled = value;
    }

    public event EventHandler<TextChangedEventArgs> TextChanged
    {
        add => Entry.TextChanged += value;
        remove => Entry.TextChanged -= value;
    }

    private void ApplyEnabled()
    {
        BackgroundColor = Entry.IsEnabled ? Theme.White : Theme.BoxFill;
        Entry.TextColor = Entry.IsEnabled ? Theme.Black : Theme.MutedText;
    }
}
