using ExampleApp.Controls;
using ExampleApp.Services;

namespace ExampleApp.Pages;

/// <summary>SDK configuration for an Engagement project or an event stream. Values are remembered between launches.</summary>
public class AuthPage : ContentPage
{
    private readonly ExponeaInput _projectToken = new("Project token", AutomationIds.AuthProjectToken, Pref("projectToken"));
    private readonly ExponeaInput _authorization = new("Authorization token", AutomationIds.AuthAuthorizationToken, Pref("authorization"));
    private readonly ExponeaInput _advancedAuth = new("Advanced Auth key (optional)", AutomationIds.AuthAdvancedAuth, Pref("advancedAuthKey"));
    private readonly ExponeaInput _streamId = new("Stream ID", AutomationIds.AuthStreamId, Pref("streamId"));
    private readonly ExponeaInput _jwtKeyId = new("JWT Key ID (optional)", AutomationIds.AuthJwtKeyId, Pref("jwtKeyId"));
    private readonly ExponeaInput _jwtSecret = new("JWT Secret (optional)", AutomationIds.AuthJwtSecret, Pref("jwtSecret"));
    private readonly ExponeaInput _registeredId = new("Registered (optional)", AutomationIds.AuthRegisteredId, Pref("registeredId"));
    private readonly ExponeaInput _baseUrl = new("Base URL", AutomationIds.AuthApiUrl, Pref("baseURL", "https://api.exponea.com"), keyboard: Keyboard.Url);
    private readonly ExponeaInput _applicationId = new("Application ID (optional)", AutomationIds.AuthApplicationId, Pref("applicationId"));
    private readonly VerticalStackLayout _projectFields = new();
    private readonly VerticalStackLayout _streamFields = new();
    private readonly ExponeaButton _start;
    private bool _isStream = Preferences.Get("isStream", false);

    public AuthPage()
    {
        Shell.SetNavBarIsVisible(this, false);
        Shell.SetTabBarIsVisible(this, false);
        BackgroundColor = Theme.AltScreenBackground;
        _jwtSecret.IsPassword = true;
        _projectFields.Add(_projectToken);
        _projectFields.Add(_authorization);
        _projectFields.Add(_advancedAuth);
        _streamFields.Add(_streamId);
        _streamFields.Add(_jwtKeyId);
        _streamFields.Add(_jwtSecret);
        _start = new ExponeaButton("Start", Start, automationId: AutomationIds.AuthStart);
        foreach (var input in new[] { _projectToken, _authorization, _streamId, _jwtKeyId, _jwtSecret, _baseUrl })
        {
            input.TextChanged += (_, _) => Validate();
        }
        var mode = new SegmentedControl(new[]
        {
            new SegmentOption("Project Config", AutomationIds.AuthModeProject),
            new SegmentOption("Stream Config", AutomationIds.AuthModeStream)
        }, _isStream ? 1 : 0);
        mode.SelectedChanged += index => SetMode(index == 1);

        var form = new VerticalStackLayout { Padding = new Thickness(10) };
        form.Add(mode);
        form.Add(_projectFields);
        form.Add(_streamFields);
        form.Add(_registeredId);
        form.Add(_baseUrl);
        form.Add(_applicationId);
        form.Add(_start);
        form.Add(new ExponeaButton("Clear local data", ClearLocalData, ExponeaButtonStyle.Secondary, automationId: AutomationIds.AuthClearLocalData));

        var header = new VerticalStackLayout { Padding = new Thickness(0, 10, 0, 0) };
        header.Add(new Label { Text = "Bloomreach", FontSize = 30, FontAttributes = FontAttributes.Bold, TextColor = Theme.Black, HorizontalTextAlignment = TextAlignment.Center, AutomationId = AutomationIds.AuthTitle });
        header.Add(new Label { Text = "SDK Configuration", FontSize = 20, FontAttributes = FontAttributes.Bold, TextColor = Theme.Black, HorizontalTextAlignment = TextAlignment.Center, Padding = new Thickness(0, 10, 0, 0) });
        var layout = new Grid { RowDefinitions = { new(GridLength.Auto), new(GridLength.Star) } };
        layout.Add(header, 0, 0);
        layout.Add(new ScrollView { Content = form }, 0, 1);
        Content = layout;
        SetMode(_isStream);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (Bloomreach.BloomreachSDK.IsConfigured())
        {
            // e.g. relaunched while the SDK kept running
            _ = ExampleSdk.Navigate(Routes.Fetching);
        }
    }

    private void SetMode(bool isStream)
    {
        _isStream = isStream;
        _projectFields.IsVisible = !isStream;
        _streamFields.IsVisible = isStream;
        Validate();
    }

    private void Validate()
    {
        _start.IsEnabled = _isStream
            // JWT key ID and secret are optional, but only together
            ? _streamId.Text.Length > 0 && _baseUrl.Text.Length > 0 && (_jwtKeyId.Text.Length > 0) == (_jwtSecret.Text.Length > 0)
            : _projectToken.Text.Length > 0 && _authorization.Text.Length > 0 && _baseUrl.Text.Length > 0;
    }

    private async Task Start()
    {
        var registeredId = _registeredId.Text.Length > 0 ? _registeredId.Text : null;
        var applicationId = _applicationId.Text.Length > 0 ? _applicationId.Text : "default-application";
        if (_isStream)
        {
            ExampleSdk.Configure(new StreamParams(_streamId.Text, _baseUrl.Text, _jwtKeyId.Text, _jwtSecret.Text, registeredId, applicationId));
        }
        else
        {
            ExampleSdk.Configure(new ProjectParams(_projectToken.Text, _authorization.Text, _baseUrl.Text, _advancedAuth.Text, registeredId, applicationId));
        }
        if (!Bloomreach.BloomreachSDK.IsConfigured())
        {
            await DisplayAlertAsync("Configuration Error", "The SDK was not configured, see the logs", "OK");
            return;
        }
        Save();
        await ExampleSdk.Navigate(Routes.Fetching);
    }

    private async Task ClearLocalData()
    {
        try
        {
            Bloomreach.BloomreachSDK.ClearLocalCustomerData(ExampleSdk.AppGroup);
            await DisplayAlertAsync("Success", "Local customer data has been cleared", "OK");
        }
        catch (Exception e)
        {
            await DisplayAlertAsync("Error", $"Failed to clear data: {e.Message}", "OK");
        }
    }

    private void Save()
    {
        Preferences.Set("isStream", _isStream);
        Preferences.Set("projectToken", _projectToken.Text);
        Preferences.Set("authorization", _authorization.Text);
        Preferences.Set("advancedAuthKey", _advancedAuth.Text);
        Preferences.Set("streamId", _streamId.Text);
        Preferences.Set("jwtKeyId", _jwtKeyId.Text);
        // the JWT secret is kept for convenience of the demo only; a real app never holds one
        Preferences.Set("jwtSecret", _jwtSecret.Text);
        Preferences.Set("registeredId", _registeredId.Text);
        Preferences.Set("baseURL", _baseUrl.Text);
        Preferences.Set("applicationId", _applicationId.Text);
    }

    private static string Pref(string key, string defaultValue = "") => Preferences.Get(key, defaultValue);
}
