using Bloomreach;
using ExampleApp.Controls;
using ExampleApp.Services;
using Microsoft.Maui.Controls.Shapes;

namespace ExampleApp.Pages;

/// <summary>
/// Runs BloomreachSDK.InAppContentBlocks (prefetch, availability, invalidate) through common app scenarios,
/// the same scenarios as the other Bloomreach example apps.
/// </summary>
public class RuntimeControllerLabView : ScrollView
{
    private const int MaxLogLines = 200;
    private const string FirstCustomerId = "user_a";
    private const string SecondCustomerId = "user_b";
    private const string EmptyLog = "Runtime controller results will appear here.";
    private static readonly TimeSpan LifecycleSettle = TimeSpan.FromSeconds(3);
    private static readonly TimeSpan LazyInvalidatePause = TimeSpan.FromMilliseconds(500);
    private static readonly TimeSpan TimeoutProbeDeadline = TimeSpan.FromMilliseconds(1);

    // keep inputs while switching tabs
    private static string _idsText = $"{ContentBlocksPage.TopPlaceholderId}, {ContentBlocksPage.PlatformPlaceholderId}";
    private static string _deadlineText = "3000";

    private readonly Editor _ids = LabInput(_idsText, "fld_cb_runtime_ids", Keyboard.Plain, multiline: true);
    private readonly Editor _deadline = LabInput(_deadlineText, "fld_cb_runtime_deadline", Keyboard.Numeric, multiline: false);
    private readonly Label _controller = Text("");
    private readonly Label _log = Text(EmptyLog, AutomationIds.CbRuntimeStatus);
    private readonly VerticalStackLayout _mounted = new();
    private readonly List<ExponeaButton> _buttons = new();
    private readonly List<string> _logLines = new();
    private bool _running;

    public RuntimeControllerLabView()
    {
        _ids.TextChanged += (_, e) => _idsText = e.NewTextValue;
        _deadline.TextChanged += (_, e) => _deadlineText = e.NewTextValue;
        var panel = new ExponeaContainer("Runtime ICB Lab", "Exponea.inAppContentBlocksController").With(
            _controller,
            Text("Placeholder IDs (comma-separated or one per line)"),
            Box(_ids),
            Text("Availability / prefetch snapshot deadline (milliseconds)"),
            Box(_deadline),
            Text("Identity scenarios change the SDK customer to user_a, user_b or anonymous."));
        foreach (var (name, title, id, run) in Scenarios())
        {
            var button = new ExponeaButton(title, () => Run(name, run), automationId: id);
            _buttons.Add(button);
            panel.Add(button);
        }
        panel.Add(Text("Happy path and post-login mount warmed content. Lazy invalidate waits 500ms before fetching again. Timeout uses a 1ms deadline."));
        panel.Add(_mounted);
        panel.Add(_log);
        panel.Add(new ExponeaButton("Clear log", () =>
        {
            _logLines.Clear();
            _log.Text = EmptyLog;
        }, automationId: "btn_cb_runtime_clear"));
        panel.Add(new ExponeaButton("Share log", () =>
            Share.Default.RequestAsync(new ShareTextRequest(_logLines.Count > 0 ? string.Join("\n", _logLines) : "No runtime ICB results yet.", "Runtime ICB Lab")),
            automationId: "btn_cb_runtime_share"));
        _log.FontFamily = Theme.Monospace;
        Content = panel;
        _controller.Text = Bloomreach.BloomreachSDK.IsConfigured() ? "Controller: present" : "Controller: not configured";
    }

    private record Context(string Name, List<string> Ids, TimeSpan Deadline);

