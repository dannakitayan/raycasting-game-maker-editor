using System.Diagnostics;
using RaycastingGameMaker.Core;

namespace RaycastingGameMaker.UI;

public sealed partial class MainForm : ThemedForm
{
    private readonly Workspace _ws;
    private readonly TileCatalog _tiles;
    private readonly MapView _map = new();
    // Dock = DockStyle.Fill deliberately NOT used here: empirically (confirmed via diagnostics) it resolved
    // to the *entire* body rectangle, ignoring paletteHost's Dock=Left claim entirely (reproduced both with
    // and without _mapHost sent to the back of z-order, so it isn't a z-order issue) - _mapHost ended up
    // overlapping paletteHost's full ~324px width, just hidden underneath the opaque palette, which is the
    // real root cause of the long-standing "map starts at column 10" bug. Bounds are now computed and kept
    // in sync explicitly (see UpdateMapHostBounds), bypassing whatever WinForms' Dock=Fill/Left interaction
    // bug this was.
    private readonly Panel _mapHost = new() { BackColor = Color.FromArgb(30, 30, 30) };
    // Hand-rolled scrollbars instead of Panel.AutoScroll: AutoScroll's native scroll range/position handling
    // repeatedly settled on a non-zero minimum (observed ~10 tiles) regardless of AutoScrollPosition/
    // HorizontalScroll.Value being forced to 0, permanently hiding/unclicking row and column 0. Owning the
    // scrollbars and _map's Location directly removes that whole unreliable layer.
    private readonly HScrollBar _hBar = new() { Dock = DockStyle.Bottom, SmallChange = TileCatalog.TileSize };
    private readonly VScrollBar _vBar = new() { Dock = DockStyle.Right, SmallChange = TileCatalog.TileSize };
    private readonly List<(TileToggle btn, ToolDef def)> _palette = new();
    private readonly ToolTip _tip = new();
    private Point _dragFrom;        // mouse position when a drag-scroll of the map started (no tool selected)
    private Cursor _toolCursor;     // the selected tile as mouse pointer
    private string _iconPath;       // chosen with Game - Icon, put into every game that is created

    private const int PaletteIcon = TileCatalog.TileSize;
    private Core.Level _level = new();
    private int _levelNo = 1;
    private bool _dirty;
    private ToolDef _tool;
    private bool _playerWarned;
    private string _lastGameExe;

    /// <summary>Used by the Visual Studio form designer only; the real window always needs a Workspace.</summary>
    public MainForm()
    {
        InitializeComponent();
        BuildMenu(); // just builds the ToolStripItem tree (closures over _ws aren't invoked until clicked) - safe without a workspace
    }

