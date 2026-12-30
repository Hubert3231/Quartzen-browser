using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace Quartzen;

// Notatnik, wyciszanie kart i automatyczne przewijanie.
partial class MainWindow
{
    private Window? _notepad;

    private void ShowNotepad()
    {
        if (_notepad != null) { _notepad.Activate(); return; }
        var file = Path.Combine(AppData.Dir, "notes.txt");
        var box = new TextBox { AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Margin = new Thickness(14), FontSize = 14 };
        try { if (File.Exists(file)) box.Text = File.ReadAllText(file); }
        catch (Exception ex) { MessageBox.Show("Nie można otworzyć notatek: " + ex.Message); return; }
        var win = new Window { Title = "Notatnik", Width = 420, Height = 460, Owner = this, Content = box, WindowStartupLocation = WindowStartupLocation.CenterOwner };
        win.Resources.MergedDictionaries.Add(Resources);
        Polish(win);
        win.SetResourceReference(BackgroundProperty, "WindowBrush");
        void Save() { try { File.WriteAllText(file, box.Text); } catch { } }
        var later = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        later.Tick += (_, _) => { later.Stop(); Save(); };
        box.TextChanged += (_, _) => { later.Stop(); later.Start(); };
        win.Closed += (_, _) => { later.Stop(); Save(); _notepad = null; };
        _notepad = win;
        win.Show();
    }

    private void MuteAllTabs()
    {
        var views = _tabs.Select(t => t.View.CoreWebView2).Where(c => c != null).ToList();
        var mute = views.Any(c => !c!.IsMuted);
        foreach (var c in views) c!.IsMuted = mute;
    }

    private async void AutoScroll()
    {
        if (_current?.View.CoreWebView2 is not { } cw) return;
        try { await cw.ExecuteScriptAsync("if(window.__gbScroll){clearInterval(window.__gbScroll);window.__gbScroll=0}else{window.__gbScroll=setInterval(()=>scrollBy(0,1),30)}"); }
        catch { }
    }
}
