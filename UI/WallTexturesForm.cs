using RaycastingGameMaker.Core;

namespace RaycastingGameMaker.UI;

/// <summary>
/// "Import Wall Textures" laid out like the original window: 4 columns x 10 rows of 25 px cells
/// (numbered down the columns, 1/11/21/31 on top), an "Animate" column for walls 1..10 and the animation speed.
/// Animation settings live in "wasettings": 10 flags + speed, as 32-bit ints.
/// </summary>
public sealed partial class WallTexturesForm : ThemedForm
{
    private const int Cell = TileCatalog.TileSize;

    private readonly Workspace _ws;
    private Button[] _cells;
    private CheckBox[] _animate;

    /// <summary>Used by the Visual Studio form designer only; the real window always needs a Workspace.</summary>
    public WallTexturesForm() => InitializeComponent();

    public WallTexturesForm(Workspace ws) : this()
    {
        _ws = ws;
        _cells = new[]
        {
            cell0, cell1, cell2, cell3, cell4, cell5, cell6, cell7, cell8, cell9,
            cell10, cell11, cell12, cell13, cell14, cell15, cell16, cell17, cell18, cell19,
            cell20, cell21, cell22, cell23, cell24, cell25, cell26, cell27, cell28, cell29,
            cell30, cell31, cell32, cell33, cell34, cell35, cell36, cell37, cell38, cell39,
        };
        _animate = new[] { animate0, animate1, animate2, animate3, animate4, animate5, animate6, animate7, animate8, animate9 };

        for (int n = 1; n <= 40; n++)
        {
            int i = n - 1;
            _cells[i].Click += (_, _) => ImportWall(n);
            new ToolTip().SetToolTip(_cells[i], $"Wall {n}");
            Reload(n);
        }

        var st = LoadAnim();
        for (int i = 0; i < 10; i++) _animate[i].Checked = st.flags[i];
        _speed.Text = st.speed.ToString();

        close.Click += (_, _) => Close();
        import.SendToBack(); anim.SendToBack(); // frames are only a background for the cells
    }

    private void Reload(int n)
    {
        var pb = _cells[n - 1];
        using var full = ImageTools.LoadWallBitmap(_ws, "tex" + n);
        IconButton.SetImage(pb, full);
    }

    private void ImportWall(int n)
    {
        using var ofd = new OpenFileDialog { Title = $"Import Wall {n}", Filter = "Pictures|*.bmp;*.png;*.tga;*.jpg;*.jpeg;*.gif|All files|*.*" };
        if (ofd.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            var bmp = ImageTools.ConvertToBmp(ofd.FileName, 64, 64, false);
            _ws.Write("tex" + n, ImageTools.RotateBmp(bmp, ImageTools.StoredOrientation)); // stored orientation
            Reload(n);
        }
        catch (Exception ex) { MessageBox.Show(this, ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private (bool[] flags, int speed) LoadAnim()
    {
        var flags = new bool[10]; int speed = 5;
        if (_ws.Exists("wasettings"))
        {
            var d = _ws.Read("wasettings");
            for (int i = 0; i < 10 && (i + 1) * 4 <= d.Length; i++) flags[i] = BitConverter.ToInt32(d, i * 4) != 0;
            if (d.Length >= 44) speed = Math.Clamp(BitConverter.ToInt32(d, 40), 1, 10);
        }
        return (flags, speed);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (!int.TryParse(_speed.Text, out int speed) || speed < 1 || speed > 10)
        {
            MessageBox.Show(this, "Speed must be a number from 1 to 10.", "Error");
            e.Cancel = true;
            return;
        }
        var d = new byte[44];
        for (int i = 0; i < 10; i++) BitConverter.GetBytes(_animate[i].Checked ? 1 : 0).CopyTo(d, i * 4);
        BitConverter.GetBytes(speed).CopyTo(d, 40);
        _ws.Write("wasettings", d);
        base.OnFormClosing(e);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && _cells != null) foreach (var c in _cells) c?.Image?.Dispose();
        base.Dispose(disposing);
    }
}
