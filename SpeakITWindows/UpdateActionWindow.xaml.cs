using System.Windows;

namespace SpeakITWindows;

public enum UpdateActionChoice
{
    Cancel,
    DownloadOnly,
    DownloadAndRun
}

public partial class UpdateActionWindow : Window
{
    public UpdateActionChoice Choice { get; private set; } = UpdateActionChoice.Cancel;

    public UpdateActionWindow() => InitializeComponent();

    private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;

    private void DownloadOnly_Click(object sender, RoutedEventArgs e)
    {
        Choice = UpdateActionChoice.DownloadOnly;
        DialogResult = true;
    }

    private void DownloadAndRun_Click(object sender, RoutedEventArgs e)
    {
        Choice = UpdateActionChoice.DownloadAndRun;
        DialogResult = true;
    }
}
