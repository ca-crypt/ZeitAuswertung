using System.Text.Json;

namespace ZeitAuswertung;

/// <summary>Gespeicherte Spaltenzuordnung, liegt unter %APPDATA%\ZeitAuswertung\settings.json.</summary>
public class Settings
{
    public string? MitarbeiterSpalte { get; set; }
    public string? DatumSpalte { get; set; }
    public string? ZeitSpalte { get; set; }
    public bool ZuordnungMerken { get; set; } = true;
    public string? LetzterOrdner { get; set; }
    public bool UpdatesAutomatischPruefen { get; set; } = true;
    public DateTime? LetzteUpdatePruefung { get; set; }
    /// <summary>Version, zu der der Hinweis beim automatischen Prüfen abgelehnt wurde (nicht erneut melden).</summary>
    public string? IgnorierteVersion { get; set; }

    static readonly string FilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ZeitAuswertung", "settings.json");

    public static Settings Load()
    {
        try
        {
            if (File.Exists(FilePath))
                return JsonSerializer.Deserialize<Settings>(File.ReadAllText(FilePath)) ?? new();
        }
        catch { /* defekte Datei -> Standardwerte */ }
        return new();
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch { /* Einstellungen sind optional */ }
    }

    public string? Get(Role r) => r switch
    {
        Role.Mitarbeiter => MitarbeiterSpalte,
        Role.Datum => DatumSpalte,
        _ => ZeitSpalte,
    };

    public void Set(Role r, string? value)
    {
        switch (r)
        {
            case Role.Mitarbeiter: MitarbeiterSpalte = value; break;
            case Role.Datum: DatumSpalte = value; break;
            default: ZeitSpalte = value; break;
        }
    }
}
