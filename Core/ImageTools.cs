using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace RaycastingGameMaker.Core;

public static class ImageTools
{
    /// <summary>
    /// Sprites, walls and doors are stored column-by-column for the (fixed, external) game engine's texture
    /// decoder: it reads the BMP's file rows directly as texture columns, with no correction for the BMP
    /// format's own bottom-up row order. A plain transpose (Rotate90FlipX, its own inverse) looks right in
    /// round-trip (import then preview) but is NOT what that decoder expects -- verified by probing the
    /// engine with a 4-quadrant marker texture through a real pak: a plain transpose renders mirrored
    /// left-to-right (confirmed: texcol c showed the original's column 63-c, correct on the vertical axis).
    /// The decoder's net effect undoes to "upright" with a plain 90-degree rotation, not a transpose, so
    /// export and preview now use two different (non-self-inverse) rotations instead of one shared constant.
    /// </summary>
    public const RotateFlipType StoredOrientation = RotateFlipType.Rotate270FlipNone; // upright -> stored (import/export)
    public const RotateFlipType DisplayOrientation = RotateFlipType.Rotate90FlipNone;  // stored -> upright (editor preview)

    /// <summary>The old, self-inverse convention every one of these files used before the fix above: a plain
    /// transpose (Rotate90FlipX) for both directions. Needed only to migrate work files that were imported
    /// by an older build -- a fresh import through the current UI never produces this.</summary>
    private const RotateFlipType OldStoredOrientation = RotateFlipType.Rotate90FlipX;

    /// <summary>Every work file name that is stored "turned" for the engine's texture decoder (walls, doors,
    /// sprites, enemy frames, weapon/treasure sprites, the key/ammo/health icons) -- everything that goes
    /// through <see cref="LoadWallBitmap"/>/<see cref="LoadSpriteBitmap"/> on the way back to an upright
    /// picture. Floors/ceilings and GameBitmaps-folder images are not in this list: they were never rotated.</summary>
    public static IEnumerable<string> TransposedWorkFileNames()
    {
        for (int i = 1; i <= 40; i++) yield return "tex" + i;
        for (int i = 1; i <= 20; i++) yield return "doortex" + i;
        yield return "specialdoor";
        yield return "key";
        yield return "ammo";
        yield return "food";
        for (int i = 1; i <= 10; i++)
        {
            yield return "sprite" + i;
            foreach (var c in "bcde") yield return $"sprite{i}{c}";
        }
        for (int i = 1; i <= 6; i++) yield return $"weapon{i}sprite";
        for (int i = 1; i <= 5; i++) yield return $"treasure{i}sprite";
        for (int e = 1; e <= 5; e++)
        {
            for (int f = 1; f <= 4; f++) yield return $"walk_ene{e}_{f}";
            for (int f = 1; f <= 2; f++) yield return $"shoot_ene{e}_{f}";
            for (int f = 1; f <= 5; f++) yield return $"die_ene{e}_{f}";
        }
    }

    /// <summary>
    /// One-time migration for a workspace whose textures were imported by a build that used the old,
    /// self-inverse storage convention (plain transpose). Re-encodes every file in
    /// <see cref="TransposedWorkFileNames"/> that exists: undoes the old convention to get the upright
    /// picture back, then re-stores it with the current <see cref="StoredOrientation"/>. A file imported by
    /// the current build already round-trips correctly and migrating it again would be a no-op in theory,
    /// but this is meant to run once on an old workspace, not on every launch.
    /// </summary>
    public static int MigrateOrientation(Workspace ws)
    {
        int migrated = 0;
        foreach (var name in TransposedWorkFileNames())
        {
            if (!ws.Exists(name)) continue;
            using var ms = new MemoryStream(ws.Read(name));
            using var b = new Bitmap(ms);
            b.RotateFlip(OldStoredOrientation);
            b.RotateFlip(StoredOrientation);
            using var o = new MemoryStream();
            b.Save(o, ImageFormat.Bmp);
            ws.Write(name, o.ToArray());
            migrated++;
        }
        return migrated;
    }

