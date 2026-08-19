# speak-IT für Windows – vollständige Anleitung

Diese Anleitung gilt für speak-IT 0.7.0 unter Windows 10/11 x64.

## 1. Installation und Update

Starte `speak-IT-Setup.exe` mit einem Windows-Benutzerkonto, das Installationen erlauben darf. Das
Setup installiert die App standardmäßig unter `C:\Program Files\speak-IT` und kann eine
Desktop-Verknüpfung anlegen.

Vor der Installation wird die Microsoft Visual C++ v14 x64 Runtime geprüft. Fehlt sie, zeigt das
Setup eine Erklärung und fragt vor Download und Installation nach. Der Download erfolgt über den
offiziellen Microsoft-Permalink und die Authenticode-Signatur des Pakets wird geprüft. Die .NET-
Laufzeit ist bereits im App-Paket enthalten.

Bei einem Update erkennt der Installer vorhandene Dateien in `%LocalAppData%\speak-IT` sowie im
alten Ordner `%LocalAppData%\speake-it`. Du kannst entscheiden, ob Shortcuts, App-Einstellungen und
der mit DPAPI verschlüsselte API-Key übernommen werden. Bei **Nein** werden nur `settings.json` und
`credentials.dat` entfernt. Bereits geladene Modelle bleiben erhalten.

Da Version 0.6.0 noch nicht code-signiert ist, kann Windows SmartScreen warnen. Prüfe Herkunft und
Hash des Downloads. Eine Warnung bedeutet bei einem unsignierten Eigenbau nicht automatisch, dass
Schadsoftware gefunden wurde.

## 2. Erster Offline-Start

Öffne speak-IT und wähle in den Einstellungen den lokalen Modus. Danach kannst du zwischen mehreren
mehrsprachigen Whisper-Modellen wählen:

- **Tiny (75 MB):** sehr schnell, für einfache Diktate
- **Base (142 MB):** schnell mit besserer Erkennung
- **Small (466 MB):** empfohlene Voreinstellung für Deutsch
- **Medium (ca. 1,5 GB):** genauer, benötigt deutlich mehr RAM und Rechenzeit
- **Large v3 Turbo (ca. 1,6 GB):** höchste angebotene Qualität für leistungsstarke PCs

Klicke auf den Downloadknopf für das ausgewählte Modell. Große Modelle werden erst nach einer
zusätzlichen Bestätigung geladen. Jedes Modell erhält eine eigene Datei unter
`%LocalAppData%\speak-IT\models`, sodass mehrere Varianten parallel installiert bleiben und später
ohne neuen Download gewechselt werden können.

Nach dem Download funktionieren Aufnahme und Transkription offline. Für den Modell-Download selbst
und für spätere Online-KI-Funktionen wird weiterhin Internet benötigt.

## 3. Aufnahme und Arbeitsmodi

Die App bietet vier getrennte Arbeitsmodi:

- **speak-IT** transkribiert das Gesprochene unverändert.
- **speak-IT+** verbessert Struktur, Grammatik und Lesbarkeit.
- **speak-IT $%&!** formuliert emotional Gesprochenes ruhig und sachlich um.
- **speak-IT :)** ergänzt passende Emojis.

Jeder Modus besitzt einen eigenen globalen Hotkey. Drücke ihn einmal zum Starten und erneut zum
Beenden der Aufnahme. Nach dem Beenden wird die Audiodatei transkribiert und – abhängig vom Modus –
weiterverarbeitet.

Der erste Modus kann vollständig offline arbeiten. Die drei umformulierenden Modi benötigen derzeit
einen OpenAI API-Key und Internetzugang, weil der transkribierte Text an die OpenAI API gesendet wird.

## 4. Hotkeys konfigurieren

Öffne die Einstellungen über die App oder den dafür belegten Hotkey. Für jede Aktion wird genau eine
Kombination aus `Strg` und einer weiteren Taste vergeben:

- vier Aufnahme-/Arbeitsmodi
- Ergebnis kopieren
- Screenshot aufnehmen
- Einstellungen öffnen
- Ansicht wechseln

Beispiel: `Strg+A` für Aufnahme, `Strg+S` für Screenshot und `Strg+C` für Kopieren. Vermeide
Doppelbelegungen und Kombinationen, die eine häufig genutzte Anwendung bereits global abfängt. Nach
dem Speichern werden die globalen Hotkeys neu registriert.

## 5. Screenshot und Text getrennt verwenden

1. Transkribiere zuerst deine Sprachnachricht.
2. Drücke den Screenshot-Hotkey. Der Bildschirm wird von einer Auswahlsebene überlagert.
3. Ziehe mit gedrückter linker Maustaste das gewünschte Rechteck auf. Mit `Esc` brichst du ab.
4. Der transkribierte Text bleibt sofort in der Zwischenablage. Der Screenshot erscheint mit einer
   Vorschau innerhalb von speak-IT.
5. Klicke **Screenshot kopieren**, wenn du anschließend das Bild in die Zwischenablage übernehmen
   möchtest. Mit **Entfernen** verwirfst du nur den bereitliegenden Screenshot.

Der allgemeine Kopier-Hotkey kopiert vorrangig den Text und überschreibt ihn nicht mit dem
bereitliegenden Screenshot. Wenn kein Text vorhanden ist, kopiert derselbe Hotkey den Screenshot.
Damit ist jederzeit eindeutig, welcher Inhalt gerade in die Zwischenablage geschrieben wird.

