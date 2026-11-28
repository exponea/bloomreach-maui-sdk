using ExampleApp.Controls;
using ExampleApp.Services;

namespace ExampleApp.Pages;

public class AnonymizePage : TabPage
{
    private readonly ExponeaButton _anonymize;
    private readonly ExponeaButton _stop;
    private bool _stopping;

    public AnonymizePage() : base("Anonymize")
    {
        _anonymize = new ExponeaButton("Anonymize", () => new AnonymizeModal(() => { }).ShowAsync(Navigation), automationId: AutomationIds.Anonymize);
        _stop = new ExponeaButton("Stop Integration", Stop, ExponeaButtonStyle.Warn, automationId: AutomationIds.StopIntegration);
        Body = Column(20,
            new ExponeaContainer("Anonymize", "Clears local customer data and starts a new anonymous session.").With(
                _anonymize,
                _stop));
    }

    private async Task Stop()
    {
        // taps queued while the SDK stops must not open more modals
        if (_stopping) return;
        _stopping = true;
        _stop.IsEnabled = false;
        try
        {
            await ExampleSdk.StopAsync();
            UpdateStatus();
            await new StopIntegrationModal().ShowAsync(Navigation);
        }
        finally
        {
            _stopping = false;
            UpdateStatus();
        }
    }

    protected override void UpdateStatus()
    {
        base.UpdateStatus();
        var configured = Bloomreach.BloomreachSDK.IsConfigured();
        _anonymize.IsEnabled = configured;
        _stop.IsEnabled = !_stopping;
    }
}
