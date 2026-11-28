using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Gms.Common;
using Android.Gms.Extensions;
using Android.OS;
#if HUAWEI
using Huawei.Agconnect.Config;
using Huawei.Hms.Aaid;
using Huawei.Hms.Push;
#endif
using ExampleApp.Services;
using Firebase.Messaging;
using Task = System.Threading.Tasks.Task;

namespace ExampleApp;

// singleTask: links opened while the app runs arrive in OnNewIntent instead of starting a second activity
// fixed Name: UI tests launch this activity by name (the default is a generated hash)
[Activity(
    Name = "com.exponea.example.MainActivity",
    Theme = "@style/Maui.SplashTheme",
    MainLauncher = true,
    LaunchMode = LaunchMode.SingleTask,
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
// App links of the Bloomreach example apps. Verification (autoVerify) needs this app's package and signing key
// in https://mobile-sdk-example-apps.web.app/.well-known/assetlinks.json; without it Android asks which app to open.
[IntentFilter(
    new[] { Intent.ActionView },
    Categories = new[] { Intent.CategoryDefault, Intent.CategoryBrowsable },
    DataScheme = "https",
    DataHost = "mobile-sdk-example-apps.web.app",
    DataPathPrefix = "/exponea",
    AutoVerify = true)]
[IntentFilter(
    new[] { Intent.ActionView },
    Categories = new[] { Intent.CategoryDefault, Intent.CategoryBrowsable },
    DataScheme = "exponea")]
public class MainActivity : MauiAppCompatActivity
{
    protected override void AttachBaseContext(Context? context)
    {
        base.AttachBaseContext(context);
        if (IsGooglePlayAvailable())
        {
            Task.Run(async () =>
            {
                // the binding marks the Java API obsolete, but Firebase still documents it as the way to get the token
#pragma warning disable CS0618
                var token = await FirebaseMessaging.Instance.GetToken();
#pragma warning restore CS0618
                Bloomreach.BloomreachSDK.TrackPushToken(token.ToString()!);
            });
        }
#if HUAWEI
        else
        {
            // so we have to use HMS
            var config = AGConnectServicesConfig.FromContext(context);
            config.OverlayWith(new HmsLazyInputStream(context));
            HmsMessaging.GetInstance(this).AutoInitEnabled = true;
            Task.Run(() =>
            {
                var token = HmsInstanceId.GetInstance(this).GetToken("104661225", "HCM");
                Bloomreach.BloomreachSDK.TrackHmsPushToken(token);
            });
        }
#endif
    }

    private bool IsGooglePlayAvailable()
    {
        return GoogleApiAvailability.Instance.IsGooglePlayServicesAvailable(this) == ConnectionResult.Success;
    }

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        HandleLink(Intent);
    }

    protected override void OnNewIntent(Intent? intent)
    {
        base.OnNewIntent(intent);
        HandleLink(intent);
    }

    private static void HandleLink(Intent? intent)
    {
        if (intent?.Action == Intent.ActionView && intent.Data?.ToString() is { } url)
        {
            DeepLinkRouter.HandleIncomingLink(new Uri(url));
        }
    }
}