## 6. Online-Transkription einrichten

Trage in den Einstellungen deinen eigenen OpenAI API-Key ein und wähle das gewünschte
Transkriptionsmodell. Unterstützt werden `gpt-4o-mini-transcribe` und `gpt-4o-transcribe`. Der Key
wird mit Windows DPAPI für das aktuell angemeldete Benutzerkonto verschlüsselt. Er ist dadurch nicht
auf andere Benutzerkonten oder Computer übertragbar.

Bei Online-Transkription wird die Aufnahme direkt an OpenAI übertragen. Bei den drei Textmodi wird
zusätzlich der erkannte Text zur Überarbeitung übertragen. Kosten, API-Zugriff und Datenverarbeitung
liegen beim verwendeten OpenAI-Konto.

## 7. Tray-Modus

Aktiviere **Tray-Modus** in den Einstellungen, wenn speak-IT beim Minimieren oder Schließen in den
Windows-Infobereich wechseln soll. Die globalen Hotkeys bleiben aktiv. Ein Doppelklick auf das
Tray-Symbol öffnet das Hauptfenster. Das Kontextmenü ermöglicht Aufnahme, Moduswahl, Öffnen und
vollständiges Beenden.

## 8. Leistenansicht und Ansichtswechsel

Für eine dauerhaft sichtbare, platzsparende Bedienung besitzt speak-IT eine einzeilige
Leistenansicht. Sie zeigt Status, Aufnahme, Kopieren, Screenshot, Einstellungen und den
Ansichtswechsel. Die Leiste bleibt im Vordergrund und kann an der freien Fläche mit gedrückter linker
Maustaste an eine beliebige Position gezogen werden. Position und aktive Leistenansicht werden
gespeichert.

Der frei belegbare Ansichts-Hotkey wechselt bei eingeschaltetem Tray-Modus in dieser Reihenfolge:
**Großansicht → Leistenansicht → Tray → Großansicht**. Ist der Tray-Modus ausgeschaltet, wechselt er
nur zwischen Groß- und Leistenansicht. Standardmäßig ist `Strg+F5` belegt.

## 9. Lokale Daten und Deinstallation

Benutzerdaten liegen unter `%LocalAppData%\speak-IT`:

```text
settings.json                 App-Einstellungen und Hotkeys
credentials.dat              mit DPAPI verschlüsselter API-Key
models\ggml-*.bin             installierte lokale Whisper-Modelle
```

Die normale Deinstallation entfernt das installierte Programm. Persönliche Daten und das große
Offline-Modell können für eine spätere Installation erhalten bleiben. Wer alles löschen möchte,
kann den genannten Ordner nach der Deinstallation manuell entfernen.

## 10. Fehlerbehebung

### Hotkey reagiert nicht

Speichere eine andere `Strg+Taste`-Kombination. Eine andere Anwendung kann die Kombination bereits
global reserviert haben. Starte speak-IT anschließend neu.

### Mikrofon oder Aufnahme funktioniert nicht

Prüfe unter **Windows-Einstellungen → Datenschutz und Sicherheit → Mikrofon**, ob Desktop-Apps auf
das Mikrofon zugreifen dürfen. Kontrolliere außerdem das Standard-Eingabegerät.

### Lokale Transkription meldet eine fehlende native Bibliothek

Installiere die aktuelle Setup-Version erneut. Das App-Paket muss die x64-Whisper-Runtime enthalten.
Prüfe auch, ob ein Virenscanner einzelne DLL-Dateien isoliert hat.

### Modelldownload schlägt fehl

Beende eine eventuell parallel laufende speak-IT-Instanz, prüfe freien Speicher und Internetzugang
und starte den Download erneut. Das fertige Modell wird erst nach erfolgreichem Download verwendet.

### Online-Transkription schlägt fehl

Prüfe API-Key, Internetzugang, Modellzugriff und Abrechnung im eigenen OpenAI-Konto. Offlinebetrieb
ist davon unabhängig.

### Screenshot wird nicht wie erwartet eingefügt

Die Zwischenablage enthält Text und Bild als Alternativen. Die Zielanwendung entscheidet, welches
Format sie einfügt. Teste das Bild beispielsweise in Paint und den Text in Editor/Notepad.

## 10. Aus dem Quellcode bauen

Benötigt werden Windows 10/11 x64, das .NET 10 SDK und optional Inno Setup 6.

```powershell
git clone https://github.com/stuckwave/speak-IT.git
cd speak-IT
dotnet restore .\SpeakITWindows\SpeakITWindows.csproj
dotnet build .\SpeakITWindows\SpeakITWindows.csproj -c Release
```

App starten:

```powershell
.\build-speak-IT.ps1 -Run
```

Self-contained x64-Paket erstellen:

```powershell
.\build-speak-IT.ps1 -Publish
```

Grafischen Installer erstellen:

```powershell
.\build-speak-IT-installer.ps1
```

Der Installer liegt danach unter `artifacts\speak-IT-Setup.exe`. Vor einer öffentlichen,
vertrauenswürdigen Verteilung sollte die EXE mit einem Code-Signing-Zertifikat signiert werden.
