using Bloomreach;

namespace BloomreachTests;

/// <summary>
/// Logger callbacks: the wire format of native log entries and the fan-out to several registered callbacks
/// (one native hook, installed with the first callback and removed with the last).
/// </summary>
public class LoggerCallbackTests
{
    private const string Method = "RegisterLoggerCallback";
    private readonly MethodInvokeCollector _methodCollector = new();
    private readonly List<Action<LogEntry>> _registered = new();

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
        // the callback list is static: leave nothing behind for the next test
        foreach (var callback in _registered)
        {
            BloomreachSDK.UnregisterLoggerCallback(callback);
        }
        _registered.Clear();
        _methodCollector.Clear();
    }

    private Action<LogEntry> Register(List<LogEntry> sink)
    {
        Action<LogEntry> callback = entry => sink.Add(entry);
        _registered.Add(callback);
        BloomreachSDK.RegisterLoggerCallback(callback);
        return callback;
    }

    [TestCase("off", LogLevel.Off)]
    [TestCase("error", LogLevel.Error)]
    [TestCase("warning", LogLevel.Warn)]
    [TestCase("info", LogLevel.Info)]
    [TestCase("debug", LogLevel.Debug)]
    [TestCase("verbose", LogLevel.Verbose)]
    public void Register_MapsNativeLevel(string wire, LogLevel expected)
    {
        var entries = new List<LogEntry>();
        Register(entries);
        _methodCollector.EmitAsyncResult(Method, "{\"level\":\"" + wire + "\",\"message\":\"m\"}");
        Assert.That(entries.Single().Level, Is.EqualTo(expected));
    }

    [Test]
    public void Register_EntryWithoutThrowable_HasNullThrowable()
    {
        var entries = new List<LogEntry>();
        Register(entries);
        _methodCollector.EmitAsyncResult(Method, "{\"level\":\"info\",\"message\":\"started\"}");
        var entry = entries.Single();
        Assert.That(entry.Message, Is.EqualTo("started"));
        Assert.That(entry.Throwable, Is.Null);
    }

    [Test]
    public void Register_SameCallbackTwice_RegistersOnceAndDeliversOnce()
    {
        var entries = new List<LogEntry>();
        var callback = Register(entries);
        BloomreachSDK.RegisterLoggerCallback(callback);
        Assert.That(_methodCollector.GetInvokedMethodsCount(Method), Is.EqualTo(1));
        _methodCollector.EmitAsyncResult(Method, "{\"level\":\"info\",\"message\":\"once\"}");
        Assert.That(entries, Has.Count.EqualTo(1));
    }

    [Test]
    public void Unregister_RemovesOnlyThatCallback_NativeHookStaysUntilTheLast()
    {
        var first = new List<LogEntry>();
        var second = new List<LogEntry>();
        var a = Register(first);
        Register(second);
        BloomreachSDK.UnregisterLoggerCallback(a);
        _methodCollector.EmitAsyncResult(Method, "{\"level\":\"info\",\"message\":\"after\"}");
        Assert.That(first, Is.Empty);
        Assert.That(second, Has.Count.EqualTo(1));
        Assert.That(_methodCollector.GetInvokedMethodsCount("UnregisterLoggerCallback"), Is.EqualTo(0));
    }

    [Test]
    public void Unregister_UnknownCallback_IsIgnored()
    {
        BloomreachSDK.UnregisterLoggerCallback(_ => { });
        Assert.That(_methodCollector.GetInvokedMethodsCount("UnregisterLoggerCallback"), Is.EqualTo(0));
    }

    [Test]
    public void Register_MalformedEntry_IsDroppedAndNextDelivered()
    {
        var entries = new List<LogEntry>();
        Register(entries);
        Assert.DoesNotThrow(() => _methodCollector.EmitAsyncResult(Method, "{\"level\":"));
        _methodCollector.EmitAsyncResult(Method, "{\"level\":\"warning\",\"message\":\"ok\"}");
        Assert.That(entries.Single().Level, Is.EqualTo(LogLevel.Warn));
    }

    [Test]
    public void Register_UnknownLevel_IsDropped()
    {
        var entries = new List<LogEntry>();
        Register(entries);
        Assert.DoesNotThrow(() => _methodCollector.EmitAsyncResult(Method, "{\"level\":\"trace\",\"message\":\"x\"}"));
        Assert.That(entries, Is.Empty);
    }

    [Test]
    public void Register_ThrowingCallback_DoesNotStopTheOthers()
    {
        var entries = new List<LogEntry>();
        Action<LogEntry> throwing = _ => throw new InvalidOperationException("host bug");
        _registered.Add(throwing);
        BloomreachSDK.RegisterLoggerCallback(throwing);
        Register(entries);
        Assert.DoesNotThrow(() => _methodCollector.EmitAsyncResult(Method, "{\"level\":\"error\",\"message\":\"boom\"}"));
        Assert.That(entries, Has.Count.EqualTo(1));
    }
}
