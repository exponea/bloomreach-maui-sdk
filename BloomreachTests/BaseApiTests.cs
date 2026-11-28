using System.Collections.Concurrent;
using Bloomreach;
using BloomreachTests.Utils;

namespace BloomreachTests;

public class BaseApiTests
{

    private readonly MethodInvokeCollector _methodCollector = new MethodInvokeCollector();

    [SetUp]
    public void Setup()
    {
        _methodCollector.RegisterDefaultMethodResult(new MethodMauiResult(
            success: true,
            data: "",
            error: ""
        ));
        BloomreachSDK.Instance = new BloomreachSdkMock(_methodCollector);
    }
    [TearDown]
    public void TearDown()
    {
        _methodCollector.Clear();
    }

    [Test]
    public void LoadJsonFile()
    {
        Assert.That(
            TestUtils.ReadFile("Anonymize_NoParams_Input"),
            Is.EqualTo("{}")
        );
    }

    [Test]
    public void Anonymize_NoParams()
    {
        BloomreachSDK.Anonymize();
        _methodCollector.VerifyMethodCalled("Anonymize");
        _methodCollector.VerifyMethodInput("Anonymize", TestUtils.ReadFile("Anonymize_NoParams_Input"));
    }

    [Test]
    public void Anonymize_WithProject()
    {
        BloomreachSDK.Anonymize(new Project(
            "projToken",
            "authToken",
            "https://url.com"
        ));
        _methodCollector.VerifyMethodCalled("Anonymize");
        _methodCollector.VerifyMethodInput("Anonymize", TestUtils.ReadFile("Anonymize_WithProject_Input"));
    }

    [Test]
    public void Anonymize_WithMappings()
    {
        BloomreachSDK.Anonymize(null, new Dictionary<EventType, IList<Project>>()
        {
            { EventType.Banner, new[]
            {
                new Project(
                    "projToken",
                    "authToken",
                    "https://url.com"
                )
            } }
        });
        _methodCollector.VerifyMethodCalled("Anonymize");
        _methodCollector.VerifyMethodInput("Anonymize", TestUtils.ReadFile("Anonymize_WithMappings_Input"));
    }

    [Test]
    public void Anonymize_WithProjectAndMappings()
    {
        BloomreachSDK.Anonymize(new Project(
            "projToken",
            "authToken",
            "https://url.com"
        ), new Dictionary<EventType, IList<Project>>()
        {
            { EventType.Banner, new[]
            {
                new Project(
                    "projToken",
                    "authToken",
                    "https://url.com"
                )
            } }
        });
        _methodCollector.VerifyMethodCalled("Anonymize");
        _methodCollector.VerifyMethodInput("Anonymize", TestUtils.ReadFile("Anonymize_WithProjectAndMappings_Input"));
    }

    [Test]
    public void Configure_EmptyConfiguration()
    {
        BloomreachSDK.Configure(new Configuration(
            "projToken",
            "authToken",
            "https://url.com"
        ));
        _methodCollector.VerifyMethodCalled("Configure");
        _methodCollector.VerifyMethodInput("Configure", TestUtils.ReadFile("Configure_EmptyConfiguration_Input"));
    }

    [Test]
    public void Configure_FullConfiguration()
    {
        var config = new Configuration(
            "projToken",
            "authToken",
            "https://url.com"
        )
        {
            AdvancedAuthEnabled = false,
            AllowDefaultCustomerProperties = false,
            AppGroup = "group",
            AutomaticPushNotification = false,
            AutomaticSessionTracking = true,
            CampaignTTL = 100,
            DefaultProperties = new Dictionary<string, object>(),
            HttpLoggingLevel = HttpLoggingLevel.BODY,
            ProjectRouteMap = new Dictionary<EventType, IList<Project>>(),
            MaxTries = 3,
            SessionTimeout = 30.4,
            TokenTrackFrequency = TokenTrackFrequency.EveryLaunch,
            PushIcon = "icon.png",
            PushAccentColor = 10302,
            PushChannelName = "notifs",
            PushChannelDescription = "push desc",
            PushChannelId = "pushChanId",
            PushNotificationImportance = 2,
            RequirePushAuthorization = true,
            ManualSessionAutoClose = false,
            ApplicationId = "maui-app",
            RegenerateDeviceIdOnAnonymize = true
        };
        config.DefaultProperties!.Add("key", "prop");
        config.DefaultProperties.Add("key2", 1);
        config.DefaultProperties.Add("key3", false);
        config.ProjectRouteMap!.Add(EventType.Payment, new[]{
            new Project(
                "projToken",
                "authToken",
                "https://url.com"
            )
        });
        config.InAppContentBlockPlaceholdersAutoLoad = new List<string> { "example_top" };
        BloomreachSDK.Configure(config);
        _methodCollector.VerifyMethodCalled("Configure");
        _methodCollector.VerifyMethodInput("Configure", TestUtils.ReadFile("Configure_FullConfiguration_Input"));
    }

    [Test]
    public void Configure_Configuration_Variant_1()
    {
        var config = new Configuration(
            "projToken",
            "authToken",
            "https://url.com"
        )
        {
            HttpLoggingLevel = HttpLoggingLevel.NONE,
            TokenTrackFrequency = TokenTrackFrequency.Daily,
        };
        BloomreachSDK.Configure(config);
        _methodCollector.VerifyMethodCalled("Configure");
        _methodCollector.VerifyMethodInput("Configure", TestUtils.ReadFile("Configure_Configuration_Variant_1"));
    }

    [Test]
    public void Configure_Configuration_Variant_2()
    {
        var config = new Configuration(
            "projToken",
            "authToken",
            "https://url.com"
        )
        {
            HttpLoggingLevel = HttpLoggingLevel.BASIC,
            TokenTrackFrequency = TokenTrackFrequency.EveryLaunch,
        };
        BloomreachSDK.Configure(config);
        _methodCollector.VerifyMethodCalled("Configure");
        _methodCollector.VerifyMethodInput("Configure", TestUtils.ReadFile("Configure_Configuration_Variant_2"));
    }

    [Test]
    public void Configure_Configuration_Variant_3()
    {
        var config = new Configuration(
            "projToken",
            "authToken",
            "https://url.com"
        )
        {
            HttpLoggingLevel = HttpLoggingLevel.HEADERS,
            TokenTrackFrequency = TokenTrackFrequency.OnTokenChange,
        };
        BloomreachSDK.Configure(config);
        _methodCollector.VerifyMethodCalled("Configure");
        _methodCollector.VerifyMethodInput("Configure", TestUtils.ReadFile("Configure_Configuration_Variant_3"));
    }