    // name is what the log shows (same as the other example apps), title is the button label
    private IEnumerable<(string, string, string?, Func<Context, Task>)> Scenarios()
    {
        yield return ("prefetch", "Prefetch", AutomationIds.CbRuntimePrefetch, async ctx =>
            Log($"prefetch snapshot: {Format(await Bloomreach.BloomreachSDK.InAppContentBlocks.Prefetch(ctx.Ids, ctx.Deadline))}"));
        yield return ("availability", "Availability", AutomationIds.CbRuntimeAvailability, ctx => Availability(ctx));
        yield return ("eager invalidate", "Prefetch → eager invalidate → availability", AutomationIds.CbRuntimeInvalidate, async ctx =>
        {
            // deliberately what the docs warn against: invalidating right after a prefetch discards warmed content
            await Prefetch(ctx);
            Invalidate(ctx, InAppContentBlockInvalidateMode.Eager);
            await Availability(ctx);
        }
        );
        yield return ("happy path", "happy path", null, async ctx =>
        {
            await Prefetch(ctx);
            Mount(ctx);
        }
        );
        yield return ("post-login CMS", "post-login CMS", null, async ctx =>
        {
            Identify(FirstCustomerId);
            await Prefetch(ctx);
            Mount(ctx);
        }
        );
        yield return ("logout", "logout", AutomationIds.CbRuntimeLogout, async ctx =>
        {
            await Prefetch(ctx);
            Anonymize();
            await Prefetch(ctx);
        }
        );
        yield return ("availability timeout", "availability timeout", null, async ctx =>
        {
            Invalidate(ctx, InAppContentBlockInvalidateMode.Eager);
            // a warm/fast response can resolve even within 1 ms; report the actual decision
            await Availability(ctx with { Ids = ctx.Ids.Take(1).ToList(), Deadline = TimeoutProbeDeadline });
        }
        );
        yield return ("anonymize lifecycle probe", "anonymize lifecycle probe", null, async ctx =>
        {
            await Prefetch(ctx);
            Anonymize();
            Log("Immediate post-anonymize prefetch");
            await Prefetch(ctx);
            await Task.Delay(LifecycleSettle);
            Log("Settled post-anonymize prefetch");
            await Prefetch(ctx);
        }
        );
        yield return ("identity switch", "identity switch", null, async ctx =>
        {
            Identify(FirstCustomerId);
            await Prefetch(ctx);
            Identify(SecondCustomerId);
            await Prefetch(ctx);
        }
        );
        yield return ("lazy invalidate", "lazy invalidate", null, async ctx =>
        {
            await Prefetch(ctx);
            Invalidate(ctx, InAppContentBlockInvalidateMode.Lazy);
            Log($"Pause {LazyInvalidatePause.TotalMilliseconds}ms without accessing content");
            await Task.Delay(LazyInvalidatePause);
            await Prefetch(ctx);
        }
        );
    }

    private async Task Run(string name, Func<Context, Task> run)
    {
        if (_running) return;
        var ids = (_ids.Text ?? "").Split(',', '\n').Select(id => id.Trim()).Where(id => id.Length > 0).Distinct().ToList();
        if (ids.Count == 0 || !double.TryParse(_deadline.Text, out var deadlineMs) || deadlineMs < 0)
        {
            Log("WARN: Enter at least one placeholder ID and a non-negative deadline in milliseconds.");
            return;
        }
        _running = true;
        _buttons.ForEach(button => button.IsEnabled = false);
        Log($"BEGIN {name} ids={string.Join(", ", ids)} deadline={deadlineMs}ms");
        try
        {
            if (!Bloomreach.BloomreachSDK.IsConfigured()) throw new InvalidOperationException("SDK is not configured");
            await run(new Context(name, ids, TimeSpan.FromMilliseconds(deadlineMs)));
            Log($"END {name}");
        }
        catch (Exception e)
        {
            Log($"FAILED {name}: {e.Message}");
        }
        finally
        {
            _running = false;
            _buttons.ForEach(button => button.IsEnabled = true);
        }
    }

    private async Task Prefetch(Context ctx) =>
        Log($"prefetch: {Format(await Bloomreach.BloomreachSDK.InAppContentBlocks.Prefetch(ctx.Ids))}");

