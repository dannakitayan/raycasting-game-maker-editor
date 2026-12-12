using System.Text;

namespace RaycastingGameMaker.Core;

/// <summary>
/// The editor's working set: the "rgmsys" folder next to the editor holds every resource and
/// setting of the game being made, one extension-less file per item (BMP/WAV/MIDI/text/binary).
/// </summary>
public sealed class Workspace
{
    public string Root { get; }
    public string SysDir => Path.Combine(Root, "rgmsys");
    public string GameBitmapsDir => Path.Combine(Root, "GameBitmaps");
    public string HelpFile => Path.Combine(Root, "Help", "RGMHelp.chm");

    public Workspace(string root) { Root = root; }

    /// <summary>Finds the folder that contains "rgmsys", starting at the exe folder and walking up.</summary>
    public static Workspace Locate(string startDir)
    {
        for (var d = new DirectoryInfo(startDir); d != null; d = d.Parent)
            if (Directory.Exists(Path.Combine(d.FullName, "rgmsys"))) return new Workspace(d.FullName);
        return null;
    }

    public string PathOf(string name) => Path.Combine(SysDir, name);
    public bool Exists(string name) => File.Exists(PathOf(name));
    public byte[] Read(string name) => File.ReadAllBytes(PathOf(name));
    public void Write(string name, byte[] data) => File.WriteAllBytes(PathOf(name), data);
    public string ReadText(string name) => Encoding.Latin1.GetString(Read(name));
    public void WriteText(string name, string text) => Write(name, Encoding.Latin1.GetBytes(text));

    // ---- levels ----
    public static string LevelFile(int n) => "game" + n;
    public Level LoadLevel(int n) => Exists(LevelFile(n)) ? Level.FromBytes(Read(LevelFile(n))) : new Level();
    public void SaveLevel(int n, Level lv) => Write(LevelFile(n), lv.ToBytes());

    // ---- password (pakpassword.txt lives in the editor root, not in rgmsys) ----
    public string PasswordFile => Path.Combine(Root, "pakpassword.txt");

    public string EnsurePassword() => EnsurePassword(out _);

    /// <summary>Reads the password; if the file is missing or shorter than 4 characters a new default one is made.</summary>
    public string EnsurePassword(out bool generated)
    {
        generated = false;
        string pw = File.Exists(PasswordFile) ? File.ReadAllText(PasswordFile, Encoding.Latin1).Trim() : "";
        if (pw.Length < 4)
        {
            // original: 16 random capital letters
            var rnd = new Random();
            var sb = new StringBuilder();
            for (int i = 0; i < 16; i++) sb.Append((char)('A' + rnd.Next(26)));
            pw = sb.ToString();
            File.WriteAllText(PasswordFile, pw, Encoding.Latin1);
            generated = true;
        }
        return pw;
    }

    public void SetPassword(string pw) => File.WriteAllText(PasswordFile, pw, Encoding.Latin1);

    // ---- pak ----
    /// <summary>Names of work files that are missing; empty when the game can be built.</summary>
    public List<string> MissingFiles() =>
        PakLayout.Names.Where(n => !Exists(n)).ToList();

    public void ExportPak(string pakPath)
    {
        var missing = MissingFiles();
        if (missing.Count > 0)
            throw new FileNotFoundException("Files missing: " + string.Join(", ", missing.Take(8)) +
                                            (missing.Count > 8 ? $" (+{missing.Count - 8} more)" : ""));
        Pak.Write(pakPath, EnsurePassword(), Read);
    }

    /// <summary>
    /// Overwrites all work files from a pak. Checks and messages are the original editor's: "game.pak not compatible",
    /// "wrong game.pak password", "wrong game.pak version". Afterwards the GameBitmaps folder is refreshed.
    /// </summary>
    public void ImportPak(string pakPath)
    {
        List<byte[]> blocks;
        try { blocks = Pak.Read(pakPath); }
        catch (Exception) { throw new InvalidDataException("game.pak not compatible"); }
        if (blocks.Count != PakLayout.BlockCount) throw new InvalidDataException("game.pak not compatible");
        if (Pak.DecodePassword(blocks[0]) != EnsurePassword()) throw new InvalidDataException("wrong game.pak password");
        if (Exists("Version") && blocks[1].Length >= 4 && Read("Version").Length >= 4 &&
            BitConverter.ToInt32(blocks[1], 0) != BitConverter.ToInt32(Read("Version"), 0))
            throw new InvalidDataException("wrong game.pak version");
        for (int i = 1; i < blocks.Count; i++) Write(PakLayout.NameOfBlock(i), blocks[i]);
        ExportGameBitmaps();
    }

