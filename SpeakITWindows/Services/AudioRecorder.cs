using System.IO;
using NAudio.Wave;

namespace SpeakITWindows.Services;

public sealed class AudioRecorder : IDisposable
{
    private WaveInEvent? _input;
    private WaveFileWriter? _writer;
    private string? _path;

    public void Start()
    {
        if (_input is not null) throw new InvalidOperationException("Eine Aufnahme läuft bereits.");
        _path = Path.Combine(Path.GetTempPath(), $"speak-IT-{Guid.NewGuid():N}.wav");
        _input = new WaveInEvent { WaveFormat = new WaveFormat(16000, 16, 1), BufferMilliseconds = 50 };
        _writer = new WaveFileWriter(_path, _input.WaveFormat);
        _input.DataAvailable += (_, e) => _writer?.Write(e.Buffer, 0, e.BytesRecorded);
        _input.StartRecording();
    }

    public async Task<string> StopAsync()
    {
        if (_input is null || _path is null) throw new InvalidOperationException("Keine Aufnahme aktiv.");
        var stopped = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        _input.RecordingStopped += (_, e) =>
        {
            if (e.Exception is not null) stopped.TrySetException(e.Exception); else stopped.TrySetResult();
        };
        _input.StopRecording();
        await stopped.Task;
        _writer?.Dispose();
        _input.Dispose();
        _writer = null;
        _input = null;
        return _path;
    }

    public void Dispose()
    {
        _input?.StopRecording();
        _writer?.Dispose();
        _input?.Dispose();
    }
}
