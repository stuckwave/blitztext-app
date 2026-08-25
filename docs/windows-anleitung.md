# speak-IT für Windows – vollständige Anleitung

Diese Anleitung gilt für speak-IT 0.9.6 unter Windows 10/11 x64.

## 1. Installation und Update

Starte `speak-IT-Setup.exe` mit einem Windows-Benutzerkonto, das Installationen erlauben darf. Das
Setup installiert die App standardmäßig unter `C:\Program Files\speak-IT` und kann eine
Desktop-Verknüpfung anlegen.

Unter **Zusätzliche Optionen** kannst du festlegen, ob speak-IT automatisch bei deiner nächsten
Windows-Anmeldung starten soll. Diese Auswahl lässt sich später jederzeit in der App ändern.

Vor der Installation wird die Microsoft Visual C++ v14 x64 Runtime geprüft. Fehlt sie, zeigt das
Setup eine Erklärung und fragt vor Download und Installation nach. Der Download erfolgt über den
offiziellen Microsoft-Permalink und die Authenticode-Signatur des Pakets wird geprüft. Die .NET-
Laufzeit ist bereits im App-Paket enthalten.

Bei einem Update erkennt der Installer vorhandene Dateien in `%LocalAppData%\speak-IT` sowie im
alten Ordner `%LocalAppData%\speake-it`. Du kannst entscheiden, ob Shortcuts, App-Einstellungen und
der mit DPAPI verschlüsselte API-Key übernommen werden. Bei **Nein** werden nur `settings.json` und
`credentials.dat` entfernt. Bereits geladene Modelle bleiben erhalten.

Da speak-IT noch nicht code-signiert ist, kann Windows SmartScreen warnen. Prüfe Herkunft und
Hash des Downloads. Eine Warnung bedeutet bei einem unsignierten Eigenbau nicht automatisch, dass
Schadsoftware gefunden wurde.

## 2. Erster Offline-Start

Öffne speak-IT und wähle in den Einstellungen den lokalen Modus. Danach kannst du zwischen mehreren
mehrsprachigen Whisper-Modellen wählen:

Die Startansicht passt in das normale Programmfenster und wird ohne äußeren Scrollbalken vollständig
angezeigt. Direkt unter dem Header befinden sich **Hilfe**, **Leiste** und **Einstellungen**. Nur der
umfangreiche Einstellungsbereich besitzt innerhalb seiner eigenen Fläche einen Scrollbalken, wenn
nicht alle Optionen gleichzeitig in das Fenster passen.

Nach einer normalen Neuinstallation öffnet der Installer speak-IT mit dem Fenster **Neu in
speak-IT**. Es fasst die wichtigsten Änderungen der installierten Version zusammen. Mit **Los
geht's** oder dem Schließen des Fensters wird die Version als gelesen gespeichert. Bei normalen
weiteren Programmstarts erscheint das Fenster nicht erneut. Nach einem Versionswechsel wird es für
die neue Version einmalig wieder angezeigt. Wird speak-IT im Installer nicht sofort gestartet,
erscheint die Übersicht beim ersten späteren Start, sofern diese Version noch nicht als gelesen
gespeichert wurde.

- **Tiny (75 MB):** sehr schnell, für einfache Diktate
- **Base (142 MB):** schnell mit besserer Erkennung
- **Small (466 MB):** empfohlene Voreinstellung für Deutsch
- **Medium (ca. 1,5 GB):** genauer, benötigt deutlich mehr RAM und Rechenzeit
- **Large v3 Turbo (ca. 1,6 GB):** höchste angebotene Qualität für leistungsstarke PCs

Klicke auf den Downloadknopf für das ausgewählte Modell. Große Modelle werden erst nach einer
zusätzlichen Bestätigung geladen. Jedes Modell erhält eine eigene Datei unter
`%LocalAppData%\speak-IT\models`, sodass mehrere Varianten parallel installiert bleiben und später
ohne neuen Download gewechselt werden können.

