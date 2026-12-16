using System.Runtime.InteropServices;

namespace ZeitAuswertung;

// Ohne Argumente (oder mit genau einer Datei, z. B. per Drag & Drop auf die .exe): GUI.
// Kommandozeile: ZeitAuswertung <eingabe.csv|xml> <ausgabe.xlsx> [--ma <regex>] [--datum <regex>] [--zeit <regex>]
static class Program
{
    [DllImport("kernel32.dll")]
    static extern bool AttachConsole(int processId);

    [STAThread]
    static int Main(string[] args)
    {
        if (args.Length >= 2)
        {
            AttachConsole(-1); // Ausgabe in die aufrufende Konsole
            return Cli.Run(args);
        }

        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm(args.FirstOrDefault()));
        return 0;
    }
}

static class Cli
{
    public static int Run(string[] args)
    {
        var positional = new List<string>();
        string ma = ColumnMatcher.DefaultMa, datum = ColumnMatcher.DefaultDatum, zeit = ColumnMatcher.DefaultZeit;
        for (int i = 0; i < args.Length; i++)
        {
            switch (args[i].ToLowerInvariant())
            {
                case "--ma": ma = args[++i]; break;
                case "--datum": datum = args[++i]; break;
                case "--zeit": zeit = args[++i]; break;
                default: positional.Add(args[i]); break;
            }
        }
        if (positional.Count < 2)
        {
            Console.WriteLine("\nAufruf: ZeitAuswertung <eingabe.csv|xml> <ausgabe.xlsx> [--ma <regex>] [--datum <regex>] [--zeit <regex>]");
            return 1;
        }

        try
        {
            var table = TableReader.Read(positional[0]);
            var m = new ColumnMatcher(ma, datum, zeit);
            int iMa = m.Guess(table, Role.Mitarbeiter), iDat = m.Guess(table, Role.Datum), iZeit = m.Guess(table, Role.Zeit);
            if (iMa < 0 || iDat < 0 || iZeit < 0)
                throw new InvalidDataException("Spalten Mitarbeiter/Datum/Zeit nicht erkannt. Gefunden: " + string.Join(", ", table.Columns));

            var (entries, _) = Converter.ToEntries(table, iMa, iDat, iZeit);
            if (entries.Count == 0) throw new InvalidDataException("Keine gültigen Einträge gefunden.");
            ExcelWriter.Write(entries, positional[1]);

            Console.WriteLine();
            foreach (var g in entries.GroupBy(e => e.Mitarbeiter))
                Console.WriteLine($"{g.Key,-25} {g.Sum(e => e.Stunden),8:0.00} h  ({g.Count()} Einträge)");
            Console.WriteLine($"Geschrieben: {Path.GetFullPath(positional[1])}");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"\nFehler: {ex.Message}");
            return 1;
        }
    }
}
