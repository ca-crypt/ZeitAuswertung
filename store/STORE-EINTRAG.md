# Zeitauswertung: Texte für den Microsoft Store (Partner Center)

Alle Texte sind zum Kopieren in die passenden Felder im Partner Center gedacht.
Sprache des Eintrags: **Deutsch (de-DE)**. Die Bilder liegen in [`bilder/`](bilder/).

---

## Produktname
```
Zeitauswertung
```

## Beschreibung *(Feld „Beschreibung“, max. 10.000 Zeichen)*
```
Zeitauswertung macht aus dem Export Ihrer Zeiterfassung in Sekunden eine saubere Excel-Auswertung – mit Summen je Mitarbeiter.

Öffnen Sie einfach die CSV- oder XML-Datei aus Ihrem Zeiterfassungssystem oder ziehen Sie sie ins Fenster. Zeitauswertung erkennt automatisch, in welcher Spalte Mitarbeitername, Datum und Arbeitszeit stehen, und zeigt sofort die Stunden und die Anzahl der Buchungen je Mitarbeiter an. Mit einem Klick entsteht daraus eine Excel-Arbeitsmappe (XLSX): alle Buchungen je Mitarbeiter nach Datum sortiert, mit Zwischensummen als Excel-Formel – bereit für Lohnabrechnung, Steuerberater oder Projektcontrolling.

So funktioniert es:
1. Export (CSV oder XML) öffnen oder per Drag & Drop ins Fenster ziehen
2. Spaltenzuordnung prüfen – sie wird automatisch erkannt und auf Wunsch gespeichert
3. „XLSX erstellen“ klicken – fertig

Funktionen:
• Liest CSV-Dateien mit Semikolon, Komma oder Tabulator als Trennzeichen sowie XML-Exporte
• Erkennt Spalten wie „Mitarbeiter“, „Name“, „Datum“, „Tag“, „Arbeitszeit“, „Stunden“ oder „Dauer“ automatisch
• Versteht deutsche Exporte (UTF-8 und Windows-1252, Dezimalkomma, Zeitangaben wie 7:30)
• Überspringt Summen- und Leerzeilen aus dem Export
• Vorschau der Summen je Mitarbeiter und der Rohdaten, zugeordnete Spalten farbig markiert
• Spaltenzuordnung merken – ideal für den monatlichen Export
• Excel-Datei mit Zwischensummen als Formel, ohne dass Microsoft Excel installiert sein muss
• Kommandozeile für Automatisierung: zeitauswertung eingabe.csv ausgabe.xlsx

Ihre Daten bleiben bei Ihnen: Zeitauswertung arbeitet vollständig lokal auf Ihrem PC. Es werden keine Daten hochgeladen, kein Konto benötigt und keine Nutzungsdaten erfasst.

Zeitauswertung wird von SysIntegrate in Landsberg am Lech entwickelt.
```

## Kurzbeschreibung *(Feld „Kurzbeschreibung“)*
```
Zeiterfassungs-Export (CSV/XML) öffnen, Spalten werden automatisch erkannt, Summen je Mitarbeiter prüfen und mit einem Klick als Excel-Datei speichern – vollständig lokal, ohne Konto.
```

## Was ist neu in dieser Version *(Version 1.0.0)*
```
Erste Version im Microsoft Store.
```

## Produktfeatures *(je Zeile ein Feature, max. 200 Zeichen)*
```
Zeiterfassungs-Exporte als CSV oder XML öffnen – auch per Drag & Drop
Automatische Erkennung von Mitarbeiter-, Datums- und Arbeitszeitspalte
Sofortige Vorschau: Stunden und Buchungen je Mitarbeiter
Excel-Datei (XLSX) mit Zwischensummen je Mitarbeiter – Excel muss nicht installiert sein
Spaltenzuordnung wird gespeichert – ideal für den monatlichen Export
Versteht deutsche Formate: Dezimalkomma, 7:30-Zeitangaben, Windows-1252
Kommandozeile für automatisierte Auswertungen
Arbeitet vollständig lokal – keine Cloud, kein Konto, keine Datenerfassung
```

## Suchbegriffe *(max. 7)*
```
Zeiterfassung
Arbeitszeit
Stundenzettel
Excel
CSV
Mitarbeiter
Lohnabrechnung
```

## Weitere Angaben

| Feld | Wert |
|---|---|
| Kategorie | **Business** → Unterkategorie **Zeit und Ausgaben** |
| Copyright und Marke | `© 2026 SysIntegrate` |
| Entwickelt von | `SysIntegrate` |
| Website | `https://www.landsberg.systems/zeitauswertung.html` |
| Support-Kontakt | *Support-E-Mail-Adresse oder Support-Seite von SysIntegrate eintragen* |
| Datenschutzrichtlinie (URL) | Text unten auf der Homepage veröffentlichen, z. B. `https://www.landsberg.systems/zeitauswertung-datenschutz.html` |
| Systemanforderungen (Minimum) | Windows 10 Version 1809 oder neuer, x64 oder ARM64 |
| Geräte | nur **Windows 10/11 Desktop** (Xbox, HoloLens, Team abwählen) |
| Eingabe | Tastatur und Maus |
| Preis | Ihre Entscheidung (kostenlos oder Preisstufe) |

## Altersfreigabe (IARC-Fragebogen)
Kategorie **„Produktivität, Hilfsprogramm, Business“** wählen, alle Fragen mit **Nein** beantworten: keine Gewalt,
kein Chat und kein Austausch zwischen Nutzern, keine Standortfreigabe, keine digitalen Käufe.
Ergebnis: **USK ab 0 / PEGI 3**.