    /// <summary>
    /// Writes "exe + SDL2 DLLs + game.pak" into a folder (what a finished game consists of).
    /// Sets the icon given by <paramref name="icoPath"/>, or the editor's own default icon when none was chosen.
    /// </summary>
    public void CreateGame(string exePath, string icoPath = null)
    {
        string dir = Path.GetDirectoryName(Path.GetFullPath(exePath));
        ExportPak(Path.Combine(dir, "game.pak"));

        using var rt = typeof(Workspace).Assembly.GetManifestResourceStream("Game.exe")
                       ?? throw new InvalidOperationException("embedded game runtime missing");
        using (var fs = File.Create(exePath)) rt.CopyTo(fs);

        CopyEmbedded("SDL2.dll", Path.Combine(dir, "SDL2.dll"));
        CopyEmbedded("SDL2_mixer.dll", Path.Combine(dir, "SDL2_mixer.dll"));

        if (!string.IsNullOrEmpty(icoPath)) { ExeIcon.Apply(exePath, icoPath); return; }

        using var ico = typeof(Workspace).Assembly.GetManifestResourceStream("icon.ico");
        if (ico == null) return;
        string tmp = Path.GetTempFileName();
        try
        {
            using (var fs = File.Create(tmp)) ico.CopyTo(fs);
            ExeIcon.Apply(exePath, tmp);
        }
        finally { File.Delete(tmp); }
    }

    private static void CopyEmbedded(string logicalName, string destPath)
    {
        using var s = typeof(Workspace).Assembly.GetManifestResourceStream(logicalName)
                      ?? throw new InvalidOperationException($"embedded {logicalName} missing");
        using var fs = File.Create(destPath);
        s.CopyTo(fs);
    }

    /// <summary>(work file, GameBitmaps file name): the bitmaps that can be edited outside the editor.</summary>
    public static readonly (string Work, string File)[] GameBitmapNames = BuildGameBitmapNames();

    private static (string, string)[] BuildGameBitmapNames()
    {
        var l = new List<(string, string)>();
        for (int i = 1; i <= 6; i++) { l.Add(($"bullet{i}", $"Bullet{i}.bmp")); l.Add(($"bulletexplode{i}", $"BulletExplode{i}.bmp")); }
        l.AddRange(new (string, string)[]
        {
            ("entering_next_level", "entering_next_level.bmp"), ("finished", "finished.bmp"), ("guncenter", "GunCenter.bmp"),
            ("helpscreen", "HelpScreen.bmp"), ("introscreen", "IntroScreen.bmp"), ("keypicture", "keypicture.bmp"),
            ("mask", "mask.bmp"), ("menu1", "menu1.bmp"), ("menu2", "menu2.bmp"), ("menu3", "menu3.bmp"),
            ("menubutton", "menubutton.bmp"), ("numbers", "numbers.bmp"), ("scorenums", "ScoreNums.bmp"),
            ("menu4", "SoundScreen.bmp"), ("volumebutton", "VolumeButton.bmp"),
        });
        for (int w = 1; w <= 6; w++) for (int f = 1; f <= 5; f++) l.Add(($"weapon{w}bitmap{f}", $"weapon{w}_{f}.bmp"));
        for (int i = 1; i <= 5; i++) { l.Add(($"EneBullet{i}", $"EneBullet{i}.bmp")); l.Add(($"EneBullet{i}Ex", $"EneBullet{i}Ex.bmp")); }
        return l.ToArray();
    }

    /// <summary>Copies the editable bitmaps from the work folder into GameBitmaps (done after a pak import).</summary>
    public void ExportGameBitmaps()
    {
        Directory.CreateDirectory(GameBitmapsDir);
        foreach (var (work, file) in GameBitmapNames)
            if (Exists(work)) File.WriteAllBytes(Path.Combine(GameBitmapsDir, file), Read(work));
    }

    /// <summary>
    /// "Import GameBitmaps": every listed bitmap must exist in GameBitmaps with the size of the one it replaces.
    /// Returns the first offender ("... is missing or has the wrong size") or null after importing all of them.
    /// </summary>
    public string ImportGameBitmaps(Action<int, int> progress = null)
    {
        var data = new List<(string work, byte[] bytes)>();
        foreach (var (work, file) in GameBitmapNames)
        {
            string path = Path.Combine(GameBitmapsDir, file);
            byte[] bytes = File.Exists(path) ? File.ReadAllBytes(path) : null;
            bool ok = ImageTools.TryBmpSize(bytes, out int w, out int h);
            if (ok && Exists(work) && ImageTools.TryBmpSize(Read(work), out int ow, out int oh))
                ok = work == "helpscreen" ? (w == 320 && h >= 200 && h <= 1000) : (w == ow && h == oh);
            if (!ok) return file + " is missing or has the wrong size";
            data.Add((work, bytes));
        }
        for (int i = 0; i < data.Count; i++) { Write(data[i].work, data[i].bytes); progress?.Invoke(i + 1, data.Count); }
        return null;
    }
}
