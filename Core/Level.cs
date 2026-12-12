using System.Text;

namespace RaycastingGameMaker.Core;

/// <summary>
/// A level is 64x64 tiles stored as text: 64 lines of 64 characters + CRLF (4224 bytes).
/// Character = tile value + 14 (value &lt; 106), 'x' (0x78) = empty.
/// </summary>
public sealed class Level
{
    public const int Size = 64;
    public const byte Empty = 0x78;       // 'x'
    public const byte BorderWall = 0x10;  // wall texture 2, what a fresh level has on its border

    // tile values (character - 14)
    public const int DoorTile = 42;       // '8'
    public const int NextLevelDoorTile = 43;
    public const int PlayerTile = 78;     // char 'N'+14 -> 0x5C
    public const int FirstWall = 2, LastWall = 41;
    public const int FirstSpriteA = 50, LastSpriteA = 59;     // 10 sprites
    public const int FirstWeapon = 67, LastWeapon = 72;       // 6 weapons
    public const int HealthTile = 73, AmmoTile = 74, KeyTile = 75;
    public const int FirstEnemy = 90, LastEnemy = 94;         // 5 enemies
    public const int FirstTreasure = 95, LastTreasure = 99;   // 5 treasures

    private readonly byte[] _c = new byte[Size * Size]; // [y*64+x] raw characters

    public Level() { Clear(); }

    public byte this[int x, int y]
    {
        get => _c[y * Size + x];
        set => _c[y * Size + x] = value;
    }

    public static byte ToChar(int value) => (byte)(value + 14);

    /// <summary>Tile value of a cell, 0 for empty.</summary>
    public int Value(int x, int y)
    {
        byte c = this[x, y];
        if (c >= Empty) return 0;
        return c - 14;
    }

    public void SetValue(int x, int y, int value) => this[x, y] = value == 0 ? Empty : ToChar(value);

    public void Clear()
    {
        Array.Fill(_c, Empty);
        for (int i = 0; i < Size; i++)
        {
            this[i, 0] = this[i, Size - 1] = BorderWall;
            this[0, i] = this[Size - 1, i] = BorderWall;
        }
    }

    public static bool IsSolid(int v) => (v >= FirstWall && v <= LastWall) || v == NextLevelDoorTile;

    public bool TryFindPlayer(out int px, out int py)
    {
        for (int y = 0; y < Size; y++)
            for (int x = 0; x < Size; x++)
                if (Value(x, y) == PlayerTile) { px = x; py = y; return true; }
        px = py = -1;
        return false;
    }

    public byte[] ToBytes()
    {
        var sb = new byte[Size * (Size + 2)];
        int p = 0;
        for (int y = 0; y < Size; y++)
        {
            for (int x = 0; x < Size; x++) sb[p++] = this[x, y];
            sb[p++] = 0x0D; sb[p++] = 0x0A;
        }
        return sb;
    }

    public static Level FromBytes(byte[] data)
    {
        var lv = new Level();
        int p = 0;
        for (int y = 0; y < Size; y++)
        {
            for (int x = 0; x < Size; x++)
                lv[x, y] = p < data.Length ? data[p++] : Empty;
            while (p < data.Length && (data[p] == 0x0D || data[p] == 0x0A)) p++;
        }
        return lv;
    }

    /// <summary>
    /// Checks done by the original editor before a level may be saved / a game created.
    /// Returns a list of problems, empty when the level is fine.
    /// </summary>
    public List<string> Validate()
    {
        var errors = new List<string>();
        if (!TryFindPlayer(out int px, out int py)) { errors.Add("Player is missing"); }

        bool borderBad = false;
        for (int i = 0; i < Size; i++)
        {
            foreach (var (x, y) in new[] { (i, 0), (i, Size - 1), (0, i), (Size - 1, i) })
            {
                int v = Value(x, y);
                // border may only carry real wall textures (no doors, sprites...)
                if (!(v >= FirstWall && v <= LastWall)) borderBad = true;
            }
        }
        if (borderBad) errors.Add("Border has Sprites or Door Textures");

        // the world must be closed: flood fill from the player may not touch the border
        if (px >= 0)
        {
            var seen = new bool[Size * Size];
            var q = new Queue<(int, int)>();
            q.Enqueue((px, py)); seen[py * Size + px] = true;
            bool leaks = false;
            while (q.Count > 0)
            {
                var (x, y) = q.Dequeue();
                if (x == 0 || y == 0 || x == Size - 1 || y == Size - 1) { leaks = true; break; }
                foreach (var (dx, dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                {
                    int nx = x + dx, ny = y + dy;
                    if (nx < 0 || ny < 0 || nx >= Size || ny >= Size || seen[ny * Size + nx]) continue;
                    if (IsSolid(Value(nx, ny))) continue;
                    seen[ny * Size + nx] = true;
                    q.Enqueue((nx, ny));
                }
            }
            if (leaks) errors.Add("World is not completely surrounded with walls");
        }
        return errors;
    }
}