    public MainForm(Workspace ws) : this()
    {
        _ws = ws;
        _tiles = new TileCatalog(ws);
        try { using var s = typeof(MainForm).Assembly.GetManifestResourceStream("icon.ico"); if (s != null) Icon = new Icon(s); } catch { /* keep the WinForms default */ }

        BuildPalette(); // sets paletteHost's final Width - must happen before UpdateMapHostBounds below reads it

        // _mapHost is a code-only field (its MapView content depends on the workspace), so it is added here
        // rather than in the designer. No Dock=Fill (see field comment for why) - Bounds are computed
        // explicitly and kept in sync on every resize of either panel.
        body.SuspendLayout();
        body.Controls.Add(_mapHost);
        body.ResumeLayout(true);
        void UpdateMapHostBounds() => _mapHost.Bounds = new Rectangle(paletteHost.Right, 0,
            Math.Max(0, body.ClientSize.Width - paletteHost.Right), body.ClientSize.Height);
        UpdateMapHostBounds();
        body.Resize += (_, _) => UpdateMapHostBounds();
        paletteHost.Resize += (_, _) => UpdateMapHostBounds();

        _map.Tiles = _tiles;
        _map.Level = _level;
        _map.CellPainted += OnCellPainted;
        _map.CellHover += (x, y) => { _lblX.Text = $"BlockX: {x + 1}"; _lblY.Text = $"BlockY: {y + 1}"; };
        _map.MouseLeave += (_, _) => { _lblX.Text = "BlockX:"; _lblY.Text = "BlockY:"; };
        _map.MouseUp += (_, e) => { _playerWarned = false; if (e.Button == MouseButtons.Left) _map.Capture = false; };
        // with no tool selected the left mouse button drags the world around, like in the original.
        // Capture keeps MouseMove firing even once the cursor leaves _map's bounds mid-drag (very easy to
        // do when dragging towards the palette on the left) - without it, scrolling just seems to "stop".
        _map.MouseDown += (_, e) => { if (e.Button == MouseButtons.Left && _tool == null) { _dragFrom = e.Location; _map.Capture = true; } };
        _map.MouseMove += (_, e) =>
        {
            if (e.Button != MouseButtons.Left || _tool != null) return;
            var now = e.Location;
            ScrollBy(_dragFrom.X - now.X, _dragFrom.Y - now.Y);
            _dragFrom = now;
        };

        // Scrolling the map: owned directly via _hBar/_vBar instead of Panel.AutoScroll (see field comments).
        _mapHost.Controls.Add(_map);
        _mapHost.Controls.Add(_hBar);
        _mapHost.Controls.Add(_vBar);
        _hBar.BringToFront(); _vBar.BringToFront(); // scrollbars must render above _map, which overlaps them
        void RepositionMap(object sender, EventArgs e) => _map.Location = new Point(-_hBar.Value, -_vBar.Value);
        _hBar.ValueChanged += RepositionMap;
        _vBar.ValueChanged += RepositionMap;
        // any scroll gesture can land on a non-tile-aligned pixel - not just dragging the thumb
        // (ThumbTrack/ThumbPosition), but also clicking the track (LargeIncrement/LargeDecrement), whose
        // step is the viewport width/height and is rarely a multiple of TileSize. Snap every gesture back
        // onto the grid so row/column 0 (or whichever edge is scrolled to) is never cut off.
        void SnapScroll(object sender, ScrollEventArgs e) => e.NewValue = (e.NewValue / TileCatalog.TileSize) * TileCatalog.TileSize;
        _hBar.Scroll += SnapScroll;
        _vBar.Scroll += SnapScroll;
        void UpdateScrollRange()
        {
            int viewW = Math.Max(1, _mapHost.ClientSize.Width - _vBar.Width);
            int viewH = Math.Max(1, _mapHost.ClientSize.Height - _hBar.Height);
            _hBar.Maximum = _map.Width - 1; _hBar.LargeChange = viewW;
            _vBar.Maximum = _map.Height - 1; _vBar.LargeChange = viewH;
            _hBar.Value = ClampScrollValue(_hBar);
            _vBar.Value = ClampScrollValue(_vBar);
        }
        _mapHost.Resize += (_, _) => UpdateScrollRange();

        // mouse wheel: one tile per notch, as in the original (instead of the scrollbar's own step)
        MouseEventHandler wheel = (_, e) =>
        {
            ScrollBy(0, -Math.Sign(e.Delta) * TileCatalog.TileSize);
            if (e is HandledMouseEventArgs h) h.Handled = true;
        };
        _map.MouseWheel += wheel; _mapHost.MouseWheel += wheel;

        ActiveControl = _map; // otherwise the last palette button takes focus and scrolls the palette to the bottom
        Shown += (_, _) =>
        {
            _map.Focus();
            paletteHost.AutoScrollPosition = new Point(0, 0);
            UpdateScrollRange();
        };

        SelectTool(null);
        UpdateStatus(); // like the original the editor starts with a new, empty world (level "1")
    }

