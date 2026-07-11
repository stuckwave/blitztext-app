using System.IO;
using System.Text;
using Whisper.net;

namespace SpeakITWindows.Services;

public sealed class LocalTranscriptionService(string modelPath)
{
    public async Task<string> TranscribeAsync(string audioPath, string language, CancellationToken cancellationToken = default)
    {
        using var factory = WhisperFactory.FromPath(modelPath);
        using var processor = factory.CreateBuilder()
            .WithLanguage(language)
            .Build();
        await using var audio = File.OpenRead(audioPath);
        var text = new StringBuilder();
        await foreach (var segment in processor.ProcessAsync(audio, cancellationToken))
            text.Append(segment.Text);
        return text.ToString().Trim();
    }
}
