using System.Globalization;
using System.IO;

namespace StudentSiteBuilder.App.Services;

/// <summary>
/// Simple timestamped file logger. Writes to
/// <c>%LOCALAPPDATA%\StudentSiteBuilder\logs\app.log</c>. Logging never throws to the caller: if the
/// log cannot be written the failure is swallowed so logging can be added to catch blocks safely.
/// </summary>
public static class Logger
{
    private static readonly object WriteLock = new();

    /// <summary>Absolute path to the folder that holds the log file.</summary>
    public static string LogFolder { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "StudentSiteBuilder",
        "logs");

    /// <summary>Absolute path to the log file the app writes to.</summary>
    public static string LogFilePath { get; } = Path.Combine(LogFolder, "app.log");

    /// <summary>Writes an informational entry.</summary>
    public static void Info(string message) => Write("INFO", message, null);

    /// <summary>Writes a warning entry.</summary>
    public static void Warn(string message) => Write("WARN", message, null);

    /// <summary>Writes an error entry, including the exception message and stack trace when supplied.</summary>
    public static void Error(string message, Exception? exception = null) => Write("ERROR", message, exception);

    private static void Write(string level, string message, Exception? exception)
    {
        try
        {
            lock (WriteLock)
            {
                Directory.CreateDirectory(LogFolder);
                string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                string line = $"[{timestamp}] {level} {message}";
                if (exception is not null)
                {
                    line += Environment.NewLine + exception;
                }

                File.AppendAllText(LogFilePath, line + Environment.NewLine);
            }
        }
        catch
        {
            // Logging must never interrupt the app. If the log cannot be written, continue silently.
        }
    }
}
