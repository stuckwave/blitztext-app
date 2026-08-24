namespace SpeakITWindows.Services;

public static class WhatsNewService
{
    public static bool ShouldShow(string version, string? lastSeenVersion, bool force) =>
        force || !string.Equals(version, lastSeenVersion, StringComparison.OrdinalIgnoreCase);

    public static IReadOnlyList<string> GetItems(string version) => version switch
    {
        "0.9.3" =>
        [
            "Neue Updates werden in einem eigenen Hinweisfenster angekündigt und können auf später verschoben werden.",
            "Beim Aktualisieren kannst du zwischen reinem Download mit frei wählbarem Speicherort und direkter Installation wählen.",
            "Jeder heruntergeladene Installer wird weiterhin vor der Verwendung mit SHA-256 geprüft.",
            "Nach einer Neuinstallation oder einem Versionswechsel zeigt speak-IT die wichtigsten Neuerungen automatisch an."
        ],
        _ => ["Diese Version enthält Verbesserungen an Bedienung, Stabilität und Dokumentation."]
    };
}
