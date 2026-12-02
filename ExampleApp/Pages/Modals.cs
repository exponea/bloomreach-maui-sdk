using Bloomreach;
using ExampleApp.Controls;
using ExampleApp.Services;

namespace ExampleApp.Pages;

public class IdentifyCustomerModal : ExponeaModal
{
    private readonly PropertyEditor _hardIds = new(AutomationIds.IdentifyHardIdKey, AutomationIds.IdentifyHardIdValue, AutomationIds.IdentifyHardIdAdd, "lbl_identify_hard_ids_json");
    private readonly PropertyEditor _properties = new(AutomationIds.IdentifyAttrName, AutomationIds.IdentifyAttrValue, AutomationIds.IdentifyAddAttr, AutomationIds.IdentifyAttrsJson);
    private readonly Action _onIdentified;

    public IdentifyCustomerModal(Action onIdentified) : base(AutomationIds.IdentifyCancel)
    {
        _onIdentified = onIdentified;
        Add(TitleLabel("Identify customer"));
        Add(Subtitle("Hard Ids"));
        Add(_hardIds);
        Add(Subtitle("Properties"));
        Add(_properties);
        Add(new ExponeaButton("Identify customer", () => Identify(withToken: false), automationId: AutomationIds.Identify));
        if (ExampleSdk.IsStream)
        {
            Add(new ExponeaButton("Identify with auth token", () => Identify(withToken: true), automationId: AutomationIds.IdentifyAuth));
        }
    }

    private async Task Identify(bool withToken)
    {
        var customer = new Customer(_hardIds.Properties);
        foreach (var property in _properties.Properties)
        {
            customer.WithProperty(property.Key, property.Value);
        }
        if (withToken)
        {
            if (!LocalJwtTokenGenerator.IsConfigured)
            {
                await DisplayAlertAsync("Error", "JWT generator is not configured", "OK");
                return;
            }
            customer.SdkAuthToken = LocalJwtTokenGenerator.GenerateToken(_hardIds.Properties);
            if (customer.SdkAuthToken == null)
            {
                await DisplayAlertAsync("Error", "Failed to generate JWT token", "OK");
                return;
            }
        }
        // Advanced auth: the customer token is requested for the identified customer, see ExampleAuthProvider.
        CustomerTokenStorage.INSTANCE.SetCustomerIds(_hardIds.Properties);
        try
        {
            Bloomreach.BloomreachSDK.IdentifyCustomer(customer);
        }
        catch (Exception e)
        {
            await DisplayAlertAsync("Error", $"Failed to identify customer: {e.Message}", "OK");
            return;
        }
        ExampleSdk.CustomerIds = new Dictionary<string, string>(_hardIds.Properties);
        MemoryLogger.Info($"Customer identified: {ExampleSdk.Format(_hardIds.Properties)}");
        await DisplayAlertAsync("Success", "Customer identified successfully", "OK");
        await CloseAsync();
        _onIdentified();
    }
}

public class TrackEventModal : ExponeaModal
{
    private record Preset(string Label, string Category, string Value);

    private const string CustomEvent = "(custom event)";
    private const string PresetEventName = "event_name";
    private const string PresetPropertyKey = "property";

    private static readonly Preset[] Presets =
    {
        new("Control Group", "Core rendering", "test_msg_control_group"),
        new("Alert Rich", "Core rendering", "test_msg_alert_rich"),
        new("Alert Legacy", "Core rendering", "test_msg_alert_legacy"),
        new("Slide-in", "Core rendering", "test_msg_slidein"),
        new("Modal", "Core rendering", "test_msg_modal"),
        new("Fullscreen", "Core rendering", "test_msg_fullscreen"),
        new("HTML", "Core rendering", "test_msg_html"),
        new("HTML No Close", "Core rendering", "test_msg_html_noclose"),
        new("Data Link External", "Core rendering", "test_msg_datalink"),
        new("UL Data Link + HTML Attr", "Core rendering", "test_msg_datalink_html_attr"),
        new("Auto Close 5s", "Behaviour", "test_msg_autoclose"),
        new("Stop SDK", "Behaviour", "test_msg_stop_sdk"),
        new("Stop And Restart", "Behaviour", "test_msg_stop_restart"),
        new("GDPR Dialog", "GDPR", "test_msg_gdpr"),
        new("GDPR No Consents Customer", "GDPR", "test_msg_gdpr_no_consents"),
        new("AB Variant A", "A/B testing", "test_msg_ab_variant_a"),
        new("AB Variant B", "A/B testing", "test_msg_ab_variant_b")
    };

