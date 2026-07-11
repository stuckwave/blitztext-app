# Einrichtung

## Windows

Für Installation, Bedienung, Offline-/Onlinebetrieb, Updates, Hotkeys, Screenshots, Build und
Fehlerbehebung siehe die [vollständige Windows-Anleitung](windows-anleitung.md).

Kurzfassung für Entwickler:

```powershell
git clone https://github.com/stuckwave/blitztext-app.git
cd blitztext-app
dotnet build .\SpeakITWindows\SpeakITWindows.csproj
.\build-speak-IT.ps1 -Run
```

## macOS

Voraussetzungen sind macOS 14 oder neuer, Xcode 16 mit Command Line Tools und XcodeGen.

```bash
brew install xcodegen
git clone https://github.com/stuckwave/blitztext-app.git
cd blitztext-app
./build.sh --debug
./build.sh --run
```

Für Online-Workflows wird ein eigener OpenAI API-Key benötigt. Für lokale Transkription wird ein
kompatibles WhisperKit/CoreML-Modell benötigt; Details stehen in [local-models.md](local-models.md).
Die macOS-App benötigt Mikrofonzugriff und für automatisches Einfügen die Bedienungshilfen-
Berechtigung. API-Keys dürfen nie in Repository, Issues, Logs oder Screenshots veröffentlicht werden.
