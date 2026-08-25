using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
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

    private const double ExpandedCompactWidth = 760;
    private const double CollapsedCompactWidth = 130;
    private const double CompactHeight = 58;

    [DllImport("gdi32.dll")]
    private static extern IntPtr CreateRoundRectRgn(int left, int top, int right, int bottom,
        int ellipseWidth, int ellipseHeight);

    [DllImport("gdi32.dll")]
    private static extern bool DeleteObject(IntPtr handle);

    [DllImport("user32.dll")]
    private static extern int SetWindowRgn(IntPtr window, IntPtr region, bool redraw);

    private static readonly string[] AvailableHotkeys =
        [.. Enumerable.Range(1, 12).Select(i => $"F{i}"),
         .. Enumerable.Range('A', 26).Select(i => ((char)i).ToString()),
         .. Enumerable.Range(0, 10).Select(i => $"D{i}"), "Space"];
    private readonly AudioRecorder _recorder = new();
    private readonly ModelManager _models = new();
    private readonly SettingsService _settingsService = new();
    private readonly CredentialService _credentials = new();
    private readonly UpdateService _updates = new();
    private readonly AutostartService _autostart = new();
    private readonly ArchiveService _archive = new();
    private AppSettings _settings;
    private GlobalHotkeyService? _hotkeys;
    private TrayIconService? _tray;
    private HelpWindow? _helpWindow;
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
    private double _normalHeight = 700;
    private HardwareProfile? _hardwareProfile;
    private bool _updateCheckRunning;
    private ForegroundTarget? _pasteTarget;
    private Guid? _currentArchiveId;
    private ArchiveWindow? _archiveWindow;
    private readonly bool _startInTrayRequested;
    private System.Windows.Point _compactPointerDown;
    private bool _compactPointerActive;
    private bool _compactPointerMoved;

    public MainWindow(bool forceWhatsNew = false, bool startInTray = false)
    {
        DataMigrationService.MigratePreviousName();
        InitializeComponent();
        _startInTrayRequested = startInTray;
        Title = $"speak-IT {UpdateService.VersionLabel(_updates.CurrentVersion)}";
        if (_startInTrayRequested)
        {
            WindowState = WindowState.Minimized;
            ShowInTaskbar = false;
        }
        _settings = _settingsService.Load();
        OfflineModelCombo.ItemsSource = ModelManager.AvailableModels;
        _models.SelectedModelId = _settings.OfflineModel;
        foreach (var combo in new[] { TranscriptionHotkeyCombo, ImproveHotkeyCombo, CalmHotkeyCombo, EmojiHotkeyCombo, CopyHotkeyCombo, SettingsHotkeyCombo, ScreenshotHotkeyCombo, ViewHotkeyCombo, ModeSwitchHotkeyCombo })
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
            if (_startInTrayRequested) MinimizeToTray();
            else if (_settings.CompactViewEnabled) EnterCompactView();
        };
        Loaded += async (_, _) =>
        {
            ShowWhatsNewIfNeeded(forceWhatsNew);
            if (_settings.AutomaticUpdateCheckEnabled) await CheckForUpdatesAsync(false);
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
        OnlineModelCombo.SelectedIndex = _settings.OnlineModel switch
        {
            "gpt-4o-transcribe" => 1,
            "gpt-4o-transcribe-diarize" => 2,
            _ => 0
        };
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
        SelectHotkey(ModeSwitchHotkeyCombo, _settings.ModeSwitchHotkey);
        TrayModeCheck.IsChecked = _settings.TrayModeEnabled;
        try
        {
            AutostartCheck.IsChecked = _autostart.IsEnabled;
            _settings.StartWithWindowsEnabled = AutostartCheck.IsChecked == true;
            if (_settings.StartWithWindowsEnabled)
                _settings.AutostartLaunchMode = _autostart.ConfiguredLaunchMode;
        }
        catch
        {
            AutostartCheck.IsChecked = false;
        }
        AutostartModeCombo.SelectedIndex = _settings.AutostartLaunchMode == AutostartLaunchMode.Tray ? 1 : 0;
        VoiceCommandsCheck.IsChecked = _settings.VoiceCommandsEnabled;
        LocalCleanupCheck.IsChecked = _settings.LocalCleanupEnabled;
        AutomaticUpdateCheck.IsChecked = _settings.AutomaticUpdateCheckEnabled;
        UpdateStatusText.Text = _settings.LastSuccessfulUpdateCheck is { } lastCheck
            ? $"Letzte erfolgreiche Prüfung: {lastCheck.ToLocalTime():dd.MM.yyyy HH:mm}."
            : "Noch keine erfolgreiche Updateprüfung gespeichert.";
        AutoPasteCheck.IsChecked = _settings.AutoPasteEnabled;
        AutoArchiveCheck.IsChecked = _settings.AutoArchiveEnabled;
        AutomaticOcrCheck.IsChecked = _settings.AutomaticOcrEnabled;
        DictionaryBox.Text = _settings.CustomDictionary;
        ApplicationProfilesBox.Text = _settings.ApplicationProfiles;
        _hardwareProfile = HardwareProfileService.Detect();
        RefreshHardwareStatus();
        RefreshOnlineSettingsVisibility();
    }

    private static void SelectHotkey(ComboBox combo, string key) =>
        combo.SelectedItem = GlobalHotkeyService.DisplayName(key);

    private static string SelectedHotkey(ComboBox combo)
    {
        var display = combo.SelectedItem?.ToString() ?? "F8";
        return display.Length == 1 && char.IsDigit(display[0]) ? $"D{display}" : display;
    }

    private void ActivateHotkeys(bool requireAll = false)
    {
        _hotkeys?.Dispose();
        _hotkeys = new GlobalHotkeyService(new WindowInteropHelper(this).Handle, _settings);
        if (_hotkeys.RegistrationFailures.Count > 0)
        {
            var unavailable = string.Join(", ", _hotkeys.RegistrationFailures);
            DiagnosticLogService.Write("hotkey-registration-failed", new { Shortcuts = unavailable });
            if (requireAll)
            {
                _hotkeys.Dispose();
                _hotkeys = null;
                throw new InvalidOperationException($"Diese Shortcuts sind bereits belegt: {unavailable}.");
            }
            StatusText.Text = $"Nicht verfügbare Shortcuts: {unavailable}. Die übrigen Shortcuts bleiben aktiv.";
        }
        _hotkeys.WorkflowRequested += mode => Dispatcher.Invoke(async () => await ToggleRecordingAsync(mode));
        _hotkeys.CopyResult += () => Dispatcher.BeginInvoke(CopyResult);
        _hotkeys.OpenSettings += () => Dispatcher.Invoke(OpenSettings);
        _hotkeys.ScreenshotRequested += () => Dispatcher.Invoke(CaptureScreenshot);
        _hotkeys.ToggleViewRequested += () => Dispatcher.Invoke(ToggleWindowView);
        _hotkeys.ToggleTranscriptionModeRequested += () => Dispatcher.Invoke(ToggleTranscriptionMode);
    }

    private void RefreshState()
    {
        CompactModeButton.Content = _settings.Mode == TranscriptionMode.Offline ? "Lokal" : "API";
        CompactModeButton.Background = new SolidColorBrush(_settings.Mode == TranscriptionMode.Offline
            ? Color.FromRgb(52, 57, 68) : Color.FromRgb(255, 204, 51));
        CompactModeButton.Foreground = new SolidColorBrush(_settings.Mode == TranscriptionMode.Offline
            ? Color.FromRgb(255, 255, 255) : Color.FromRgb(17, 19, 24));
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
            RefreshHardwareStatus();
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
                _pasteTarget = DirectPasteService.CaptureTarget();
                var profile = _pasteTarget is null ? null : ApplicationProfileService.Find(_settings.ApplicationProfiles, _pasteTarget.ProcessName);
                if (profile is not null) mode = profile.Workflow;
                _activeWorkflow = mode;
                _currentArchiveId = null;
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
            await ProcessAudioAsync(audioPath, _activeWorkflow);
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

    private async Task ProcessAudioAsync(string audioPath, WorkflowMode workflow)
    {
        if (_settings.Mode == TranscriptionMode.Offline)
        {
            StatusText.Text = "Transkription läuft vollständig lokal …";
            ResultText.Text = await new LocalTranscriptionService(_models.ModelPath).TranscribeAsync(audioPath, "de");
        }
        else
        {
            var apiKey = _credentials.LoadApiKey() ?? throw new InvalidOperationException("OpenAI API-Key fehlt.");
            StatusText.Text = $"Online-Transkription mit {_settings.OnlineModel} läuft …";
            ResultText.Text = await new OnlineTranscriptionService().TranscribeAsync(audioPath, apiKey, _settings.OnlineModel);
        }

        if (_settings.VoiceCommandsEnabled) ResultText.Text = VoiceCommandProcessor.Process(ResultText.Text);
        if (_settings.LocalCleanupEnabled) ResultText.Text = LocalTextCleanupService.Clean(ResultText.Text);
        if (workflow != WorkflowMode.Transcription)
        {
            var apiKey = _credentials.LoadApiKey() ?? throw new InvalidOperationException("Für diesen Modus wird ein OpenAI API-Key benötigt.");
            StatusHeadline.Text = "Text wird verbessert";
            ResultText.Text = await new TextWorkflowService().ApplyAsync(ResultText.Text, workflow, apiKey);
        }
        ResultText.Text = CustomDictionaryProcessor.Apply(ResultText.Text, _settings.CustomDictionary);
        CopyResult();

        var profile = _pasteTarget is null ? null : ApplicationProfileService.Find(_settings.ApplicationProfiles, _pasteTarget.ProcessName);
        var shouldPaste = profile?.AutoPaste ?? _settings.AutoPasteEnabled;
        if (shouldPaste && _pasteTarget is not null && !_pasteTarget.ProcessName.Equals(Environment.ProcessPath is null ? string.Empty : System.IO.Path.GetFileName(Environment.ProcessPath), StringComparison.OrdinalIgnoreCase))
        {
            try
            {
                DirectPasteService.Paste(_pasteTarget);
                StatusText.Text = $"Fertig – Text wurde in {_pasteTarget.ProcessName} eingefügt.";
            }
            catch (Exception ex)
            {
                DiagnosticLogService.Write("paste-failed", new { _pasteTarget.ProcessName, Error = ex.Message });
                StatusText.Text = $"Text ist in der Zwischenablage. Automatisches Einfügen fehlgeschlagen: {ex.Message}";
            }
        }
        else StatusText.Text = "Fertig – Text wurde in die Zwischenablage kopiert.";

        if (_settings.AutoArchiveEnabled) SaveCurrentArchive(false);
    }

    private async void ImportMedia_Click(object sender, RoutedEventArgs e)
    {
        if (_busy || _recording) return;
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Title = "Audio- oder Videodatei transkribieren",
            Filter = "Medien|*.wav;*.mp3;*.m4a;*.aac;*.wma;*.flac;*.mp4;*.mov;*.mkv;*.webm|Alle Dateien|*.*"
        };
        if (dialog.ShowDialog(this) != true) return;
        _busy = true; RefreshState();
        string? wav = null;
        try
        {
            _pasteTarget = null;
            _currentArchiveId = null;
            StatusHeadline.Text = "Medienimport"; StatusText.Text = "Tonspur wird für Whisper vorbereitet …";
            wav = await MediaImportService.ConvertToWhisperWavAsync(dialog.FileName);
            await ProcessAudioAsync(wav, SelectedWorkflow());
        }
        catch (Exception ex) { StatusText.Text = $"Datei konnte nicht transkribiert werden: {ex.Message}"; }
        finally { if (wav is not null) File.Delete(wav); _busy = false; RefreshState(); }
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

    private async void CaptureScreenshot()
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
            if (_settings.AutomaticOcrEnabled) await RunOcrAsync();
            if (_settings.AutoArchiveEnabled) SaveCurrentArchive(false);
        }
        else if (!string.IsNullOrWhiteSpace(overlay.ErrorMessage))
            StatusText.Text = $"Screenshot fehlgeschlagen: {overlay.ErrorMessage}";
    }

    private void CompactScreenshot_Click(object sender, RoutedEventArgs e) => CaptureScreenshot();

    private async void RunOcr_Click(object sender, RoutedEventArgs e) => await RunOcrAsync();

    private async Task RunOcrAsync()
    {
        if (_capturedScreenshot is null || _busy) return;
        _busy = true;
        try
        {
            StatusText.Text = "Screenshot wird vollständig offline gelesen …";
            var recognized = await OfflineOcrService.RecognizeAsync(_capturedScreenshot);
            if (string.IsNullOrWhiteSpace(recognized)) StatusText.Text = "Im Screenshot wurde kein Text erkannt.";
            else
            {
                ResultText.Text = string.IsNullOrWhiteSpace(ResultText.Text) ? recognized : ResultText.Text.TrimEnd() + Environment.NewLine + Environment.NewLine + recognized;
                CopyTextToClipboard("Erkannter Bildtext wurde ergänzt und kopiert.");
            }
        }
        catch (Exception ex) { StatusText.Text = $"Offline-OCR fehlgeschlagen: {ex.Message}"; }
        finally { _busy = false; RefreshState(); }
    }

    private void SaveArchive_Click(object sender, RoutedEventArgs e) => SaveCurrentArchive(true);

    private void SaveCurrentArchive(bool showStatus)
    {
        if (string.IsNullOrWhiteSpace(ResultText.Text) && _capturedScreenshot is null) { if (showStatus) StatusText.Text = "Es gibt noch keinen Text oder Screenshot zum Archivieren."; return; }
        var source = _pasteTarget?.ProcessName ?? "speak-IT";
        var entry = _archive.Save(_currentArchiveId, string.Empty, source, _activeWorkflow.ToString(), ResultText.Text, _capturedScreenshot);
        _currentArchiveId = entry.Id;
        if (showStatus) StatusText.Text = "Ergebnis wurde lokal verschlüsselt im Archiv gespeichert.";
    }

    private void OpenArchive_Click(object sender, RoutedEventArgs e) => OpenArchive();

    private void OpenArchive()
    {
        if (_archiveWindow is { IsLoaded: true }) { _archiveWindow.Activate(); return; }
        _archiveWindow = new ArchiveWindow(); _archiveWindow.Closed += (_, _) => _archiveWindow = null; _archiveWindow.Show();
    }

    private void ToggleTranscriptionMode_Click(object sender, RoutedEventArgs e) => ToggleTranscriptionMode();

    private void ToggleTranscriptionMode()
    {
        if (_recording || _busy)
        {
            StatusText.Text = "Der Transkriptionsmodus kann während einer Aufnahme oder Verarbeitung nicht gewechselt werden.";
            return;
        }

        _settings.Mode = _settings.Mode == TranscriptionMode.Offline
            ? TranscriptionMode.Online : TranscriptionMode.Offline;
        ModeCombo.SelectedIndex = _settings.Mode == TranscriptionMode.Offline ? 0 : 1;
        _settingsService.Save(_settings);
        RefreshOnlineSettingsVisibility();
        RefreshState();
        StatusText.Text = _settings.Mode == TranscriptionMode.Offline
            ? "Lokales Whisper-Modell aktiviert."
            : "API-Modell aktiviert.";
    }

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

    private void Help_Click(object sender, RoutedEventArgs e) => OpenHelp();

    private void MainWindow_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (e.Key != System.Windows.Input.Key.F1) return;
        e.Handled = true;
        OpenHelp();
    }

    private void OpenHelp()
    {
        if (_helpWindow is { IsLoaded: true })
        {
            if (_helpWindow.WindowState == WindowState.Minimized)
                _helpWindow.WindowState = WindowState.Normal;
            _helpWindow.Show();
            _helpWindow.Activate();
            return;
        }

        _helpWindow = new HelpWindow();
        _helpWindow.Closed += (_, _) => _helpWindow = null;
        _helpWindow.Show();
        _helpWindow.Activate();
    }

    private void ShowWhatsNewIfNeeded(bool force)
    {
        var version = UpdateService.VersionLabel(_updates.CurrentVersion);
        if (!WhatsNewService.ShouldShow(version, _settings.LastSeenWhatsNewVersion, force)) return;

        var window = new WhatsNewWindow(version, WhatsNewService.GetItems(version)) { Owner = this };
        window.ShowDialog();
        _settings.LastSeenWhatsNewVersion = version;
        _settingsService.Save(_settings);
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
        ApplyCompactBarState();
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
        ApplyCompactWindowRegion();
        Activate();
    }

    private void ShowNormalView()
    {
        if (_currentView == WindowView.Compact) SaveCompactPosition();
        ClearCompactWindowRegion();
        Show();
        WindowState = WindowState.Normal;
        Topmost = false;
        WindowStyle = WindowStyle.SingleBorderWindow;
        ResizeMode = ResizeMode.CanResize;
        MinWidth = 540; MinHeight = 560;
        Width = Math.Max(620, _normalWidth); Height = Math.Max(560, _normalHeight);
        Left = _normalLeft; Top = _normalTop;
        CompactBar.Visibility = Visibility.Collapsed;
        MainView.Visibility = Visibility.Visible;
        ShowInTaskbar = true;
        _currentView = WindowView.Normal;
        _settings.CompactViewEnabled = false;
        _settingsService.Save(_settings);
        Activate();
    }

    private void ToggleCompactBar_Click(object sender, RoutedEventArgs e)
    {
        _settings.CompactBarCollapsed = !_settings.CompactBarCollapsed;
        ApplyCompactBarState();
        KeepCompactBarOnScreen();
        _settingsService.Save(_settings);
    }

    private void ApplyCompactBarState()
    {
        CompactActions.Visibility = _settings.CompactBarCollapsed ? Visibility.Collapsed : Visibility.Visible;
        CompactDragHint.Visibility = _settings.CompactBarCollapsed ? Visibility.Collapsed : Visibility.Visible;
        Width = _settings.CompactBarCollapsed ? CollapsedCompactWidth : ExpandedCompactWidth;
        Height = CompactHeight;
        ApplyCompactWindowRegion();
    }

    private void KeepCompactBarOnScreen()
    {
        Left = Math.Clamp(Left, SystemParameters.VirtualScreenLeft,
            SystemParameters.VirtualScreenLeft + SystemParameters.VirtualScreenWidth - Width);
        Top = Math.Clamp(Top, SystemParameters.VirtualScreenTop,
            SystemParameters.VirtualScreenTop + SystemParameters.VirtualScreenHeight - Height);
        SaveCompactPosition();
    }

    private void CompactBar_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (e.LeftButton != System.Windows.Input.MouseButtonState.Pressed) return;
        _compactPointerDown = e.GetPosition(this);
        _compactPointerActive = true;
        _compactPointerMoved = false;
        CompactBar.CaptureMouse();
    }

    private void CompactBar_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
    {
        if (!_compactPointerActive || e.LeftButton != System.Windows.Input.MouseButtonState.Pressed) return;
        var current = e.GetPosition(this);
        if (Math.Abs(current.X - _compactPointerDown.X) < SystemParameters.MinimumHorizontalDragDistance &&
            Math.Abs(current.Y - _compactPointerDown.Y) < SystemParameters.MinimumVerticalDragDistance) return;

        _compactPointerMoved = true;
        _compactPointerActive = false;
        CompactBar.ReleaseMouseCapture();
        try
        {
            DragMove();
            SaveCompactPosition();
        }
        catch (InvalidOperationException) { }
    }

    private void CompactBar_MouseLeftButtonUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (!_compactPointerActive) return;
        _compactPointerActive = false;
        CompactBar.ReleaseMouseCapture();
        if (_settings.CompactBarCollapsed && !_compactPointerMoved)
            ToggleCompactBar_Click(sender, e);
    }

    private void ApplyCompactWindowRegion()
    {
        if (!IsLoaded || _currentView == WindowView.Normal) return;
        var source = PresentationSource.FromVisual(this);
        var scale = source?.CompositionTarget?.TransformToDevice ?? Matrix.Identity;
        var width = Math.Max(1, (int)Math.Ceiling(Width * scale.M11));
        var height = Math.Max(1, (int)Math.Ceiling(Height * scale.M22));
        var radius = Math.Max(1, (int)Math.Ceiling(12 * Math.Max(scale.M11, scale.M22)));
        var region = CreateRoundRectRgn(0, 0, width + 1, height + 1, radius, radius);
        var handle = new WindowInteropHelper(this).Handle;
        if (handle == IntPtr.Zero || SetWindowRgn(handle, region, true) == 0)
            DeleteObject(region);
    }

    private void ClearCompactWindowRegion()
    {
        var handle = new WindowInteropHelper(this).Handle;
        if (handle != IntPtr.Zero) SetWindowRgn(handle, IntPtr.Zero, true);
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
        if (!_settings.TrayModeEnabled && !_startInTrayRequested) return;
        _tray = new TrayIconService();
        _tray.OpenRequested += () => Dispatcher.Invoke(RestoreFromTray);
        _tray.HelpRequested += () => Dispatcher.Invoke(OpenHelp);
        _tray.ArchiveRequested += () => Dispatcher.Invoke(OpenArchive);
        _tray.WorkflowRequested += mode => Dispatcher.Invoke(async () => await ToggleRecordingAsync(mode));
        _tray.ExitRequested += () => Dispatcher.Invoke(ExitApplication);
    }

    private void RestoreFromTray()
    {
        ShowNormalView();
    }

    internal void RestoreFromSecondInstance()
    {
        DiagnosticLogService.Write("primary-instance-activated");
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

    private void CheckHardware_Click(object sender, RoutedEventArgs e)
    {
        _hardwareProfile = HardwareProfileService.Detect();
        RefreshHardwareStatus();
        StatusText.Text = "Hardware wurde geprüft.";
    }

    private void SelectRecommendedModel_Click(object sender, RoutedEventArgs e)
    {
        _hardwareProfile ??= HardwareProfileService.Detect();
        OfflineModelCombo.SelectedItem = _hardwareProfile.RecommendedModel;
        StatusText.Text = $"{_hardwareProfile.RecommendedModel.DisplayName} wurde als Hardwareempfehlung ausgewählt.";
    }

    private void DeleteModel_Click(object sender, RoutedEventArgs e)
    {
        if (!_models.IsInstalled) return;
        if (System.Windows.MessageBox.Show(
            $"{_models.SelectedModel.DisplayName} wirklich von diesem Computer entfernen? Das Modell kann später erneut heruntergeladen werden.",
            "Whisper-Modell entfernen", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        try
        {
            _models.DeleteSelectedModel();
            StatusText.Text = $"{_models.SelectedModel.DisplayName} wurde entfernt.";
            RefreshHardwareStatus();
            OfflineModelCombo_SelectionChanged(OfflineModelCombo, new SelectionChangedEventArgs(
                Selector.SelectionChangedEvent, Array.Empty<object>(), Array.Empty<object>()));
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Modell konnte nicht entfernt werden: {ex.Message}";
        }
    }

    private void RefreshHardwareStatus()
    {
        if (HardwareStatusText is null) return;
        _hardwareProfile ??= HardwareProfileService.Detect();
        var installed = _models.InstalledModels;
        var installedText = installed.Count == 0
            ? "Keine lokalen Modelle installiert."
            : $"Installiert: {string.Join(", ", installed.Select(model => model.DisplayName))} ({FormatBytes(_models.InstalledBytes)}).";
        HardwareStatusText.Text = $"{_hardwareProfile.Summary}. {installedText}";
        if (DeleteModelButton is not null)
            DeleteModelButton.Visibility = _models.IsInstalled ? Visibility.Visible : Visibility.Collapsed;
    }

    private static string FormatBytes(long bytes) => bytes >= 1_000_000_000
        ? $"{bytes / 1_000_000_000d:0.0} GB"
        : $"{bytes / 1_000_000d:0} MB";

    private async void CheckForUpdates_Click(object sender, RoutedEventArgs e) => await CheckForUpdatesAsync(true);

    private async Task CheckForUpdatesAsync(bool interactive)
    {
        if (_updateCheckRunning) return;
        _updateCheckRunning = true;
        CheckUpdateButton.IsEnabled = false;
        UpdateStatusText.Text = "Update wird geprüft …";
        if (!interactive) StatusText.Text = "speak-IT sucht nach Updates …";
        DiagnosticLogService.Write("update-check-started", new
        {
            Interactive = interactive,
            CurrentVersion = UpdateService.VersionLabel(_updates.CurrentVersion)
        });
        try
        {
            var update = await _updates.CheckAsync();
            _settings.LastSuccessfulUpdateCheck = DateTimeOffset.Now;
            _settingsService.Save(_settings);
            if (update is null)
            {
                UpdateStatusText.Text = $"speak-IT {UpdateService.VersionLabel(_updates.CurrentVersion)} ist aktuell.";
                if (!interactive)
                    StatusText.Text = $"Updateprüfung abgeschlossen: speak-IT {UpdateService.VersionLabel(_updates.CurrentVersion)} ist aktuell.";
                DiagnosticLogService.Write("update-check-current", new
                {
                    CurrentVersion = UpdateService.VersionLabel(_updates.CurrentVersion)
                });
                return;
            }

            UpdateStatusText.Text = $"speak-IT {UpdateService.VersionLabel(update.Version)} ist verfügbar.";
            var availableVersion = UpdateService.VersionLabel(update.Version);
            DiagnosticLogService.Write("update-available", new
            {
                CurrentVersion = UpdateService.VersionLabel(_updates.CurrentVersion),
                AvailableVersion = availableVersion,
                update.TagName
            });
            if (_currentView == WindowView.Tray || !IsVisible || WindowState == WindowState.Minimized)
                RestoreFromTray();
            var prompt = new UpdateAvailableWindow(UpdateService.VersionLabel(_updates.CurrentVersion), availableVersion)
            {
                Owner = this
            };
            if (prompt.ShowDialog() != true || !prompt.PerformNow)
            {
                UpdateStatusText.Text = $"speak-IT {availableVersion} ist verfügbar – Update wurde auf später verschoben.";
                return;
            }

            var actionDialog = new UpdateActionWindow { Owner = this };
            if (actionDialog.ShowDialog() != true || actionDialog.Choice == UpdateActionChoice.Cancel)
            {
                UpdateStatusText.Text = $"speak-IT {availableVersion} ist verfügbar – Update wurde abgebrochen.";
                return;
            }

            string? selectedTarget = null;
            if (actionDialog.Choice == UpdateActionChoice.DownloadOnly)
            {
                var downloads = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
                var saveDialog = new Microsoft.Win32.SaveFileDialog
                {
                    Title = "speak-IT Update speichern",
                    FileName = $"speak-IT-Setup-{availableVersion}.exe",
                    DefaultExt = ".exe",
                    Filter = "Windows-Installer (*.exe)|*.exe",
                    AddExtension = true,
                    OverwritePrompt = true,
                    InitialDirectory = Directory.Exists(downloads) ? downloads : null
                };
                if (saveDialog.ShowDialog(this) != true)
                {
                    UpdateStatusText.Text = $"speak-IT {availableVersion} ist verfügbar – kein Speicherort ausgewählt.";
                    return;
                }
                selectedTarget = saveDialog.FileName;
            }

            UpdateProgress.Visibility = Visibility.Visible;
            var progress = new Progress<double>(value =>
            {
                UpdateProgress.Value = value;
                UpdateStatusText.Text = $"Update wird heruntergeladen und geprüft: {value:0}%";
            });
            var installer = await _updates.DownloadVerifiedInstallerAsync(update, progress, targetPath: selectedTarget);
            if (actionDialog.Choice == UpdateActionChoice.DownloadOnly)
            {
                UpdateStatusText.Text = $"Update wurde geprüft und gespeichert: {installer}";
                System.Windows.MessageBox.Show(
                    $"Das geprüfte Update wurde erfolgreich gespeichert:\n\n{installer}",
                    "speak-IT Update gespeichert", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            UpdateStatusText.Text = "Download und SHA-256-Prüfung erfolgreich. Installation wird gestartet …";
            UpdateService.StartInstaller(installer);
            ExitApplication();
        }
        catch (Exception ex)
        {
            DiagnosticLogService.Write("update-check-failed", new
            {
                Interactive = interactive,
                Error = ex.Message
            });
            UpdateStatusText.Text = interactive
                ? $"Updateprüfung fehlgeschlagen: {ex.Message}"
                : "Updateprüfung derzeit nicht möglich. Der Offlinebetrieb bleibt verfügbar.";
            if (!interactive)
                StatusText.Text = "Updateprüfung derzeit nicht möglich. Der Offlinebetrieb bleibt verfügbar.";
        }
        finally
        {
            _updateCheckRunning = false;
            CheckUpdateButton.IsEnabled = true;
            UpdateProgress.Visibility = Visibility.Collapsed;
        }
    }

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
        RefreshHardwareStatus();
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
            SelectedHotkey(CopyHotkeyCombo), SelectedHotkey(SettingsHotkeyCombo), SelectedHotkey(ScreenshotHotkeyCombo), SelectedHotkey(ViewHotkeyCombo), SelectedHotkey(ModeSwitchHotkeyCombo)
        };
        if (selectedHotkeys.Distinct(StringComparer.OrdinalIgnoreCase).Count() != selectedHotkeys.Length)
        {
            StatusText.Text = "Jede Aktion benötigt eine eigene Shortcut-Taste.";
            return;
        }
        var previousHotkeys = new[] { _settings.TranscriptionHotkey, _settings.ImproveHotkey, _settings.CalmHotkey, _settings.EmojiHotkey, _settings.CopyHotkey, _settings.SettingsHotkey, _settings.ScreenshotHotkey, _settings.ViewHotkey, _settings.ModeSwitchHotkey };
        _settings.Mode = ModeCombo.SelectedIndex == 1 ? TranscriptionMode.Online : TranscriptionMode.Offline;
        _settings.OfflineModel = _models.SelectedModel.Id;
        _settings.OnlineModel = (OnlineModelCombo.SelectedItem as ComboBoxItem)?.Tag?.ToString()
            ?? "gpt-4o-mini-transcribe";
        _settings.TranscriptionHotkey = selectedHotkeys[0]; _settings.ImproveHotkey = selectedHotkeys[1];
        _settings.CalmHotkey = selectedHotkeys[2]; _settings.EmojiHotkey = selectedHotkeys[3];
        _settings.CopyHotkey = selectedHotkeys[4]; _settings.SettingsHotkey = selectedHotkeys[5];
        _settings.ScreenshotHotkey = selectedHotkeys[6];
        _settings.ViewHotkey = selectedHotkeys[7];
        _settings.ModeSwitchHotkey = selectedHotkeys[8];
        _settings.TrayModeEnabled = TrayModeCheck.IsChecked == true;
        var previousAutostart = _settings.StartWithWindowsEnabled;
        var previousAutostartMode = _settings.AutostartLaunchMode;
        _settings.StartWithWindowsEnabled = AutostartCheck.IsChecked == true;
        _settings.AutostartLaunchMode = (AutostartModeCombo.SelectedItem as ComboBoxItem)?.Tag?.ToString() == "Tray"
            ? AutostartLaunchMode.Tray
            : AutostartLaunchMode.Window;
        _settings.VoiceCommandsEnabled = VoiceCommandsCheck.IsChecked == true;
        _settings.LocalCleanupEnabled = LocalCleanupCheck.IsChecked == true;
        _settings.AutomaticUpdateCheckEnabled = AutomaticUpdateCheck.IsChecked == true;
        _settings.AutoPasteEnabled = AutoPasteCheck.IsChecked == true;
        _settings.AutoArchiveEnabled = AutoArchiveCheck.IsChecked == true;
        _settings.AutomaticOcrEnabled = AutomaticOcrCheck.IsChecked == true;
        _settings.CustomDictionary = DictionaryBox.Text;
        _settings.ApplicationProfiles = ApplicationProfilesBox.Text;
        var key = ApiKeyBox.Password.Trim();
        if (string.IsNullOrWhiteSpace(key)) _credentials.DeleteApiKey(); else _credentials.SaveApiKey(key);
        try
        {
            ActivateHotkeys(requireAll: true);
            ConfigureTrayService();
            _autostart.SetEnabled(_settings.StartWithWindowsEnabled, _settings.AutostartLaunchMode);
            _settingsService.Save(_settings);
            StatusText.Text = _settings.StartWithWindowsEnabled
                ? _settings.AutostartLaunchMode == AutostartLaunchMode.Tray
                    ? "Einstellungen gespeichert. speak-IT startet künftig mit Windows im Tray."
                    : "Einstellungen gespeichert. speak-IT startet künftig mit Windows mit geöffnetem Fenster."
                : "Einstellungen gespeichert. Windows-Autostart ist ausgeschaltet.";
        }
        catch (Exception ex)
        {
            _settings.TranscriptionHotkey = previousHotkeys[0]; _settings.ImproveHotkey = previousHotkeys[1];
            _settings.CalmHotkey = previousHotkeys[2]; _settings.EmojiHotkey = previousHotkeys[3];
            _settings.CopyHotkey = previousHotkeys[4]; _settings.SettingsHotkey = previousHotkeys[5];
            _settings.ScreenshotHotkey = previousHotkeys[6];
            _settings.ViewHotkey = previousHotkeys[7];
            _settings.ModeSwitchHotkey = previousHotkeys[8];
            _settings.StartWithWindowsEnabled = previousAutostart;
            _settings.AutostartLaunchMode = previousAutostartMode;
            try { AutostartCheck.IsChecked = _autostart.IsEnabled; } catch { }
            AutostartModeCombo.SelectedIndex = _settings.AutostartLaunchMode == AutostartLaunchMode.Tray ? 1 : 0;
            try { ActivateHotkeys(); } catch { /* The original shortcut may have become unavailable. */ }
            StatusText.Text = $"Einstellungen konnten nicht vollständig gespeichert werden: {ex.Message}";
            return;
        }
        SettingsPanel.Visibility = Visibility.Collapsed;
        RefreshState();
    }
}