    [Test]
    public void Configure_Configuration_Variant_4()
    {
        var config = new Configuration(
            "projToken",
            "authToken",
            "https://url.com"
        )
        {
            HttpLoggingLevel = HttpLoggingLevel.BODY,
            TokenTrackFrequency = TokenTrackFrequency.OnTokenChange,
        };
        BloomreachSDK.Configure(config);
        _methodCollector.VerifyMethodCalled("Configure");
        _methodCollector.VerifyMethodInput("Configure", TestUtils.ReadFile("Configure_Configuration_Variant_4"));
    }

    [Test]
    public void IsConfigured_NullIsFalse()
    {
        _methodCollector.RegisterSuccessMethodResult("IsConfigured", null);
        var isConfigured = BloomreachSDK.IsConfigured();
        _methodCollector.VerifyMethodCalled("IsConfigured");
        Assert.That(isConfigured, Is.False);
    }

    [Test]
    public void IsConfigured_False()
    {
        _methodCollector.RegisterSuccessMethodResult("IsConfigured", TestUtils.ReadFile("Boolean_False"));
        var isConfigured = BloomreachSDK.IsConfigured();
        _methodCollector.VerifyMethodCalled("IsConfigured");
        Assert.That(isConfigured, Is.False);
    }

    [Test]
    public void IsConfigured_True()
    {
        _methodCollector.RegisterSuccessMethodResult("IsConfigured", TestUtils.ReadFile("Boolean_True"));
        var isConfigured = BloomreachSDK.IsConfigured();
        _methodCollector.VerifyMethodCalled("IsConfigured");
        Assert.That(isConfigured, Is.True);
    }

    [Test]
    public void IsConfigured_InvalidIsFalse()
    {
        _methodCollector.RegisterSuccessMethodResult("IsConfigured", TestUtils.ReadFile("Boolean_Invalid"));
        var isConfigured = BloomreachSDK.IsConfigured();
        _methodCollector.VerifyMethodCalled("IsConfigured");
        Assert.That(isConfigured, Is.False);
    }

    [Test]
    public void StopIntegration_True()
    {
        _methodCollector.RegisterSuccessMethodResult("StopIntegration", TestUtils.ReadFile("Boolean_True"));
        var stopTask = BloomreachSDK.StopIntegration();
        _methodCollector.VerifyMethodCalled("StopIntegration");
        stopTask.Wait(1000);
        Assert.That(stopTask.Status, Is.EqualTo(TaskStatus.RanToCompletion));
        Assert.That(stopTask.Result, Is.True);
    }

    [Test]
    public void StopIntegration_False()
    {
        _methodCollector.RegisterSuccessMethodResult("StopIntegration", TestUtils.ReadFile("Boolean_False"));
        var stopTask = BloomreachSDK.StopIntegration();
        stopTask.Wait(1000);
        Assert.That(stopTask.Result, Is.False);
    }

    [Test]
    public void ClearLocalCustomerData_WithAppGroup()
    {
        BloomreachSDK.ClearLocalCustomerData("group.test");
        _methodCollector.VerifyMethodInput("ClearLocalCustomerData", "group.test");
    }

    [Test]
    public void ClearLocalCustomerData_WithoutAppGroup()
    {
        BloomreachSDK.ClearLocalCustomerData();
        _methodCollector.VerifyMethodInput("ClearLocalCustomerData", null);
    }

    [Test]
    public void GetSegments_ReturnsSegments()
    {
        _methodCollector.RegisterSuccessMethodResult("GetSegments", "[{\"id\":\"1\",\"segmentation_id\":\"seg_1\"}]");
        var task = BloomreachSDK.GetSegments("discovery", true);
        _methodCollector.VerifyMethodInput("GetSegments", "{\"exposingCategory\":\"discovery\",\"force\":true}");
        task.Wait(1000);
        Assert.That(task.Result, Has.Count.EqualTo(1));
        Assert.That(task.Result[0].Id, Is.EqualTo("1"));
        Assert.That(task.Result[0].SegmentationId, Is.EqualTo("seg_1"));
    }

    [Test]
    public void GetSegments_DefaultsToNotForced()
    {
        _methodCollector.RegisterSuccessMethodResult("GetSegments", "[]");
        var task = BloomreachSDK.GetSegments("content");
        _methodCollector.VerifyMethodInput("GetSegments", "{\"exposingCategory\":\"content\",\"force\":false}");
        task.Wait(1000);
        Assert.That(task.Result, Is.Empty);
    }

    [Test]
    public void SegmentationDataCallback_ReceivesEveryUpdate()
    {
        var received = new ConcurrentQueue<IList<Segment>>();
        var callback = new SegmentationDataCallback("content", includeFirstLoad: true, segments => received.Enqueue(segments));
        _methodCollector.RegisterSuccessMethodResult("RegisterSegmentationDataCallback", "[]");
        BloomreachSDK.RegisterSegmentationDataCallback(callback);
        _methodCollector.VerifyMethodInput(
            "RegisterSegmentationDataCallback",
            "{\"callbackId\":\"" + callback.CallbackId + "\",\"exposingCategory\":\"content\",\"includeFirstLoad\":true}"
        );
        // The registered result (the first load) comes from the collector's background task; wait for it, otherwise it
        // can arrive after the updates emitted below.
        Assert.That(() => received.Count, Is.EqualTo(1).After(5000, 10));
        _methodCollector.EmitAsyncResult("RegisterSegmentationDataCallback", "[{\"id\":\"1\",\"segmentation_id\":\"a\"}]");
        _methodCollector.EmitAsyncResult("RegisterSegmentationDataCallback", "[{\"id\":\"2\",\"segmentation_id\":\"b\"}]");
        Assert.That(received.Select(segments => segments.Count), Is.EqualTo(new[] { 0, 1, 1 }));
        Assert.That(received.Last()[0].Id, Is.EqualTo("2"));
    }

    [Test]
    public void UnregisterSegmentationDataCallback_SendsCallbackId()
    {
        var callback = new SegmentationDataCallback("content");
        BloomreachSDK.UnregisterSegmentationDataCallback(callback);
        _methodCollector.VerifyMethodInput("UnregisterSegmentationDataCallback", callback.CallbackId);
    }

