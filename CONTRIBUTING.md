# Mitwirken

speak-IT ist eine Windows-Preview. Beiträge sollen Installation, Offline-Transkription,
Bedienbarkeit, Sicherheit oder Wartbarkeit verbessern.

## Pull Requests

Beschreibe Änderung, Grund, Testweg und mögliche Auswirkungen auf Datenschutz oder Datenfluss.
Halte Änderungen möglichst fokussiert und committe niemals API-Keys, Tokens, private Aufnahmen oder
vertrauliche Transkripte.

## Lokaler Build

```powershell
dotnet restore .\SpeakITWindows\SpeakITWindows.csproj
dotnet build .\SpeakITWindows\SpeakITWindows.csproj -c Release
```

Für einen vollständigen Installer ist Inno Setup 6 erforderlich:

```powershell
.\build-speak-IT-installer.ps1
```

