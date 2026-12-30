namespace Quartzen;

partial class MainWindow
{
    // Osobne „wyspy”: strzałki, pasek adresu, przyciski po prawej.
    private void ApplyIslands(System.Windows.Controls.Border address)
    {
        var on = S.UiStyle is "safari" or "glass";
        foreach (var island in new[] { ToolLeftIsland, ToolRightIsland })
        {
            island.CornerRadius = new System.Windows.CornerRadius(21);
            island.Padding = new System.Windows.Thickness(on ? 4 : 0);
            island.BorderThickness = new System.Windows.Thickness(on ? 1 : 0);
            if (on)
            {
                island.SetResourceReference(System.Windows.Controls.Border.BackgroundProperty, "FieldBrush");
                island.SetResourceReference(System.Windows.Controls.Border.BorderBrushProperty, "FieldBorderBrush");
            }
            else island.Background = null;
        }
        address.MaxHeight = on ? 44 : 38;
        if (!on) return;
        address.MinHeight = 44;
        if (S.SearchShape == "auto") address.CornerRadius = new System.Windows.CornerRadius(22);
        SidePanel.Margin = new System.Windows.Thickness(10);
        SidePanel.CornerRadius = new System.Windows.CornerRadius(18);
        SizeIslandButtons();
    }

    private void SizeIslandButtons()
    {
        HookIslandMotion();
        if (S.UiStyle is not ("safari" or "glass")) return;
        foreach (var panel in new[] { ToolLeft, ToolRight })
            foreach (var child in panel.Children)
                if (child is System.Windows.Controls.Button b) { b.Width = 40; b.Height = 34; }
    }

    // Układ kart i paska jak w Safari.
    internal static void SafariLayout(Settings s)
    {
        s.TabLayout = "top"; s.TabStyle = "safari"; s.Density = "comfy"; s.IconPack = "safari"; s.AlwaysTabBar = true;
        s.AddressWidth = "auto"; s.ShowTitle = true; s.ShowClock = true; s.ShowTiles = true; s.ShowSearch = true;
        s.BookmarksBar = "newtab";
        s.ToolbarLeft = new List<string> { "sidebar", "back", "forward" };
        s.ToolbarRight = new List<string> { "share", "download", "newtab", "menu" };
    }
}
