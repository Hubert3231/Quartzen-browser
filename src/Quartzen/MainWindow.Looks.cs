using System.Text.Json;
using Microsoft.Web.WebView2.Core;

namespace Quartzen;

public class Look
{
    public string Name { get; set; } = "";
    public Dictionary<string, JsonElement> Values { get; set; } = new();
}

// Własne kompozycje wyglądu: styl, motyw, kolor, tapeta i szkło.
partial class MainWindow
{
    private static readonly string[] LookKeys = { "UiStyle", "Theme", "Accent", "Wallpaper", "WallpaperPath", "WallpaperImage",
        "Glass", "GlassKind", "GlassDim", "GlassAll", "Transparency", "SearchShape", "TabStyle", "IconPack", "Density", "TimeWallpaper", "CustomThemes" };

    private void HandleLook(CoreWebView2 cw, string type, JsonElement r)
    {
        if (type == "look-save")
        {
            var name = Ask("Nazwa kompozycji", "Moja " + (S.Looks.Count + 1));
            if (string.IsNullOrWhiteSpace(name)) return;
            var look = new Look { Name = name.Trim() };
            foreach (var key in LookKeys)
                if (S.GetType().GetProperty(key) is { } p)
                    look.Values[key] = JsonSerializer.SerializeToElement(p.GetValue(S), p.PropertyType);
            S.Looks.RemoveAll(l => l.Name == look.Name);
            S.Looks.Add(look);
        }
        else
        {
            var i = r.GetProperty("i").GetInt32();
            if (i < 0 || i >= S.Looks.Count) return;
            if (type == "look-del") S.Looks.RemoveAt(i);
            else
            {
                // Dwa przebiegi: zmiana stylu ustawia własne domyślne, więc wartości nakładamy ponownie.
                for (var pass = 0; pass < 2; pass++)
                {
                    foreach (var (key, value) in S.Looks[i].Values)
                        if (key != "CustomThemes" && S.GetType().GetProperty(key) is { } p)
                            p.SetValue(S, value.Deserialize(p.PropertyType));
                    ApplyEverywhere();
                }
            }
        }
        SaveSettings();
        cw.Reload();
    }
}
