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

        var forceWhatsNew = e.Args.Contains("--show-whats-new", StringComparer.OrdinalIgnoreCase);
        var startInTray = e.Args.Contains("--start-in-tray", StringComparer.OrdinalIgnoreCase);
        MainWindow = new MainWindow(forceWhatsNew, startInTray);
        MainWindow.Show();
    }
}