Mit **Hardware prüfen** zeigt speak-IT den erkannten Arbeitsspeicher und die Anzahl logischer
Prozessoren an. **Empfehlung auswählen** wählt daraus ein sinnvolles Whisper-Modell. Installierte
Modelle werden zusammen mit ihrem Speicherbedarf aufgelistet und können mit **Modell entfernen**
nach einer Sicherheitsabfrage gelöscht werden.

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

### Sprachbefehle

In den Einstellungen können gesprochene Formatierungsbefehle aktiviert oder deaktiviert werden.
Die Verarbeitung findet nach der Transkription lokal statt. Unterstützt werden:

- `Punkt`, `Komma`, `Fragezeichen`, `Ausrufezeichen`, `Doppelpunkt` und `Semikolon`
- `neue Zeile` und `neuer Absatz`
- `Aufzählung beginnen`, `neuer Listenpunkt` und `Aufzählung beenden`
- `lösche letzten Satz` und `lösche letztes Wort`

Wer eines dieser Wörter wörtlich diktieren möchte, kann die Funktion vorübergehend ausschalten.

## 4. Hotkeys konfigurieren

Öffne die Einstellungen über die App oder den dafür belegten Hotkey. Für jede Aktion wird genau eine
Kombination aus `Strg` und einer weiteren Taste vergeben:

- vier Aufnahme-/Arbeitsmodi
- Ergebnis kopieren
- Screenshot aufnehmen
- Einstellungen öffnen
- Ansicht wechseln
- zwischen lokalem Whisper und API-Modell wechseln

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

speak-IT lässt pro Windows-Benutzerkonto nur eine laufende Instanz zu. Wird die App erneut über eine
Verknüpfung oder den Autostart geöffnet, erscheint das bereits laufende Hauptfenster. So kann keine
zweite, unbemerkte Tray-Instanz die globalen Hotkeys der ersten Instanz blockieren.

### Autostart mit Windows

Aktiviere in den Einstellungen **speak-IT automatisch mit Windows starten**. Wähle anschließend unter
**Darstellung beim Windows-Start**, ob speak-IT mit geöffnetem Hauptfenster oder ausgeblendet im Tray
starten soll. Dieselbe Auswahl steht bereits im Installationsassistenten zur Verfügung. Der Tray-Start
hält globale Shortcuts und Aufnahme im Hintergrund bereit, ohne beim Anmelden ein Fenster zu öffnen.
Die Funktion benötigt keine Administratorrechte und gilt nur für das aktuelle Windows-Benutzerkonto.
Nach dem Speichern bestätigt die Statuszeile die gewählte Startart.

Beim Ausschalten entfernt speak-IT seinen Autostart-Eintrag wieder. Auch eine normale
Deinstallation entfernt den Eintrag. Die Auswahl **im Tray starten** funktioniert unabhängig davon,
ob Fenster später beim Minimieren oder Schließen automatisch in den Tray wechseln sollen.

Die aktuell installierte Versionsnummer steht im Titel des Hauptfensters direkt hinter **speak-IT**.

## 8. Leistenansicht und Ansichtswechsel

Für eine dauerhaft sichtbare, platzsparende Bedienung besitzt speak-IT eine einzeilige
Leistenansicht. Sie zeigt Status, Aufnahme, Kopieren, Screenshot, Einstellungen und den
Ansichtswechsel. Die Leiste bleibt im Vordergrund und kann an der freien Fläche mit gedrückter linker
Maustaste an eine beliebige Position gezogen werden. Position und aktive Leistenansicht werden
gespeichert.

Der frei belegbare Ansichts-Hotkey wechselt bei eingeschaltetem Tray-Modus in dieser Reihenfolge:
**Großansicht → Leistenansicht → Tray → Großansicht**. Ist der Tray-Modus ausgeschaltet, wechselt er
nur zwischen Groß- und Leistenansicht. Standardmäßig ist `Strg+F5` belegt.

