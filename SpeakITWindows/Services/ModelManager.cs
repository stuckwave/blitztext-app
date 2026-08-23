using System.IO;
using System.Net.Http;

namespace SpeakITWindows.Services;

public sealed record WhisperModel(
    string Id,
    string DisplayName,
    string FileName,
    long ApproximateBytes,
    string Description)
{
    public string SizeLabel => ApproximateBytes >= 1_000_000_000
        ? $"{ApproximateBytes / 1_000_000_000d:0.0} GB"
        : $"{ApproximateBytes / 1_000_000d:0} MB";

    public override string ToString() => $"{DisplayName} – {SizeLabel} – {Description}";
}

public sealed class ModelManager
{
    private const string ModelBaseUrl = "https://huggingface.co/ggerganov/whisper.cpp/resolve/main/";
    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromHours(4) };

    public static IReadOnlyList<WhisperModel> AvailableModels { get; } =
    [
        new("tiny", "Whisper Tiny", "ggml-tiny.bin", 75_000_000, "sehr schnell, einfache Diktate"),
        new("base", "Whisper Base", "ggml-base.bin", 142_000_000, "schnell, bessere Erkennung"),
        new("small", "Whisper Small", "ggml-small.bin", 466_000_000, "empfohlen für Deutsch"),
        new("medium", "Whisper Medium", "ggml-medium.bin", 1_500_000_000, "genauer, benötigt mehr RAM"),
        new("large-v3-turbo", "Whisper Large v3 Turbo", "ggml-large-v3-turbo.bin", 1_600_000_000, "höchste Qualität, leistungsstarker PC")
    ];

    public string SelectedModelId { get; set; } = "small";

    public WhisperModel SelectedModel => AvailableModels.FirstOrDefault(model => model.Id == SelectedModelId)
        ?? AvailableModels.Single(model => model.Id == "small");

    public string ModelsDirectory { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "speak-IT", "models");

    public string ModelPath => Path.Combine(ModelsDirectory, SelectedModel.FileName);

    public bool IsInstalled => IsModelInstalled(SelectedModel);

    public bool IsModelInstalled(WhisperModel model)
    {
        var path = Path.Combine(ModelsDirectory, model.FileName);
        return File.Exists(path) && new FileInfo(path).Length >= model.ApproximateBytes * 0.85;
    }

    public IReadOnlyList<WhisperModel> InstalledModels => AvailableModels.Where(IsModelInstalled).ToArray();

    public long InstalledBytes => InstalledModels.Sum(model =>
        new FileInfo(Path.Combine(ModelsDirectory, model.FileName)).Length);

    public bool DeleteSelectedModel()
    {
        if (!File.Exists(ModelPath)) return false;
        File.Delete(ModelPath);
        File.Delete(ModelPath + ".download");
        return true;
    }

    public async Task DownloadAsync(IProgress<double>? progress = null, CancellationToken cancellationToken = default)
    {
        var model = SelectedModel;
        var modelPath = Path.Combine(ModelsDirectory, model.FileName);
        Directory.CreateDirectory(ModelsDirectory);
        var temporaryPath = modelPath + ".download";
        try
        {
            using var response = await _http.GetAsync(
                new Uri(ModelBaseUrl + model.FileName), HttpCompletionOption.ResponseHeadersRead, cancellationToken);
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

            File.Move(temporaryPath, modelPath, true);
            progress?.Report(100);
        }
        catch
        {
            File.Delete(temporaryPath);
            throw;
        }
    }
}
