using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace ZeitAuswertung;

public record Entry(string Mitarbeiter, DateTime Datum, double Stunden);

/// <summary>Eingelesene Rohtabelle: Spaltennamen + Zeilen (unabhängig von CSV/XML).</summary>
public class RawTable
{
    public List<string> Columns { get; } = [];
    public List<string?[]> Rows { get; } = [];
}

public enum Role { Mitarbeiter, Datum, Zeit }

/// <summary>Erkennt Spalten anhand von Regex-Mustern auf den Spaltennamen.</summary>
public class ColumnMatcher
{
    public const string DefaultMa = @"^(mitarbeiter(name)?|name|employee|person)$";
    public const string DefaultDatum = @"^(tag|datum|date|arbeitstag)$";
    public const string DefaultZeit = @"^(arbeitszeit|zeit|stunden|std|dauer|hours|time)$";

    readonly Dictionary<Role, Regex> _rx;

    public ColumnMatcher(string ma = DefaultMa, string datum = DefaultDatum, string zeit = DefaultZeit)
    {
        _rx = new()
        {
            [Role.Mitarbeiter] = new Regex(ma, RegexOptions.IgnoreCase),
            [Role.Datum] = new Regex(datum, RegexOptions.IgnoreCase),
            [Role.Zeit] = new Regex(zeit, RegexOptions.IgnoreCase),
        };
    }

    public bool Matches(Role role, string column) => _rx[role].IsMatch(column.Trim());
    public bool MatchesAny(string column) => _rx.Keys.Any(r => Matches(r, column));
    public int Guess(RawTable t, Role role) => t.Columns.FindIndex(c => Matches(role, c));
}

public static class TableReader
{
    public static RawTable Read(string path)
    {
        var text = ReadText(path);
        return text.TrimStart().StartsWith('<') ? FromXml(text) : FromCsv(text);
    }

    /// <summary>UTF-8 versuchen, sonst Windows-1252/Latin1 (typisch für deutsche Exporte).</summary>
    static string ReadText(string path)
    {
        var bytes = File.ReadAllBytes(path);
        try { return new UTF8Encoding(false, true).GetString(bytes).TrimStart('﻿'); }
        catch (DecoderFallbackException) { return Encoding.Latin1.GetString(bytes); }
    }

    static RawTable FromCsv(string text)
    {
        var lines = text.Split('\n').Select(l => l.TrimEnd('\r')).Where(l => l.Trim().Length > 0).ToList();
        var t = new RawTable();
        if (lines.Count == 0) return t;

        // Trennzeichen: das, welches in den ersten Zeilen die meisten Spalten ergibt
        var probe = lines.Take(10).ToList();
        char sep = new[] { ';', '\t', ',' }
            .OrderByDescending(s => probe.Min(l => SplitCsv(l, s).Count))
            .First();

        // Kopfzeile: erste Zeile mit einem bekannten Spaltennamen, sonst die erste Zeile
        var matcher = new ColumnMatcher();
        int headerIdx = Enumerable.Range(0, Math.Min(lines.Count, 20))
            .FirstOrDefault(i => SplitCsv(lines[i], sep).Any(matcher.MatchesAny));

        t.Columns.AddRange(UniqueNames(SplitCsv(lines[headerIdx], sep)));
        foreach (var line in lines.Skip(headerIdx + 1))
        {
            var f = SplitCsv(line, sep);
            var row = new string?[t.Columns.Count];
            for (int i = 0; i < row.Length && i < f.Count; i++) row[i] = f[i];
            t.Rows.Add(row);
        }
        return t;
    }

