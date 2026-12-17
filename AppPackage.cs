using System.Runtime.InteropServices;
using System.Text;

namespace ZeitAuswertung;

/// <summary>
/// Erkennt, ob die App als MSIX-Paket läuft (Installation über den Microsoft Store).
/// Dann kommen Updates ausschließlich über den Store: keine eigene Update-Prüfung gegen landsberg.systems,
/// "Nach Updates suchen" öffnet stattdessen die Store-Seite der App.
/// </summary>
public static class AppPackage
{
    const int ERROR_INSUFFICIENT_BUFFER = 122;

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    static extern int GetCurrentPackageFamilyName(ref int packageFamilyNameLength, StringBuilder? packageFamilyName);

    /// <summary>Paketfamilienname (z. B. SysIntegrate.Zeitauswertung_8wekyb3d8bbwe) oder null ohne Paket.</summary>
    public static string? FamilyName { get; } = QueryFamilyName();

    public static bool IsPackaged => FamilyName != null;

    /// <summary>Produktseite im Microsoft Store; dort zeigt der Store "Aktualisieren", falls eine neue Version vorliegt.</summary>
    public static string StoreUrl => $"ms-windows-store://pdp/?PFN={Uri.EscapeDataString(FamilyName ?? "")}";

    static string? QueryFamilyName()
    {
        try
        {
            int length = 0;
            // ohne Paket: APPMODEL_ERROR_NO_PACKAGE (15700)
            if (GetCurrentPackageFamilyName(ref length, null) != ERROR_INSUFFICIENT_BUFFER) return null;
            var sb = new StringBuilder(length);
            return GetCurrentPackageFamilyName(ref length, sb) == 0 ? sb.ToString() : null;
        }
        catch
        {
            return null; // ältere Windows-Versionen ohne die API: nie als Paket
        }
    }
}
