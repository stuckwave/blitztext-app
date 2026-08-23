using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using System.Windows.Media.Imaging;

namespace SpeakITWindows.Services;

public sealed record ArchiveEntry(
    Guid Id, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt, string Title,
    string SourceApplication, string Workflow, string Text, byte[]? ScreenshotPng);

public sealed class ArchiveService
{
    private static readonly byte[] Entropy = "speak-IT archive v1"u8.ToArray();
    private readonly string _directory;

    public ArchiveService(string? directory = null) => _directory = directory ?? Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "speak-IT", "archive");

    public IReadOnlyList<ArchiveEntry> LoadAll()
    {
        if (!Directory.Exists(_directory)) return [];
        var entries = new List<ArchiveEntry>();
        foreach (var file in Directory.EnumerateFiles(_directory, "*.sit"))
        {
            try
            {
                var clear = ProtectedData.Unprotect(File.ReadAllBytes(file), Entropy, DataProtectionScope.CurrentUser);
                var entry = JsonSerializer.Deserialize<ArchiveEntry>(clear);
                if (entry is not null) entries.Add(entry);
            }
            catch { /* A damaged or foreign-user entry is skipped. */ }
        }
        return entries.OrderByDescending(entry => entry.UpdatedAt).ToList();
    }

    public ArchiveEntry Save(Guid? id, string title, string sourceApplication, string workflow, string text, BitmapSource? screenshot)
    {
        Directory.CreateDirectory(_directory);
        var existing = id is null ? null : LoadAll().FirstOrDefault(entry => entry.Id == id.Value);
        var now = DateTimeOffset.Now;
        var entry = new ArchiveEntry(id ?? Guid.NewGuid(), existing?.CreatedAt ?? now, now,
            string.IsNullOrWhiteSpace(title) ? $"speak-IT {now:dd.MM.yyyy HH:mm}" : title.Trim(),
            sourceApplication, workflow, text, screenshot is null ? existing?.ScreenshotPng : EncodePng(screenshot));
        var clear = JsonSerializer.SerializeToUtf8Bytes(entry);
        var encrypted = ProtectedData.Protect(clear, Entropy, DataProtectionScope.CurrentUser);
        File.WriteAllBytes(Path.Combine(_directory, entry.Id + ".sit"), encrypted);
        return entry;
    }

    public void Save(ArchiveEntry entry)
    {
        Directory.CreateDirectory(_directory);
        var updated = entry with { UpdatedAt = DateTimeOffset.Now };
        var encrypted = ProtectedData.Protect(JsonSerializer.SerializeToUtf8Bytes(updated), Entropy, DataProtectionScope.CurrentUser);
        File.WriteAllBytes(Path.Combine(_directory, entry.Id + ".sit"), encrypted);
    }

    public void Delete(Guid id)
    {
        var file = Path.Combine(_directory, id + ".sit");
        if (File.Exists(file)) File.Delete(file);
    }

    public static BitmapImage? DecodeScreenshot(byte[]? png)
    {
        if (png is null) return null;
        var image = new BitmapImage();
        using var stream = new MemoryStream(png);
        image.BeginInit(); image.CacheOption = BitmapCacheOption.OnLoad; image.StreamSource = stream; image.EndInit(); image.Freeze();
        return image;
    }

    private static byte[] EncodePng(BitmapSource image)
    {
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(image));
        using var stream = new MemoryStream();
        encoder.Save(stream);
        return stream.ToArray();
    }
}
