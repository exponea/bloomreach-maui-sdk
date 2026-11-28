using Bloomreach;
using Newtonsoft.Json.Linq;

namespace BloomreachTests;

public class ParityFixesTests
{
    private readonly MethodInvokeCollector _methodCollector = new MethodInvokeCollector();

    [SetUp]
    public void Setup()
    {
        _methodCollector.RegisterDefaultMethodResult(new MethodMauiResult(true, "", ""));
        BloomreachSDK.Instance = new BloomreachSdkMock(_methodCollector);
        BloomreachSDK.SetSafeMode(true);
    }

    [TearDown]
    public void TearDown()
    {
        _methodCollector.Clear();
        BloomreachSDK.SetSafeMode(true);
    }

    [Test]
    public void Configure_WithoutIdentity_SendsPlainConfiguration()
    {
        BloomreachSDK.Configure(new Configuration("token", "auth", "https://url.com"));
        var input = JObject.Parse(_methodCollector.FindMethodInput("Configure")!);
        Assert.That(input["projectToken"]?.ToString(), Is.EqualTo("token"));
        Assert.That(input.ContainsKey("customerIdentity"), Is.False);
    }

    [Test]
    public void Configure_WithIdentity_AddsCustomerIdentity()
    {
        var identity = new Customer("john").WithSdkAuthToken("jwt");
        BloomreachSDK.Configure(Configuration.ForStream("stream-1"), identity);
        var input = JObject.Parse(_methodCollector.FindMethodInput("Configure")!);
        Assert.That(input["streamId"]?.ToString(), Is.EqualTo("stream-1"));
        Assert.That(input["customerIdentity"]?["customerIds"]?["registered"]?.ToString(), Is.EqualTo("john"));
        Assert.That(input["customerIdentity"]?["sdkAuthToken"]?.ToString(), Is.EqualTo("jwt"));
    }

    [Test]
    public void AnonymizeToStream_SendsStream()
    {
        BloomreachSDK.AnonymizeToStream("stream-1", "https://stream.example.com");
        var input = JObject.Parse(_methodCollector.FindMethodInput("Anonymize")!);
        Assert.That(input["stream"]?["streamId"]?.ToString(), Is.EqualTo("stream-1"));
        Assert.That(input["stream"]?["baseUrl"]?.ToString(), Is.EqualTo("https://stream.example.com"));
        Assert.That(input.ContainsKey("project"), Is.False);
    }

    [Test]
    public void AnonymizeToStream_WithoutBaseUrl_OmitsIt()
    {
        BloomreachSDK.AnonymizeToStream("stream-1");
        var input = JObject.Parse(_methodCollector.FindMethodInput("Anonymize")!);
        Assert.That(((JObject)input["stream"]!).ContainsKey("baseUrl"), Is.False);
    }

    [Test]
    public void OpenedPushCallback_ParsesUnifiedPayload()
    {
        var received = new TaskCompletionSource<NotificationAction>();
        _methodCollector.RegisterSuccessMethodResult(
            "SetOpenedPushCallback",
            "{\"actionType\":\"deeplink\",\"url\":\"app://detail\",\"attributes\":{\"campaign\":\"demo\"}}"
        );
        BloomreachSDK.SetOpenedPushCallback(action => received.TrySetResult(action));
        Assert.That(received.Task.Wait(1000), Is.True);
        var action = received.Task.Result;
        Assert.That(action.ActionType, Is.EqualTo("deeplink"));
        Assert.That(action.Url, Is.EqualTo("app://detail"));
        Assert.That(action.ActionName, Is.Null);
        Assert.That(action.Attributes["campaign"]?.ToString(), Is.EqualTo("demo"));
    }

    [Test]
    public void ReceivedPushCallback_AcceptsNonStringValues()
    {
        var received = new TaskCompletionSource<NotificationPayload>();
        _methodCollector.RegisterSuccessMethodResult(
            "SetReceivedPushCallback",
            "{\"title\":\"Hi\",\"silent\":true,\"nested\":{\"key\":\"value\"}}"
        );
        BloomreachSDK.SetReceivedPushCallback(payload => received.TrySetResult(payload));
        Assert.That(received.Task.Wait(1000), Is.True);
        var payload = received.Task.Result;
        Assert.That(payload.RawData["title"], Is.EqualTo("Hi"));
        Assert.That(payload.RawData["silent"], Is.EqualTo(true));
        Assert.That(payload.RawData.ContainsKey("nested"), Is.True);
    }

