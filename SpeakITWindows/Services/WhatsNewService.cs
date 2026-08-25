namespace SpeakITWindows.Services;

public static class WhatsNewService
{
    public static bool ShouldShow(string version, string? lastSeenVersion, bool force) =>
        force || !string.Equals(version, lastSeenVersion, StringComparison.OrdinalIgnoreCase);

    public static IReadOnlyList<string> GetItems(string version) => version switch
    {
        "0.9.6" =>
        [
            "Die Leistenansicht lässt sich jetzt auf einen kleinen Balken mit Logo und aktuellem Status einklappen.",
            "Die eingeklappte Leiste bleibt frei positionierbar, immer im Vordergrund und merkt sich ihren Zustand.",
            "Die Außenecken der Leistenansicht werden jetzt auch auf Windows-Fensterebene sauber abgerundet.",
            "Automatische Updateprüfungen werden sichtbar bestätigt und mit Zeitpunkt in den Einstellungen gespeichert.",
            "Updatehinweise werden auch beim Start im Tray zuverlässig sichtbar geöffnet und die Release-Erkennung ist zusätzlich getestet."
        ],
        "0.9.5" =>
        [
            "speak-IT verhindert jetzt doppelte laufende Instanzen; ein erneuter Start öffnet die bereits aktive App.",
            "Globale Shortcuts werden dadurch nicht mehr von einer unbemerkten zweiten Tray-Instanz blockiert.",
            "Beim automatischen Einfügen wird das ursprüngliche Zielfenster geprüft in den Vordergrund gebracht, bevor Strg+V gesendet wird.",
            "Ein einzelner belegter Shortcut deaktiviert nicht mehr sämtliche anderen Hotkeys und wird verständlich angezeigt.",
            "Ein datensparsames lokales Diagnoseprotokoll unterstützt die Fehlersuche ohne Transkripte, Audio oder API-Schlüssel zu speichern."
        ],
        "0.9.4" =>
        [
            "Die Versionsnummer wird jetzt direkt im Titel des Hauptfensters angezeigt.",
            "Beim Windows-Autostart kannst du zwischen geöffnetem Hauptfenster und einem unauffälligen Start im Tray wählen.",
            "Die gewünschte Autostart-Darstellung lässt sich sowohl im Installer als auch später in den Einstellungen festlegen.",
            "Update-Downloads verwenden jetzt eindeutige temporäre Dateien und werden erst nach dem Schließen aller Dateizugriffe geprüft und freigegeben."
        ],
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
