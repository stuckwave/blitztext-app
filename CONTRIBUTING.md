# Mitwirken

speak-IT ist eine Windows-Preview. Beiträge sollen Installation, Offline-Transkription,
Bedienbarkeit, Sicherheit oder Wartbarkeit verbessern.

## Pull Requests

Beschreibe Änderung, Grund, Testweg und mögliche Auswirkungen auf Datenschutz oder Datenfluss.
Halte Änderungen möglichst fokussiert und committe niemals API-Keys, Tokens, private Aufnahmen oder
vertrauliche Transkripte.

## Hilfe und Dokumentation

`docs/windows-anleitung.md` ist die verbindliche Quelle für die vollständige Anleitung und wird
beim Build direkt als In-App-Hilfe eingebettet. Jede Änderung an Funktionen, Oberfläche,
Einstellungen, Installation, Datenschutz, Datenfluss oder Fehlerbehebung muss diese Datei im selben
Pull Request erweitern oder korrigieren. Es darf keine getrennte Kopie des Hilfetextes angelegt
werden.

Prüfe nach einer Änderung mindestens:

- Ist der neue oder geänderte Ablauf vollständig beschrieben?
- Sind Schaltflächen, Hotkeys, Voraussetzungen und mögliche Fehlermeldungen aktuell?
- Sind Offline-/Onlineverhalten, gespeicherte Daten und Datenschutzfolgen korrekt erklärt?
- Öffnet sich das betroffene Kapitel in der integrierten Hilfe und ist es über die Suche auffindbar?

## Lokaler Build

```powershell
dotnet restore .\SpeakITWindows\SpeakITWindows.csproj
dotnet build .\SpeakITWindows\SpeakITWindows.csproj -c Release
dotnet run --project .\SpeakITWindows.SmokeTests\SpeakITWindows.SmokeTests.csproj -c Release
```

Für einen vollständigen Installer ist Inno Setup 6 erforderlich:

```powershell
.\build-speak-IT-installer.ps1
```