Die Leistenansicht zeigt außerdem eine Schaltfläche **Lokal** oder **API** für den aktiven
Transkriptionsmodus. Ein Klick darauf oder der frei belegbare Modellwechsel-Hotkey schaltet direkt
zum jeweils anderen Modus. Standardmäßig ist `Strg+F4` belegt. Die Auswahl wird sofort gespeichert;
während einer laufenden Aufnahme oder Verarbeitung ist der Wechsel gesperrt.

Mit der Schaltfläche **◀** wird die Leistenansicht auf einen kleinen, abgerundeten Balken reduziert,
der nur das speak-IT-Logo und den aktuellen Status zeigt. Der Minimalbalken bleibt frei
positionierbar und immer im Vordergrund. Ein kurzer Klick auf den Minimalbalken öffnet wieder die
vollständige Leiste. Position und eingeklappter Zustand werden gespeichert.

## 9. Direkte Texteingabe, Wörterbuch und App-Profile

Mit **Transkript automatisch in die zuvor aktive Anwendung einfügen** kopiert speak-IT den fertigen
Text und sendet anschließend `Strg+V` an das Fenster, das beim Start über einen globalen
Aufnahme-Hotkey aktiv war. Die Funktion ist standardmäßig aus. Beim Start über eine Schaltfläche im
speak-IT-Fenster bleibt der Text nur in der Zwischenablage. Geschützte oder mit erhöhten Rechten
gestartete Programme können das Einfügen ablehnen. Vor dem Einfügen stellt speak-IT das gespeicherte
Zielfenster wieder her und prüft, ob es tatsächlich im Vordergrund liegt. Scheitert dies, bleibt der
Text sicher in der Zwischenablage und die Statuszeile nennt den Grund.

Im **eigenen Wörterbuch** steht pro Zeile eine Ersetzung im Format `gesprochen=Schreibweise`, zum
Beispiel `zentral ai=central-ai`. Die Ersetzung wird lokal nach der Transkription angewendet.

Anwendungsprofile überschreiben Arbeitsmodus und Einfügeverhalten für bestimmte Programme. Eine
Zeile hat das Format `prozess.exe | Modus | Einfügen` oder `prozess.exe | Modus | Kopieren`.
Zulässige Modi sind `Transcription`, `Improve`, `Calm` und `Emoji`.

```text
WINWORD.EXE | Improve | Einfügen
notepad.exe | Transcription | Einfügen
outlook.exe | Calm | Kopieren
```

## 10. Verschlüsseltes Archiv

Mit **Im Archiv speichern** legst du den aktuellen Text und den bereitliegenden Screenshot als
gemeinsamen Eintrag ab. **Archiv öffnen** ist außerdem in der Leistenansicht und im Tray-Menü
erreichbar. Das Archiv bietet Suche, Vorschau, Bearbeiten, erneutes Speichern, getrenntes Kopieren
von Text und Bild sowie Löschen mit Sicherheitsabfrage.

Aktiviere **Fertige Ergebnisse automatisch verschlüsselt archivieren**, wenn Ergebnisse nach der
Verarbeitung automatisch gespeichert werden sollen. Die Funktion ist standardmäßig aus. Jeder
Eintrag wird mit Windows DPAPI für das aktuelle Benutzerkonto verschlüsselt. Andere Windows-
Benutzer und eine Kopie auf einen anderen Computer können die Dateien nicht entschlüsseln.

## 11. Audio-, Video- und Besprechungsimport

**Datei transkribieren** akzeptiert unter anderem WAV, MP3, M4A, AAC, WMA, FLAC, MP4, MOV, MKV und
WebM, soweit Windows einen passenden Media-Foundation-Decoder bereitstellt. Bei Videodateien wird
nur die Tonspur verarbeitet. Eine temporäre Whisper-WAV-Datei wird danach gelöscht.

Im lokalen Modus bleibt auch der Dateiimport offline. Für Besprechungen mit Sprecherzuordnung
wählst du im Online-Modus **gpt-4o-transcribe-diarize**. Dann sendet speak-IT die Tonspur an die
OpenAI Transcription API und kennzeichnet Abschnitte als Sprecher A, B usw. Lokale Whisper-Modelle
liefern derzeit keine Sprechertrennung.

