using Bloomreach;

namespace ExampleApp.Services;

public enum DeepLinkDestination
{
    Fetching,
    Tracking,
    Flushing,
    Anonymize,
    ContentBlocks,
    StopAndContinue,
    StopAndRestart
}

/// <summary>
/// Routes app links (https://mobile-sdk-example-apps.web.app/exponea/...), the exponea:// scheme and in-app
/// message buttons to app screens, the same way as the other Bloomreach example apps.
/// </summary>
public static class DeepLinkRouter
{
    public static DeepLinkDestination? Resolve(string url)
    {
        // order matters: "stopAndContinue" must not match "track" etc.
        // case-insensitive: System.Uri lowercases the host, so exponea://stopAndContinue arrives as stopandcontinue
        bool Has(string part) => url.Contains(part, StringComparison.OrdinalIgnoreCase);
        if (Has("stopAndContinue")) return DeepLinkDestination.StopAndContinue;
        if (Has("stopAndRestart")) return DeepLinkDestination.StopAndRestart;
        if (Has("flush")) return DeepLinkDestination.Flushing;
        if (Has("track")) return DeepLinkDestination.Tracking;
        if (Has("fetch")) return DeepLinkDestination.Fetching;
        if (Has("anonymize")) return DeepLinkDestination.Anonymize;
        if (Has("inappcb")) return DeepLinkDestination.ContentBlocks;
        return null;
    }

    /// <summary>Called by the platform code for every incoming link: tracks the campaign click and opens the screen.</summary>
    public static void HandleIncomingLink(Uri uri)
    {
        Bloomreach.BloomreachSDK.HandleCampaignClick(uri);
        var url = uri.OriginalString;
        MemoryLogger.Info($"Link received: {url}");
        // give the app a moment to finish launching before showing UI
        Task.Delay(TimeSpan.FromSeconds(1)).ContinueWith(async _ =>
        {
            Alerts.Show("Link received", $"Url: {url}");
            if (Resolve(url) is { } destination)
            {
                await Open(destination);
            }
        });
    }

    public static async Task Open(DeepLinkDestination destination)
    {
        try
        {
            switch (destination)
            {
                case DeepLinkDestination.StopAndContinue:
                    await ExampleSdk.StopAsync();
                    await ExampleSdk.Navigate(Routes.Fetching);
                    break;
                case DeepLinkDestination.StopAndRestart:
                    await ExampleSdk.StopAsync();
                    await ExampleSdk.ReturnToAuth();
                    break;
                default:
                    if (Bloomreach.BloomreachSDK.IsConfigured())
                    {
                        await ExampleSdk.Navigate(TabRoute(destination));
                    }
                    break;
            }
        }
        catch (Exception e)
        {
            MemoryLogger.Error($"Opening {destination} failed: {e.Message}");
        }
    }

    private static string TabRoute(DeepLinkDestination destination) => destination switch
    {
        DeepLinkDestination.Tracking => Routes.Tracking,
        DeepLinkDestination.Flushing => Routes.Flushing,
        DeepLinkDestination.Anonymize => Routes.Anonymize,
        DeepLinkDestination.ContentBlocks => Routes.ContentBlocks,
        _ => Routes.Fetching
    };
}
