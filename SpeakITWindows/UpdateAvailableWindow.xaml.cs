using System.Windows;

namespace SpeakITWindows;

public partial class UpdateAvailableWindow : Window
{
    public bool PerformNow { get; private set; }

    public UpdateAvailableWindow(string currentVersion, string availableVersion)
    {
        InitializeComponent();
        VersionText.Text = $"Installiert: {currentVersion}  →  Verfügbar: {availableVersion}";
    }

    private void Later_Click(object sender, RoutedEventArgs e)
    {
        PerformNow = false;
        DialogResult = false;
    }

    private void Now_Click(object sender, RoutedEventArgs e)
    {
        PerformNow = true;
        DialogResult = true;
    }
}