    private readonly ExponeaInput _eventType = new("Event type", AutomationIds.EventName, "test_event", compact: true);
    private readonly PropertyEditor _properties;
    private readonly ExponeaButton _track;

    public TrackEventModal() : base("btn_track_event_close")
    {
        _properties = new PropertyEditor(AutomationIds.EventAttrName, AutomationIds.EventAttrValue, AutomationIds.EventAddAttr, AutomationIds.EventPropsJson,
            new Dictionary<string, string> { { "event_name", "test_event" } });
        var items = new List<string> { CustomEvent };
        items.AddRange(Presets.Select(p => $"{p.Category} - {p.Label}"));
        // picker box like the other example apps: shows the selection, opens the native list on tap
        var selection = new Label { Text = items[0], FontSize = 14, TextColor = Theme.Dark, VerticalOptions = LayoutOptions.Center, AutomationId = AutomationIds.InAppPresetSelectedLabel };
        var pickerBox = new ExponeaInput("", null, compact: true) { Content = selection, AutomationId = AutomationIds.InAppPreset };
        pickerBox.GestureRecognizers.Add(new TapGestureRecognizer
        {
            Command = new Command(async () =>
            {
                var chosen = await DisplayActionSheetAsync("Event preset", "Cancel", null, items.ToArray());
                var index = chosen == null ? -1 : items.IndexOf(chosen);
                if (index < 0) return;
                selection.Text = items[index];
                var preset = index > 0 ? Presets[index - 1] : null;
                _eventType.IsEnabled = preset == null;
                if (preset != null)
                {
                    _eventType.Text = PresetEventName;
                    _properties.Set(new Dictionary<string, string> { { PresetPropertyKey, preset.Value } });
                }
            })
        });
        _eventType.TextChanged += (_, _) => _track!.IsEnabled = _eventType.Text.Length > 0;
        _track = new ExponeaButton("Track event", Track, automationId: AutomationIds.TrackEvent);

        Add(TitleLabel("Track Event"));
        Add(new ExponeaContainer().With(pickerBox, _eventType, Subtitle("Properties"), _properties, _track));
    }

    private async Task Track()
    {
        var name = _eventType.Text;
        // close first: an in-app message triggered by the event can't show over a modal page on iOS
        await CloseAsync();
        try
        {
            var trackedEvent = new Event(name);
            foreach (var property in _properties.Properties)
            {
                trackedEvent[property.Key] = property.Value;
            }
            Bloomreach.BloomreachSDK.TrackEvent(trackedEvent);
            MemoryLogger.Info($"Event '{name}' tracked with {ExampleSdk.Format(_properties.Properties)}");
        }
        catch (Exception e)
        {
            Alerts.Show("Error tracking event", e.Message);
        }
    }
}

public class FetchRecommendationsModal : ExponeaModal
{
    public FetchRecommendationsModal() : base("btn_recommendation_dialog_cancel")
    {
        var id = new ExponeaInput("Recommendation id", AutomationIds.RecommendationId, compact: true) { Margin = new Thickness(0) };
        var fetch = new ExponeaButton("Fetch recommendation", async () =>
        {
            // close first, then report the result on the screen below (success or error)
            var recommendationId = id.Text;
            await CloseAsync();
            try
            {
                var recommendations = await Bloomreach.BloomreachSDK.FetchRecommendation(new CustomerRecommendationOptions(id: recommendationId, fillWithRandom: true));
                Alerts.Show("Received recommendations", ExampleSdk.Format(recommendations));
            }
            catch (Exception e)
            {
                Alerts.Show("Error fetching recommendations", e.Message);
            }
        }, automationId: "btn_recommendation_dialog_fetch")
        { IsEnabled = false };
        id.TextChanged += (_, _) => fetch.IsEnabled = id.Text.Length > 0;
        Add(TitleLabel("Fetch recommendations", bold: false));
        Add(new ExponeaContainer { Margin = new Thickness(0, 10) }.With(id));
        Add(fetch);
    }
}

