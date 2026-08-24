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
            return IsCommandForCurrentExecutable(configuredCommand);
        }
    }

    public AutostartLaunchMode ConfiguredLaunchMode
    {
        get
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: false);
            var configuredCommand = key?.GetValue(ValueName)?.ToString();
            return configuredCommand?.Contains("--start-in-tray", StringComparison.OrdinalIgnoreCase) == true
                ? AutostartLaunchMode.Tray
                : AutostartLaunchMode.Window;
        }
    }

    public void SetEnabled(bool enabled, AutostartLaunchMode launchMode = AutostartLaunchMode.Window)
    {
        using var key = Registry.CurrentUser.CreateSubKey(RunKeyPath, writable: true)
            ?? throw new InvalidOperationException("Der Windows-Autostart konnte nicht geöffnet werden.");

        if (enabled) key.SetValue(ValueName, BuildStartupCommand(CurrentExecutable, launchMode), RegistryValueKind.String);
        else key.DeleteValue(ValueName, throwOnMissingValue: false);
    }

    public static string BuildStartupCommand(string executable, AutostartLaunchMode launchMode) =>
        $"\"{executable}\"{(launchMode == AutostartLaunchMode.Tray ? " --start-in-tray" : string.Empty)}";

    private static string CurrentExecutable
    {
        get
        {
            var executable = Environment.ProcessPath;
            if (string.IsNullOrWhiteSpace(executable))
                throw new InvalidOperationException("Der Pfad zu speak-IT konnte nicht ermittelt werden.");
            return executable;
        }
    }

    private static bool IsCommandForCurrentExecutable(string? command) =>
        string.Equals(command, BuildStartupCommand(CurrentExecutable, AutostartLaunchMode.Window), StringComparison.OrdinalIgnoreCase) ||
        string.Equals(command, BuildStartupCommand(CurrentExecutable, AutostartLaunchMode.Tray), StringComparison.OrdinalIgnoreCase);
}
