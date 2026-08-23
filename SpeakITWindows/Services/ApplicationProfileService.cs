namespace SpeakITWindows.Services;

public sealed record ApplicationProfile(string ProcessName, WorkflowMode Workflow, bool AutoPaste);

public static class ApplicationProfileService
{
    public static IReadOnlyList<ApplicationProfile> Parse(string rules)
    {
        var profiles = new List<ApplicationProfile>();
        foreach (var rawLine in rules.Replace("\r\n", "\n").Split('\n'))
        {
            var parts = rawLine.Split('|', StringSplitOptions.TrimEntries);
            if (parts.Length < 2 || string.IsNullOrWhiteSpace(parts[0])) continue;
            if (!Enum.TryParse<WorkflowMode>(parts[1], true, out var workflow)) workflow = WorkflowMode.Transcription;
            var paste = parts.Length >= 3 && parts[2].Equals("Einfügen", StringComparison.OrdinalIgnoreCase);
            var process = parts[0].EndsWith(".exe", StringComparison.OrdinalIgnoreCase) ? parts[0] : parts[0] + ".exe";
            profiles.Add(new ApplicationProfile(process, workflow, paste));
        }
        return profiles;
    }

    public static ApplicationProfile? Find(string rules, string processName) => Parse(rules)
        .FirstOrDefault(profile => profile.ProcessName.Equals(processName, StringComparison.OrdinalIgnoreCase));
}
