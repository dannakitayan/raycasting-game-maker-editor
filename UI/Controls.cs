namespace RaycastingGameMaker.UI;

/// <summary>Etched frame with a caption that never wraps (GroupBox wraps long captions in narrow frames).</summary>
public sealed class FrameBox : Control
{
    public FrameBox()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
        TabStop = false;
        Font = new Font("Segoe UI", 7.5f);
    }

    protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Parent?.BackColor ?? SystemColors.Control);
        var cap = TextRenderer.MeasureText(g, Text, Font, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
        int top = cap.Height / 2;
        using var dark = new Pen(Theme.Border);
        using var light = new Pen(Theme.BorderLight);
        g.DrawRectangle(dark, 0, top, Width - 2, Height - top - 2);
        g.DrawRectangle(light, 1, top + 1, Width - 2, Height - top - 2);
        using var bg = new SolidBrush(Parent?.BackColor ?? SystemColors.Control);
        g.FillRectangle(bg, 5, 0, cap.Width + 4, cap.Height);
        TextRenderer.DrawText(g, Text, Font, new Point(7, 0), ForeColor, TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
    }
}

/// <summary>A palette cell: shows a tile at full size, toggles on click, orange frame when active.</summary>
public sealed class TileToggle : Control
{
    private bool _checked, _down;
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public Image Image { get; set; }
    public event EventHandler CheckedChanged;

    public TileToggle()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.Selectable, false);
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
        Size = new Size(TileCatalog.TileSize, TileCatalog.TileSize);
        TabStop = false;
    }

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public bool Checked
    {
        get => _checked;
        set { if (_checked == value) return; _checked = value; Invalidate(); CheckedChanged?.Invoke(this, EventArgs.Empty); }
    }

    protected override void OnClick(EventArgs e) { Checked = !Checked; base.OnClick(e); }
    // a push button: it sinks only while the mouse button is held and springs back on release
    protected override void OnMouseDown(MouseEventArgs e) { _down = true; Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { _down = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnMouseLeave(EventArgs e) { _down = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(BackColor);
        // bulging square button; the active tool is only marked by the thin orange rim
        int off = _down ? 1 : 0;
        if (Image != null)
            g.DrawImage(Image, new Rectangle(2 + off, 2 + off, Width - 4, Height - 4));
        IconButton.DrawBevel(g, new Rectangle(0, 0, Width, Height), _down);
        if (_checked)
        {
            using var pen = new Pen(Color.FromArgb(255, 140, 0), 1);
            g.DrawRectangle(pen, 2, 2, Width - 5, Height - 5);
        }
    }
}
