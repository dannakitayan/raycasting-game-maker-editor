using System.Drawing.Drawing2D;
using RaycastingGameMaker.Core;

namespace RaycastingGameMaker.UI;

public sealed record ToolDef(string Group, string Label, int Value);

/// <summary>Maps level tile values to pictures taken from the work files, and describes the palette.</summary>
public sealed class TileCatalog : IDisposable
{
    public const int TileSize = 32; // the original used 25-pixel cells; 32 is an exact half-scale of the 64x64
                                     // source art (tex/sprite files), so icons downscale cleanly instead of
                                     // through an awkward 64/25 ratio.

    private readonly Workspace _ws;
    private readonly Dictionary<(int, int), Bitmap> _cache = new();
    private readonly Dictionary<int, Bitmap> _floorCache = new();
    private static readonly Bitmap PlayerIcon = LoadPlayerIcon();
    public int Level { get; set; } = 1; // doors use the door texture of the current level

    public TileCatalog(Workspace ws) { _ws = ws; }

    private static Bitmap LoadPlayerIcon()
    {
        using var s = typeof(TileCatalog).Assembly.GetManifestResourceStream("main.png");
        return s == null ? null : new Bitmap(s);
    }

    public static IEnumerable<ToolDef> Tools()
    {
        for (int i = Core.Level.FirstWall; i <= Core.Level.LastWall; i++)
            yield return new ToolDef("Walls", $"Wall {i - 1}", i);
        yield return new ToolDef("Doors", "Door", Core.Level.DoorTile);
        yield return new ToolDef("Doors", "Next level door", Core.Level.NextLevelDoorTile);
        for (int i = 0; i < 10; i++) yield return new ToolDef("Sprites", $"Sprite {i + 1}", Core.Level.FirstSpriteA + i);
        for (int i = 0; i < 6; i++) yield return new ToolDef("Weapons", $"Weapon {i + 1}", Core.Level.FirstWeapon + i);
        yield return new ToolDef("Items", "Health", Core.Level.HealthTile);
        yield return new ToolDef("Items", "Ammo", Core.Level.AmmoTile);
        yield return new ToolDef("Items", "Key", Core.Level.KeyTile);
        for (int i = 0; i < 5; i++) yield return new ToolDef("Treasures", $"Treasure {i + 1}", Core.Level.FirstTreasure + i);
        for (int i = 0; i < 5; i++) yield return new ToolDef("Enemies", $"Enemy {i + 1}", Core.Level.FirstEnemy + i);
        yield return new ToolDef("Player", "Player start", Core.Level.PlayerTile);
    }

    public void Invalidate()
    {
        foreach (var b in _cache.Values) b.Dispose();
        _cache.Clear();
        foreach (var b in _floorCache.Values) b?.Dispose();
        _floorCache.Clear();
    }

    /// <summary>The map's background: "floortexN" of the given level, tiled, or null if that level has no
    /// floor texture saved yet (the caller then falls back to a flat colour). Floors are stored upright, not
    /// turned like walls/sprites, so this is a plain load with no re-orientation.</summary>
    public Bitmap GetFloorTile(int level)
    {
        if (_floorCache.TryGetValue(level, out var hit)) return hit;
        var b = ImageTools.LoadWorkBitmap(_ws, "floortex" + level);
        _floorCache[level] = b; // caches the "missing" case too, so a repaint doesn't re-hit the disk every time
        return b;
    }

    /// <summary>The work file that shows a tile value, and whether white means "transparent".</summary>
    private (string name, bool sprite)? SourceOf(int v)
    {
        if (v >= Core.Level.FirstWall && v <= Core.Level.LastWall) return ("tex" + (v - 1), false);
        if (v == Core.Level.DoorTile) return ("doortex" + Level, false);
        if (v == Core.Level.NextLevelDoorTile) return ("specialdoor", false);
        if (v >= Core.Level.FirstSpriteA && v <= Core.Level.LastSpriteA) return ("sprite" + (v - Core.Level.FirstSpriteA + 1), true);
        if (v >= Core.Level.FirstWeapon && v <= Core.Level.LastWeapon) return ($"weapon{v - Core.Level.FirstWeapon + 1}sprite", true);
        if (v == Core.Level.HealthTile) return ("food", true);
        if (v == Core.Level.AmmoTile) return ("ammo", true);
        if (v == Core.Level.KeyTile) return ("key", true);
        if (v >= Core.Level.FirstEnemy && v <= Core.Level.LastEnemy) return ($"walk_ene{v - Core.Level.FirstEnemy + 1}_1", true);
        if (v >= Core.Level.FirstTreasure && v <= Core.Level.LastTreasure) return ($"treasure{v - Core.Level.FirstTreasure + 1}sprite", true);
        return null;
    }

    /// <summary>Icon for the palette buttons: transparent parts of sprites are white (the map itself shows them on the map colour).</summary>
    public Bitmap GetIcon(int value, int size = TileSize) => Get(value, size, white: true);

    public Bitmap Get(int value, int size = TileSize, bool white = false)
    {
        // negative size slot keeps the two variants apart in the cache
        var key = (value, white ? -size : size);
        if (_cache.TryGetValue(key, out var hit)) return hit;
        var bmp = new Bitmap(size, size);
        using (var g = Graphics.FromImage(bmp))
        {
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            if (value == Core.Level.PlayerTile)
            {
                g.Clear(Color.FromArgb(40, 40, 40));
                if (PlayerIcon != null) g.DrawImage(PlayerIcon, new Rectangle(0, 0, size, size));
            }
            else
            {
                var src = SourceOf(value);
                g.Clear(src?.sprite == true ? (white ? Color.White : MapView.EmptyColor) : Color.FromArgb(40, 40, 40));
                if (src != null)
                {
                    using var img = src.Value.sprite ? ImageTools.LoadSpriteBitmap(_ws, src.Value.name)
                                                     : ImageTools.LoadWallBitmap(_ws, src.Value.name);
                    if (img != null) g.DrawImage(img, new Rectangle(0, 0, size, size));
                    else { g.DrawLine(Pens.Red, 0, 0, size, size); g.DrawLine(Pens.Red, 0, size, size, 0); }
                }
            }
        }
        _cache[key] = bmp;
        return bmp;
    }

    public void Dispose() => Invalidate();
}