## 12. Screenshot-OCR und lokale Grundbereinigung

Nach einer Rechteckaufnahme liest **Text im Bild lesen** deutschen und englischen Text vollständig
offline. Tesseract und beide Sprachmodelle sind im Installer enthalten. Erkannter Bildtext wird an
vorhandenen Text angehängt und kopiert. Mit **Screenshots automatisch offline nach Text
durchsuchen** geschieht das direkt nach jeder Aufnahme.

Die optionale **lokale Grundbereinigung** korrigiert doppelte Leerzeichen, Abstände vor Satzzeichen
und kleingeschriebene Satzanfänge. Sie ist regelbasiert, arbeitet offline und ist keine generative
KI. Fachbegriffe werden anschließend durch das eigene Wörterbuch korrigiert.

## 13. Integrierte Hilfe

Öffne die vollständige Hilfe über **? Hilfe** im Hauptfenster, über **?** in der Leistenansicht,
über **Hilfe** im Kontextmenü des Tray-Symbols oder jederzeit mit `F1`, solange ein speak-IT-Fenster
aktiv ist. Links wählst du ein Kapitel aus. Das Suchfeld oben rechts filtert Kapitel nach Begriffen
aus Überschrift und Inhalt. Ein neuer Suchbegriff zeigt sofort die passenden Themen.

Die integrierte Hilfe und diese Projektanleitung verwenden dieselbe Quelldatei
`docs/windows-anleitung.md`. Deshalb gibt es keine getrennte, möglicherweise veraltete Hilfekopie.
Bei jeder Änderung an Bedienung, Einstellungen, Installation, Datenverarbeitung oder
Fehlerbehebung muss diese Datei im selben Pull Request angepasst werden. Beim nächsten Build wird
die aktualisierte Fassung automatisch in speak-IT eingebettet.

## 14. Updates

speak-IT kann beim Start im Hintergrund das neueste GitHub Release prüfen. Ohne Internet läuft die
App normal offline weiter. Alternativ lässt sich die Prüfung in den Einstellungen abschalten oder
manuell starten. Der Zeitpunkt der letzten erfolgreichen Prüfung wird in den Einstellungen
angezeigt und die Prüfung im Diagnoseprotokoll festgehalten. Bei einem Start im Tray wird speak-IT
für ein gefundenes Update sichtbar geöffnet, damit das Hinweisfenster nicht hinter anderen
Fenstern verborgen bleibt.

Die Updateprüfung vergleicht die installierte Versionsnummer ausschließlich mit dem neuesten
veröffentlichten GitHub **Release**. Neue Commits auf dem Branch `main` gelten erst dann als Update,
wenn dafür eine höhere Version mit Installer und Prüfsumme als GitHub Release veröffentlicht wurde.

Wird eine neue Version gefunden, öffnet sich ein Hinweisfenster mit **Jetzt durchführen** und
**Später**. Bei **Später** bleibt speak-IT geöffnet und fragt beim nächsten erfolgreichen Fund erneut.
Nach **Jetzt durchführen** stehen drei Möglichkeiten zur Verfügung:

- **Nur herunterladen:** Ein Windows-Speicherdialog fragt nach Dateiname und Zielordner. Nach dem
  Download und der erfolgreichen Prüfung bleibt speak-IT geöffnet und zeigt den Speicherort an.
- **Herunterladen und ausführen:** Der Installer wird in den lokalen Updateordner geladen, geprüft,
  gestartet und speak-IT anschließend geschlossen.
- **Abbrechen:** Es wird nichts heruntergeladen oder gestartet.

Ein Update wird nur ausführbar bereitgestellt, wenn das Release neben dem Installer eine passende
`.sha256`-Datei enthält und die berechnete SHA-256-Prüfsumme übereinstimmt. Nur zur direkten
Installation geladene Dateien liegen unter `%LocalAppData%\speak-IT\updates`; beim reinen Download
gilt der im Speicherdialog gewählte Ort. Jeder Downloadversuch verwendet einen eindeutigen
temporären Dateinamen. Alle Schreib- und Prüfvorgänge werden vollständig geschlossen, bevor die
Datei als Installer freigegeben wird. Frühere Downloads oder laufende Installer blockieren dadurch
keinen neuen Updateversuch.

