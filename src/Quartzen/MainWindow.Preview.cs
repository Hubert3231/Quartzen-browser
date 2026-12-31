using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Quartzen;

// Dymek karty: tytuł, adres i miniatura.
partial class MainWindow
{
    private void SetTabPreview(BrowserTab tab, string title)
    {
        var tip = new ToolTip();
        tip.Opened += (_, _) =>
        {
            var panel = new StackPanel { Width = 280, Margin = new Thickness(2, 4, 2, 4) };
            panel.Children.Add(new TextBlock { Text = title, FontWeight = FontWeights.SemiBold, TextTrimming = TextTrimming.CharacterEllipsis });
            if (Uri.TryCreate(tab.View.CoreWebView2?.Source, UriKind.Absolute, out var u))
                panel.Children.Add(new TextBlock { Text = u.Host == "gb.internal" ? "Quartzen" : u.Host, Opacity = 0.65, FontSize = 11.5 });
            if (tab.Thumb is { } thumb)
                panel.Children.Add(new Border { Height = 160, Margin = new Thickness(0, 8, 0, 0), CornerRadius = new CornerRadius(10), Background = new ImageBrush(thumb) { Stretch = Stretch.UniformToFill, AlignmentY = AlignmentY.Top } });
            tip.Content = panel;
        };
        tab.Header.ToolTip = tip;
    }
}
