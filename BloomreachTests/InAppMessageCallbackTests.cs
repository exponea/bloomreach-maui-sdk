using Bloomreach;
using Bloomreach.Utils;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace BloomreachTests;

/// <summary>
/// In-app message tracking and callbacks for plain (modal, alert, ...) and rich-style (HTML) messages,
/// following the React Native in-app message test suite.
/// </summary>
public class InAppMessageCallbackTests
{
    private const string Method = "SetInAppMessageActionCallback";
    private const string Html = "<html><body>Hi</body></html>";
    private readonly MethodInvokeCollector _methodCollector = new();

    [SetUp]
    public void Setup()
    {
        _methodCollector.RegisterDefaultMethodResult(new MethodMauiResult(true, "", ""));
        _methodCollector.RegisterSuccessMethodResult(Method, null);
        BloomreachSDK.Instance = new BloomreachSdkMock(_methodCollector);
        BloomreachSDK.SetSafeMode(true);
    }

    [TearDown]
    public void TearDown()
    {
        _methodCollector.Clear();
        BloomreachSDK.SetSafeMode(true);
    }

    private static InAppMessage Message(bool richStyle) => new(
        id: "msg",
        name: "Name",
        rawMessageType: richStyle ? "freeform" : "modal",
        rawFrequency: "always",
        variantId: 0,
        variantName: "A",
        eventType: "session_start",
        priority: 1,
        delayMs: 0,
        timeoutMs: 0,
        payloadHtml: richStyle ? Html : null,
        isHtml: richStyle,
        rawHasTrackingConsent: true,
        consentCategoryTracking: null
    );

    // the native side sends the message as a JSON string inside the event JSON
    private static string MessageJson(bool richStyle) => JsonConvert.ToString(ConverterUtils.SerializeInput(Message(richStyle)));

    private static JObject MessageOf(string? input) => JObject.Parse(JObject.Parse(input!)["message"]!.ToString());

    private sealed class RecordingCallback : InAppMessageCallback
    {
        public readonly List<string> Events = new();
        public readonly List<InAppMessage?> Messages = new();

        public RecordingCallback(bool overrideDefaultBehavior = true, bool trackActions = false) : base(overrideDefaultBehavior, trackActions) { }

        public override void InAppMessageShown(InAppMessage message)
        {
            Events.Add("show");
            Messages.Add(message);
        }

        public override void InAppMessageClickAction(InAppMessage message, InAppMessageButton button)
        {
            Events.Add($"click:{button.Text}:{button.Url}");
            Messages.Add(message);
        }

        public override void InAppMessageCloseAction(InAppMessage message, InAppMessageButton? button, bool interaction)
        {
            Events.Add($"close:{button?.Text}:{interaction}");
            Messages.Add(message);
        }

        public override void InAppMessageError(InAppMessage? message, string errorMessage)
        {
            Events.Add($"error:{errorMessage}");
            Messages.Add(message);
        }
    }

    private RecordingCallback Set()
    {
        var callback = new RecordingCallback();
        BloomreachSDK.SetInAppMessageCallback(callback);
        return callback;
    }

    private void Emit(string json) => _methodCollector.EmitAsyncResult(Method, json);

    [TestCase(false)]
    [TestCase(true)]
    public void TrackInAppMessageClick_WithoutButton_OmitsButtonFields(bool richStyle)
    {
        BloomreachSDK.TrackInAppMessageClick(Message(richStyle), null, null);
        var input = JObject.Parse(_methodCollector.FindMethodInput("TrackInAppMessageClick")!);
        Assert.That(input.ContainsKey("buttonText"), Is.False);
        Assert.That(input.ContainsKey("buttonLink"), Is.False);
        var message = MessageOf(input.ToString(Formatting.None));
        Assert.That(message["isHtml"]?.Value<bool>(), Is.EqualTo(richStyle));
        Assert.That(message.ContainsKey("payloadHtml"), Is.EqualTo(richStyle));
    }

    [TestCase(false)]
    [TestCase(true)]
    public void TrackInAppMessageClick_WithButton_SendsButton(bool richStyle)
    {
        BloomreachSDK.TrackInAppMessageClick(Message(richStyle), "OK", "https://x");
        var input = JObject.Parse(_methodCollector.FindMethodInput("TrackInAppMessageClick")!);
        Assert.That(input["buttonText"]?.ToString(), Is.EqualTo("OK"));
        Assert.That(input["buttonLink"]?.ToString(), Is.EqualTo("https://x"));
        Assert.That(MessageOf(input.ToString(Formatting.None))["id"]?.ToString(), Is.EqualTo("msg"));
    }