    // ------------------------------------------------------------------ menu
    /// <summary>
    /// Every menu item and its hierarchy is built by the designer (<see cref="InitializeComponent"/>);
    /// this only attaches the workspace-dependent click behaviour to each pre-existing field.
    /// </summary>
    private void BuildMenu()
    {
        miNewWorld.Click += (_, _) => NewWorld();
        miLoadWorld.Click += (_, _) => LoadWorld();
        miSaveWorld.Click += (_, _) => SaveWorld();
        miImportPak.Click += (_, _) => ImportPak();
        miExportPak.Click += (_, _) => ExportPak();
        miQuit.Click += (_, _) => Close();

        miImportWallTextures.Click += (_, _) =>
        {
            using (var f = new WallTexturesForm(_ws)) f.ShowDialog(this);
            RefreshResources();
        };
        miImportDoorTextures.Click += (_, _) =>
        {
            using (var f = new DoorTexturesForm(_ws)) f.ShowDialog(this);
            RefreshResources();
        };
        // like the original: no window of its own, just the "import bitmap" file dialog
        miImportNextLevelDoor.Click += (_, _) => QuickImport("specialdoor", sprite: false);
        miImportFloorCeiling.Click += (_, _) =>
        {
            using (var f = new FloorCeilingForm(_ws)) f.ShowDialog(this);
            RefreshResources();
        };
        miEnemyAnimations.Click += (_, _) =>
        {
            using (var f = new EnemyAnimationsForm(_ws)) f.ShowDialog(this);
            RefreshResources();
        };
        miEnemySetup.Click += (_, _) => { using var f = new EnemySettingsForm(_ws); f.ShowDialog(this); };
        miImportWeapons.Click += (_, _) =>
        {
            using (var f = new WeaponsForm(_ws)) f.ShowDialog(this);
            RefreshResources();
        };
        miImportAmmoHealth.Click += (_, _) =>
        {
            using (var f = new AmmoHealthForm(_ws)) f.ShowDialog(this);
            RefreshResources();
        };
        miImportKey.Click += (_, _) => QuickImport("key", sprite: true);
        miImportTreasures.Click += (_, _) =>
        {
            using (var f = new TreasuresForm(_ws)) f.ShowDialog(this);
            RefreshResources();
        };
        miImportSprites.Click += (_, _) =>
        {
            using (var f = new SpritesForm(_ws)) f.ShowDialog(this);
            RefreshResources();
        };
        miOpenGameBitmapsFolder.Click += (_, _) => OpenGameBitmapsFolder();
        miImportGameBitmaps.Click += (_, _) => ImportGameBitmaps();
        miImportSounds.Click += (_, _) => { using var f = new SoundsForm(_ws); f.ShowDialog(this); };
        miSetPassword.Click += (_, _) => { using var f = new PasswordForm(_ws); f.ShowDialog(this); };
        miGameSettings.Click += (_, _) => { using var f = new GameSettingsForm(_ws); f.ShowDialog(this); };
        miDefineInfoText.Click += (_, _) => { using var f = new InfoTextForm(_ws); f.ShowDialog(this); };

        miExchangeWalls.Click += (_, _) =>
        {
            using var f = new ReplaceWallsForm(_level);
            f.ShowDialog(this);
            if (f.Changed) { _dirty = true; _map.Invalidate(); UpdateStatus(); }
        };

        miIcon.Click += (_, _) => ChooseIcon();
        miCreateGame.Click += (_, _) => CreateGame();
        miExecuteGame.Click += (_, _) => ExecuteGame();

        miHelp.Click += (_, _) => OpenHelp();
        miAbout.Click += (_, _) => { using var f = new AboutForm(); f.ShowDialog(this); };
    }

    // ------------------------------------------------------------------ palette
    private FrameBox _doorBox;
    private Label _lblX, _lblY;

