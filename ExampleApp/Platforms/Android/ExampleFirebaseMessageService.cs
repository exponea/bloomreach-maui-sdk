using Android.App;
using Bloomreach;
using Firebase.Messaging;

namespace ExampleApp;

[Service(Name = "ExampleApp.ExampleFirebaseMessageService", Exported = false)]
[IntentFilter(new[] { "com.google.firebase.MESSAGING_EVENT" })]
public class ExampleFirebaseMessageService : FirebaseMessagingService
{
    public override void OnMessageReceived(RemoteMessage message)
    {
        // push callbacks are registered once on app start, see ExampleSdk.RegisterGlobalCallbacks
        if (!Bloomreach.BloomreachSDK.HandleRemoteMessage(NotificationPayload.Parse(message.Data)))
        {
            Console.WriteLine("Remote Message received without Bloomreach content");
        }
    }

    // the binding marks it obsolete, but onNewToken is still the Firebase callback for token changes
#pragma warning disable CS0672
    public override void OnNewToken(string token)
#pragma warning restore CS0672
    {
        Bloomreach.BloomreachSDK.HandlePushToken(token);
    }
}