    [TestCase(false)]
    [TestCase(true)]
    public void TrackInAppMessageClickWithoutTrackingConsent_UsesConsentlessMethod(bool richStyle)
    {
        BloomreachSDK.TrackInAppMessageClickWithoutTrackingConsent(Message(richStyle), "OK", null);
        _methodCollector.VerifyMethodCalled("TrackInAppMessageClickWithoutTrackingConsent", calledExactly: 1);
        Assert.That(_methodCollector.GetInvokedMethodsCount("TrackInAppMessageClick"), Is.EqualTo(0));
        var input = JObject.Parse(_methodCollector.FindMethodInput("TrackInAppMessageClickWithoutTrackingConsent")!);
        Assert.That(input["buttonText"]?.ToString(), Is.EqualTo("OK"));
        Assert.That(input.ContainsKey("buttonLink"), Is.False);
        Assert.That(MessageOf(input.ToString(Formatting.None))["isHtml"]?.Value<bool>(), Is.EqualTo(richStyle));
    }

    [TestCase(false)]
    [TestCase(true)]
    public void TrackInAppMessageClose_WithoutButton_SendsInteractionOnly(bool richStyle)
    {
        BloomreachSDK.TrackInAppMessageClose(Message(richStyle), false);
        var input = JObject.Parse(_methodCollector.FindMethodInput("TrackInAppMessageClose")!);
        Assert.That(input["isUserInteraction"]?.Value<bool>(), Is.False);
        Assert.That(input.ContainsKey("buttonText"), Is.False);
        Assert.That(MessageOf(input.ToString(Formatting.None))["isHtml"]?.Value<bool>(), Is.EqualTo(richStyle));
    }

    [TestCase(false)]
    [TestCase(true)]
    public void TrackInAppMessageClose_WithButton_SendsButtonText(bool richStyle)
    {
        BloomreachSDK.TrackInAppMessageClose(Message(richStyle), true, "Close");
        var input = JObject.Parse(_methodCollector.FindMethodInput("TrackInAppMessageClose")!);
        Assert.That(input["isUserInteraction"]?.Value<bool>(), Is.True);
        Assert.That(input["buttonText"]?.ToString(), Is.EqualTo("Close"));
    }

    [Test]
    public void TrackInAppMessageClose_WithoutInteractionFlag_OmitsIt()
    {
        BloomreachSDK.TrackInAppMessageClose(Message(false));
        var input = JObject.Parse(_methodCollector.FindMethodInput("TrackInAppMessageClose")!);
        Assert.That(input.ContainsKey("isUserInteraction"), Is.False);
        Assert.That(input.ContainsKey("buttonText"), Is.False);
    }

    [TestCase(false)]
    [TestCase(true)]
    public void TrackInAppMessageCloseWithoutTrackingConsent_UsesConsentlessMethod(bool richStyle)
    {
        BloomreachSDK.TrackInAppMessageCloseWithoutTrackingConsent(Message(richStyle), true, "Close");
        _methodCollector.VerifyMethodCalled("TrackInAppMessageCloseWithoutTrackingConsent", calledExactly: 1);
        Assert.That(_methodCollector.GetInvokedMethodsCount("TrackInAppMessageClose"), Is.EqualTo(0));
        var input = JObject.Parse(_methodCollector.FindMethodInput("TrackInAppMessageCloseWithoutTrackingConsent")!);
        Assert.That(input["buttonText"]?.ToString(), Is.EqualTo("Close"));
        Assert.That(input["isUserInteraction"]?.Value<bool>(), Is.True);
    }

    [TestCase(true, true)]
    [TestCase(true, false)]
    [TestCase(false, true)]
    [TestCase(false, false)]
    public void SetInAppMessageCallback_SendsBehaviorFlags(bool overrideDefaultBehavior, bool trackActions)
    {
        BloomreachSDK.SetInAppMessageCallback(new RecordingCallback(overrideDefaultBehavior, trackActions));
        _methodCollector.VerifyMethodInput(
            Method,
            "{\"overrideDefaultBehavior\":" + (overrideDefaultBehavior ? "true" : "false") + ",\"trackActions\":" + (trackActions ? "true" : "false") + "}"
        );
    }

