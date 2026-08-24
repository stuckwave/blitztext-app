using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SpeakITWindows.Services;
using NAudio.Wave;

static void Assert(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}

Assert(CustomDictionaryProcessor.Apply("zentral ai ist gut", "zentral ai=central-ai") == "central-ai ist gut", "Wörterbuch fehlgeschlagen");
Assert(LocalTextCleanupService.Clean("hallo  ,welt. test") == "Hallo, welt. Test", "Textbereinigung fehlgeschlagen");
var profile = ApplicationProfileService.Find("WINWORD.EXE | Improve | Einfügen", "winword.exe");
Assert(profile is { Workflow: WorkflowMode.Improve, AutoPaste: true }, "App-Profil fehlgeschlagen");
Assert(WhatsNewService.GetItems("0.9.3").Count >= 3, "Neuerungen für die aktuelle Version fehlen");
Assert(WhatsNewService.ShouldShow("0.9.3", "0.9.2", false), "Neuerungen nach Versionswechsel fehlen");
Assert(!WhatsNewService.ShouldShow("0.9.3", "0.9.3", false), "Neuerungen würden bei jedem Start erscheinen");
Assert(WhatsNewService.ShouldShow("0.9.3", "0.9.3", true), "Installer kann Neuerungen nicht erzwingen");

var sourceAudio = Path.Combine(Path.GetTempPath(), "speak-IT-source-" + Guid.NewGuid().ToString("N") + ".wav");
string? convertedAudio = null;
try
{
    using (var writer = new WaveFileWriter(sourceAudio, new WaveFormat(44100, 16, 2)))
        writer.Write(new byte[44100 * 4 / 2], 0, 44100 * 4 / 2);
    convertedAudio = await MediaImportService.ConvertToWhisperWavAsync(sourceAudio);
    using var convertedReader = new WaveFileReader(convertedAudio);
    Assert(convertedReader.WaveFormat.SampleRate == 16000 && convertedReader.WaveFormat.Channels == 1, "Medienkonvertierung fehlgeschlagen");
}
finally
{
    if (File.Exists(sourceAudio)) File.Delete(sourceAudio);
    if (convertedAudio is not null && File.Exists(convertedAudio)) File.Delete(convertedAudio);
}

var archiveDirectory = Path.Combine(Path.GetTempPath(), "speak-IT-smoke-" + Guid.NewGuid().ToString("N"));
try
{
    var archive = new ArchiveService(archiveDirectory);
    var saved = archive.Save(null, "Test", "smoke.exe", "Transcription", "Geheimer Testtext", null);
    var raw = File.ReadAllText(Directory.GetFiles(archiveDirectory, "*.sit").Single());
    Assert(!raw.Contains("Geheimer Testtext", StringComparison.Ordinal), "Archiv liegt unverschlüsselt vor");
    Assert(archive.LoadAll().Single().Text == "Geheimer Testtext", "Archiv konnte nicht entschlüsselt werden");
    archive.Delete(saved.Id);
    Assert(archive.LoadAll().Count == 0, "Archiv-Löschen fehlgeschlagen");
}
finally { if (Directory.Exists(archiveDirectory)) Directory.Delete(archiveDirectory, true); }

var visual = new DrawingVisual();
using (var context = visual.RenderOpen())
{
    context.DrawRectangle(Brushes.White, null, new Rect(0, 0, 900, 180));
    var text = new FormattedText("SPEAK IT OFFLINE TEST", System.Globalization.CultureInfo.InvariantCulture,
        FlowDirection.LeftToRight, new Typeface("Arial"), 58, Brushes.Black, 1.0);
    context.DrawText(text, new Point(30, 45));
}
var bitmap = new RenderTargetBitmap(900, 180, 96, 96, PixelFormats.Pbgra32);
bitmap.Render(visual); bitmap.Freeze();
var ocr = await OfflineOcrService.RecognizeAsync(bitmap);
Assert(ocr.Contains("SPEAK", StringComparison.OrdinalIgnoreCase) && ocr.Contains("OFFLINE", StringComparison.OrdinalIgnoreCase), $"OCR fehlgeschlagen: {ocr}");

Console.WriteLine("speak-IT SmokeTests: alle Prüfungen erfolgreich.");