    /// <summary>
    /// Wires up the palette: every cell and arrow button is already created and positioned by the designer
    /// (<see cref="InitializeComponent"/>); this only attaches the workspace-dependent picture, tooltip and
    /// click behaviour to each pre-existing field.
    /// </summary>
    private void BuildPalette()
    {
        var defs = TileCatalog.Tools().ToDictionary(d => d.Value);
        paletteHost.MouseDown += (_, _) => SelectTool(null);
        foreach (var frame in new FrameBox[] { frameWalls, frameEnemies, _doorBox, frameNextLevel, framePlayer, frameTreasure,
                     frameSprites, frameWeapon1, frameWeapon2, frameWeapon3, frameWeapon4, frameWeapon5, frameWeapon6, frameAmmo, frameHealth, frameKey })
            frame.MouseDown += (_, _) => SelectTool(null); // a click beside the buttons drops the tool

        // wires an already-placed cell: picture, tooltip, and toggle behaviour (a second click switches it off)
        void WireCell(TileToggle b, int value)
        {
            var def = defs[value];
            b.Image = _tiles.GetIcon(value, PaletteIcon);
            _tip.SetToolTip(b, def.Label);
            b.CheckedChanged += (_, _) => { if (b.Checked) SelectTool(def); else if (_tool == def) SelectTool(null); };
            _palette.Add((b, def));
        }

        var wallCells = new[]
        {
            cellWall0, cellWall1, cellWall2, cellWall3, cellWall4, cellWall5, cellWall6, cellWall7, cellWall8, cellWall9,
            cellWall10, cellWall11, cellWall12, cellWall13, cellWall14, cellWall15, cellWall16, cellWall17, cellWall18, cellWall19,
            cellWall20, cellWall21, cellWall22, cellWall23, cellWall24, cellWall25, cellWall26, cellWall27, cellWall28, cellWall29,
            cellWall30, cellWall31, cellWall32, cellWall33, cellWall34, cellWall35, cellWall36, cellWall37, cellWall38, cellWall39,
        };
        // walls: 4 columns x 10 rows, numbered down the columns (1,11,21,31 share the top row)
        for (int i = 0; i < 40; i++) WireCell(wallCells[i], Core.Level.FirstWall + i);

        var spriteCells = new[] { cellSprite0, cellSprite1, cellSprite2, cellSprite3, cellSprite4, cellSprite5, cellSprite6, cellSprite7, cellSprite8, cellSprite9 };
        for (int i = 0; i < 10; i++) WireCell(spriteCells[i], Core.Level.FirstSpriteA + i);

        var weaponCells = new[] { cellWeapon1, cellWeapon2, cellWeapon3, cellWeapon4, cellWeapon5, cellWeapon6 };
        for (int i = 0; i < 6; i++) WireCell(weaponCells[i], Core.Level.FirstWeapon + i);

        var enemyCells = new[] { cellEnemy0, cellEnemy1, cellEnemy2, cellEnemy3, cellEnemy4 };
        for (int i = 0; i < 5; i++) WireCell(enemyCells[i], Core.Level.FirstEnemy + i);

        WireCell(cellDoor, Core.Level.DoorTile);
        WireCell(cellNextLevel, Core.Level.NextLevelDoorTile);
        WireCell(cellPlayer, Core.Level.PlayerTile);

        var treasureCells = new[] { cellTreasure0, cellTreasure1, cellTreasure2, cellTreasure3, cellTreasure4 };
        for (int i = 0; i < 5; i++) WireCell(treasureCells[i], Core.Level.FirstTreasure + i);

        WireCell(cellAmmo, Core.Level.AmmoTile);
        WireCell(cellHealth, Core.Level.HealthTile);
        WireCell(cellKey, Core.Level.KeyTile);

        const int contentWidth = 307;
        paletteHost.Width = contentWidth + SystemInformation.VerticalScrollBarWidth;
        // sized to whatever the designer actually laid out, not a stale constant, so moving frames around in the
        // designer (or removing/adding controls) never leaves a scrollbar with empty space below the content
        int contentBottom = paletteHost.Controls.Cast<Control>().Max(c => c.Bottom);
        paletteHost.AutoScrollMinSize = new Size(contentWidth, contentBottom + 10);
    }

