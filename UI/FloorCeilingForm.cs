using RaycastingGameMaker.Core;

namespace RaycastingGameMaker.UI;

/// <summary>
/// "Import Floor and Ceiling Textures": two frames ("Floor", "Ceiling"), each 2 columns x 10 rows of 25 px
/// cells for levels 1-10 and 11-20. Floors and ceilings are stored upright (unlike walls and doors).
/// </summary>
public sealed partial class FloorCeilingForm : ThemedForm
{
    private const int Cell = TileCatalog.TileSize;

    private readonly Workspace _ws;
    private Dictionary<string, Button> _cells;

    /// <summary>Used by the Visual Studio form designer only; the real window always needs a Workspace.</summary>
    public FloorCeilingForm() => InitializeComponent();

    public FloorCeilingForm(Workspace ws) : this()
    {
        _ws = ws;
        _cells = new()
        {
            ["floortex1"] = cell_floortex1, ["floortex2"] = cell_floortex2, ["floortex3"] = cell_floortex3, ["floortex4"] = cell_floortex4, ["floortex5"] = cell_floortex5,
            ["floortex6"] = cell_floortex6, ["floortex7"] = cell_floortex7, ["floortex8"] = cell_floortex8, ["floortex9"] = cell_floortex9, ["floortex10"] = cell_floortex10,
            ["floortex11"] = cell_floortex11, ["floortex12"] = cell_floortex12, ["floortex13"] = cell_floortex13, ["floortex14"] = cell_floortex14, ["floortex15"] = cell_floortex15,
            ["floortex16"] = cell_floortex16, ["floortex17"] = cell_floortex17, ["floortex18"] = cell_floortex18, ["floortex19"] = cell_floortex19, ["floortex20"] = cell_floortex20,
            ["ceiltex1"] = cell_ceiltex1, ["ceiltex2"] = cell_ceiltex2, ["ceiltex3"] = cell_ceiltex3, ["ceiltex4"] = cell_ceiltex4, ["ceiltex5"] = cell_ceiltex5,
            ["ceiltex6"] = cell_ceiltex6, ["ceiltex7"] = cell_ceiltex7, ["ceiltex8"] = cell_ceiltex8, ["ceiltex9"] = cell_ceiltex9, ["ceiltex10"] = cell_ceiltex10,
            ["ceiltex11"] = cell_ceiltex11, ["ceiltex12"] = cell_ceiltex12, ["ceiltex13"] = cell_ceiltex13, ["ceiltex14"] = cell_ceiltex14, ["ceiltex15"] = cell_ceiltex15,
            ["ceiltex16"] = cell_ceiltex16, ["ceiltex17"] = cell_ceiltex17, ["ceiltex18"] = cell_ceiltex18, ["ceiltex19"] = cell_ceiltex19, ["ceiltex20"] = cell_ceiltex20,
        };
        Wire("Floor", "floortex");
        Wire("Ceiling", "ceiltex");
    }

    private void Wire(string title, string prefix)
    {
        for (int n = 1; n <= 20; n++)
        {
            string name = prefix + n;
            var pb = _cells[name];
            pb.Click += (_, _) => Import(title, name);
            new ToolTip().SetToolTip(pb, $"{title} of level {n}");
            Reload(name);
        }
    }

    private void Reload(string name)
    {
        var pb = _cells[name];
        using var full = ImageTools.LoadWorkBitmap(_ws, name);
        IconButton.SetImage(pb, full);
    }

    private void Import(string title, string name)
    {
        using var ofd = new OpenFileDialog { Title = $"Import {title} Texture ({name})", Filter = "Pictures|*.bmp;*.png;*.tga;*.jpg;*.jpeg;*.gif|All files|*.*" };
        if (ofd.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            _ws.Write(name, ImageTools.ConvertToBmp(ofd.FileName, 64, 64, false));
            Reload(name);
        }
        catch (Exception ex) { MessageBox.Show(this, ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && _cells != null) { foreach (var c in _cells.Values) c.Image?.Dispose(); }
        base.Dispose(disposing);
    }
}
