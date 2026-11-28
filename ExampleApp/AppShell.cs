using ExampleApp.Pages;
using ExampleApp.Services;

namespace ExampleApp;

/// <summary>Configuration screen, then five tabs like the other Bloomreach example apps.</summary>
public class AppShell : Shell
{
    public AppShell()
    {
        FlyoutBehavior = FlyoutBehavior.Disabled;
        // Bloomreach colors: black header, white tab bar with black active tab
        SetBackgroundColor(this, Theme.Black);
        SetForegroundColor(this, Theme.White);
        SetTitleColor(this, Theme.White);
        SetTabBarBackgroundColor(this, Theme.White);
        SetTabBarForegroundColor(this, Theme.Black);
        SetTabBarTitleColor(this, Theme.Black);
        SetTabBarUnselectedColor(this, Theme.TabInactive);
        Items.Add(new ShellContent
        {
            Route = Routes.Auth,
            ContentTemplate = new DataTemplate(typeof(AuthPage))
        });
        Items.Add(new TabBar
        {
            Route = Routes.Main,
            Items =
            {
                Tab<FetchingPage>("Fetching", Routes.Fetching, AutomationIds.NavFetching, "fetch.png"),
                Tab<TrackingPage>("Tracking", Routes.Tracking, AutomationIds.NavTracking, "track.png"),
                Tab<FlushingPage>("Flushing", Routes.Flushing, AutomationIds.NavFlushing, "flush.png"),
                Tab<AnonymizePage>("Anonymize", Routes.Anonymize, AutomationIds.NavAnonymize, "anonymize.png"),
                Tab<ContentBlocksPage>("In-app CB", Routes.ContentBlocks, AutomationIds.NavContentBlocks, "content_blocks.png")
            }
        });
    }

    private static ShellContent Tab<TPage>(string title, string route, string automationId, string icon) where TPage : Page => new()
    {
        Title = title,
        Route = route,
        Icon = icon,
        AutomationId = automationId,
        ContentTemplate = new DataTemplate(typeof(TPage))
    };
}