    [Test]
    public void LoggerCallback_NativeHookInstalledOnceAndFansOut()
    {
        var first = new List<LogEntry>();
        var second = new List<LogEntry>();
        Action<LogEntry> a = e => first.Add(e);
        Action<LogEntry> b = e => second.Add(e);
        _methodCollector.RegisterSuccessMethodResult("RegisterLoggerCallback", "{}");
        BloomreachSDK.RegisterLoggerCallback(a);
        BloomreachSDK.RegisterLoggerCallback(b);
        Assert.That(_methodCollector.GetInvokedMethodsCount("RegisterLoggerCallback"), Is.EqualTo(1));
        _methodCollector.EmitAsyncResult("RegisterLoggerCallback", "{\"level\":\"error\",\"message\":\"boom\",\"throwable\":\"trace\"}");
        Assert.That(first.Any(e => e.Level == LogLevel.Error && e.Message == "boom" && e.Throwable == "trace"));
        Assert.That(second.Any(e => e.Message == "boom"));
        BloomreachSDK.UnregisterLoggerCallback(a);
        Assert.That(_methodCollector.GetInvokedMethodsCount("UnregisterLoggerCallback"), Is.EqualTo(0));
        BloomreachSDK.UnregisterLoggerCallback(b);
        _methodCollector.VerifyMethodCalled("UnregisterLoggerCallback");
    }

    [Test]
    public void Configure_Stream()
    {
        BloomreachSDK.Configure(Configuration.ForStream("stream-1", "https://stream.example.com"));
        var input = _methodCollector.FindMethodInput("Configure");
        Assert.That(input, Does.Contain("\"streamId\":\"stream-1\""));
        Assert.That(input, Does.Contain("\"baseUrl\":\"https://stream.example.com\""));
        Assert.That(input, Does.Contain("\"projectToken\":\"\""));
    }

    [Test]
    public void IdentifyCustomer_WithSdkAuthToken()
    {
        BloomreachSDK.IdentifyCustomer(new Customer("john").WithSdkAuthToken("jwt-1"));
        _methodCollector.VerifyMethodInput(
            "IdentifyCustomer",
            "{\"customerIds\":{\"registered\":\"john\"},\"properties\":{},\"sdkAuthToken\":\"jwt-1\"}"
        );
    }

    [Test]
    public void SetSdkAuthToken()
    {
        BloomreachSDK.SetSdkAuthToken("jwt-2");
        _methodCollector.VerifyMethodInput("SetSdkAuthToken", "jwt-2");
    }

    [Test]
    public void SdkAuthErrorCallback_ReceivesErrors()
    {
        var errors = new List<SdkAuthError>();
        _methodCollector.RegisterSuccessMethodResult("SetSdkAuthErrorCallback", "{}");
        BloomreachSDK.SetSdkAuthErrorCallback(error => errors.Add(error));
        _methodCollector.EmitAsyncResult(
            "SetSdkAuthErrorCallback",
            "{\"errorCode\":\"TOKEN_EXPIRED\",\"customerIds\":{\"registered\":\"john\"}}"
        );
        var expired = errors.Single(e => e.CustomerIds.Count > 0);
        Assert.That(expired.ErrorCode, Is.EqualTo(SdkAuthErrorCode.TokenExpired));
        Assert.That(expired.CustomerIds["registered"], Is.EqualTo("john"));
        BloomreachSDK.RemoveSdkAuthErrorCallback();
        _methodCollector.VerifyMethodCalled("RemoveSdkAuthErrorCallback");
    }

    [Test]
    public void GetInAppContentBlocksCarousel_SendsOptionsAndParsesEvents()
    {
        var events = new List<ContentBlockCarouselNativeData>();
        _methodCollector.RegisterSuccessMethodResult("GetInAppContentBlocksCarousel", "{\"methodName\":\"onNoMessageFound\",\"placeholderId\":\"carousel1\"}");
        BloomreachSDK.GetInAppContentBlocksCarousel("carousel1", 5, 10, true, false, data => events.Add(data));
        _methodCollector.VerifyMethodInput(
            "GetInAppContentBlocksCarousel",
            "{\"placeholderId\":\"carousel1\",\"maxMessagesCount\":5,\"scrollDelay\":10,\"overrideDefaultBehavior\":true,\"trackActions\":false,\"customFilter\":false,\"customSort\":false}"
        );
        _methodCollector.EmitAsyncResult(
            "GetInAppContentBlocksCarousel",
            "{\"methodName\":\"onMessageShown\",\"placeholderId\":\"carousel1\",\"index\":1,\"count\":3,\"contentBlock\":{\"id\":\"a\",\"name\":\"A\",\"placeholders\":[\"carousel1\"],\"isContentPersonalized\":false}}"
        );
        _methodCollector.EmitAsyncResult("GetInAppContentBlocksCarousel", "{\"methodName\":\"onHeightUpdate\",\"placeholderId\":\"carousel1\",\"height\":240}");
        var shown = events.Single(e => e.MethodName == "onMessageShown");
        Assert.That(shown.Index, Is.EqualTo(1));
        Assert.That(shown.Count, Is.EqualTo(3));
        Assert.That(shown.ContentBlock?.Id, Is.EqualTo("a"));
        Assert.That(events.Single(e => e.MethodName == "onHeightUpdate").Height, Is.EqualTo(240));
    }

    [Test]
    public void InAppContentBlocks_Prefetch()
    {
        _methodCollector.RegisterSuccessMethodResult("InAppContentBlocksPrefetch", "{\"a\":\"ready\",\"b\":\"loading\",\"c\":\"empty\"}");
        var task = BloomreachSDK.InAppContentBlocks.Prefetch(new[] { "a", "b", "c" }, TimeSpan.FromSeconds(1.5));
        _methodCollector.VerifyMethodInput("InAppContentBlocksPrefetch", "{\"ids\":[\"a\",\"b\",\"c\"],\"deadlineMs\":1500}");
        task.Wait(1000);
        Assert.That(task.Result["a"], Is.EqualTo(InAppContentBlockAvailability.Ready));
        Assert.That(task.Result["b"], Is.EqualTo(InAppContentBlockAvailability.Loading));
        Assert.That(task.Result["c"], Is.EqualTo(InAppContentBlockAvailability.Empty));
    }

    [Test]
    public void InAppContentBlocks_PrefetchWithoutDeadline()
    {
        _methodCollector.RegisterSuccessMethodResult("InAppContentBlocksPrefetch", "{}");
        BloomreachSDK.InAppContentBlocks.Prefetch(new[] { "a" }).Wait(1000);
        _methodCollector.VerifyMethodInput("InAppContentBlocksPrefetch", "{\"ids\":[\"a\"]}");
    }

