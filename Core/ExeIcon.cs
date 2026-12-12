using System.Runtime.InteropServices;

namespace RaycastingGameMaker.Core;

/// <summary>
/// Puts an .ico into an exe the way the original editor does: all existing resources are dropped, then the icon group
/// (RT_GROUP_ICON id 1) and its images (RT_ICON id 1..n) are written. At most 8 images and 20000 bytes.
/// </summary>
public static class ExeIcon
{
    [DllImport("kernel32.dll", CharSet = CharSet.Ansi, SetLastError = true)]
    private static extern IntPtr BeginUpdateResourceA(string file, bool deleteExisting);
    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool UpdateResourceA(IntPtr h, IntPtr type, IntPtr name, ushort lang, byte[] data, uint size);
    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool EndUpdateResourceA(IntPtr h, bool discard);

    private const int RtIcon = 3, RtGroupIcon = 14;

    public static void Apply(string exePath, string icoPath)
    {
        var ico = File.ReadAllBytes(icoPath);
        if (ico.Length > 20000) throw new InvalidDataException("incompatible icon");
        if (ico.Length < 6 || BitConverter.ToUInt16(ico, 0) != 0 || BitConverter.ToUInt16(ico, 2) != 1)
            throw new InvalidDataException("incompatible icon");
        int count = BitConverter.ToUInt16(ico, 4);
        if (count < 1 || count > 8 || ico.Length < 6 + count * 16) throw new InvalidDataException("incompatible icon");

        // GRPICONDIR: reserved, type, count; then per image the first 12 bytes of its ICONDIRENTRY and a 16-bit resource id
        var grp = new byte[6 + count * 14];
        BitConverter.GetBytes((ushort)1).CopyTo(grp, 2);
        BitConverter.GetBytes((ushort)count).CopyTo(grp, 4);
        for (int i = 0; i < count; i++)
        {
            Array.Copy(ico, 6 + i * 16, grp, 6 + i * 14, 12);
            BitConverter.GetBytes((ushort)(i + 1)).CopyTo(grp, 6 + i * 14 + 12);
        }

        var h = BeginUpdateResourceA(exePath, true);
        if (h == IntPtr.Zero) throw new IOException("cannot update the icon of " + exePath);
        bool ok = UpdateResourceA(h, (IntPtr)RtGroupIcon, (IntPtr)1, 0, grp, (uint)grp.Length);
        for (int i = 0; ok && i < count; i++)
        {
            uint size = BitConverter.ToUInt32(ico, 6 + i * 16 + 8), offset = BitConverter.ToUInt32(ico, 6 + i * 16 + 12);
            if (offset + size > ico.Length) { ok = false; break; }
            var img = new byte[size];
            Array.Copy(ico, offset, img, 0, size);
            ok = UpdateResourceA(h, (IntPtr)RtIcon, (IntPtr)(i + 1), 0, img, size);
        }
        if (!EndUpdateResourceA(h, !ok) || !ok) throw new IOException("cannot update the icon of " + exePath);
    }
}
