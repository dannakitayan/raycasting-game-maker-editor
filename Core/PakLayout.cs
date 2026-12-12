namespace RaycastingGameMaker.Core;

/// <summary>
/// Order of the 391 blocks in game.pak and the names of the work files in "rgmsys" that feed them.
/// Recovered from the original editor (FUN_0041687b, "Files missing!" check) and cross-checked
/// against ENGINE_MAP.md (block 265 = tex1, blocks 360..379 = levels, 380 = config.txt, ...).
/// Block 0 is not a file: it holds the encoded pak password.
/// </summary>
public static class PakLayout
{
    public const int BlockCount = 391;
    public const int FirstLevelBlock = 360;

    private static string[] _names;

    /// <summary>Names of blocks 1..390 (index 0 of the returned array is block 1).</summary>
    public static IReadOnlyList<string> Names => _names ??= Build();

    public static string NameOfBlock(int block) => Names[block - 1];

    private static string[] Build()
    {
        var l = new List<string>();
        l.AddRange(new[] { "Version", "Treasuresettings", "wasettings", "MidiSettings" });
        for (int i = 1; i <= 20; i++) l.Add("midilvl" + i);
        l.AddRange(new[] { "spritesettings", "ammohealthsettings", "weaponsettings", "enemysettings",
                           "settings", "InfoText", "gametitle", "cheat" });

        // 50 sounds (blocks 33..82)
        l.Add("menumusic");
        for (int i = 1; i <= 6; i++) l.Add($"impact{i}sound");
        for (int i = 1; i <= 6; i++) l.Add($"weapon{i}sound");
        l.AddRange(new[] { "keyfoundsound", "sirenesound", "nextlevelsound", "gamefinishedsound",
                           "weaponfoundsound", "ammofoundsound", "reloadsound" });
        for (int i = 1; i <= 5; i++) l.Add($"enemy{i}shootsound");
        l.AddRange(new[] { "dooropensound", "doorclosesound", "footstepsound", "healthfoundsound" });
        for (int i = 1; i <= 5; i++) l.Add($"enemy{i}diesound");
        for (int i = 1; i <= 5; i++) l.Add($"enemy{i}heysound");
        for (int i = 1; i <= 10; i++) l.Add($"spr{i}destroysound");
        l.Add("treasurefoundsound");

        // bitmaps (blocks 83..359)
        l.AddRange(new[] { "introscreen", "helpscreen" });
        for (int i = 1; i <= 6; i++) { l.Add("bullet" + i); l.Add("bulletexplode" + i); }
        l.AddRange(new[] { "guncenter", "entering_next_level", "specialdoor" });
        for (int i = 1; i <= 20; i++) l.Add("floortex" + i);
        for (int i = 1; i <= 20; i++) l.Add("ceiltex" + i);
        for (int i = 1; i <= 20; i++) l.Add("doortex" + i);
        l.AddRange(new[] { "numbers", "scorenums", "food", "keypicture", "key", "ammo", "mask" });
        for (int i = 1; i <= 10; i++) l.Add("sprite" + i);
        for (int i = 1; i <= 10; i++) foreach (var c in "bcde") l.Add($"sprite{i}{c}");
        l.AddRange(new[] { "menu1", "menu2", "menu3", "menu4", "volumebutton", "menubutton", "finished" });
        for (int i = 1; i <= 6; i++) l.Add($"weapon{i}sprite");
        for (int i = 1; i <= 5; i++) l.Add($"treasure{i}sprite");
        for (int w = 1; w <= 6; w++) for (int f = 1; f <= 5; f++) l.Add($"weapon{w}bitmap{f}");
        for (int i = 1; i <= 40; i++) l.Add("tex" + i);
        for (int e = 1; e <= 5; e++)
        {
            for (int f = 1; f <= 4; f++) l.Add($"walk_ene{e}_{f}");
            for (int f = 1; f <= 2; f++) l.Add($"shoot_ene{e}_{f}");
            for (int f = 1; f <= 5; f++) l.Add($"die_ene{e}_{f}");
        }
        for (int i = 1; i <= 20; i++) l.Add("game" + i);
        l.Add("config.txt");
        for (int i = 1; i <= 5; i++) l.Add($"EneBullet{i}");
        for (int i = 1; i <= 5; i++) l.Add($"EneBullet{i}Ex");

        if (l.Count != BlockCount - 1)
            throw new InvalidOperationException($"pak layout has {l.Count + 1} blocks, expected {BlockCount}");
        return l.ToArray();
    }
}
