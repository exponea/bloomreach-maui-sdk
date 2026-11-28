using Bloomreach;

namespace BloomreachTests;

/// <summary>SDK auth error callback of event stream integrations: native registration and payload parsing.</summary>
public class SdkAuthErrorTests
{
    private const string Method = "SetSdkAuthErrorCallback";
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

    private List<SdkAuthError> Set()
    {
        var errors = new List<SdkAuthError>();
        BloomreachSDK.SetSdkAuthErrorCallback(errors.Add);
        return errors;
    }

    [Test]
    public void SetSdkAuthErrorCallback_RegistersNativeWithoutInput()
    {
        Set();
        _methodCollector.VerifyMethodCalled(Method, calledExactly: 1);
        _methodCollector.VerifyMethodInput(Method, null);
    }

    [TestCase("TOKEN_ABOUT_TO_EXPIRE", SdkAuthErrorCode.TokenAboutToExpire)]
    [TestCase("TOKEN_EXPIRED", SdkAuthErrorCode.TokenExpired)]
    [TestCase("TOKEN_REJECTED", SdkAuthErrorCode.TokenRejected)]
    [TestCase("TOKEN_NOT_PROVIDED", SdkAuthErrorCode.TokenNotProvided)]
    [TestCase("TOKEN_INSUFFICIENT", SdkAuthErrorCode.TokenInsufficient)]
    public void SetSdkAuthErrorCallback_MapsErrorCode(string wire, SdkAuthErrorCode expected)
    {
        var errors = Set();
        _methodCollector.EmitAsyncResult(Method, "{\"errorCode\":\"" + wire + "\",\"customerIds\":{\"registered\":\"john\"}}");
        var error = errors.Single();
        Assert.That(error.ErrorCode, Is.EqualTo(expected));
        Assert.That(error.CustomerIds["registered"], Is.EqualTo("john"));
    }

    [Test]
    public void SetSdkAuthErrorCallback_WithoutCustomerIds_DeliversEmptyDictionary()
    {
        var errors = Set();
        _methodCollector.EmitAsyncResult(Method, "{\"errorCode\":\"TOKEN_NOT_PROVIDED\"}");
        Assert.That(errors.Single().CustomerIds, Is.Empty);
    }

    [Test]
    public void SetSdkAuthErrorCallback_NullCustomerIds_DeliversEmptyDictionary()
    {
        var errors = Set();
        _methodCollector.EmitAsyncResult(Method, "{\"errorCode\":\"TOKEN_NOT_PROVIDED\",\"customerIds\":null}");
        Assert.That(errors.Single().CustomerIds, Is.Not.Null);
        Assert.That(errors.Single().CustomerIds, Is.Empty);
    }

    [Test]
    public void SetSdkAuthErrorCallback_MalformedPayload_IsDroppedAndNextDelivered()
    {
        var errors = Set();
        Assert.DoesNotThrow(() => _methodCollector.EmitAsyncResult(Method, "{\"errorCode\":"));
        _methodCollector.EmitAsyncResult(Method, "{\"errorCode\":\"TOKEN_REJECTED\"}");
        Assert.That(errors.Single().ErrorCode, Is.EqualTo(SdkAuthErrorCode.TokenRejected));
    }

    [Test]
    public void SetSdkAuthErrorCallback_UnknownErrorCode_IsDropped()
    {
        var errors = Set();
        Assert.DoesNotThrow(() => _methodCollector.EmitAsyncResult(Method, "{\"errorCode\":\"TOKEN_FROM_THE_FUTURE\"}"));
        Assert.That(errors, Is.Empty);
    }

    [Test]
    public void RemoveSdkAuthErrorCallback_InvokesNativeWithoutInput()
    {
        BloomreachSDK.RemoveSdkAuthErrorCallback();
        _methodCollector.VerifyMethodCalled("RemoveSdkAuthErrorCallback", calledExactly: 1);
        _methodCollector.VerifyMethodInput("RemoveSdkAuthErrorCallback", null);
    }
}
