using RaycastingGameMaker.Core;

namespace RaycastingGameMaker.UI;

/// <summary>
/// "Enemy Settings": per enemy Can Shoot, Speed (0-12), Endurance (1-40), Power (1-40), Projectile speed (5-25).
/// File "enemysettings", 20 bytes: [0..4] can shoot, [5..9] speed, [10..14] endurance, [15..19] power.
/// Projectile speed is a separate file, "config.txt" (INI, <see cref="EnemyProjectileConfig"/>) -- the original
/// editor has no window for it either, but the engine reads it (Content::Game::EnemyProjectile), so it belongs
/// next to the other per-enemy numbers here rather than staying unreachable from the UI.
/// </summary>
public sealed partial class EnemySettingsForm : ThemedForm
{
    private readonly Workspace _ws;
    private readonly ByteTable _t;
    private CheckBox[] _shoot;
    private TextBox[][] _num; // speed, endurance, power, projectile speed

    private static readonly (string label, int min, int max, int offset)[] Rows =
    {
        ("Speed (0-12)", 0, 12, 5), ("Endurance (1-40)", 1, 40, 10), ("Power (1-40)", 1, 40, 15),
        ("Projectile speed (5-25)", 5, 25, -1), // offset unused: this row lives in config.txt, not "enemysettings"
    };

    /// <summary>Used by the Visual Studio form designer only; the real window always needs a Workspace.</summary>
    public EnemySettingsForm() => InitializeComponent();

    public EnemySettingsForm(Workspace ws) : this()
    {
        _ws = ws;
        _t = new ByteTable("enemysettings", 20, ws);
        _shoot = new[] { shoot0, shoot1, shoot2, shoot3, shoot4 };
        _num = new[]
        {
            new[] { num0_0, num0_1, num0_2, num0_3, num0_4 },
            new[] { num1_0, num1_1, num1_2, num1_3, num1_4 },
            new[] { num2_0, num2_1, num2_2, num2_3, num2_4 },
            new[] { num3_0, num3_1, num3_2, num3_3, num3_4 },
        };
        var proj = EnemyProjectileConfig.Load(ws);

        for (int e = 0; e < 5; e++)
        {
            _shoot[e].Checked = _t.B[e] != 0;
            for (int r = 0; r < Rows.Length; r++)
            {
                int value = r < 3 ? _t.B[Rows[r].offset + e] : proj[e];
                _num[r][e].Text = value.ToString();
            }
        }

        use.Click += (_, _) => Apply();
    }

    private void Apply()
    {
        for (int r = 0; r < Rows.Length; r++)
            for (int e = 0; e < 5; e++)
                if (!int.TryParse(_num[r][e].Text, out int v) || v < Rows[r].min || v > Rows[r].max)
                {
                    MessageBox.Show(this, $"Enemy {e + 1}: {Rows[r].label.Split(' ')[0]} must be a number from {Rows[r].min} to {Rows[r].max}.", "Error");
                    _num[r][e].Focus();
                    return;
                }
        var proj = new int[5];
        for (int e = 0; e < 5; e++)
        {
            _t.B[e] = (byte)(_shoot[e].Checked ? 1 : 0);
            for (int r = 0; r < 3; r++) _t.B[Rows[r].offset + e] = byte.Parse(_num[r][e].Text);
            proj[e] = int.Parse(_num[3][e].Text);
        }
        _t.Save(_ws);
        EnemyProjectileConfig.Save(_ws, proj);
        DialogResult = DialogResult.OK;
    }
}