    /// <summary>Loads BMP/PNG/JPG/GIF through GDI+ and TGA (uncompressed or RLE, 24/32 bit) by hand.</summary>
    public static Bitmap LoadAny(string path)
    {
        if (Path.GetExtension(path).Equals(".tga", StringComparison.OrdinalIgnoreCase)) return LoadTga(path);
        using var tmp = new Bitmap(path);
        return new Bitmap(tmp); // detach from the file
    }

    private static Bitmap LoadTga(string path)
    {
        var d = File.ReadAllBytes(path);
        if (d.Length < 18) throw new InvalidDataException("not a TGA file");
        int idLen = d[0], cmapType = d[1], type = d[2];
        int w = d[12] | d[13] << 8, h = d[14] | d[15] << 8, bpp = d[16];
        bool topDown = (d[17] & 0x20) != 0;
        if (cmapType != 0 || (type != 2 && type != 10) || (bpp != 24 && bpp != 32))
            throw new InvalidDataException("only 24/32-bit true-colour TGA files are supported");
        int bytes = bpp / 8, p = 18 + idLen;
        var px = new byte[w * h * 4];
        int n = 0;
        void Put(byte b, byte g, byte r, byte a)
        {
            if (n >= w * h) return;
            int y = topDown ? n / w : h - 1 - n / w;
            int o = (y * w + n % w) * 4;
            px[o] = b; px[o + 1] = g; px[o + 2] = r; px[o + 3] = a; n++;
        }
        while (n < w * h && p + bytes <= d.Length)
        {
            if (type == 2) { Put(d[p], d[p + 1], d[p + 2], bytes == 4 ? d[p + 3] : (byte)255); p += bytes; }
            else
            {
                int head = d[p++], cnt = (head & 0x7F) + 1;
                if ((head & 0x80) != 0)
                {
                    byte b = d[p], g = d[p + 1], r = d[p + 2], a = bytes == 4 ? d[p + 3] : (byte)255; p += bytes;
                    for (int i = 0; i < cnt; i++) Put(b, g, r, a);
                }
                else for (int i = 0; i < cnt; i++) { Put(d[p], d[p + 1], d[p + 2], bytes == 4 ? d[p + 3] : (byte)255); p += bytes; }
            }
        }
        var bmp = new Bitmap(w, h, PixelFormat.Format32bppArgb);
        var bd = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
        System.Runtime.InteropServices.Marshal.Copy(px, 0, bd.Scan0, px.Length);
        bmp.UnlockBits(bd);
        return bmp;
    }

    /// <summary>Reads a BMP's pixel size from its header (works for the extension-less work files).</summary>
    public static bool TryBmpSize(byte[] d, out int w, out int h)
    {
        w = h = 0;
        if (d == null || d.Length < 26 || d[0] != 'B' || d[1] != 'M') return false;
        w = BitConverter.ToInt32(d, 18); h = Math.Abs(BitConverter.ToInt32(d, 22));
        return true;
    }

    public static Bitmap LoadWorkBitmap(Workspace ws, string name)
    {
        try
        {
            if (!ws.Exists(name)) return null;
            using var ms = new MemoryStream(ws.Read(name));
            using var img = Image.FromStream(ms);
            return new Bitmap(img);
        }
        catch { return null; }
    }

    /// <summary>Same, but turns the white "transparent" colour into real transparency (for sprites on the map).</summary>
    public static Bitmap LoadSpriteBitmap(Workspace ws, string name)
    {
        var b = LoadWorkBitmap(ws, name);
        if (b == null) return null;
        // sprites are stored turned by 90 degrees (column-major, like wall textures); show them upright
        b.RotateFlip(ImageTools.DisplayOrientation);
        b.MakeTransparent(Color.White);
        return b;
    }

    /// <summary>Wall, door and next-level-door textures are stored turned by 90 degrees, like sprites (floors/ceilings are not).</summary>
    public static bool IsWallTexture(string name) =>
        name.StartsWith("tex") || name.StartsWith("doortex") || name == "specialdoor";

    public static Bitmap LoadWallBitmap(Workspace ws, string name)
    {
        var b = LoadWorkBitmap(ws, name);
        b?.RotateFlip(ImageTools.DisplayOrientation);
        return b;
    }

