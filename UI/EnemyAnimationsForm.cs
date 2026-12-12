using RaycastingGameMaker.Core;

namespace RaycastingGameMaker.UI;

/// <summary>
/// "Enemy Animations": five columns (Enemy1..5), each with Walk (4 frames), Attack (2) and Die (5) cells.
/// Enemy pictures are sprites: stored turned by 90 degrees, white = transparent.
/// </summary>
public sealed partial class EnemyAnimationsForm : ThemedForm
{
    private const int Cell = TileCatalog.TileSize;
    private readonly Workspace _ws;
    private Dictionary<string, Button> _cells;
    private readonly ToolTip _tip = new();

    /// <summary>Used by the Visual Studio form designer only; the real window always needs a Workspace.</summary>
    public EnemyAnimationsForm() => InitializeComponent();

    public EnemyAnimationsForm(Workspace ws) : this()
    {
        _ws = ws;
        _cells = new()
        {
            ["walk_ene1_1"] = cell_walk_ene1_1, ["walk_ene1_2"] = cell_walk_ene1_2, ["walk_ene1_3"] = cell_walk_ene1_3, ["walk_ene1_4"] = cell_walk_ene1_4,
            ["shoot_ene1_1"] = cell_shoot_ene1_1, ["shoot_ene1_2"] = cell_shoot_ene1_2,
            ["die_ene1_1"] = cell_die_ene1_1, ["die_ene1_2"] = cell_die_ene1_2, ["die_ene1_3"] = cell_die_ene1_3, ["die_ene1_4"] = cell_die_ene1_4, ["die_ene1_5"] = cell_die_ene1_5,
            ["walk_ene2_1"] = cell_walk_ene2_1, ["walk_ene2_2"] = cell_walk_ene2_2, ["walk_ene2_3"] = cell_walk_ene2_3, ["walk_ene2_4"] = cell_walk_ene2_4,
            ["shoot_ene2_1"] = cell_shoot_ene2_1, ["shoot_ene2_2"] = cell_shoot_ene2_2,
            ["die_ene2_1"] = cell_die_ene2_1, ["die_ene2_2"] = cell_die_ene2_2, ["die_ene2_3"] = cell_die_ene2_3, ["die_ene2_4"] = cell_die_ene2_4, ["die_ene2_5"] = cell_die_ene2_5,
            ["walk_ene3_1"] = cell_walk_ene3_1, ["walk_ene3_2"] = cell_walk_ene3_2, ["walk_ene3_3"] = cell_walk_ene3_3, ["walk_ene3_4"] = cell_walk_ene3_4,
            ["shoot_ene3_1"] = cell_shoot_ene3_1, ["shoot_ene3_2"] = cell_shoot_ene3_2,
            ["die_ene3_1"] = cell_die_ene3_1, ["die_ene3_2"] = cell_die_ene3_2, ["die_ene3_3"] = cell_die_ene3_3, ["die_ene3_4"] = cell_die_ene3_4, ["die_ene3_5"] = cell_die_ene3_5,
            ["walk_ene4_1"] = cell_walk_ene4_1, ["walk_ene4_2"] = cell_walk_ene4_2, ["walk_ene4_3"] = cell_walk_ene4_3, ["walk_ene4_4"] = cell_walk_ene4_4,
            ["shoot_ene4_1"] = cell_shoot_ene4_1, ["shoot_ene4_2"] = cell_shoot_ene4_2,
            ["die_ene4_1"] = cell_die_ene4_1, ["die_ene4_2"] = cell_die_ene4_2, ["die_ene4_3"] = cell_die_ene4_3, ["die_ene4_4"] = cell_die_ene4_4, ["die_ene4_5"] = cell_die_ene4_5,
            ["walk_ene5_1"] = cell_walk_ene5_1, ["walk_ene5_2"] = cell_walk_ene5_2, ["walk_ene5_3"] = cell_walk_ene5_3, ["walk_ene5_4"] = cell_walk_ene5_4,
            ["shoot_ene5_1"] = cell_shoot_ene5_1, ["shoot_ene5_2"] = cell_shoot_ene5_2,
            ["die_ene5_1"] = cell_die_ene5_1, ["die_ene5_2"] = cell_die_ene5_2, ["die_ene5_3"] = cell_die_ene5_3, ["die_ene5_4"] = cell_die_ene5_4, ["die_ene5_5"] = cell_die_ene5_5,
        };
        for (int e = 1; e <= 5; e++)
        {
            for (int f = 1; f <= 4; f++) WireCell($"walk_ene{e}_{f}", $"Enemy {e} walk {f}");
            for (int f = 1; f <= 2; f++) WireCell($"shoot_ene{e}_{f}", $"Enemy {e} attack {f}");
            for (int f = 1; f <= 5; f++) WireCell($"die_ene{e}_{f}", $"Enemy {e} die {f}");
        }
    }

    private void WireCell(string name, string tip)
    {
        var pb = _cells[name];
        pb.Click += (_, _) => Import(name, tip);
        _tip.SetToolTip(pb, tip);
        Reload(name);
    }

    private void Reload(string name)
    {
        var pb = _cells[name];
        using var full = ImageTools.LoadSpriteBitmap(_ws, name);
        IconButton.SetImage(pb, full);
    }

    private void Import(string name, string title)
    {
        using var ofd = new OpenFileDialog { Title = "Import " + title, Filter = "Pictures|*.bmp;*.png;*.tga;*.jpg;*.jpeg;*.gif|All files|*.*" };
        if (ofd.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            // 64x64, background colour -> white (transparent), then back to the stored orientation
            var bmp = ImageTools.ConvertToBmp(ofd.FileName, 64, 64, true);
            _ws.Write(name, ImageTools.RotateBmp(bmp, ImageTools.StoredOrientation));
            Reload(name);
        }
        catch (Exception ex) { MessageBox.Show(this, ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { if (_cells != null) foreach (var c in _cells.Values) c.Image?.Dispose(); _tip.Dispose(); }
        base.Dispose(disposing);
    }
}
