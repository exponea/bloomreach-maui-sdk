using Bloomreach;

namespace ExampleApp.Services;

public record ProjectParams(
    string ProjectToken,
    string Authorization,
    string BaseUrl,
    string AdvancedAuthKey,
    string? RegisteredId,
    string ApplicationId
);

public record StreamParams(
    string StreamId,
    string BaseUrl,
    string JwtKeyId,
    string JwtSecret,
    string? RegisteredId,
    string ApplicationId
);

/// <summary>
/// SDK setup and app-wide state of the example app: configuration, global callbacks and stopping the SDK.
/// </summary>
public static class ExampleSdk
{
    public const string AppGroup = "group.com.exponea.sdk.example";

    private static readonly SegmentationDataCallback[] SegmentationCallbacks =
    {
        LoggingSegmentationCallback("discovery"),
        LoggingSegmentationCallback("content"),
        LoggingSegmentationCallback("merchandising")
    };

    private static Task<bool>? _stopTask;

    public static bool IsStream { get; private set; }
    public static IDictionary<string, string> CustomerIds { get; set; } = new Dictionary<string, string>();
    public static string? ApplicationId { get; private set; }
    public static bool RegenerateDeviceIdOnAnonymize { get; private set; }

    /// <summary>Raised when the SDK was configured or stopped, for the status indicator.</summary>
    public static event Action? StateChanged;

    /// <summary>Callbacks that don't depend on the configuration; registered once on app start.</summary>
    public static void RegisterGlobalCallbacks()
    {
        MemoryLogger.Start();
        Bloomreach.BloomreachSDK.SetOpenedPushCallback(action =>
        {
            MemoryLogger.Info($"Push opened: {action.ActionType} {action.Url}");
            Alerts.Show(
                "Push notification opened",
                $"Action: {action.ActionType}\nURL: {action.Url}\nAdditional data: {Format(action.Attributes)}"
            );
        });
        Bloomreach.BloomreachSDK.SetReceivedPushCallback(payload =>
        {
            if (payload.RawData.TryGetValue("status", out var status) && "ctrl_group".Equals(status))
            {
                return;
            }
            MemoryLogger.Info("Push received");
            Alerts.Show("Push notification received", $"Data: {Format(payload.RawData)}");
        });
        Bloomreach.BloomreachSDK.SetInAppMessageCallback(new ExampleInAppMessageCallback());
        foreach (var callback in SegmentationCallbacks)
        {
            Bloomreach.BloomreachSDK.RegisterSegmentationDataCallback(callback);
        }
    }

    public static void Configure(ProjectParams project)
    {
        Bloomreach.BloomreachSDK.SetLogLevel(LogLevel.Debug);
        var advancedAuth = project.AdvancedAuthKey.Trim().Length > 0;
        CustomerTokenStorage.INSTANCE.Configure(
            host: project.BaseUrl,
            projectToken: project.ProjectToken,
            publicKey: advancedAuth ? project.AdvancedAuthKey : null,
            customerIds: project.RegisteredId is { Length: > 0 } registered
                ? new Dictionary<string, string> { { "registered", registered } }
                : null
        );
        var configuration = new Configuration(project.ProjectToken, project.Authorization, project.BaseUrl)
        {
            AdvancedAuthEnabled = advancedAuth
        };
        Configure(configuration, project.RegisteredId, project.ApplicationId, isStream: false);
    }

    public static void Configure(StreamParams stream)
    {
        Bloomreach.BloomreachSDK.SetLogLevel(LogLevel.Debug);
        if (stream.JwtKeyId.Length > 0 && stream.JwtSecret.Length > 0)
        {
            LocalJwtTokenGenerator.Configure(stream.JwtSecret, stream.JwtKeyId);
        }
        Configure(Configuration.ForStream(stream.StreamId, stream.BaseUrl), stream.RegisteredId, stream.ApplicationId, isStream: true);
    }

