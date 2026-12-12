using RaycastingGameMaker.Core;

namespace RaycastingGameMaker.UI;

/// <summary>Draws the 64x64 level and reports painting gestures (left = place, right = erase).</summary>
public sealed class MapView : Control
{
    private const int T = TileCatalog.TileSize;
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public Core.Level Level { get; set; } = new();
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public TileCatalog Tiles { get; set; }

    /// <summary>Raised for every cell touched while a mouse button is held. Args: x, y, button.</summary>
    public event Action<int, int, MouseButtons> CellPainted;
    public event Action<int, int> CellHover;

    private int _lastX = -1, _lastY = -1;

    public MapView()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        Size = new Size(Core.Level.Size * T + 1, Core.Level.Size * T + 1);
        BackColor = EmptyColor;
    }

    /// <summary>Colour of an empty cell when the current level has no floor texture saved yet (the original
    /// editor used a blue-violet here; this is deliberately not that -- see <see cref="EmptyColor"/>).</summary>
    public static readonly Color EmptyColor = Color.FromArgb(15, 15, 15);

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        var clip = e.ClipRectangle;
        int x0 = Math.Max(0, clip.Left / T), x1 = Math.Min(Core.Level.Size - 1, clip.Right / T);
        int y0 = Math.Max(0, clip.Top / T), y1 = Math.Min(Core.Level.Size - 1, clip.Bottom / T);

        var floor = Tiles?.GetFloorTile(Tiles.Level);
        if (floor == null)
        {
            g.Clear(BackColor);
        }
        else
        {
            // tile the floor texture (64x64 source art) across every cell, not scaled to the cell's own size:
            // it is the in-game floor's own repeat rate, independent of how big a palette cell happens to be.
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                    g.DrawImage(floor, new Rectangle(x * T, y * T, T, T), 0, 0, floor.Width, floor.Height, GraphicsUnit.Pixel);
        }

        if (Tiles == null) return;
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                int v = Level.Value(x, y);
                if (v != 0) g.DrawImageUnscaled(Tiles.Get(v), x * T, y * T);
            }
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        Focus();
        _lastX = _lastY = -1;
        PaintCell(e);
        base.OnMouseDown(e);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        int x = e.X / T, y = e.Y / T;
        if (x >= 0 && y >= 0 && x < Core.Level.Size && y < Core.Level.Size) CellHover?.Invoke(x, y);
        if (e.Button != MouseButtons.None) PaintCell(e);
        base.OnMouseMove(e);
    }

    private void PaintCell(MouseEventArgs e)
    {
        int x = e.X / T, y = e.Y / T;
        if (e.X < 0 || e.Y < 0 || x >= Core.Level.Size || y >= Core.Level.Size) return;
        if (x == _lastX && y == _lastY) return;
        _lastX = x; _lastY = y;
        CellPainted?.Invoke(x, y, e.Button);
    }

    public void InvalidateCell(int x, int y) => Invalidate(new Rectangle(x * T, y * T, T + 1, T + 1));
}