    [Test]
    public void InAppContentBlocks_Availability()
    {
        _methodCollector.RegisterSuccessMethodResult("InAppContentBlocksAvailability", "{\"status\":\"resolved\",\"availability\":\"empty\"}");
        var task = BloomreachSDK.InAppContentBlocks.Availability("a", TimeSpan.FromMilliseconds(250));
        _methodCollector.VerifyMethodInput("InAppContentBlocksAvailability", "{\"id\":\"a\",\"deadlineMs\":250}");
        task.Wait(1000);
        Assert.That(task.Result.Status, Is.EqualTo(InAppContentBlockAvailabilityStatus.Resolved));
        Assert.That(task.Result.Availability, Is.EqualTo(InAppContentBlockAvailability.Empty));
    }

    [Test]
    public void InAppContentBlocks_AvailabilityTimedOut()
    {
        _methodCollector.RegisterSuccessMethodResult("InAppContentBlocksAvailability", "{\"status\":\"timedOut\"}");
        var task = BloomreachSDK.InAppContentBlocks.Availability("a", TimeSpan.Zero);
        task.Wait(1000);
        Assert.That(task.Result.Status, Is.EqualTo(InAppContentBlockAvailabilityStatus.TimedOut));
        Assert.That(task.Result.Availability, Is.Null);
    }

    [Test]
    public void InAppContentBlocks_Invalidate()
    {
        BloomreachSDK.InAppContentBlocks.Invalidate(new[] { "a" }, "content changed", InAppContentBlockInvalidateMode.Lazy);
        _methodCollector.VerifyMethodInput("InAppContentBlocksInvalidate", "{\"ids\":[\"a\"],\"reason\":\"content changed\",\"mode\":\"lazy\"}");
    }

    [Test]
    public void FlushData_Sync()
    {
        _methodCollector.RegisterSuccessMethodResult("FlushData", TestUtils.ReadFile("Boolean_True"));
        BloomreachSDK.FlushData();
        _methodCollector.VerifyMethodCalled("FlushData");
    }

    [Test]
    public void FlushData_Async_False()
    {
        _methodCollector.RegisterSuccessMethodResult("FlushData", TestUtils.ReadFile("Boolean_False"));
        var flushTask = BloomreachSDK.FlushData();
        _methodCollector.VerifyMethodCalled("FlushData");
        flushTask.Wait(1000);
        Assert.That(
            flushTask.Status,
            Is.EqualTo(TaskStatus.RanToCompletion)
        );
        Assert.That(
            flushTask.Result,
            Is.False
        );
    }

    [Test]
    public void FlushData_Async_True()
    {
        _methodCollector.RegisterSuccessMethodResult("FlushData", TestUtils.ReadFile("Boolean_True"));
        var flushTask = BloomreachSDK.FlushData();
        _methodCollector.VerifyMethodCalled("FlushData");
        flushTask.Wait(1000);
        Assert.That(
            flushTask.Status,
            Is.EqualTo(TaskStatus.RanToCompletion)
        );
        Assert.That(
            flushTask.Result,
            Is.True
        );
    }

    [Test]
    public void FlushData_Async_InvalidIsFalse()
    {
        _methodCollector.RegisterSuccessMethodResult("FlushData", TestUtils.ReadFile("Boolean_Invalid"));
        var flushTask = BloomreachSDK.FlushData();
        _methodCollector.VerifyMethodCalled("FlushData");
        flushTask.Wait(1000);
        Assert.That(
            flushTask.Status,
            Is.EqualTo(TaskStatus.RanToCompletion)
        );
        Assert.That(
            flushTask.Result,
            Is.False
        );
    }

    [Test]
    public void IdentifyCustomer_Registered()
    {
        BloomreachSDK.IdentifyCustomer(new Customer("id12345"));
        _methodCollector.VerifyMethodCalled("IdentifyCustomer");
        _methodCollector.VerifyMethodInput("IdentifyCustomer", TestUtils.ReadFile("IdentifyCustomer_Registered"));
    }

    [Test]
    public void IdentifyCustomer_CustomHardId()
    {
        BloomreachSDK.IdentifyCustomer(new Customer("login", "id12345"));
        _methodCollector.VerifyMethodCalled("IdentifyCustomer");
        _methodCollector.VerifyMethodInput("IdentifyCustomer", TestUtils.ReadFile("IdentifyCustomer_CustomHardId"));
    }

    [Test]
    public void IdentifyCustomer_MultipleHardIds()
    {
        BloomreachSDK.IdentifyCustomer(new Customer(new Dictionary<string, string>
        {
            { "id1", "12345" },
            { "id2", "123456" }
        }));
        _methodCollector.VerifyMethodCalled("IdentifyCustomer");
        _methodCollector.VerifyMethodInput("IdentifyCustomer", TestUtils.ReadFile("IdentifyCustomer_MultipleHardIds"));
    }

    [Test]
    public void IdentifyCustomer_Registered_WithProperties()
    {
        var customer = new Customer("id12345");
        customer.WithProperty("prop1", "val1");
        customer.WithProperty("prop2", "val2");
        customer.WithProperty("prop2", 2);
        customer.WithProperty("prop3", 3);
        customer.WithProperty("prop4", null);
        BloomreachSDK.IdentifyCustomer(customer);
        _methodCollector.VerifyMethodCalled("IdentifyCustomer");
        _methodCollector.VerifyMethodInput("IdentifyCustomer", TestUtils.ReadFile("IdentifyCustomer_Registered_WithProperties"));
    }

    [Test]
    public void GetCustomerCookie_Empty()
    {
        _methodCollector.RegisterSuccessMethodResult("GetCustomerCookie", TestUtils.ReadFile("GetCustomerCookie_Empty"));
        var cookies = BloomreachSDK.GetCustomerCookie();
        _methodCollector.VerifyMethodCalled("GetCustomerCookie");
        Assert.That(cookies, Is.EqualTo(TestUtils.ReadFile("GetCustomerCookie_Empty")));
    }

    [Test]
    public void GetCustomerCookie_SomeNonnull()
    {
        _methodCollector.RegisterSuccessMethodResult("GetCustomerCookie", TestUtils.ReadFile("GetCustomerCookie_SomeNonnull"));
        var cookies = BloomreachSDK.GetCustomerCookie();
        _methodCollector.VerifyMethodCalled("GetCustomerCookie");
        Assert.That(cookies, Is.EqualTo(TestUtils.ReadFile("GetCustomerCookie_SomeNonnull")));
    }

