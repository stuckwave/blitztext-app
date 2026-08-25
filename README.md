# speak-IT 0.9.6

**speak-IT** ist eine native Windows-App für Sprache-zu-Text, Textüberarbeitung und kombinierte
Text-/Screenshot-Workflows. Die Transkription kann vollständig lokal mit Whisper.net erfolgen oder
optional über die OpenAI API. Globale, frei belegbare Hotkeys und ein Tray-Modus halten die App im
Hintergrund griffbereit.

speak-IT ist eine App von [www.central-ai.de](https://www.central-ai.de).

> Aktueller Status: Windows-x64-Preview, noch nicht code-signiert. Windows SmartScreen kann deshalb
> beim Start des Installers warnen.

## Funktionen

> **Kurz gesagt:** Diktieren, Medien transkribieren und Screenshots erfassen – wahlweise vollständig
> offline oder mit optionalen Online-Funktionen. Ergebnisse lassen sich direkt weiterverwenden oder
> verschlüsselt archivieren.

### Sprache und Text

- **Lokale Transkription:** Whisper.net/whisper.cpp mit Tiny, Base, Small, Medium oder Large v3 Turbo
- **Optionale Online-Transkription:** `gpt-4o-mini-transcribe` oder `gpt-4o-transcribe`
- **Vier Arbeitsmodi:** Transkription, Textverbesserung, sachliche Umformulierung und Emojis
- **Besprechungen:** optionale Online-Sprecherzuordnung für Gesprächsaufzeichnungen
- **Bessere Ergebnisse:** eigenes Wörterbuch, lokale Grundbereinigung und deutsche Sprachbefehle

### Screenshots, Medien und Archiv

- **Screenshot per Hotkey:** frei aufziehbarer Bildbereich mit Vorschau in speak-IT
- **Offline-OCR:** deutsche und englische Texterkennung aus Screenshots mit Tesseract
- **Medienimport:** Audio- und Videodateien über Windows Media Foundation transkribieren
- **Getrennte Zwischenablage:** Transkript als Text, Screenshot bei Bedarf separat kopieren
- **Lokales Archiv:** Texte und Screenshots mit Windows DPAPI verschlüsselt speichern

### Bedienung und Windows-Integration

- **Frei belegbare Hotkeys:** immer `Strg + eine weitere Taste`
- **Einzelinstanz-Schutz:** ein erneuter Start öffnet die bereits laufende App, damit Hotkeys nicht
  durch eine zweite Tray-Instanz blockiert werden
- **Direktes Einfügen:** Transkripte optional an das zuvor aktive Programm senden; App-Profile
  steuern Modus und Verhalten; das Zielfenster wird vor `Strg+V` geprüft aktiviert
- **Drei Ansichten:** vollständiges Hauptfenster, frei positionierbare Vordergrundleiste und Tray
- **Schneller Modellwechsel:** per Hotkey oder Schalter zwischen lokalem und API-Modell wechseln
- **Windows-Autostart:** im Installer oder später in den Einstellungen aktivierbar; wahlweise mit
  geöffnetem Hauptfenster oder ausgeblendet im Tray
- **Sichtbare Version:** die installierte Versionsnummer steht direkt im Titel des Hauptfensters
- **Übersichtliche Oberfläche:** vollständige Startansicht ohne äußeren Scrollbalken sowie
  durchsuchbare Hilfe über `F1`, Hauptfenster, Leiste und Tray-Menü
- **Neuerungen auf einen Blick:** nach Installation oder Versionswechsel erscheint einmalig ein
  Fenster mit den wichtigsten Änderungen

### Offlinebetrieb, Datenschutz und Sicherheit

- **Offline nutzbar:** lokale Transkription und OCR funktionieren ohne Internetverbindung
- **Geschützte Zugangsdaten:** OpenAI API-Key wird mit Windows DPAPI verschlüsselt gespeichert
- **Kontrollierte Online-Nutzung:** Online-Funktionen werden nur mit eigenem API-Key verwendet
- **Geprüfte Updates:** Hinweisfenster mit „Jetzt“ oder „Später“, Auswahl zwischen reinem Download
  und sofortiger Installation sowie SHA-256-Prüfung des Installers; sichtbarer Zeitpunkt der letzten
  erfolgreichen Prüfung und Diagnoseprotokoll für automatische Startprüfungen
- **Robuste Update-Dateien:** eindeutige temporäre Downloads verhindern Sperrkonflikte mit früheren
  oder noch geöffneten Installer-Dateien

### Installation, Modelle und Updates

- **Geführte Installation:** grafischer Assistent mit Prüfung der Visual-C++-Laufzeit
- **Whisper-Verwaltung:** hardwarebasierte Empfehlung, mehrere installierbare Modelle und einfaches
  Entfernen nicht mehr benötigter Varianten
- **Einstellungsübernahme:** vorhandene Hotkeys, Einstellungen und API-Zugangsdaten können bei einem
  Update übernommen werden
- **Aktualisierung:** automatische oder manuelle Suche nach neuen GitHub-Releases

## Installation

1. Lade `speak-IT-Setup.exe` aus dem neuesten GitHub Release herunter.
2. Starte den Installer. Bestätige gegebenenfalls die SmartScreen-Abfrage über **Weitere
   Informationen → Trotzdem ausführen**.
3. Fehlt die Microsoft Visual C++ x64 Runtime, erklärt der Installer den Bedarf und lädt sie erst
   nach deiner Zustimmung von Microsoft herunter.
4. Bei einer vorhandenen Installation fragt das Setup, ob Hotkeys, Einstellungen und der
   verschlüsselte API-Key übernommen werden sollen. Offline-Modelle bleiben in beiden Fällen erhalten.
5. Starte speak-IT und wähle in den Einstellungen ein mehrsprachiges Whisper-Modell. Small
   (etwa 466 MB) ist die empfohlene Voreinstellung für Deutsch.

Danach funktioniert die normale Offline-Transkription ohne Internetverbindung und ohne API-Key.

## Typischer Ablauf

Die Tasten sind Beispiele und können in den Einstellungen geändert werden:

1. `Strg+A`: Aufnahme starten, sprechen und mit `Strg+A` beenden.
2. `Strg+S`: Screenshot-Auswahl öffnen und mit der Maus ein Rechteck aufziehen.
3. Der Text liegt in der Zwischenablage. Der Screenshot erscheint als Vorschau in speak-IT und kann
   dort mit **Screenshot kopieren** separat in die Zwischenablage übernommen werden.

Der allgemeine Kopier-Hotkey kopiert den Text. Ist kein Text vorhanden, kopiert er stattdessen den
bereitliegenden Screenshot.

Der Ansichts-Hotkey wechselt bei aktiviertem Tray-Modus zyklisch zwischen Großansicht,
Leistenansicht und Tray. Ohne Tray-Modus wechselt er zwischen Groß- und Leistenansicht. Die kompakte
Leiste kann an ihrer freien Fläche verschoben werden; Position und Leistenansicht bleiben für den
nächsten Start gespeichert. Über **◀** lässt sie sich auf Logo und Status reduzieren; ein Klick auf
diesen Minimalbalken öffnet wieder die vollständige Leiste. Auch dieser Zustand wird gespeichert.

Mit dem Modellwechsel-Hotkey – standardmäßig `Strg+F4` – oder der Schaltfläche **Lokal/API** in der
Leistenansicht kann direkt zwischen dem ausgewählten lokalen Whisper-Modell und dem ausgewählten
OpenAI-Transkriptionsmodell gewechselt werden. Die Auswahl wird sofort gespeichert.

Bei eingeschalteten Sprachbefehlen werden beispielsweise „Punkt“, „neuer Absatz“, „neuer
Listenpunkt“, „lösche letzten Satz“ und „lösche letztes Wort“ direkt lokal in Formatierung oder
Korrekturen umgewandelt.

## Onlinebetrieb

Online-Transkription und die drei KI-Textmodi benötigen einen eigenen OpenAI API-Key. Der Schlüssel
wird für das aktuelle Windows-Benutzerkonto verschlüsselt gespeichert und nicht in `settings.json`
geschrieben. Audio wird nur dann an OpenAI gesendet, wenn der Onlinemodus ausgewählt ist. Die
Textverbesserungsmodi senden den transkribierten Text an OpenAI.

## Entwicklung und Build

Voraussetzungen: Windows 10/11 x64, .NET 10 SDK und für den Installer Inno Setup 6.

```powershell
git clone https://github.com/stuckwave/speak-IT.git
cd speak-IT
dotnet build .\SpeakITWindows\SpeakITWindows.csproj
.\build-speak-IT.ps1 -Run
```

Automatische Funktionsprüfungen für Wörterbuch, lokale Textbereinigung, Anwendungsprofile,
Medienumwandlung, verschlüsseltes Archiv und Offline-OCR:

```powershell
dotnet run --project .\SpeakITWindows.SmokeTests\SpeakITWindows.SmokeTests.csproj -c Release
```

Self-contained Publish:

```powershell
.\build-speak-IT.ps1 -Publish
```

Installer erstellen:

```powershell
.\build-speak-IT-installer.ps1
```

Das Ergebnis liegt versionsbezogen unter `artifacts\speak-IT-Setup-<Version>.exe`; daneben wird eine
passende `.sha256`-Datei für sichere App-Updates erzeugt. Build-Ausgaben werden nicht versioniert;
Binärdownloads sollen über GitHub Releases bereitgestellt werden.

## Dokumentation

- [Vollständige Windows-Anleitung](docs/windows-anleitung.md)
- [Datenschutzhinweise](docs/privacy.md)
- [Lokale Modelle](docs/local-models.md)
- [Sicherheitsrichtlinie](SECURITY.md)
- [Mitwirken](CONTRIBUTING.md)
- [Hinweise zu Drittanbieter-Komponenten](THIRD_PARTY_NOTICES.md)

## Projektstruktur

```text
SpeakITWindows/              WPF-Anwendung und Windows-Dienste
installer/speak-IT.iss       Inno-Setup-Konfiguration
build-speak-IT.ps1           Windows-Build und Publish
build-speak-IT-installer.ps1 Installer-Build
docs/                        Anleitungen, Datenschutz und Projekthinweise
```

## Lizenz

Der Quellcode steht unter der MIT-Lizenz. Projektname, Logo und App-Symbole werden dadurch nicht
automatisch als Marken- oder Branding-Assets freigegeben. Siehe [LICENSE](LICENSE) und
[TRADEMARKS.md](TRADEMARKS.md).
