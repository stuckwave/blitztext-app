using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace SpeakITWindows.Services;

public enum WorkflowMode { Transcription, Improve, Calm, Emoji }

public sealed class TextWorkflowService
{
    private static readonly Uri Endpoint = new("https://api.openai.com/v1/chat/completions");
    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(60) };

    public async Task<string> ApplyAsync(string text, WorkflowMode mode, string apiKey, CancellationToken cancellationToken = default)
    {
        if (mode == WorkflowMode.Transcription) return text;
        var prompt = mode switch
        {
            WorkflowMode.Improve => "Du bist ein Lektor. Korrigiere Rechtschreibung und Grammatik, verbessere Struktur und Lesefluss, bewahre Bedeutung und Ton. Gib nur den verbesserten Text zurück.",
            WorkflowMode.Calm => "Erkenne Ziel, Anliegen und Frust. Formuliere daraus eine ruhige, respektvolle, bestimmte und lösungsorientierte Nachricht. Bewahre Fakten, Grenzen und Dringlichkeit; entferne Beleidigungen, Drohungen, Sarkasmus und Eskalation. Gib nur die fertige Nachricht zurück.",
            WorkflowMode.Emoji => "Gib das Transkript möglichst originalgetreu zurück, korrigiere offensichtliche Fehler und ergänze regelmäßig passende Emojis. Gib nur den fertigen Text zurück.",
            _ => throw new ArgumentOutOfRangeException(nameof(mode))
        };
        var payload = JsonSerializer.Serialize(new
        {
            model = "gpt-4o-mini",
            messages = new[] { new { role = "system", content = prompt }, new { role = "user", content = text } },
            temperature = mode == WorkflowMode.Calm ? 0.4 : 0.3
        });
        using var request = new HttpRequestMessage(HttpMethod.Post, Endpoint);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        request.Content = new StringContent(payload, Encoding.UTF8, "application/json");
        using var response = await _http.SendAsync(request, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            try
            {
                using var error = JsonDocument.Parse(body);
                throw new InvalidOperationException(error.RootElement.GetProperty("error").GetProperty("message").GetString());
            }
            catch (JsonException) { throw new InvalidOperationException($"OpenAI-Fehler {(int)response.StatusCode}"); }
        }
        using var json = JsonDocument.Parse(body);
        return json.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString()?.Trim()
            ?? throw new InvalidOperationException("OpenAI hat keinen Text zurückgegeben.");
    }
}
