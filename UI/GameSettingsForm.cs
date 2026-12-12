using RaycastingGameMaker.Core;

namespace RaycastingGameMaker.UI;

/// <summary>
/// "Game Settings" laid out like the original dialog. Stored in "settings" (26 ints), "gametitle" and "cheat".
/// Display: 0 = window, 1 = Fullwindow + No border, 2 = Fullwindow (with border). "No border" is only
/// available while "Fullwindow" is checked, exactly as in the original.
/// </summary>
public sealed partial class GameSettingsForm : ThemedForm
{
    private readonly Workspace _ws;
    private readonly GameSettings _gs;

    private readonly TextBox _title = new() { Width = 134 }, _cheat = new() { Width = 117 };
    private readonly TextBox _levels = new() { Width = 34, MaxLength = 2 };
    private readonly CheckBox _noBorder = new() { Text = "No border", AutoSize = true };
    private readonly CheckBox _fullWindow = new() { Text = "Fullwindow", AutoSize = true };
    private readonly Dictionary<int, ComboBox> _keys = new();
    private readonly Dictionary<int, CheckBox> _flags = new();
    private readonly Dictionary<int, TextBox> _nums = new();

    /// <summary>Used by the Visual Studio form designer only; the real window always needs a Workspace.</summary>
    public GameSettingsForm() => InitializeComponent();

    public GameSettingsForm(Workspace ws) : this()
    {
        _ws = ws;
        _gs = GameSettings.Load(ws);

        _title.Text = ws.Exists("gametitle") ? ws.ReadText("gametitle") : "NoName";
        _cheat.Text = ws.Exists("cheat") ? ws.ReadText("cheat") : "NoCheat";
        _levels.Text = _gs.V[GameSettings.MaxLevels].ToString();

        int mode = _gs.V[GameSettings.DisplayMode];
        _fullWindow.Checked = mode != 0;
        _noBorder.Checked = mode == 1;
        _noBorder.Enabled = mode != 0;
        _fullWindow.CheckedChanged += (_, _) =>
        {
            _noBorder.Enabled = _fullWindow.Checked;
            if (!_fullWindow.Checked) _noBorder.Checked = false;
        };

        _nums[GameSettings.MouseSensitivity] = numMouseSensitivity;
        _nums[GameSettings.WalkForwardSpeed] = numWalkForwardSpeed;
        _nums[GameSettings.WalkBackSpeed] = numWalkBackSpeed;
        _nums[GameSettings.MoveSideSpeed] = numMoveSideSpeed;
        _nums[GameSettings.TurnSpeed] = numTurnSpeed;
        _nums[GameSettings.LookSpeed] = numLookSpeed;

        _flags[GameSettings.WalkForwardMouse] = flagWalkForwardMouse;
        _flags[GameSettings.WalkBackMouse] = flagWalkBackMouse;
        _flags[GameSettings.TurnMouse] = flagTurnMouse;
        _flags[GameSettings.LookMouse] = flagLookMouse;
        _flags[GameSettings.UseShader] = flagUseShader;
        _flags[GameSettings.RedScreenWhenHit] = flagRedScreen;
        _flags[GameSettings.BrightScreenOnItem] = flagBrightScreen;

        _keys[GameSettings.WalkForwardKey] = keyWalkForward;
        _keys[GameSettings.WalkBackKey] = keyWalkBack;
        _keys[GameSettings.MoveLeftKey] = keyMoveLeft;
        _keys[GameSettings.MoveRightKey] = keyMoveRight;
        _keys[GameSettings.TurnLeftKey] = keyTurnLeft;
        _keys[GameSettings.TurnRightKey] = keyTurnRight;
        _keys[GameSettings.LookUpKey] = keyLookUp;
        _keys[GameSettings.LookDownKey] = keyLookDown;
        _keys[GameSettings.ShootKey] = keyShoot;
        _keys[GameSettings.OpenDoorKey] = keyOpenDoor;
        _keys[GameSettings.ShowMapKey] = keyShowMap;

        foreach (var (idx, tb) in _nums) tb.Text = _gs.V[idx].ToString();
        foreach (var (idx, ch) in _flags) ch.Checked = _gs.V[idx] != 0;
        foreach (var (idx, cb) in _keys)
        {
            cb.Items.AddRange(GameSettings.KeyNames);
            cb.SelectedIndex = Math.Clamp(_gs.V[idx], 0, GameSettings.KeyNames.Length - 1);
        }

        use.Click += (_, _) => Apply();
    }

    private bool Num(string label, string text, int min, int max, out int v)
    {
        if (int.TryParse(text, out v) && v >= min && v <= max) return true;
        MessageBox.Show(this, $"{label} must be a number from {min} to {max}.", "Error");
        return false;
    }

    private void Apply()
    {
        if (!Num("Max. Levels", _levels.Text, 1, 20, out int levels)) return;
        var v = (int[])_gs.V.Clone();
        v[GameSettings.MaxLevels] = levels;
        foreach (var (idx, tb) in _nums)
        {
            bool sens = idx == GameSettings.MouseSensitivity;
            if (!Num(sens ? "Mouse Sensivity" : "Speed", tb.Text, 1, sens ? 10 : 50, out int n)) return;
            v[idx] = n;
        }
        foreach (var (idx, cb) in _keys) v[idx] = cb.SelectedIndex;
        foreach (var (idx, ch) in _flags) v[idx] = ch.Checked ? 1 : 0;
        v[GameSettings.DisplayMode] = !_fullWindow.Checked ? 0 : (_noBorder.Checked ? 1 : 2);
        Array.Copy(v, _gs.V, v.Length);
        _gs.Save(_ws);
        _ws.WriteText("gametitle", _title.Text.Length == 0 ? "NoName" : _title.Text);
        _ws.WriteText("cheat", _cheat.Text.Length == 0 ? "NoCheat" : _cheat.Text);
        DialogResult = DialogResult.OK;
    }
}
