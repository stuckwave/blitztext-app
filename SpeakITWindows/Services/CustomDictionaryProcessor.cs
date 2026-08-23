using System.Text.RegularExpressions;

namespace SpeakITWindows.Services;

public static class CustomDictionaryProcessor
{
    public static string Apply(string text, string dictionary)
    {
        foreach (var rawLine in dictionary.Replace("\r\n", "\n").Split('\n'))
        {
            var separator = rawLine.IndexOf('=');
            if (separator <= 0) continue;
            var spoken = rawLine[..separator].Trim();
            var replacement = rawLine[(separator + 1)..].Trim();
            if (spoken.Length == 0) continue;
            text = Regex.Replace(text, $@"(?<!\p{{L}}){Regex.Escape(spoken)}(?!\p{{L}})",
                replacement.Replace("$", "$$"), RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        }
        return text;
    }
}
