using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using SpeakITWindows.Services;
using Clipboard = System.Windows.Clipboard;
using Color = System.Windows.Media.Color;
using ComboBox = System.Windows.Controls.ComboBox;
using Rectangle = System.Windows.Shapes.Rectangle;

namespace SpeakITWindows;

public partial class MainWindow : Window
{
    private enum WindowView { Normal, Compact, Tray }

    private static readonly string[] AvailableHotkeys =
        [.. Enumerable.Range(1, 12).Select(i => $"F{i}"),
         .. Enumerable.Range('A', 26).Select(i => ((char)i).ToString()),
         .. Enumerable.Range(0, 10).Select(i => $"D{i}"), "Space"];
    private readonly AudioRecorder _recorder = new();
    private readonly ModelManager _models = new();
    private readonly SettingsService _settingsService = new();
    private readonly CredentialService _credentials = new();
    private AppSettings _settings;
    private GlobalHotkeyService? _hotkeys;
    private TrayIconService? _tray;
    private readonly DispatcherTimer _waveTimer = new() { Interval = TimeSpan.FromMilliseconds(90) };
    private readonly Random _random = new();
    private bool _recording;
    private bool _busy;
    private bool _allowExit;
    private BitmapSource? _capturedScreenshot;
    private WindowView _currentView = WindowView.Normal;
    private double _normalLeft;
    private double _normalTop;
    private double _normalWidth = 620;
    private double _normalHeight = 740;

    public MainWindow()
    {
        DataMigrationService.MigratePreviousName();
        InitializeComponent();
        _settings = _settingsService.Load();
        OfflineModelCombo.ItemsSource = ModelManager.AvailableModels;
        _models.SelectedModelId = _settings.OfflineModel;
        foreach (var combo in new[] { TranscriptionHotkeyCombo, ImproveHotkeyCombo, CalmHotkeyCombo, EmojiHotkeyCombo, CopyHotkeyCombo, SettingsHotkeyCombo, ScreenshotHotkeyCombo, ViewHotkeyCombo })
            combo.ItemsSource = AvailableHotkeys.Select(GlobalHotkeyService.DisplayName);
        LoadSettingsIntoControls();
        _waveTimer.Tick += (_, _) => AnimateWaveform();
        RefreshState();
        SourceInitialized += OnSourceInitialized;
        StateChanged += OnWindowStateChanged;
        ContentRendered += (_, _) =>
        {
            _normalLeft = Left; _normalTop = Top;
            _normalWidth = ActualWidth; _normalHeight = ActualHeight;
            if (_settings.CompactViewEnabled) EnterCompactView();
        };
        Closing += OnWindowClosing;
        Closed += (_, _) =>
        {
            _hotkeys?.Dispose();
            _tray?.Dispose();
            _recorder.Dispose();
        };
    }

    private void OnSourceInitialized(object? sender, EventArgs e)
    {
        try
        {
            ActivateHotkeys();
            ConfigureTrayService();
            if (_hotkeys is null) return;
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Globale Shortcuts konnten nicht aktiviert werden: {ex.Message}";
        }
    }

    private void LoadSettingsIntoControls()
    {
        ModeCombo.SelectedIndex = _settings.Mode == TranscriptionMode.Offline ? 0 : 1;
        OfflineModelCombo.SelectedItem = ModelManager.AvailableModels.FirstOrDefault(model => model.Id == _settings.OfflineModel)
            ?? ModelManager.AvailableModels.Single(model => model.Id == "small");
        OnlineModelCombo.SelectedIndex = _settings.OnlineModel == "gpt-4o-transcribe" ? 1 : 0;
        var key = _credentials.LoadApiKey();
        ApiKeyBox.Password = string.IsNullOrWhiteSpace(key) ? string.Empty : key;
        SelectHotkey(TranscriptionHotkeyCombo, _settings.TranscriptionHotkey);
        SelectHotkey(ImproveHotkeyCombo, _settings.ImproveHotkey);
        SelectHotkey(CalmHotkeyCombo, _settings.CalmHotkey);
        SelectHotkey(EmojiHotkeyCombo, _settings.EmojiHotkey);
        SelectHotkey(CopyHotkeyCombo, _settings.CopyHotkey);
        SelectHotkey(SettingsHotkeyCombo, _settings.SettingsHotkey);
        SelectHotkey(ScreenshotHotkeyCombo, _settings.ScreenshotHotkey);
        SelectHotkey(ViewHotkeyCombo, _settings.ViewHotkey);
        TrayModeCheck.IsChecked = _settings.TrayModeEnabled;
        RefreshOnlineSettingsVisibility();
    }