    private async Task Availability(Context ctx)
    {
        foreach (var id in ctx.Ids)
        {
            var decision = await Bloomreach.BloomreachSDK.InAppContentBlocks.Availability(id, ctx.Deadline);
            var json = decision.Status == InAppContentBlockAvailabilityStatus.Resolved
                ? $"{{\"status\":\"resolved\",\"availability\":\"{decision.Availability?.ToString().ToLowerInvariant()}\"}}"
                : "{\"status\":\"timedOut\"}";
            Log($"availability({id}, {ctx.Deadline.TotalMilliseconds}ms): {json}");
        }
    }

    private void Invalidate(Context ctx, InAppContentBlockInvalidateMode mode)
    {
        Bloomreach.BloomreachSDK.InAppContentBlocks.Invalidate(ctx.Ids, $"example lab: {ctx.Name}", mode);
        Log($"invalidate({mode.ToString().ToLowerInvariant()}): accepted; reload completion is checked separately");
    }

    private void Mount(Context ctx)
    {
        _mounted.Clear();
        foreach (var id in ctx.Ids)
        {
            _mounted.Add(Text($"Placeholder: {id}"));
            _mounted.Add(ContentBlocksPage.Placeholder(id, $"cb_runtime_mounted_{id}"));
        }
        Log("Mount placeholders after prefetch; they load automatically on mount.");
    }

    private void Anonymize()
    {
        Log("anonymize");
        Bloomreach.BloomreachSDK.Anonymize();
        ExampleSdk.CustomerIds = new Dictionary<string, string>();
    }

    private void Identify(string registered)
    {
        Log($"identify registered={registered}");
        ExampleSdk.CustomerIds = new Dictionary<string, string> { { "registered", registered } };
        CustomerTokenStorage.INSTANCE.SetCustomerIds(ExampleSdk.CustomerIds);
        var customer = new Customer(registered);
        if (ExampleSdk.IsStream)
        {
            customer.SdkAuthToken = LocalJwtTokenGenerator.GenerateToken(ExampleSdk.CustomerIds);
        }
        Bloomreach.BloomreachSDK.IdentifyCustomer(customer);
    }

    private static string Format(IDictionary<string, InAppContentBlockAvailability> availability) =>
        "{" + string.Join(",", availability.Select(pair => $"\"{pair.Key}\":\"{pair.Value.ToString().ToLowerInvariant()}\"")) + "}";

    private void Log(string message)
    {
        var line = $"{DateTime.UtcNow:yyyy-MM-ddTHH:mm:ss.fffZ} {message}";
        MemoryLogger.Info($"[Runtime ICB Lab] {message}");
        MainThread.BeginInvokeOnMainThread(() =>
        {
            _logLines.Add(line);
            if (_logLines.Count > MaxLogLines) _logLines.RemoveAt(0);
            _log.Text = string.Join("\n", _logLines);
        });
    }

    private static Label Text(string text, string? automationId = null) => new()
    {
        Text = text,
        AutomationId = automationId,
        FontSize = 14,
        TextColor = Theme.Black,
        Margin = new Thickness(0, 4)
    };

    private static Editor LabInput(string text, string automationId, Keyboard keyboard, bool multiline) => new()
    {
        Text = text,
        AutomationId = automationId,
        Keyboard = keyboard,
        AutoSize = multiline ? EditorAutoSizeOption.TextChanges : EditorAutoSizeOption.Disabled,
        FontSize = 14,
        TextColor = Theme.Black,
        BackgroundColor = Colors.Transparent,
        IsSpellCheckEnabled = false,
        IsTextPredictionEnabled = false
    };

    private static Border Box(View input) => new()
    {
        Stroke = Color.FromArgb("#AAAAAA"),
        StrokeThickness = 1,
        StrokeShape = new Rectangle(),
        Padding = new Thickness(8, 0),
        Margin = new Thickness(0, 8),
        Content = input
    };
}
