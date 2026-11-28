using Bloomreach;
using ExampleApp.Controls;
using ExampleApp.Services;
using Microsoft.Maui.Controls.Shapes;

namespace ExampleApp.Pages;

public class FetchingPage : TabPage
{
    private const string ResultPlaceholder = "Result will appear here.";
    private readonly Label _result = new() { Text = ResultPlaceholder, TextColor = Theme.MutedText, FontSize = 14, AutomationId = AutomationIds.FetchResult };
    private readonly ContentView _appInbox = new() { Margin = new Thickness(5) };

    public FetchingPage() : base("Fetching")
    {
        var fetch = new ExponeaContainer("Fetch").With(
            new ExponeaButton("Fetch Consents", FetchConsents, automationId: AutomationIds.FetchConsents),
            new ExponeaButton("Fetch Recommendations", () => new FetchRecommendationsModal().ShowAsync(Navigation), automationId: AutomationIds.FetchRecommendations),
            new ExponeaButton("Fetch Segments", FetchSegments, automationId: AutomationIds.FetchSegments),
            _appInbox);
        var resultBox = new Border
        {
            Stroke = Theme.BoxBorder,
            StrokeThickness = 1,
            StrokeShape = new Rectangle(),
            BackgroundColor = Theme.BoxFill,
            Margin = new Thickness(10, 0),
            Content = new ScrollView { Content = new ContentView { Padding = new Thickness(10), Content = _result } }
        };
        // the result panel fills the rest of the screen
        var result = new ExponeaContainer("Result", actionIcon: "ic_clear_inverse.png", onAction: ClearResult, actionAutomationId: AutomationIds.ClearResult)
            .Fill(resultBox);

        var layout = new Grid { Padding = new Thickness(10), RowDefinitions = { new(GridLength.Auto), new(GridLength.Star) } };
        layout.Add(fetch, 0, 0);
        layout.Add(result, 0, 1);
        Body = layout;
    }

    protected override void UpdateStatus()
    {
        base.UpdateStatus();
        // native App Inbox button, styled by SetAppInboxProvider; available once the SDK runs
        _appInbox.Content = null;
        if (Bloomreach.BloomreachSDK.IsConfigured() && Bloomreach.BloomreachSDK.GetAppInboxButton() is { } button)
        {
            button.AutomationId = AutomationIds.OpenInbox;
            button.HeightRequest = 40;
            _appInbox.Content = button;
        }
    }

    private async Task FetchConsents()
    {
        try
        {
            SetResult(ExampleSdk.Format(await Bloomreach.BloomreachSDK.FetchConsents()));
        }
        catch (Exception e)
        {
            SetResult($"Error fetching consents {e.Message}");
        }
    }

    private async Task FetchSegments()
    {
        try
        {
            SetResult(ExampleSdk.Format(await Bloomreach.BloomreachSDK.GetSegments("discovery", force: true)));
        }
        catch (Exception e)
        {
            SetResult($"Error fetching segments {e.Message}");
        }
    }

    private void SetResult(string text)
    {
        _result.Text = text;
        _result.TextColor = Theme.Black;
    }

    private void ClearResult()
    {
        _result.Text = ResultPlaceholder;
        _result.TextColor = Theme.MutedText;
        ShowSnackbar("Result cleared");
    }
}
