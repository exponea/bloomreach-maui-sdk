using System.Collections.ObjectModel;
using Bloomreach;

namespace ExampleApp.Services;

public record LogLine(DateTime Time, LogLevel Level, string Source, string Message)
{
    private static string Letter(LogLevel level) => level switch
    {
        LogLevel.Verbose => "V",
        LogLevel.Debug => "D",
        LogLevel.Info => "I",
        LogLevel.Warn => "W",
        LogLevel.Error => "E",
        _ => "?"
    };

    /// <summary>"HH:mm:ss.fff L/tag", like the other example apps' log viewers.</summary>
    public string Meta => $"{Time:HH:mm:ss.fff} {Letter(Level)}/{Source}";
}

/// <summary>
/// Keeps the last log lines of the example app and the native SDK (via <see cref="Bloomreach.BloomreachSDK.RegisterLoggerCallback"/>)
/// for the in-app log viewer.
/// </summary>
public static class MemoryLogger
{
    private const int MaxLines = 500;

    public static ObservableCollection<LogLine> Lines { get; } = new();

    public static void Start()
    {
        Bloomreach.BloomreachSDK.RegisterLoggerCallback(OnSdkLog);
    }

    public static void Info(string message) => Add(LogLevel.Info, "App", message);
    public static void Warn(string message) => Add(LogLevel.Warn, "App", message);
    public static void Error(string message) => Add(LogLevel.Error, "App", message);

    public static void Clear() => MainThread.BeginInvokeOnMainThread(Lines.Clear);

    private static void OnSdkLog(LogEntry entry) =>
        Add(entry.Level, "SDK", entry.Throwable == null ? entry.Message : $"{entry.Message}\n{entry.Throwable}");

    private static void Add(LogLevel level, string source, string message)
    {
        Console.WriteLine($"[{source}] {message}");
        var line = new LogLine(DateTime.Now, level, source, message);
        MainThread.BeginInvokeOnMainThread(() =>
        {
            Lines.Add(line);
            while (Lines.Count > MaxLines)
            {
                Lines.RemoveAt(0);
            }
        });
    }
}
