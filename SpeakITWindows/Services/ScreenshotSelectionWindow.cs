using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Point = System.Windows.Point;
using Rectangle = System.Windows.Shapes.Rectangle;
using MediaColor = System.Windows.Media.Color;
using MouseEventArgs = System.Windows.Input.MouseEventArgs;
using Brushes = System.Windows.Media.Brushes;
using Cursors = System.Windows.Input.Cursors;

namespace SpeakITWindows.Services;

public sealed class ScreenshotSelectionWindow : Window
{
    private readonly Canvas _canvas = new();
    private readonly Rectangle _selection = new() { Stroke = Brushes.Gold, StrokeThickness = 2, Fill = new SolidColorBrush(MediaColor.FromArgb(35, 255, 204, 51)) };
    private Point _start;
    public BitmapSource? Result { get; private set; }
    public string? ErrorMessage { get; private set; }

    public ScreenshotSelectionWindow()
    {
        Left = SystemParameters.VirtualScreenLeft; Top = SystemParameters.VirtualScreenTop;
        Width = SystemParameters.VirtualScreenWidth; Height = SystemParameters.VirtualScreenHeight;
        WindowStyle = WindowStyle.None; AllowsTransparency = true; Background = new SolidColorBrush(MediaColor.FromArgb(70, 0, 0, 0));
        Topmost = true; ShowInTaskbar = false; Cursor = Cursors.Cross; Content = _canvas;
        _canvas.Children.Add(_selection); _selection.Visibility = Visibility.Collapsed;
        MouseLeftButtonDown += Start; MouseMove += Move; MouseLeftButtonUp += Finish;
        KeyDown += (_, e) => { if (e.Key == Key.Escape) { DialogResult = false; Close(); } };
    }

    private void Start(object s, MouseButtonEventArgs e) { _start = e.GetPosition(this); _selection.Visibility = Visibility.Visible; CaptureMouse(); }
    private void Move(object s, MouseEventArgs e)
    {
        if (!IsMouseCaptured) return; var p = e.GetPosition(this);
        Canvas.SetLeft(_selection, Math.Min(_start.X, p.X)); Canvas.SetTop(_selection, Math.Min(_start.Y, p.Y));
        _selection.Width = Math.Abs(p.X - _start.X); _selection.Height = Math.Abs(p.Y - _start.Y);
    }
    private void Finish(object s, MouseButtonEventArgs e)
    {
        ReleaseMouseCapture();
        try
        {
            var end = e.GetPosition(this);
            var startScreen = PointToScreen(_start);
            var endScreen = PointToScreen(end);
            var x = (int)Math.Floor(Math.Min(startScreen.X, endScreen.X));
            var y = (int)Math.Floor(Math.Min(startScreen.Y, endScreen.Y));
            var w = Math.Max(1, (int)Math.Ceiling(Math.Abs(endScreen.X - startScreen.X)));
            var h = Math.Max(1, (int)Math.Ceiling(Math.Abs(endScreen.Y - startScreen.Y)));
            Opacity = 0;
            Cursor = Cursors.Arrow;
            Dispatcher.Invoke(() => { }, DispatcherPriority.Render);
            Thread.Sleep(60);

            using var bitmap = new Bitmap(w, h);
            using (var graphics = Graphics.FromImage(bitmap))
                graphics.CopyFromScreen(x, y, 0, 0, bitmap.Size, CopyPixelOperation.SourceCopy);

            var handle = bitmap.GetHbitmap();
            try
            {
                Result = Imaging.CreateBitmapSourceFromHBitmap(
                    handle, IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
                Result.Freeze();
            }
            finally { DeleteObject(handle); }
            DialogResult = true;
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            DialogResult = false;
        }
    }
    [DllImport("gdi32.dll")] private static extern bool DeleteObject(IntPtr value);
}
