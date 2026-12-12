using RaycastingGameMaker.Core;

namespace RaycastingGameMaker.UI;

/// <summary>
/// "Import Weapons": per weapon a picture button (weaponNsprite), Can Shoot, Repetition Speed (1..5), Power (1..10),
/// StartAmmo (0..99), Max. Ammo (1..99), Show Bullet; plus the key that selects weapons and "Start with Weapon1".
/// File "weaponsettings", 38 bytes: [0..5] can shoot, [6..11] repetition, [12..17] power, [18..23] start ammo,
/// [24..29] max ammo, [30] key to select weapon (key list index), [31] start with weapon 1, [32..37] show bullet.
/// The five in-game frames of each weapon come from GameBitmaps (weaponN_1..5.bmp).
/// </summary>
public sealed partial class WeaponsForm : ThemedForm
{
    private readonly Workspace _ws;
    private readonly ByteTable _t;
    private CheckBox[] _shoot, _bullet;
    private TextBox[] _rep, _pow, _start, _max;
    private Button[] _pic;

    /// <summary>Used by the Visual Studio form designer only; the real window always needs a Workspace.</summary>
    public WeaponsForm() => InitializeComponent();

    public WeaponsForm(Workspace ws) : this()
    {
        _ws = ws;
        _t = new ByteTable("weaponsettings", 38, ws);
        _pic = new[] { pic0, pic1, pic2, pic3, pic4, pic5 };
        _shoot = new[] { shoot0, shoot1, shoot2, shoot3, shoot4, shoot5 };
        _bullet = new[] { bullet0, bullet1, bullet2, bullet3, bullet4, bullet5 };
        _rep = new[] { rep0, rep1, rep2, rep3, rep4, rep5 };
        _pow = new[] { pow0, pow1, pow2, pow3, pow4, pow5 };
        _start = new[] { start0, start1, start2, start3, start4, start5 };
        _max = new[] { max0, max1, max2, max3, max4, max5 };

        _key.Items.AddRange(GameSettings.KeyNames);
        _key.SelectedIndex = Math.Clamp(_t.B[30], 0, GameSettings.KeyNames.Length - 1);

        for (int w = 0; w < 6; w++)
        {
            int i = w;
            _pic[w].Click += (_, _) => ImportSprite(i);
            new ToolTip().SetToolTip(_pic[w], "Click to import the picture of this weapon");
            Reload(w);

            _shoot[w].Checked = _t.B[w] != 0;
            _rep[w].Text = _t.B[6 + w].ToString();
            _pow[w].Text = _t.B[12 + w].ToString();
            _start[w].Text = _t.B[18 + w].ToString();
            _max[w].Text = _t.B[24 + w].ToString();
            _bullet[w].Checked = _t.B[32 + w] != 0;

            _shoot[w].CheckedChanged += (_, _) => UpdateEnabled(i);
            UpdateEnabled(w);
        }
        _startWith1.Checked = _t.B[31] != 0;

        use.Click += (_, _) => Apply();
        // controls added after a neighbouring label sit behind it: make sure no label covers an input
        foreach (var c in _shoot.Concat(_bullet).Cast<Control>().Concat(_rep).Concat(_pow).Concat(_start).Concat(_max)) c.BringToFront();
    }

    /// <summary>A weapon that cannot shoot has no ammo and no bullet.</summary>
    private void UpdateEnabled(int w)
    {
        bool on = _shoot[w].Checked;
        _start[w].Enabled = _max[w].Enabled = _bullet[w].Enabled = on;
        if (!on) _bullet[w].Checked = false;
    }

    private void Reload(int w)
    {
        using var src = ImageTools.LoadSpriteBitmap(_ws, $"weapon{w + 1}sprite");
        IconButton.SetImage(_pic[w], src);
    }

    private void ImportSprite(int w)
    {
        using var ofd = new OpenFileDialog { Title = $"Import picture of Weapon{w + 1}", Filter = "Pictures|*.bmp;*.png;*.tga;*.jpg;*.jpeg;*.gif|All files|*.*" };
        if (ofd.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            var bmp = ImageTools.ConvertToBmp(ofd.FileName, 64, 64, true);
            _ws.Write($"weapon{w + 1}sprite", ImageTools.RotateBmp(bmp, ImageTools.StoredOrientation));
            Reload(w);
        }
        catch (Exception ex) { MessageBox.Show(this, ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private bool Read(TextBox t, string what, int w, int min, int max, out int v)
    {
        if (int.TryParse(t.Text, out v) && v >= min && v <= max) return true;
        MessageBox.Show(this, $"Weapon{w + 1}: {what} must be a number from {min} to {max}.", "Weapon Settings out of range");
        t.Focus();
        return false;
    }

    private void Apply()
    {
        var rep = new int[6]; var pow = new int[6]; var st = new int[6]; var mx = new int[6];
        for (int w = 0; w < 6; w++)
        {
            if (!Read(_rep[w], "Repetition Speed", w, 1, 5, out rep[w])) return;
            if (!Read(_pow[w], "Power", w, 1, 10, out pow[w])) return;
            if (_shoot[w].Checked)
            {
                if (!Read(_start[w], "StartAmmo", w, 0, 99, out st[w])) return;
                if (!Read(_max[w], "Max. Ammo", w, 1, 99, out mx[w])) return;
            }
            else { int.TryParse(_start[w].Text, out st[w]); int.TryParse(_max[w].Text, out mx[w]); }
        }
        for (int w = 0; w < 6; w++)
        {
            _t.B[w] = (byte)(_shoot[w].Checked ? 1 : 0);
            _t.B[6 + w] = (byte)rep[w]; _t.B[12 + w] = (byte)pow[w];
            _t.B[18 + w] = (byte)st[w]; _t.B[24 + w] = (byte)mx[w];
            _t.B[32 + w] = (byte)(_bullet[w].Checked ? 1 : 0);
        }
        _t.B[30] = (byte)_key.SelectedIndex;
        _t.B[31] = (byte)(_startWith1.Checked ? 1 : 0);
        _t.Save(_ws);
        DialogResult = DialogResult.OK;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && _pic != null) foreach (var p in _pic) p?.Image?.Dispose();
        base.Dispose(disposing);
    }
}
