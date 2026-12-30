using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Quartzen;

// Animacje wysp i przycisków na górnym pasku.
partial class MainWindow
{
    private readonly HashSet<FrameworkElement> _motion = new();

    private void HookIslandMotion()
    {
        if (ToolLeftIsland == null || ToolRightIsland == null) return;
        var delay = 0;
        foreach (var island in new FrameworkElement[] { ToolLeftIsland, ToolRightIsland })
        {
            if (!_motion.Add(island)) continue;
            Spring(island, 1.04);
            if (!S.Animations) continue;
            island.Opacity = 0;
            island.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(350)) { BeginTime = TimeSpan.FromMilliseconds(delay += 90) });
        }
        foreach (var panel in new[] { ToolLeft, ToolRight })
            foreach (var child in panel.Children)
                if (child is FrameworkElement f && _motion.Add(f)) Spring(f, 1.18);
    }

    private void Spring(FrameworkElement element, double size)
    {
        var scale = new ScaleTransform(1, 1);
        element.RenderTransformOrigin = new Point(0.5, 0.5);
        element.RenderTransform = scale;
        void To(double value, int ms)
        {
            if (!S.Animations) value = 1;
            var a = new DoubleAnimation(value, TimeSpan.FromMilliseconds(ms)) { EasingFunction = new BackEase { Amplitude = 0.6, EasingMode = EasingMode.EaseOut } };
            scale.BeginAnimation(ScaleTransform.ScaleXProperty, a);
            scale.BeginAnimation(ScaleTransform.ScaleYProperty, a);
        }
        element.MouseEnter += (_, _) => To(size, 260);
        element.MouseLeave += (_, _) => To(1, 220);
        element.PreviewMouseLeftButtonDown += (_, _) => To(0.9, 90);
        element.PreviewMouseLeftButtonUp += (_, _) => To(size, 320);
    }
}
