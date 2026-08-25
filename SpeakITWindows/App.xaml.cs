using System.Configuration;
using System.Data;
using System.Windows;
using SpeakITWindows.Services;

namespace SpeakITWindows;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : System.Windows.Application
{
    private SingleInstanceService? _singleInstance;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        if (e.Args.Contains("--enable-autostart", StringComparer.OrdinalIgnoreCase))
        {
            var installerLaunchMode = e.Args.Contains("--start-in-tray", StringComparer.OrdinalIgnoreCase)
                ? AutostartLaunchMode.Tray
                : AutostartLaunchMode.Window;
            new AutostartService().SetEnabled(true, installerLaunchMode);
            Shutdown();
            return;
        }

        if (e.Args.Contains("--disable-autostart", StringComparer.OrdinalIgnoreCase))
        {
            new AutostartService().SetEnabled(false);
            Shutdown();
            return;
        }

        _singleInstance = new SingleInstanceService(() => Dispatcher.BeginInvoke(() =>
        {
            if (MainWindow is MainWindow window) window.RestoreFromSecondInstance();
        }));
        if (!_singleInstance.IsPrimary)
        {
            DiagnosticLogService.Write("secondary-instance-blocked");
            _singleInstance.NotifyPrimaryInstance();
            _singleInstance.Dispose();
            _singleInstance = null;
            Shutdown();
            return;
        }

        var forceWhatsNew = e.Args.Contains("--show-whats-new", StringComparer.OrdinalIgnoreCase);
        var startInTray = e.Args.Contains("--start-in-tray", StringComparer.OrdinalIgnoreCase);
        DiagnosticLogService.Write("application-start", new { StartInTray = startInTray });
        MainWindow = new MainWindow(forceWhatsNew, startInTray);
        MainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _singleInstance?.Dispose();
        base.OnExit(e);
    }
}

