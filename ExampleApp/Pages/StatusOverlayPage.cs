using ExampleApp.Controls;
using ExampleApp.Services;

namespace ExampleApp.Pages;

/// <summary>SDK configuration overview, opened from the Bloomreach logo in the header.</summary>
public class StatusOverlayPage : OverlayPage
{
    public StatusOverlayPage() : base("Exponea configuration", "btn_status_close")
    {
        // the example app configures neither option, so the SDK defaults apply
        const string frequency = "Default";
        var stack = new VerticalStackLayout();
        foreach (var (title, value) in new[]
                 {
                     ("Application ID", ExampleSdk.ApplicationId ?? "default-application"),
                     ("Regenerate Device ID On Anonymize", ExampleSdk.RegenerateDeviceIdOnAnonymize ? "On" : "Off"),
                     ("Push Token Tracking Frequency", frequency)
                 })
        {
            stack.Add(new ExponeaContainer(title).With(new Label { Text = value, TextColor = Theme.Dark, FontSize = 14, FontAttributes = FontAttributes.Bold }));
            stack.Add(new BoxView { HeightRequest = 1, Color = Theme.DarkBorder });
        }
        SetBody(new ScrollView { Content = stack }, Theme.White);
    }
}
