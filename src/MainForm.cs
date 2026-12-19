// HueHop - Copyright (C) 2026 Matteo Grimoldi
// SPDX-License-Identifier: GPL-3.0-or-later
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HueHop
{
    public static class Ui
    {
        public static readonly Color Back = Color.FromArgb(24, 25, 28), Panel = Color.FromArgb(34, 36, 40), Line = Color.FromArgb(58, 61, 67),
            Fore = Color.FromArgb(236, 237, 239), Muted = Color.FromArgb(160, 165, 173), Accent = Color.FromArgb(255, 138, 76), Select = Color.FromArgb(72, 56, 48),
            Hover = Color.FromArgb(46, 48, 54), AccentHot = Color.FromArgb(255, 158, 104), AccentDown = Color.FromArgb(226, 114, 56), OnAccent = Color.FromArgb(30, 18, 10);

        [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr h, int attr, ref int value, int size);
        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)] static extern int SetWindowTheme(IntPtr h, string app, string ids);
        public static void DarkScroll(Control c)
        {
            c.HandleCreated += delegate { try { SetWindowTheme(c.Handle, "DarkMode_Explorer", null); } catch (Exception) { } };
        }
        public static void DarkTitle(Form f)
        {
            f.HandleCreated += delegate { try { int on = 1; DwmSetWindowAttribute(f.Handle, 20, ref on, 4); } catch (Exception) { } };
        }
        public static Button Button(string text, bool primary, EventHandler click)
        {
            Button b = new FlatButton(primary) { Text = text, Margin = new Padding(0, 0, 8, 0) };
            b.Click += click;
            return b;
        }
        public static Label Label(string text, Color color)
        {
            return new Label { Text = text, AutoSize = true, ForeColor = color, Anchor = AnchorStyles.Left, Margin = new Padding(0, 0, 8, 0) };
        }
        public static FlowLayoutPanel Row(params Control[] c)
        {
            FlowLayoutPanel p = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Dock = DockStyle.Fill, WrapContents = true, Margin = new Padding(0, 0, 0, 10) };
            p.Controls.AddRange(c);
            return p;
        }
        public static DataGridView Grid()
        {
            DataGridView g = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = Panel, GridColor = Line, BorderStyle = BorderStyle.None, RowHeadersVisible = false,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, AllowUserToResizeRows = false, MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                EnableHeadersVisualStyles = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None, ReadOnly = true, StandardTab = true, Margin = new Padding(0, 0, 0, 12),
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize };
            g.RowTemplate.Height = SystemFonts.MessageBoxFont.Height + 18;
            foreach (Control bar in g.Controls) DarkScroll(bar);
            g.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleLeft, Font = SystemFonts.MessageBoxFont, BackColor = Panel, ForeColor = Fore, SelectionBackColor = Select, SelectionForeColor = Fore, Padding = new Padding(4, 0, 4, 0) };
            g.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleLeft, Font = SystemFonts.MessageBoxFont, BackColor = Panel, ForeColor = Muted, SelectionBackColor = Panel, SelectionForeColor = Muted, Padding = new Padding(4) };
            return g;
        }
        public static Icon AppIcon()
        {
            using (Stream s = typeof(Ui).Assembly.GetManifestResourceStream("HueHop.icon.ico")) return s == null ? SystemIcons.Application : new Icon(s);
        }
    }

    class Dialog : Form
    {
        readonly Control input;
        Dialog(string title, string prompt, Control input, string ok, string cancel, Size size)
        {
            this.input = input;
            Text = title; Font = SystemFonts.MessageBoxFont; AutoScaleMode = AutoScaleMode.Dpi; AutoScaleDimensions = new SizeF(96, 96);
            ClientSize = size; BackColor = Ui.Back; ForeColor = Ui.Fore; MinimizeBox = false; MaximizeBox = false; ShowInTaskbar = false;
            FormBorderStyle = FormBorderStyle.FixedDialog; StartPosition = FormStartPosition.CenterParent; Ui.DarkTitle(this);
            Button yes = Ui.Button(ok, true, delegate { DialogResult = DialogResult.OK; });
            Button no = cancel == null ? null : Ui.Button(cancel, false, delegate { DialogResult = DialogResult.Cancel; });
            TableLayoutPanel t = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(16), ColumnCount = 1, RowCount = 3 };
            t.RowStyles.Add(new RowStyle()); t.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); t.RowStyles.Add(new RowStyle());
            Label l = Ui.Label(prompt, Ui.Fore); l.Margin = new Padding(0, 0, 0, 12); l.MaximumSize = new Size(size.Width - 32, 0);
            if (input != null) { input.Dock = DockStyle.Fill; input.BackColor = Ui.Panel; input.ForeColor = Ui.Fore; input.Margin = new Padding(0, 0, 0, 12); Ui.DarkScroll(input); }
            t.Controls.Add(l, 0, 0); if (input != null) t.Controls.Add(input, 0, 1);
            t.Controls.Add(no == null ? Ui.Row(yes) : Ui.Row(yes, no), 0, 2);
            Controls.Add(t); AcceptButton = yes; CancelButton = no ?? yes; ActiveControl = input ?? yes;
        }

        /// <summary>Message in the app's own style. With <paramref name="ask"/> it has a Cancel button and returns the answer.</summary>
        public static bool Message(IWin32Window owner, string text, bool ask)
        {
            Size s = TextRenderer.MeasureText(text, SystemFonts.MessageBoxFont, new Size(380, 0), TextFormatFlags.WordBreak);
            return Message(owner, text, ask, 420, s.Height);
        }

        public static bool Message(IWin32Window owner, string text, bool ask, int width, int textHeight)
        {
            using (Dialog d = new Dialog("HueHop", text, null, "OK", ask ? T.Cancel : null, new Size(width, textHeight + 110))) return d.ShowDialog(owner) == DialogResult.OK;
        }

        public static string AskText(IWin32Window owner, string title, string prompt, string value)
        {
            using (Dialog d = new Dialog(title, prompt, new TextBox { Text = value, BorderStyle = BorderStyle.FixedSingle, MaxLength = 40 }, "OK", T.Cancel, new Size(360, 150)))
                return d.ShowDialog(owner) == DialogResult.OK && d.input.Text.Trim().Length > 0 ? d.input.Text.Trim() : null;
        }

        public static string PickApp(IWin32Window owner, List<KeyValuePair<string, string>> apps)
        {
            ListBox box = new ListBox { BorderStyle = BorderStyle.FixedSingle, IntegralHeight = false };
            foreach (KeyValuePair<string, string> a in apps) box.Items.Add(a.Key + "   -   " + a.Value);
            if (box.Items.Count > 0) box.SelectedIndex = 0;
            using (Dialog d = new Dialog(T.AddRunning.TrimEnd(new[] { '.' }), T.PickProgram, box, T.Add, T.Cancel, new Size(520, 380)))
            {
                box.DoubleClick += delegate { if (box.SelectedIndex >= 0) d.DialogResult = DialogResult.OK; };
                return d.ShowDialog(owner) == DialogResult.OK && box.SelectedIndex >= 0 ? apps[box.SelectedIndex].Key : null;
            }
        }
    }

    public class MainForm : Form
    {
        readonly Config cfg;
        readonly string path;
        readonly IMonitorApi api;
        readonly Engine engine;
        readonly Func<List<MonitorInfo>> listMonitors;
        readonly DropDown monitors = new DropDown(280), codes = new DropDown(84), desktop = new DropDown(200);
        readonly DataGridView profiles = Ui.Grid(), games = Ui.Grid();
        readonly Label status = Ui.Label("", Ui.Muted);
        readonly Button pause;
        readonly CheckBox startup = new Switch { Text = T.StartWithWindows, Anchor = AnchorStyles.Left, Margin = new Padding(8, 0, 16, 0) };
        readonly Timer timer = new Timer { Interval = 500 };
        sealed class KeepChoice { public override string ToString() { return T.KeepDesktop; } }
        static readonly object keep = new KeepChoice();
        readonly TableLayoutPanel layout;
        int profilesRow;
        bool loading;
        int hotRow = -1;
        ContextMenuStrip profileMenu, moreMenu;
        DateTime profileMenuClosed;

        public event Action StatusChanged;
        public event Action HiddenToTray;
        /// <summary>Raised after the interface language was changed and saved: the app restarts to apply it.</summary>
        public event Action LanguageChanged;
        public bool ReallyClose;
        public string StatusText { get { return status.Text; } }

        public MainForm(Config cfg, string path, IMonitorApi api, Engine engine, Func<List<MonitorInfo>> listMonitors)
        {
            this.cfg = cfg; this.path = path; this.api = api; this.engine = engine; this.listMonitors = listMonitors;
            Text = "HueHop"; Icon = Ui.AppIcon(); Font = SystemFonts.MessageBoxFont; BackColor = Ui.Back; ForeColor = Ui.Fore;
            AutoScaleMode = AutoScaleMode.Dpi; AutoScaleDimensions = new SizeF(96, 96);
            ClientSize = new Size(700, 760); MinimumSize = new Size(640, 640); StartPosition = FormStartPosition.CenterScreen; Ui.DarkTitle(this);

            profiles.Columns.Add("name", T.ColProfile); profiles.Columns.Add("value", T.ColValue); profiles.Columns.Add("notice", T.ColNotice);
            profiles.Columns[1].FillWeight = 30; profiles.Columns[2].FillWeight = 30;
            games.Columns.Add("exe", T.ColProgram); games.Columns.Add("profile", T.ColProfile); games.Columns[1].FillWeight = 60;
            foreach (DataGridView g in new[] { profiles, games }) foreach (DataGridViewColumn c in g.Columns) c.SortMode = DataGridViewColumnSortMode.NotSortable;
            foreach (int c in DdcMonitorApi.ModeCodes) codes.Items.Add(c.ToString("X2"));

            pause = Ui.Button(T.Pause, false, delegate { TogglePause(); });
            TableLayoutPanel t = layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(22, 20, 22, 12), ColumnCount = 1 };
            Action<Control, bool> add = (c, fill) => { t.RowStyles.Add(fill ? new RowStyle(SizeType.Percent, 50) : new RowStyle()); t.Controls.Add(c, 0, t.RowStyles.Count - 1); };
            add(Ui.Row(Ui.Label(T.Monitor, Ui.Muted), monitors, Ui.Label(T.CodeLabel, Ui.Muted), codes, Ui.Button(T.Refresh, false, delegate { LoadMonitors(); })), false);
            add(Title(T.Profiles), false); add(Hint(T.ProfilesHint), false); add(profiles, true); profilesRow = t.RowStyles.Count - 1;
            add(Ui.Row(Ui.Button(T.Capture, true, CaptureProfile), Ui.Button(T.Test, false, TestProfile), Ui.Button(T.Rename, false, RenameProfile), Ui.Button(T.Remove, false, RemoveProfile)), false);
            add(Ui.Row(Ui.Label(T.DesktopUses, Ui.Muted), desktop), false);
            add(Title(T.Games), false); add(Hint(T.GamesHint), false); add(games, true);
            add(Ui.Row(Ui.Button(T.AddRunning, true, AddRunning), Ui.Button(T.AddFile, false, AddFile), Ui.Button(T.Remove, false, RemoveGame)), false);
            Button more = null;
            more = Ui.Button(T.More, false, delegate { ShowMoreMenu(more); });
            add(Ui.Row(pause, more, startup, status), false);
            Controls.Add(t);

            monitors.SelectedIndexChanged += delegate { if (!loading && monitors.SelectedItem != null) { cfg.MonitorId = ((MonitorInfo)monitors.SelectedItem).Id; Changed(); } };
            codes.SelectedIndexChanged += CodeChanged;
            desktop.SelectedIndexChanged += delegate { if (loading || desktop.SelectedItem == null) return; cfg.KeepDesktop = desktop.SelectedItem == keep; if (!cfg.KeepDesktop) cfg.DesktopProfile = (string)desktop.SelectedItem; Changed(); };
            games.CellPainting += PaintProfileCell;
            profiles.CellPainting += PaintNoticeCell;
            profiles.CellClick += delegate(object o, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0 && e.ColumnIndex == 2) ToggleNotice(e.RowIndex); };
            profiles.CellMouseEnter += delegate(object o, DataGridViewCellEventArgs e) { profiles.Cursor = e.RowIndex >= 0 && e.ColumnIndex == 2 ? Cursors.Hand : Cursors.Default; };
            profiles.KeyDown += delegate(object o, KeyEventArgs e)
            {
                if (e.KeyCode != Keys.Space || profiles.CurrentRow == null) return;
                e.Handled = true; ToggleNotice(profiles.CurrentRow.Index);
            };
            games.CellClick += delegate(object o, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0 && e.ColumnIndex == 1) OpenProfileMenu(e.RowIndex); };
            games.CellMouseEnter += delegate(object o, DataGridViewCellEventArgs e) { hotRow = e.ColumnIndex == 1 ? e.RowIndex : -1; games.Cursor = hotRow >= 0 ? Cursors.Hand : Cursors.Default; games.InvalidateColumn(1); };
            games.CellMouseLeave += delegate { hotRow = -1; games.Cursor = Cursors.Default; games.InvalidateColumn(1); };
            games.KeyDown += delegate(object o, KeyEventArgs e)
            {
                if ((e.KeyCode != Keys.Enter && e.KeyCode != Keys.Space && e.KeyCode != Keys.F4) || games.CurrentRow == null) return;
                e.Handled = true; OpenProfileMenu(games.CurrentRow.Index);
            };
            loading = true; try { startup.Checked = Startup.Enabled; } catch (Exception) { } loading = false;
            startup.CheckedChanged += delegate
            {
                if (loading) return;
                try { Startup.Enabled = startup.Checked; } catch (Exception ex) { Warn(ex.Message); }
            };
            timer.Tick += delegate { UpdateStatus(); };
            timer.Start();
            LoadMonitors(); Reload(null); UpdateStatus();
        }

        static Rectangle FieldIn(Rectangle cell) { return new Rectangle(cell.X + 4, cell.Y + 3, cell.Width - 10, cell.Height - 7); }

        void PaintProfileCell(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != 1) return;
            e.PaintBackground(e.CellBounds, (e.State & DataGridViewElementStates.Selected) != 0);
            SmoothingMode old = e.Graphics.SmoothingMode;
            Draw.Field(e.Graphics, FieldIn(e.CellBounds), (string)e.Value, games.Font, hotRow == e.RowIndex, true);
            e.Graphics.SmoothingMode = old; e.Handled = true;
        }

        void PaintNoticeCell(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != 2) return;
            e.PaintBackground(e.CellBounds, (e.State & DataGridViewElementStates.Selected) != 0);
            bool on = (string)e.Value == T.On;
            float u = profiles.Font.Height / 16f;
            Rectangle pill = new Rectangle(e.CellBounds.X + (int)(8 * u), e.CellBounds.Y + (e.CellBounds.Height - (int)(18 * u)) / 2, (int)(34 * u), (int)(18 * u));
            SmoothingMode old = e.Graphics.SmoothingMode;
            Draw.Box(e.Graphics, pill, on ? Ui.Accent : Ui.Panel, on ? Ui.Accent : Ui.Muted, pill.Height / 2f);
            int d = pill.Height - (int)(6 * u);
            Rectangle knob = new Rectangle(on ? pill.Right - d - (int)(3 * u) : pill.X + (int)(3 * u), pill.Y + (int)(3 * u), d, d);
            using (Brush b = new SolidBrush(on ? Color.White : Ui.Muted)) e.Graphics.FillEllipse(b, knob);
            TextRenderer.DrawText(e.Graphics, (string)e.Value, profiles.Font, new Point(pill.Right + (int)(8 * u), e.CellBounds.Y + (e.CellBounds.Height - profiles.Font.Height) / 2), Ui.Muted);
            e.Graphics.SmoothingMode = old; e.Handled = true;
        }

        void ToggleNotice(int row)
        {
            Profile p = cfg.Find((string)profiles.Rows[row].Cells[0].Value);
            if (p == null) return;
            p.Quiet = !p.Quiet; profiles.Rows[row].Cells[2].Value = p.Quiet ? T.Off : T.On; Changed();
        }

        public void OpenProfileMenu(int row)
        {
            if ((DateTime.UtcNow - profileMenuClosed).TotalMilliseconds < 200) return;
            GameRule g = cfg.FindGame((string)games.Rows[row].Cells[0].Value);
            if (g == null) return;
            Rectangle f = FieldIn(games.GetCellDisplayRectangle(1, row, false));
            if (profileMenu != null) profileMenu.Dispose();
            profileMenu = Menus.Choices(cfg.Profiles.Select(p => (object)p.Name), g.Profile, Font, f.Width, v =>
            {
                g.Profile = (string)v; games.Rows[row].Cells[1].Value = v; Changed();
            });
            profileMenu.Closed += delegate { profileMenuClosed = DateTime.UtcNow; };
            profileMenu.Show(games, new Point(f.X, f.Bottom + 2));
        }

        static Label Title(string s) { return new Label { Text = s, AutoSize = true, Font = new Font(SystemFonts.MessageBoxFont.FontFamily, 12.5f, FontStyle.Bold), Margin = new Padding(0, 10, 0, 2) }; }
        static Label Hint(string s) { return new Label { Text = s, AutoSize = true, ForeColor = Ui.Muted, Margin = new Padding(0, 0, 0, 8) }; }
        void Warn(string s) { Dialog.Message(this, s, false); }
        bool Confirm(string s) { return Dialog.Message(this, s, true); }

        void Changed()
        {
            engine.SetConfig(cfg);
            try { cfg.Save(path); } catch (Exception ex) { Warn(ex.Message); }
            if (cfg.Profiles.Count > 0) try { cfg.Export(Config.BackupPath); } catch (Exception) { }
        }

        void LoadMonitors()
        {
            loading = true;
            monitors.Items.Clear(); monitors.SelectedItem = null;
            foreach (MonitorInfo m in listMonitors()) monitors.Items.Add(m);
            MonitorInfo saved = monitors.Items.Cast<MonitorInfo>().FirstOrDefault(m => string.Equals(m.Id, cfg.MonitorId, StringComparison.OrdinalIgnoreCase));
            if (saved != null) monitors.SelectedItem = saved;
            else if (cfg.Profiles.Count == 0 && monitors.Items.Count > 0)
            {
                monitors.SelectedItem = monitors.Items.Cast<MonitorInfo>().FirstOrDefault(m => m.Name.StartsWith("LG")) ?? monitors.Items[0];
                cfg.MonitorId = ((MonitorInfo)monitors.SelectedItem).Id;
            }
            codes.SelectedItem = cfg.ModeCode.ToString("X2");
            loading = false;
        }

        void Reload(string selectProfile)
        {
            loading = true;
            string[] names = cfg.Profiles.Select(p => p.Name).ToArray();
            profiles.Rows.Clear(); games.Rows.Clear(); desktop.Items.Clear(); desktop.SelectedItem = null;
            foreach (Profile p in cfg.Profiles) profiles.Rows.Add(p.Name, p.Value, p.Quiet ? T.Off : T.On);
            desktop.Items.AddRange(names); if (names.Length > 0) desktop.Items.Add(keep);
            Profile d = cfg.Find(cfg.DesktopProfile);
            if (cfg.KeepDesktop && names.Length > 0) desktop.SelectedItem = keep; else if (d != null) desktop.SelectedItem = d.Name;
            foreach (GameRule g in cfg.Games) games.Rows.Add(g.Exe, g.Profile);
            Fit();
            foreach (DataGridViewRow r in profiles.Rows) if ((string)r.Cells[0].Value == selectProfile) profiles.CurrentCell = r.Cells[0];
            loading = false;
        }

        /// <summary>Whole rows only: the profile list grows with its content (3 to 7 rows), the games list takes the rest.</summary>
        void Fit()
        {
            if (!IsHandleCreated) return;
            int row = profiles.RowTemplate.Height, head = profiles.ColumnHeadersHeight;
            layout.RowStyles[profilesRow] = new RowStyle(SizeType.Absolute, head + row * Math.Max(3, Math.Min(7, profiles.Rows.Count)) + profiles.Margin.Vertical + 1);
            layout.PerformLayout();
            int missing = head + row * 3 - games.Height;
            if (missing > 0 && WindowState == FormWindowState.Normal)
            {
                Rectangle area = Screen.FromControl(this).WorkingArea;
                Height = Math.Min(Height + missing, area.Height);
                if (Bottom > area.Bottom) Top = Math.Max(area.Top, area.Bottom - Height);
            }
        }

        protected override void OnLoad(EventArgs e) { base.OnLoad(e); Fit(); }

        Profile Selected() { return profiles.CurrentRow == null ? null : cfg.Find((string)profiles.CurrentRow.Cells[0].Value); }

        async void CaptureProfile(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cfg.MonitorId)) return;
            Button b = (Button)sender; b.Enabled = false;
            string id = cfg.MonitorId; int code = cfg.ModeCode, value = 0; bool ok = false;
            try { ok = await Task.Run(() => api.Read(id, code, out value)); } catch (Exception) { }
            b.Enabled = true;
            if (!ok) { Warn(T.ReadFailed); return; }
            Profile same = cfg.Profiles.FirstOrDefault(p => p.Value == value);
            if (same != null) { Warn(T.AlreadySaved(same.Name)); return; }
            string name = AskName(cfg.Profiles.Count == 0 ? "Windows" : "", null);
            if (name == null) return;
            cfg.Profiles.Add(new Profile { Name = name, Value = value });
            if (cfg.DesktopProfile == null) cfg.DesktopProfile = name;
            Changed(); Reload(name);
            if (cfg.Profiles.Count == 1) Warn(T.NextCapture(name));
        }

        string AskName(string suggestion, string current)
        {
            while (true)
            {
                string n = Dialog.AskText(this, "HueHop", T.NamePrompt, suggestion);
                if (n == null || n == current) return null;
                Profile other = cfg.Find(n);
                if (other == null || other.Name == current) return n;
                Warn(T.NameTaken); suggestion = n;
            }
        }

        async void TestProfile(object sender, EventArgs e)
        {
            Profile p = Selected(); if (p == null) return;
            Button b = (Button)sender; b.Enabled = false;
            string id = cfg.MonitorId; int code = cfg.ModeCode, value = p.Value; bool ok = false;
            int old = 0; bool giveBack = false, keepDesktop = cfg.KeepDesktop;
            await Task.Run(() => engine.Hold = true);
            try
            {
                if (keepDesktop) giveBack = await Task.Run(() => api.Read(id, code, out old));
                ok = await Task.Run(() => api.Write(id, code, value));
                if (ok) await Task.Delay(4000);
                if (ok && giveBack) await Task.Run(() => api.Write(id, code, old));
            }
            catch (Exception) { }
            await Task.Run(() => engine.Hold = false);
            if (!ok) Warn(T.WriteFailed);
            b.Enabled = true;
        }

        void RenameProfile(object sender, EventArgs e)
        {
            Profile p = Selected(); if (p == null) return;
            string n = AskName(p.Name, p.Name); if (n == null) return;
            cfg.RenameProfile(p.Name, n); Changed(); Reload(n);
        }

        void RemoveProfile(object sender, EventArgs e)
        {
            Profile p = Selected();
            if (p == null || !Confirm(T.ConfirmRemove(p.Name))) return;
            cfg.RemoveProfile(p.Name); Changed(); Reload(null);
        }

        void CodeChanged(object sender, EventArgs e)
        {
            if (loading || codes.SelectedItem == null) return;
            int code = Convert.ToInt32((string)codes.SelectedItem, 16);
            if (code == cfg.ModeCode) return;
            if (cfg.Profiles.Count > 0 && !Confirm(T.CodeChanged)) { codes.SelectedItem = cfg.ModeCode.ToString("X2"); return; }
            cfg.ModeCode = code; cfg.Profiles.Clear(); cfg.Games.Clear(); cfg.DesktopProfile = null; cfg.KeepDesktop = false;
            Changed(); Reload(null);
        }

        public void AddGame(string exe)
        {
            if (exe == null) return;
            if (cfg.FindGame(exe) == null)
            {
                Profile p = cfg.Profiles.FirstOrDefault(x => x.Name != cfg.DesktopProfile) ?? cfg.Profiles[0];
                cfg.Games.Add(new GameRule { Exe = exe, Profile = p.Name });
                Changed(); Reload(null);
            }
            foreach (DataGridViewRow r in games.Rows)
                if (string.Equals((string)r.Cells[0].Value, exe, StringComparison.OrdinalIgnoreCase)) games.CurrentCell = r.Cells[0];
        }

        void AddRunning(object sender, EventArgs e)
        {
            if (cfg.Profiles.Count == 0) { Warn(T.CaptureFirst); return; }
            AddGame(Dialog.PickApp(this, Apps.Running()));
        }

        void AddFile(object sender, EventArgs e)
        {
            if (cfg.Profiles.Count == 0) { Warn(T.CaptureFirst); return; }
            using (OpenFileDialog d = new OpenFileDialog { Filter = "*.exe|*.exe" })
                if (d.ShowDialog(this) == DialogResult.OK) AddGame(Path.GetFileName(d.FileName));
        }

        void RemoveGame(object sender, EventArgs e)
        {
            if (games.CurrentRow == null) return;
            string exe = (string)games.CurrentRow.Cells[0].Value;
            cfg.Games.RemoveAll(g => g.Exe == exe); Changed(); Reload(null);
        }

        sealed class Lang
        {
            public readonly string Code, Name;
            public Lang(string code, string name) { Code = code; Name = name; }
            public override string ToString() { return Name; }
        }

        void ShowMoreMenu(Control anchor)
        {
            if (moreMenu != null) moreMenu.Dispose();
            ContextMenuStrip m = moreMenu = Menus.Create(Font);
            m.Items.Add(T.Guide, null, delegate { ShowGuide(); });
            m.Items.Add(new ToolStripSeparator());
            m.Items.Add(T.Export, null, delegate { ExportProfiles(); }).Enabled = cfg.Profiles.Count > 0;
            m.Items.Add(T.Import, null, delegate { ImportProfiles(); });
            Lang[] langs = { new Lang("", T.LanguageAuto), new Lang("it", "Italiano"), new Lang("en", "English") };
            Lang current = langs.FirstOrDefault(l => l.Code == (cfg.Language ?? "")) ?? langs[0];
            ToolStripMenuItem lang = new ToolStripMenuItem(T.Language);
            lang.DropDown = Menus.Choices(langs, current, Font, 0, v => SetLanguage(((Lang)v).Code));
            m.Items.Add(lang);
            m.Items.Add(T.About, null, delegate { Warn(T.AboutText(Application.ProductVersion)); });
            m.Show(anchor, new Point(0, anchor.Height + 2));
        }

        public void ShowGuide()
        {
            Size s = TextRenderer.MeasureText(T.GuideText, Font, new Size(520, 0), TextFormatFlags.WordBreak);
            Dialog.Message(this, T.GuideText, false, 560, s.Height);
        }

        bool guideShown;
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (!guideShown && cfg.Profiles.Count == 0) { guideShown = true; BeginInvoke(new Action(ShowGuide)); }
        }

        void SetLanguage(string code)
        {
            if (code == (cfg.Language ?? "")) return;
            cfg.Language = code.Length == 0 ? null : code; Changed();
            if (LanguageChanged != null) LanguageChanged();
        }

        void ExportProfiles()
        {
            using (SaveFileDialog d = new SaveFileDialog { Filter = T.FileFilter, FileName = T.ExportFileName, InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) })
            {
                if (d.ShowDialog(this) != DialogResult.OK) return;
                try { cfg.Export(d.FileName); Warn(T.Exported); } catch (Exception ex) { Warn(ex.Message); }
            }
        }

        void ImportProfiles()
        {
            string backups = Path.GetDirectoryName(Config.BackupPath);
            using (OpenFileDialog d = new OpenFileDialog { Filter = T.FileFilter, InitialDirectory = Directory.Exists(backups) ? backups : Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) })
            {
                if (d.ShowDialog(this) != DialogResult.OK) return;
                Config c = Config.ReadExport(d.FileName);
                if (c == null) { Warn(T.ImportFailed); return; }
                if (!Confirm(T.ConfirmImport(c.Profiles.Count, c.Games.Count))) return;
                cfg.ImportFrom(c, monitors.Items.Cast<MonitorInfo>().Select(x => x.Id));
                Changed(); LoadMonitors(); Reload(null);
            }
        }

        [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr window, int id, uint modifiers, uint key);
        [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr window, int id);
        const int HotkeyId = 1, WM_HOTKEY = 0x0312;
        const uint MOD_ALT = 1, MOD_CONTROL = 2, MOD_NOREPEAT = 0x4000;

        /// <summary>Raised when Ctrl+Alt+H paused (true) or resumed (false) the app.</summary>
        public event Action<bool> PausedByHotkey;

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            RegisterHotKey(Handle, HotkeyId, MOD_CONTROL | MOD_ALT | MOD_NOREPEAT, (uint)Keys.H);   // if another app owns it, HueHop simply goes without
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            UnregisterHotKey(Handle, HotkeyId);
            base.OnHandleDestroyed(e);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_HOTKEY && m.WParam.ToInt32() == HotkeyId)
            {
                bool to = !engine.Paused; TogglePause();
                if (PausedByHotkey != null) PausedByHotkey(to);
                return;
            }
            base.WndProc(ref m);
        }

        public async void TogglePause()
        {
            bool to = !engine.Paused;
            pause.Enabled = false;
            await Task.Run(() => engine.SetPaused(to));
            pause.Enabled = true;
            pause.Text = to ? T.Resume : T.Pause;
            UpdateStatus();
        }

        void UpdateStatus()
        {
            string s;
            switch (engine.State)
            {
                case EngineState.Paused: s = T.Paused; break;
                case EngineState.MonitorError: s = T.MonitorError; break;
                case EngineState.Active: s = engine.CurrentExe + "  >  " + (engine.CurrentProfile ?? T.Unchanged); break;
                default: s = T.NotConfigured; break;
            }
            if (s == status.Text) return;
            status.Text = s; status.ForeColor = engine.State == EngineState.MonitorError ? Ui.Accent : Ui.Muted;
            if (StatusChanged != null) StatusChanged();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!ReallyClose && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true; Hide();
                if (HiddenToTray != null) HiddenToTray();
            }
            base.OnFormClosing(e);
        }
    }
}
