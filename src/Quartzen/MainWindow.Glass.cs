using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace Quartzen;

// Styl Glass: zaokrąglone wyspy, karty-pigułki i boczne menu.
partial class MainWindow
{
    private Border? _glassNav;

    internal static void GlassLayout(Settings s)
    {
        SafariLayout(s);
        s.TabStyle = "float"; s.SearchShape = "pill"; s.ShowTitle = false;
        s.ToolbarRight = new List<string> { "share", "download", "newtab", "overview", "menu" };
    }

    private void ApplyGlassSidebar()
    {
        if (S.UiStyle is "safari" or "glass")
        {
            SidePanel.Margin = new Thickness(10);
            SidePanel.CornerRadius = new CornerRadius(22);
        }
        if (S.UiStyle != "glass") { if (_glassNav != null) _glassNav.Visibility = Visibility.Collapsed; return; }
        if (_glassNav == null) BuildGlassNav();
        _glassNav!.Visibility = _fs ? Visibility.Collapsed : Visibility.Visible;
        _glassNav.BeginAnimation(WidthProperty, null);
        _glassNav.Width = S.NavCollapsed ? 62 : 184;
        LabelGlassNav();
        if (!_fs) WebHost.Margin = new Thickness(_glassNav.Width + 16, 0, 0, 0);
    }

    private readonly List<(Button Button, string Icon, string Label)> _navItems = new();

    private void BuildGlassNav()
    {
        var list = new StackPanel();
        void Add(string icon, string label, Action action)
        {
            var b = TaskButton(icon, action);
            b.HorizontalContentAlignment = HorizontalAlignment.Left;
            b.Height = 40;
            b.Margin = new Thickness(0, 0, 0, 6);
            b.ToolTip = label.Length > 0 ? label : "Zwiń lub rozwiń panel";
            _navItems.Add((b, icon, label));
            list.Children.Add(b);
        }
        Add("☰", "", ToggleGlassNav);
        foreach (var (icon, label, url) in new[] { ("☆", "Zakładki", "gb://bookmarks"), ("▦", "Grupy kart", "gb://collections"),
            ("∞", "Lista czytelnicza", "gb://reading"), ("◷", "Historia", "gb://history") })
            Add(icon, label, () => _ = AddTabAsync(url));
        Add("✎", "Notatnik", ShowNotepad);
        _glassNav = new Border { Margin = new Thickness(8), Padding = new Thickness(7), CornerRadius = new CornerRadius(22), BorderThickness = new Thickness(1), HorizontalAlignment = HorizontalAlignment.Left, ClipToBounds = true, Child = list };
        _glassNav.SetResourceReference(Border.BackgroundProperty, "PanelBrush");
        _glassNav.SetResourceReference(Border.BorderBrushProperty, "FieldBorderBrush");
        Grid.SetColumn(_glassNav, Grid.GetColumn(WebHost));
        Grid.SetRow(_glassNav, Grid.GetRow(WebHost));
        ((Panel)WebHost.Parent).Children.Add(_glassNav);
    }

    private void LabelGlassNav()
    {
        foreach (var (b, icon, label) in _navItems)
            b.Content = S.NavCollapsed || label.Length == 0 ? icon : icon + "   " + label;
    }

    private void ToggleGlassNav()
    {
        if (_glassNav == null) return;
        S.NavCollapsed = !S.NavCollapsed;
        SaveSettings();
        var to = S.NavCollapsed ? 62.0 : 184.0;
        // Strona zmienia rozmiar tylko raz, żeby animacja nie przycinała.
        if (!S.NavCollapsed) WebHost.Margin = new Thickness(to + 16, 0, 0, 0);
        else LabelGlassNav();
        var anim = new DoubleAnimation(_glassNav.ActualWidth, to, TimeSpan.FromMilliseconds(S.Animations ? 260 : 0))
        { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } };
        anim.Completed += (_, _) => { LabelGlassNav(); WebHost.Margin = new Thickness(to + 16, 0, 0, 0); };
        _glassNav.BeginAnimation(WidthProperty, anim);
    }
}