    private void SelectTool(ToolDef def)
    {
        _tool = def;
        foreach (var (btn, d) in _palette)
            if (btn.Checked != (d == def)) btn.Checked = d == def;
        UpdateToolCursor();
    }

    /// <summary>The selected tile follows the mouse pointer over the map (centred), as in the original; no tool = hand for dragging.</summary>
    private void UpdateToolCursor()
    {
        var old = _toolCursor;
        _toolCursor = null;
        if (_tool == null) _map.Cursor = Cursors.Hand;
        else
        {
            int s = TileCatalog.TileSize;
            _toolCursor = CursorFactory.FromBitmap(_tiles.Get(_tool.Value, s), s / 2, s / 2);
            _map.Cursor = _toolCursor;
        }
        old?.Dispose();
    }

    private void RefreshResources()
    {
        _tiles.Invalidate();
        foreach (var (btn, def) in _palette) { btn.Image = _tiles.GetIcon(def.Value, PaletteIcon); btn.Invalidate(); }
        if (_doorBox != null) _doorBox.Text = "Door " + _tiles.Level; // the door texture belongs to the current level
        UpdateToolCursor();
        _map.Invalidate();
    }

    // ------------------------------------------------------------------ editing
    private void OnCellPainted(int x, int y, MouseButtons button)
    {
        if (button == MouseButtons.Right)
        {
            if (_level.Value(x, y) != 0) { _level.SetValue(x, y, 0); Touch(x, y); }
            return;
        }
        if (button != MouseButtons.Left || _tool == null) return; // no tool: the left button drags the world

        int v = _tool.Value;
        if (_level.Value(x, y) == v) return;
        if (v == Core.Level.PlayerTile && _level.TryFindPlayer(out int px, out int py) && (px != x || py != y))
        {
            if (!_playerWarned)
            {
                _playerWarned = true;
                MessageBox.Show(this, "Player position has been defined.\nRemove the old one first (right click).", "Error");
            }
            return;
        }
        _level.SetValue(x, y, v);
        Touch(x, y);
    }

    private void Touch(int x, int y)
    {
        _dirty = true;
        _map.InvalidateCell(x, y);
        UpdateStatus();
    }

