using System.Net.Http.Json;
using System.Reflection;
using System.Text.Json.Serialization;

namespace ZeitAuswertung;

/// <summary>
/// Inhalt von https://www.landsberg.systems/updates/zeitauswertung.json, z. B.
/// { "version": "1.1.0", "download": "https://…", "notes": "Was ist neu …" }
/// </summary>
public record UpdateInfo(
    [property: JsonPropertyName("version")] string Version,
    [property: JsonPropertyName("download")] string? Download,
    [property: JsonPropertyName("notes")] string? Notes);

public static class UpdateChecker
{
    // Zum Testen per Umgebungsvariable ZEITAUSWERTUNG_UPDATE_URL überschreibbar
    public static string FeedUrl { get; } =
        Environment.GetEnvironmentVariable("ZEITAUSWERTUNG_UPDATE_URL") is { Length: > 0 } u ? u
        : "https://www.landsberg.systems/updates/zeitauswertung.json";

    public static Version CurrentVersion { get; } =
        Assembly.GetExecutingAssembly().GetName().Version ?? new Version(0, 0);

    /// <summary>Liefert die Update-Info, wenn eine neuere Version online steht, sonst null. Wirft bei Netzwerk-/Formatfehlern.</summary>
    public static async Task<UpdateInfo?> CheckAsync(CancellationToken ct = default)
    {
        using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
        http.DefaultRequestHeaders.UserAgent.ParseAdd($"ZeitAuswertung/{Format(CurrentVersion)}");
        var info = await http.GetFromJsonAsync<UpdateInfo>(FeedUrl, ct)
                   ?? throw new InvalidDataException("Leere Antwort vom Update-Server.");
        if (!System.Version.TryParse(info.Version, out var latest))
            throw new InvalidDataException($"Ungültige Versionsangabe: {info.Version}");
        return Normalize(latest) > Normalize(CurrentVersion) ? info : null;
    }

    public static string Format(Version v) => $"{v.Major}.{v.Minor}.{Math.Max(v.Build, 0)}";

    // 1.1 und 1.1.0.0 gleich behandeln
    static Version Normalize(Version v) => new(v.Major, v.Minor, Math.Max(v.Build, 0), Math.Max(v.Revision, 0));
}
