using System.Text;

namespace RaycastingGameMaker.Core;

/// <summary>
/// game.pak container: a sequence of blocks "u32 unpackedSize, u32 packedSize, data".
/// If packedSize == unpackedSize the data is stored as is, otherwise it is a JC stream.
/// The editor always writes stored blocks (the runtime accepts both).
/// </summary>
public static class Pak
{
    /// <summary>Block 0: password encoded as one int per character.</summary>
    public static byte[] EncodePassword(string pw)
    {
        var data = new byte[pw.Length * 4];
        for (int i = 0; i < pw.Length; i++)
            BitConverter.GetBytes(pw[i] * 0x1000 + i + 0x86).CopyTo(data, i * 4);
        return data;
    }

    public static string DecodePassword(byte[] block0)
    {
        var sb = new StringBuilder();
        for (int i = 0; i + 4 <= block0.Length; i += 4)
        {
            int v = BitConverter.ToInt32(block0, i);
            sb.Append((char)((v - (i / 4) - 0x86) / 0x1000));
        }
        return sb.ToString();
    }

    public static void Write(string path, string password, Func<string, byte[]> readWorkFile)
    {
        using var fs = new FileStream(path, FileMode.Create, FileAccess.Write);
        WriteBlock(fs, EncodePassword(password));
        foreach (var name in PakLayout.Names)
            WriteBlock(fs, readWorkFile(name));
    }

    private static void WriteBlock(Stream s, byte[] data)
    {
        s.Write(BitConverter.GetBytes((uint)data.Length));
        s.Write(BitConverter.GetBytes((uint)data.Length));
        s.Write(data);
    }

    public static List<byte[]> Read(string path)
    {
        var all = File.ReadAllBytes(path);
        var blocks = new List<byte[]>();
        int p = 0;
        while (p + 8 <= all.Length)
        {
            uint unpacked = BitConverter.ToUInt32(all, p);
            uint packed = BitConverter.ToUInt32(all, p + 4);
            p += 8;
            if (p + packed > all.Length) throw new InvalidDataException("game.pak is truncated");
            var raw = new byte[packed];
            Array.Copy(all, p, raw, 0, packed);
            p += (int)packed;
            blocks.Add(packed == unpacked ? raw : Jc.Unpack(raw, (int)unpacked));
        }
        return blocks;
    }
}

/// <summary>JC (JCALG1-style) decompressor, ported from the engine's FUN_00439cc4 (see Source/jc.c).</summary>
public static class Jc
{
    private sealed class BitReader
    {
        private readonly byte[] _d; private int _p; private uint _reg = 0x80000000u;
        public bool Overrun;
        public BitReader(byte[] d, int start) { _d = d; _p = start; }

        public uint Bit()
        {
            uint c = _reg >> 31;
            _reg <<= 1;
            if (_reg == 0)
            {
                uint w = 0;
                if (_p + 4 <= _d.Length) w = BitConverter.ToUInt32(_d, _p); else Overrun = true;
                _p += 4;
                c = w >> 31;
                _reg = (w << 1) | 1;
            }
            return c;
        }
        public uint Bits(int n) { uint v = 0; while (n-- > 0) v = (v << 1) | Bit(); return v; }
        public uint Gamma() { uint v = 1; do { v = v * 2 + Bit(); } while (Bit() != 0); return v; }
    }

    public static byte[] Unpack(byte[] src, int expected)
    {
        if (src.Length < 10 || src[0] != (byte)'J' || src[1] != (byte)'C')
            throw new InvalidDataException("not a JC stream");
        uint usize = BitConverter.ToUInt32(src, 2);
        var dst = new byte[usize];
        var b = new BitReader(src, 10);
        int o = 0, lit_bits = 8, off_bits = 8;
        byte lit_base = 0;
        uint last_off = 1;

        for (; ; )
        {
            if (b.Overrun || o > usize) throw new InvalidDataException("corrupt JC stream");
            if (b.Bit() != 0)
            {
                byte v = (byte)b.Bits(lit_bits);
                if (o >= usize) throw new InvalidDataException("corrupt JC stream");
                dst[o++] = (byte)(v + lit_base);
                continue;
            }
            uint off, len;
            if (b.Bit() != 0)
            {
                uint g = b.Gamma();
                if (g == 2) { off = last_off; len = b.Gamma(); }
                else
                {
                    off = b.Bits(off_bits) | ((g - 3) << off_bits);
                    len = b.Gamma();
                    if (off >= 0x10000) len += 3;
                    else if (off >= 0x37ff) len += 2;
                    else if (off >= 0x27f) len += 1;
                    else if (off > 0x7f) len += 0;
                    else len += 4;
                    last_off = off;
                }
            }
            else if (b.Bit() != 0)
            {
                uint v = b.Bits(4);
                if (v == 0)
                {
                    if (b.Bit() != 0)
                    {
                        do
                        {
                            if (o + 256 > usize) throw new InvalidDataException("corrupt JC stream");
                            for (int i = 0; i < 256; i++) dst[o++] = (byte)b.Bits(8);
                        } while (b.Bit() != 0);
                    }
                    else
                    {
                        lit_bits = (int)b.Bits(1) + 7;
                        lit_base = 0;
                        if (lit_bits != 8) lit_base = (byte)b.Bits(8);
                    }
                    continue;
                }
                if (v == 1)
                {
                    if (o >= usize) throw new InvalidDataException("corrupt JC stream");
                    dst[o++] = 0;
                    continue;
                }
                off = v - 1; len = 1;
            }
            else
            {
                off = b.Bits(7);
                uint l = b.Bits(2);
                if (off == 0)
                {
                    if (l == 0) break;
                    off_bits = (int)b.Bits((int)l + 3);
                    continue;
                }
                len = l + 2;
                last_off = off;
            }
            if (off == 0 || o < off || o + len > usize) throw new InvalidDataException("corrupt JC stream");
            int s = o - (int)off;
            while (len-- > 0) dst[o++] = dst[s++];
        }
        if (o != usize) throw new InvalidDataException("JC size mismatch");
        return dst;
    }
}