## 15. Lokale Daten und Deinstallation

Benutzerdaten liegen unter `%LocalAppData%\speak-IT`:

```text
settings.json                 App-Einstellungen und Hotkeys
credentials.dat              mit DPAPI verschlüsselter API-Key
models\ggml-*.bin             installierte lokale Whisper-Modelle
updates\                       geprüfte, heruntergeladene Installer
archive\*.sit                  DPAPI-verschlüsselte Archiv-Einträge
Windows-Registry              optionaler Autostart-Eintrag unter HKCU\…\Run\speak-IT
logs\speak-IT.log             Diagnoseereignisse, darunter Start und Updateprüfung
```

Die normale Deinstallation entfernt das installierte Programm. Persönliche Daten und das große
Offline-Modell können für eine spätere Installation erhalten bleiben. Wer alles löschen möchte,
kann den genannten Ordner nach der Deinstallation manuell entfernen.

## 16. Fehlerbehebung

### Hotkey reagiert nicht

speak-IT verhindert ab Version 0.9.5 mehrere gleichzeitig laufende Instanzen. Ein erneuter Start
öffnet das vorhandene Fenster. Ist eine Tastenkombination durch ein anderes Programm global belegt,
nennt die Statuszeile genau diesen Shortcut; die übrigen Hotkeys bleiben aktiv. Speichere für den
betroffenen Eintrag eine andere `Strg+Taste`-Kombination.

### Automatisches Einfügen funktioniert nicht

Starte die Aufnahme mit dem globalen Aufnahme-Hotkey, während das gewünschte Textfeld aktiv ist.
Beim Start über die Schaltfläche im speak-IT-Fenster ist speak-IT selbst das zuletzt aktive Programm;
in diesem Fall bleibt der Text bewusst nur in der Zwischenablage. Programme, die als Administrator
laufen, können Eingaben einer normal gestarteten App ablehnen. Die Statuszeile zeigt an, ob das
Zielfenster aktiviert und der Text eingefügt wurde.

### Diagnoseprotokoll

Technische Ereignisse zu App-Start, Mehrfachstart, Hotkey-Konflikten und Zielprogramm-Aktivierung
stehen unter `%LocalAppData%\speak-IT\logs\speak-IT.log`. Das Protokoll enthält keine Aufnahmen,
Transkripte, Screenshots oder API-Schlüssel. Es wird automatisch bei ungefähr 1 MB rotiert.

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

Der allgemeine Kopier-Hotkey legt vorhandenen Text in die Zwischenablage. Ein aufgenommener
Screenshot bleibt separat in der Vorschau der App bereit. Kopiere ihn dort mit
**Screenshot kopieren** und teste ihn beispielsweise in Paint. Ist kein Text vorhanden, kann der
allgemeine Kopier-Hotkey stattdessen den bereitliegenden Screenshot kopieren.

### Offline-OCR erkennt keinen Text

Wähle einen möglichst scharfen, kontrastreichen Bildbereich. Kleine Schrift, Handschrift,
Verläufe und stark dekorierte Schriften können die Erkennung verschlechtern. Deutsch und Englisch
sind enthalten. Die OCR-Sprachdaten müssen im Installationsordner unter `tessdata` vorhanden sein.

### Medienimport schlägt fehl

Der unterstützte Umfang hängt zusätzlich von den unter Windows installierten Media-Foundation-
Codecs ab. Konvertiere eine nicht lesbare Datei gegebenenfalls vorab in WAV, MP3 oder MP4.

## 17. Aus dem Quellcode bauen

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

Installer und Prüfsumme liegen danach versionsbezogen unter `artifacts`. Vor einer öffentlichen,
vertrauenswürdigen Verteilung sollte die EXE mit einem Code-Signing-Zertifikat signiert werden.
