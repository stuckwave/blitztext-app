using System.IO;
using System.Net.Http;

namespace SpeakITWindows.Services;

public sealed class ModelManager
{
    private static readonly Uri ModelUri = new("https://huggingface.co/ggerganov/whisper.cpp/resolve/main/ggml-small.bin");
    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromHours(1) };

    public string ModelPath { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "speak-IT", "models", "ggml-small.bin");

    public bool IsInstalled => File.Exists(ModelPath) && new FileInfo(ModelPath).Length > 100_000_000;

    public async Task DownloadAsync(IProgress<double>? progress = null, CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(ModelPath)!);
        var temporaryPath = ModelPath + ".download";
        try
        {
            using var response = await _http.GetAsync(ModelUri, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            response.EnsureSuccessStatusCode();
            var total = response.Content.Headers.ContentLength;

            await using (var source = await response.Content.ReadAsStreamAsync(cancellationToken))
            await using (var target = new FileStream(
                temporaryPath, FileMode.Create, FileAccess.Write, FileShare.None, 81920, true))
            {
                var buffer = new byte[81920];
                long received = 0;
                int count;
                while ((count = await source.ReadAsync(buffer, cancellationToken)) > 0)
                {
                    await target.WriteAsync(buffer.AsMemory(0, count), cancellationToken);
                    received += count;
                    if (total is > 0) progress?.Report(received * 100d / total.Value);
                }
                await target.FlushAsync(cancellationToken);
            }

            // Both streams must be closed before Windows can atomically promote the download.
            File.Move(temporaryPath, ModelPath, true);
            progress?.Report(100);
        }
        catch
        {
            File.Delete(temporaryPath);
            throw;
        }
    }
}