    [Test]
    public void RemovePushCallbacks_InvokeNative()
    {
        BloomreachSDK.RemoveOpenedPushCallback();
        BloomreachSDK.RemoveReceivedPushCallback();
        _methodCollector.VerifyMethodCalled("RemoveOpenedPushCallback", calledExactly: 1);
        _methodCollector.VerifyMethodCalled("RemoveReceivedPushCallback", calledExactly: 1);
    }

    [Test]
    public void RuntimeSetters_SendValues()
    {
        BloomreachSDK.SetAutoPushNotification(false);
        BloomreachSDK.SetCampaignTTL(TimeSpan.FromMinutes(2));
        _methodCollector.VerifyMethodInput("SetAutoPushNotification", "false");
        _methodCollector.VerifyMethodInput("SetCampaignTTL", "120.0");
    }

    [Test]
    public void AsyncNativeFailure_UnsafeMode_FailsTask()
    {
        BloomreachSDK.SetSafeMode(false);
        _methodCollector.RegisterFailureMethodResult("GetSegments", "Property 'exposingCategory' is required.");
        var task = BloomreachSDK.GetSegments("");
        Assert.Throws<AggregateException>(() => task.Wait(1000));
    }

    [Test]
    public void AsyncNativeFailure_SafeMode_ReturnsDefault()
    {
        _methodCollector.RegisterFailureMethodResult("GetSegments", "Property 'exposingCategory' is required.");
        var task = BloomreachSDK.GetSegments("");
        Assert.That(task.Wait(1000), Is.True);
        Assert.That(task.Result, Is.Empty);
    }

    private class RecordingInAppCallback : InAppMessageCallback
    {
        public readonly List<string> Events = new();
        public RecordingInAppCallback() : base(overrideDefaultBehavior: true, trackActions: false) { }
        public override void InAppMessageShown(InAppMessage message) => Events.Add($"show:{message.Id}");
        public override void InAppMessageClickAction(InAppMessage message, InAppMessageButton button) => Events.Add($"action:{message.Id}:{button.Text}:{button.Url}");
        public override void InAppMessageCloseAction(InAppMessage message, InAppMessageButton? button, bool interaction) => Events.Add($"close:{message.Id}:{button?.Text}:{interaction}");
        public override void InAppMessageError(InAppMessage? message, string errorMessage) => Events.Add($"error:{message?.Id}:{errorMessage}");
    }

    private const string InAppMessageJson =
        "{\\\"id\\\":\\\"msg\\\",\\\"name\\\":\\\"Name\\\",\\\"rawMessageType\\\":\\\"modal\\\",\\\"variantId\\\":0,\\\"variantName\\\":\\\"A\\\",\\\"rawHasTrackingConsent\\\":true}";

    [Test]
    public void InAppMessageCallback_DispatchesAllEventTypes()
    {
        var callback = new RecordingInAppCallback();
        _methodCollector.RegisterSuccessMethodResult("SetInAppMessageActionCallback", null);
        BloomreachSDK.SetInAppMessageCallback(callback);
        Assert.That(
            _methodCollector.FindMethodInput("SetInAppMessageActionCallback"),
            Is.EqualTo("{\"overrideDefaultBehavior\":true,\"trackActions\":false}")
        );
        _methodCollector.EmitAsyncResult("SetInAppMessageActionCallback", "{\"type\":\"show\",\"message\":\"" + InAppMessageJson + "\"}");
        _methodCollector.EmitAsyncResult("SetInAppMessageActionCallback", "{\"type\":\"action\",\"message\":\"" + InAppMessageJson + "\",\"buttonText\":\"OK\",\"buttonLink\":\"https://x\",\"isUserInteraction\":true}");
        _methodCollector.EmitAsyncResult("SetInAppMessageActionCallback", "{\"type\":\"close\",\"message\":\"" + InAppMessageJson + "\",\"isUserInteraction\":false}");
        _methodCollector.EmitAsyncResult("SetInAppMessageActionCallback", "{\"type\":\"error\",\"errorMessage\":\"boom\"}");
        Assert.That(callback.Events, Is.EqualTo(new[] { "show:msg", "action:msg:OK:https://x", "close:msg::False", "error::boom" }));
    }

