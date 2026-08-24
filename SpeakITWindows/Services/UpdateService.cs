using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace SpeakITWindows.Services;

public sealed record AppUpdate(
    Version Version,
    string TagName,
    Uri ReleasePage,
    Uri? InstallerUrl,
    Uri? ChecksumUrl);

public sealed partial class UpdateService
{
    private const string LatestReleaseApi = "https://api.github.com/repos/stuckwave/speak-IT/releases/latest";
    private readonly HttpClient _http;

    public UpdateService(HttpClient? httpClient = null)
    {
        _http = httpClient ?? new HttpClient { Timeout = TimeSpan.FromMinutes(30) };
        if (!_http.DefaultRequestHeaders.UserAgent.Any())
            _http.DefaultRequestHeaders.UserAgent.ParseAdd("speak-IT-Windows-Updater");
    }

    public Version CurrentVersion => Assembly.GetExecutingAssembly().GetName().Version ?? new Version(0, 0);

    public async Task<AppUpdate?> CheckAsync(CancellationToken cancellationToken = default)
    {
        using var response = await _http.GetAsync(LatestReleaseApi, cancellationToken);
        response.EnsureSuccessStatusCode();
        await using var content = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var document = await JsonDocument.ParseAsync(content, cancellationToken: cancellationToken);
        var root = document.RootElement;
        var tag = root.GetProperty("tag_name").GetString() ?? string.Empty;
        if (!Version.TryParse(tag.TrimStart('v', 'V'), out var releaseVersion) || releaseVersion <= CurrentVersion)
            return null;

        var releasePage = new Uri(root.GetProperty("html_url").GetString()
            ?? $"https://github.com/stuckwave/speak-IT/releases/tag/{tag}");
        var assets = new Dictionary<string, Uri>(StringComparer.OrdinalIgnoreCase);
        foreach (var asset in root.GetProperty("assets").EnumerateArray())
        {
            var name = asset.GetProperty("name").GetString() ?? string.Empty;
            var url = asset.GetProperty("browser_download_url").GetString();
            if (url is null) continue;
            assets[name] = new Uri(url);
        }
        var versionLabel = VersionLabel(releaseVersion);
        var installerName = $"speak-IT-Setup-{versionLabel}.exe";
        assets.TryGetValue(installerName, out var installer);
        assets.TryGetValue(installerName + ".sha256", out var checksum);
        return new AppUpdate(releaseVersion, tag, releasePage, installer, checksum);
    }

    public async Task<string> DownloadVerifiedInstallerAsync(
        AppUpdate update,
        IProgress<double>? progress = null,
        CancellationToken cancellationToken = default,
        string? targetPath = null)
    {
        if (update.InstallerUrl is null || update.ChecksumUrl is null)
            throw new InvalidOperationException("Für dieses Release fehlt der Installer oder seine SHA-256-Prüfsumme.");

        var checksumText = await _http.GetStringAsync(update.ChecksumUrl, cancellationToken);
        var expected = Sha256Pattern().Match(checksumText).Value.ToUpperInvariant();
        if (expected.Length != 64) throw new InvalidOperationException("Die veröffentlichte SHA-256-Prüfsumme ist ungültig.");

        var defaultDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "speak-IT", "updates");
        var target = string.IsNullOrWhiteSpace(targetPath)
            ? Path.Combine(defaultDirectory, $"speak-IT-Setup-{VersionLabel(update.Version)}-{Guid.NewGuid():N}.exe")
            : Path.GetFullPath(targetPath);
        var directory = Path.GetDirectoryName(target)
            ?? throw new InvalidOperationException("Der gewählte Speicherort ist ungültig.");
        Directory.CreateDirectory(directory);
        var temporary = Path.Combine(directory, $".{Path.GetFileName(target)}.{Guid.NewGuid():N}.download");
        try
        {
            using var response = await _http.GetAsync(update.InstallerUrl, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            response.EnsureSuccessStatusCode();
            var total = response.Content.Headers.ContentLength;
            await using (var source = await response.Content.ReadAsStreamAsync(cancellationToken))
            await using (var destination = new FileStream(
                temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, true))
            {
                var buffer = new byte[81920];
                long received = 0;
                int count;
                while ((count = await source.ReadAsync(buffer, cancellationToken)) > 0)
                {
                    await destination.WriteAsync(buffer.AsMemory(0, count), cancellationToken);
                    received += count;
                    if (total is > 0) progress?.Report(received * 100d / total.Value);
                }
                await destination.FlushAsync(cancellationToken);
            }

            string actual;
            await using (var verify = new FileStream(
                temporary, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, true))
                actual = Convert.ToHexString(await SHA256.HashDataAsync(verify, cancellationToken));
            if (!actual.Equals(expected, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Die SHA-256-Prüfsumme des Downloads stimmt nicht mit dem Release überein.");

            File.Move(temporary, target, true);
            progress?.Report(100);
            return target;
        }
        catch
        {
            TryDelete(temporary);
            throw;
        }
    }

    private static void TryDelete(string path)
    {
        try { File.Delete(path); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }

    public static void StartInstaller(string path) => Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });

    public static string VersionLabel(Version version) =>
        $"{version.Major}.{version.Minor}.{Math.Max(0, version.Build)}";

    [GeneratedRegex(@"\b[A-Fa-f0-9]{64}\b", RegexOptions.CultureInvariant)]
    private static partial Regex Sha256Pattern();
}