    private static void SelectHotkey(ComboBox combo, string key) =>
        combo.SelectedItem = GlobalHotkeyService.DisplayName(key);

    private static string SelectedHotkey(ComboBox combo)
    {
        var display = combo.SelectedItem?.ToString() ?? "F8";
        return display.Length == 1 && char.IsDigit(display[0]) ? $"D{display}" : display;
    }

    private void ActivateHotkeys()
    {
        _hotkeys?.Dispose();
        _hotkeys = new GlobalHotkeyService(new WindowInteropHelper(this).Handle, _settings);
        _hotkeys.WorkflowRequested += mode => Dispatcher.Invoke(async () => await ToggleRecordingAsync(mode));
        _hotkeys.CopyResult += () => Dispatcher.BeginInvoke(CopyResult);
        _hotkeys.OpenSettings += () => Dispatcher.Invoke(OpenSettings);
        _hotkeys.ScreenshotRequested += () => Dispatcher.Invoke(CaptureScreenshot);
        _hotkeys.ToggleViewRequested += () => Dispatcher.Invoke(ToggleWindowView);
    }

    private void RefreshState()
    {
        if (!_recording && !_busy)
        {
            StatusHeadline.Text = "Bereit";
            StatusDetail.Text = _settings.Mode == TranscriptionMode.Offline
                ? "Offline-Modus – Audio bleibt auf diesem Computer."
                : "Online-Modus – Transkription über OpenAI.";
            StatusDot.Fill = new SolidColorBrush(Color.FromRgb(34, 197, 94));
            _tray?.SetStatus("bereit");
            ResetWaveform();
        }
        if (_settings.Mode == TranscriptionMode.Offline)
        {
            ModeTitle.Text = "Offline-Modell";
            ModelStatus.Text = _models.IsInstalled
                ? $"Aktiv: {_models.SelectedModel.DisplayName} ({_models.SelectedModel.SizeLabel})"
                : $"Nicht installiert: {_models.SelectedModel.DisplayName} ({_models.SelectedModel.SizeLabel}).";
            DownloadButton.Visibility = _models.IsInstalled ? Visibility.Collapsed : Visibility.Visible;
            DownloadButton.Content = $"{_models.SelectedModel.DisplayName} herunterladen";
            RecordButton.IsEnabled = _models.IsInstalled && !_busy;
        }
        else
        {
            ModeTitle.Text = "Online-Transkription";
            var configured = !string.IsNullOrWhiteSpace(_credentials.LoadApiKey());
            ModelStatus.Text = configured
                ? $"Bereit: {_settings.OnlineModel}"
                : "API-Key fehlt. Bitte in den Einstellungen hinterlegen.";
            DownloadButton.Visibility = Visibility.Collapsed;
            RecordButton.IsEnabled = configured && !_busy;
        }
    }

