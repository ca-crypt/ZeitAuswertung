using ClosedXML.Excel;

namespace ZeitAuswertung;

public static class ExcelWriter
{
    static readonly XLColor HeadFill = XLColor.FromHtml("#D9D9D9");
    static readonly XLColor SumFill = XLColor.FromHtml("#C6EFCE");
    static readonly XLColor SumFont = XLColor.FromHtml("#006100");

    public static void Write(List<Entry> entries, string path)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Auswertung");

        ws.Cell(1, 1).Value = "Mitarbeiter";
        ws.Cell(1, 2).Value = "Datum";
        ws.Cell(1, 3).Value = "Stunden";
        var head = ws.Range(1, 1, 1, 3);
        head.Style.Font.Bold = true;
        head.Style.Fill.BackgroundColor = HeadFill;
        head.Style.Border.BottomBorder = XLBorderStyleValues.Thin;

        int row = 2;
        var sumCells = new List<(string Name, string Address)>();

        // Reihenfolge der Mitarbeiter wie in der Quelldatei, Einträge je Mitarbeiter nach Datum
        foreach (var g in entries.GroupBy(e => e.Mitarbeiter))
        {
            int first = row;
            foreach (var e in g.OrderBy(e => e.Datum))
            {
                ws.Cell(row, 1).Value = e.Mitarbeiter;
                ws.Cell(row, 2).Value = e.Datum;
                ws.Cell(row, 3).Value = e.Stunden;
                row++;
            }

            ws.Cell(row, 1).Value = $"Summe {g.Key}";
            ws.Cell(row, 3).FormulaA1 = $"SUM(C{first}:C{row - 1})";
            var sum = ws.Range(row, 1, row, 3);
            sum.Style.Font.Bold = true;
            sum.Style.Font.FontColor = SumFont;
            sum.Style.Fill.BackgroundColor = SumFill;
            sum.Style.Border.TopBorder = XLBorderStyleValues.Thin;
            sumCells.Add((g.Key, $"C{row}"));
            row += 2; // Leerzeile zwischen Mitarbeitern
        }

        ws.Column(2).Style.DateFormat.Format = "dd.MM.yyyy";
        ws.Column(3).Style.NumberFormat.Format = "0.00";
        ws.SheetView.FreezeRows(1);
        ws.Columns(1, 3).AdjustToContents();

        // Übersicht: eine Zeile je Mitarbeiter mit Verweis auf die Summe
        var ov = wb.Worksheets.Add("Übersicht");
        ov.Cell(1, 1).Value = "Mitarbeiter";
        ov.Cell(1, 2).Value = "Stunden gesamt";
        ov.Range(1, 1, 1, 2).Style.Font.Bold = true;
        ov.Range(1, 1, 1, 2).Style.Fill.BackgroundColor = HeadFill;
        int r = 2;
        foreach (var (name, addr) in sumCells)
        {
            ov.Cell(r, 1).Value = name;
            var cell = ov.Cell(r, 2);
            cell.FormulaA1 = $"'Auswertung'!{addr}";
            cell.Style.Fill.BackgroundColor = SumFill;
            cell.Style.Font.FontColor = SumFont;
            cell.Style.Font.Bold = true;
            r++;
        }
        ov.Column(2).Style.NumberFormat.Format = "0.00";
        ov.Columns(1, 2).AdjustToContents();

        wb.SaveAs(path);
    }
}
