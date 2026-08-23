using System.Text.RegularExpressions;

namespace SpeakITWindows.Services;

public static class LocalTextCleanupService
{
    public static string Clean(string text)
    {
        text = Regex.Replace(text, @"[ \t]+", " ");
        text = Regex.Replace(text, @"\s+([,.;:!?])", "$1");
        text = Regex.Replace(text, @"([,.;:!?])(?!\s|$)", "$1 ");
        text = Regex.Replace(text, @"\n{3,}", Environment.NewLine + Environment.NewLine).Trim();
        return Regex.Replace(text, @"(^|[.!?]\s+)(\p{Ll})", match => match.Groups[1].Value + match.Groups[2].Value.ToUpperInvariant());
    }
}
