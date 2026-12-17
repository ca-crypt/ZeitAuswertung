# Zeitauswertung

Wertet Zeiterfassungs-Exporte (CSV/XML) je Mitarbeiter aus und erstellt eine Excel-Datei (XLSX) mit
Zwischensummen. Windows-Desktop-App (.NET 10, Windows Forms) von SysIntegrate.

- Online-Hilfe: https://www.landsberg.systems/zeitauswertung.html
- Vertrieb: als MSIX über den **Microsoft Store** und als klassische Version über die Homepage

## Aufbau

| Pfad | Inhalt |
|---|---|
| `Program.cs` | Einstieg: GUI oder Kommandozeile |
| `Core.cs` | CSV/XML einlesen, Spalten erkennen, Zeiten umrechnen |
| `ExcelWriter.cs` | XLSX schreiben (ClosedXML, Excel muss nicht installiert sein) |
| `MainForm.cs` | Oberfläche, Menü, Update-Prüfung |
| `Settings.cs` | Einstellungen unter `%APPDATA%\ZeitAuswertung\settings.json` |
| `UpdateChecker.cs` | Update-Prüfung gegen `https://www.landsberg.systems/updates/zeitauswertung.json` (nur Homepage-Version) |
| `AppPackage.cs` | Erkennt, ob die App als MSIX-Paket (Store) läuft |
| `ZeitAuswertung.Package/` | Paketprojekt (Windows Application Packaging Project) für den Store |
| `store/` | Texte, Grafiken und Beispieldatei für den Store-Eintrag, siehe [STORE-EINTRAG.md](store/STORE-EINTRAG.md) |

## Kommandozeile

```
ZeitAuswertung <eingabe.csv|xml> <ausgabe.xlsx> [--ma <regex>] [--datum <regex>] [--zeit <regex>]
```
In der Store-Version heißt der Befehl `zeitauswertung` (App-Ausführungsalias) und ist ohne Pfad aufrufbar.

## Updates: Store-Version und Homepage-Version

| | Store-Version (MSIX) | Homepage-Version |
|---|---|---|
| Erkennung | `AppPackage.IsPackaged` = true | kein Paket |
| Automatische Prüfung beim Start | nein, Menüpunkt ausgeblendet | höchstens 1× täglich, abschaltbar |
| *Hilfe → Nach Updates suchen* | Hinweis + Link auf die Store-Seite (`ms-windows-store://pdp/?PFN=…`) | Prüfung gegen landsberg.systems, Link auf die Download-Seite |
| Updates installiert | der Microsoft Store | der Benutzer selbst |

Die Store-Version lädt keine Updates selbst herunter und verweist nicht auf die Homepage. Das verlangen die
Store-Richtlinien.

Der Update-Feed der Homepage-Version ist eine JSON-Datei:
```json
{ "version": "1.1.0", "download": "https://…", "notes": "Was ist neu …" }
```
Zum Testen lässt sich die Adresse mit der Umgebungsvariablen `ZEITAUSWERTUNG_UPDATE_URL` überschreiben.

## Neue Version veröffentlichen

1. Die Version an **beiden** Stellen gleich erhöhen:
   - `ZeitAuswertung.csproj` → `<Version>1.1.0</Version>`
   - `ZeitAuswertung.Package/Package.appxmanifest` → `Version="1.1.0.0"` (vierstellig, letzte Stelle für den Store immer `0`)
2. Store-Paket bauen (siehe unten) und im Partner Center eine neue Einreichung mit der `.msixupload` anlegen.
   Unter „Was ist neu in dieser Version“ die Änderungen eintragen.
3. Homepage-Version: veröffentlichen und `zeitauswertung.json` auf landsberg.systems anpassen.

### Store-Paket bauen

**In Visual Studio:** Rechtsklick auf `ZeitAuswertung.Package` → *Veröffentlichen → App-Pakete erstellen…* →
Microsoft Store. Dabei nur **x64** und **ARM64** (Release) auswählen und **x86** und **Neutral** abwählen.
Die abschließende Prüfung mit dem Windows App Certification Kit ist optional und braucht das Windows SDK.

**Per Befehl:**
```powershell
& "C:\Program Files\Microsoft Visual Studio\18\Professional\MSBuild\Current\Bin\MSBuild.exe" ZeitAuswertung.Package\ZeitAuswertung.Package.wapproj -restore -p:Configuration=Release -p:Platform=x64 -p:UapAppxPackageBuildMode=StoreUpload -p:AppxBundle=Always "-p:AppxBundlePlatforms=x64|arm64"
```

Ergebnis: `ZeitAuswertung.Package\AppPackages\ZeitAuswertung.Package_<Version>_x64_arm64_bundle.msixupload`
(rund 100 MB, die .NET-Runtime ist für beide Architekturen enthalten).

### Hinweise zum Paket

- **Identität:** Name `SysIntegrate.Zeitauswertung`, Publisher `CN=12419AC4-…` und PublisherDisplayName
  `SysIntegrate` im Manifest stimmen mit der Produktidentität im Partner Center überein. Nicht ändern.
- Das Manifest registriert den Alias `zeitauswertung.exe` und „Öffnen mit“ für `.csv` und `.xml`.
  Standard-Apps werden dadurch nicht geändert.
- Die einzige Berechtigung ist `runFullTrust`. Die Begründung dafür steht in [STORE-EINTRAG.md](store/STORE-EINTRAG.md).
- Einstellungen liegen auch in der Store-Version unter `%APPDATA%`. Windows leitet den Pfad dort automatisch um,
  und beim Deinstallieren werden die Einstellungen entfernt.
- Visual Studio meldet im XML-Editor für die `.wapproj` „Das Include-Attribut ist unzulässig“. Das kommt vom
  veralteten Schema des Editors und hat keinen Einfluss auf den Build.
- Fehler `obj\wappublish\win-x64\project.assets.json nicht gefunden`: Rechtsklick auf die Projektmappe →
  *NuGet-Pakete wiederherstellen*, danach den Assistenten erneut starten.

### Lokal testen

Den Entwicklermodus von Windows aktivieren, `ZeitAuswertung.Package` als Startprojekt setzen und mit F5 starten.
Die App läuft dann als Paket, und *Hilfe → Nach Updates suchen* zeigt den Store-Hinweis.
