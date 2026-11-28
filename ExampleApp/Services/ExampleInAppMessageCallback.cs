using System.Collections.Concurrent;
using Bloomreach;

namespace ExampleApp.Services;

/// <summary>
/// Handles in-app messages like the React Native example app: the app tracks clicks and closes itself,
/// routes button links to app screens, implements the GDPR consent dialog and the "StopSDK" test message.
/// </summary>
public class ExampleInAppMessageCallback : InAppMessageCallback
{
    private const string GdprAllowUrl = "https://bloomreach.com/tracking/allow";
    private const string GdprDenyUrl = "https://bloomreach.com/tracking/deny";
    private static readonly TimeSpan StopSdkDelay = TimeSpan.FromSeconds(4);

    private readonly ConcurrentDictionary<string, CancellationTokenSource> _pendingStops = new();

    public ExampleInAppMessageCallback() : base(overrideDefaultBehavior: true, trackActions: false) { }

    public override void InAppMessageShown(InAppMessage message)
    {
        MemoryLogger.Info($"In-app message '{message.Name}' shown");
        if (!message.Name.Contains("StopSDK"))
        {
            return;
        }
        // test message: stops the SDK a few seconds after it appears, unless one of its links stops it first
        CancelPendingStop(message.Id);
        var cancellation = new CancellationTokenSource();
        _pendingStops[message.Id] = cancellation;
        Task.Delay(StopSdkDelay, cancellation.Token).ContinueWith(async delay =>
        {
            if (delay.IsCanceled) return;
            _pendingStops.TryRemove(message.Id, out _);
            await ExampleSdk.StopAsync();
        });
    }

    public override void InAppMessageClickAction(InAppMessage message, InAppMessageButton button)
    {
        MemoryLogger.Info($"In-app action {button.Url} for message {message.Id}");
        Bloomreach.BloomreachSDK.TrackInAppMessageClick(message, button.Text, button.Url);
        switch (button.Url)
        {
            case GdprAllowUrl:
                Bloomreach.BloomreachSDK.TrackEvent(new Event("gdpr") { ["status"] = "allowed" });
                return;
            case GdprDenyUrl:
                _ = ExampleSdk.StopAsync();
                return;
            case null or "":
                return;
        }
        if (DeepLinkRouter.Resolve(button.Url) is { } destination)
        {
            if (destination is DeepLinkDestination.StopAndContinue or DeepLinkDestination.StopAndRestart)
            {
                CancelPendingStop(message.Id);
            }
            _ = DeepLinkRouter.Open(destination);
        }
        else
        {
            MainThread.BeginInvokeOnMainThread(async () => await Launcher.OpenAsync(button.Url));
        }
    }

    public override void InAppMessageCloseAction(InAppMessage message, InAppMessageButton? button, bool interaction)
    {
        MemoryLogger.Info($"In-app message {message.Id} closed by '{button?.Text}', interaction: {interaction}");
        Bloomreach.BloomreachSDK.TrackInAppMessageClose(message, interaction, button?.Text);
    }

    public override void InAppMessageError(InAppMessage? message, string errorMessage)
    {
        MemoryLogger.Error($"In-app message {message?.Id} error: {errorMessage}");
    }

    private void CancelPendingStop(string messageId)
    {
        if (_pendingStops.TryRemove(messageId, out var cancellation))
        {
            cancellation.Cancel();
        }
    }
}
