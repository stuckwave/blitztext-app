using System.Text;
using System.Text.RegularExpressions;

namespace SpeakITWindows.Services;

public static partial class VoiceCommandProcessor
{
    [GeneratedRegex(@"\b(neuer absatz|neue zeile|punkt|komma|fragezeichen|ausrufezeichen|doppelpunkt|semikolon|aufzählung beginnen|aufzaehlung beginnen|neuer listenpunkt|nächster punkt|naechster punkt|aufzählung beenden|aufzaehlung beenden|lösche(?: den)? letzten satz|loesche(?: den)? letzten satz|lösche(?: das)? letztes? wort|loesche(?: das)? letztes? wort)\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex CommandPattern();

    public static string Process(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return text;

        var output = new StringBuilder(text.Length);
        var position = 0;
        foreach (Match match in CommandPattern().Matches(text))
        {
            output.Append(text, position, match.Index - position);
            Apply(output, match.Value.ToLowerInvariant());
            position = match.Index + match.Length;
        }
        output.Append(text, position, text.Length - position);

        var result = Regex.Replace(output.ToString(), @"[ \t]+([,.;:!?])", "$1");
        result = Regex.Replace(result, @"[ \t]*\r?\n[ \t]*", "\n");
        result = Regex.Replace(result, @"\n{3,}", "\n\n");
        result = Regex.Replace(result, @" {2,}", " ");
        return result.Trim();
    }

    private static void Apply(StringBuilder output, string command)
    {
        switch (command)
        {
            case "punkt": AppendPunctuation(output, '.'); break;
            case "komma": AppendPunctuation(output, ','); break;
            case "fragezeichen": AppendPunctuation(output, '?'); break;
            case "ausrufezeichen": AppendPunctuation(output, '!'); break;
            case "doppelpunkt": AppendPunctuation(output, ':'); break;
            case "semikolon": AppendPunctuation(output, ';'); break;
            case "neue zeile": AppendBreak(output, 1); break;
            case "neuer absatz": AppendBreak(output, 2); break;
            case "aufzählung beginnen":
            case "aufzaehlung beginnen":
            case "neuer listenpunkt":
            case "nächster punkt":
            case "naechster punkt":
                AppendBullet(output);
                break;
            case "aufzählung beenden":
            case "aufzaehlung beenden":
                AppendBreak(output, 1);
                break;
            case var value when value.Contains("letzten satz", StringComparison.Ordinal):
                RemoveLastSentence(output);
                break;
            case var value when value.Contains("wort", StringComparison.Ordinal):
                RemoveLastWord(output);
                break;
        }
    }

    private static void AppendPunctuation(StringBuilder output, char punctuation)
    {
        TrimEnd(output);
        if (output.Length > 0 && !char.IsPunctuation(output[^1])) output.Append(punctuation);
        output.Append(' ');
    }

    private static void AppendBreak(StringBuilder output, int count)
    {
        TrimEnd(output);
        if (output.Length > 0) output.Append('\n', count);
    }

    private static void AppendBullet(StringBuilder output)
    {
        TrimEnd(output);
        if (output.Length > 0 && output[^1] != '\n') output.Append('\n');
        output.Append("• ");
    }

    private static void RemoveLastSentence(StringBuilder output)
    {
        TrimEnd(output);
        if (output.Length == 0) return;
        var index = output.Length - 1;
        if (IsSentenceEnd(output[index])) index--;
        while (index >= 0 && !IsSentenceEnd(output[index]) && output[index] != '\n') index--;
        output.Remove(index + 1, output.Length - index - 1);
        TrimEnd(output);
    }

    private static void RemoveLastWord(StringBuilder output)
    {
        TrimEnd(output);
        while (output.Length > 0 && !char.IsWhiteSpace(output[^1])) output.Length--;
        TrimEnd(output);
    }

    private static bool IsSentenceEnd(char value) => value is '.' or '!' or '?';

    private static void TrimEnd(StringBuilder output)
    {
        while (output.Length > 0 && char.IsWhiteSpace(output[^1])) output.Length--;
    }
}
