using RaycastingGameMaker.Core;

namespace RaycastingGameMaker.UI;

/// <summary>
/// "Size of Ammo- and Healthpacks": picture button + pack size for ammo (1-99) and health (1-100).
/// File "ammohealthsettings", 6 bytes: ammo, health, ammo, health, ammo, health (the same pair stored three times).
/// </summary>
public sealed partial class AmmoHealthForm : ThemedForm
{
    private readonly Workspace _ws;
    private readonly ByteTable _t;

    /// <summary>Used by the Visual Studio form designer only; the real window always needs a Workspace.</summary>
    public AmmoHealthForm() => InitializeComponent();

    public AmmoHealthForm(Workspace ws) : this()
    {
        _ws = ws;
        _t = new ByteTable("ammohealthsettings", 6, ws, new byte[] { 20, 30, 20, 30, 20, 30 });

        _ammo.Text = _t.B[0].ToString(); _health.Text = _t.B[1].ToString();
        _ammoPic.Click += (_, _) => ImportPic("ammo", "Ammo");
        _healthPic.Click += (_, _) => ImportPic("food", "Health");
        Reload();

        use.Click += (_, _) => Apply();
    }

    private void Reload()
    {
        using var a = ImageTools.LoadSpriteBitmap(_ws, "ammo"); using var h = ImageTools.LoadSpriteBitmap(_ws, "food");
        IconButton.SetImage(_ammoPic, a); IconButton.SetImage(_healthPic, h);
    }

    private void ImportPic(string file, string title)
    {
        using var ofd = new OpenFileDialog { Title = $"Import {title} picture", Filter = "Pictures|*.bmp;*.png;*.tga;*.jpg;*.jpeg;*.gif|All files|*.*" };
        if (ofd.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            var bmp = ImageTools.ConvertToBmp(ofd.FileName, 64, 64, true);
            _ws.Write(file, ImageTools.RotateBmp(bmp, ImageTools.StoredOrientation));
            Reload();
        }
        catch (Exception ex) { MessageBox.Show(this, ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void Apply()
    {
        if (!int.TryParse(_ammo.Text, out int a) || a < 1 || a > 99)
        {
            MessageBox.Show(this, "Size of Ammopack must be a number from 1 to 99.", "Error"); _ammo.Focus(); return;
        }
        if (!int.TryParse(_health.Text, out int h) || h < 1 || h > 100)
        {
            MessageBox.Show(this, "Size of Healthpack must be a number from 1 to 100.", "Error"); _health.Focus(); return;
        }
        for (int i = 0; i < 6; i += 2) { _t.B[i] = (byte)a; _t.B[i + 1] = (byte)h; }
        _t.Save(_ws);
        DialogResult = DialogResult.OK;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { _ammoPic.Image?.Dispose(); _healthPic.Image?.Dispose(); }
        base.Dispose(disposing);
    }
}
