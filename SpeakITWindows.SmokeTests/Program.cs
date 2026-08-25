using System.IO;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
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
Assert(WhatsNewService.GetItems("0.9.6").Count >= 5, "Neuerungen für die aktuelle Version fehlen");
Assert(WhatsNewService.ShouldShow("0.9.6", "0.9.5", false), "Neuerungen nach Versionswechsel fehlen");
Assert(!WhatsNewService.ShouldShow("0.9.6", "0.9.6", false), "Neuerungen würden bei jedem Start erscheinen");
Assert(WhatsNewService.ShouldShow("0.9.6", "0.9.6", true), "Installer kann Neuerungen nicht erzwingen");
Assert(AutostartService.BuildStartupCommand(@"C:\Program Files\speak-IT\speak-IT.exe", AutostartLaunchMode.Window) ==
       "\"C:\\Program Files\\speak-IT\\speak-IT.exe\"", "Autostart-Fensterbefehl fehlerhaft");
Assert(AutostartService.BuildStartupCommand(@"C:\Program Files\speak-IT\speak-IT.exe", AutostartLaunchMode.Tray).EndsWith(" --start-in-tray", StringComparison.Ordinal),
       "Autostart-Traybefehl fehlerhaft");

using (var updateCheckHttp = new HttpClient(new UpdateCheckHandler()))
{
    var availableUpdate = await new UpdateService(updateCheckHttp).CheckAsync();
    Assert(availableUpdate is { Version.Major: 99 } &&
           availableUpdate.InstallerUrl?.AbsoluteUri.EndsWith("speak-IT-Setup-99.0.0.exe", StringComparison.Ordinal) == true &&
           availableUpdate.ChecksumUrl?.AbsoluteUri.EndsWith("speak-IT-Setup-99.0.0.exe.sha256", StringComparison.Ordinal) == true,
        "GitHub-Release wurde bei der Updateprüfung nicht erkannt");
}

using (var activated = new ManualResetEventSlim())
{
    var instanceId = "central-ai.speak-IT-test-" + Guid.NewGuid().ToString("N");
    using var primaryInstance = new SingleInstanceService(() => activated.Set(), instanceId);
    using var secondaryInstance = new SingleInstanceService(() => { }, instanceId);
    Assert(primaryInstance.IsPrimary && !secondaryInstance.IsPrimary, "Mehrfachstart wurde nicht erkannt");
    secondaryInstance.NotifyPrimaryInstance();
    Assert(activated.Wait(TimeSpan.FromSeconds(2)), "Die laufende Instanz wurde nicht aktiviert");
}

var updateDirectory = Path.Combine(Path.GetTempPath(), "speak-IT-update-" + Guid.NewGuid().ToString("N"));
try
{
    Directory.CreateDirectory(updateDirectory);
    var installerBytes = "speak-IT regression test installer"u8.ToArray();
    var expectedHash = Convert.ToHexString(SHA256.HashData(installerBytes));
    using var updateHttp = new HttpClient(new UpdateDownloadHandler(installerBytes, expectedHash));
    var updateService = new UpdateService(updateHttp);
    var updateTarget = Path.Combine(updateDirectory, "speak-IT-Setup-test.exe");
    var downloaded = await updateService.DownloadVerifiedInstallerAsync(new AppUpdate(
        new Version(99, 0), "v99.0", new Uri("https://example.test/release"),
        new Uri("https://example.test/installer"), new Uri("https://example.test/checksum")), targetPath: updateTarget);
    Assert(downloaded == updateTarget && File.ReadAllBytes(downloaded).SequenceEqual(installerBytes),
        "Update-Download wurde nicht korrekt geprüft und freigegeben");
    Assert(!Directory.EnumerateFiles(updateDirectory, "*.download", SearchOption.AllDirectories).Any(),
        "Temporäre Update-Datei wurde nicht aufgeräumt");
}
finally { if (Directory.Exists(updateDirectory)) Directory.Delete(updateDirectory, true); }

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

sealed class UpdateDownloadHandler(byte[] installer, string checksum) : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        HttpContent content = request.RequestUri?.AbsolutePath.EndsWith("checksum", StringComparison.Ordinal) == true
            ? new StringContent($"{checksum}  speak-IT-Setup-test.exe")
            : new ByteArrayContent(installer);
        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = content });
    }
}

sealed class UpdateCheckHandler : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        const string json = """
            {
              "tag_name": "v99.0.0",
              "html_url": "https://example.test/releases/v99.0.0",
              "assets": [
                { "name": "speak-IT-Setup-99.0.0.exe", "browser_download_url": "https://example.test/speak-IT-Setup-99.0.0.exe" },
                { "name": "speak-IT-Setup-99.0.0.exe.sha256", "browser_download_url": "https://example.test/speak-IT-Setup-99.0.0.exe.sha256" }
              ]
            }
            """;
        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json")
        });
    }
}