    [Test]
    public void LegacyInAppMessageActionCallback_ReceivesOnlyClickAndClose()
    {
        var received = new List<string>();
        _methodCollector.RegisterSuccessMethodResult("SetInAppMessageActionCallback", null);
#pragma warning disable CS0618
        BloomreachSDK.SetInAppMessageActionCallback(false, true, (message, text, link, interaction) =>
            received.Add($"{message.Id}:{text}:{link}:{interaction}"));
#pragma warning restore CS0618
        _methodCollector.EmitAsyncResult("SetInAppMessageActionCallback", "{\"type\":\"show\",\"message\":\"" + InAppMessageJson + "\"}");
        _methodCollector.EmitAsyncResult("SetInAppMessageActionCallback", "{\"type\":\"action\",\"message\":\"" + InAppMessageJson + "\",\"buttonText\":\"OK\",\"buttonLink\":\"https://x\",\"isUserInteraction\":true}");
        _methodCollector.EmitAsyncResult("SetInAppMessageActionCallback", "{\"type\":\"error\",\"errorMessage\":\"boom\"}");
        Assert.That(received, Is.EqualTo(new[] { "msg:OK:https://x:True" }));
    }

    [Test]
    public void RemoveInAppMessageCallback_InvokesNative()
    {
        BloomreachSDK.RemoveInAppMessageCallback();
        _methodCollector.VerifyMethodCalled("RemoveInAppMessageCallback", calledExactly: 1);
    }

    [Test]
    public void TrackInAppMessageClose_SendsButtonText()
    {
        var message = new InAppMessage("id", "name", "modal", "always", 0, "A", "session_start", 0, 0, 0, null, false, true, null);
        BloomreachSDK.TrackInAppMessageClose(message, true, "Dismiss");
        var input = JObject.Parse(_methodCollector.FindMethodInput("TrackInAppMessageClose")!);
        Assert.That(input["buttonText"]?.ToString(), Is.EqualTo("Dismiss"));
        Assert.That(input["isUserInteraction"]?.Value<bool>(), Is.True);
    }

    private class FilteringCarouselCallback : ContentBlockCarouselCallback
    {
        public override IList<InAppContentBlock> FilterContentBlocks(IList<InAppContentBlock> source) =>
            source.Where(block => block.Id != "hidden").ToList();
    }

    [Test]
    public void CarouselCallback_DetectsCustomFilterAndSort()
    {
        Assert.That(new ContentBlockCarouselCallback().HasCustomFilter, Is.False);
        Assert.That(new ContentBlockCarouselCallback().HasCustomSort, Is.False);
        Assert.That(new FilteringCarouselCallback().HasCustomFilter, Is.True);
        Assert.That(new FilteringCarouselCallback().HasCustomSort, Is.False);
    }

    [Test]
    public void CarouselSelectorResponse_SendsIdsInOrder()
    {
        BloomreachSDK.RespondToContentBlockCarouselSelector("req-1", new[] { "b", "a" });
        _methodCollector.VerifyMethodInput("ContentBlockCarouselSelectorResponse", "{\"requestId\":\"req-1\",\"ids\":[\"b\",\"a\"]}");
    }

    [Test]
    public void CarouselRequest_SendsCustomHookFlags()
    {
        _methodCollector.RegisterSuccessUiMethodResult("GetInAppContentBlocksCarousel", null);
        BloomreachSDK.GetInAppContentBlocksCarousel("carousel1", 0, 0, false, true, _ => { }, customFilter: true, customSort: false);
        var input = JObject.Parse(_methodCollector.FindMethodInput("GetInAppContentBlocksCarousel")!);
        Assert.That(input["customFilter"]?.Value<bool>(), Is.True);
        Assert.That(input["customSort"]?.Value<bool>(), Is.False);
    }

    [Test]
    public void InAppMessage_FromNativeJson_ReadsNumbersAndMsKeys()
    {
        const string json = "{\"id\":\"m1\",\"name\":\"n\",\"variantId\":3,\"variantName\":\"v\",\"priority\":2,\"delayMS\":1500,\"timeoutMS\":4000.0}";
        var data = Bloomreach.Utils.ConverterUtils.DeserializeOutput<IDictionary<string, object>>(json)!;
        var message = new InAppMessage(data);
        Assert.That(message.VariantId, Is.EqualTo(3));
        Assert.That(message.Priority, Is.EqualTo(2));
        Assert.That(message.DelayMS, Is.EqualTo(1500));
        Assert.That(message.TimeoutMS, Is.EqualTo(4000));
    }
}