    static RawTable FromXml(string text)
    {
        var doc = XDocument.Parse(text);
        var t = new RawTable();

        static List<(string Name, string Value)> Fields(XElement el) =>
            el.Attributes().Select(a => (a.Name.LocalName, a.Value))
              .Concat(el.Elements().Where(c => !c.HasElements).Select(c => (c.Name.LocalName, c.Value)))
              .ToList();

        // Datensatz-Element = am häufigsten vorkommendes Element mit mindestens zwei einfachen Feldern
        var records = doc.Descendants()
            .Where(e => Fields(e).Count >= 2)
            .GroupBy(e => e.Name)
            .OrderByDescending(g => g.Count())
            .FirstOrDefault();
        if (records == null) return t;

        var rows = records.Select(Fields).ToList();
        t.Columns.AddRange(rows.SelectMany(r => r.Select(f => f.Name)).Distinct());
        foreach (var r in rows)
            t.Rows.Add(t.Columns.Select(c => (string?)r.FirstOrDefault(f => f.Name == c).Value).ToArray());
        return t;
    }

    static IEnumerable<string> UniqueNames(List<string> header)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i < header.Count; i++)
        {
            var name = string.IsNullOrWhiteSpace(header[i]) ? $"Spalte {i + 1}" : header[i].Trim();
            var n = name;
            for (int k = 2; !seen.Add(n); k++) n = $"{name} ({k})";
            yield return n;
        }
    }

    static List<string> SplitCsv(string line, char sep)
    {
        var result = new List<string>();
        var sb = new StringBuilder();
        bool quoted = false;
        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];
            if (quoted)
            {
                if (c == '"' && i + 1 < line.Length && line[i + 1] == '"') { sb.Append('"'); i++; }
                else if (c == '"') quoted = false;
                else sb.Append(c);
            }
            else if (c == '"') quoted = true;
            else if (c == sep) { result.Add(sb.ToString()); sb.Clear(); }
            else sb.Append(c);
        }
        result.Add(sb.ToString());
        return result;
    }
}

public static class Converter
{
    static readonly CultureInfo De = CultureInfo.GetCultureInfo("de-DE");
    static readonly Regex DecimalTime = new(@"^\s*(\d+)(?:[,.](\d+))?\s*(h|std\.?)?\s*$", RegexOptions.IgnoreCase);
    static readonly Regex ClockTime = new(@"^\s*(\d+):(\d{1,2})(?::\d{1,2})?\s*$");

    /// <summary>Wandelt die Rohtabelle um. Zeilen ohne gültiges Datum/Zeit (z. B. Zwischensummen) werden übersprungen.</summary>
    public static (List<Entry> Entries, int Skipped) ToEntries(RawTable t, int iMa, int iDatum, int iZeit)
    {
        var list = new List<Entry>();
        int skipped = 0;
        foreach (var row in t.Rows)
        {
            var ma = row[iMa];
            if (!string.IsNullOrWhiteSpace(ma) && TryDate(row[iDatum], out var d) && TryHours(row[iZeit], out var h))
                list.Add(new Entry(ma.Trim(), d, h));
            else
                skipped++;
        }
        return (list, skipped);
    }

    static bool TryDate(string? s, out DateTime d)
    {
        d = default;
        if (string.IsNullOrWhiteSpace(s)) return false;
        s = s.Trim();
        string[] formats = ["dd.MM.yyyy", "d.M.yyyy", "dd.MM.yy", "yyyy-MM-dd", "yyyy-MM-ddTHH:mm:ss", "dd/MM/yyyy"];
        return DateTime.TryParseExact(s, formats, De, DateTimeStyles.AllowWhiteSpaces, out d)
            || DateTime.TryParse(s, De, DateTimeStyles.AllowWhiteSpaces, out d);
    }

    static bool TryHours(string? s, out double h)
    {
        h = 0;
        if (string.IsNullOrWhiteSpace(s)) return false;

        var m = ClockTime.Match(s);           // 7:45 -> 7,75
        if (m.Success)
        {
            h = int.Parse(m.Groups[1].Value) + int.Parse(m.Groups[2].Value) / 60.0;
            return true;
        }
        m = DecimalTime.Match(s);             // 7,75 / 7.75 / 8 / 8h
        if (m.Success)
        {
            var num = m.Groups[1].Value + (m.Groups[2].Success ? "." + m.Groups[2].Value : "");
            h = double.Parse(num, CultureInfo.InvariantCulture);
            return true;
        }
        return false;
    }
}
