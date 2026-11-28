using Bloomreach;

namespace BloomreachTests;

/// <summary>
/// Fetch APIs when the native side fails or answers with data the SDK cannot parse: safe mode resolves the
/// documented default, unsafe mode fails the task (the React Native "propagates native errors" and
/// "rejects malformed native JSON" cases).
/// </summary>
public class FetchErrorHandlingTests
{
    private readonly MethodInvokeCollector _methodCollector = new();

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

    private static readonly CustomerRecommendationOptions Options = new("recommendation-1");

    private static Task Fetch(string method) => method switch
    {
        "FetchConsents" => BloomreachSDK.FetchConsents(),
        "FetchRecommendation" => BloomreachSDK.FetchRecommendation(Options),
        "FetchAppInbox" => BloomreachSDK.FetchAppInbox(),
        "FetchAppInboxItem" => BloomreachSDK.FetchAppInboxItem("message-1"),
        "GetSegments" => BloomreachSDK.GetSegments("discovery"),
        "InAppContentBlocksPrefetch" => BloomreachSDK.InAppContentBlocks.Prefetch(new[] { "a" }),
        "InAppContentBlocksAvailability" => BloomreachSDK.InAppContentBlocks.Availability("a", TimeSpan.FromSeconds(1)),
        _ => throw new ArgumentOutOfRangeException(nameof(method), method, null),
    };

    private static void AssertDefault(string method, Task task)
    {
        switch (task)
        {
            case Task<List<Consent>> consents: Assert.That(consents.Result, Is.Empty); break;
            case Task<List<CustomerRecommendation>> recommendations: Assert.That(recommendations.Result, Is.Empty); break;
            case Task<List<AppInboxMessage>> inbox: Assert.That(inbox.Result, Is.Empty); break;
            case Task<AppInboxMessage?> item: Assert.That(item.Result, Is.Null); break;
            case Task<List<Segment>> segments: Assert.That(segments.Result, Is.Empty); break;
            case Task<Dictionary<string, InAppContentBlockAvailability>> prefetch: Assert.That(prefetch.Result, Is.Empty); break;
            case Task<InAppContentBlockAvailabilityDecision> availability:
                Assert.That(availability.Result.Status, Is.EqualTo(InAppContentBlockAvailabilityStatus.TimedOut));
                Assert.That(availability.Result.Availability, Is.Null);
                break;
            default: Assert.Fail($"unexpected task type for {method}: {task.GetType()}"); break;
        }
    }

    private static readonly string[] Methods =
    {
        "FetchConsents", "FetchRecommendation", "FetchAppInbox", "FetchAppInboxItem", "GetSegments",
        "InAppContentBlocksPrefetch", "InAppContentBlocksAvailability",
    };

    [TestCaseSource(nameof(Methods))]
    public void MalformedNativeJson_SafeMode_ResolvesDefault(string method)
    {
        _methodCollector.RegisterSuccessMethodResult(method, "{not json");
        var task = Fetch(method);
        Assert.That(task.Wait(1000), Is.True);
        Assert.That(task.Status, Is.EqualTo(TaskStatus.RanToCompletion));
        AssertDefault(method, task);
    }

    [TestCaseSource(nameof(Methods))]
    public void MalformedNativeJson_UnsafeMode_FailsTask(string method)
    {
        BloomreachSDK.SetSafeMode(false);
        _methodCollector.RegisterSuccessMethodResult(method, "{not json");
        var task = Fetch(method);
        var error = Assert.Throws<AggregateException>(() => task.Wait(1000));
        Assert.That(error!.InnerException, Is.InstanceOf<Newtonsoft.Json.JsonException>());
    }

    [TestCaseSource(nameof(Methods))]
    public void NativeFailure_SafeMode_ResolvesDefault(string method)
    {
        _methodCollector.RegisterFailureMethodResult(method, "SDK is not configured");
        var task = Fetch(method);
        Assert.That(task.Wait(1000), Is.True);
        Assert.That(task.Status, Is.EqualTo(TaskStatus.RanToCompletion));
        AssertDefault(method, task);
    }

    [TestCaseSource(nameof(Methods))]
    public void NativeFailure_UnsafeMode_FailsTaskWithNativeError(string method)
    {
        BloomreachSDK.SetSafeMode(false);
        _methodCollector.RegisterFailureMethodResult(method, "SDK is not configured");
        var task = Fetch(method);
        var error = Assert.Throws<AggregateException>(() => task.Wait(1000));
        Assert.That(error!.InnerException, Is.InstanceOf<BloomreachException>());
        Assert.That(error.InnerException!.Message, Does.Contain("SDK is not configured"));
    }

    [TestCaseSource(nameof(Methods))]
    public void EmptyNativeResult_SafeMode_ResolvesDefault(string method)
    {
        _methodCollector.RegisterSuccessMethodResult(method, null);
        var task = Fetch(method);
        Assert.That(task.Wait(1000), Is.True);
        AssertDefault(method, task);
    }
}
