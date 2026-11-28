using Bloomreach;
using Newtonsoft.Json.Linq;

namespace BloomreachTests;

/// <summary>
/// Segmentation API: GetSegments results and the lifecycle of SegmentationDataCallback registrations
/// (one native registration per callback instance, updates delivered only to the matching registration).
/// </summary>
public class SegmentationTests
{
    private const string Method = "RegisterSegmentationDataCallback";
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

    private static SegmentationDataCallback Callback(string category, List<IList<Segment>> sink, bool includeFirstLoad = false) =>
        new(category, includeFirstLoad, segments => sink.Add(segments));

    private static string Segments(params string[] ids) =>
        "[" + string.Join(",", ids.Select(id => "{\"id\":\"" + id + "\",\"segmentation_id\":\"seg\"}")) + "]";

    [Test]
    public void GetSegments_KeepsEveryValueOfASegment()
    {
        _methodCollector.RegisterSuccessMethodResult("GetSegments", "[{\"id\":\"1\",\"segmentation_id\":\"seg_1\",\"custom\":\"value\"}]");
        var task = BloomreachSDK.GetSegments("discovery");
        Assert.That(task.Wait(1000), Is.True);
        var segment = task.Result.Single();
        Assert.That(segment.Id, Is.EqualTo("1"));
        Assert.That(segment.SegmentationId, Is.EqualTo("seg_1"));
        Assert.That(segment["custom"], Is.EqualTo("value"));
    }

    [Test]
    public void Segment_WithoutKnownKeys_HasNullIds()
    {
        var segment = new Segment(new Dictionary<string, string> { { "other", "x" } });
        Assert.That(segment.Id, Is.Null);
        Assert.That(segment.SegmentationId, Is.Null);
        Assert.That(segment, Has.Count.EqualTo(1));
    }

    [Test]
    public void GetSegments_MalformedNativeJson_SafeMode_ReturnsEmptyList()
    {
        _methodCollector.RegisterSuccessMethodResult("GetSegments", "not json");
        var task = BloomreachSDK.GetSegments("discovery");
        Assert.That(task.Wait(1000), Is.True);
        Assert.That(task.Result, Is.Empty);
    }

    [Test]
    public void GetSegments_MalformedNativeJson_UnsafeMode_FailsTask()
    {
        BloomreachSDK.SetSafeMode(false);
        _methodCollector.RegisterSuccessMethodResult("GetSegments", "not json");
        var task = BloomreachSDK.GetSegments("discovery");
        Assert.Throws<AggregateException>(() => task.Wait(1000));
    }

    [Test]
    public void Register_EachRegistrationSendsItsOwnIdAndFlags()
    {
        var content = Callback("content", new List<IList<Segment>>(), includeFirstLoad: true);
        var discovery = Callback("discovery", new List<IList<Segment>>());
        BloomreachSDK.RegisterSegmentationDataCallback(content);
        BloomreachSDK.RegisterSegmentationDataCallback(discovery);
        var inputs = _methodCollector.FindMethodInputs(Method).Select(input => JObject.Parse(input!)).ToList();
        Assert.That(inputs, Has.Count.EqualTo(2));
        Assert.That(inputs[0]["callbackId"]?.ToString(), Is.EqualTo(content.CallbackId));
        Assert.That(inputs[0]["exposingCategory"]?.ToString(), Is.EqualTo("content"));
        Assert.That(inputs[0]["includeFirstLoad"]?.Value<bool>(), Is.True);
        Assert.That(inputs[1]["callbackId"]?.ToString(), Is.EqualTo(discovery.CallbackId));
        Assert.That(inputs[1]["exposingCategory"]?.ToString(), Is.EqualTo("discovery"));
        Assert.That(inputs[1]["includeFirstLoad"]?.Value<bool>(), Is.False);
        Assert.That(content.CallbackId, Is.Not.EqualTo(discovery.CallbackId));
    }

    [Test]
    public void Register_TwoCallbacksOfOneCategory_AreNotifiedIndependently()
    {
        var first = new List<IList<Segment>>();
        var second = new List<IList<Segment>>();
        var a = Callback("content", first);
        var b = Callback("content", second);
        BloomreachSDK.RegisterSegmentationDataCallback(a);
        BloomreachSDK.RegisterSegmentationDataCallback(b);

        _methodCollector.EmitAsyncResult(Method, Segments("1"), input => input?.Contains(a.CallbackId) == true);
        Assert.That(first.Single().Select(segment => segment.Id), Is.EqualTo(new[] { "1" }));
        Assert.That(second, Is.Empty);

        _methodCollector.EmitAsyncResult(Method, Segments("2", "3"), input => input?.Contains(b.CallbackId) == true);
        Assert.That(first, Has.Count.EqualTo(1));
        Assert.That(second.Single().Select(segment => segment.Id), Is.EqualTo(new[] { "2", "3" }));
    }

    [Test]
    public void Register_SameInstanceAgain_ReusesItsCallbackId()
    {
        var callback = Callback("content", new List<IList<Segment>>());
        BloomreachSDK.RegisterSegmentationDataCallback(callback);
        BloomreachSDK.RegisterSegmentationDataCallback(callback);
        var ids = _methodCollector.FindMethodInputs(Method).Select(input => JObject.Parse(input!)["callbackId"]?.ToString()).ToList();
        Assert.That(ids, Is.EqualTo(new[] { callback.CallbackId, callback.CallbackId }));
    }

    [Test]
    public void Unregister_SendsOnlyThatRegistrationsId()
    {
        var a = Callback("content", new List<IList<Segment>>());
        var b = Callback("content", new List<IList<Segment>>());
        BloomreachSDK.RegisterSegmentationDataCallback(a);
        BloomreachSDK.RegisterSegmentationDataCallback(b);
        BloomreachSDK.UnregisterSegmentationDataCallback(a);
        Assert.That(_methodCollector.FindMethodInputs("UnregisterSegmentationDataCallback"), Is.EqualTo(new[] { a.CallbackId }));
    }

    [Test]
    public void Register_MalformedUpdate_IsDroppedAndNextUpdateDelivered()
    {
        var received = new List<IList<Segment>>();
        BloomreachSDK.RegisterSegmentationDataCallback(Callback("content", received));
        Assert.DoesNotThrow(() => _methodCollector.EmitAsyncResult(Method, "{not json"));
        _methodCollector.EmitAsyncResult(Method, Segments("1"));
        Assert.That(received, Has.Count.EqualTo(1));
    }

    [Test]
    public void Register_EmptyUpdate_DeliversEmptyList()
    {
        var received = new List<IList<Segment>>();
        BloomreachSDK.RegisterSegmentationDataCallback(Callback("content", received));
        _methodCollector.EmitAsyncResult(Method, "[]");
        Assert.That(received.Single(), Is.Empty);
    }

    [Test]
    public void Register_NativeFailure_SafeMode_DoesNotThrow()
    {
        _methodCollector.RegisterFailureMethodResult(Method, "SDK is not configured");
        Assert.DoesNotThrow(() => BloomreachSDK.RegisterSegmentationDataCallback(Callback("content", new List<IList<Segment>>())));
        _methodCollector.VerifyMethodCalled(Method, calledExactly: 1);
    }
}
