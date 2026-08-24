using System.Windows;

namespace SpeakITWindows;

public partial class WhatsNewWindow : Window
{
    public WhatsNewWindow(string version, IReadOnlyList<string> items)
    {
        InitializeComponent();
        VersionText.Text = $"Version {version}";
        NewsItems.ItemsSource = items;
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
