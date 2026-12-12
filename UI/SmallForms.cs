using System.Runtime.InteropServices;
using RaycastingGameMaker.Core;

namespace RaycastingGameMaker.UI;

/// <summary>
/// The tiny "Load Level" / "Save Level" window: a caption "(max. 20)", the level number (1..20, starts with the
/// current one) and two buttons. Window 170 x 129 and the control positions are the original ones.
/// </summary>
public sealed partial class LevelNumberForm : ThemedForm
{
    public int Level { get; private set; }

    /// <summary>Used by the Visual Studio form designer only.</summary>
    public LevelNumberForm() => InitializeComponent();

    public LevelNumberForm(string title, string caption, string okText, int current) : this()
    {
        Text = title;
        label1.Text = caption;
        _num.Text = current.ToString();
        ok.Text = okText;
        ok.Click += (_, _) =>
        {
            // like the original: anything but 1..20 simply keeps the window open
            if (int.TryParse(_num.Text, out int n) && n >= 1 && n <= 20) { Level = n; DialogResult = DialogResult.OK; }
            else _num.Focus();
        };
        Shown += (_, _) => { _num.SelectAll(); _num.Focus(); };
    }
}

/// <summary>The "Info" window: just the program's picture (280 x 174, embedded PNG of the original); any key or click closes it.</summary>
public sealed partial class AboutForm : ThemedForm
{
    public AboutForm()
    {
        InitializeComponent();
        using var s = typeof(AboutForm).Assembly.GetManifestResourceStream("about.png");
        if (s != null) pic.Image = new Bitmap(s);
        pic.Click += (_, _) => Close();
        KeyPreview = true;
        KeyDown += (_, _) => Close();
    }
}

/// <summary>"Define Info Text": the text of the game's info menu (empty text = no info menu). Stored in "InfoText" ("empty" when blank).</summary>
public sealed partial class InfoTextForm : ThemedForm
{
    private readonly Workspace _ws;

    /// <summary>Used by the Visual Studio form designer only; the real window always needs a Workspace.</summary>
    public InfoTextForm() => InitializeComponent();

    public InfoTextForm(Workspace ws) : this()
    {
        _ws = ws;
        string cur = ws.Exists("InfoText") ? ws.ReadText("InfoText") : "empty";
        _text.Text = cur == "empty" ? "" : cur;
        ok.Click += (_, _) =>
        {
            _ws.WriteText("InfoText", _text.Text.Length == 0 ? "empty" : _text.Text);
            DialogResult = DialogResult.OK;
        };
    }
}

/// <summary>A small "Importing..." window with a progress bar, shown while GameBitmaps are copied.</summary>
public sealed partial class ImportingForm : ThemedForm
{
    public ImportingForm() => InitializeComponent();

    public void SetProgress(int done, int total)
    {
        _bar.Maximum = Math.Max(1, total);
        _bar.Value = Math.Min(done, _bar.Maximum);
        Application.DoEvents();
    }
}

/// <summary>Turns a picture into a mouse cursor, so the selected tile follows the pointer like in the original editor.</summary>
public static class CursorFactory
{
    [StructLayout(LayoutKind.Sequential)]
    private struct IconInfo { public bool fIcon; public int xHotspot, yHotspot; public IntPtr hbmMask, hbmColor; }
    [DllImport("user32.dll")] private static extern bool GetIconInfo(IntPtr hIcon, out IconInfo info);
    [DllImport("user32.dll")] private static extern IntPtr CreateIconIndirect(ref IconInfo info);
    [DllImport("user32.dll")] private static extern bool DestroyIcon(IntPtr hIcon);
    [DllImport("gdi32.dll")] private static extern bool DeleteObject(IntPtr h);

    public static Cursor FromBitmap(Bitmap bmp, int hotX, int hotY)
    {
        IntPtr icon = bmp.GetHicon();
        try
        {
            GetIconInfo(icon, out var ii);
            ii.fIcon = false; ii.xHotspot = hotX; ii.yHotspot = hotY;
            IntPtr cur = CreateIconIndirect(ref ii);
            DeleteObject(ii.hbmMask); DeleteObject(ii.hbmColor);
            return new Cursor(cur);
        }
        finally { DestroyIcon(icon); }
    }
}
