using System.Runtime.InteropServices;

namespace SpeakITWindows.Services;

public sealed record HardwareProfile(long RamBytes, int LogicalProcessors, WhisperModel RecommendedModel)
{
    public string RamLabel => $"{RamBytes / 1_073_741_824d:0.0} GB RAM";
    public string Summary => $"{RamLabel}, {LogicalProcessors} logische Prozessoren – empfohlen: {RecommendedModel.DisplayName}";
}

public static class HardwareProfileService
{
    public static HardwareProfile Detect()
    {
        var memory = new MemoryStatusEx();
        if (!GlobalMemoryStatusEx(memory)) memory.TotalPhysical = 0;
        var ramGb = memory.TotalPhysical / 1_073_741_824d;
        var processors = Environment.ProcessorCount;
        var modelId = ramGb switch
        {
            < 6 => "tiny",
            < 10 => "base",
            < 16 => "small",
            < 24 when processors >= 8 => "medium",
            < 24 => "small",
            _ when processors >= 8 => "large-v3-turbo",
            _ => "medium"
        };
        return new HardwareProfile((long)Math.Min(memory.TotalPhysical, (ulong)long.MaxValue), processors,
            ModelManager.AvailableModels.Single(model => model.Id == modelId));
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
    private sealed class MemoryStatusEx
    {
        public uint Length = (uint)Marshal.SizeOf<MemoryStatusEx>();
        public uint MemoryLoad;
        public ulong TotalPhysical;
        public ulong AvailablePhysical;
        public ulong TotalPageFile;
        public ulong AvailablePageFile;
        public ulong TotalVirtual;
        public ulong AvailableVirtual;
        public ulong AvailableExtendedVirtual;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GlobalMemoryStatusEx([In, Out] MemoryStatusEx buffer);
}
