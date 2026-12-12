using System.Drawing.Drawing2D;

namespace RaycastingGameMaker.UI;

/// <summary>
/// Every game resource shown in a dialog is a real push button with the picture drawn on top of it.
/// Transparent parts of a picture are painted white (white is the engine's transparent colour anyway).
/// </summary>
/// <summary>A square push button with a classic raised bevel that sinks while pressed; the picture sits on top.</summary>
public sealed class RaisedButton : Button
{
    private bool _down;

    public RaisedButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
    }

    protected override void OnMouseDown(MouseEventArgs e) { _down = true; Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { _down = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnMouseLeave(EventArgs e) { _down = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(SystemColors.Control);
        if (Image != null)
        {
            int off = _down ? 1 : 0;
            g.DrawImageUnscaled(Image, 2 + off, 2 + off);
        }
        IconButton.DrawBevel(g, new Rectangle(0, 0, Width, Height), _down);
    }
}

public static class IconButton
{
    public static Button Create(int size, bool square = true) => Create(size, size);

    public static Button Create(int width, int height) => new RaisedButton
    {
        Width = width, Height = height, Padding = new Padding(0), Margin = new Padding(0), Cursor = Cursors.Hand, TabStop = false,
    };

    /// <summary>Classic square 2-pixel bevel: raised (bulging) or, when pressed, sunken.</summary>
    public static void DrawBevel(Graphics g, Rectangle r, bool pressed)
    {
        Color outerTl = pressed ? SystemColors.ControlDarkDark : SystemColors.ControlLightLight;
        Color outerBr = pressed ? SystemColors.ControlLightLight : SystemColors.ControlDarkDark;
        Color innerTl = pressed ? SystemColors.ControlDark : SystemColors.ControlLight;
        Color innerBr = pressed ? SystemColors.ControlLight : SystemColors.ControlDark;
        int x0 = r.Left, y0 = r.Top, x1 = r.Right - 1, y1 = r.Bottom - 1;
        using (var p = new Pen(outerTl)) { g.DrawLine(p, x0, y0, x1 - 1, y0); g.DrawLine(p, x0, y0, x0, y1 - 1); }
        using (var p = new Pen(outerBr)) { g.DrawLine(p, x1, y0, x1, y1); g.DrawLine(p, x0, y1, x1, y1); }
        using (var p = new Pen(innerTl)) { g.DrawLine(p, x0 + 1, y0 + 1, x1 - 2, y0 + 1); g.DrawLine(p, x0 + 1, y0 + 1, x0 + 1, y1 - 2); }
        using (var p = new Pen(innerBr)) { g.DrawLine(p, x1 - 1, y0 + 1, x1 - 1, y1 - 1); g.DrawLine(p, x0 + 1, y1 - 1, x1 - 1, y1 - 1); }
    }

    /// <summary>Shows <paramref name="src"/> on the button over a white background (null = empty white button).</summary>
    public static void SetImage(Button b, Image src)
    {
        var old = b.Image;
        b.Image = Compose(src, Math.Max(1, b.Width - 4), Math.Max(1, b.Height - 4));
        old?.Dispose();
    }

    public static Bitmap Compose(Image src, int w, int h)
    {
        var bmp = new Bitmap(w, h);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.White);
        if (src != null)
        {
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.DrawImage(src, new Rectangle(0, 0, w, h));
        }
        return bmp;
    }
}

