using Microsoft.Win32;

namespace SpeakITWindows.Services;

public sealed class AutostartService
{
    private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "speak-IT";

    public bool IsEnabled
    {
        get
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: false);
            var configuredCommand = key?.GetValue(ValueName)?.ToString();
            return string.Equals(configuredCommand, StartupCommand, StringComparison.OrdinalIgnoreCase);
        }
    }

    public void SetEnabled(bool enabled)
    {
        using var key = Registry.CurrentUser.CreateSubKey(RunKeyPath, writable: true)
            ?? throw new InvalidOperationException("Der Windows-Autostart konnte nicht geöffnet werden.");

        if (enabled) key.SetValue(ValueName, StartupCommand, RegistryValueKind.String);
        else key.DeleteValue(ValueName, throwOnMissingValue: false);
    }

    private static string StartupCommand
    {
        get
        {
            var executable = Environment.ProcessPath;
            if (string.IsNullOrWhiteSpace(executable))
                throw new InvalidOperationException("Der Pfad zu speak-IT konnte nicht ermittelt werden.");
            return $"\"{executable}\"";
        }
    }
}