## Pakete *(Seite „Pakete“)*
- Die Datei `ZeitAuswertung.Package\AppPackages\ZeitAuswertung.Package_<Version>_x64_arm64_bundle.msixupload` hochladen. Wie sie gebaut wird, steht in der [README](../README.md#store-paket-bauen).
- Gerätefamilien: nur **Windows 10/11 Desktop** angehakt lassen.

## Übermittlungsoptionen *(Seite „Übermittlungsoptionen“)*

**Veröffentlichungsaufschub:** Empfohlen ist *„Diese Einreichung erst veröffentlichen, wenn ich ‚Jetzt veröffentlichen‘ auswähle“*.
Dann lässt sich der Eintrag nach der Zertifizierung noch prüfen, bevor er live geht.

**Eingeschränkte Funktionen: Begründung für `runFullTrust`** *(Englisch, für die Prüfer bei Microsoft)*
```
Zeitauswertung is a classic Win32 desktop application (.NET 10, Windows Forms) that is packaged as MSIX using the Windows Application Packaging Project. The runFullTrust capability is required for every packaged desktop (Win32) application; it is not used to gain any additional privileges.

How it is used: The app reads only the time-tracking export files (CSV/XML) that the user explicitly selects via the file dialog or drag & drop, and writes the resulting Excel workbook (XLSX) to the location the user chooses in the save dialog. It does not require administrator rights, does not install services or drivers, does not modify system settings and makes no network connections. Updates are delivered exclusively through the Microsoft Store.
```

## Zusätzliche Testinformationen *(Hinweise für die Zertifizierung, Link auf der Seite „Übermittlungsoptionen“)*
```
A time-tracking export file is needed for testing. A sample file with fictitious data is available here:
<URL of beispiel-zeiterfassung.csv on landsberg.systems>

Steps: start the app > "Durchsuchen …" (Browse) > open the sample file > the columns for employee, date and working time are detected automatically and the totals per employee are shown > "XLSX erstellen …" (Create XLSX) > choose a location > the workbook can be opened directly.
The app is in German. No account and no internet connection are required. Updates are delivered exclusively via the Microsoft Store; in the Store version "Hilfe > Nach Updates suchen" (Help > Check for updates) only opens the app's Store page.
Command line (optional): zeitauswertung <input.csv> <output.xlsx>
```
Die Beispieldatei liegt als [`beispiel-zeiterfassung.csv`](beispiel-zeiterfassung.csv) im Repo (fiktive Namen).
Lad sie vor der Einreichung auf landsberg.systems hoch und trag die URL oben ein.

---

## Datenschutzerklärung *(auf der Homepage veröffentlichen und die URL eintragen)*

> **Datenschutzerklärung für die App „Zeitauswertung“**
>
> Anbieter: SysIntegrate, Landsberg am Lech, https://www.landsberg.systems/
>
> **Verarbeitung auf Ihrem Gerät:** Zeitauswertung verarbeitet die Zeiterfassungs-Dateien, die Sie selbst öffnen, ausschließlich lokal auf Ihrem Computer. Die Inhalte dieser Dateien (z. B. Namen von Mitarbeitern, Datumsangaben und Arbeitszeiten) werden weder an SysIntegrate noch an Dritte übertragen.
>
> **Gespeicherte Einstellungen:** Die App speichert die zuletzt verwendete Spaltenzuordnung und den zuletzt verwendeten Ordner in einer Einstellungsdatei in Ihrem Windows-Benutzerprofil. Beim Deinstallieren der App wird diese Datei entfernt.
>
> **Keine Datenerhebung:** Die App erfasst keine personenbezogenen Daten, verwendet keine Analyse- oder Werbedienste und benötigt kein Benutzerkonto.
>
> **Updates:** In der Version aus dem Microsoft Store erfolgen Updates ausschließlich über den Microsoft Store. Dabei gilt die Datenschutzerklärung von Microsoft. Die Version von unserer Homepage prüft beim Start höchstens einmal täglich, ob eine neuere Version vorliegt. Dazu wird eine Versionsdatei von www.landsberg.systems abgerufen. Dabei wird, wie bei jedem Webseitenaufruf, Ihre IP-Adresse an unseren Webserver übermittelt. Sie können diese Prüfung unter „Hilfe“ abschalten.
>
> **Links:** Über das Hilfe-Menü können Sie unsere Website und die Online-Hilfe im Browser öffnen. Dort gilt die Datenschutzerklärung der Website.
>
> **Kontakt:** *Kontaktadresse für Datenschutzanfragen eintragen*
>
> Stand: Dezember 2026

---

## Bilder in [`bilder/`](bilder/)

| Datei | Partner-Center-Feld | Größe |
|---|---|---|
| `screenshot-1-summen.png` | Screenshots → Desktop (1. Bild) | 1920 × 1080 |
| `screenshot-2-rohdaten.png` | Screenshots → Desktop | 1920 × 1080 |
| `store-logo-300x300.png` | Store-Logos → 1:1 App-Kachelsymbol | 300 × 300 |
| `box-art-1080x1080.png` | Store-Logos → 1:1 Box-Art | 1080 × 1080 |
| `poster-art-720x1080.png` | Store-Logos → 2:3 Poster-Art | 720 × 1080 |
| `hero-art-1920x1080.png` | Werbegrafiken → 16:9 Super-Hero-Art (ohne Text, der Store legt den Titel darüber) | 1920 × 1080 |

Die Screenshots zeigen die echte App mit der fiktiven Beispieldatei. Ein dritter Screenshot mit der fertigen
Excel-Datei wäre sinnvoll. Am besten die Beispieldatei auswerten, in Excel öffnen und das Fenster abfotografieren.

Die Logos im Paket (Startmenü, Taskleiste, Kacheln) liegen unter `ZeitAuswertung.Package/Images/`.
Sie wurden aus der SysIntegrate-Marke und dem App-Icon erzeugt.
