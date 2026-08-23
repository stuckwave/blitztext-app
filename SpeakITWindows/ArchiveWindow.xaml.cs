using System.Windows;
using System.Windows.Controls;
using SpeakITWindows.Services;
using Clipboard = System.Windows.Clipboard;
using MessageBox = System.Windows.MessageBox;

namespace SpeakITWindows;

public partial class ArchiveWindow : Window
{
    private readonly ArchiveService _archive = new();
    private IReadOnlyList<ArchiveEntry> _entries = [];
    private ArchiveEntry? _selected;

    public ArchiveWindow()
    {
        InitializeComponent();
        Reload();
    }

    private void Reload(Guid? select = null)
    {
        _entries = _archive.LoadAll();
        ApplyFilter();
        if (select is not null) EntryList.SelectedItem = EntryList.Items.Cast<ArchiveEntry>().FirstOrDefault(e => e.Id == select);
        else if (EntryList.Items.Count > 0) EntryList.SelectedIndex = 0;
    }

    private void ApplyFilter()
    {
        var query = SearchBox.Text.Trim();
        EntryList.ItemsSource = string.IsNullOrWhiteSpace(query) ? _entries : _entries.Where(entry =>
            entry.Title.Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
            entry.Text.Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
            entry.SourceApplication.Contains(query, StringComparison.CurrentCultureIgnoreCase)).ToList();
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) { ApplyFilter(); if (EntryList.Items.Count > 0) EntryList.SelectedIndex = 0; }
    private void EntryList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _selected = EntryList.SelectedItem as ArchiveEntry;
        TitleBox.Text = _selected?.Title ?? string.Empty;
        TextBox.Text = _selected?.Text ?? string.Empty;
        ScreenshotImage.Source = ArchiveService.DecodeScreenshot(_selected?.ScreenshotPng);
        MetadataText.Text = _selected is null ? "Kein Eintrag ausgewählt." : $"{_selected.Workflow} · {_selected.SourceApplication} · {_selected.CreatedAt:dd.MM.yyyy HH:mm}";
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (_selected is null) return;
        _selected = _selected with { Title = TitleBox.Text.Trim(), Text = TextBox.Text };
        _archive.Save(_selected); Reload(_selected.Id);
    }
    private void CopyText_Click(object sender, RoutedEventArgs e) { if (!string.IsNullOrWhiteSpace(TextBox.Text)) Clipboard.SetText(TextBox.Text); }
    private void CopyImage_Click(object sender, RoutedEventArgs e) { if (ScreenshotImage.Source is System.Windows.Media.Imaging.BitmapSource image) Clipboard.SetImage(image); }
    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (_selected is null || MessageBox.Show($"„{_selected.Title}“ wirklich aus dem lokalen Archiv löschen?", "Archiv-Eintrag löschen", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        _archive.Delete(_selected.Id); _selected = null; Reload();
    }
}
