using System.IO;
using System.Net.Http;
using System.Windows;

namespace Quartzen;

partial class MainWindow
{
    private async Task SaveImageAsync(string source, string page)
    {
        try
        {
            if (!Uri.TryCreate(source, UriKind.Absolute, out var uri) || (uri.Scheme != "https" && uri.Scheme != "http"))
            {
                MessageBox.Show("Tego obrazu nie da się pobrać tą opcją. Użyj „Zapisz obraz jako”.");
                return;
            }
            using var http = new HttpClient();
            using var request = new HttpRequestMessage(HttpMethod.Get, uri);
            if (Uri.TryCreate(page, UriKind.Absolute, out var from)) request.Headers.Referrer = from;
            using var response = await http.SendAsync(request);
            response.EnsureSuccessStatusCode();
            var type = response.Content.Headers.ContentType?.MediaType ?? "";
            var ext = type switch { "image/jpeg" => ".jpg", "image/png" => ".png", "image/gif" => ".gif", "image/webp" => ".webp", "image/svg+xml" => ".svg", "image/avif" => ".avif", _ => "" };
            if (ext.Length == 0) { MessageBox.Show("Serwer nie zwrócił obrazu."); return; }
            var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
            var file = Path.Combine(folder, "obraz-" + DateTime.Now.ToString("yyyyMMdd-HHmmss-fff") + ext);
            await File.WriteAllBytesAsync(file, await response.Content.ReadAsByteArrayAsync());
            MessageBox.Show("Zapisano: " + file, "Quartzen");
        }
        catch (Exception ex) { MessageBox.Show("Nie udało się pobrać obrazu: " + ex.Message); }
    }
}