    private async void DownloadModel_Click(object sender, RoutedEventArgs e)
    {
        if (_models.SelectedModel.ApproximateBytes >= 1_000_000_000 && System.Windows.MessageBox.Show(
            $"{_models.SelectedModel.DisplayName} benötigt ungefähr {_models.SelectedModel.SizeLabel} Speicherplatz und viel Arbeitsspeicher. Jetzt herunterladen?",
            "Großes Whisper-Modell", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        DownloadButton.IsEnabled = false;
        SettingsDownloadButton.IsEnabled = false;
        DownloadProgress.Visibility = Visibility.Visible;
        try
        {
            var progress = new Progress<double>(value =>
            {
                DownloadProgress.Value = value;
                StatusText.Text = $"{_models.SelectedModel.DisplayName} wird heruntergeladen: {value:0}%";
            });
            await _models.DownloadAsync(progress);
            StatusText.Text = "Offline-Modell ist einsatzbereit.";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Download fehlgeschlagen: {ex.Message}";
        }
        finally
        {
            DownloadProgress.Visibility = Visibility.Collapsed;
            DownloadButton.IsEnabled = true;
            SettingsDownloadButton.IsEnabled = true;
            RefreshState();
        }
    }

    private async void Record_Click(object sender, RoutedEventArgs e) => await ToggleRecordingAsync(SelectedWorkflow());

    private WorkflowMode SelectedWorkflow() => Enum.TryParse<WorkflowMode>((WorkflowCombo.SelectedItem as ComboBoxItem)?.Tag?.ToString(), out var mode) ? mode : WorkflowMode.Transcription;

    private WorkflowMode _activeWorkflow = WorkflowMode.Transcription;
    private async Task ToggleRecordingAsync(WorkflowMode mode)
    {
        if (_busy) return;
        if (!_recording)
        {
            if (!RecordButton.IsEnabled) return;
            try
            {
                _activeWorkflow = mode;
                _recorder.Start();
                _recording = true;
                _waveTimer.Start();
                StatusHeadline.Text = "Aufnahme läuft";
                StatusDetail.Text = "Sprich jetzt. Der Hotkey beendet die Aufnahme.";
                StatusDot.Fill = new SolidColorBrush(Color.FromRgb(239, 68, 68));
                _tray?.SetStatus("Aufnahme läuft");
                RecordButton.Content = "Aufnahme stoppen";
                StatusText.Text = $"{_activeWorkflow}: Aufnahme läuft …";
            }
            catch (Exception ex)
            {
                StatusText.Text = $"Mikrofon konnte nicht gestartet werden: {ex.Message}";
            }
            return;
        }

        _recording = false;
        _busy = true;
        _waveTimer.Stop();
        StatusHeadline.Text = "Transkription";
        StatusDetail.Text = _settings.Mode == TranscriptionMode.Offline
            ? "Das lokale Whisper-Modell verarbeitet die Aufnahme."
            : "Die Aufnahme wird durch OpenAI transkribiert.";
        StatusDot.Fill = new SolidColorBrush(Color.FromRgb(255, 204, 51));
        _tray?.SetStatus("Transkription läuft");
        RecordButton.IsEnabled = false;
        RecordButton.Content = "Verarbeite …";
        string? audioPath = null;
        try
        {
            audioPath = await _recorder.StopAsync();
            if (_settings.Mode == TranscriptionMode.Offline)
            {
                StatusText.Text = "Transkription läuft vollständig lokal …";
                ResultText.Text = await new LocalTranscriptionService(_models.ModelPath)
                    .TranscribeAsync(audioPath, "de");
            }
            else
            {
                var apiKey = _credentials.LoadApiKey()
                    ?? throw new InvalidOperationException("OpenAI API-Key fehlt.");
                StatusText.Text = $"Online-Transkription mit {_settings.OnlineModel} läuft …";
                ResultText.Text = await new OnlineTranscriptionService()
                    .TranscribeAsync(audioPath, apiKey, _settings.OnlineModel);
            }

            if (_activeWorkflow != WorkflowMode.Transcription)
            {
                var apiKey = _credentials.LoadApiKey() ?? throw new InvalidOperationException("Für diesen Modus wird ein OpenAI API-Key benötigt.");
                StatusHeadline.Text = "Text wird verbessert";
                ResultText.Text = await new TextWorkflowService().ApplyAsync(ResultText.Text, _activeWorkflow, apiKey);
            }
            CopyResult();
            StatusText.Text = "Fertig – Text wurde in die Zwischenablage kopiert.";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Transkription fehlgeschlagen: {ex.Message}";
        }
        finally
        {
            if (audioPath is not null) File.Delete(audioPath);
            _busy = false;
            RecordButton.Content = "Aufnahme starten";
            RefreshState();
        }
    }

    private void Copy_Click(object sender, RoutedEventArgs e) => CopyResult();

    private void CopyResult()
    {
        if (!string.IsNullOrWhiteSpace(ResultText.Text))
        {
            CopyTextToClipboard("Text kopiert. Der Screenshot bleibt in speak-IT bereit.");
            return;
        }
        if (_capturedScreenshot is not null) CopyScreenshotToClipboard();
    }

    private void CopyTextToClipboard(string successMessage = "Text kopiert.")
    {
        if (string.IsNullOrWhiteSpace(ResultText.Text)) return;
        var text = ResultText.Text;
        SetClipboardData(() =>
        {
            Clipboard.SetText(text, System.Windows.TextDataFormat.UnicodeText);
            Clipboard.Flush();
        }, successMessage);
    }

    private void CopyScreenshotToClipboard()
    {
        if (_capturedScreenshot is null) return;
        SetClipboardData(() =>
        {
            Clipboard.SetImage(_capturedScreenshot);
            Clipboard.Flush();
        }, "Screenshot in die Zwischenablage kopiert.");
    }

    private void SetClipboardData(Action writeClipboard, string successMessage)
    {
        try
        {
            Exception? lastError = null;
            for (var attempt = 0; attempt < 5; attempt++)
            {
                try
                {
                    writeClipboard();
                    StatusText.Text = successMessage;
                    return;
                }
                catch (COMException ex)
                {
                    lastError = ex;
                    Thread.Sleep(40 * (attempt + 1));
                }
            }
            throw new InvalidOperationException("Die Windows-Zwischenablage ist momentan belegt.", lastError);
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Kopieren fehlgeschlagen: {ex.Message} Bitte erneut versuchen.";
        }
    }

    private void CaptureScreenshot()
    {
        var overlay = new ScreenshotSelectionWindow();
        if (overlay.ShowDialog() == true && overlay.Result is not null)
        {
            _capturedScreenshot = overlay.Result;
            ScreenshotPreview.Source = _capturedScreenshot;
            ScreenshotPanel.Visibility = Visibility.Visible;
            if (!string.IsNullOrWhiteSpace(ResultText.Text))
                CopyTextToClipboard("Text ist in der Zwischenablage. Der Screenshot liegt in speak-IT bereit.");
            else
                StatusText.Text = "Screenshot liegt in speak-IT zum Kopieren bereit.";
        }
        else if (!string.IsNullOrWhiteSpace(overlay.ErrorMessage))
            StatusText.Text = $"Screenshot fehlgeschlagen: {overlay.ErrorMessage}";
    }

    private void CompactScreenshot_Click(object sender, RoutedEventArgs e) => CaptureScreenshot();

    private void CopyScreenshot_Click(object sender, RoutedEventArgs e) => CopyScreenshotToClipboard();

    private void RemoveScreenshot_Click(object sender, RoutedEventArgs e)
    {
        _capturedScreenshot = null;
        ScreenshotPreview.Source = null;
        ScreenshotPanel.Visibility = Visibility.Collapsed;
        StatusText.Text = "Screenshot entfernt.";
    }

    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        if (_currentView == WindowView.Compact)
        {
            ShowNormalView();
            SettingsPanel.Visibility = Visibility.Visible;
            return;
        }
        SettingsPanel.Visibility = SettingsPanel.Visibility == Visibility.Visible
            ? Visibility.Collapsed : Visibility.Visible;
    }

    private void OpenSettings()
    {
        RestoreFromTray();
        SettingsPanel.Visibility = Visibility.Visible;
    }

    private void ToggleView_Click(object sender, RoutedEventArgs e) => ToggleWindowView();

    private void CompactView_Click(object sender, RoutedEventArgs e) => EnterCompactView();

    private void ToggleWindowView()
    {
        if (_currentView == WindowView.Tray || !IsVisible)
        {
            ShowNormalView();
            return;
        }

        if (_currentView == WindowView.Normal)
        {
            EnterCompactView();
            return;
        }

        if (_settings.TrayModeEnabled) MinimizeToTray();
        else ShowNormalView();
    }

    private void EnterCompactView()
    {
        if (_currentView == WindowView.Normal)
        {
            _normalLeft = Left; _normalTop = Top;
            _normalWidth = ActualWidth; _normalHeight = ActualHeight;
        }

        WindowState = WindowState.Normal;
        MainView.Visibility = Visibility.Collapsed;
        CompactBar.Visibility = Visibility.Visible;
        WindowStyle = WindowStyle.None;
        ResizeMode = ResizeMode.NoResize;
        MinWidth = 0; MinHeight = 0;
        Width = 760; Height = 58;
        Topmost = true;
        ShowInTaskbar = true;
        Show();

        var left = _settings.CompactLeft ?? _normalLeft;
        var top = _settings.CompactTop ?? _normalTop;
        Left = Math.Clamp(left, SystemParameters.VirtualScreenLeft,
            SystemParameters.VirtualScreenLeft + SystemParameters.VirtualScreenWidth - Width);
        Top = Math.Clamp(top, SystemParameters.VirtualScreenTop,
            SystemParameters.VirtualScreenTop + SystemParameters.VirtualScreenHeight - Height);
        _currentView = WindowView.Compact;
        _settings.CompactViewEnabled = true;
        _settingsService.Save(_settings);
        Activate();
    }

    private void ShowNormalView()
    {
        if (_currentView == WindowView.Compact) SaveCompactPosition();
        Show();
        WindowState = WindowState.Normal;
        Topmost = false;
        WindowStyle = WindowStyle.SingleBorderWindow;
        ResizeMode = ResizeMode.CanResize;
        MinWidth = 540; MinHeight = 600;
        Width = Math.Max(620, _normalWidth); Height = Math.Max(600, _normalHeight);
        Left = _normalLeft; Top = _normalTop;
        CompactBar.Visibility = Visibility.Collapsed;
        MainView.Visibility = Visibility.Visible;
        ShowInTaskbar = true;
        _currentView = WindowView.Normal;
        _settings.CompactViewEnabled = false;
        _settingsService.Save(_settings);
        Activate();
    }

    private void CompactBar_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (e.LeftButton != System.Windows.Input.MouseButtonState.Pressed) return;
        try
        {
            DragMove();
            SaveCompactPosition();
        }
        catch (InvalidOperationException) { }
    }

