// HueHop - Copyright (C) 2026 Matteo Grimoldi
// SPDX-License-Identifier: GPL-3.0-or-later
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace HueHop
{
    /// <summary>Small owner-drawn controls, because the stock WinForms ones can't be fully themed.</summary>
    static class Draw
    {
        public static GraphicsPath Round(RectangleF r, float radius)
        {
            float d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
            GraphicsPath p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90); p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90); p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        public static void Box(Graphics g, Rectangle r, Color fill, Color border, float radius)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath p = Round(new RectangleF(r.X + .5f, r.Y + .5f, r.Width - 1, r.Height - 1), radius))
            using (Brush b = new SolidBrush(fill)) using (Pen pen = new Pen(border)) { g.FillPath(b, p); g.DrawPath(pen, p); }
        }

        public static void Field(Graphics g, Rectangle r, string text, Font font, bool hot, bool enabled)
        {
            float u = font.Height / 16f;
            Box(g, r, hot ? Ui.Hover : Ui.Panel, hot ? Ui.Accent : Ui.Line, 6 * u);
            int arrow = (int)(26 * u), pad = (int)(9 * u);
            TextRenderer.DrawText(g, text ?? "", font, new Rectangle(r.X + pad, r.Y, r.Width - pad - arrow, r.Height), enabled ? Ui.Fore : Ui.Muted,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
            float x = r.Right - arrow / 2f - u, y = r.Y + r.Height / 2f;
            using (Pen p = new Pen(hot ? Ui.Accent : Ui.Muted, 1.6f * u) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                g.DrawLines(p, new[] { new PointF(x - 4 * u, y - 2 * u), new PointF(x, y + 2 * u), new PointF(x + 4 * u, y - 2 * u) });
        }
    }

    class DarkMenuRenderer : ToolStripProfessionalRenderer
    {
        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e) { e.Graphics.Clear(Ui.Panel); }
        protected override void OnRenderImageMargin(ToolStripRenderEventArgs e) { }
        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            using (Pen p = new Pen(Ui.Line)) e.Graphics.DrawRectangle(p, 0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);
        }
        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            if (e.Item.Selected && e.Item.Enabled) Draw.Box(e.Graphics, new Rectangle(3, 1, e.Item.Width - 6, e.Item.Height - 2), Ui.Select, Ui.Select, 5);
        }
        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            int y = e.Item.Height / 2;
            using (Pen p = new Pen(Ui.Line)) e.Graphics.DrawLine(p, 8, y, e.Item.Width - 8, y);
        }
        protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e) { e.ArrowColor = Ui.Muted; base.OnRenderArrow(e); }
        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            int pad = e.Item.Font.Height * 2 / 3;
            TextRenderer.DrawText(e.Graphics, e.Text, e.TextFont, new Rectangle(pad, 0, e.Item.Width - pad, e.Item.Height), !e.Item.Enabled ? Ui.Muted : e.Item.Tag as string == "on" ? Ui.Accent : Ui.Fore,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
        }
    }

    static class Menus
    {
        public static ContextMenuStrip Create(Font font)
        {
            return new ContextMenuStrip { Renderer = new DarkMenuRenderer(), ShowImageMargin = false, BackColor = Ui.Panel, ForeColor = Ui.Fore, Font = font, Padding = new Padding(1, 4, 1, 4) };
        }

        public static ContextMenuStrip Choices(IEnumerable<object> items, object selected, Font font, int width, Action<object> picked)
        {
            ContextMenuStrip m = Create(font);
            foreach (object item in items)
            {
                object value = item;
                ToolStripMenuItem i = new ToolStripMenuItem(value.ToString().Replace("&", "&&"), null, delegate { picked(value); });
                i.AutoSize = false; i.Tag = Equals(value, selected) ? "on" : null;
                i.Size = new Size(Math.Max(width - 4, TextRenderer.MeasureText(value.ToString(), font).Width + font.Height * 2), font.Height + 14);
                m.Items.Add(i);
            }
            return m;
        }
    }

    class FlatButton : Button
    {
        readonly bool primary;
        bool hot, down;
        public FlatButton(bool primary)
        {
            this.primary = primary;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            AutoSize = true; AutoSizeMode = AutoSizeMode.GrowAndShrink; Cursor = Cursors.Hand;
        }
        public override Size GetPreferredSize(Size s) { return new Size(TextRenderer.MeasureText(Text, Font).Width + Font.Height * 3 / 2, Font.Height + 14); }
        protected override void OnMouseEnter(EventArgs e) { hot = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hot = down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { down = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { down = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent == null ? Ui.Back : Parent.BackColor);
            Color fill = primary ? (down ? Ui.AccentDown : hot ? Ui.AccentHot : Ui.Accent) : (down ? Ui.Line : hot ? Ui.Hover : Ui.Panel);
            Color text = primary ? Ui.OnAccent : Ui.Fore;
            if (!Enabled) { fill = Ui.Panel; text = Ui.Muted; }
            Color border = Focused && ShowFocusCues ? Ui.Fore : primary && Enabled ? fill : Ui.Line;
            Draw.Box(e.Graphics, ClientRectangle, fill, border, 6 * Font.Height / 16f);
            TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, text, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }
    }

    /// <summary>Drop-down list with the same look as the rest of the window.</summary>
    class DropDown : Control
    {
        public readonly List<object> Items = new List<object>();
        object selected; bool hot; DateTime closedAt;
        ContextMenuStrip menu;
        public event EventHandler SelectedIndexChanged;

        public DropDown(int width)
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.Selectable | ControlStyles.ResizeRedraw, true);
            Width = width; TabStop = true; Cursor = Cursors.Hand; Anchor = AnchorStyles.Left; Margin = new Padding(0, 0, 8, 0);
            AccessibleRole = AccessibleRole.ComboBox;
        }

        public object SelectedItem
        {
            get { return selected; }
            set
            {
                if (Equals(selected, value)) return;
                selected = value; AccessibleName = value == null ? "" : value.ToString(); Invalidate();
                if (SelectedIndexChanged != null) SelectedIndexChanged(this, EventArgs.Empty);
            }
        }

        protected override void SetBoundsCore(int x, int y, int w, int h, BoundsSpecified s) { base.SetBoundsCore(x, y, w, Font.Height + 14, s | BoundsSpecified.Height); }
        protected override void OnFontChanged(EventArgs e) { base.OnFontChanged(e); Height = Font.Height + 14; }
        protected override void OnMouseEnter(EventArgs e) { hot = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hot = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }
        protected override void OnMouseDown(MouseEventArgs e) { Focus(); if (e.Button == MouseButtons.Left) Open(); base.OnMouseDown(e); }
        protected override bool IsInputKey(Keys k) { return k == Keys.Up || k == Keys.Down || base.IsInputKey(k); }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            int i = Items.IndexOf(selected);
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter || e.KeyCode == Keys.F4 || (e.Alt && e.KeyCode == Keys.Down)) { Open(); e.Handled = true; }
            else if (e.KeyCode == Keys.Down && i + 1 < Items.Count) { SelectedItem = Items[i + 1]; e.Handled = true; }
            else if (e.KeyCode == Keys.Up && i > 0) { SelectedItem = Items[i - 1]; e.Handled = true; }
            base.OnKeyDown(e);
        }

        public void Open()
        {
            // The click that closes the list also lands here: don't open it again.
            if (Items.Count == 0 || (DateTime.UtcNow - closedAt).TotalMilliseconds < 200) return;
            if (menu != null) menu.Dispose();
            menu = Menus.Choices(Items, selected, Font, Width, v => SelectedItem = v);
            menu.Closed += delegate { closedAt = DateTime.UtcNow; Invalidate(); };
            menu.Show(this, new Point(0, Height + 2));
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent == null ? Ui.Back : Parent.BackColor);
            Draw.Field(e.Graphics, ClientRectangle, selected == null ? "" : selected.ToString(), Font, hot || (Focused && ShowFocusCues) || (menu != null && menu.Visible), Enabled);
        }
        protected override void Dispose(bool d) { if (d && menu != null) menu.Dispose(); base.Dispose(d); }
    }

    /// <summary>Check box drawn as an on/off switch.</summary>
    class Switch : CheckBox
    {
        public Switch() { SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true); AutoSize = true; Cursor = Cursors.Hand; }
        int H { get { return Font.Height + 2; } }
        public override Size GetPreferredSize(Size s) { return new Size(H * 2 + 8 + TextRenderer.MeasureText(Text, Font).Width, Font.Height + 14); }
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics; g.Clear(Parent == null ? Ui.Back : Parent.BackColor);
            Rectangle r = new Rectangle(0, (Height - H) / 2, H * 9 / 5, H);
            Draw.Box(g, r, Checked ? Ui.Accent : Ui.Panel, Focused && ShowFocusCues ? Ui.Fore : Checked ? Ui.Accent : Ui.Line, H / 2f);
            int k = H - 8;
            using (Brush b = new SolidBrush(Checked ? Ui.OnAccent : Ui.Muted)) g.FillEllipse(b, Checked ? r.Right - k - 4 : r.X + 4, r.Y + 4, k, k);
            TextRenderer.DrawText(g, Text, Font, new Rectangle(r.Right + 8, 0, Width - r.Right - 8, Height), Ui.Fore, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.SingleLine);
        }
    }
}
