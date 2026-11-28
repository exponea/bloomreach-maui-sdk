using Microsoft.Maui.Controls.Shapes;

namespace ExampleApp.Controls;

/// <summary>Key/value editor: compact "key" and "value" inputs, "Add", and the current values as JSON.</summary>
public class PropertyEditor : VerticalStackLayout
{
    private readonly Label _json = new() { FontSize = 14, TextColor = Theme.Black };
    private readonly Border _jsonBox;

    public Dictionary<string, string> Properties { get; } = new();

    public PropertyEditor(
        string keyAutomationId,
        string valueAutomationId,
        string addAutomationId,
        string jsonAutomationId,
        IDictionary<string, string>? initial = null)
    {
        var key = new ExponeaInput("key", keyAutomationId, compact: true);
        var value = new ExponeaInput("value", valueAutomationId, compact: true);
        var add = new ExponeaButton("Add", async () =>
        {
            Properties[key.Text] = value.Text;
            key.Text = "";
            value.Text = "";
            Refresh();
            // the keyboard would otherwise cover the dialog's submit button
            await key.Entry.HideSoftInputAsync(CancellationToken.None);
            await value.Entry.HideSoftInputAsync(CancellationToken.None);
        }, compact: true, automationId: addAutomationId)
        { IsEnabled = false };
        key.TextChanged += (_, _) => add.IsEnabled = key.Text.Length > 0;
        _json.AutomationId = jsonAutomationId;
        _jsonBox = new Border
        {
            BackgroundColor = Theme.BoxFill,
            Stroke = Theme.BoxBorder,
            StrokeThickness = 1,
            StrokeShape = new Rectangle(),
            Padding = new Thickness(5),
            Margin = new Thickness(5, 0),
            Content = _json
        };
        Add(key);
        Add(value);
        Add(add);
        Add(_jsonBox);
        if (initial != null)
        {
            foreach (var pair in initial) Properties[pair.Key] = pair.Value;
        }
        Refresh();
    }

    public void Set(IDictionary<string, string> values)
    {
        Properties.Clear();
        foreach (var pair in values) Properties[pair.Key] = pair.Value;
        Refresh();
    }

    private void Refresh()
    {
        _jsonBox.IsVisible = Properties.Count > 0;
        _json.Text = Newtonsoft.Json.JsonConvert.SerializeObject(Properties, Newtonsoft.Json.Formatting.Indented);
    }
}