    private void SaveCompactPosition()
    {
        if (_currentView != WindowView.Compact) return;
        _settings.CompactLeft = Left;
        _settings.CompactTop = Top;
        _settingsService.Save(_settings);
    }

    private Rectangle[] WaveBars => [WaveBar1, WaveBar2, WaveBar3, WaveBar4, WaveBar5, WaveBar6, WaveBar7];

    private void AnimateWaveform()
    {
        foreach (var bar in WaveBars) bar.Height = _random.Next(7, 36);
    }

    private void ResetWaveform()
    {
        var heights = new double[] { 8, 14, 22, 30, 22, 14, 8 };
        for (var i = 0; i < WaveBars.Length; i++) WaveBars[i].Height = heights[i];
    }

    private void ConfigureTrayService()
    {
        _tray?.Dispose();
        _tray = null;
        if (!_settings.TrayModeEnabled) return;
        _tray = new TrayIconService();
        _tray.OpenRequested += () => Dispatcher.Invoke(RestoreFromTray);
        _tray.WorkflowRequested += mode => Dispatcher.Invoke(async () => await ToggleRecordingAsync(mode));
        _tray.ExitRequested += () => Dispatcher.Invoke(ExitApplication);
    }

    private void RestoreFromTray()
    {
        ShowNormalView();
    }

