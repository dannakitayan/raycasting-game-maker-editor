using RaycastingGameMaker.Core;

namespace RaycastingGameMaker.UI;

/// <summary>
/// "Import Treasures": five treasure pictures (treasureNsprite) with the points each is worth (max. 9000).
/// Points are stored in "Treasuresettings" as five 32-bit ints.
/// </summary>
public sealed partial class TreasuresForm : ThemedForm
{
    private readonly Workspace _ws;
    private TextBox[] _pts;
    private Button[] _pic;

    /// <summary>Used by the Visual Studio form designer only; the real window always needs a Workspace.</summary>
    public TreasuresForm() => InitializeComponent();

    public TreasuresForm(Workspace ws) : this()
    {
        _ws = ws;
        _pic = new[] { pic0, pic1, pic2, pic3, pic4 };
        _pts = new[] { pts0, pts1, pts2, pts3, pts4 };
        var pts = TreasureSettings.Load(ws);
        var tip = new ToolTip();
        for (int i = 0; i < 5; i++)
        {
            int n = i + 1;
            _pic[i].Click += (_, _) => ImportPic(n);
            tip.SetToolTip(_pic[i], $"Click to import the picture of treasure {n}");
            _pts[i].Text = pts[i].ToString();
            Reload(i);
        }
        use.Click += (_, _) => Apply();
    }

    private void Reload(int i)
    {
        using var src = ImageTools.LoadSpriteBitmap(_ws, $"treasure{i + 1}sprite");
        IconButton.SetImage(_pic[i], src);
    }

    private void ImportPic(int n)
    {
        using var ofd = new OpenFileDialog { Title = $"Import Treasure {n}", Filter = "Pictures|*.bmp;*.png;*.tga;*.jpg;*.jpeg;*.gif|All files|*.*" };
        if (ofd.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            var bmp = ImageTools.ConvertToBmp(ofd.FileName, 64, 64, true);
            _ws.Write($"treasure{n}sprite", ImageTools.RotateBmp(bmp, ImageTools.StoredOrientation));
            Reload(n - 1);
        }
        catch (Exception ex) { MessageBox.Show(this, ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void Apply()
    {
        var v = new int[5];
        for (int i = 0; i < 5; i++)
            if (!int.TryParse(_pts[i].Text, out v[i]) || v[i] < 0 || v[i] > 9000)
            {
                MessageBox.Show(this, $"Treasure {i + 1}: points must be a number from 0 to 9000.", "Error");
                _pts[i].Focus();
                return;
            }
        TreasureSettings.Save(_ws, v);
        DialogResult = DialogResult.OK;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && _pic != null) foreach (var p in _pic) p?.Image?.Dispose();
        base.Dispose(disposing);
    }
}
