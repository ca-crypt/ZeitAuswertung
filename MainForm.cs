using System.Data;
using System.Diagnostics;

namespace ZeitAuswertung;

public record Summary(string Mitarbeiter, int Einträge, double Stunden);

public class MainForm : Form
{
    static readonly Color MappedBack = Color.FromArgb(0xC6, 0xEF, 0xCE);
    static readonly Color MappedFore = Color.FromArgb(0x00, 0x61, 0x00);
    public const string HelpUrl = "https://www.landsberg.systems/zeitauswertung.html";
    const string WebsiteUrl = "https://www.landsberg.systems/";

    readonly Settings _settings = Settings.Load();
    readonly TextBox _txtFile = new() { ReadOnly = true, Dock = DockStyle.Fill, PlaceholderText = "CSV- oder XML-Datei auswählen oder hierher ziehen …" };
    readonly Button _btnBrowse = new() { Text = "Durchsuchen …", AutoSize = true };
    readonly Dictionary<Role, ComboBox> _combos = new();
    readonly CheckBox _chkRemember = new() { Text = "Spaltenzuordnung merken", AutoSize = true };
    readonly DataGridView _gridSum = CreateGrid();
    readonly DataGridView _gridRaw = CreateGrid();
    readonly Label _lblStatus = new() { AutoSize = true, Anchor = AnchorStyles.Left, ForeColor = SystemColors.GrayText };
    readonly Button _btnCreate = new() { Text = "XLSX erstellen …", AutoSize = true, Enabled = false, Padding = new Padding(8, 2, 8, 2) };

    string? _inputPath;
    RawTable? _table;
    List<Entry> _entries = [];
    bool _loading;

    public MainForm(string? initialFile = null)
    {
        Text = "Zeitauswertung";
        Font = new Font("Segoe UI", 9f);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(760, 600);
        MinimumSize = new Size(560, 460);
        StartPosition = FormStartPosition.CenterScreen;
        AllowDrop = true;
        Icon = LoadIcon();

        BuildLayout();
        BuildMenu();

        _gridSum.DataBindingComplete += (_, _) => _gridSum.ClearSelection();
        _gridRaw.DataBindingComplete += (_, _) => _gridRaw.ClearSelection();
        _chkRemember.Checked = _settings.ZuordnungMerken;
        _btnBrowse.Click += (_, _) => Browse();
        _btnCreate.Click += (_, _) => CreateXlsx();
        _chkRemember.CheckedChanged += (_, _) => { _settings.ZuordnungMerken = _chkRemember.Checked; SaveMapping(); };
        DragEnter += (_, e) => e.Effect = e.Data?.GetDataPresent(DataFormats.FileDrop) == true ? DragDropEffects.Copy : DragDropEffects.None;
        DragDrop += (_, e) => { if (e.Data?.GetData(DataFormats.FileDrop) is string[] { Length: > 0 } f) LoadFile(f[0]); };

        SetStatus("Bitte eine Eingabedatei wählen.");
        if (initialFile != null) Shown += (_, _) => LoadFile(initialFile);
        Shown += async (_, _) => await CheckForUpdatesAsync(manual: false);
    }