    [TestCase(false)]
    [TestCase(true)]
    public void Callback_Shown_DeliversMessage(bool richStyle)
    {
        var callback = Set();
        Emit("{\"type\":\"show\",\"message\":" + MessageJson(richStyle) + "}");
        Assert.That(callback.Events, Is.EqualTo(new[] { "show" }));
        var message = callback.Messages.Single()!;
        Assert.That(message.Id, Is.EqualTo("msg"));
        Assert.That(message.IsHtml, Is.EqualTo(richStyle));
        Assert.That(message.PayloadHtml, Is.EqualTo(richStyle ? Html : null));
        Assert.That(message.RawMessageType, Is.EqualTo(richStyle ? "freeform" : "modal"));
    }

    [TestCase(false)]
    [TestCase(true)]
    public void Callback_Clicked_DeliversButton(bool richStyle)
    {
        var callback = Set();
        Emit("{\"type\":\"action\",\"message\":" + MessageJson(richStyle) + ",\"buttonText\":\"OK\",\"buttonLink\":\"https://x\",\"isUserInteraction\":true}");
        Assert.That(callback.Events, Is.EqualTo(new[] { "click:OK:https://x" }));
        Assert.That(callback.Messages.Single()!.IsHtml, Is.EqualTo(richStyle));
    }

    [TestCase(false)]
    [TestCase(true)]
    public void Callback_ClickedWithoutButtonData_DeliversEmptyButton(bool richStyle)
    {
        var callback = Set();
        Emit("{\"type\":\"action\",\"message\":" + MessageJson(richStyle) + "}");
        Assert.That(callback.Events, Is.EqualTo(new[] { "click::" }));
    }

    [TestCase(false)]
    [TestCase(true)]
    public void Callback_ClosedWithoutButton_DeliversNullButton(bool richStyle)
    {
        var callback = Set();
        Emit("{\"type\":\"close\",\"message\":" + MessageJson(richStyle) + ",\"isUserInteraction\":false}");
        Assert.That(callback.Events, Is.EqualTo(new[] { "close::False" }));
        Assert.That(callback.Messages.Single()!.IsHtml, Is.EqualTo(richStyle));
    }

    [TestCase(false)]
    [TestCase(true)]
    public void Callback_ClosedWithButton_DeliversButtonAndInteraction(bool richStyle)
    {
        var callback = Set();
        Emit("{\"type\":\"close\",\"message\":" + MessageJson(richStyle) + ",\"buttonText\":\"Close\",\"isUserInteraction\":true}");
        Assert.That(callback.Events, Is.EqualTo(new[] { "close:Close:True" }));
    }

    [TestCase(false)]
    [TestCase(true)]
    public void Callback_ErrorWithMessage_DeliversMessage(bool richStyle)
    {
        var callback = Set();
        Emit("{\"type\":\"error\",\"message\":" + MessageJson(richStyle) + ",\"errorMessage\":\"render failed\"}");
        Assert.That(callback.Events, Is.EqualTo(new[] { "error:render failed" }));
        Assert.That(callback.Messages.Single()?.IsHtml, Is.EqualTo(richStyle));
    }

    [Test]
    public void Callback_CloseWithoutType_IsTreatedAsClose()
    {
        var callback = Set();
        Emit("{\"message\":" + MessageJson(false) + ",\"isUserInteraction\":true}");
        Assert.That(callback.Events, Is.EqualTo(new[] { "close::True" }));
    }

    [Test]
    public void Callback_UnknownType_SafeMode_IsIgnored()
    {
        var callback = Set();
        Assert.DoesNotThrow(() => Emit("{\"type\":\"weird\",\"message\":" + MessageJson(false) + "}"));
        Assert.That(callback.Events, Is.Empty);
    }

    [Test]
    public void Callback_ShowWithoutMessage_SafeMode_IsIgnored()
    {
        var callback = Set();
        Assert.DoesNotThrow(() => Emit("{\"type\":\"show\"}"));
        Assert.That(callback.Events, Is.Empty);
    }

    [Test]
    public void Callback_InvalidMessageJson_SafeMode_IsIgnoredAndNextDelivered()
    {
        var callback = Set();
        Assert.DoesNotThrow(() => Emit("{\"type\":\"show\",\"message\":\"{not json\"}"));
        Emit("{\"type\":\"show\",\"message\":" + MessageJson(false) + "}");
        Assert.That(callback.Events, Is.EqualTo(new[] { "show" }));
    }
}
