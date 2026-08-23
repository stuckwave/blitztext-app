using System.IO;
using System.Windows.Media.Imaging;
using Tesseract;

namespace SpeakITWindows.Services;

public static class OfflineOcrService
{
    public static Task<string> RecognizeAsync(BitmapSource image, CancellationToken cancellationToken = default) => Task.Run(() =>
    {
        cancellationToken.ThrowIfCancellationRequested();
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(image));
        using var stream = new MemoryStream();
        encoder.Save(stream);
        using var engine = new TesseractEngine(Path.Combine(AppContext.BaseDirectory, "tessdata"), "deu+eng", EngineMode.LstmOnly);
        using var pix = Pix.LoadFromMemory(stream.ToArray());
        using var page = engine.Process(pix, PageSegMode.Auto);
        return page.GetText().Trim();
    }, cancellationToken);
}