    void BuildLayout()
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 1, RowCount = 5 };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        // Kopfzeile: SysIntegrate-Logo + Titel
        var header = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 2, Margin = new Padding(0, 0, 0, 10) };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        var title = new Label { Text = "Zeitauswertung", AutoSize = true, Anchor = AnchorStyles.Left, Font = new Font("Segoe UI Semibold", 15f), ForeColor = Color.FromArgb(0x55, 0x55, 0x55) };
        header.Controls.Add(title, 0, 0);
        if (LoadLogo() is { } logo)
        {
            var pic = new PictureBox
            {
                Image = logo,
                SizeMode = PictureBoxSizeMode.Zoom,
                Size = new Size(LogicalToDeviceUnits(150), LogicalToDeviceUnits(42)),
                Anchor = AnchorStyles.Right,
                Cursor = Cursors.Hand,
                Margin = new Padding(0),
            };
            new ToolTip().SetToolTip(pic, WebsiteUrl);
            pic.Click += (_, _) => OpenUrl(WebsiteUrl);
            header.Controls.Add(pic, 1, 0);
        }
        root.Controls.Add(header, 0, 0);

        // Zeile 1: Eingabedatei
        var fileRow = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 3, Margin = new Padding(0, 0, 0, 8) };
        fileRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        fileRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        fileRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        fileRow.Controls.Add(new Label { Text = "Eingabedatei:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
        fileRow.Controls.Add(_txtFile, 1, 0);
        fileRow.Controls.Add(_btnBrowse, 2, 0);
        root.Controls.Add(fileRow, 0, 1);

        // Zeile 2: Spaltenzuordnung
        var group = new GroupBox { Text = "Spaltenzuordnung", Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(10, 6, 10, 8), Margin = new Padding(0, 0, 0, 8) };
        var map = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 2 };
        map.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        map.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        var labels = new Dictionary<Role, string> { [Role.Mitarbeiter] = "Mitarbeitername:", [Role.Datum] = "Datum:", [Role.Zeit] = "Arbeitszeit (Std.):" };
        int r = 0;
        foreach (var (role, label) in labels)
        {
            var cbo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 280, Enabled = false };
            cbo.SelectedIndexChanged += (_, _) => { if (!_loading) { SaveMapping(); Recalc(); } };
            _combos[role] = cbo;
            map.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(3, 3, 12, 3) }, 0, r);
            map.Controls.Add(cbo, 1, r++);
        }
        map.Controls.Add(_chkRemember, 1, r);
        group.Controls.Add(map);
        root.Controls.Add(group, 0, 2);

        // Zeile 3: Vorschau
        var tabs = new TabControl { Dock = DockStyle.Fill };
        var tabSum = new TabPage("Summen je Mitarbeiter") { Padding = new Padding(4) };
        var tabRaw = new TabPage("Rohdaten") { Padding = new Padding(4) };
        tabSum.Controls.Add(_gridSum);
        tabRaw.Controls.Add(_gridRaw);
        _gridRaw.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        tabs.TabPages.Add(tabSum);
        tabs.TabPages.Add(tabRaw);
        root.Controls.Add(tabs, 0, 3);

        // Zeile 4: Status + Button
        var bottom = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 2, Margin = new Padding(0, 8, 0, 0) };
        bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        bottom.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        bottom.Controls.Add(_lblStatus, 0, 0);
        bottom.Controls.Add(_btnCreate, 1, 0);
        root.Controls.Add(bottom, 0, 4);

        Controls.Add(root);
        AcceptButton = _btnCreate;
    }

    void BuildMenu()
    {
        var menu = new MenuStrip { Dock = DockStyle.Top };

        var datei = new ToolStripMenuItem("&Datei");
        var mnuCreate = new ToolStripMenuItem("&XLSX erstellen …", null, (_, _) => CreateXlsx()) { ShortcutKeys = Keys.Control | Keys.S };
        datei.DropDownItems.Add(new ToolStripMenuItem("Ö&ffnen …", null, (_, _) => Browse()) { ShortcutKeys = Keys.Control | Keys.O });
        datei.DropDownItems.Add(mnuCreate);
        datei.DropDownItems.Add(new ToolStripSeparator());
        datei.DropDownItems.Add(new ToolStripMenuItem("&Beenden", null, (_, _) => Close()));
        datei.DropDownOpening += (_, _) => mnuCreate.Enabled = _btnCreate.Enabled;

        var hilfe = new ToolStripMenuItem("&Hilfe");
        hilfe.DropDownItems.Add(new ToolStripMenuItem("&Online-Hilfe", null, (_, _) => OpenUrl(HelpUrl)) { ShortcutKeys = Keys.F1 });
        hilfe.DropDownItems.Add(new ToolStripMenuItem("SysIntegrate im &Web", null, (_, _) => OpenUrl(WebsiteUrl)));
        hilfe.DropDownItems.Add(new ToolStripSeparator());
        hilfe.DropDownItems.Add(new ToolStripMenuItem("Nach &Updates suchen …", null, async (_, _) => await CheckForUpdatesAsync(manual: true)));
        if (!AppPackage.IsPackaged) // Store-Version: Updates installiert der Store selbst
        {
            var mnuAuto = new ToolStripMenuItem("Beim Start automatisch nach Updates suchen") { CheckOnClick = true, Checked = _settings.UpdatesAutomatischPruefen };
            mnuAuto.CheckedChanged += (_, _) => { _settings.UpdatesAutomatischPruefen = mnuAuto.Checked; _settings.Save(); };
            hilfe.DropDownItems.Add(mnuAuto);
        }
        hilfe.DropDownItems.Add(new ToolStripSeparator());
        hilfe.DropDownItems.Add(new ToolStripMenuItem("Ü&ber Zeitauswertung …", null, (_, _) => ShowAbout()));

        menu.Items.Add(datei);
        menu.Items.Add(hilfe);
        MainMenuStrip = menu;
        Controls.Add(menu); // nach root hinzugefügt -> wird zuerst oben angedockt
    }

    /// <summary>Automatisch: höchstens einmal am Tag, still bei Fehlern, abgelehnte Version nicht erneut melden.</summary>
    async Task CheckForUpdatesAsync(bool manual)
    {
        // Store-Version: keine eigene Prüfung und kein Download von der Homepage (Store-Richtlinie),
        // Updates verteilt der Microsoft Store. Manuell nur auf die Store-Seite verweisen.
        if (AppPackage.IsPackaged)
        {
            if (manual) ShowStoreUpdateHint();
            return;
        }

        if (!manual)
        {
            if (!_settings.UpdatesAutomatischPruefen) return;
            if (_settings.LetzteUpdatePruefung is { } last && DateTime.Now - last < TimeSpan.FromDays(1)) return;
        }

        UpdateInfo? info;
        try
        {
            if (manual) UseWaitCursor = true;
            info = await UpdateChecker.CheckAsync();
            _settings.LetzteUpdatePruefung = DateTime.Now;
            _settings.Save();
        }
        catch (Exception ex)
        {
            if (manual)
                MessageBox.Show(this, $"Die Update-Prüfung ist fehlgeschlagen:\n\n{ex.Message}", "Nach Updates suchen",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        finally { UseWaitCursor = false; }

        if (IsDisposed) return;
        var current = UpdateChecker.Format(UpdateChecker.CurrentVersion);
        if (info == null)
        {
            if (manual)
                MessageBox.Show(this, $"Sie verwenden die aktuelle Version ({current}).", "Nach Updates suchen",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (!manual && info.Version == _settings.IgnorierteVersion) return;

        var notes = string.IsNullOrWhiteSpace(info.Notes) ? "" : $"\n\nNeu in dieser Version:\n{info.Notes.Trim()}";
        var answer = MessageBox.Show(this,
            $"Eine neue Version der Zeitauswertung ist verfügbar.\n\nInstalliert: {current}\nVerfügbar: {info.Version}{notes}\n\nDownload-Seite jetzt öffnen?",
            "Update verfügbar", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
        if (answer == DialogResult.Yes)
            OpenUrl(string.IsNullOrWhiteSpace(info.Download) ? HelpUrl : info.Download);
        else if (!manual)
        {
            _settings.IgnorierteVersion = info.Version; // beim nächsten Start nicht erneut nachfragen
            _settings.Save();
        }
    }

    void ShowStoreUpdateHint()
    {
        var current = UpdateChecker.Format(UpdateChecker.CurrentVersion);
        if (MessageBox.Show(this,
                $"Diese Zeitauswertung wurde über den Microsoft Store installiert.\n" +
                $"Updates werden vom Store automatisch heruntergeladen und installiert.\n\n" +
                $"Installierte Version: {current}\n\nSeite im Microsoft Store öffnen, um nach Updates zu suchen?",
                "Nach Updates suchen", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            OpenUrl(AppPackage.StoreUrl);
    }

    void ShowAbout()
    {
        var version = UpdateChecker.Format(UpdateChecker.CurrentVersion) + (AppPackage.IsPackaged ? " (Microsoft Store)" : "");
        MessageBox.Show(this,
            $"Zeitauswertung {version}\n\nWertet Zeiterfassungs-Exporte (CSV/XML) je Mitarbeiter aus und erstellt eine Excel-Datei.\n\n" +
            $"© 2026 SysIntegrate, Landsberg am Lech\n{WebsiteUrl}\n\nHilfe: {HelpUrl}",
            "Über Zeitauswertung", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    void OpenUrl(string url)
    {
        try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Der Browser konnte nicht geöffnet werden:\n\n{ex.Message}\n\n{url}", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    static Image? LoadLogo()
    {
        using var s = typeof(MainForm).Assembly.GetManifestResourceStream("ZeitAuswertung.Logo.png");
        return s == null ? null : new Bitmap(Image.FromStream(s));
    }

    static Icon? LoadIcon()
    {
        using var s = typeof(MainForm).Assembly.GetManifestResourceStream("ZeitAuswertung.App.ico");
        return s == null ? null : new Icon(s);
    }

    static DataGridView CreateGrid() => new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        AllowUserToResizeRows = false,
        RowHeadersVisible = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        BackgroundColor = SystemColors.Window,
        BorderStyle = BorderStyle.None,
    };

    void Browse()
    {
        using var dlg = new OpenFileDialog
        {
            Title = "Eingabedatei wählen",
            Filter = "Zeiterfassung (*.csv;*.xml;*.txt)|*.csv;*.xml;*.txt|Alle Dateien (*.*)|*.*",
            InitialDirectory = _settings.LetzterOrdner ?? Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + "\\Downloads",
        };
        if (dlg.ShowDialog(this) == DialogResult.OK) LoadFile(dlg.FileName);
    }

    void LoadFile(string path)
    {
        try
        {
            _table = TableReader.Read(path);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Die Datei konnte nicht gelesen werden:\n\n{ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        if (_table.Columns.Count == 0)
        {
            MessageBox.Show(this, "In der Datei wurden keine Spalten gefunden.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _inputPath = path;
        _txtFile.Text = path;
        _settings.LetzterOrdner = Path.GetDirectoryName(path);
        _settings.Save();

        // Spalten in die Auswahllisten; Vorauswahl: gespeicherte Zuordnung, sonst Regex-Erkennung
        _loading = true;
        var matcher = new ColumnMatcher();
        foreach (var (role, cbo) in _combos)
        {
            cbo.Items.Clear();
            cbo.Items.AddRange(_table.Columns.Cast<object>().ToArray());
            cbo.Enabled = true;

            int idx = -1;
            var saved = _chkRemember.Checked ? _settings.Get(role) : null;
            if (saved != null) idx = _table.Columns.FindIndex(c => c.Equals(saved, StringComparison.OrdinalIgnoreCase));
            if (idx < 0) idx = matcher.Guess(_table, role);
            cbo.SelectedIndex = idx;
        }
        _loading = false;

        // Rohdaten-Vorschau
        var dt = new DataTable();
        foreach (var c in _table.Columns) dt.Columns.Add(c);
        foreach (var row in _table.Rows.Take(500)) dt.Rows.Add(row.Cast<object?>().ToArray());
        _gridRaw.DataSource = dt;
        foreach (DataGridViewColumn col in _gridRaw.Columns) col.SortMode = DataGridViewColumnSortMode.NotSortable;

        Recalc();
    }

    void SaveMapping()
    {
        if (_chkRemember.Checked)
            foreach (var (role, cbo) in _combos)
                if (cbo.SelectedItem is string s) _settings.Set(role, s);
        _settings.Save();
    }

    void Recalc()
    {
        if (_table == null) return;
        HighlightRawColumns();

        int iMa = _combos[Role.Mitarbeiter].SelectedIndex;
        int iDat = _combos[Role.Datum].SelectedIndex;
        int iZeit = _combos[Role.Zeit].SelectedIndex;

        if (iMa < 0 || iDat < 0 || iZeit < 0)
        {
            _entries = [];
            _gridSum.DataSource = null;
            _btnCreate.Enabled = false;
            SetStatus("Bitte alle drei Spalten zuordnen.", warn: true);
            return;
        }

        (_entries, int skipped) = Converter.ToEntries(_table, iMa, iDat, iZeit);
        var summary = _entries.GroupBy(e => e.Mitarbeiter)
            .Select(g => new Summary(g.Key, g.Count(), g.Sum(e => e.Stunden)))
            .ToList();

        _gridSum.DataSource = summary;
        var colH = _gridSum.Columns[nameof(Summary.Stunden)]!;
        colH.DefaultCellStyle.Format = "0.00";
        colH.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        colH.DefaultCellStyle.BackColor = MappedBack;
        colH.DefaultCellStyle.ForeColor = MappedFore;
        colH.DefaultCellStyle.Font = new Font(Font, FontStyle.Bold);
        _gridSum.Columns[nameof(Summary.Einträge)]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        _gridSum.Columns[nameof(Summary.Mitarbeiter)]!.FillWeight = 250;

        _btnCreate.Enabled = _entries.Count > 0;
        if (_entries.Count == 0)
            SetStatus("Keine gültigen Zeilen – passt die Spaltenzuordnung?", warn: true);
        else
            SetStatus($"{_entries.Count} Buchungen, {summary.Count} Mitarbeiter, {summary.Sum(s => s.Stunden):0.00} Std. gesamt" +
                      (skipped > 0 ? $"  ·  {skipped} Zeilen übersprungen (Summen/leer)" : ""));
    }

    void HighlightRawColumns()
    {
        if (_gridRaw.Columns.Count == 0) return;
        var mapped = _combos.Where(kv => kv.Value.SelectedIndex >= 0).ToDictionary(kv => kv.Value.SelectedIndex, kv => kv.Key);
        for (int i = 0; i < _gridRaw.Columns.Count; i++)
        {
            var col = _gridRaw.Columns[i];
            bool isMapped = mapped.TryGetValue(i, out var role);
            col.HeaderText = isMapped ? $"{_table!.Columns[i]}  ▸ {role}" : _table!.Columns[i];
            col.DefaultCellStyle.BackColor = isMapped ? MappedBack : Color.Empty;
        }
    }

    void CreateXlsx()
    {
        if (_entries.Count == 0 || _inputPath == null) return;

        using var dlg = new SaveFileDialog
        {
            Title = "Auswertung speichern",
            Filter = "Excel-Arbeitsmappe (*.xlsx)|*.xlsx",
            InitialDirectory = Path.GetDirectoryName(_inputPath),
            FileName = Path.GetFileNameWithoutExtension(_inputPath) + "_Auswertung.xlsx",
            OverwritePrompt = true,
        };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            UseWaitCursor = true;
            ExcelWriter.Write(_entries, dlg.FileName);
        }
        catch (IOException ex)
        {
            MessageBox.Show(this, $"Die Datei konnte nicht gespeichert werden (evtl. noch in Excel geöffnet?):\n\n{ex.Message}",
                Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        finally { UseWaitCursor = false; }

        SaveMapping();
        if (MessageBox.Show(this, $"Auswertung gespeichert:\n{dlg.FileName}\n\nJetzt öffnen?", Text,
                MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
        {
            Process.Start(new ProcessStartInfo(dlg.FileName) { UseShellExecute = true });
        }
    }

    void SetStatus(string text, bool warn = false)
    {
        _lblStatus.Text = text;
        _lblStatus.ForeColor = warn ? Color.FromArgb(0x9C, 0x57, 0x00) : SystemColors.GrayText;
    }
}
