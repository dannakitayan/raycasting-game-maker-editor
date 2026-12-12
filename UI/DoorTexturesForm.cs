using RaycastingGameMaker.Core;

namespace RaycastingGameMaker.UI;

/// <summary>
/// "Import Door Textures": one door texture per level, shown as 2 columns x 10 rows (levels 1-10 and 11-20)
/// of 25 px cells inside a "Doors" frame, like the original window. Click a cell to replace that level's door.
/// </summary>
public sealed partial class DoorTexturesForm : ThemedForm
{
    private const int Cell = TileCatalog.TileSize;

    private readonly Workspace _ws;
    private Button[] _cells;
    private readonly ToolTip _tip = new();

    /// <summary>Used by the Visual Studio form designer only; the real window always needs a Workspace.</summary>
    public DoorTexturesForm() => InitializeComponent();

    public DoorTexturesForm(Workspace ws) : this()
    {
        _ws = ws;
        _cells = new[]
        {
            cell0, cell1, cell2, cell3, cell4, cell5, cell6, cell7, cell8, cell9,
            cell10, cell11, cell12, cell13, cell14, cell15, cell16, cell17, cell18, cell19,
        };
        for (int n = 1; n <= 20; n++)
        {
            int i = n - 1;
            _cells[i].Click += (_, _) => ImportDoor(n);
            _tip.SetToolTip(_cells[i], $"Door of level {n}");
            Reload(n);
        }
    }

    private void Reload(int n)
    {
        var pb = _cells[n - 1];
        var old = pb.Image;
        using var full = ImageTools.LoadWallBitmap(_ws, "doortex" + n); // doors are stored turned like walls
        if (full == null) pb.Image = null;
        else
        {
            var small = new Bitmap(Cell, Cell);
            using (var g = Graphics.FromImage(small))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(full, 0, 0, Cell, Cell);
            }
            pb.Image = small;
        }
        old?.Dispose();
    }

    private void ImportDoor(int n)
    {
        using var ofd = new OpenFileDialog { Title = $"Import Door Texture of Level {n}", Filter = "Pictures|*.bmp;*.png;*.tga;*.jpg;*.jpeg;*.gif|All files|*.*" };
        if (ofd.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            var bmp = ImageTools.ConvertToBmp(ofd.FileName, 64, 64, false);
            _ws.Write("doortex" + n, ImageTools.RotateBmp(bmp, ImageTools.StoredOrientation));
            Reload(n);
        }
        catch (Exception ex) { MessageBox.Show(this, ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { if (_cells != null) foreach (var c in _cells) c?.Image?.Dispose(); _tip.Dispose(); }
        base.Dispose(disposing);
    }
}
