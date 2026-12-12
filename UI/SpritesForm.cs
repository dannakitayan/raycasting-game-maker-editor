using RaycastingGameMaker.Core;

namespace RaycastingGameMaker.UI;

/// <summary>
/// "Import Sprites": per sprite 1..10 a collision flag, an endurance (0-10, 0 = cannot be destroyed) and a
/// "shoot through" flag, plus five cells: the sprite itself and its four destroy frames (b..e).
/// File "spritesettings", 30 bytes: [0..9] collision, [10..19] endurance, [20..29] shoot through.
/// </summary>
public sealed partial class SpritesForm : ThemedForm
{
    private const int Cell = TileCatalog.TileSize;
    private readonly Workspace _ws;
    private readonly ByteTable _t;
    private CheckBox[] _coll, _thru;
    private TextBox[] _endu;
    private Dictionary<string, Button> _cells;
    private readonly ToolTip _tip = new();

    /// <summary>Used by the Visual Studio form designer only; the real window always needs a Workspace.</summary>
    public SpritesForm() => InitializeComponent();

    public SpritesForm(Workspace ws) : this()
    {
        _ws = ws;
        _t = SpriteSettings.Load(ws);
        _coll = new[] { coll0, coll1, coll2, coll3, coll4, coll5, coll6, coll7, coll8, coll9 };
        _thru = new[] { thru0, thru1, thru2, thru3, thru4, thru5, thru6, thru7, thru8, thru9 };
        _endu = new[] { endu0, endu1, endu2, endu3, endu4, endu5, endu6, endu7, endu8, endu9 };
        _cells = new()
        {
            ["sprite1"] = cell_sprite1, ["sprite1b"] = cell_sprite1b, ["sprite1c"] = cell_sprite1c, ["sprite1d"] = cell_sprite1d, ["sprite1e"] = cell_sprite1e,
            ["sprite2"] = cell_sprite2, ["sprite2b"] = cell_sprite2b, ["sprite2c"] = cell_sprite2c, ["sprite2d"] = cell_sprite2d, ["sprite2e"] = cell_sprite2e,
            ["sprite3"] = cell_sprite3, ["sprite3b"] = cell_sprite3b, ["sprite3c"] = cell_sprite3c, ["sprite3d"] = cell_sprite3d, ["sprite3e"] = cell_sprite3e,
            ["sprite4"] = cell_sprite4, ["sprite4b"] = cell_sprite4b, ["sprite4c"] = cell_sprite4c, ["sprite4d"] = cell_sprite4d, ["sprite4e"] = cell_sprite4e,
            ["sprite5"] = cell_sprite5, ["sprite5b"] = cell_sprite5b, ["sprite5c"] = cell_sprite5c, ["sprite5d"] = cell_sprite5d, ["sprite5e"] = cell_sprite5e,
            ["sprite6"] = cell_sprite6, ["sprite6b"] = cell_sprite6b, ["sprite6c"] = cell_sprite6c, ["sprite6d"] = cell_sprite6d, ["sprite6e"] = cell_sprite6e,
            ["sprite7"] = cell_sprite7, ["sprite7b"] = cell_sprite7b, ["sprite7c"] = cell_sprite7c, ["sprite7d"] = cell_sprite7d, ["sprite7e"] = cell_sprite7e,
            ["sprite8"] = cell_sprite8, ["sprite8b"] = cell_sprite8b, ["sprite8c"] = cell_sprite8c, ["sprite8d"] = cell_sprite8d, ["sprite8e"] = cell_sprite8e,
            ["sprite9"] = cell_sprite9, ["sprite9b"] = cell_sprite9b, ["sprite9c"] = cell_sprite9c, ["sprite9d"] = cell_sprite9d, ["sprite9e"] = cell_sprite9e,
            ["sprite10"] = cell_sprite10, ["sprite10b"] = cell_sprite10b, ["sprite10c"] = cell_sprite10c, ["sprite10d"] = cell_sprite10d, ["sprite10e"] = cell_sprite10e,
        };

        for (int i = 0; i < 10; i++)
        {
            _coll[i].Checked = _t.B[i] == 1;
            _endu[i].Text = _t.B[10 + i].ToString();
            _thru[i].Checked = _t.B[20 + i] == 1;

            WireCell($"sprite{i + 1}", $"Sprite {i + 1}");
            int f = 1;
            foreach (var c in "bcde") WireCell($"sprite{i + 1}{c}", $"Sprite {i + 1}, destroy frame {f++}");
        }

        use.Click += (_, _) => Apply();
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
            var bmp = ImageTools.ConvertToBmp(ofd.FileName, 64, 64, true); // background -> white (transparent)
            _ws.Write(name, ImageTools.RotateBmp(bmp, ImageTools.StoredOrientation));
            Reload(name);
        }
        catch (Exception ex) { MessageBox.Show(this, ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void Apply()
    {
        for (int i = 0; i < 10; i++)
            if (!int.TryParse(_endu[i].Text, out int v) || v < 0 || v > 10)
            {
                MessageBox.Show(this, $"Sprite {i + 1}: Endurance must be a number from 0 to 10.", "Error");
                _endu[i].Focus();
                return;
            }
        for (int i = 0; i < 10; i++)
        {
            _t.B[i] = (byte)(_coll[i].Checked ? 1 : 0);
            _t.B[10 + i] = byte.Parse(_endu[i].Text);
            _t.B[20 + i] = (byte)(_thru[i].Checked ? 1 : 0);
        }
        _t.Save(_ws);
        DialogResult = DialogResult.OK;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { if (_cells != null) foreach (var c in _cells.Values) c.Image?.Dispose(); _tip.Dispose(); }
        base.Dispose(disposing);
    }
}
