using RaycastingGameMaker.Core;

namespace RaycastingGameMaker.UI;

/// <summary>
/// "Replace Walls" (menu Tools - Exchange walls): replace one wall by another everywhere, fill the empty cells with a
/// wall, or fill the border. Wall numbers are 1..40, 0 means "no wall" (erase). Out-of-range input is clamped like in
/// the original (above 40 -> 40, below 1 -> 0).
/// </summary>
public sealed partial class ReplaceWallsForm : ThemedForm
{
    private Core.Level _lv;
    public bool Changed { get; private set; }

    /// <summary>Used by the Visual Studio form designer only; the real window always needs a Level.</summary>
    public ReplaceWallsForm() => InitializeComponent();

    public ReplaceWallsForm(Core.Level lv) : this()
    {
        _lv = lv;
        replaceButton.Click += (_, _) => Replace();
        fillButton.Click += (_, _) => FillWorld();
        fillBorderButton.Click += (_, _) => FillBorder();
    }

    /// <summary>Tile value for a typed wall number: 0 = empty, 1..40 -> 2..41.</summary>
    private static int Value(TextBox t)
    {
        int.TryParse(t.Text, out int n);
        n = Math.Min(n, 40);
        if (n < 1) return 0;
        return n + 1;
    }

    private void Replace()
    {
        int a = Value(_from), b = Value(_to);
        for (int y = 0; y < Core.Level.Size; y++)
            for (int x = 0; x < Core.Level.Size; x++)
                if (_lv.Value(x, y) == a) { _lv.SetValue(x, y, b); Changed = true; }
    }

    private void FillWorld()
    {
        int v = Value(_fill);
        for (int y = 0; y < Core.Level.Size; y++)
            for (int x = 0; x < Core.Level.Size; x++)
                if (_lv.Value(x, y) == 0) { _lv.SetValue(x, y, v); Changed = true; }
    }

    private void FillBorder()
    {
        int v = Value(_border);
        for (int i = 0; i < Core.Level.Size; i++)
        {
            _lv.SetValue(i, 0, v); _lv.SetValue(i, Core.Level.Size - 1, v);
            _lv.SetValue(0, i, v); _lv.SetValue(Core.Level.Size - 1, i, v);
        }
        Changed = true;
    }
}