    private void OnWindowStateChanged(object? sender, EventArgs e)
    {
        if (_settings.TrayModeEnabled && WindowState == WindowState.Minimized) MinimizeToTray();
    }

    private void OnWindowClosing(object? sender, CancelEventArgs e)
    {
        if (_currentView == WindowView.Compact) SaveCompactPosition();
        if (!_settings.TrayModeEnabled || _allowExit) return;
        e.Cancel = true;
        MinimizeToTray();
    }

    private void MinimizeToTray()
    {
        if (_currentView == WindowView.Compact) SaveCompactPosition();
        Hide();
        ShowInTaskbar = false;
        _currentView = WindowView.Tray;
        _tray?.ShowTrayHint();
    }

    private void ExitApplication()
    {
        _allowExit = true;
        Close();
        System.Windows.Application.Current.Shutdown();
    }

    private void ModeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e) => RefreshOnlineSettingsVisibility();

    private void OfflineModelCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (OfflineModelCombo?.SelectedItem is not WhisperModel model) return;
        _models.SelectedModelId = model.Id;
        if (OfflineModelHint is not null)
            OfflineModelHint.Text = _models.IsInstalled
                ? $"Installiert und auswählbar: {model.Description}. Datei: {_models.ModelPath}"
                : $"Noch nicht installiert: {model.Description}. Download ca. {model.SizeLabel}.";
        if (SettingsDownloadButton is not null)
        {
            SettingsDownloadButton.Visibility = _models.IsInstalled ? Visibility.Collapsed : Visibility.Visible;
            SettingsDownloadButton.Content = $"{model.DisplayName} herunterladen";
        }
        RefreshState();
    }

    private void RefreshOnlineSettingsVisibility()
    {
        if (OnlineSettings is null || ModeCombo is null) return;
        OnlineSettings.Visibility = ModeCombo.SelectedIndex == 1 ? Visibility.Visible : Visibility.Collapsed;
        if (OfflineSettings is not null)
            OfflineSettings.Visibility = ModeCombo.SelectedIndex == 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void SaveSettings_Click(object sender, RoutedEventArgs e)
    {
        var selectedHotkeys = new[]
        {
            SelectedHotkey(TranscriptionHotkeyCombo), SelectedHotkey(ImproveHotkeyCombo), SelectedHotkey(CalmHotkeyCombo), SelectedHotkey(EmojiHotkeyCombo),
            SelectedHotkey(CopyHotkeyCombo), SelectedHotkey(SettingsHotkeyCombo), SelectedHotkey(ScreenshotHotkeyCombo), SelectedHotkey(ViewHotkeyCombo)
        };
        if (selectedHotkeys.Distinct(StringComparer.OrdinalIgnoreCase).Count() != selectedHotkeys.Length)
        {
            StatusText.Text = "Jede Aktion benötigt eine eigene Shortcut-Taste.";
            return;
        }
        var previousHotkeys = new[] { _settings.TranscriptionHotkey, _settings.ImproveHotkey, _settings.CalmHotkey, _settings.EmojiHotkey, _settings.CopyHotkey, _settings.SettingsHotkey, _settings.ScreenshotHotkey, _settings.ViewHotkey };
        _settings.Mode = ModeCombo.SelectedIndex == 1 ? TranscriptionMode.Online : TranscriptionMode.Offline;
        _settings.OfflineModel = _models.SelectedModel.Id;
        _settings.OnlineModel = (OnlineModelCombo.SelectedItem as ComboBoxItem)?.Tag?.ToString()
            ?? "gpt-4o-mini-transcribe";
        _settings.TranscriptionHotkey = selectedHotkeys[0]; _settings.ImproveHotkey = selectedHotkeys[1];
        _settings.CalmHotkey = selectedHotkeys[2]; _settings.EmojiHotkey = selectedHotkeys[3];
        _settings.CopyHotkey = selectedHotkeys[4]; _settings.SettingsHotkey = selectedHotkeys[5];
        _settings.ScreenshotHotkey = selectedHotkeys[6];
        _settings.ViewHotkey = selectedHotkeys[7];
        _settings.TrayModeEnabled = TrayModeCheck.IsChecked == true;
        var key = ApiKeyBox.Password.Trim();
        if (string.IsNullOrWhiteSpace(key)) _credentials.DeleteApiKey(); else _credentials.SaveApiKey(key);
        try
        {
            ActivateHotkeys();
            ConfigureTrayService();
            _settingsService.Save(_settings);
            StatusText.Text = "Einstellungen und Shortcuts gespeichert.";
        }
        catch (Exception ex)
        {
            _settings.TranscriptionHotkey = previousHotkeys[0]; _settings.ImproveHotkey = previousHotkeys[1];
            _settings.CalmHotkey = previousHotkeys[2]; _settings.EmojiHotkey = previousHotkeys[3];
            _settings.CopyHotkey = previousHotkeys[4]; _settings.SettingsHotkey = previousHotkeys[5];
            _settings.ScreenshotHotkey = previousHotkeys[6];
            _settings.ViewHotkey = previousHotkeys[7];
            try { ActivateHotkeys(); } catch { /* The original shortcut may have become unavailable. */ }
            StatusText.Text = $"Shortcut konnte nicht registriert werden: {ex.Message}";
            return;
        }
        SettingsPanel.Visibility = Visibility.Collapsed;
        RefreshState();
    }
}
