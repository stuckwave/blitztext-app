using System.IO;
using NAudio.Wave;

namespace SpeakITWindows.Services;

public static class MediaImportService
{
    public static async Task<string> ConvertToWhisperWavAsync(string sourcePath, CancellationToken cancellationToken = default)
    {
        return await Task.Run(() =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            var target = Path.Combine(Path.GetTempPath(), $"speak-IT-import-{Guid.NewGuid():N}.wav");
            using var reader = new MediaFoundationReader(sourcePath);
            using var resampler = new MediaFoundationResampler(reader, new WaveFormat(16000, 16, 1)) { ResamplerQuality = 60 };
            WaveFileWriter.CreateWaveFile(target, resampler);
            return target;
        }, cancellationToken);
    }
}
