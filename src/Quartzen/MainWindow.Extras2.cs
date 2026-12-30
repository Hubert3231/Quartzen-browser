using System.Windows;

namespace Quartzen;

// Funkcje znane z Safari: czytanie strony na głos, porządki w kartach.
partial class MainWindow
{
    private const string ReadAloudJs = @"(() => {
 if (speechSynthesis.speaking) { speechSynthesis.cancel(); return 'stop'; }
 const selected = String(getSelection()).trim();
 const root = document.querySelector('article') || document.querySelector('main') || document.body;
 const text = selected || (root ? root.innerText.trim() : '');
 if (!text) return 'empty';
 const lang = document.documentElement.lang || 'pl-PL';
 for (const part of text.match(/[\s\S]{1,200}(\s|$)|[\s\S]{1,200}/g)) {
   const u = new SpeechSynthesisUtterance(part); u.lang = lang; speechSynthesis.speak(u);
 }
 return 'ok';
})()";

    private async void ReadAloud()
    {
        if (_current?.View.CoreWebView2 is not { } cw) return;
        try
        {
            if (await cw.ExecuteScriptAsync(ReadAloudJs) == "\"empty\"") MessageBox.Show("Na tej stronie nie ma tekstu do przeczytania.");
        }
        catch { }
    }

    private void CopyAllLinks()
    {
        var links = _tabs.Where(t => !t.Private).Select(t => t.View.CoreWebView2?.Source)
            .Where(u => u != null && u.StartsWith("http") && !u.Contains("gb.internal"));
        try { Clipboard.SetText(string.Join(Environment.NewLine, links)); } catch { }
    }

    private void CloseIdleTabs()
    {
        var idle = _tabs.Where(t => t != _current && !t.Pinned && DateTime.UtcNow - t.LastActive > TimeSpan.FromHours(1)
            && t.View.CoreWebView2?.IsDocumentPlayingAudio != true).ToList();
        if (idle.Count == 0) { MessageBox.Show("Nie ma kart nieużywanych od godziny."); return; }
        if (MessageBox.Show($"Zamknąć {idle.Count} nieużywanych kart? Niewysłane formularze przepadną.", "Quartzen", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
        foreach (var t in idle) CloseTab(t);
    }
}