    [Test]
    public void GetDefaultProperties_Null()
    {
        _methodCollector.RegisterSuccessMethodResult("GetDefaultProperties", null);
        var props = BloomreachSDK.GetDefaultProperties();
        _methodCollector.VerifyMethodCalled("GetDefaultProperties");
        Assert.That(
            props.Count,
            Is.Zero
        );
    }

    [Test]
    public void GetDefaultProperties_EmptyString()
    {
        _methodCollector.RegisterSuccessMethodResult("GetDefaultProperties", "");
        var props = BloomreachSDK.GetDefaultProperties();
        _methodCollector.VerifyMethodCalled("GetDefaultProperties");
        Assert.That(
            props.Count,
            Is.Zero
        );
    }

    [Test]
    public void GetDefaultProperties_EmptyDictionary()
    {
        _methodCollector.RegisterSuccessMethodResult("GetDefaultProperties", TestUtils.ReadFile("GetDefaultProperties_EmptyDictionary"));
        var props = BloomreachSDK.GetDefaultProperties();
        _methodCollector.VerifyMethodCalled("GetDefaultProperties");
        Assert.That(
            props.Count,
            Is.Zero
        );
    }

    [Test]
    public void GetDefaultProperties_NonEmptyDictionary_WithNull()
    {
        _methodCollector.RegisterSuccessMethodResult("GetDefaultProperties", TestUtils.ReadFile("GetDefaultProperties_NonEmptyDictionary_WithNull"));
        var props = BloomreachSDK.GetDefaultProperties();
        _methodCollector.VerifyMethodCalled("GetDefaultProperties");
        Assert.That(
            props.Count,
            Is.EqualTo(2)
        );
        Assert.That(props, Contains.Key("prop1"));
        Assert.That(props, Contains.Key("prop2"));
        Assert.That(props["prop1"], Is.EqualTo("val1"));
        Assert.That(props["prop2"], Is.EqualTo(2));
        Assert.That(props, Does.Not.ContainKey("prop3"));
    }

    [Test]
    public void GetFlushMode_Unknown()
    {
        _methodCollector.RegisterSuccessMethodResult("GetFlushMode", TestUtils.ReadFile("GetFlushMode_Unknown"));
        var flushMode = BloomreachSDK.GetFlushMode();
        _methodCollector.VerifyMethodCalled("GetFlushMode");
        Assert.That(
            flushMode,
            Is.EqualTo(FlushMode.Unknown)
        );
    }

    [Test]
    public void GetFlushMode_Invalid()
    {
        _methodCollector.RegisterSuccessMethodResult("GetFlushMode", TestUtils.ReadFile("GetFlushMode_Invalid"));
        var flushMode = BloomreachSDK.GetFlushMode();
        _methodCollector.VerifyMethodCalled("GetFlushMode");
        Assert.That(
            flushMode,
            Is.EqualTo(FlushMode.Unknown)
        );
    }

    [Test]
    public void GetFlushMode_Immediate()
    {
        _methodCollector.RegisterSuccessMethodResult("GetFlushMode", TestUtils.ReadFile("GetFlushMode_Immediate"));
        var flushMode = BloomreachSDK.GetFlushMode();
        _methodCollector.VerifyMethodCalled("GetFlushMode");
        Assert.That(
            flushMode,
            Is.EqualTo(FlushMode.Immediate)
        );
    }

    [Test]
    public void GetFlushMode_Manual()
    {
        _methodCollector.RegisterSuccessMethodResult("GetFlushMode", TestUtils.ReadFile("GetFlushMode_Manual"));
        var flushMode = BloomreachSDK.GetFlushMode();
        _methodCollector.VerifyMethodCalled("GetFlushMode");
        Assert.That(
            flushMode,
            Is.EqualTo(FlushMode.Manual)
        );
    }

    [Test]
    public void GetFlushMode_Period()
    {
        _methodCollector.RegisterSuccessMethodResult("GetFlushMode", TestUtils.ReadFile("GetFlushMode_Period"));
        var flushMode = BloomreachSDK.GetFlushMode();
        _methodCollector.VerifyMethodCalled("GetFlushMode");
        Assert.That(
            flushMode,
            Is.EqualTo(FlushMode.Period)
        );
    }

    [Test]
    public void GetFlushMode_AppClose()
    {
        _methodCollector.RegisterSuccessMethodResult("GetFlushMode", TestUtils.ReadFile("GetFlushMode_AppClose"));
        var flushMode = BloomreachSDK.GetFlushMode();
        _methodCollector.VerifyMethodCalled("GetFlushMode");
        Assert.That(
            flushMode,
            Is.EqualTo(FlushMode.AppClose)
        );
    }

    [Test]
    public void SetFlushMode_Unknown()
    {
        BloomreachSDK.SetFlushMode(FlushMode.Unknown);
        _methodCollector.VerifyMethodCalled("SetFlushMode", calledExactly: 0, calledAtLeast: 0);
    }

    [Test]
    public void SetFlushMode_Immediate()
    {
        BloomreachSDK.SetFlushMode(FlushMode.Immediate);
        _methodCollector.VerifyMethodCalled("SetFlushMode");
        _methodCollector.VerifyMethodInput("SetFlushMode", TestUtils.ReadFile("SetFlushMode_Immediate"));
    }

    [Test]
    public void SetFlushMode_AppClose()
    {
        BloomreachSDK.SetFlushMode(FlushMode.AppClose);
        _methodCollector.VerifyMethodCalled("SetFlushMode");
        _methodCollector.VerifyMethodInput("SetFlushMode", TestUtils.ReadFile("SetFlushMode_AppClose"));
    }

    [Test]
    public void SetFlushMode_Manual()
    {
        BloomreachSDK.SetFlushMode(FlushMode.Manual);
        _methodCollector.VerifyMethodCalled("SetFlushMode");
        _methodCollector.VerifyMethodInput("SetFlushMode", TestUtils.ReadFile("SetFlushMode_Manual"));
    }

    [Test]
    public void SetFlushMode_Period()
    {
        BloomreachSDK.SetFlushMode(FlushMode.Period);
        _methodCollector.VerifyMethodCalled("SetFlushMode");
        _methodCollector.VerifyMethodInput("SetFlushMode", TestUtils.ReadFile("SetFlushMode_Period"));
    }

