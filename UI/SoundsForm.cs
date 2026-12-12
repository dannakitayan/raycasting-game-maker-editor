using RaycastingGameMaker.Core;

namespace RaycastingGameMaker.UI;

/// <summary>
/// "Import Sounds", rebuilt from the original dialog: one drop-down with all 70 sounds, a "Load Sound ..." button for the
/// selected one, the "use Midi Music in Levels" check box (stored in all 10 bytes of "MidiSettings") and "close".
/// WAV files are copied as they are; MIDI files must be smaller than 120 kB.
/// </summary>
public sealed partial class SoundsForm : ThemedForm
{
    private const int MaxMidiBytes = 120000;

    /// <summary>Entries in the order of the original list, with the work file each one replaces.</summary>
    public static readonly (string Label, string File)[] Entries = BuildEntries();

    private readonly Workspace _ws;

    private static (string, string)[] BuildEntries()
    {
        var l = new List<(string, string)> { ("Player Walk", "footstepsound") };
        for (int i = 1; i <= 6; i++) l.Add(($"Weapon {i}", $"weapon{i}sound"));
        for (int i = 1; i <= 6; i++) l.Add(($"Impact Weapon {i}", $"impact{i}sound"));
        l.AddRange(new (string, string)[]
        {
            ("Sirene", "sirenesound"), ("DoorOpen", "dooropensound"), ("DoorClose", "doorclosesound"),
            ("Next Level", "nextlevelsound"), ("Game Finished", "gamefinishedsound"), ("Menu Music", "menumusic"),
            ("Health found", "healthfoundsound"), ("Weapon found", "weaponfoundsound"), ("Ammo found", "ammofoundsound"),
            ("Treasure found", "treasurefoundsound"), ("Reload", "reloadsound"), ("Key found", "keyfoundsound"),
        });
        for (int i = 1; i <= 5; i++) l.Add(($"Enemy {i} Hey", $"enemy{i}heysound"));
        for (int i = 1; i <= 5; i++) l.Add(($"Enemy {i} shoot", $"enemy{i}shootsound"));
        for (int i = 1; i <= 5; i++) l.Add(($"Enemy {i} die", $"enemy{i}diesound"));
        for (int i = 1; i <= 10; i++) l.Add(($"Sprite {i} Destroy", $"spr{i}destroysound"));
        for (int i = 1; i <= 20; i++) l.Add(($"Level{i} MidiSound", $"midilvl{i}"));
        return l.ToArray();
    }

    /// <summary>Used by the Visual Studio form designer only; the real window always needs a Workspace.</summary>
    public SoundsForm() => InitializeComponent();

    public SoundsForm(Workspace ws) : this()
    {
        _ws = ws;
        foreach (var (label, _) in Entries) _list.Items.Add(label);
        _list.SelectedIndexChanged += (_, _) => UpdateButton();
        _load.Click += (_, _) => LoadSelected();

        // MidiSettings: the check box state repeated in 10 bytes; the first one is read back
        _midi.Checked = _ws.Exists("MidiSettings") && _ws.Read("MidiSettings") is { Length: > 0 } d && d[0] != 0;
        FormClosing += (_, _) => SaveMidiFlag();
    }

    private void UpdateButton()
    {
        int i = _list.SelectedIndex;
        _load.Enabled = i >= 0;
        _load.Text = i >= 0 ? "Load Sound " + Entries[i].Label : "Load Sound";
    }

    private void LoadSelected()
    {
        int i = _list.SelectedIndex;
        if (i < 0) return;
        bool isMidi = Entries[i].File.StartsWith("midilvl");
        using var ofd = new OpenFileDialog
        {
            Title = "import a sound file",
            Filter = isMidi ? "Midi (*.mid)|*.mid" : "Wave (*.wav)|*.wav",
        };
        if (ofd.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            var data = File.ReadAllBytes(ofd.FileName);
            if (isMidi)
            {
                if (data.Length > MaxMidiBytes)
                {
                    MessageBox.Show(this, "Filesize must be < 120kB", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (data.Length < 14 || System.Text.Encoding.ASCII.GetString(data, 0, 4) != "MThd")
                    throw new InvalidDataException("This is not a MIDI file.");
            }
            else if (data.Length < 44 || System.Text.Encoding.ASCII.GetString(data, 0, 4) != "RIFF" ||
                     System.Text.Encoding.ASCII.GetString(data, 8, 4) != "WAVE")
                throw new InvalidDataException("This is not a WAV file.");
            _ws.Write(Entries[i].File, data);
        }
        catch (Exception ex) { MessageBox.Show(this, ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void SaveMidiFlag() => _ws.Write("MidiSettings", Enumerable.Repeat((byte)(_midi.Checked ? 1 : 0), 10).ToArray());
}
