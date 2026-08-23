using System.Drawing;
using System.Windows.Forms;

namespace SpeakITWindows.Services;

public sealed class TrayIconService : IDisposable
{
    private readonly NotifyIcon _icon;

    public event Action? OpenRequested;
    public event Action? HelpRequested;
    public event Action? ArchiveRequested;
    public event Action<WorkflowMode>? WorkflowRequested;
    public event Action? ExitRequested;

    public TrayIconService()
    {
        var menu = new ContextMenuStrip();
        menu.Items.Add("speak-IT öffnen", null, (_, _) => OpenRequested?.Invoke());
        menu.Items.Add("speak-IT", null, (_, _) => WorkflowRequested?.Invoke(WorkflowMode.Transcription));
        menu.Items.Add("speak-IT+", null, (_, _) => WorkflowRequested?.Invoke(WorkflowMode.Improve));
        menu.Items.Add("speak-IT $%&!", null, (_, _) => WorkflowRequested?.Invoke(WorkflowMode.Calm));
        menu.Items.Add("speak-IT :)", null, (_, _) => WorkflowRequested?.Invoke(WorkflowMode.Emoji));
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Hilfe", null, (_, _) => HelpRequested?.Invoke());
        menu.Items.Add("Archiv öffnen", null, (_, _) => ArchiveRequested?.Invoke());
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Beenden", null, (_, _) => ExitRequested?.Invoke());

        _icon = new NotifyIcon
        {
            Icon = Icon.ExtractAssociatedIcon(Environment.ProcessPath!) ?? SystemIcons.Application,
            Text = "speak-IT – bereit",
            ContextMenuStrip = menu,
            Visible = true
        };
        _icon.DoubleClick += (_, _) => OpenRequested?.Invoke();
    }

    public void SetStatus(string status)
    {
        _icon.Text = $"speak-IT – {status}"[..Math.Min(63, $"speak-IT – {status}".Length)];
    }

    public void ShowTrayHint() => _icon.ShowBalloonTip(
        2500, "speak-IT läuft im Tray",
        "Doppelklick öffnet das Fenster. Die globalen Shortcuts bleiben aktiv.",
        ToolTipIcon.Info);

    public void Dispose()
    {
        _icon.Visible = false;
        _icon.Dispose();
    }
}