    [Test]
    public void GetFlushPeriod_Invalid()
    {
        _methodCollector.RegisterSuccessMethodResult("GetFlushPeriod", TestUtils.ReadFile("GetFlushPeriod_Invalid"));
        var flushPeriod = BloomreachSDK.GetFlushPeriod();
        _methodCollector.VerifyMethodCalled("GetFlushPeriod");
        Assert.That(
            flushPeriod.Ticks,
            Is.EqualTo(0)
        );
    }

    [Test]
    public void GetFlushPeriod_Zero()
    {
        _methodCollector.RegisterSuccessMethodResult("GetFlushPeriod", TestUtils.ReadFile("GetFlushPeriod_Zero"));
        var flushPeriod = BloomreachSDK.GetFlushPeriod();
        _methodCollector.VerifyMethodCalled("GetFlushPeriod");
        Assert.That(
            flushPeriod.Ticks,
            Is.EqualTo(0)
        );
    }

    [Test]
    public void GetFlushPeriod_SomeValue()
    {
        _methodCollector.RegisterSuccessMethodResult("GetFlushPeriod", TestUtils.ReadFile("GetFlushPeriod_SomeValue"));
        var flushPeriod = BloomreachSDK.GetFlushPeriod();
        _methodCollector.VerifyMethodCalled("GetFlushPeriod");
        Assert.That(
            flushPeriod.TotalMilliseconds,
            Is.EqualTo(10000)
        );
    }

    [Test]
    public void GetLogLevel_Invalid()
    {
        _methodCollector.RegisterSuccessMethodResult("GetLogLevel", TestUtils.ReadFile("GetLogLevel_Invalid"));
        var logLevel = BloomreachSDK.GetLogLevel();
        _methodCollector.VerifyMethodCalled("GetLogLevel");
        Assert.That(
            logLevel,
            Is.EqualTo(LogLevel.Unknown)
        );
    }

    [Test]
    public void GetLogLevel_Unknown()
    {
        _methodCollector.RegisterSuccessMethodResult("GetLogLevel", TestUtils.ReadFile("GetLogLevel_Unknown"));
        var logLevel = BloomreachSDK.GetLogLevel();
        _methodCollector.VerifyMethodCalled("GetLogLevel");
        Assert.That(
            logLevel,
            Is.EqualTo(LogLevel.Unknown)
        );
    }

    [Test]
    public void GetLogLevel_Error()
    {
        _methodCollector.RegisterSuccessMethodResult("GetLogLevel", TestUtils.ReadFile("GetLogLevel_Error"));
        var logLevel = BloomreachSDK.GetLogLevel();
        _methodCollector.VerifyMethodCalled("GetLogLevel");
        Assert.That(
            logLevel,
            Is.EqualTo(LogLevel.Error)
        );
    }

    [Test]
    public void GetLogLevel_Debug()
    {
        _methodCollector.RegisterSuccessMethodResult("GetLogLevel", TestUtils.ReadFile("GetLogLevel_Debug"));
        var logLevel = BloomreachSDK.GetLogLevel();
        _methodCollector.VerifyMethodCalled("GetLogLevel");
        Assert.That(
            logLevel,
            Is.EqualTo(LogLevel.Debug)
        );
    }

    [Test]
    public void GetLogLevel_Info()
    {
        _methodCollector.RegisterSuccessMethodResult("GetLogLevel", TestUtils.ReadFile("GetLogLevel_Info"));
        var logLevel = BloomreachSDK.GetLogLevel();
        _methodCollector.VerifyMethodCalled("GetLogLevel");
        Assert.That(
            logLevel,
            Is.EqualTo(LogLevel.Info)
        );
    }

    [Test]
    public void GetLogLevel_Verbose()
    {
        _methodCollector.RegisterSuccessMethodResult("GetLogLevel", TestUtils.ReadFile("GetLogLevel_Verbose"));
        var logLevel = BloomreachSDK.GetLogLevel();
        _methodCollector.VerifyMethodCalled("GetLogLevel");
        Assert.That(
            logLevel,
            Is.EqualTo(LogLevel.Verbose)
        );
    }

    [Test]
    public void GetLogLevel_Off()
    {
        _methodCollector.RegisterSuccessMethodResult("GetLogLevel", TestUtils.ReadFile("GetLogLevel_Off"));
        var logLevel = BloomreachSDK.GetLogLevel();
        _methodCollector.VerifyMethodCalled("GetLogLevel");
        Assert.That(
            logLevel,
            Is.EqualTo(LogLevel.Off)
        );
    }

    [Test]
    public void GetLogLevel_Warn()
    {
        _methodCollector.RegisterSuccessMethodResult("GetLogLevel", TestUtils.ReadFile("GetLogLevel_Warn"));
        var logLevel = BloomreachSDK.GetLogLevel();
        _methodCollector.VerifyMethodCalled("GetLogLevel");
        Assert.That(
            logLevel,
            Is.EqualTo(LogLevel.Warn)
        );
    }

    [Test]
    public void GetSessionTimeout_Invalid()
    {
        _methodCollector.RegisterSuccessMethodResult("GetSessionTimeout", TestUtils.ReadFile("GetSessionTimeout_Invalid"));
        var sessionTimeout = BloomreachSDK.GetSessionTimeout();
        _methodCollector.VerifyMethodCalled("GetSessionTimeout");
        Assert.That(
            sessionTimeout.Ticks,
            Is.EqualTo(0)
        );
    }

    [Test]
    public void GetSessionTimeout_Zero()
    {
        _methodCollector.RegisterSuccessMethodResult("GetSessionTimeout", TestUtils.ReadFile("GetSessionTimeout_Zero"));
        var sessionTimeout = BloomreachSDK.GetSessionTimeout();
        _methodCollector.VerifyMethodCalled("GetSessionTimeout");
        Assert.That(
            sessionTimeout.Ticks,
            Is.EqualTo(0)
        );
    }

    [Test]
    public void GetSessionTimeout_SomeValue()
    {
        _methodCollector.RegisterSuccessMethodResult("GetSessionTimeout", TestUtils.ReadFile("GetSessionTimeout_SomeValue"));
        var sessionTimeout = BloomreachSDK.GetSessionTimeout();
        _methodCollector.VerifyMethodCalled("GetSessionTimeout");
        Assert.That(
            sessionTimeout.TotalMilliseconds,
            Is.EqualTo(10000)
        );
    }

