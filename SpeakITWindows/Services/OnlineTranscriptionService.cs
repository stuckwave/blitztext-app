using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;

namespace SpeakITWindows.Services;

public sealed class OnlineTranscriptionService
{
    private static readonly Uri Endpoint = new("https://api.openai.com/v1/audio/transcriptions");
    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromMinutes(10) };

    public async Task<string> TranscribeAsync(
        string audioPath, string apiKey, string model, CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, Endpoint);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        using var form = new MultipartFormDataContent();
        await using var audio = File.OpenRead(audioPath);
        using var file = new StreamContent(audio);
        file.Headers.ContentType = new MediaTypeHeaderValue("audio/wav");
        form.Add(file, "file", Path.GetFileName(audioPath));
        form.Add(new StringContent(model), "model");
        form.Add(new StringContent("de"), "language");
        form.Add(new StringContent("json"), "response_format");
        request.Content = form;

        using var response = await _http.SendAsync(request, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            try
            {
                using var error = JsonDocument.Parse(body);
                var message = error.RootElement.GetProperty("error").GetProperty("message").GetString();
                throw new InvalidOperationException(message ?? $"OpenAI-Fehler {(int)response.StatusCode}");
            }
            catch (JsonException)
            {
                throw new InvalidOperationException($"OpenAI-Fehler {(int)response.StatusCode}: {body}");
            }
        }

        using var json = JsonDocument.Parse(body);
        return json.RootElement.GetProperty("text").GetString()?.Trim() ?? string.Empty;
    }
}
