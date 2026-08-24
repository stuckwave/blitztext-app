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
            new AutostartService().SetEnabled(true);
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
        MainWindow = new MainWindow(forceWhatsNew);
        MainWindow.Show();
    }
}