    [Test]
    public void SetDefaultProperties_Empty()
    {
        BloomreachSDK.SetDefaultProperties(new Dictionary<string, object>());
        _methodCollector.VerifyMethodCalled("SetDefaultProperties");
        _methodCollector.VerifyMethodInput("SetDefaultProperties", TestUtils.ReadFile("SetDefaultProperties_Empty"));
    }

    [Test]
    public void SetDefaultProperties_Simple()
    {
        BloomreachSDK.SetDefaultProperties(new Dictionary<string, object>()
        {
            {"defProp1", "defVal1"},
            {"defProp2", 2}
        });
        _methodCollector.VerifyMethodCalled("SetDefaultProperties");
        _methodCollector.VerifyMethodInput("SetDefaultProperties", TestUtils.ReadFile("SetDefaultProperties_Simple"));
    }

    [Test]
    public void SetFlushPeriod_Negative()
    {
        BloomreachSDK.SetFlushPeriod(TimeSpan.FromMilliseconds(-10000));
        _methodCollector.VerifyMethodCalled("SetFlushPeriod");
        _methodCollector.VerifyMethodInput("SetFlushPeriod", TestUtils.ReadFile("SetFlushPeriod_Negative"));
    }

    [Test]
    public void SetFlushPeriod_Zero()
    {
        BloomreachSDK.SetFlushPeriod(TimeSpan.FromMilliseconds(0));
        _methodCollector.VerifyMethodCalled("SetFlushPeriod");
        _methodCollector.VerifyMethodInput("SetFlushPeriod", TestUtils.ReadFile("SetFlushPeriod_Zero"));
    }

    [Test]
    public void SetFlushPeriod_Positive()
    {
        BloomreachSDK.SetFlushPeriod(TimeSpan.FromMilliseconds(10000));
        _methodCollector.VerifyMethodCalled("SetFlushPeriod");
        _methodCollector.VerifyMethodInput("SetFlushPeriod", TestUtils.ReadFile("SetFlushPeriod_Positive"));
    }

    [Test]
    public void SetLogLevel_Unknown()
    {
        BloomreachSDK.SetLogLevel(LogLevel.Unknown);
        _methodCollector.VerifyMethodCalled("SetLogLevel");
        _methodCollector.VerifyMethodInput("SetLogLevel", TestUtils.ReadFile("SetLogLevel_Unknown"));
    }

    [Test]
    public void SetLogLevel_Debug()
    {
        BloomreachSDK.SetLogLevel(LogLevel.Debug);
        _methodCollector.VerifyMethodCalled("SetLogLevel");
        _methodCollector.VerifyMethodInput("SetLogLevel", TestUtils.ReadFile("SetLogLevel_Debug"));
    }

    [Test]
    public void SetLogLevel_Error()
    {
        BloomreachSDK.SetLogLevel(LogLevel.Error);
        _methodCollector.VerifyMethodCalled("SetLogLevel");
        _methodCollector.VerifyMethodInput("SetLogLevel", TestUtils.ReadFile("SetLogLevel_Error"));
    }

    [Test]
    public void SetLogLevel_Info()
    {
        BloomreachSDK.SetLogLevel(LogLevel.Info);
        _methodCollector.VerifyMethodCalled("SetLogLevel");
        _methodCollector.VerifyMethodInput("SetLogLevel", TestUtils.ReadFile("SetLogLevel_Info"));
    }

    [Test]
    public void SetLogLevel_Verbose()
    {
        BloomreachSDK.SetLogLevel(LogLevel.Verbose);
        _methodCollector.VerifyMethodCalled("SetLogLevel");
        _methodCollector.VerifyMethodInput("SetLogLevel", TestUtils.ReadFile("SetLogLevel_Verbose"));
    }

    [Test]
    public void SetLogLevel_Off()
    {
        BloomreachSDK.SetLogLevel(LogLevel.Off);
        _methodCollector.VerifyMethodCalled("SetLogLevel");
        _methodCollector.VerifyMethodInput("SetLogLevel", TestUtils.ReadFile("SetLogLevel_Off"));
    }

    [Test]
    public void SetLogLevel_Warn()
    {
        BloomreachSDK.SetLogLevel(LogLevel.Warn);
        _methodCollector.VerifyMethodCalled("SetLogLevel");
        _methodCollector.VerifyMethodInput("SetLogLevel", TestUtils.ReadFile("SetLogLevel_Warn"));
    }

    [Test]
    public void SetSessionTimeout_Negative()
    {
        BloomreachSDK.SetSessionTimeout(TimeSpan.FromMilliseconds(-10000));
        _methodCollector.VerifyMethodCalled("SetSessionTimeout");
        _methodCollector.VerifyMethodInput("SetSessionTimeout", TestUtils.ReadFile("SetSessionTimeout_Negative"));
    }

    [Test]
    public void SetSessionTimeout_Zero()
    {
        BloomreachSDK.SetSessionTimeout(TimeSpan.FromMilliseconds(0));
        _methodCollector.VerifyMethodCalled("SetSessionTimeout");
        _methodCollector.VerifyMethodInput("SetSessionTimeout", TestUtils.ReadFile("SetSessionTimeout_Zero"));
    }

    [Test]
    public void SetSessionTimeout_Positive()
    {
        BloomreachSDK.SetSessionTimeout(TimeSpan.FromMilliseconds(10000));
        _methodCollector.VerifyMethodCalled("SetSessionTimeout");
        _methodCollector.VerifyMethodInput("SetSessionTimeout", TestUtils.ReadFile("SetSessionTimeout_Positive"));
    }

    [Test]
    public void GetCheckPushSetup_Invalid()
    {
        _methodCollector.RegisterSuccessMethodResult("GetCheckPushSetup", TestUtils.ReadFile("GetCheckPushSetup_Invalid"));
        var result = BloomreachSDK.GetCheckPushSetup();
        _methodCollector.VerifyMethodCalled("GetCheckPushSetup");
        Assert.That(result, Is.False);
    }

    [Test]
    public void GetCheckPushSetup_False()
    {
        _methodCollector.RegisterSuccessMethodResult("GetCheckPushSetup", TestUtils.ReadFile("GetCheckPushSetup_False"));
        var result = BloomreachSDK.GetCheckPushSetup();
        _methodCollector.VerifyMethodCalled("GetCheckPushSetup");
        Assert.That(result, Is.False);
    }

