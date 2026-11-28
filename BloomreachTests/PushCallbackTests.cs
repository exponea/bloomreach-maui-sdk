using Bloomreach;

namespace BloomreachTests;

/// <summary>
/// Opened and received push callbacks: their native registration and the handling of the payloads it delivers.
/// </summary>
public class PushCallbackTests
{
    private const string Opened = "SetOpenedPushCallback";
    private const string Received = "SetReceivedPushCallback";
    private readonly MethodInvokeCollector _methodCollector = new();

    [SetUp]
    public void Setup()
    {
        _methodCollector.RegisterDefaultMethodResult(new MethodMauiResult(true, "", ""));
        _methodCollector.RegisterSuccessMethodResult(Opened, null);
        _methodCollector.RegisterSuccessMethodResult(Received, null);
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
    public void SetOpenedPushCallback_RegistersNativeWithoutInput()
    {
        BloomreachSDK.SetOpenedPushCallback(_ => { });
        _methodCollector.VerifyMethodCalled(Opened, calledExactly: 1);
        _methodCollector.VerifyMethodInput(Opened, null);
    }

    [Test]
    public void SetOpenedPushCallback_EachCallRegistersNativeAgain()
    {
        BloomreachSDK.SetOpenedPushCallback(_ => { });
        BloomreachSDK.SetOpenedPushCallback(_ => { });
        _methodCollector.VerifyMethodCalled(Opened, calledExactly: 2);
    }

    [Test]
    public void SetOpenedPushCallback_DeliversActionNameWithoutUrl()
    {
        var actions = new List<NotificationAction>();
        BloomreachSDK.SetOpenedPushCallback(actions.Add);
        _methodCollector.EmitAsyncResult(Opened, "{\"actionType\":\"app\",\"actionName\":\"open\",\"attributes\":{\"campaign\":\"demo\"}}");
        var action = actions.Single();
        Assert.That(action.ActionType, Is.EqualTo("app"));
        Assert.That(action.ActionName, Is.EqualTo("open"));
        Assert.That(action.Url, Is.Null);
        Assert.That(action.Attributes["campaign"]?.ToString(), Is.EqualTo("demo"));
    }

    [Test]
    public void SetOpenedPushCallback_MalformedPayload_SafeMode_IsDroppedAndNextDelivered()
    {
        var actions = new List<NotificationAction>();
        BloomreachSDK.SetOpenedPushCallback(actions.Add);
        Assert.DoesNotThrow(() => _methodCollector.EmitAsyncResult(Opened, "{\"actionType\":"));
        _methodCollector.EmitAsyncResult(Opened, "{\"actionType\":\"web\",\"url\":\"https://x\"}");
        Assert.That(actions.Single().Url, Is.EqualTo("https://x"));
    }

    [Test]
    public void SetOpenedPushCallback_EmptyPayload_IsNotDelivered()
    {
        var actions = new List<NotificationAction>();
        BloomreachSDK.SetOpenedPushCallback(actions.Add);
        Assert.DoesNotThrow(() => _methodCollector.EmitAsyncResult(Opened, null));
        Assert.That(actions, Is.Empty);
    }

    [Test]
    public void SetReceivedPushCallback_RegistersNativeWithoutInput()
    {
        BloomreachSDK.SetReceivedPushCallback(_ => { });
        _methodCollector.VerifyMethodCalled(Received, calledExactly: 1);
        _methodCollector.VerifyMethodInput(Received, null);
    }

    [Test]
    public void SetReceivedPushCallback_DeliversStringAndNumberValues()
    {
        var payloads = new List<NotificationPayload>();
        BloomreachSDK.SetReceivedPushCallback(payloads.Add);
        _methodCollector.EmitAsyncResult(Received, "{\"title\":\"Hi\",\"badge\":3}");
        var payload = payloads.Single();
        Assert.That(payload.RawData["title"], Is.EqualTo("Hi"));
        Assert.That(Convert.ToInt64(payload.RawData["badge"], System.Globalization.CultureInfo.InvariantCulture), Is.EqualTo(3));
    }

    [Test]
    public void SetReceivedPushCallback_MalformedPayload_SafeMode_IsDroppedAndNextDelivered()
    {
        var payloads = new List<NotificationPayload>();
        BloomreachSDK.SetReceivedPushCallback(payloads.Add);
        Assert.DoesNotThrow(() => _methodCollector.EmitAsyncResult(Received, "[not an object"));
        _methodCollector.EmitAsyncResult(Received, "{\"title\":\"second\"}");
        Assert.That(payloads.Single().RawData["title"], Is.EqualTo("second"));
    }

    [Test]
    public void SetReceivedPushCallback_EmptyPayload_IsNotDelivered()
    {
        var payloads = new List<NotificationPayload>();
        BloomreachSDK.SetReceivedPushCallback(payloads.Add);
        Assert.DoesNotThrow(() => _methodCollector.EmitAsyncResult(Received, null));
        Assert.That(payloads, Is.Empty);
    }
}
