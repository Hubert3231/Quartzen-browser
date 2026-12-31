using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Quartzen;

// Wygląd paneli w stylu Glass.
partial class MainWindow
{
    private void GlassCard(Border card)
    {
        card.CornerRadius = new CornerRadius(26);
        card.Padding = new Thickness(10);
        card.BorderBrush = new LinearGradientBrush(Color.FromArgb(150, 255, 255, 255), Color.FromArgb(30, 255, 255, 255), 90);
        if (!S.Animations) return;
        var move = new TranslateTransform(0, -12);
        card.RenderTransform = move;
        var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
        move.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(0, TimeSpan.FromMilliseconds(260)) { EasingFunction = ease });
        card.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(180)));
    }
}
