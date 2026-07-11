using System.IO;

namespace SpeakITWindows.Services;

public static class DataMigrationService
{
    public static void MigratePreviousName()
    {
        var local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var previous = Path.Combine(local, "speake-it");
        var current = Path.Combine(local, "speak-IT");
        if (!Directory.Exists(previous) || Directory.Exists(current)) return;
        try { Directory.Move(previous, current); } catch { /* Existing data remains usable after manual copy. */ }
    }
}
