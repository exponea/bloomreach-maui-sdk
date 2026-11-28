using Foundation;
using UIKit;

namespace ExampleApp;

// iOS 27+ requires apps to adopt the UIScene lifecycle; see UIApplicationSceneManifest in Info.plist.
// With scenes, iOS delivers universal links to the scene delegate, not to AppDelegate.ContinueUserActivity.
// Custom URL scheme opens are handled via the SceneOpenUrl lifecycle event in MauiProgram.
[Register("SceneDelegate")]
public class SceneDelegate : MauiUISceneDelegate
{
    private static NSUserActivity? _lastHandledActivity;

    // Cold start: the link that launched the app arrives in the connection options.
    public override void WillConnect(UIScene scene, UISceneSession session, UISceneConnectionOptions connectionOptions)
    {
        base.WillConnect(scene, session, connectionOptions);
        foreach (var activity in connectionOptions.UserActivities ?? new NSSet<NSUserActivity>())
        {
            HandleUserActivity(activity);
        }
        foreach (var context in connectionOptions.UrlContexts ?? new NSSet<UIOpenUrlContext>())
        {
            ExampleApp.Services.DeepLinkRouter.HandleIncomingLink(new Uri(context.Url.AbsoluteString!));
        }
    }

    // App already running: universal link.
    public override bool ContinueUserActivity(UIScene scene, NSUserActivity userActivity)
    {
        var handled = base.ContinueUserActivity(scene, userActivity);
        return HandleUserActivity(userActivity) || handled;
    }

    private static bool HandleUserActivity(NSUserActivity userActivity)
    {
        // Guard against the same activity being delivered both at connect time and via ContinueUserActivity,
        // which would track the campaign click twice.
        if (ReferenceEquals(userActivity, _lastHandledActivity)) return true;
        if (userActivity.ActivityType != "NSUserActivityTypeBrowsingWeb" || userActivity.WebPageUrl?.AbsoluteString is not { } url)
        {
            return false;
        }
        _lastHandledActivity = userActivity;
        ExampleApp.Services.DeepLinkRouter.HandleIncomingLink(new Uri(url));
        return true;
    }
}
