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

## Windows: Onlinemodus und KI-Textmodi

Bei Online-Transkription wird Audio direkt von der App an die OpenAI Audio Transcriptions API
gesendet. Bei Textverbesserung, sachlicher Umformulierung oder Emoji-Ergänzung wird der transkribierte
Text an die OpenAI API übertragen. Es gelten die Bedingungen und Datenschutzeinstellungen des
eigenen OpenAI-Kontos. Der Nutzer ist für API-Nutzung, Kosten und die Zulässigkeit der Verarbeitung
verantwortlich.

Der OpenAI API-Key liegt unter `%LocalAppData%\speak-IT\credentials.dat` und wird mit Windows DPAPI
für das aktuelle Benutzerkonto verschlüsselt. Hotkeys und sonstige Einstellungen liegen als JSON
unter `%LocalAppData%\speak-IT\settings.json`. Offline-Modelle werden im Unterordner `models`
gespeichert. API-Keys gehören niemals in Commits, Issues, Logs oder Screenshots.

## Updates

Der Windows-Installer fragt bei vorhandenen Einstellungen, ob Shortcuts, Einstellungen und API-Key
übernommen werden sollen. Bei Ablehnung werden diese Dateien entfernt; Offline-Modelle bleiben
erhalten. Eine vollständige lokale Löschung ist durch manuelles Entfernen von
`%LocalAppData%\speak-IT` möglich.

## macOS

Die bestehende macOS-App speichert den API-Key im Schlüsselbund und optionale WhisperKit/CoreML-
Modelle im Application-Support-Ordner. Im sicheren lokalen Modus bleibt die Transkription auf dem
Mac; umformulierende Workflows verwenden weiterhin OpenAI. Auch dort können Ergebnisse zur
Weiterverwendung in der Zwischenablage verbleiben.

## Sensible Inhalte

Die Software ist eine Preview. Verwende sie für vertrauliche, regulierte oder besonders sensible
Inhalte nur, wenn du Quellcode, lokale Gerätesicherheit, Zwischenablage, API-Konfiguration und die
für dich geltenden rechtlichen Anforderungen geprüft hast.

