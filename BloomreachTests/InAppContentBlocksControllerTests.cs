using Bloomreach;

namespace BloomreachTests;

/// <summary>Runtime in-app content blocks controller: the requests it sends and the defaults it applies.</summary>
public class InAppContentBlocksControllerTests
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

    [Test]
    public void Invalidate_DefaultsToEagerMode()
    {
        BloomreachSDK.InAppContentBlocks.Invalidate(new[] { "a", "b" }, "content changed");
        _methodCollector.VerifyMethodInput("InAppContentBlocksInvalidate", "{\"ids\":[\"a\",\"b\"],\"reason\":\"content changed\",\"mode\":\"eager\"}");
    }

    [Test]
    public void Invalidate_SendsEveryIdOnce()
    {
        BloomreachSDK.InAppContentBlocks.Invalidate(new List<string> { "a" }, "r", InAppContentBlockInvalidateMode.Lazy);
        BloomreachSDK.InAppContentBlocks.Invalidate(new List<string> { "b" }, "r", InAppContentBlockInvalidateMode.Lazy);
        Assert.That(
            _methodCollector.FindMethodInputs("InAppContentBlocksInvalidate"),
            Is.EqualTo(new[] { "{\"ids\":[\"a\"],\"reason\":\"r\",\"mode\":\"lazy\"}", "{\"ids\":[\"b\"],\"reason\":\"r\",\"mode\":\"lazy\"}" })
        );
    }

    [Test]
    public void Prefetch_DeadlineIsSentAsWholeMilliseconds()
    {
        _methodCollector.RegisterSuccessMethodResult("InAppContentBlocksPrefetch", "{}");
        var task = BloomreachSDK.InAppContentBlocks.Prefetch(new[] { "a" }, TimeSpan.FromMilliseconds(1500.9));
        Assert.That(task.Wait(1000), Is.True);
        _methodCollector.VerifyMethodInput("InAppContentBlocksPrefetch", "{\"ids\":[\"a\"],\"deadlineMs\":1500}");
    }

    [Test]
    public void Prefetch_UnknownAvailabilityValue_SafeMode_ResolvesEmpty()
    {
        _methodCollector.RegisterSuccessMethodResult("InAppContentBlocksPrefetch", "{\"a\":\"teleporting\"}");
        var task = BloomreachSDK.InAppContentBlocks.Prefetch(new[] { "a" });
        Assert.That(task.Wait(1000), Is.True);
        Assert.That(task.Result, Is.Empty);
    }

    [Test]
    public void Availability_ResolvedReady_ParsesBothFields()
    {
        _methodCollector.RegisterSuccessMethodResult("InAppContentBlocksAvailability", "{\"status\":\"resolved\",\"availability\":\"ready\"}");
        var task = BloomreachSDK.InAppContentBlocks.Availability("a", TimeSpan.FromSeconds(2));
        Assert.That(task.Wait(1000), Is.True);
        _methodCollector.VerifyMethodInput("InAppContentBlocksAvailability", "{\"id\":\"a\",\"deadlineMs\":2000}");
        Assert.That(task.Result.Status, Is.EqualTo(InAppContentBlockAvailabilityStatus.Resolved));
        Assert.That(task.Result.Availability, Is.EqualTo(InAppContentBlockAvailability.Ready));
    }

    [Test]
    public void Controller_IsTheSameInstanceAcrossCalls()
    {
        var first = BloomreachSDK.InAppContentBlocks;
        var second = BloomreachSDK.InAppContentBlocks;
        Assert.That(second, Is.SameAs(first));
    }
}
