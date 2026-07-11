# Sicherheitsrichtlinie

speak-IT ist experimentelle Windows-Software ohne Gewährleistung oder Supportgarantie. Nur der
aktuelle Stand von `main` wird für Sicherheitskorrekturen berücksichtigt.

Melde Schwachstellen über GitHub Private Vulnerability Reporting. Falls dies nicht verfügbar ist,
erstelle nur eine öffentliche Kontaktanfrage ohne technische Details. Veröffentliche niemals API-
Keys, Tokens, private Aufnahmen oder vertrauliche Transkripte.

## Sicherheitsrelevante Datenflüsse

- Im Onlinemodus werden Audio und gegebenenfalls Text direkt an OpenAI übertragen.
- Der API-Key wird mit Windows DPAPI für das aktuelle Benutzerkonto verschlüsselt.
- Temporäre Audiodateien können während der Verarbeitung kurzzeitig vorhanden sein.
- Transkripte und Screenshots können in der Windows-Zwischenablage verbleiben.
- Offline-Modelle werden aus dem offiziellen whisper.cpp-Modellrepository geladen.

Verwende die Preview für vertrauliche oder regulierte Daten nur nach eigener Prüfung.

