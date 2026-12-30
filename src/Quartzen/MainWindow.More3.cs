using System.Windows;
using System.Windows.Threading;

namespace Quartzen;

// Prędkość wideo, przypomnienie o przerwie dla oczu, ciemne strony.
partial class MainWindow
{
    private DispatcherTimer? _eyeTimer;

    private async void CycleVideoSpeed()
    {
        if (_current?.View.CoreWebView2 is not { } cw) return;
        try
        {
            var speed = await cw.ExecuteScriptAsync("(()=>{const v=[...document.querySelectorAll('video')];if(!v.length)return 0;const s=[1,1.25,1.5,2,0.75];const n=s[(s.indexOf(v[0].playbackRate)+1)%s.length];v.forEach(x=>x.playbackRate=n);return n})()");
            MessageBox.Show(speed == "0" ? "Na tej stronie nie znalazłem filmu." : $"Prędkość filmu: {speed}×", "Quartzen");
        }
        catch { }
    }

    private void ToggleEyeBreak()
    {
        if (_eyeTimer != null) { _eyeTimer.Stop(); _eyeTimer = null; return; }
        _eyeTimer = new DispatcherTimer { Interval = TimeSpan.FromMinutes(20) };
        _eyeTimer.Tick += (_, _) =>
        {
            _eyeTimer?.Stop();
            MessageBox.Show("Czas na przerwę: przez 20 sekund popatrz na coś odległego.", "Quartzen");
            _eyeTimer?.Start();
        };
        _eyeTimer.Start();
    }

    private void ToggleDarkAll()
    {
        S.DarkAll = !S.DarkAll;
        SaveSettings();
        foreach (var t in _tabs)
            if (!t.Suspended) t.View.CoreWebView2?.Reload();
    }
}
