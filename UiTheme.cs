using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace AiQuotaTaskbar
{
    internal sealed class ThemePalette
    {
        public bool Dark;
        public Color Surface;
        public Color SurfaceAlt;
        public Color Border;
        public Color BorderFocus;
        public Color Text;
        public Color TextMuted;
        public Color Hover;
        public Color Accent;
        public Color AccentHover;
        public Color AccentText;
        public Color Success;
        public Color Warning;
        public Color Danger;
        public Color MenuBg;
        public Color Separator;
        public Color CloseHover;

        public static ThemePalette Create(bool dark)
        {
            if (dark)
            {
                return new ThemePalette
                {
                    Dark = true,
                    Surface = Color.FromArgb(30, 30, 34),
                    SurfaceAlt = Color.FromArgb(40, 40, 45),
                    Border = Color.FromArgb(62, 62, 68),
                    BorderFocus = Color.FromArgb(59, 130, 246),
                    Text = Color.FromArgb(242, 243, 245),
                    TextMuted = Color.FromArgb(156, 160, 170),
                    Hover = Color.FromArgb(52, 52, 58),
                    Accent = Color.FromArgb(59, 130, 246),
                    AccentHover = Color.FromArgb(79, 147, 250),
                    AccentText = Color.White,
                    Success = Color.FromArgb(52, 211, 153),
                    Warning = Color.FromArgb(245, 158, 11),
                    Danger = Color.FromArgb(239, 68, 68),
                    MenuBg = Color.FromArgb(34, 34, 38),
                    Separator = Color.FromArgb(56, 56, 62),
                    CloseHover = Color.FromArgb(220, 53, 69)
                };
            }
            return new ThemePalette
            {
                Dark = false,
                Surface = Color.FromArgb(250, 250, 252),
                SurfaceAlt = Color.FromArgb(255, 255, 255),
                Border = Color.FromArgb(218, 220, 226),
                BorderFocus = Color.FromArgb(37, 99, 235),
                Text = Color.FromArgb(28, 30, 36),
                TextMuted = Color.FromArgb(110, 114, 124),
                Hover = Color.FromArgb(236, 238, 243),
                Accent = Color.FromArgb(37, 99, 235),
                AccentHover = Color.FromArgb(29, 78, 216),
                AccentText = Color.White,
                Success = Color.FromArgb(16, 145, 100),
                Warning = Color.FromArgb(217, 119, 6),
                Danger = Color.FromArgb(220, 38, 38),
                MenuBg = Color.FromArgb(252, 252, 254),
                Separator = Color.FromArgb(228, 230, 235),
                CloseHover = Color.FromArgb(220, 53, 69)
            };
        }
    }

    internal static class UiDraw
    {
        public static GraphicsPath RoundRect(RectangleF r, float radius)
        {
            float d = radius * 2;
            var p = new GraphicsPath();
            if (d <= 0)
            {
                p.AddRectangle(r);
                return p;
            }
            if (d > r.Width) d = r.Width;
            if (d > r.Height) d = r.Height;
            p.AddArc(r.Left, r.Top, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Top, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        public static void ApplyRoundRegion(Control ctl, int radius)
        {
            if (ctl.Width <= 0 || ctl.Height <= 0) return;
            using (var p = RoundRect(new RectangleF(0, 0, ctl.Width, ctl.Height), radius))
            {
                var old = ctl.Region;
                ctl.Region = new Region(p);
                if (old != null) old.Dispose();
            }
        }
    }

    internal sealed class ModernMenuRenderer : ToolStripProfessionalRenderer
    {
        private ThemePalette _p;

        public ModernMenuRenderer(ThemePalette palette) : base(new EmptyColorTable(palette))
        {
            _p = palette;
            RoundedEdges = false;
        }

        public void SetPalette(ThemePalette p) { _p = p; }

        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            using (var b = new SolidBrush(_p.MenuBg))
                e.Graphics.FillRectangle(b, e.AffectedBounds);
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var pen = new Pen(_p.Border, 1))
                e.Graphics.DrawRectangle(pen, 0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);
        }

        protected override void OnRenderImageMargin(ToolStripRenderEventArgs e)
        {
            // Keep clean uniform background without classic vertical divider
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (!e.Item.Selected && !e.Item.Pressed) return;
            var r = new RectangleF(5, 1, e.Item.Width - 10, e.Item.Height - 2);
            bool isExit = string.Equals(e.Item.Tag as string, "danger", StringComparison.Ordinal);
            Color fill = isExit ? Color.FromArgb(_p.Dark ? 56 : 32, 239, 68, 68) : _p.Hover;
            using (var path = UiDraw.RoundRect(r, 5))
            using (var b = new SolidBrush(fill))
            {
                g.FillPath(b, path);
            }
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            bool isExit = string.Equals(e.Item.Tag as string, "danger", StringComparison.Ordinal);
            Color c = (isExit && e.Item.Selected) ? _p.Danger : (e.Item.Enabled ? _p.Text : _p.TextMuted);
            var rect = new Rectangle(30, e.TextRectangle.Top, Math.Max(0, e.Item.Width - 42), e.TextRectangle.Height);
            TextRenderer.DrawText(e.Graphics, e.Text, e.TextFont, rect, c,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
        }

        protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float cx = 17f;
            float cy = e.Item.Height / 2f;
            using (var pen = new Pen(_p.Accent, 1.8f))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;
                g.DrawLines(pen, new[]
                {
                    new PointF(cx - 4.5f, cy + 0.2f),
                    new PointF(cx - 1.2f, cy + 3.6f),
                    new PointF(cx + 4.8f, cy - 3.2f)
                });
            }
        }

        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            int y = e.Item.Height / 2;
            using (var pen = new Pen(_p.Separator, 1))
                e.Graphics.DrawLine(pen, 12, y, e.Item.Width - 12, y);
        }

        private sealed class EmptyColorTable : ProfessionalColorTable
        {
            private readonly ThemePalette _p;
            public EmptyColorTable(ThemePalette p) { _p = p; }
            public override Color MenuBorder { get { return _p.Border; } }
            public override Color ToolStripDropDownBackground { get { return _p.MenuBg; } }
            public override Color ImageMarginGradientBegin { get { return _p.MenuBg; } }
            public override Color ImageMarginGradientMiddle { get { return _p.MenuBg; } }
            public override Color ImageMarginGradientEnd { get { return _p.MenuBg; } }
        }
    }

    internal sealed class ModernButton : Control
    {
        public bool IsPrimary;
        public bool IsCloseButton;
        public int Radius = 6;
        private ThemePalette _p;
        private bool _hover;
        private bool _press;

        public ModernButton(ThemePalette p, string text)
        {
            _p = p;
            Text = text;
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Font = new Font("Microsoft YaHei UI", 9f);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _press = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) { _press = true; Invalidate(); } base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _press = false; Invalidate(); base.OnMouseUp(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            if (IsCloseButton)
            {
                using (var bg = new SolidBrush(_hover ? _p.CloseHover : _p.Surface))
                    g.FillRectangle(bg, ClientRectangle);
                Color xc = _hover ? Color.White : _p.TextMuted;
                float cx = Width / 2f, cy = Height / 2f, d = 4.5f;
                using (var pen = new Pen(xc, 1.4f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    g.DrawLine(pen, cx - d, cy - d, cx + d, cy + d);
                    g.DrawLine(pen, cx + d, cy - d, cx - d, cy + d);
                }
                return;
            }

            var r = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            Color fill = IsPrimary
                ? (_press ? _p.Accent : (_hover ? _p.AccentHover : _p.Accent))
                : (_press ? _p.Border : (_hover ? _p.Hover : _p.SurfaceAlt));
            Color textColor = IsPrimary ? _p.AccentText : _p.Text;

            using (var path = UiDraw.RoundRect(r, Radius))
            {
                using (var b = new SolidBrush(fill))
                    g.FillPath(b, path);
                if (!IsPrimary)
                {
                    using (var pen = new Pen(_hover ? _p.BorderFocus : _p.Border, 1f))
                        g.DrawPath(pen, path);
                }
            }

            TextRenderer.DrawText(g, Text, Font, ClientRectangle, textColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }
    }

    internal sealed class DarkTextField : Control
    {
        public readonly TextBox Inner = new TextBox();
        private readonly ThemePalette _p;
        private bool _focused;

        public DarkTextField(ThemePalette p)
        {
            _p = p;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Height = 32;

            Inner.BorderStyle = BorderStyle.None;
            Inner.BackColor = p.SurfaceAlt;
            Inner.ForeColor = p.Text;
            Inner.Font = new Font("Microsoft YaHei UI", 9.5f);
            Inner.GotFocus += (s, e) => { _focused = true; Invalidate(); };
            Inner.LostFocus += (s, e) => { _focused = false; Invalidate(); };
            Controls.Add(Inner);
            Cursor = Cursors.IBeam;
            Click += (s, e) => Inner.Focus();
        }

        public override string Text
        {
            get { return Inner.Text; }
            set { Inner.Text = value ?? ""; }
        }

        public int RightPadding { get; set; }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            int padL = 10;
            int padR = 10 + RightPadding;
            int th = Inner.PreferredHeight;
            Inner.SetBounds(padL, Math.Max(4, (Height - th) / 2), Math.Max(20, Width - padL - padR), th);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            using (var path = UiDraw.RoundRect(r, 6))
            using (var bg = new SolidBrush(_p.SurfaceAlt))
            using (var pen = new Pen(_focused ? _p.BorderFocus : _p.Border, _focused ? 1.4f : 1f))
            {
                g.FillPath(bg, path);
                g.DrawPath(pen, path);
            }
        }
    }

    internal sealed class DarkNumberBox : Control
    {
        public event EventHandler ValueChanged;
        private readonly ThemePalette _p;
        private int _value;
        private readonly int _min;
        private readonly int _max;
        private readonly int _step;
        private bool _hoverMinus, _hoverPlus, _focused;
        private readonly TextBox _input = new TextBox();

        public int Value
        {
            get { return _value; }
            set
            {
                int v = Math.Max(_min, Math.Min(_max, value));
                if (_value == v) return;
                _value = v;
                if (_input.Text != v.ToString()) _input.Text = v.ToString();
                if (ValueChanged != null) ValueChanged(this, EventArgs.Empty);
                Invalidate();
            }
        }

        public DarkNumberBox(ThemePalette p, int min, int max, int step, int initial)
        {
            _p = p; _min = min; _max = max; _step = step; _value = Math.Max(min, Math.Min(max, initial));
            Height = 32;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

            _input.BorderStyle = BorderStyle.None;
            _input.BackColor = p.SurfaceAlt;
            _input.ForeColor = p.Text;
            _input.Font = new Font("Microsoft YaHei UI", 9.5f);
            _input.TextAlign = HorizontalAlignment.Center;
            _input.Text = _value.ToString();
            _input.GotFocus += (s, e) => { _focused = true; Invalidate(); };
            _input.LostFocus += (s, e) =>
            {
                _focused = false;
                int n;
                if (int.TryParse(_input.Text.Trim(), out n)) Value = n;
                else _input.Text = _value.ToString();
                Invalidate();
            };
            _input.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true;
            };
            Controls.Add(_input);
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            int btnW = 28;
            int th = _input.PreferredHeight;
            _input.SetBounds(btnW + 2, Math.Max(4, (Height - th) / 2), Math.Max(20, Width - btnW * 2 - 4), th);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            bool hm = e.X < 28;
            bool hp = e.X > Width - 28;
            if (hm != _hoverMinus || hp != _hoverPlus)
            {
                _hoverMinus = hm;
                _hoverPlus = hp;
                Cursor = (hm || hp) ? Cursors.Hand : Cursors.IBeam;
                Invalidate();
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hoverMinus = _hoverPlus = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (e.X < 28) Value -= _step;
                else if (e.X > Width - 28) Value += _step;
                else _input.Focus();
            }
            base.OnMouseDown(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            using (var path = UiDraw.RoundRect(r, 6))
            using (var bg = new SolidBrush(_p.SurfaceAlt))
            using (var pen = new Pen(_focused ? _p.BorderFocus : _p.Border, _focused ? 1.4f : 1f))
            {
                g.FillPath(bg, path);
                if (_hoverMinus)
                {
                    using (var hb = new SolidBrush(_p.Hover))
                        g.FillRectangle(hb, 2, 2, 26, Height - 4);
                }
                if (_hoverPlus)
                {
                    using (var hb = new SolidBrush(_p.Hover))
                        g.FillRectangle(hb, Width - 28, 2, 26, Height - 4);
                }
                g.DrawPath(pen, path);
            }

            using (var div = new Pen(_p.Separator, 1))
            {
                g.DrawLine(div, 28, 6, 28, Height - 6);
                g.DrawLine(div, Width - 28, 6, Width - 28, Height - 6);
            }

            using (var symPen = new Pen(_p.TextMuted, 1.5f))
            {
                symPen.StartCap = LineCap.Round;
                symPen.EndCap = LineCap.Round;
                float cy = Height / 2f;
                // minus
                g.DrawLine(symPen, 10, cy, 18, cy);
                // plus
                float px = Width - 14;
                g.DrawLine(symPen, px - 4, cy, px + 4, cy);
                g.DrawLine(symPen, px, cy - 4, px, cy + 4);
            }
        }
    }

    internal sealed class DarkSelect : Control
    {
        private readonly ThemePalette _p;
        private readonly string[] _items;
        private int _index;
        private bool _hover;
        private ContextMenuStrip _drop;
        private ModernMenuRenderer _renderer;

        public int SelectedIndex
        {
            get { return _index; }
            set
            {
                if (value < 0 || value >= _items.Length) return;
                _index = value;
                Invalidate();
            }
        }

        public string SelectedItem { get { return _items[_index]; } }

        public DarkSelect(ThemePalette p, string[] items, int selectedIndex)
        {
            _p = p;
            _items = items;
            _index = Math.Max(0, Math.Min(items.Length - 1, selectedIndex));
            Height = 32;
            Cursor = Cursors.Hand;
            Font = new Font("Microsoft YaHei UI", 9.2f);
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

            _renderer = new ModernMenuRenderer(p);
            _drop = new ContextMenuStrip { Renderer = _renderer, ShowImageMargin = true, Padding = new Padding(0, 4, 0, 4), Font = Font };
            for (int i = 0; i < items.Length; i++)
            {
                int idx = i;
                var mi = new ToolStripMenuItem(items[i]) { Padding = new Padding(0, 4, 0, 4) };
                mi.Click += (s, e) => { SelectedIndex = idx; };
                _drop.Items.Add(mi);
            }
            _drop.Opening += (s, e) =>
            {
                for (int i = 0; i < _drop.Items.Count; i++)
                    ((ToolStripMenuItem)_drop.Items[i]).Checked = (i == _index);
                _drop.AutoSize = false;
                _drop.Width = Width;
                _drop.Height = _drop.Items.Count * 29 + 10;
            };
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _drop.Show(this, new Point(0, Height + 3));
            }
            base.OnMouseDown(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            using (var path = UiDraw.RoundRect(r, 6))
            using (var bg = new SolidBrush(_hover ? _p.Hover : _p.SurfaceAlt))
            using (var pen = new Pen(_hover ? _p.BorderFocus : _p.Border, 1f))
            {
                g.FillPath(bg, path);
                g.DrawPath(pen, path);
            }

            var tr = new Rectangle(10, 0, Width - 32, Height);
            TextRenderer.DrawText(g, _items[_index], Font, tr, _p.Text,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.SingleLine);

            // Chevron
            float cx = Width - 15f, cy = Height / 2f;
            using (var pen = new Pen(_p.TextMuted, 1.5f))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;
                g.DrawLines(pen, new[] { new PointF(cx - 4, cy - 2), new PointF(cx, cy + 2), new PointF(cx + 4, cy - 2) });
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { _drop.Dispose(); }
            base.Dispose(disposing);
        }
    }

    internal sealed class DarkToggle : Control
    {
        public bool Checked { get { return _checked; } set { if (_checked == value) return; _checked = value; Invalidate(); } }
        private bool _checked;
        private readonly ThemePalette _p;
        private readonly string _label;

        public DarkToggle(ThemePalette p, string label, bool initial)
        {
            _p = p;
            _label = label;
            _checked = initial;
            Cursor = Cursors.Hand;
            Font = new Font("Microsoft YaHei UI", 9.2f);
            Height = 28;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left) Checked = !Checked;
            base.OnMouseDown(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var b = new SolidBrush(_p.Surface))
                g.FillRectangle(b, ClientRectangle);

            float tw = 36f, th = 20f;
            float ty = (Height - th) / 2f;
            var track = new RectangleF(0.5f, ty, tw, th);
            using (var path = UiDraw.RoundRect(track, th / 2f))
            using (var fill = new SolidBrush(_checked ? _p.Accent : _p.Border))
            {
                g.FillPath(fill, path);
            }
            float knob = 14f;
            float kx = _checked ? (tw - knob - 3f) : 3.5f;
            using (var kb = new SolidBrush(Color.White))
            {
                g.FillEllipse(kb, kx, ty + 3f, knob, knob);
            }

            if (!string.IsNullOrEmpty(_label))
            {
                var tr = new Rectangle((int)tw + 8, 0, Math.Max(0, Width - (int)tw - 8), Height);
                TextRenderer.DrawText(g, _label, Font, tr, _p.Text,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.SingleLine);
            }
        }
    }
}
