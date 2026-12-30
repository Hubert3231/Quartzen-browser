using System.Windows;
using System.Windows.Controls;

namespace Quartzen;

// Styl Glass: zaokrąglone wyspy i karty-pigułki.
partial class MainWindow
{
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
    }
}
