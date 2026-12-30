using System.Windows;
using System.Windows.Controls;

namespace Quartzen;

// Styl Glass: zaokrąglone wyspy, karty-pigułki i boczne menu.
partial class MainWindow
{
    private Border? _glassNav;

    internal static void GlassLayout(Settings s)
    {
        SafariLayout(s);
        s.TabStyle = "float"; s.SearchShape = "round"; s.ShowTitle = false;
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
        if (_glassNav == null)
        {
            var list = new StackPanel();
            foreach (var (label, url) in new[] { ("☆   Ulubione", "gb://bookmarks"), ("▦   Grupy kart", "gb://collections"),
                ("◫   Zakładki", "gb://bookmarks"), ("∞   Lista czytelnicza", "gb://reading"), ("◷   Historia", "gb://history") })
            {
                var b = TaskButton(label, () => _ = AddTabAsync(url));
                b.HorizontalContentAlignment = HorizontalAlignment.Left;
                b.Height = 40;
                b.Margin = new Thickness(0, 0, 0, 6);
                list.Children.Add(b);
            }
            _glassNav = new Border { Width = 184, Margin = new Thickness(8), Padding = new Thickness(8), CornerRadius = new CornerRadius(22), BorderThickness = new Thickness(1), HorizontalAlignment = HorizontalAlignment.Left, Child = list };
            _glassNav.SetResourceReference(Border.BackgroundProperty, "PanelBrush");
            _glassNav.SetResourceReference(Border.BorderBrushProperty, "FieldBorderBrush");
            Grid.SetColumn(_glassNav, Grid.GetColumn(WebHost));
            Grid.SetRow(_glassNav, Grid.GetRow(WebHost));
            ((Panel)WebHost.Parent).Children.Add(_glassNav);
        }
        _glassNav.Visibility = Visibility.Visible;
        WebHost.Margin = new Thickness(200, 0, 0, 0);
    }
}
