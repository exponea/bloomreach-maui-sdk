using Bloomreach;
using Newtonsoft.Json.Linq;

namespace BloomreachTests;

/// <summary>Serialization of the configuration and identity passed to Configure, mirroring the React Native configuration tests.</summary>
public class ConfigurationTests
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

    private JObject Configure(Configuration configuration, Customer? identity = null)
    {
        BloomreachSDK.Configure(configuration, identity);
        return JObject.Parse(_methodCollector.FindMethodInput("Configure")!);
    }

    [Test]
    public void MinimalProjectConfiguration_SendsOnlyRequiredAndDefaultedFields()
    {
        var input = Configure(new Configuration("token", "auth", "https://api.example.com"));
        Assert.That(input.Properties().Select(property => property.Name), Is.EquivalentTo(new[]
        {
            "projectToken", "authorization", "baseUrl", "tokenTrackFrequency", "allowDefaultCustomerProperties",
            "advancedAuthEnabled", "automaticPushNotification",
        }));
        Assert.That(input["tokenTrackFrequency"]?.ToString(), Is.EqualTo("token_change"));
        Assert.That(input["allowDefaultCustomerProperties"]?.Value<bool>(), Is.True);
        Assert.That(input["advancedAuthEnabled"]?.Value<bool>(), Is.False);
        Assert.That(input["automaticPushNotification"]?.Value<bool>(), Is.True);
    }

    [Test]
    public void StreamConfiguration_DefaultsBaseUrlAndKeepsProjectFieldsEmpty()
    {
        var input = Configure(Configuration.ForStream("stream-1"));
        Assert.That(input["streamId"]?.ToString(), Is.EqualTo("stream-1"));
        Assert.That(input["baseUrl"]?.ToString(), Is.EqualTo("https://api.exponea.com"));
        Assert.That(input["projectToken"]?.ToString(), Is.Empty);
        Assert.That(input["authorization"]?.ToString(), Is.Empty);
    }

    [Test]
    public void StreamConfiguration_WithAdvancedAuth_SendsTheFlag()
    {
        var input = Configure(new Configuration("", "", "https://api.example.com") { StreamId = "stream-1", AdvancedAuthEnabled = true });
        Assert.That(input["streamId"]?.ToString(), Is.EqualTo("stream-1"));
        Assert.That(input["advancedAuthEnabled"]?.Value<bool>(), Is.True);
    }

    [Test]
    public void ProjectConfiguration_HasNoStreamId()
    {
        var input = Configure(new Configuration("token", "auth", "https://api.example.com"));
        Assert.That(input.ContainsKey("streamId"), Is.False);
    }

    [TestCase(null)]
    [TestCase(true)]
    [TestCase(false)]
    public void RequirePushAuthorization_IsSentOnlyWhenSet(bool? value)
    {
        var input = Configure(new Configuration("token", "auth", "https://api.example.com") { RequirePushAuthorization = value });
        Assert.That(input.ContainsKey("requirePushAuthorization"), Is.EqualTo(value.HasValue));
        if (value.HasValue)
        {
            Assert.That(input["requirePushAuthorization"]?.Value<bool>(), Is.EqualTo(value.Value));
        }
    }

    [Test]
    public void AndroidPushAccentOptions_AreSent()
    {
        var input = Configure(new Configuration("token", "auth", "https://api.example.com")
        {
            PushAccentColorRGBA = "161, 226, 200, 220",
            PushAccentColorName = "accent",
            AllowWebViewCookies = true,
            PushIcon = "ic_push",
        });
        Assert.That(input["pushAccentColorRGBA"]?.ToString(), Is.EqualTo("161, 226, 200, 220"));
        Assert.That(input["pushAccentColorName"]?.ToString(), Is.EqualTo("accent"));
        Assert.That(input["allowWebViewCookies"]?.Value<bool>(), Is.True);
        Assert.That(input["pushIcon"]?.ToString(), Is.EqualTo("ic_push"));
    }

    [Test]
    public void ContentBlockPlaceholdersAutoLoad_IsSentAsList()
    {
        var input = Configure(new Configuration("token", "auth", "https://api.example.com")
        {
            InAppContentBlockPlaceholdersAutoLoad = new List<string> { "example_top", "example_list" },
        });
        Assert.That(input["inAppContentBlockPlaceholdersAutoLoad"]?.Values<string>(), Is.EqualTo(new[] { "example_top", "example_list" }));
    }

    [Test]
    public void SessionOptions_AreSentAsNumbers()
    {
        var input = Configure(new Configuration("token", "auth", "https://api.example.com")
        {
            SessionTimeout = 45.5,
            CampaignTTL = 30,
            MaxTries = 5,
            AutomaticSessionTracking = false,
            ManualSessionAutoClose = false,
        });
        Assert.That(input["sessionTimeout"]?.Value<double>(), Is.EqualTo(45.5));
        Assert.That(input["campaignTTL"]?.Value<double>(), Is.EqualTo(30));
        Assert.That(input["maxTries"]?.Value<int>(), Is.EqualTo(5));
        Assert.That(input["automaticSessionTracking"]?.Value<bool>(), Is.False);
        Assert.That(input["manualSessionAutoClose"]?.Value<bool>(), Is.False);
    }

    [Test]
    public void Identity_WithoutToken_OmitsSdkAuthToken()
    {
        var input = Configure(new Configuration("token", "auth", "https://api.example.com"), new Customer("john"));
        var identity = (JObject)input["customerIdentity"]!;
        Assert.That(identity["customerIds"]?["registered"]?.ToString(), Is.EqualTo("john"));
        Assert.That(identity.ContainsKey("sdkAuthToken"), Is.False);
    }

    [Test]
    public void Identity_WithSeveralHardIds_SendsAllOfThem()
    {
        var identity = new Customer(new Dictionary<string, string> { { "registered", "john" }, { "email_id", "john@example.com" } });
        var input = Configure(Configuration.ForStream("stream-1"), identity.WithSdkAuthToken("jwt"));
        var ids = (JObject)input["customerIdentity"]!["customerIds"]!;
        Assert.That(ids["registered"]?.ToString(), Is.EqualTo("john"));
        Assert.That(ids["email_id"]?.ToString(), Is.EqualTo("john@example.com"));
        Assert.That(input["customerIdentity"]?["sdkAuthToken"]?.ToString(), Is.EqualTo("jwt"));
    }

    [Test]
    public void Configure_IsSentOncePerCall()
    {
        BloomreachSDK.Configure(new Configuration("token", "auth", "https://api.example.com"));
        BloomreachSDK.Configure(Configuration.ForStream("stream-1"));
        Assert.That(_methodCollector.FindMethodInputs("Configure"), Has.Count.EqualTo(2));
    }
}
