using System.Diagnostics;
using System.Runtime.InteropServices;

namespace SpeakITWindows.Services;

public sealed record ForegroundTarget(nint WindowHandle, string ProcessName);

public static class DirectPasteService
{
    public static ForegroundTarget? CaptureTarget()
    {
        var handle = GetForegroundWindow();
        if (handle == 0) return null;
        GetWindowThreadProcessId(handle, out var processId);
        try { return new ForegroundTarget(handle, Process.GetProcessById((int)processId).ProcessName + ".exe"); }
        catch { return null; }
    }

    public static void Paste(ForegroundTarget target)
    {
        if (!IsWindow(target.WindowHandle)) throw new InvalidOperationException("Das ursprüngliche Zielfenster ist nicht mehr geöffnet.");
        SetForegroundWindow(target.WindowHandle);
        Thread.Sleep(80);
        var inputs = new[]
        {
            Key(0x11, 0), Key(0x56, 0), Key(0x56, 0x0002), Key(0x11, 0x0002)
        };
        if (SendInput((uint)inputs.Length, inputs, Marshal.SizeOf<INPUT>()) != inputs.Length)
            throw new InvalidOperationException("Der Text konnte nicht an die Zielanwendung übergeben werden.");
    }

    private static INPUT Key(ushort code, uint flags) => new() { type = 1, U = new InputUnion { ki = new KEYBDINPUT { wVk = code, dwFlags = flags } } };

    [StructLayout(LayoutKind.Sequential)] private struct INPUT { public uint type; public InputUnion U; }
    [StructLayout(LayoutKind.Explicit)] private struct InputUnion { [FieldOffset(0)] public KEYBDINPUT ki; }
    [StructLayout(LayoutKind.Sequential)] private struct KEYBDINPUT { public ushort wVk; public ushort wScan; public uint dwFlags; public uint time; public nint dwExtraInfo; }
    [DllImport("user32.dll")] private static extern nint GetForegroundWindow();
    [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(nint hWnd, out uint processId);
    [DllImport("user32.dll")] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool SetForegroundWindow(nint hWnd);
    [DllImport("user32.dll")] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool IsWindow(nint hWnd);
    [DllImport("user32.dll", SetLastError = true)] private static extern uint SendInput(uint count, INPUT[] inputs, int size);
}