    /// <summary>Turns a stored BMP: used to convert an upright picture into the engine's stored orientation.</summary>
    public static byte[] RotateBmp(byte[] bmp, RotateFlipType how)
    {
        using var ms = new MemoryStream(bmp);
        using var img = new Bitmap(ms);
        img.RotateFlip(how);
        using var o = new MemoryStream();
        img.Save(o, ImageFormat.Bmp);
        return o.ToArray();
    }

    private static bool ColorsClose(Color a, Color b, int tol) =>
        Math.Abs(a.R - b.R) <= tol && Math.Abs(a.G - b.G) <= tol && Math.Abs(a.B - b.B) <= tol;

    /// <summary>
    /// Whether the picture has any pixel that isn't fully opaque. GDI+ decodes most PNGs as
    /// Format32bppArgb even when every pixel is opaque, so checking <see cref="Image.IsAlphaPixelFormat"/>
    /// alone (the pixel *format*) would treat nearly every imported PNG as "has transparency" and skip
    /// corner-key detection for the single most common import format.
    /// </summary>
    private static bool HasRealTransparency(Bitmap src)
    {
        if (!Image.IsAlphaPixelFormat(src.PixelFormat)) return false;
        var rect = new Rectangle(0, 0, src.Width, src.Height);
        var bd = src.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
        try
        {
            var row = new byte[src.Width * 4];
            for (int y = 0; y < src.Height; y++)
            {
                System.Runtime.InteropServices.Marshal.Copy(bd.Scan0 + y * bd.Stride, row, 0, row.Length);
                for (int x = 0; x < src.Width; x++)
                    if (row[x * 4 + 3] != 255) return true;
            }
            return false;
        }
        finally { src.UnlockBits(bd); }
    }

    /// <summary>
    /// Converts any image the user picks (BMP/PNG/JPG/GIF) to a 24-bit BMP of the given size.
    /// Transparent PNG pixels become white, which is the engine's transparent colour.
    /// If the picture has no alpha and <paramref name="keyOutCorner"/> is set, the background is auto-detected
    /// the way FUN_00422096 does it: sample the four corners of the *resized* picture -- (1,1), (w-1,1),
    /// (1,h-1), (w-1,h-1), one pixel in from the top-left corner but flush on the other three -- and only if
    /// all four agree is that colour keyed out to white. Sampling the corner from the original (pre-resize)
    /// picture, as an earlier version of this method did, almost never matches after a bicubic resize changes
    /// the exact corner pixel, so keying silently never fired.
    /// </summary>
    public static byte[] ConvertToBmp(string path, int w, int h, bool keyOutCorner)
    {
        using var src = LoadAny(path);
        bool hasAlpha = HasRealTransparency(src);
        using var dst = new Bitmap(w, h, PixelFormat.Format24bppRgb);
        using (var g = Graphics.FromImage(dst))
        {
            g.Clear(Color.White);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.DrawImage(src, new Rectangle(0, 0, w, h));
        }
        if (!hasAlpha && keyOutCorner && w > 1 && h > 1)
        {
            // Tolerance, not exact equality: unlike the original's resizer, GDI+'s HighQualityBicubic can
            // leave a few units of ringing between corners of an otherwise perfectly uniform background
            // (observed up to ~30/255 on one channel), and the same ringing would otherwise leave a thin
            // untouched fringe around the subject instead of a clean key.
            const int tol = 48;
            Color c00 = dst.GetPixel(1, 1), c10 = dst.GetPixel(w - 1, 1);
            Color c01 = dst.GetPixel(1, h - 1), c11 = dst.GetPixel(w - 1, h - 1);
            if (ColorsClose(c00, c10, tol) && ColorsClose(c00, c01, tol) && ColorsClose(c00, c11, tol))
            {
                for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                        if (ColorsClose(dst.GetPixel(x, y), c00, tol)) dst.SetPixel(x, y, Color.White);
            }
        }
        using var ms = new MemoryStream();
        dst.Save(ms, ImageFormat.Bmp);
        return ms.ToArray();
    }
}
