using Bloomreach;
using ExampleApp.Controls;
using ExampleApp.Services;
using Microsoft.Maui.Controls.Shapes;

namespace ExampleApp.Pages;

/// <summary>Flush mode, flush period and log level at runtime, in three sub-tabs.</summary>
public class FlushingPage : TabPage
{
    private readonly Label _flushMode = Text("", AutomationIds.CurrentFlushMode);
    private readonly Label _flushPeriod = Text("", AutomationIds.CurrentFlushPeriod);
    private readonly Label _logLevel = Text("", AutomationIds.CurrentLogLevel);
    private readonly ContentView _panel = new();
    private readonly View[] _panels;

    public FlushingPage() : base("Flushing")
    {
        _panels = new View[]
        {
            new ExponeaContainer("Flush Mode").With(
                new ExponeaButton("Get Flush Mode", LoadFlushMode, ExponeaButtonStyle.Secondary, compact: true, automationId: AutomationIds.GetFlushMode),
                StatusBox(_flushMode),
                Row(FlushModeButton("IMMEDIATE", AutomationIds.FlushModeImmediate, FlushMode.Immediate),
                    FlushModeButton("PERIOD", AutomationIds.FlushModePeriod, FlushMode.Period)),
                Row(FlushModeButton("APP_CLOSE", AutomationIds.FlushModeAppClose, FlushMode.AppClose),
                    FlushModeButton("MANUAL", AutomationIds.FlushModeManual, FlushMode.Manual))),
            new ExponeaContainer("Flush Period").With(
                new ExponeaButton("Get Flush Period", LoadFlushPeriod, ExponeaButtonStyle.Secondary, compact: true, automationId: AutomationIds.GetFlushPeriod),
                StatusBox(_flushPeriod),
                Row(FlushPeriodButton("30 seconds", AutomationIds.FlushPeriod30, 30),
                    FlushPeriodButton("60 seconds", AutomationIds.FlushPeriod60, 60)),
                new ExponeaButton("Flush Data", Flush, compact: true, automationId: AutomationIds.FlushData)),
            new ExponeaContainer("Log Level").With(
                new ExponeaButton("Get Log Level", LoadLogLevel, ExponeaButtonStyle.Secondary, compact: true, automationId: AutomationIds.GetLogLevel),
                StatusBox(_logLevel),
                LogLevelButton("OFF", AutomationIds.LogOff, LogLevel.Off),
                LogLevelButton("ERROR", AutomationIds.LogError, LogLevel.Error),
                LogLevelButton("WARN", AutomationIds.LogWarn, LogLevel.Warn),
                LogLevelButton("INFO", AutomationIds.LogInfo, LogLevel.Info),
                LogLevelButton("DEBUG", AutomationIds.LogDebug, LogLevel.Debug),
                LogLevelButton("VERBOSE", AutomationIds.LogVerbose, LogLevel.Verbose))
        };
        var tabs = new SubTabs(new[]
        {
            new SegmentOption("Flush Mode", AutomationIds.TabFlushMode),
            new SegmentOption("Flush Period", AutomationIds.TabFlushPeriod),
            new SegmentOption("Log Level", AutomationIds.TabLogLevel)
        });
        tabs.SelectedChanged += index => _panel.Content = _panels[index];
        _panel.Content = _panels[0];
        Body = Column(10, tabs, _panel);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (!Bloomreach.BloomreachSDK.IsConfigured()) return;
        LoadFlushMode();
        LoadFlushPeriod();
        LoadLogLevel();
    }

    private static Border StatusBox(Label label) => new()
    {
        Stroke = Theme.BoxBorder,
        StrokeThickness = 1,
        StrokeShape = new Rectangle(),
        Padding = new Thickness(5),
        Margin = new Thickness(5, 10),
        Content = label
    };

    private void LoadFlushMode() => _flushMode.Text = $"Current mode: {ModeName(Bloomreach.BloomreachSDK.GetFlushMode())}";

    private void LoadFlushPeriod()
    {
        var period = Bloomreach.BloomreachSDK.GetFlushPeriod();
        _flushPeriod.Text = $"Current period: {(period > TimeSpan.Zero ? $"{period.TotalSeconds} seconds" : "Manual")}";
    }

    private void LoadLogLevel() => _logLevel.Text = $"Current log level: {LevelName(Bloomreach.BloomreachSDK.GetLogLevel())}";

    private ExponeaButton FlushModeButton(string text, string automationId, FlushMode mode) =>
        new(text, () =>
        {
            Bloomreach.BloomreachSDK.SetFlushMode(mode);
            LoadFlushMode();
            ShowSnackbar($"Flush Mode -> {ModeName(mode)}");
        }, compact: true, automationId: automationId);

    private ExponeaButton FlushPeriodButton(string text, string automationId, int seconds) =>
        new(text, () =>
        {
            Bloomreach.BloomreachSDK.SetFlushPeriod(TimeSpan.FromSeconds(seconds));
            LoadFlushPeriod();
            ShowSnackbar($"Flush period -> {seconds} second");
        }, compact: true, automationId: automationId);

    private ExponeaButton LogLevelButton(string text, string automationId, LogLevel level) =>
        new(text, () =>
        {
            Bloomreach.BloomreachSDK.SetLogLevel(level);
            LoadLogLevel();
            ShowSnackbar($"Log level -> {LevelName(level)}");
        }, compact: true, automationId: automationId);

    private async Task Flush()
    {
        if (await Bloomreach.BloomreachSDK.FlushData())
        {
            ShowSnackbar("Data flushed successfully");
        }
        else
        {
            await DisplayAlertAsync("Error", "Failed to flush data: see the logs", "OK");
        }
    }

    private static string ModeName(FlushMode mode) => mode switch
    {
        FlushMode.Immediate => "IMMEDIATE",
        FlushMode.Period => "PERIOD",
        FlushMode.AppClose => "APP_CLOSE",
        FlushMode.Manual => "MANUAL",
        _ => mode.ToString().ToUpperInvariant()
    };

    private static string LevelName(LogLevel level) => level == LogLevel.Warn ? "WARN" : level.ToString().ToUpperInvariant();
}
