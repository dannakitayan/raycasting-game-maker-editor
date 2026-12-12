using System.Text;

namespace RaycastingGameMaker.Core;

/// <summary>"settings": 26 little-endian ints. Field order recovered from the editor's Game Settings dialog.</summary>
public sealed class GameSettings
{
    public const int Count = 26;
    public int[] V = new int[Count];

    // indices
    public const int MaxLevels = 0;
    public const int WalkForwardKey = 1, WalkForwardMouse = 2, WalkForwardSpeed = 3;
    public const int WalkBackKey = 4, WalkBackMouse = 5, WalkBackSpeed = 6;
    public const int MoveLeftKey = 7, MoveRightKey = 8, MoveSideSpeed = 9;
    public const int TurnLeftKey = 10, TurnRightKey = 11, TurnMouse = 12, TurnSpeed = 13;
    public const int LookUpKey = 14, LookDownKey = 15, LookMouse = 16, LookSpeed = 17;
    public const int ShootKey = 18, OpenDoorKey = 19, MouseSensitivity = 20;
    public const int UseShader = 21, ShowMapKey = 22, DisplayMode = 23;
    public const int RedScreenWhenHit = 24, BrightScreenOnItem = 25;

    public static GameSettings Load(Workspace ws)
    {
        var g = new GameSettings();
        if (ws.Exists("settings"))
        {
            var d = ws.Read("settings");
            for (int i = 0; i < Count && (i + 1) * 4 <= d.Length; i++) g.V[i] = BitConverter.ToInt32(d, i * 4);
        }
        return g;
    }

    public void Save(Workspace ws)
    {
        var d = new byte[Count * 4];
        for (int i = 0; i < Count; i++) BitConverter.GetBytes(V[i]).CopyTo(d, i * 4);
        ws.Write("settings", d);
    }

    /// <summary>Number of levels the game has (1..20).</summary>
    public static int LevelCount(Workspace ws) => Math.Clamp(Load(ws).V[MaxLevels], 1, 20);

    /// <summary>DirectInput key names in the order the dialog list uses (value = index).</summary>
    public static readonly string[] KeyNames =
        ("empty|Mouse left|Mouse right|1|2|3|4|5|6|7|8|9|0|A|B|C|D|E|F|G|H|I|J|K|L|M|N|O|P|Q|R|S|T|U|V|W|X|Y|Z|" +
         "Escape|Minus|Equals|Back|Tab|LeftBracket|RightBracket|Return|LeftControl|SemiColon|Apostrophe|Grave|" +
         "LeftShift|BackSlash|Comma|Period|Slash|RightShift|Multiply|LeftAlt|Space|Capital|F1|F2|F3|F4|F5|F6|F7|" +
         "F8|F9|F10|F11|F12|NumLock|Scroll|Pad0|Pad1|Pad2|Pad3|Pad4|Pad5|Pad6|Pad7|Pad8|Pad9|Add|Subtract|" +
         "Decimal|PadEnter|RightControl|PadComma|Divide|RightAlt|Pause|Home|Up|Down|Left|Right|End|PageUp|" +
         "PageDown|Insert|Delete").Split('|').Select(n => "= " + n).ToArray(); // the original list shows "= A", "= empty", ...
}

/// <summary>Plain byte-table files (sprite / enemy / weapon / ammo-health settings).</summary>
public sealed class ByteTable
{
    private readonly string _name;
    public byte[] B;

    public ByteTable(string name, int length, Workspace ws, byte[] defaults = null)
    {
        _name = name;
        B = new byte[length];
        if (defaults != null) Array.Copy(defaults, B, Math.Min(defaults.Length, length));
        if (ws.Exists(name))
        {
            var d = ws.Read(name);
            Array.Copy(d, B, Math.Min(d.Length, length));
        }
    }

    public void Save(Workspace ws) => ws.Write(_name, B);
}

/// <summary>Per-sprite settings ("spritesettings"): 10 collision flags, 10 endurance values, 10 shoot-through flags.</summary>
public static class SpriteSettings
{
    public static ByteTable Load(Workspace ws)
    {
        var def = new byte[30];
        for (int i = 0; i < 10; i++) def[i] = 1;
        return new ByteTable("spritesettings", 30, ws, def);
    }
}

public static class TreasureSettings
{
    public static int[] Load(Workspace ws)
    {
        var v = new[] { 100, 200, 300, 400, 500 };
        if (ws.Exists("Treasuresettings"))
        {
            var d = ws.Read("Treasuresettings");
            for (int i = 0; i < 5 && (i + 1) * 4 <= d.Length; i++) v[i] = BitConverter.ToInt32(d, i * 4);
        }
        return v;
    }

    public static void Save(Workspace ws, int[] v)
    {
        var d = new byte[20];
        for (int i = 0; i < 5; i++) BitConverter.GetBytes(v[i]).CopyTo(d, i * 4);
        ws.Write("Treasuresettings", d);
    }
}

/// <summary>"config.txt": enemy projectile speeds (INI, 5..25).</summary>
public static class EnemyProjectileConfig
{
    public static int[] Load(Workspace ws)
    {
        var v = new[] { 20, 20, 20, 20, 20 };
        if (!ws.Exists("config.txt")) return v;
        foreach (var line in ws.ReadText("config.txt").Split('\n'))
        {
            var t = line.Trim();
            for (int i = 1; i <= 5; i++)
            {
                string key = "ProjectilEnemy" + i;
                if (t.StartsWith(key, StringComparison.OrdinalIgnoreCase) && t.Contains('=') &&
                    int.TryParse(t[(t.IndexOf('=') + 1)..].Trim(), out int s))
                    v[i - 1] = Math.Clamp(s, 5, 25);
            }
        }
        return v;
    }

    public static void Save(Workspace ws, int[] v)
    {
        var sb = new StringBuilder();
        sb.Append("; Projectil Speed 5 - 25\r\n[EnemyProjectileSpeed]\r\n");
        for (int i = 0; i < 5; i++) sb.Append($"ProjectilEnemy{i + 1} = {Math.Clamp(v[i], 5, 25)}\r\n");
        ws.WriteText("config.txt", sb.ToString());
    }
}