public class AnonymizeModal : ExponeaModal
{
    public AnonymizeModal(Action onAnonymized) : base("btn_anonymize_close")
    {
        var projectToken = new ExponeaInput("Project token", "fld_anonymize_project_token");
        var authorization = new ExponeaInput("Authorization token", "fld_anonymize_authorization");
        var baseUrl = new ExponeaInput("Base URL (optional)", "fld_anonymize_base_url", keyboard: Keyboard.Url);
        Add(TitleLabel("Anonymize customer"));
        Add(Subtitle("New Exponea project (optional)"));
        Add(new Label { Text = "Leave empty to anonymize without switching projects", FontSize = 14, TextColor = Theme.MutedText, Margin = new Thickness(0, 0, 0, 10) });
        Add(projectToken);
        Add(authorization);
        Add(baseUrl);
        Add(new ExponeaButton("Anonymize customer", async () =>
        {
            var oldCookie = Bloomreach.BloomreachSDK.GetCustomerCookie();
            try
            {
                if (projectToken.Text.Length > 0)
                {
                    var url = baseUrl.Text.Length > 0 ? baseUrl.Text : Preferences.Get("baseURL", "https://api.exponea.com");
                    Bloomreach.BloomreachSDK.Anonymize(new Project(projectToken.Text, authorization.Text, url));
                }
                else
                {
                    Bloomreach.BloomreachSDK.Anonymize();
                }
            }
            catch (Exception e)
            {
                await DisplayAlertAsync("Error", $"Failed to anonymize: {e.Message}", "OK");
                return;
            }
            ExampleSdk.CustomerIds = new Dictionary<string, string>();
            MemoryLogger.Info("Anonymized");
            onAnonymized();
            // a popped modal's Navigation no longer pushes anything: open the result from the window's root page
            var navigation = Window?.Page?.Navigation ?? Navigation;
            await CloseAsync();
            await new AnonymizedModal(oldCookie, Bloomreach.BloomreachSDK.GetCustomerCookie()).ShowAsync(navigation);
        }, automationId: "btn_anonymize_customer"));
    }
}

public class AnonymizedModal : ExponeaModal
{
    public AnonymizedModal(string? oldCookie, string? newCookie) : base("btn_anonymized_close")
    {
        Add(new Label
        {
            Text = "Success",
            FontSize = 24,
            FontAttributes = FontAttributes.Bold,
            TextColor = Theme.Black,
            HorizontalTextAlignment = TextAlignment.Center,
            Margin = new Thickness(30, 10, 30, 15),
            AutomationId = "lbl_anonymized_title"
        });
        Add(new Label
        {
            Text = $"Customer anonymized\n\nOld cookie: {oldCookie}\nNew cookie: {newCookie}",
            FontSize = 16,
            TextColor = Theme.Black,
            HorizontalTextAlignment = TextAlignment.Center,
            Margin = new Thickness(0, 0, 0, 10)
        });
        Add(new ExponeaButton("OK", CloseAsync, automationId: "btn_anonymized_ok"));
    }
}

public class StopIntegrationModal : ExponeaModal
{
    public StopIntegrationModal() : base("btn_stop_close")
    {
        Add(TitleLabel("SDK stopped!", bold: false, centered: false));
        Add(Subtitle("SDK has been de-integrated from your app."));
        Add(Subtitle("You may return app 'Back to Auth' to re-integrate."));
        Add(Subtitle("You may 'Continue' in using app without initialised SDK."));
        Add(new ExponeaButton("Back to Auth", async () =>
        {
            await CloseAsync();
            await ExampleSdk.ReturnToAuth();
        }, automationId: "btn_stop_back_to_auth"));
        Add(new ExponeaButton("Continue", CloseAsync, automationId: "btn_stop_continue"));
    }
}
