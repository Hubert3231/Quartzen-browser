using System.IO;
using System.Media;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace Quartzen;

// Dźwięki zen: szumy i czyste tony, generowane na miejscu (bez internetu).
partial class MainWindow
{
    private Window? _zen;
    private SoundPlayer? _zenPlayer;
    private DispatcherTimer? _zenStop;
    private double _zenVolume = 0.3;

    private static MemoryStream ZenWave(string kind, double volume)
    {
        const int rate = 44100, count = rate * 10;
        var ms = new MemoryStream();
        var w = new BinaryWriter(ms);
        w.Write("RIFF"u8); w.Write(36 + count * 2); w.Write("WAVEfmt "u8);
        w.Write(16); w.Write((short)1); w.Write((short)1); w.Write(rate); w.Write(rate * 2);
        w.Write((short)2); w.Write((short)16); w.Write("data"u8); w.Write(count * 2);
        var random = new Random(7);
        double b0 = 0, b1 = 0, b2 = 0, brown = 0;
        var hz = int.TryParse(kind, out var f) ? f : 0;
        for (var i = 0; i < count; i++)
        {
            var white = random.NextDouble() * 2 - 1;
            b0 = 0.99765 * b0 + white * 0.0990460;
            b1 = 0.96300 * b1 + white * 0.2965164;
            b2 = 0.57000 * b2 + white * 1.0526913;
            brown = (brown + 0.02 * white) / 1.02;
            var v = hz > 0 ? Math.Sin(2 * Math.PI * hz * i / rate) * 0.5
                : kind == "pink" ? (b0 + b1 + b2 + white * 0.1848) * 0.11
                : kind == "brown" ? brown * 3.5 : white * 0.4;
            w.Write((short)(Math.Clamp(v * volume, -1, 1) * short.MaxValue));
        }
        ms.Position = 0;
        return ms;
    }

    private void StopZen()
    {
        _zenPlayer?.Stop();
        _zenPlayer?.Dispose();
        _zenPlayer = null;
        _zenStop?.Stop();
    }

    private void PlayZen(string kind)
    {
        StopZen();
        try
        {
            _zenPlayer = new SoundPlayer(ZenWave(kind, _zenVolume));
            _zenPlayer.PlayLooping();
            _zenStop = new DispatcherTimer { Interval = TimeSpan.FromMinutes(30) };
            _zenStop.Tick += (_, _) => StopZen();
            _zenStop.Start();
        }
        catch (Exception ex) { MessageBox.Show("Nie udało się odtworzyć dźwięku: " + ex.Message); }
    }

    private void ShowZen()
    {
        if (_zen != null) { _zen.Activate(); return; }
        var panel = new StackPanel { Margin = new Thickness(20) };
        var current = "";
        foreach (var (title, items) in new[]
        {
            ("Szumy", new[] { ("Biały", "white"), ("Różowy", "pink"), ("Brązowy", "brown") }),
            ("Tony", new[] { ("40 Hz", "40"), ("136 Hz", "136"), ("174 Hz", "174"), ("285 Hz", "285"), ("396 Hz", "396"), ("417 Hz", "417"), ("432 Hz", "432"), ("528 Hz", "528"), ("639 Hz", "639"), ("741 Hz", "741"), ("852 Hz", "852"), ("963 Hz", "963") }),
        })
        {
            panel.Children.Add(new TextBlock { Text = title, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 8, 0, 8) });
            var row = new WrapPanel();
            foreach (var (label, kind) in items)
                row.Children.Add(TaskButton(label, () => { current = kind; PlayZen(kind); }));
            panel.Children.Add(row);
        }
        panel.Children.Add(new TextBlock { Text = "Głośność", Margin = new Thickness(0, 16, 0, 4) });
        var volume = new Slider { Minimum = 0.05, Maximum = 1, Value = _zenVolume };
        volume.ValueChanged += (_, e) => { _zenVolume = e.NewValue; };
        volume.PreviewMouseLeftButtonUp += (_, _) => { if (_zenPlayer != null) PlayZen(current); };
        panel.Children.Add(volume);
        var stop = TaskButton("Zatrzymaj", StopZen);
        stop.Margin = new Thickness(0, 16, 0, 0);
        panel.Children.Add(stop);
        panel.Children.Add(new TextBlock { Text = "Dźwięk wyłączy się sam po 30 minutach.", Opacity = 0.6, Margin = new Thickness(0, 10, 0, 0) });
        var win = new Window { Title = "Zen", Width = 360, SizeToContent = SizeToContent.Height, Owner = this, Content = panel, ResizeMode = ResizeMode.NoResize, WindowStartupLocation = WindowStartupLocation.CenterOwner };
        win.Resources.MergedDictionaries.Add(Resources);
        Polish(win);
        win.SetResourceReference(BackgroundProperty, "WindowBrush");
        win.SetResourceReference(ForegroundProperty, "FgBrush");
        win.Closed += (_, _) => _zen = null;
        _zen = win;
        win.Show();
    }
}
