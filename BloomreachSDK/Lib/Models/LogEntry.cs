namespace Bloomreach
{
    /// <summary>A log entry produced by the native Bloomreach SDK.</summary>
    public class LogEntry
    {
        public LogLevel Level { get; set; }

        /// <summary>
        /// The log message. On iOS this is the full formatted line, including time, level and source location.
        /// </summary>
        public string Message { get; set; } = "";

        /// <summary>Stack trace of the related exception, if any (Android only).</summary>
        public string? Throwable { get; set; }
    }
}
