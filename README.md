# speak-IT 0.7.4

**speak-IT** ist eine native Windows-App für Sprache-zu-Text, Textüberarbeitung und kombinierte
Text-/Screenshot-Workflows. Die Transkription kann vollständig lokal mit Whisper.net erfolgen oder
optional über die OpenAI API. Globale, frei belegbare Hotkeys und ein Tray-Modus halten die App im
Hintergrund griffbereit.

speak-IT ist eine App von [www.central-ai.de](https://www.central-ai.de).

> Aktueller Status: Windows-x64-Preview, noch nicht code-signiert. Windows SmartScreen kann deshalb
> beim Start des Installers warnen.

## Funktionen

- Offline-Transkription mit Whisper.net/whisper.cpp und frei wählbaren Modellen Tiny, Base, Small,
  Medium und Large v3 Turbo; installierte Modelle können offline gewechselt werden
- Optionale Online-Transkription mit `gpt-4o-mini-transcribe` oder `gpt-4o-transcribe`
- Vier Arbeitsmodi: reine Transkription, Textverbesserung, sachliche Umformulierung und Emojis
- Globale, frei belegbare Hotkeys im Format `Strg + eine Taste`
- Rechteckige Screenshot-Auswahl über einen eigenen Hotkey
- Transkript sofort als Text in der Zwischenablage; Screenshot separat mit Vorschau in der App
- Tray-Modus mit Schnellzugriff auf Aufnahme und Arbeitsmodi
- Kompakte, frei positionierbare Leistenansicht, die auf Wunsch immer über anderen Anwendungen liegt
- Eigener, frei belegbarer Ansichts-Hotkey für Großansicht, Leistenansicht und Tray
- Verschlüsselte lokale Speicherung des OpenAI API-Keys mit Windows DPAPI
- Grafischer Installationsassistent mit Prüfung der Visual-C++-Laufzeit
- Update-Abfrage zur Übernahme vorhandener Einstellungen, Hotkeys und API-Zugangsdaten
- Einheitliches dunkles speak-IT-Branding in Hauptfenster und Installationsassistent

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
nächsten Start gespeichert.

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

Self-contained Publish:

```powershell
.\build-speak-IT.ps1 -Publish
```

Installer erstellen:

```powershell
.\build-speak-IT-installer.ps1
```

Das Ergebnis liegt versionsbezogen unter `artifacts\speak-IT-Setup-<Version>.exe`. Build-Ausgaben werden nicht versioniert;
Binärdownloads sollen über GitHub Releases bereitgestellt werden.

## Dokumentation

- [Vollständige Windows-Anleitung](docs/windows-anleitung.md)
- [Datenschutzhinweise](docs/privacy.md)
- [Lokale Modelle](docs/local-models.md)
- [Sicherheitsrichtlinie](SECURITY.md)
- [Mitwirken](CONTRIBUTING.md)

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