    private static void Configure(Configuration configuration, string? registeredId, string applicationId, bool isStream)
    {
        configuration.AllowDefaultCustomerProperties = false;
        configuration.InAppContentBlockPlaceholdersAutoLoad = new List<string> { "example_top" };
        configuration.AppGroup = AppGroup;
        configuration.RequirePushAuthorization = true;
        configuration.PushIcon = "push_icon";
        configuration.PushAccentColorRGBA = "161, 226, 200, 220";
        configuration.ManualSessionAutoClose = true;
        configuration.ApplicationId = applicationId;

        Customer? identity = null;
        CustomerIds = new Dictionary<string, string>();
        if (registeredId is { Length: > 0 })
        {
            CustomerIds["registered"] = registeredId;
            identity = new Customer(registeredId);
            if (isStream && LocalJwtTokenGenerator.IsConfigured)
            {
                identity.SdkAuthToken = LocalJwtTokenGenerator.GenerateToken(CustomerIds);
            }
        }

        MemoryLogger.Info($"Configuring SDK ({(isStream ? "stream" : "project")})");
        Bloomreach.BloomreachSDK.SetCheckPushSetup(true);
        // throws on invalid configuration, see SetSafeMode in App
        Bloomreach.BloomreachSDK.Configure(configuration, identity);
        _stopTask = null;
        IsStream = isStream;
        ApplicationId = applicationId;

        if (isStream && LocalJwtTokenGenerator.IsConfigured)
        {
            Bloomreach.BloomreachSDK.SetSdkAuthErrorCallback(error =>
            {
                MemoryLogger.Info($"SDK auth error {error.ErrorCode}");
                if (CustomerIds.Count == 0)
                {
                    MemoryLogger.Info("Customer is not identified, skipping JWT generation");
                    return;
                }
                if (LocalJwtTokenGenerator.GenerateToken(CustomerIds) is { } token)
                {
                    Bloomreach.BloomreachSDK.SetSdkAuthToken(token);
                }
            });
        }
        SetAppInboxProvider();
        StateChanged?.Invoke();
    }

    /// <summary>Stops the SDK; concurrent calls share one stop.</summary>
    public static Task<bool> StopAsync()
    {
        _stopTask ??= StopInternal();
        return _stopTask;
    }

    private static async Task<bool> StopInternal()
    {
        MemoryLogger.Info("Stopping SDK");
        var stopped = await Bloomreach.BloomreachSDK.StopIntegration();
        MemoryLogger.Info(stopped ? "SDK stopped" : "SDK was not running");
        MainThread.BeginInvokeOnMainThread(() => StateChanged?.Invoke());
        return stopped;
    }

    /// <summary>
    /// Back to the configuration screen, e.g. after the SDK was stopped. Starts a new shell: the native SDK turns off
    /// content blocks and App Inbox views on stop, so the tab screens are built again for the next integration.
    /// </summary>
    public static Task ReturnToAuth()
    {
        Bloomreach.BloomreachSDK.RemoveSdkAuthErrorCallback();
        IsStream = false;
        CustomerIds = new Dictionary<string, string>();
        return MainThread.InvokeOnMainThreadAsync(() => Application.Current!.Windows[0].Page = new AppShell());
    }

    public static Task Navigate(string tabRoute) =>
        MainThread.InvokeOnMainThreadAsync(() => Shell.Current.GoToAsync($"//{Routes.Main}/{tabRoute}"));

    private static void SetAppInboxProvider()
    {
        Bloomreach.BloomreachSDK.SetAppInboxProvider(new AppInboxStyle
        {
            AppInboxButton = new ButtonStyle
            {
                TextColor = "#262626",
                BackgroundColor = "#ffd500",
                ShowIcon = false,
                TextSize = "16sp",
                TextWeight = "bold",
                BorderRadius = "5dp"
            },
            DetailView = new DetailViewStyle
            {
                Title = new TextViewStyle { TextSize = "20sp" },
                Content = new TextViewStyle { TextSize = "16sp" },
                Button = new ButtonStyle
                {
                    TextSize = "16sp",
                    TextColor = "#262626",
                    BackgroundColor = "#ffd500",
                    BorderRadius = "10dp"
                }
            },
            ListView = new ListScreenStyle
            {
                List = new AppInboxListViewStyle
                {
                    Item = new AppInboxListItemStyle { Content = new TextViewStyle { TextSize = "16sp" } }
                }
            }
        });
    }

    private static SegmentationDataCallback LoggingSegmentationCallback(string category) =>
        new(category, false, segments =>
            MemoryLogger.Info($"Segments for '{category}': {string.Join(", ", segments.Select(s => s.Id))}"));

    private static readonly Newtonsoft.Json.JsonSerializerSettings FormatSettings = new()
    {
        Formatting = Newtonsoft.Json.Formatting.Indented,
        ContractResolver = new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver(),
        Converters = { new Newtonsoft.Json.Converters.StringEnumConverter() }
    };

    public static string Format(object? value) => Newtonsoft.Json.JsonConvert.SerializeObject(value, FormatSettings);
}

public static class Routes
{
    public const string Auth = "auth";
    public const string Main = "main";
    public const string Fetching = "fetching";
    public const string Tracking = "tracking";
    public const string Flushing = "flushing";
    public const string Anonymize = "anonymize";
    public const string ContentBlocks = "inappcb";
}

public static class Alerts
{
    /// <summary>Shows an alert from any thread.</summary>
    public static void Show(string title, string message) =>
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            if (Shell.Current?.CurrentPage is { } page)
            {
                await page.DisplayAlertAsync(title, message, "OK");
            }
        });
}
