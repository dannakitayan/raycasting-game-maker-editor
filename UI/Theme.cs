using System.Runtime.InteropServices;

namespace RaycastingGameMaker.UI;

/// <summary>
/// Dark theme applied to every dialog (<see cref="ThemedForm"/>, below). Deliberately leaves two things
/// alone: the white backdrop behind sprite/wall thumbnails (<see cref="IconButton.Compose"/>) -- that white
/// IS the engine's transparent colour key, not a light-theme leftover -- and <see cref="MapView.EmptyColor"/>,
/// the original editor's own blue-violet for an empty map cell.
/// </summary>
public static class Theme
{
    public static readonly Color Background = Color.FromArgb(32, 32, 35);
    public static readonly Color PanelColor = Color.FromArgb(45, 45, 48);
    public static readonly Color FieldBack = Color.FromArgb(53, 53, 56);
    public static readonly Color Text = Color.FromArgb(225, 225, 225);
    public static readonly Color Border = Color.FromArgb(95, 95, 100);
    public static readonly Color BorderLight = Color.FromArgb(70, 70, 74);

    public static void Apply(Control root)
    {
        if (root is Form f) EnableDarkTitleBar(f);
        root.BackColor = Background;
        root.ForeColor = Text;
        EnableDarkScrollBar(root);
        ApplyRecursive(root);
    }

    private static void ApplyRecursive(Control parent)
    {
        foreach (Control c in parent.Controls)
        {
            switch (c)
            {
                case RaisedButton: break; // keeps its own retro bevel look (reads fine over a dark page)
                case TextBox tb: tb.BackColor = FieldBack; tb.ForeColor = Text; tb.BorderStyle = BorderStyle.FixedSingle; break;
                case ComboBox cb: cb.BackColor = FieldBack; cb.ForeColor = Text; break;
                case ListBox lb: lb.BackColor = FieldBack; lb.ForeColor = Text; break;
                case MenuStrip ms: ApplyMenuStrip(ms); break;
                case Button btn:
                    btn.BackColor = PanelColor; btn.ForeColor = Text; btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderColor = Border;
                    break;
                case TileToggle tt: tt.BackColor = Background; break;
                case FrameBox fb: fb.ForeColor = Text; break;
                case GroupBox or Panel: c.BackColor = Background; c.ForeColor = Text; break;
                case CheckBox or RadioButton or Label: c.ForeColor = Text; break;
            }
            EnableDarkScrollBar(c); // harmless no-op on controls without a scrollbar
            if (c.HasChildren) ApplyRecursive(c);
        }
    }

    /// <summary>MenuStrip/ToolStripMenuItem ignore BackColor/ForeColor -- they paint through a Renderer and a
    /// ColorTable instead, and each item's own ForeColor has to be set recursively (including every submenu,
    /// since those are separate drop-down controls, not children of the top strip).</summary>
    private static void ApplyMenuStrip(MenuStrip ms)
    {
        ms.Renderer = new ToolStripProfessionalRenderer(new DarkMenuColors());
        ApplyMenuItems(ms.Items);
    }

    private static void ApplyMenuItems(ToolStripItemCollection items)
    {
        foreach (ToolStripItem item in items)
        {
            item.ForeColor = Text;
            if (item is ToolStripMenuItem { DropDown: ToolStripDropDownMenu dd } mi)
            {
                dd.BackColor = PanelColor;
                dd.Renderer = new ToolStripProfessionalRenderer(new DarkMenuColors());
                ApplyMenuItems(mi.DropDownItems);
            }
        }
    }

    private sealed class DarkMenuColors : ProfessionalColorTable
    {
        public override Color MenuStripGradientBegin => PanelColor;
        public override Color MenuStripGradientEnd => PanelColor;
        public override Color ToolStripDropDownBackground => PanelColor;
        public override Color ImageMarginGradientBegin => PanelColor;
        public override Color ImageMarginGradientMiddle => PanelColor;
        public override Color ImageMarginGradientEnd => PanelColor;
        public override Color MenuBorder => Border;
        public override Color MenuItemBorder => Border;
        public override Color MenuItemSelected => FieldBack;
        public override Color MenuItemSelectedGradientBegin => FieldBack;
        public override Color MenuItemSelectedGradientEnd => FieldBack;
        public override Color MenuItemPressedGradientBegin => FieldBack;
        public override Color MenuItemPressedGradientEnd => FieldBack;
        public override Color SeparatorDark => Border;
        public override Color SeparatorLight => BorderLight;
    }

    [DllImport("dwmapi.dll", PreserveSig = true)]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);
    private const int DwmwaUseImmersiveDarkMode = 20;

    /// <summary>Best-effort: makes the window's own title bar dark on Windows 10 2004+/11. A no-op (ignored
    /// HRESULT) on anything older, same as the original editor silently doing without theming there too.</summary>
    private static void EnableDarkTitleBar(Form f)
    {
        void Set() { int v = 1; try { DwmSetWindowAttribute(f.Handle, DwmwaUseImmersiveDarkMode, ref v, sizeof(int)); } catch { /* unsupported OS */ } }
        if (f.IsHandleCreated) Set(); else f.HandleCreated += (_, _) => Set();
    }

    [DllImport("uxtheme.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
    private static extern int SetWindowTheme(IntPtr hwnd, string subAppName, string subIdList);

    /// <summary>
    /// A plain WinForms scrollbar (the Panel.AutoScroll one included) is a non-client part of the control's
    /// own window and ignores BackColor entirely -- it only goes dark if the control's native window is told
    /// to use the "DarkMode_Explorer" visual style, which Windows then reskins automatically (Win10 1809+/11).
    /// Harmless to call on a control that never gets a scrollbar.
    /// </summary>
    private static void EnableDarkScrollBar(Control c)
    {
        void Set() { try { SetWindowTheme(c.Handle, "DarkMode_Explorer", null); } catch { /* unsupported OS */ } }
        if (c.IsHandleCreated) Set(); else c.HandleCreated += (_, _) => Set();
    }
}

/// <summary>Every dialog in the editor derives from this instead of <see cref="Form"/> so the dark theme is
/// applied automatically (once, after every control has been added) without repeating the call everywhere.</summary>
public class ThemedForm : Form
{
    protected override void OnLoad(EventArgs e)
    {
        Theme.Apply(this);
        base.OnLoad(e);
    }
}
