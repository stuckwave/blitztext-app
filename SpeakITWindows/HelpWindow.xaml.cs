using System.IO;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using Application = System.Windows.Application;
using Brushes = System.Windows.Media.Brushes;
using Color = System.Windows.Media.Color;
using FontFamily = System.Windows.Media.FontFamily;

namespace SpeakITWindows;

public partial class HelpWindow : Window
{
    private sealed record HelpChapter(string Title, string Markdown)
    {
        public override string ToString() => Title;
    }

    private readonly List<HelpChapter> _chapters;

    public HelpWindow()
    {
        InitializeComponent();
        _chapters = LoadChapters();
        ApplyFilter();
        SearchBox.Focus();
    }

    private static List<HelpChapter> LoadChapters()
    {
        var resource = Application.GetResourceStream(new Uri("Help/windows-anleitung.md", UriKind.Relative));
        if (resource is null)
            return [new("Hilfe nicht verfügbar", "Die eingebettete Anleitung konnte nicht geladen werden.")];

        using var reader = new StreamReader(resource.Stream);
        var markdown = reader.ReadToEnd().Replace("\r\n", "\n");
        var matches = Regex.Matches(markdown, @"(?m)^##\s+(.+)$");
        var chapters = new List<HelpChapter>();

        var introductionEnd = matches.Count > 0 ? matches[0].Index : markdown.Length;
        var introduction = markdown[..introductionEnd].Trim();
        if (introduction.Length > 0) chapters.Add(new("Start", introduction));

        for (var i = 0; i < matches.Count; i++)
        {
            var start = matches[i].Index;
            var end = i + 1 < matches.Count ? matches[i + 1].Index : markdown.Length;
            chapters.Add(new(matches[i].Groups[1].Value.Trim(), markdown[start..end].Trim()));
        }

        return chapters;
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilter();

    private void ApplyFilter()
    {
        var query = SearchBox.Text.Trim();
        var filtered = string.IsNullOrWhiteSpace(query)
            ? _chapters
            : _chapters.Where(chapter =>
                chapter.Title.Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
                chapter.Markdown.Contains(query, StringComparison.CurrentCultureIgnoreCase)).ToList();

        ChapterList.ItemsSource = filtered;
        NoResultsText.Visibility = filtered.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        if (filtered.Count > 0) ChapterList.SelectedIndex = 0;
        else HelpViewer.Document = CreateDocument("# Keine Treffer\n\nVersuche einen anderen Suchbegriff.");
    }

    private void ChapterList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ChapterList.SelectedItem is HelpChapter chapter)
            HelpViewer.Document = CreateDocument(chapter.Markdown);
    }

    private static FlowDocument CreateDocument(string markdown)
    {
        var document = new FlowDocument
        {
            Background = Brushes.Transparent,
            Foreground = new SolidColorBrush(Color.FromRgb(228, 228, 231)),
            FontFamily = new FontFamily("Segoe UI"),
            FontSize = 15,
            PagePadding = new Thickness(4),
            LineHeight = 23
        };

        var inCodeBlock = false;
        var codeLines = new List<string>();
        foreach (var rawLine in markdown.Replace("\r\n", "\n").Split('\n'))
        {
            var line = rawLine.TrimEnd();
            if (line.StartsWith("```", StringComparison.Ordinal))
            {
                if (inCodeBlock)
                {
                    var code = new Paragraph(new Run(string.Join(Environment.NewLine, codeLines)))
                    {
                        FontFamily = new FontFamily("Cascadia Mono, Consolas"), FontSize = 13,
                        Background = new SolidColorBrush(Color.FromRgb(28, 31, 38)),
                        BorderBrush = new SolidColorBrush(Color.FromRgb(52, 57, 68)), BorderThickness = new Thickness(1),
                        Padding = new Thickness(12), Margin = new Thickness(0, 8, 0, 12)
                    };
                    document.Blocks.Add(code);
                    codeLines.Clear();
                }
                inCodeBlock = !inCodeBlock;
                continue;
            }
            if (inCodeBlock) { codeLines.Add(rawLine); continue; }
            if (string.IsNullOrWhiteSpace(line)) continue;

            if (line.StartsWith("### ")) document.Blocks.Add(Heading(line[4..], 19, new Thickness(0, 18, 0, 5)));
            else if (line.StartsWith("## ")) document.Blocks.Add(Heading(line[3..], 25, new Thickness(0, 4, 0, 10)));
            else if (line.StartsWith("# ")) document.Blocks.Add(Heading(line[2..], 30, new Thickness(0, 2, 0, 12)));
            else if (line.StartsWith("- ")) document.Blocks.Add(Body("•  " + line[2..], new Thickness(14, 2, 0, 2)));
            else if (Regex.IsMatch(line, @"^\d+\.\s")) document.Blocks.Add(Body(line, new Thickness(14, 2, 0, 2)));
            else if (line.StartsWith("> "))
            {
                var paragraph = Body(line[2..], new Thickness(8, 8, 0, 8));
                paragraph.BorderBrush = new SolidColorBrush(Color.FromRgb(255, 204, 51));
                paragraph.BorderThickness = new Thickness(3, 0, 0, 0);
                paragraph.Padding = new Thickness(12, 2, 0, 2);
                document.Blocks.Add(paragraph);
            }
            else document.Blocks.Add(Body(line, new Thickness(0, 3, 0, 5)));
        }

        return document;
    }

    private static Paragraph Heading(string text, double size, Thickness margin) => new(new Run(Clean(text)))
    {
        FontSize = size, FontWeight = FontWeights.Bold,
        Foreground = new SolidColorBrush(Color.FromRgb(255, 204, 51)), Margin = margin
    };

    private static Paragraph Body(string text, Thickness margin) => new(new Run(Clean(text)))
    {
        Margin = margin
    };

    private static string Clean(string value) => Regex.Replace(
        Regex.Replace(Regex.Replace(value, @"\[([^\]]+)\]\([^\)]+\)", "$1"), @"\*\*([^*]+)\*\*", "$1"), "`", "");

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