    [Test]
    public void GetCheckPushSetup_True()
    {
        _methodCollector.RegisterSuccessMethodResult("GetCheckPushSetup", TestUtils.ReadFile("GetCheckPushSetup_True"));
        var result = BloomreachSDK.GetCheckPushSetup();
        _methodCollector.VerifyMethodCalled("GetCheckPushSetup");
        Assert.That(result, Is.True);
    }

    [Test]
    public void GetTokenTrackFrequency_Invalid()
    {
        _methodCollector.RegisterSuccessMethodResult("GetTokenTrackFrequency", TestUtils.ReadFile("GetTokenTrackFrequency_Invalid"));
        var tokenFrequency = BloomreachSDK.GetTokenTrackFrequency();
        _methodCollector.VerifyMethodCalled("GetTokenTrackFrequency");
        Assert.That(tokenFrequency, Is.EqualTo(TokenTrackFrequency.OnTokenChange));
    }

    [Test]
    public void GetTokenTrackFrequency_OnTokenChange()
    {
        _methodCollector.RegisterSuccessMethodResult("GetTokenTrackFrequency", TestUtils.ReadFile("GetTokenTrackFrequency_OnTokenChange"));
        var tokenFrequency = BloomreachSDK.GetTokenTrackFrequency();
        _methodCollector.VerifyMethodCalled("GetTokenTrackFrequency");
        Assert.That(tokenFrequency, Is.EqualTo(TokenTrackFrequency.OnTokenChange));
    }

    [Test]
    public void GetTokenTrackFrequency_EveryLaunch()
    {
        _methodCollector.RegisterSuccessMethodResult("GetTokenTrackFrequency", TestUtils.ReadFile("GetTokenTrackFrequency_EveryLaunch"));
        var tokenFrequency = BloomreachSDK.GetTokenTrackFrequency();
        _methodCollector.VerifyMethodCalled("GetTokenTrackFrequency");
        Assert.That(tokenFrequency, Is.EqualTo(TokenTrackFrequency.EveryLaunch));
    }

    [Test]
    public void GetTokenTrackFrequency_Daily()
    {
        _methodCollector.RegisterSuccessMethodResult("GetTokenTrackFrequency", TestUtils.ReadFile("GetTokenTrackFrequency_Daily"));
        var tokenFrequency = BloomreachSDK.GetTokenTrackFrequency();
        _methodCollector.VerifyMethodCalled("GetTokenTrackFrequency");
        Assert.That(tokenFrequency, Is.EqualTo(TokenTrackFrequency.Daily));
    }

    [Test]
    public void IsAutomaticSessionTracking_Invalid()
    {
        _methodCollector.RegisterSuccessMethodResult("IsAutomaticSessionTracking", TestUtils.ReadFile("IsAutomaticSessionTracking_Invalid"));
        var result = BloomreachSDK.IsAutomaticSessionTracking();
        _methodCollector.VerifyMethodCalled("IsAutomaticSessionTracking");
        Assert.That(result, Is.False);
    }

    [Test]
    public void IsAutomaticSessionTracking_False()
    {
        _methodCollector.RegisterSuccessMethodResult("IsAutomaticSessionTracking", TestUtils.ReadFile("IsAutomaticSessionTracking_False"));
        var result = BloomreachSDK.IsAutomaticSessionTracking();
        _methodCollector.VerifyMethodCalled("IsAutomaticSessionTracking");
        Assert.That(result, Is.False);
    }

    [Test]
    public void IsAutomaticSessionTracking_True()
    {
        _methodCollector.RegisterSuccessMethodResult("IsAutomaticSessionTracking", TestUtils.ReadFile("IsAutomaticSessionTracking_True"));
        var result = BloomreachSDK.IsAutomaticSessionTracking();
        _methodCollector.VerifyMethodCalled("IsAutomaticSessionTracking");
        Assert.That(result, Is.True);
    }

    [Test]
    public void IsAutoPushNotification_Invalid()
    {
        _methodCollector.RegisterSuccessMethodResult("IsAutoPushNotification", TestUtils.ReadFile("IsAutoPushNotification_Invalid"));
        var result = BloomreachSDK.IsAutoPushNotification();
        _methodCollector.VerifyMethodCalled("IsAutoPushNotification");
        Assert.That(result, Is.False);
    }

    [Test]
    public void IsAutoPushNotification_False()
    {
        _methodCollector.RegisterSuccessMethodResult("IsAutoPushNotification", TestUtils.ReadFile("IsAutoPushNotification_False"));
        var result = BloomreachSDK.IsAutoPushNotification();
        _methodCollector.VerifyMethodCalled("IsAutoPushNotification");
        Assert.That(result, Is.False);
    }

    [Test]
    public void IsAutoPushNotification_True()
    {
        _methodCollector.RegisterSuccessMethodResult("IsAutoPushNotification", TestUtils.ReadFile("IsAutoPushNotification_True"));
        var result = BloomreachSDK.IsAutoPushNotification();
        _methodCollector.VerifyMethodCalled("IsAutoPushNotification");
        Assert.That(result, Is.True);
    }

    [Test]
    public void SetCheckPushSetup_Disable()
    {
        BloomreachSDK.SetCheckPushSetup(false);
        _methodCollector.VerifyMethodCalled("SetCheckPushSetup");
        _methodCollector.VerifyMethodInput("SetCheckPushSetup", TestUtils.ReadFile("SetCheckPushSetup_Disable"));
    }

    [Test]
    public void SetCheckPushSetup_Enable()
    {
        BloomreachSDK.SetCheckPushSetup(true);
        _methodCollector.VerifyMethodCalled("SetCheckPushSetup");
        _methodCollector.VerifyMethodInput("SetCheckPushSetup", TestUtils.ReadFile("SetCheckPushSetup_Enable"));
    }

    [Test]
    public void SetAutomaticSessionTracking_Disabled()
    {
        BloomreachSDK.SetAutomaticSessionTracking(false);
        _methodCollector.VerifyMethodCalled("SetAutomaticSessionTracking");
        _methodCollector.VerifyMethodInput("SetAutomaticSessionTracking", TestUtils.ReadFile("SetAutomaticSessionTracking_Disabled"));
    }

    [Test]
    public void SetAutomaticSessionTracking_Enabled()
    {
        BloomreachSDK.SetAutomaticSessionTracking(true);
        _methodCollector.VerifyMethodCalled("SetAutomaticSessionTracking");
        _methodCollector.VerifyMethodInput("SetAutomaticSessionTracking", TestUtils.ReadFile("SetAutomaticSessionTracking_Enabled"));
    }
}
