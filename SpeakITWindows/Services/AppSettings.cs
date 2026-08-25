namespace SpeakITWindows.Services;

public enum TranscriptionMode
{
    Offline,
    Online
}

public enum AutostartLaunchMode
{
    Window,
    Tray
}

public sealed class AppSettings
{
    public TranscriptionMode Mode { get; set; } = TranscriptionMode.Offline;
    public string OfflineModel { get; set; } = "small";
    public string OnlineModel { get; set; } = "gpt-4o-mini-transcribe";
    public string TranscriptionHotkey { get; set; } = "F7";
    public string ImproveHotkey { get; set; } = "F8";
    public string CalmHotkey { get; set; } = "F9";
    public string EmojiHotkey { get; set; } = "F10";
    public string CopyHotkey { get; set; } = "F11";
    public string SettingsHotkey { get; set; } = "F12";
    public string ScreenshotHotkey { get; set; } = "F6";
    public string ViewHotkey { get; set; } = "F5";
    public string ModeSwitchHotkey { get; set; } = "F4";
    public bool TrayModeEnabled { get; set; }
    public bool StartWithWindowsEnabled { get; set; }
    public AutostartLaunchMode AutostartLaunchMode { get; set; } = AutostartLaunchMode.Window;
    public bool VoiceCommandsEnabled { get; set; } = true;
    public bool AutomaticUpdateCheckEnabled { get; set; } = true;
    public DateTimeOffset? LastSuccessfulUpdateCheck { get; set; }
    public string LastSeenWhatsNewVersion { get; set; } = string.Empty;
    public bool AutoPasteEnabled { get; set; }
    public bool AutoArchiveEnabled { get; set; }
    public bool AutomaticOcrEnabled { get; set; }
    public bool LocalCleanupEnabled { get; set; }
    public string CustomDictionary { get; set; } = string.Empty;
    public string ApplicationProfiles { get; set; } = string.Empty;
    public bool CompactViewEnabled { get; set; }
    public bool CompactBarCollapsed { get; set; }
    public double? CompactLeft { get; set; }
    public double? CompactTop { get; set; }
}