    /// <summary>The original shows the level only as "Door N" in the palette (and has a constant window title).</summary>
    private void UpdateStatus()
    {
        if (_doorBox != null) _doorBox.Text = "Door " + _levelNo;
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        const int step = PaletteIcon;
        switch (keyData)
        {
            case Keys.Left: ScrollBy(-step, 0); return true;
            case Keys.Right: ScrollBy(step, 0); return true;
            case Keys.Up: ScrollBy(0, -step); return true;
            case Keys.Down: ScrollBy(0, step); return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    /// <summary>The highest Value a scrollbar can hold without running past its Maximum, clamped to >= 0.</summary>
    private static int ClampScrollValue(ScrollBar bar, int delta = 0) =>
        Math.Clamp(bar.Value + delta, 0, Math.Max(0, bar.Maximum - bar.LargeChange + 1));

    private void ScrollBy(int dx, int dy)
    {
        _hBar.Value = ClampScrollValue(_hBar, dx);
        _vBar.Value = ClampScrollValue(_vBar, dy);
        // _hBar/_vBar's ValueChanged handler already repositions _map; force a full, synchronous repaint on
        // every step too (MouseMove fires many times a second while dragging, and without this several moves
        // can stack up before a real repaint happens, producing a smeared/rippled trail).
        _map.Invalidate();
        _map.Update();
    }

    // ------------------------------------------------------------------ world menu
    /// <summary>Asks to save a modified level. Returns false if the user cancels.</summary>
    private bool ConfirmDiscard()
    {
        if (!_dirty) return true;
        var r = MessageBox.Show(this, "Save changes?", "RGM", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
        if (r == DialogResult.Cancel) return false;
        if (r == DialogResult.Yes) return SaveWorld();
        return true;
    }

    private void SetLevel(Core.Level lv, int no)
    {
        _level = lv; _levelNo = no; _dirty = false;
        _map.Level = lv;
        if (_tiles.Level != no) { _tiles.Level = no; RefreshResources(); } // door texture depends on the level
        _map.Invalidate();
        UpdateStatus();
    }

    private void NewWorld()
    {
        if (!ConfirmDiscard()) return;
        SetLevel(new Core.Level(), 1);
    }

    private void LoadWorld()
    {
        if (!ConfirmDiscard()) return;
        using var dlg = new LevelNumberForm("Load Level", "Load Level (max. 20)", "load", _levelNo);
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        int n = dlg.Level;
        if (!_ws.Exists(Workspace.LevelFile(n)))
        {
            MessageBox.Show(this, "can't open level file", "Error");
            return;
        }
        SetLevel(_ws.LoadLevel(n), n);
    }

    private bool SaveWorld()
    {
        using var dlg = new LevelNumberForm("Save Level", "Save Level (max. 20)", "save", _levelNo);
        if (dlg.ShowDialog(this) != DialogResult.OK) return false;
        int n = dlg.Level;
        // the original does not check the level here (that happens when a game or pak is made), it only warns
        if (MessageBox.Show(this, "This could overwrite an existing level.\nSave it?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            != DialogResult.Yes) return false;
        _ws.SaveLevel(n, _level);
        _levelNo = n; _dirty = false;
        if (_tiles.Level != _levelNo) { _tiles.Level = _levelNo; RefreshResources(); }
        UpdateStatus();
        return true;
    }

    private void ImportPak()
    {
        if (MessageBox.Show(this, "This will overwrite all your work! Do you wish to proceed?", "Import game pak",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        using var ofd = new OpenFileDialog { Title = "import a pak file", Filter = "pak- File (*.pak)|*.pak" };
        if (ofd.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            _ws.ImportPak(ofd.FileName);
            _dirty = false;
            SetLevel(new Core.Level(), 1); // the original clears the world and rebuilds the tool panel
            RefreshResources();
        }
        catch (Exception ex) { MessageBox.Show(this, ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void ExportPak()
    {
        if (_dirty)
        {
            MessageBox.Show(this, "The level must be saved before exporting the gamepak!", "RGM");
            return;
        }
        if (!ValidateLevels()) return;
        using var sfd = new SaveFileDialog { Title = "Save Gamepak", Filter = "pak (*.pak)|*.pak", FileName = "game.pak", OverwritePrompt = false };
        if (sfd.ShowDialog(this) != DialogResult.OK) return;
        string path = sfd.FileName;
        if (!path.EndsWith(".pak", StringComparison.OrdinalIgnoreCase)) path += ".pak";
        if (File.Exists(path) && MessageBox.Show(this, "overwrite existing " + path + "?", "Save as", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        try { _ws.ExportPak(path); }
        catch (Exception ex) { MessageBox.Show(this, ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    // ------------------------------------------------------------------ game menu
    /// <summary>
    /// Checks every level of the game (as many as set in Game Settings) like the original does before a pak or game is made.
    /// Returns false, after telling the user, for the first level with a problem.
    /// </summary>
    private bool ValidateLevels()
    {
        int count = Core.GameSettings.LevelCount(_ws);
        for (int n = 1; n <= count; n++)
        {
            if (!_ws.Exists(Workspace.LevelFile(n))) { MessageBox.Show(this, "can't open level file", "Error"); return false; }
            var errors = _ws.LoadLevel(n).Validate();
            if (errors.Count > 0)
            {
                MessageBox.Show(this, $"Error on Level {n}. Possible reasons:\n" + string.Join("\n", errors.Select(e => "->" + e)), "Error");
                return false;
            }
        }
        return true;
    }

    private void ChooseIcon()
    {
        using var ofd = new OpenFileDialog { Title = "Choose Icon", Filter = "Ico (*.ico)|*.ico" };
        if (ofd.ShowDialog(this) == DialogResult.OK) _iconPath = ofd.FileName;
    }

    private void CreateGame()
    {
        if (_dirty)
        {
            MessageBox.Show(this, "The level must be saved before creating the game!", "RGM");
            return;
        }
        if (!ValidateLevels()) return;
        var missing = _ws.MissingFiles();
        if (missing.Count > 0) { MessageBox.Show(this, "Files missing!", "Error"); return; }

        using var sfd = new SaveFileDialog { Title = "Save Game", Filter = "Exe (*.exe)|*.exe", OverwritePrompt = false };
        if (sfd.ShowDialog(this) != DialogResult.OK) return;
        string path = sfd.FileName;
        if (!path.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) path += ".exe";
        if (File.Exists(path) && MessageBox.Show(this, "overwrite existing " + path + "?", "Save as", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        try
        {
            _ws.CreateGame(path, _iconPath); // exe + game.pak in the same folder; icon.ico default when _iconPath is empty
            _lastGameExe = path;
        }
        catch (InvalidDataException) { MessageBox.Show(this, "incompatible icon", "Error"); }
        catch (Exception ex) { MessageBox.Show(this, ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void ExecuteGame()
    {
        if (_lastGameExe == null || !File.Exists(_lastGameExe))
        {
            MessageBox.Show(this, "you must first create a game", "Error");
            return;
        }
        try { Process.Start(new ProcessStartInfo(_lastGameExe) { WorkingDirectory = Path.GetDirectoryName(_lastGameExe)!, UseShellExecute = true }); }
        catch (Exception ex) { MessageBox.Show(this, ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    /// <summary>Menu items without a window of their own (Key, NextLevel door): the "import bitmap" file dialog, then convert and store.</summary>
    private void QuickImport(string name, bool sprite)
    {
        using var ofd = new OpenFileDialog { Title = "import bitmap", Filter = "Bitmap (*.bmp;*.png;*.tga)|*.bmp;*.png;*.tga|All files|*.*" };
        if (ofd.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            var bmp = ImageTools.ConvertToBmp(ofd.FileName, 64, 64, sprite);
            _ws.Write(name, ImageTools.RotateBmp(bmp, ImageTools.StoredOrientation));
            RefreshResources();
        }
        catch (Exception ex) { MessageBox.Show(this, ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void ImportGameBitmaps()
    {
        if (MessageBox.Show(this,
                "These Bitmaps are in the folder GameBitmaps.\nIf you edit them, do not change the size.\nDo you whish to import all of them?",
                "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        using var progress = new ImportingForm();
        progress.Show(this);
        string error = _ws.ImportGameBitmaps(progress.SetProgress);
        progress.Close();
        if (error != null) MessageBox.Show(this, error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        RefreshResources();
    }

    private void OpenHelp()
    {
        if (!File.Exists(_ws.HelpFile)) { MessageBox.Show(this, "Help\\RGMHelp.chm not found.", "Help"); return; }
        Process.Start(new ProcessStartInfo(_ws.HelpFile) { UseShellExecute = true });
    }

    /// <summary>"Open GameBitmaps Folder": the original starts the Explorer ("explore") on the folder.</summary>
    private void OpenGameBitmapsFolder()
    {
        Directory.CreateDirectory(_ws.GameBitmapsDir);
        Process.Start(new ProcessStartInfo { FileName = "explorer.exe", Arguments = "\"" + _ws.GameBitmapsDir + "\"", UseShellExecute = true });
    }

    // ------------------------------------------------------------------ helpers

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (!ConfirmDiscard()) { e.Cancel = true; return; }
        base.OnFormClosing(e);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _tiles?.Dispose();
        base.Dispose(disposing);
    }
}
