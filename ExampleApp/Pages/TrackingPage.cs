using Bloomreach;
#if ANDROID
using Android.Gms.Extensions;
#endif
using ExampleApp.Controls;
using ExampleApp.Services;

namespace ExampleApp.Pages;

public class TrackingPage : TabPage
{
    private readonly Label _cookie = Text("?", AutomationIds.CookieId);
    private readonly ExponeaButton _setAuthToken;

    public TrackingPage() : base("Tracking")
    {
        _setAuthToken = new ExponeaButton("Set auth token", SetAuthToken, ExponeaButtonStyle.Secondary, automationId: AutomationIds.SetAuthToken);
        var push = new ExponeaContainer("Push").With(
            new ExponeaButton("Authorize push notifications", RequestPush, automationId: AutomationIds.RequestPush));
#if ANDROID
        push.Add(new ExponeaButton("Track FCM Token", TrackFcmToken, ExponeaButtonStyle.Secondary, automationId: AutomationIds.TrackFcmToken));
#endif
        push.Add(Row(
            new ExponeaButton("Track Delivered", () =>
            {
                if (!Configured()) return;
                Bloomreach.BloomreachSDK.TrackDeliveredPush(NotificationPayload.Parse(new Dictionary<string, string> { { "campaign_id", "demo" } }));
                ShowSnackbar("Delivered push tracked (campaign_id=demo)");
            }, ExponeaButtonStyle.Secondary, automationId: AutomationIds.TrackPushDelivered),
            new ExponeaButton("Track Clicked", () =>
            {
                if (!Configured()) return;
                Bloomreach.BloomreachSDK.TrackClickedPush(new NotificationAction("app", "", "").WithAttribute("campaign_id", "demo"));
                ShowSnackbar("Clicked push tracked (campaign_id=demo)");
            }, ExponeaButtonStyle.Secondary, automationId: AutomationIds.TrackPushClicked)));

        Body = Column(20,
            new ExponeaContainer("Cookie ID").With(_cookie),
            new ExponeaContainer("Customer").With(
                new ExponeaButton("Identify customer", () => new IdentifyCustomerModal(RefreshCookie).ShowAsync(Navigation), automationId: AutomationIds.IdentifyCustomer),
                _setAuthToken),
            new ExponeaContainer("Events").With(
                new ExponeaButton("Track Custom Event", async () =>
                {
                    if (Configured()) await new TrackEventModal().ShowAsync(Navigation);
                }, automationId: AutomationIds.TrackCustomEvent),
                new ExponeaButton("Track Payment", () =>
                {
                    if (!Configured()) return;
                    Bloomreach.BloomreachSDK.TrackEvent(new Event("payment"));
                    ShowSnackbar("Payment Tracked");
                }, automationId: AutomationIds.TrackPayment),
                new ExponeaButton("Track Page View", () =>
                {
                    if (!Configured()) return;
                    Bloomreach.BloomreachSDK.TrackEvent(new Event("page_view") { ["name"] = "Tracking" });
                    ShowSnackbar("Page View Tracked");
                }, automationId: AutomationIds.TrackPageView)),
            push);
    }

    protected override void UpdateStatus()
    {
        base.UpdateStatus();
        RefreshCookie();
        _setAuthToken.IsVisible = ExampleSdk.IsStream;
    }

    private static bool Configured() => Bloomreach.BloomreachSDK.IsConfigured();

    private void RefreshCookie() => _cookie.Text = Bloomreach.BloomreachSDK.GetCustomerCookie() ?? "?";

    private async Task SetAuthToken()
    {
        if (ExampleSdk.CustomerIds.Count == 0)
        {
            await DisplayAlertAsync("Error", "Customer must be identified first.", "OK");
            return;
        }
        if (!LocalJwtTokenGenerator.IsConfigured)
        {
            await DisplayAlertAsync("Error", "JWT generator is not configured", "OK");
            return;
        }
        try
        {
            Bloomreach.BloomreachSDK.SetSdkAuthToken(LocalJwtTokenGenerator.GenerateToken(ExampleSdk.CustomerIds)!);
            ShowSnackbar("Success: Auth token updated");
        }
        catch (Exception e)
        {
            await DisplayAlertAsync("Error", $"Failed to set auth token: {e.Message}", "OK");
        }
    }

    private async Task RequestPush()
    {
        try
        {
            var granted = await Bloomreach.BloomreachSDK.RequestPushAuthorization();
            await DisplayAlertAsync("Push Notifications", granted ? "Notifications enabled successfully!" : "Notification permission was denied", "OK");
        }
        catch (Exception e)
        {
            await DisplayAlertAsync("Error", $"Failed to authorize notifications: {e.Message}", "OK");
        }
    }

#if ANDROID
    private async Task TrackFcmToken()
    {
        // the binding marks the Java API obsolete, but Firebase still documents it as the way to get the token
#pragma warning disable CS0618
        var token = await Firebase.Messaging.FirebaseMessaging.Instance.GetToken();
#pragma warning restore CS0618
        Bloomreach.BloomreachSDK.TrackPushToken(token.ToString()!);
        ShowSnackbar("Push token tracked");
    }
#endif
}
