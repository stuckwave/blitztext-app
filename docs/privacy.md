# Datenschutz und Datenfluss

speak-IT betreibt keinen eigenen Server. Welche Daten das Gerät verlassen, hängt vom gewählten
Modus ab.

## Windows: lokaler Modus

Die Aufnahme wird lokal verarbeitet, wenn das Whisper-Modell installiert und der Offlinemodus
ausgewählt ist. Audio wird dabei nicht an OpenAI gesendet. Temporäre Aufnahmen werden nur für die
Verarbeitung angelegt und anschließend gelöscht. Der erkannte Text und ein aufgenommener Screenshot
können in der Windows-Zwischenablage verbleiben und dort von Windows, Zwischenablage-Managern oder
anderen Anwendungen gelesen werden.

Die drei Modi zur Textverbesserung benötigen derzeit auch nach einer lokalen Transkription die
OpenAI API. Wer vollständig offline bleiben möchte, verwendet den unveränderten Modus **speak-IT**.

Aktivierte Sprachbefehle werden lokal auf den bereits erkannten Text angewendet. Die Hardwareprüfung
liest nur Arbeitsspeicher und Prozessoranzahl des Computers und überträgt diese Daten nicht.

## Windows: Onlinemodus und KI-Textmodi

Bei Online-Transkription wird Audio direkt von der App an die OpenAI Audio Transcriptions API
gesendet. Bei Textverbesserung, sachlicher Umformulierung oder Emoji-Ergänzung wird der transkribierte
Text an die OpenAI API übertragen. Es gelten die Bedingungen und Datenschutzeinstellungen des
eigenen OpenAI-Kontos. Der Nutzer ist für API-Nutzung, Kosten und die Zulässigkeit der Verarbeitung
verantwortlich.

Beim Online-Modell `gpt-4o-transcribe-diarize` wird die Aufnahme ebenfalls direkt an OpenAI
gesendet. Die Antwort kann Sprecherlabels enthalten. Medienimporte werden nur im Online-Modus
übertragen; im lokalen Whisper-Modus bleiben Tonspur und Transkription auf dem Computer.

Der OpenAI API-Key liegt unter `%LocalAppData%\speak-IT\credentials.dat` und wird mit Windows DPAPI
für das aktuelle Benutzerkonto verschlüsselt. Hotkeys und sonstige Einstellungen liegen als JSON
unter `%LocalAppData%\speak-IT\settings.json`. Offline-Modelle werden im Unterordner `models`
gespeichert. API-Keys gehören niemals in Commits, Issues, Logs oder Screenshots.

Ein lokales Diagnoseprotokoll unter `%LocalAppData%\speak-IT\logs` speichert ausschließlich
Zeitpunkt und technische Ereignisse zu Programmstart, verhindertem Mehrfachstart, Hotkey-Konflikten
und der Aktivierung des Zielprogramms. Es enthält keine Audioaufnahmen, Transkripte, Screenshots oder
API-Schlüssel und wird bei ungefähr 1 MB automatisch rotiert.

Das optionale lokale Archiv liegt unter `%LocalAppData%\speak-IT\archive`. Jeder Eintrag kann Text
und ein Screenshot-Bild enthalten und wird vollständig mit Windows DPAPI für das aktuelle
Benutzerkonto verschlüsselt. Automatisches Archivieren ist standardmäßig ausgeschaltet.

Eigenes Wörterbuch und Anwendungsprofile stehen in `settings.json`. Sie können Namen, Fachbegriffe
und Programmnamen enthalten. Offline-OCR verwendet ausschließlich die lokal mitinstallierten
deutschen und englischen Tesseract-Sprachdaten.

Bei aktiviertem Autostart hinterlegt speak-IT ausschließlich den Pfad zur ausführbaren App und die
lokale Startart (Hauptfenster oder Tray) im
Windows-Eintrag `HKCU\Software\Microsoft\Windows\CurrentVersion\Run\speak-IT`. Der Eintrag gilt
nur für das aktuelle Benutzerkonto, enthält keine Aufnahme- oder Zugangsdaten und wird beim
Ausschalten der Funktion oder bei der Deinstallation entfernt.

## Updates

Wenn die automatische oder manuelle Updateprüfung aktiv ist, fragt speak-IT die öffentliche
Release-Schnittstelle von GitHub für `stuckwave/speak-IT` ab. Dabei wird kein Audio, Transkript,
Screenshot, API-Key oder Hardwareprofil übertragen. GitHub erhält technisch bedingt die üblichen
Verbindungsdaten. Ohne Internet schlägt diese optionale Prüfung still fehl und der Offlinebetrieb
bleibt verfügbar.

Installer werden erst nach Zustimmung geladen und nur nach erfolgreichem Vergleich mit der im
Release veröffentlichten SHA-256-Prüfsumme angeboten. Geprüfte Dateien können unter
`%LocalAppData%\speak-IT\updates` verbleiben.

Der Windows-Installer fragt bei vorhandenen Einstellungen, ob Shortcuts, Einstellungen und API-Key
übernommen werden sollen. Bei Ablehnung werden diese Dateien entfernt; Offline-Modelle bleiben
erhalten. Eine vollständige lokale Löschung ist durch manuelles Entfernen von
`%LocalAppData%\speak-IT` möglich.

## Sensible Inhalte

Die Software ist eine Preview. Verwende sie für vertrauliche, regulierte oder besonders sensible
Inhalte nur, wenn du Quellcode, lokale Gerätesicherheit, Zwischenablage, API-Konfiguration und die
für dich geltenden rechtlichen Anforderungen geprüft hast.
