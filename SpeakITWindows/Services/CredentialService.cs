using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace SpeakITWindows.Services;

public sealed class CredentialService
{
    private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("speak-IT/openai/v1");
    private readonly string _path = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "speak-IT", "credentials.dat");

    public void SaveApiKey(string apiKey)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
        var encrypted = ProtectedData.Protect(Encoding.UTF8.GetBytes(apiKey.Trim()), Entropy, DataProtectionScope.CurrentUser);
        File.WriteAllBytes(_path, encrypted);
    }

    public string? LoadApiKey()
    {
        try
        {
            if (!File.Exists(_path)) return null;
            var clear = ProtectedData.Unprotect(File.ReadAllBytes(_path), Entropy, DataProtectionScope.CurrentUser);
            return Encoding.UTF8.GetString(clear);
        }
        catch
        {
            return null;
        }
    }

    public void DeleteApiKey()
    {
        if (File.Exists(_path)) File.Delete(_path);
    }
}
