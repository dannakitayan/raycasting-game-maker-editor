using RaycastingGameMaker.Core;
using RaycastingGameMaker.UI;

namespace RaycastingGameMaker;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        if (args.Length > 0 && args[0] == "--selftest")
        {
            AttachConsole(-1);
            return SelfTest.Run(args);
        }

        // debugging aid: RaycastingGameMaker.exe --design-check
        // Exercises exactly what the Visual Studio WinForms designer does to show a form: calls its
        // parameterless constructor via reflection. Catches the same failures the designer would hit
        // (e.g. an abstract or otherwise non-instantiable base class) without needing Visual Studio itself.
        if (args.Length > 0 && args[0] == "--design-check")
        {
            AttachConsole(-1);
            int fails = 0;
            foreach (var t in typeof(Program).Assembly.GetTypes())
            {
                if (!typeof(Form).IsAssignableFrom(t) || t.IsAbstract) continue;
                var ctor = t.GetConstructor(Type.EmptyTypes);
                if (ctor == null) { Console.WriteLine($"[skip] {t.Name}: no parameterless constructor (designer can't load it either)"); continue; }
                try
                {
                    using var f = (Form)ctor.Invoke(null);
                    Console.WriteLine($"[ok]   {t.Name}");
                }
                catch (Exception ex)
                {
                    fails++;
                    Console.WriteLine($"[FAIL] {t.Name}: {ex.InnerException?.Message ?? ex.Message}");
                }
            }
            Console.WriteLine(fails == 0 ? "ALL OK" : $"{fails} FAILED");
            return fails == 0 ? 0 : 1;
        }

        // debugging aid: RaycastingGameMaker.exe --import-wall <workspace> <n> <src.png>
        // Exercises exactly what WallTexturesForm.ImportWall does (ConvertToBmp + RotateBmp into "texN"),
        // without needing to drive the OpenFileDialog, so an imported texture's on-disk orientation can
        // be checked against what the engine renders.
        if (args.Length >= 4 && args[0] == "--import-wall")
        {
            AttachConsole(-1);
            var w = new Workspace(args[1]);
            int n = int.Parse(args[2]);
            var bmp = Core.ImageTools.ConvertToBmp(args[3], 64, 64, false);
            w.Write("tex" + n, Core.ImageTools.RotateBmp(bmp, Core.ImageTools.StoredOrientation));
            Console.WriteLine($"wrote tex{n} from {args[3]}");
            return 0;
        }

        // RaycastingGameMaker.exe --migrate-orientation <workspace>
        // One-time fix-up for a workspace whose wall/sprite/etc. textures were imported by a build before
        // the orientation fix (plain self-inverse transpose): re-encodes every such file with the current
        // storage convention so both the editor's own preview and the real engine show them upright.
        if (args.Length >= 2 && args[0] == "--migrate-orientation")
        {
            AttachConsole(-1);
            var w = new Workspace(args[1]);
            int n = Core.ImageTools.MigrateOrientation(w);
            Console.WriteLine($"migrated {n} file(s) in {args[1]}");
            return 0;
        }

        ApplicationConfiguration.Initialize();

        // debugging aid: RaycastingGameMaker.exe --dialog-shot walls out.png  (renders a dialog to a PNG and exits)
        if (args.Length >= 3 && args[0] == "--dialog-shot")
        {
            var w = Workspace.Locate(AppContext.BaseDirectory);
            using Form f = args[1] switch
            {
                "mainform" => new MainForm(w),
                "walls" => new WallTexturesForm(w),
                "doors" => new DoorTexturesForm(w),
                "floor" => new FloorCeilingForm(w),
                "enemies" => new EnemyAnimationsForm(w),
                "enemysettings" => new EnemySettingsForm(w),
                "settings" => new GameSettingsForm(w),
                "sprites" => new SpritesForm(w),
                "password" => new PasswordForm(w),
                "weapons" => new WeaponsForm(w),
                "ammohealth" => new AmmoHealthForm(w),
                "treasures" => new TreasuresForm(w),
                "sounds" => new SoundsForm(w),
                "replace" => new ReplaceWallsForm(new Core.Level()),
                "about" => new AboutForm(),
                "loadlevel" => new LevelNumberForm("Load Level", "Load Level (max. 20)", "load", 1),
                "infotext" => new InfoTextForm(w),
                _ => throw new ArgumentException("unknown dialog " + args[1]),
            };
            f.Show(); Application.DoEvents();
            using var bmp = new Bitmap(f.Width, f.Height);
            using (var g = Graphics.FromImage(bmp))
            {
                var dc = g.GetHdc();
                PrintWindow(f.Handle, dc, 2); // real rendering (DrawToBitmap orders overlapping controls differently)
                g.ReleaseHdc(dc);
            }
            bmp.Save(args[2]);
            return 0;
        }

        // debugging aid: RaycastingGameMaker.exe --design-shot <TypeName> out.png
        // Renders a form using its PARAMETERLESS constructor - exactly what the Visual Studio designer
        // instantiates to draw the design surface - so a dialog-shot-vs-design-shot diff shows whether
        // something only looks wrong at design time (no workspace, no loaded icons) versus for real.
        if (args.Length >= 3 && args[0] == "--design-shot")
        {
            var t = typeof(Program).Assembly.GetType("RaycastingGameMaker.UI." + args[1])
                ?? throw new ArgumentException("unknown type " + args[1]);
            using var f = (Form)Activator.CreateInstance(t)!;
            f.Show(); Application.DoEvents();
            using var bmp2 = new Bitmap(f.Width, f.Height);
            using (var g = Graphics.FromImage(bmp2))
            {
                var dc = g.GetHdc();
                PrintWindow(f.Handle, dc, 2);
                g.ReleaseHdc(dc);
            }
            bmp2.Save(args[2]);
            return 0;
        }

        // one editor at a time, like the original (mutex "RaycastingGameMaker_v24")
        using var mutex = new Mutex(true, "RaycastingGameMaker_v24_NET", out bool first);
        if (!first) return 0;

        var ws = Workspace.Locate(AppContext.BaseDirectory) ?? Workspace.Locate(Environment.CurrentDirectory);
        if (ws == null)
        {
            using var dlg = new FolderBrowserDialog
            {
                Description = "Select the Raycasting Game Maker folder (the one that contains \"rgmsys\")"
            };
            if (dlg.ShowDialog() != DialogResult.OK) return 1;
            ws = Workspace.Locate(dlg.SelectedPath);
            if (ws == null) { MessageBox.Show("No \"rgmsys\" folder found.", "Error"); return 1; }
        }
        ws.EnsurePassword(out bool newPassword);
        if (newPassword)
            MessageBox.Show("A default GamePak password has been set!\nTo change it got to Menu <Settings>", "Info");

        Application.Run(new MainForm(ws));
        return 0;
    }

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern bool PrintWindow(IntPtr hwnd, IntPtr hdc, uint flags);

    [System.Runtime.InteropServices.DllImport("kernel32.dll")]
    private static extern bool AttachConsole(int pid);
}
