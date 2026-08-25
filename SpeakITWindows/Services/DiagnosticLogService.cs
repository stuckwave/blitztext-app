using System.IO;
using System.Text.Json;

namespace SpeakITWindows.Services;

public static class DiagnosticLogService
{
    private static readonly object Sync = new();
    private static readonly string DirectoryPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "speak-IT", "logs");
    private static readonly string LogPath = Path.Combine(DirectoryPath, "speak-IT.log");

    public static void Write(string eventName, object? details = null)
    {
        try
        {
            lock (Sync)
            {
                Directory.CreateDirectory(DirectoryPath);
                if (File.Exists(LogPath) && new FileInfo(LogPath).Length > 1_000_000)
                    File.Move(LogPath, Path.Combine(DirectoryPath, "speak-IT.previous.log"), true);

                var entry = JsonSerializer.Serialize(new
                {
                    TimestampUtc = DateTimeOffset.UtcNow,
                    Event = eventName,
                    Details = details
                });
                File.AppendAllText(LogPath, entry + Environment.NewLine);
            }
        }
        catch
        {
            // Diagnostics must never interrupt dictation.
        }
    }
}
