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
        try
        {
            var target = new ForegroundTarget(handle, Process.GetProcessById((int)processId).ProcessName + ".exe");
            DiagnosticLogService.Write("paste-target-captured", new { target.ProcessName });
            return target;
        }
        catch { return null; }
    }

    public static void Paste(ForegroundTarget target)
    {
        if (!IsWindow(target.WindowHandle)) throw new InvalidOperationException("Das ursprüngliche Zielfenster ist nicht mehr geöffnet.");
        if (!ActivateTargetWindow(target.WindowHandle))
            throw new InvalidOperationException($"{target.ProcessName} konnte nicht wieder in den Vordergrund gebracht werden. Der Text bleibt in der Zwischenablage.");
        var inputs = new[]
        {
            Key(0x11, 0), Key(0x56, 0), Key(0x56, 0x0002), Key(0x11, 0x0002)
        };
        if (SendInput((uint)inputs.Length, inputs, Marshal.SizeOf<INPUT>()) != inputs.Length)
            throw new InvalidOperationException("Der Text konnte nicht an die Zielanwendung übergeben werden.");
        DiagnosticLogService.Write("paste-completed", new { target.ProcessName });
    }

    private static bool ActivateTargetWindow(nint target)
    {
        ShowWindowAsync(target, 9);
        SetForegroundWindow(target);
        BringWindowToTop(target);
        if (GetForegroundWindow() != target)
        {
            var currentThread = GetCurrentThreadId();
            var targetThread = GetWindowThreadProcessId(target, out _);
            var foregroundThread = GetWindowThreadProcessId(GetForegroundWindow(), out _);
            var attachedTarget = targetThread != 0 && targetThread != currentThread &&
                                 AttachThreadInput(currentThread, targetThread, true);
            var attachedForeground = foregroundThread != 0 && foregroundThread != currentThread &&
                                     foregroundThread != targetThread &&
                                     AttachThreadInput(currentThread, foregroundThread, true);
            try
            {
                BringWindowToTop(target);
                SetForegroundWindow(target);
            }
            finally
            {
                if (attachedForeground) AttachThreadInput(currentThread, foregroundThread, false);
                if (attachedTarget) AttachThreadInput(currentThread, targetThread, false);
            }
        }
        for (var attempt = 0; attempt < 10; attempt++)
        {
            if (GetForegroundWindow() == target) return true;
            Thread.Sleep(50);
        }
        return false;
    }

    private static INPUT Key(ushort code, uint flags) => new() { type = 1, U = new InputUnion { ki = new KEYBDINPUT { wVk = code, dwFlags = flags } } };

    [StructLayout(LayoutKind.Sequential)] private struct INPUT { public uint type; public InputUnion U; }
    [StructLayout(LayoutKind.Explicit)] private struct InputUnion { [FieldOffset(0)] public KEYBDINPUT ki; }
    [StructLayout(LayoutKind.Sequential)] private struct KEYBDINPUT { public ushort wVk; public ushort wScan; public uint dwFlags; public uint time; public nint dwExtraInfo; }
    [DllImport("user32.dll")] private static extern nint GetForegroundWindow();
    [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(nint hWnd, out uint processId);
    [DllImport("kernel32.dll")] private static extern uint GetCurrentThreadId();
    [DllImport("user32.dll")] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool AttachThreadInput(uint idAttach, uint idAttachTo, bool attach);
    [DllImport("user32.dll")] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool SetForegroundWindow(nint hWnd);
    [DllImport("user32.dll")] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool ShowWindowAsync(nint hWnd, int command);
    [DllImport("user32.dll")] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool BringWindowToTop(nint hWnd);
    [DllImport("user32.dll")] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool IsWindow(nint hWnd);
    [DllImport("user32.dll", SetLastError = true)] private static extern uint SendInput(uint count, INPUT[] inputs, int size);
}
