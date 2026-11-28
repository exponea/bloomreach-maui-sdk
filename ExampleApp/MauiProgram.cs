using Bloomreach;
using Bloomreach.View;
using Microsoft.Maui.LifecycleEvents;

namespace ExampleApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            })
            .ConfigureMauiHandlers(handlers =>
            {
                handlers.AddHandler<InAppContentBlockPlaceholder, InAppContentBlockPlaceholderHandler>();
                handlers.AddHandler<InAppContentBlockCarousel, InAppContentBlockCarouselHandler>();
            })
            .ConfigureLifecycleEvents(events =>
            {
#if IOS
                // Custom URL scheme opened while the app is running (UIScene lifecycle).
                // Universal links and cold-start links are handled in Platforms/iOS/SceneDelegate.cs.
                events.AddiOS(ios => ios.SceneOpenUrl((scene, urlContexts) =>
                {
                    foreach (var context in urlContexts)
                    {
                        Services.DeepLinkRouter.HandleIncomingLink(new Uri(context.Url.AbsoluteString!));
                    }
                    return true;
                }));
#endif
            });
        // inputs are drawn by ExponeaInput's border, like the other example apps: drop the platform underline/border
        Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping("ExampleNoBorder", (handler, _) => RemoveBorder(handler.PlatformView));
        Microsoft.Maui.Handlers.EditorHandler.Mapper.AppendToMapping("ExampleNoBorder", (handler, _) => RemoveBorder(handler.PlatformView));
        return builder.Build();
    }

#if ANDROID
    private static void RemoveBorder(Android.Views.View view)
    {
        view.BackgroundTintList = Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
        // the surrounding border provides the padding; the native one clips text in compact inputs
        view.SetPadding(0, 0, 0, 0);
    }
#elif IOS
    private static void RemoveBorder(UIKit.UIView view)
    {
        if (view is UIKit.UITextField textField) textField.BorderStyle = UIKit.UITextBorderStyle.None;
    }
#else
    private static void RemoveBorder(object view) { }
#endif
}
