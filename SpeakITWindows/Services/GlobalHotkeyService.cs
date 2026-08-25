using System.Runtime.InteropServices;
using System.Windows.Input;
using System.Windows.Interop;

namespace SpeakITWindows.Services;

public sealed class GlobalHotkeyService : IDisposable
{
    private const int WmHotkey = 0x0312;
    private const uint ModControl = 0x0002;
    private readonly IntPtr _handle;
    private readonly HwndSource _source;
    private readonly HashSet<int> _registeredIds = [];
    private readonly List<string> _registrationFailures = [];
    public event Action<WorkflowMode>? WorkflowRequested;
    public event Action? CopyResult;
    public event Action? OpenSettings;
    public event Action? ScreenshotRequested;
    public event Action? ToggleViewRequested;
    public event Action? ToggleTranscriptionModeRequested;

    public GlobalHotkeyService(IntPtr handle, AppSettings s)
    {
        _handle = handle;
        _source = HwndSource.FromHwnd(handle) ?? throw new InvalidOperationException("Fensterhandle fehlt.");
        _source.AddHook(WndProc);
        Register(1, s.TranscriptionHotkey); Register(2, s.ImproveHotkey);
        Register(3, s.CalmHotkey); Register(4, s.EmojiHotkey);
        Register(5, s.CopyHotkey); Register(6, s.SettingsHotkey);
        Register(7, s.ScreenshotHotkey);
        Register(8, s.ViewHotkey);
        Register(9, s.ModeSwitchHotkey);
    }

    public IReadOnlyList<string> RegistrationFailures => _registrationFailures;

    private void Register(int id, string name)
    {
        if (!Enum.TryParse<Key>(name, true, out var key) ||
            !RegisterHotKey(_handle, id, ModControl, (uint)KeyInterop.VirtualKeyFromKey(key)))
        {
            _registrationFailures.Add($"Strg + {DisplayName(name)}");
            return;
        }
        _registeredIds.Add(id);
    }

    public static string DisplayName(string name) => name.StartsWith('D') && name.Length == 2 ? name[1..] : name;
    private IntPtr WndProc(IntPtr h, int msg, IntPtr w, IntPtr l, ref bool handled)
    {
        if (msg != WmHotkey) return IntPtr.Zero;
        handled = true;
        switch (w.ToInt32())
        {
            case 1: WorkflowRequested?.Invoke(WorkflowMode.Transcription); break;
            case 2: WorkflowRequested?.Invoke(WorkflowMode.Improve); break;
            case 3: WorkflowRequested?.Invoke(WorkflowMode.Calm); break;
            case 4: WorkflowRequested?.Invoke(WorkflowMode.Emoji); break;
            case 5: CopyResult?.Invoke(); break;
            case 6: OpenSettings?.Invoke(); break;
            case 7: ScreenshotRequested?.Invoke(); break;
            case 8: ToggleViewRequested?.Invoke(); break;
            case 9: ToggleTranscriptionModeRequested?.Invoke(); break;
        }
        return IntPtr.Zero;
    }
    public void Dispose() { foreach (var id in _registeredIds) UnregisterHotKey(_handle, id); _source.RemoveHook(WndProc); }
    [DllImport("user32.dll")] private static extern bool RegisterHotKey(IntPtr h, int id, uint mod, uint key);
    [DllImport("user32.dll")] private static extern bool UnregisterHotKey(IntPtr h, int id);
}
