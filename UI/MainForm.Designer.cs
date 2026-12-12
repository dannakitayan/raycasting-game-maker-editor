namespace RaycastingGameMaker.UI;

partial class MainForm
{
    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
        menuStrip = new MenuStrip();
        miWorld = new ToolStripMenuItem();
        miNewWorld = new ToolStripMenuItem();
        miLoadWorld = new ToolStripMenuItem();
        miSaveWorld = new ToolStripMenuItem();
        miWorldSep1 = new ToolStripSeparator();
        miImportPak = new ToolStripMenuItem();
        miExportPak = new ToolStripMenuItem();
        miWorldSep2 = new ToolStripSeparator();
        miQuit = new ToolStripMenuItem();
        miTools = new ToolStripMenuItem();
        miExchangeWalls = new ToolStripMenuItem();
        miWalls = new ToolStripMenuItem();
        miImportWallTextures = new ToolStripMenuItem();
        miDoors = new ToolStripMenuItem();
        miImportDoorTextures = new ToolStripMenuItem();
        miImportNextLevelDoor = new ToolStripMenuItem();
        miFloorCeiling = new ToolStripMenuItem();
        miImportFloorCeiling = new ToolStripMenuItem();
        miEnemies = new ToolStripMenuItem();
        miEnemyAnimations = new ToolStripMenuItem();
        miEnemySetup = new ToolStripMenuItem();
        miInGameItems = new ToolStripMenuItem();
        miImportWeapons = new ToolStripMenuItem();
        miImportAmmoHealth = new ToolStripMenuItem();
        miImportKey = new ToolStripMenuItem();
        miImportTreasures = new ToolStripMenuItem();
        miSprites = new ToolStripMenuItem();
        miImportSprites = new ToolStripMenuItem();
        miGameBitmaps = new ToolStripMenuItem();
        miOpenGameBitmapsFolder = new ToolStripMenuItem();
        miImportGameBitmaps = new ToolStripMenuItem();
        miSounds = new ToolStripMenuItem();
        miImportSounds = new ToolStripMenuItem();
        miSettings = new ToolStripMenuItem();
        miSetPassword = new ToolStripMenuItem();
        miGameSettings = new ToolStripMenuItem();
        miInfoText = new ToolStripMenuItem();
        miDefineInfoText = new ToolStripMenuItem();
        miGame = new ToolStripMenuItem();
        miIcon = new ToolStripMenuItem();
        miCreateGame = new ToolStripMenuItem();
        miExecuteGame = new ToolStripMenuItem();
        miHelpMenu = new ToolStripMenuItem();
        miHelp = new ToolStripMenuItem();
        miAbout = new ToolStripMenuItem();
        body = new Panel();
        paletteHost = new Panel();
        cellWall0 = new TileToggle();
        cellWall1 = new TileToggle();
        cellWall2 = new TileToggle();
        cellWall3 = new TileToggle();
        cellWall4 = new TileToggle();
        cellWall5 = new TileToggle();
        cellWall6 = new TileToggle();
        cellWall7 = new TileToggle();
        cellWall8 = new TileToggle();
        cellWall9 = new TileToggle();
        cellWall10 = new TileToggle();
        cellWall11 = new TileToggle();
        cellWall12 = new TileToggle();
        cellWall13 = new TileToggle();
        cellWall14 = new TileToggle();
        cellWall15 = new TileToggle();
        cellWall16 = new TileToggle();
        cellWall17 = new TileToggle();
        cellWall18 = new TileToggle();
        cellWall19 = new TileToggle();
        cellWall20 = new TileToggle();
        cellWall21 = new TileToggle();
        cellWall22 = new TileToggle();
        cellWall23 = new TileToggle();
        cellWall24 = new TileToggle();
        cellWall25 = new TileToggle();
        cellWall26 = new TileToggle();
        cellWall27 = new TileToggle();
        cellWall28 = new TileToggle();
        cellWall29 = new TileToggle();
        cellWall30 = new TileToggle();
        cellWall31 = new TileToggle();
        cellWall32 = new TileToggle();
        cellWall33 = new TileToggle();
        cellWall34 = new TileToggle();
        cellWall35 = new TileToggle();
        cellWall36 = new TileToggle();
        cellWall37 = new TileToggle();
        cellWall38 = new TileToggle();
        cellWall39 = new TileToggle();
        cellSprite0 = new TileToggle();
        cellSprite1 = new TileToggle();
        cellSprite2 = new TileToggle();
        cellSprite3 = new TileToggle();
        cellSprite4 = new TileToggle();
        cellSprite5 = new TileToggle();
        cellSprite6 = new TileToggle();
        cellSprite7 = new TileToggle();
        cellSprite8 = new TileToggle();
        cellSprite9 = new TileToggle();
        cellWeapon1 = new TileToggle();
        cellWeapon2 = new TileToggle();
        cellWeapon3 = new TileToggle();
        cellWeapon4 = new TileToggle();
        cellWeapon5 = new TileToggle();
        cellWeapon6 = new TileToggle();
        cellEnemy0 = new TileToggle();
        cellEnemy1 = new TileToggle();
        cellEnemy2 = new TileToggle();
        cellEnemy3 = new TileToggle();
        cellEnemy4 = new TileToggle();
        cellDoor = new TileToggle();
        cellNextLevel = new TileToggle();
        cellPlayer = new TileToggle();
        cellTreasure0 = new TileToggle();
        cellTreasure1 = new TileToggle();
        cellTreasure2 = new TileToggle();
        cellTreasure3 = new TileToggle();
        cellTreasure4 = new TileToggle();
        cellAmmo = new TileToggle();
        cellHealth = new TileToggle();
        cellKey = new TileToggle();
        frameWalls = new FrameBox();
        frameEnemies = new FrameBox();
        _doorBox = new FrameBox();
        frameNextLevel = new FrameBox();
        framePlayer = new FrameBox();
        frameTreasure = new FrameBox();
        frameSprites = new FrameBox();
        frameWeapon1 = new FrameBox();
        frameWeapon2 = new FrameBox();
        frameWeapon3 = new FrameBox();
        frameWeapon4 = new FrameBox();
        frameWeapon5 = new FrameBox();
        frameWeapon6 = new FrameBox();
        frameAmmo = new FrameBox();
        frameHealth = new FrameBox();
        frameKey = new FrameBox();
        _lblX = new Label();
        _lblY = new Label();
        body.SuspendLayout();
        paletteHost.SuspendLayout();
        SuspendLayout();
        // 
        // menuStrip
        // 
        menuStrip.Location = new Point(0, 0);
        menuStrip.Name = "menuStrip";
        menuStrip.Size = new Size(1100, 24);
        menuStrip.TabIndex = 1;
        //
        // menu items
        //
        miNewWorld.Text = "New";
        miLoadWorld.Text = "LoadWorld";
        miSaveWorld.Text = "Save World";
        miImportPak.Text = "Import game pak";
        miExportPak.Text = "Export game pak";
        miQuit.Text = "Quit";
        miWorld.Text = "World";
        miExchangeWalls.Text = "Exchange walls";
        miTools.Text = "Tools";
        miImportWallTextures.Text = "Import Wall Textures";
        miWalls.Text = "Walls";
        miImportDoorTextures.Text = "Import Door Textures";
        miImportNextLevelDoor.Text = "Import NextLevel Door Texture";
        miDoors.Text = "Doors";
        miImportFloorCeiling.Text = "Import Floor and Ceiling Textures";
        miFloorCeiling.Text = "Floor/Ceiling";
        miEnemyAnimations.Text = "Enemy Animations";
        miEnemySetup.Text = "Enemy Setup";
        miEnemies.Text = "Enemies";
        miImportWeapons.Text = "Import Weapons";
        miImportAmmoHealth.Text = "Import Ammo and Health";
        miImportKey.Text = "Import Key";
        miImportTreasures.Text = "Import Treasures";
        miInGameItems.Text = "InGameItems";
        miImportSprites.Text = "Import Sprites";
        miSprites.Text = "Sprites";
        miOpenGameBitmapsFolder.Text = "Open GameBitmaps Folder";
        miImportGameBitmaps.Text = "Import GameBitmaps";
        miGameBitmaps.Text = "GameBitmaps";
        miImportSounds.Text = "Import Sounds";
        miSounds.Text = "Sounds";
        miSetPassword.Text = "Set GamePak Password";
        miGameSettings.Text = "Game Settings";
        miSettings.Text = "Settings";
        miDefineInfoText.Text = "Define Info Text";
        miInfoText.Text = "InfoText";
        miIcon.Text = "Icon";
        miCreateGame.Text = "CreateGame";
        miExecuteGame.Text = "ExecuteGame";
        miGame.Text = "Game";
        miHelp.Text = "Help";
        miAbout.Text = "About";
        miHelpMenu.Text = "?";
        miWorld.DropDownItems.AddRange(new ToolStripItem[] { miNewWorld, miLoadWorld, miSaveWorld, miWorldSep1, miImportPak, miExportPak, miWorldSep2, miQuit });
        miTools.DropDownItems.AddRange(new ToolStripItem[] { miExchangeWalls });
        miWalls.DropDownItems.AddRange(new ToolStripItem[] { miImportWallTextures });
        miDoors.DropDownItems.AddRange(new ToolStripItem[] { miImportDoorTextures, miImportNextLevelDoor });
        miFloorCeiling.DropDownItems.AddRange(new ToolStripItem[] { miImportFloorCeiling });
        miEnemies.DropDownItems.AddRange(new ToolStripItem[] { miEnemyAnimations, miEnemySetup });
        miInGameItems.DropDownItems.AddRange(new ToolStripItem[] { miImportWeapons, miImportAmmoHealth, miImportKey, miImportTreasures });
        miSprites.DropDownItems.AddRange(new ToolStripItem[] { miImportSprites });
        miGameBitmaps.DropDownItems.AddRange(new ToolStripItem[] { miOpenGameBitmapsFolder, miImportGameBitmaps });
        miSounds.DropDownItems.AddRange(new ToolStripItem[] { miImportSounds });
        miSettings.DropDownItems.AddRange(new ToolStripItem[] { miSetPassword, miGameSettings });
        miInfoText.DropDownItems.AddRange(new ToolStripItem[] { miDefineInfoText });
        miGame.DropDownItems.AddRange(new ToolStripItem[] { miIcon, miCreateGame, miExecuteGame });
        miHelpMenu.DropDownItems.AddRange(new ToolStripItem[] { miHelp, miAbout });
        menuStrip.Items.AddRange(new ToolStripItem[] { miWorld, miTools, miWalls, miDoors, miFloorCeiling, miEnemies, miInGameItems, miSprites, miGameBitmaps, miSounds, miSettings, miInfoText, miGame, miHelpMenu });
        //
        // body
        // 
        body.Controls.Add(paletteHost);
        body.Dock = DockStyle.Fill;
        body.Location = new Point(0, 24);
        body.Name = "body";
        body.Size = new Size(1100, 821);
        body.TabIndex = 0;
        // 
        // paletteHost
        // 
        paletteHost.AutoScroll = true;
        paletteHost.AutoScrollMinSize = new Size(307, 911);
        paletteHost.Controls.Add(cellWall0);
        paletteHost.Controls.Add(cellWall1);
        paletteHost.Controls.Add(cellWall2);
        paletteHost.Controls.Add(cellWall3);
        paletteHost.Controls.Add(cellWall4);
        paletteHost.Controls.Add(cellWall5);
        paletteHost.Controls.Add(cellWall6);
        paletteHost.Controls.Add(cellWall7);
        paletteHost.Controls.Add(cellWall8);
        paletteHost.Controls.Add(cellWall9);
        paletteHost.Controls.Add(cellWall10);
        paletteHost.Controls.Add(cellWall11);
        paletteHost.Controls.Add(cellWall12);
        paletteHost.Controls.Add(cellWall13);
        paletteHost.Controls.Add(cellWall14);
        paletteHost.Controls.Add(cellWall15);
        paletteHost.Controls.Add(cellWall16);
        paletteHost.Controls.Add(cellWall17);
        paletteHost.Controls.Add(cellWall18);
        paletteHost.Controls.Add(cellWall19);
        paletteHost.Controls.Add(cellWall20);
        paletteHost.Controls.Add(cellWall21);
        paletteHost.Controls.Add(cellWall22);
        paletteHost.Controls.Add(cellWall23);
        paletteHost.Controls.Add(cellWall24);
        paletteHost.Controls.Add(cellWall25);
        paletteHost.Controls.Add(cellWall26);
        paletteHost.Controls.Add(cellWall27);
        paletteHost.Controls.Add(cellWall28);
        paletteHost.Controls.Add(cellWall29);
        paletteHost.Controls.Add(cellWall30);
        paletteHost.Controls.Add(cellWall31);
        paletteHost.Controls.Add(cellWall32);
        paletteHost.Controls.Add(cellWall33);
        paletteHost.Controls.Add(cellWall34);
        paletteHost.Controls.Add(cellWall35);
        paletteHost.Controls.Add(cellWall36);
        paletteHost.Controls.Add(cellWall37);
        paletteHost.Controls.Add(cellWall38);
        paletteHost.Controls.Add(cellWall39);
        paletteHost.Controls.Add(cellSprite0);
        paletteHost.Controls.Add(cellSprite1);
        paletteHost.Controls.Add(cellSprite2);
        paletteHost.Controls.Add(cellSprite3);
        paletteHost.Controls.Add(cellSprite4);
        paletteHost.Controls.Add(cellSprite5);
        paletteHost.Controls.Add(cellSprite6);
        paletteHost.Controls.Add(cellSprite7);
        paletteHost.Controls.Add(cellSprite8);
        paletteHost.Controls.Add(cellSprite9);
        paletteHost.Controls.Add(cellWeapon1);
        paletteHost.Controls.Add(cellWeapon2);
        paletteHost.Controls.Add(cellWeapon3);
        paletteHost.Controls.Add(cellWeapon4);
        paletteHost.Controls.Add(cellWeapon5);
        paletteHost.Controls.Add(cellWeapon6);
        paletteHost.Controls.Add(cellEnemy0);
        paletteHost.Controls.Add(cellEnemy1);
        paletteHost.Controls.Add(cellEnemy2);
        paletteHost.Controls.Add(cellEnemy3);
        paletteHost.Controls.Add(cellEnemy4);
        paletteHost.Controls.Add(cellDoor);
        paletteHost.Controls.Add(cellNextLevel);
        paletteHost.Controls.Add(cellPlayer);
        paletteHost.Controls.Add(cellTreasure0);
        paletteHost.Controls.Add(cellTreasure1);
        paletteHost.Controls.Add(cellTreasure2);
        paletteHost.Controls.Add(cellTreasure3);
        paletteHost.Controls.Add(cellTreasure4);
        paletteHost.Controls.Add(cellAmmo);
        paletteHost.Controls.Add(cellHealth);
        paletteHost.Controls.Add(cellKey);
        paletteHost.Controls.Add(frameWalls);
        paletteHost.Controls.Add(frameEnemies);
        paletteHost.Controls.Add(_doorBox);
        paletteHost.Controls.Add(frameNextLevel);
        paletteHost.Controls.Add(framePlayer);
        paletteHost.Controls.Add(frameTreasure);
        paletteHost.Controls.Add(frameSprites);
        paletteHost.Controls.Add(frameWeapon1);
        paletteHost.Controls.Add(frameWeapon2);
        paletteHost.Controls.Add(frameWeapon3);
        paletteHost.Controls.Add(frameWeapon4);
        paletteHost.Controls.Add(frameWeapon5);
        paletteHost.Controls.Add(frameWeapon6);
        paletteHost.Controls.Add(frameAmmo);
        paletteHost.Controls.Add(frameHealth);
        paletteHost.Controls.Add(frameKey);
        paletteHost.Controls.Add(_lblX);
        paletteHost.Controls.Add(_lblY);
        paletteHost.Dock = DockStyle.Left;
        paletteHost.Location = new Point(0, 0);
        paletteHost.Name = "paletteHost";
        paletteHost.Size = new Size(332, 821);
        paletteHost.TabIndex = 0;
        // 
        // cellWall0
        // 
        cellWall0.Location = new Point(13, 40);
        cellWall0.Margin = new Padding(0);
        cellWall0.Name = "cellWall0";
        cellWall0.Size = new Size(32, 32);
        cellWall0.TabIndex = 0;
        cellWall0.TabStop = false;
        // 
        // cellWall1
        // 
        cellWall1.Location = new Point(13, 72);
        cellWall1.Margin = new Padding(0);
        cellWall1.Name = "cellWall1";
        cellWall1.Size = new Size(32, 32);
        cellWall1.TabIndex = 1;
        cellWall1.TabStop = false;
        // 
        // cellWall2
        // 
        cellWall2.Location = new Point(13, 104);
        cellWall2.Margin = new Padding(0);
        cellWall2.Name = "cellWall2";
        cellWall2.Size = new Size(32, 32);
        cellWall2.TabIndex = 2;
        cellWall2.TabStop = false;
        // 
        // cellWall3
        // 
        cellWall3.Location = new Point(13, 136);
        cellWall3.Margin = new Padding(0);
        cellWall3.Name = "cellWall3";
        cellWall3.Size = new Size(32, 32);
        cellWall3.TabIndex = 3;
        cellWall3.TabStop = false;
        // 
        // cellWall4
        // 
        cellWall4.Location = new Point(13, 168);
        cellWall4.Margin = new Padding(0);
        cellWall4.Name = "cellWall4";
        cellWall4.Size = new Size(32, 32);
        cellWall4.TabIndex = 4;
        cellWall4.TabStop = false;
        // 
        // cellWall5
        // 
        cellWall5.Location = new Point(13, 200);
        cellWall5.Margin = new Padding(0);
        cellWall5.Name = "cellWall5";
        cellWall5.Size = new Size(32, 32);
        cellWall5.TabIndex = 5;
        cellWall5.TabStop = false;
        // 
        // cellWall6
        // 
        cellWall6.Location = new Point(13, 232);
        cellWall6.Margin = new Padding(0);
        cellWall6.Name = "cellWall6";
        cellWall6.Size = new Size(32, 32);
        cellWall6.TabIndex = 6;
        cellWall6.TabStop = false;
        // 
        // cellWall7
        // 
        cellWall7.Location = new Point(13, 264);
        cellWall7.Margin = new Padding(0);
        cellWall7.Name = "cellWall7";
        cellWall7.Size = new Size(32, 32);
        cellWall7.TabIndex = 7;
        cellWall7.TabStop = false;
        // 
        // cellWall8
        // 
        cellWall8.Location = new Point(13, 296);
        cellWall8.Margin = new Padding(0);
        cellWall8.Name = "cellWall8";
        cellWall8.Size = new Size(32, 32);
        cellWall8.TabIndex = 8;
        cellWall8.TabStop = false;
        // 
        // cellWall9
        // 
        cellWall9.Location = new Point(13, 328);
        cellWall9.Margin = new Padding(0);
        cellWall9.Name = "cellWall9";
        cellWall9.Size = new Size(32, 32);
        cellWall9.TabIndex = 9;
        cellWall9.TabStop = false;
        // 
        // cellWall10
        // 
        cellWall10.Location = new Point(45, 40);
        cellWall10.Margin = new Padding(0);
        cellWall10.Name = "cellWall10";
        cellWall10.Size = new Size(32, 32);
        cellWall10.TabIndex = 10;
        cellWall10.TabStop = false;
        // 
        // cellWall11
        // 
        cellWall11.Location = new Point(45, 72);
        cellWall11.Margin = new Padding(0);
        cellWall11.Name = "cellWall11";
        cellWall11.Size = new Size(32, 32);
        cellWall11.TabIndex = 11;
        cellWall11.TabStop = false;
        // 
        // cellWall12
        // 
        cellWall12.Location = new Point(45, 104);
        cellWall12.Margin = new Padding(0);
        cellWall12.Name = "cellWall12";
        cellWall12.Size = new Size(32, 32);
        cellWall12.TabIndex = 12;
        cellWall12.TabStop = false;
        // 
        // cellWall13
        // 
        cellWall13.Location = new Point(45, 136);
        cellWall13.Margin = new Padding(0);
        cellWall13.Name = "cellWall13";
        cellWall13.Size = new Size(32, 32);
        cellWall13.TabIndex = 13;
        cellWall13.TabStop = false;
        // 
        // cellWall14
        // 
        cellWall14.Location = new Point(45, 168);
        cellWall14.Margin = new Padding(0);
        cellWall14.Name = "cellWall14";
        cellWall14.Size = new Size(32, 32);
        cellWall14.TabIndex = 14;
        cellWall14.TabStop = false;
        // 
        // cellWall15
        // 
        cellWall15.Location = new Point(45, 200);
        cellWall15.Margin = new Padding(0);
        cellWall15.Name = "cellWall15";
        cellWall15.Size = new Size(32, 32);
        cellWall15.TabIndex = 15;
        cellWall15.TabStop = false;
        // 
        // cellWall16
        // 
        cellWall16.Location = new Point(45, 232);
        cellWall16.Margin = new Padding(0);
        cellWall16.Name = "cellWall16";
        cellWall16.Size = new Size(32, 32);
        cellWall16.TabIndex = 16;
        cellWall16.TabStop = false;
        // 
        // cellWall17
        // 
        cellWall17.Location = new Point(45, 264);
        cellWall17.Margin = new Padding(0);
        cellWall17.Name = "cellWall17";
        cellWall17.Size = new Size(32, 32);
        cellWall17.TabIndex = 17;
        cellWall17.TabStop = false;
        // 
        // cellWall18
        // 
        cellWall18.Location = new Point(45, 296);
        cellWall18.Margin = new Padding(0);
        cellWall18.Name = "cellWall18";
        cellWall18.Size = new Size(32, 32);
        cellWall18.TabIndex = 18;
        cellWall18.TabStop = false;
        // 
        // cellWall19
        // 
        cellWall19.Location = new Point(45, 328);
        cellWall19.Margin = new Padding(0);
        cellWall19.Name = "cellWall19";
        cellWall19.Size = new Size(32, 32);
        cellWall19.TabIndex = 19;
        cellWall19.TabStop = false;
        // 
        // cellWall20
        // 
        cellWall20.Location = new Point(77, 40);
        cellWall20.Margin = new Padding(0);
        cellWall20.Name = "cellWall20";
        cellWall20.Size = new Size(32, 32);
        cellWall20.TabIndex = 20;
        cellWall20.TabStop = false;
        // 
        // cellWall21
        // 
        cellWall21.Location = new Point(77, 72);
        cellWall21.Margin = new Padding(0);
        cellWall21.Name = "cellWall21";
        cellWall21.Size = new Size(32, 32);
        cellWall21.TabIndex = 21;
        cellWall21.TabStop = false;
        // 
        // cellWall22
        // 
        cellWall22.Location = new Point(77, 104);
        cellWall22.Margin = new Padding(0);
        cellWall22.Name = "cellWall22";
        cellWall22.Size = new Size(32, 32);
        cellWall22.TabIndex = 22;
        cellWall22.TabStop = false;
        // 
        // cellWall23
        // 
        cellWall23.Location = new Point(77, 136);
        cellWall23.Margin = new Padding(0);
        cellWall23.Name = "cellWall23";
        cellWall23.Size = new Size(32, 32);
        cellWall23.TabIndex = 23;
        cellWall23.TabStop = false;
        // 
        // cellWall24
        // 
        cellWall24.Location = new Point(77, 168);
        cellWall24.Margin = new Padding(0);
        cellWall24.Name = "cellWall24";
        cellWall24.Size = new Size(32, 32);
        cellWall24.TabIndex = 24;
        cellWall24.TabStop = false;
        // 
        // cellWall25
        // 
        cellWall25.Location = new Point(77, 200);
        cellWall25.Margin = new Padding(0);
        cellWall25.Name = "cellWall25";
        cellWall25.Size = new Size(32, 32);
        cellWall25.TabIndex = 25;
        cellWall25.TabStop = false;
        // 
        // cellWall26
        // 
        cellWall26.Location = new Point(77, 232);
        cellWall26.Margin = new Padding(0);
        cellWall26.Name = "cellWall26";
        cellWall26.Size = new Size(32, 32);
        cellWall26.TabIndex = 26;
        cellWall26.TabStop = false;
        // 
        // cellWall27
        // 
        cellWall27.Location = new Point(77, 264);
        cellWall27.Margin = new Padding(0);
        cellWall27.Name = "cellWall27";
        cellWall27.Size = new Size(32, 32);
        cellWall27.TabIndex = 27;
        cellWall27.TabStop = false;
        // 
        // cellWall28
        // 
        cellWall28.Location = new Point(77, 296);
        cellWall28.Margin = new Padding(0);
        cellWall28.Name = "cellWall28";
        cellWall28.Size = new Size(32, 32);
        cellWall28.TabIndex = 28;
        cellWall28.TabStop = false;
        // 
        // cellWall29
        // 
        cellWall29.Location = new Point(77, 328);
        cellWall29.Margin = new Padding(0);
        cellWall29.Name = "cellWall29";
        cellWall29.Size = new Size(32, 32);
        cellWall29.TabIndex = 29;
        cellWall29.TabStop = false;
        // 
        // cellWall30
        // 
        cellWall30.Location = new Point(109, 40);
        cellWall30.Margin = new Padding(0);
        cellWall30.Name = "cellWall30";
        cellWall30.Size = new Size(32, 32);
        cellWall30.TabIndex = 30;
        cellWall30.TabStop = false;
        // 
        // cellWall31
        // 
        cellWall31.Location = new Point(109, 72);
        cellWall31.Margin = new Padding(0);
        cellWall31.Name = "cellWall31";
        cellWall31.Size = new Size(32, 32);
        cellWall31.TabIndex = 31;
        cellWall31.TabStop = false;
        // 
        // cellWall32
        // 
        cellWall32.Location = new Point(109, 104);
        cellWall32.Margin = new Padding(0);
        cellWall32.Name = "cellWall32";
        cellWall32.Size = new Size(32, 32);
        cellWall32.TabIndex = 32;
        cellWall32.TabStop = false;
        // 
        // cellWall33
        // 
        cellWall33.Location = new Point(109, 136);
        cellWall33.Margin = new Padding(0);
        cellWall33.Name = "cellWall33";
        cellWall33.Size = new Size(32, 32);
        cellWall33.TabIndex = 33;
        cellWall33.TabStop = false;
        // 
        // cellWall34
        // 
        cellWall34.Location = new Point(109, 168);
        cellWall34.Margin = new Padding(0);
        cellWall34.Name = "cellWall34";
        cellWall34.Size = new Size(32, 32);
        cellWall34.TabIndex = 34;
        cellWall34.TabStop = false;
        // 
        // cellWall35
        // 
        cellWall35.Location = new Point(109, 200);
        cellWall35.Margin = new Padding(0);
        cellWall35.Name = "cellWall35";
        cellWall35.Size = new Size(32, 32);
        cellWall35.TabIndex = 35;
        cellWall35.TabStop = false;
        // 
        // cellWall36
        // 
        cellWall36.Location = new Point(109, 232);
        cellWall36.Margin = new Padding(0);
        cellWall36.Name = "cellWall36";
        cellWall36.Size = new Size(32, 32);
        cellWall36.TabIndex = 36;
        cellWall36.TabStop = false;
        // 
        // cellWall37
        // 
        cellWall37.Location = new Point(109, 264);
        cellWall37.Margin = new Padding(0);
        cellWall37.Name = "cellWall37";
        cellWall37.Size = new Size(32, 32);
        cellWall37.TabIndex = 37;
        cellWall37.TabStop = false;
        // 
        // cellWall38
        // 
        cellWall38.Location = new Point(109, 296);
        cellWall38.Margin = new Padding(0);
        cellWall38.Name = "cellWall38";
        cellWall38.Size = new Size(32, 32);
        cellWall38.TabIndex = 38;
        cellWall38.TabStop = false;
        // 
        // cellWall39
        // 
        cellWall39.Location = new Point(109, 328);
        cellWall39.Margin = new Padding(0);
        cellWall39.Name = "cellWall39";
        cellWall39.Size = new Size(32, 32);
        cellWall39.TabIndex = 39;
        cellWall39.TabStop = false;
        // 
        // cellSprite0
        // 
        cellSprite0.Location = new Point(14, 391);
        cellSprite0.Margin = new Padding(0);
        cellSprite0.Name = "cellSprite0";
        cellSprite0.Size = new Size(32, 32);
        cellSprite0.TabIndex = 40;
        cellSprite0.TabStop = false;
        // 
        // cellSprite1
        // 
        cellSprite1.Location = new Point(14, 423);
        cellSprite1.Margin = new Padding(0);
        cellSprite1.Name = "cellSprite1";
        cellSprite1.Size = new Size(32, 32);
        cellSprite1.TabIndex = 41;
        cellSprite1.TabStop = false;
        // 
        // cellSprite2
        // 
        cellSprite2.Location = new Point(14, 455);
        cellSprite2.Margin = new Padding(0);
        cellSprite2.Name = "cellSprite2";
        cellSprite2.Size = new Size(32, 32);
        cellSprite2.TabIndex = 42;
        cellSprite2.TabStop = false;
        // 
        // cellSprite3
        // 
        cellSprite3.Location = new Point(14, 487);
        cellSprite3.Margin = new Padding(0);
        cellSprite3.Name = "cellSprite3";
        cellSprite3.Size = new Size(32, 32);
        cellSprite3.TabIndex = 43;
        cellSprite3.TabStop = false;
        // 
        // cellSprite4
        // 
        cellSprite4.Location = new Point(14, 519);
        cellSprite4.Margin = new Padding(0);
        cellSprite4.Name = "cellSprite4";
        cellSprite4.Size = new Size(32, 32);
        cellSprite4.TabIndex = 44;
        cellSprite4.TabStop = false;
        // 
        // cellSprite5
        // 
        cellSprite5.Location = new Point(46, 391);
        cellSprite5.Margin = new Padding(0);
        cellSprite5.Name = "cellSprite5";
        cellSprite5.Size = new Size(32, 32);
        cellSprite5.TabIndex = 45;
        cellSprite5.TabStop = false;
        // 
        // cellSprite6
        // 
        cellSprite6.Location = new Point(46, 423);
        cellSprite6.Margin = new Padding(0);
        cellSprite6.Name = "cellSprite6";
        cellSprite6.Size = new Size(32, 32);
        cellSprite6.TabIndex = 46;
        cellSprite6.TabStop = false;
        // 
        // cellSprite7
        // 
        cellSprite7.Location = new Point(46, 455);
        cellSprite7.Margin = new Padding(0);
        cellSprite7.Name = "cellSprite7";
        cellSprite7.Size = new Size(32, 32);
        cellSprite7.TabIndex = 47;
        cellSprite7.TabStop = false;
        // 
        // cellSprite8
        // 
        cellSprite8.Location = new Point(46, 487);
        cellSprite8.Margin = new Padding(0);
        cellSprite8.Name = "cellSprite8";
        cellSprite8.Size = new Size(32, 32);
        cellSprite8.TabIndex = 48;
        cellSprite8.TabStop = false;
        // 
        // cellSprite9
        // 
        cellSprite9.Location = new Point(46, 519);
        cellSprite9.Margin = new Padding(0);
        cellSprite9.Name = "cellSprite9";
        cellSprite9.Size = new Size(32, 32);
        cellSprite9.TabIndex = 49;
        cellSprite9.TabStop = false;
        // 
        // cellWeapon1
        // 
        cellWeapon1.Location = new Point(162, 166);
        cellWeapon1.Margin = new Padding(0);
        cellWeapon1.Name = "cellWeapon1";
        cellWeapon1.Size = new Size(32, 32);
        cellWeapon1.TabIndex = 50;
        cellWeapon1.TabStop = false;
        // 
        // cellWeapon2
        // 
        cellWeapon2.Location = new Point(212, 166);
        cellWeapon2.Margin = new Padding(0);
        cellWeapon2.Name = "cellWeapon2";
        cellWeapon2.Size = new Size(32, 32);
        cellWeapon2.TabIndex = 51;
        cellWeapon2.TabStop = false;
        // 
        // cellWeapon3
        // 
        cellWeapon3.Location = new Point(262, 166);
        cellWeapon3.Margin = new Padding(0);
        cellWeapon3.Name = "cellWeapon3";
        cellWeapon3.Size = new Size(32, 32);
        cellWeapon3.TabIndex = 52;
        cellWeapon3.TabStop = false;
        // 
        // cellWeapon4
        // 
        cellWeapon4.Location = new Point(162, 229);
        cellWeapon4.Margin = new Padding(0);
        cellWeapon4.Name = "cellWeapon4";
        cellWeapon4.Size = new Size(32, 32);
        cellWeapon4.TabIndex = 53;
        cellWeapon4.TabStop = false;
        // 
        // cellWeapon5
        // 
        cellWeapon5.Location = new Point(212, 229);
        cellWeapon5.Margin = new Padding(0);
        cellWeapon5.Name = "cellWeapon5";
        cellWeapon5.Size = new Size(32, 32);
        cellWeapon5.TabIndex = 54;
        cellWeapon5.TabStop = false;
        // 
        // cellWeapon6
        // 
        cellWeapon6.Location = new Point(262, 229);
        cellWeapon6.Margin = new Padding(0);
        cellWeapon6.Name = "cellWeapon6";
        cellWeapon6.Size = new Size(32, 32);
        cellWeapon6.TabIndex = 55;
        cellWeapon6.TabStop = false;
        // 
        // cellEnemy0
        // 
        cellEnemy0.Location = new Point(100, 391);
        cellEnemy0.Margin = new Padding(0);
        cellEnemy0.Name = "cellEnemy0";
        cellEnemy0.Size = new Size(32, 32);
        cellEnemy0.TabIndex = 56;
        cellEnemy0.TabStop = false;
        // 
        // cellEnemy1
        // 
        cellEnemy1.Location = new Point(100, 423);
        cellEnemy1.Margin = new Padding(0);
        cellEnemy1.Name = "cellEnemy1";
        cellEnemy1.Size = new Size(32, 32);
        cellEnemy1.TabIndex = 57;
        cellEnemy1.TabStop = false;
        // 
        // cellEnemy2
        // 
        cellEnemy2.Location = new Point(100, 455);
        cellEnemy2.Margin = new Padding(0);
        cellEnemy2.Name = "cellEnemy2";
        cellEnemy2.Size = new Size(32, 32);
        cellEnemy2.TabIndex = 58;
        cellEnemy2.TabStop = false;
        // 
        // cellEnemy3
        // 
        cellEnemy3.Location = new Point(100, 487);
        cellEnemy3.Margin = new Padding(0);
        cellEnemy3.Name = "cellEnemy3";
        cellEnemy3.Size = new Size(32, 32);
        cellEnemy3.TabIndex = 59;
        cellEnemy3.TabStop = false;
        // 
        // cellEnemy4
        // 
        cellEnemy4.Location = new Point(100, 519);
        cellEnemy4.Margin = new Padding(0);
        cellEnemy4.Name = "cellEnemy4";
        cellEnemy4.Size = new Size(32, 32);
        cellEnemy4.TabIndex = 60;
        cellEnemy4.TabStop = false;
        // 
        // cellDoor
        // 
        cellDoor.Location = new Point(163, 40);
        cellDoor.Margin = new Padding(0);
        cellDoor.Name = "cellDoor";
        cellDoor.Size = new Size(32, 32);
        cellDoor.TabIndex = 61;
        cellDoor.TabStop = false;
        // 
        // cellNextLevel
        // 
        cellNextLevel.Location = new Point(263, 40);
        cellNextLevel.Margin = new Padding(0);
        cellNextLevel.Name = "cellNextLevel";
        cellNextLevel.Size = new Size(32, 32);
        cellNextLevel.TabIndex = 62;
        cellNextLevel.TabStop = false;
        // 
        // cellPlayer
        // 
        cellPlayer.Location = new Point(213, 40);
        cellPlayer.Margin = new Padding(0);
        cellPlayer.Name = "cellPlayer";
        cellPlayer.Size = new Size(32, 32);
        cellPlayer.TabIndex = 63;
        cellPlayer.TabStop = false;
        // 
        // cellTreasure0
        // 
        cellTreasure0.Location = new Point(154, 391);
        cellTreasure0.Margin = new Padding(0);
        cellTreasure0.Name = "cellTreasure0";
        cellTreasure0.Size = new Size(32, 32);
        cellTreasure0.TabIndex = 64;
        cellTreasure0.TabStop = false;
        // 
        // cellTreasure1
        // 
        cellTreasure1.Location = new Point(154, 423);
        cellTreasure1.Margin = new Padding(0);
        cellTreasure1.Name = "cellTreasure1";
        cellTreasure1.Size = new Size(32, 32);
        cellTreasure1.TabIndex = 65;
        cellTreasure1.TabStop = false;
        // 
        // cellTreasure2
        // 
        cellTreasure2.Location = new Point(154, 455);
        cellTreasure2.Margin = new Padding(0);
        cellTreasure2.Name = "cellTreasure2";
        cellTreasure2.Size = new Size(32, 32);
        cellTreasure2.TabIndex = 66;
        cellTreasure2.TabStop = false;
        // 
        // cellTreasure3
        // 
        cellTreasure3.Location = new Point(154, 487);
        cellTreasure3.Margin = new Padding(0);
        cellTreasure3.Name = "cellTreasure3";
        cellTreasure3.Size = new Size(32, 32);
        cellTreasure3.TabIndex = 67;
        cellTreasure3.TabStop = false;
        // 
        // cellTreasure4
        // 
        cellTreasure4.Location = new Point(154, 519);
        cellTreasure4.Margin = new Padding(0);
        cellTreasure4.Name = "cellTreasure4";
        cellTreasure4.Size = new Size(32, 32);
        cellTreasure4.TabIndex = 68;
        cellTreasure4.TabStop = false;
        // 
        // cellAmmo
        // 
        cellAmmo.Location = new Point(163, 103);
        cellAmmo.Margin = new Padding(0);
        cellAmmo.Name = "cellAmmo";
        cellAmmo.Size = new Size(32, 32);
        cellAmmo.TabIndex = 69;
        cellAmmo.TabStop = false;
        // 
        // cellHealth
        // 
        cellHealth.Location = new Point(213, 103);
        cellHealth.Margin = new Padding(0);
        cellHealth.Name = "cellHealth";
        cellHealth.Size = new Size(32, 32);
        cellHealth.TabIndex = 70;
        cellHealth.TabStop = false;
        // 
        // cellKey
        // 
        cellKey.Location = new Point(263, 103);
        cellKey.Margin = new Padding(0);
        cellKey.Name = "cellKey";
        cellKey.Size = new Size(32, 32);
        cellKey.TabIndex = 71;
        cellKey.TabStop = false;
        //
        // frameWalls
        // 
        frameWalls.Font = new Font("Segoe UI", 7.5F);
        frameWalls.Location = new Point(5, 20);
        frameWalls.Name = "frameWalls";
        frameWalls.Size = new Size(144, 345);
        frameWalls.TabIndex = 76;
        frameWalls.TabStop = false;
        frameWalls.Text = "Walls";
        // 
        // frameEnemies
        // 
        frameEnemies.Font = new Font("Segoe UI", 7.5F);
        frameEnemies.Location = new Point(92, 371);
        frameEnemies.Name = "frameEnemies";
        frameEnemies.Size = new Size(48, 185);
        frameEnemies.TabIndex = 77;
        frameEnemies.TabStop = false;
        frameEnemies.Text = "Enemies";
        // 
        // _doorBox
        // 
        _doorBox.Font = new Font("Segoe UI", 7.5F);
        _doorBox.Location = new Point(155, 20);
        _doorBox.Name = "_doorBox";
        _doorBox.Size = new Size(48, 57);
        _doorBox.TabIndex = 78;
        _doorBox.TabStop = false;
        _doorBox.Text = "Door 1";
        // 
        // frameNextLevel
        // 
        frameNextLevel.Font = new Font("Segoe UI", 7.5F);
        frameNextLevel.Location = new Point(255, 20);
        frameNextLevel.Name = "frameNextLevel";
        frameNextLevel.Size = new Size(48, 57);
        frameNextLevel.TabIndex = 79;
        frameNextLevel.TabStop = false;
        frameNextLevel.Text = "NextLevel";
        // 
        // framePlayer
        // 
        framePlayer.Font = new Font("Segoe UI", 7.5F);
        framePlayer.Location = new Point(205, 20);
        framePlayer.Name = "framePlayer";
        framePlayer.Size = new Size(48, 57);
        framePlayer.TabIndex = 80;
        framePlayer.TabStop = false;
        framePlayer.Text = "Player";
        // 
        // frameTreasure
        // 
        frameTreasure.Font = new Font("Segoe UI", 7.5F);
        frameTreasure.Location = new Point(146, 371);
        frameTreasure.Name = "frameTreasure";
        frameTreasure.Size = new Size(48, 185);
        frameTreasure.TabIndex = 81;
        frameTreasure.TabStop = false;
        frameTreasure.Text = "Treasure";
        // 
        // frameSprites
        // 
        frameSprites.Font = new Font("Segoe UI", 7.5F);
        frameSprites.Location = new Point(6, 371);
        frameSprites.Name = "frameSprites";
        frameSprites.Size = new Size(80, 185);
        frameSprites.TabIndex = 82;
        frameSprites.TabStop = false;
        frameSprites.Text = "Sprites";
        // 
        // frameWeapon1
        // 
        frameWeapon1.Font = new Font("Segoe UI", 7.5F);
        frameWeapon1.Location = new Point(154, 146);
        frameWeapon1.Name = "frameWeapon1";
        frameWeapon1.Size = new Size(48, 57);
        frameWeapon1.TabIndex = 83;
        frameWeapon1.TabStop = false;
        frameWeapon1.Text = "Weapon1";
        // 
        // frameWeapon2
        // 
        frameWeapon2.Font = new Font("Segoe UI", 7.5F);
        frameWeapon2.Location = new Point(204, 146);
        frameWeapon2.Name = "frameWeapon2";
        frameWeapon2.Size = new Size(48, 57);
        frameWeapon2.TabIndex = 84;
        frameWeapon2.TabStop = false;
        frameWeapon2.Text = "Weapon2";
        // 
        // frameWeapon3
        // 
        frameWeapon3.Font = new Font("Segoe UI", 7.5F);
        frameWeapon3.Location = new Point(254, 146);
        frameWeapon3.Name = "frameWeapon3";
        frameWeapon3.Size = new Size(48, 57);
        frameWeapon3.TabIndex = 85;
        frameWeapon3.TabStop = false;
        frameWeapon3.Text = "Weapon3";
        // 
        // frameWeapon4
        // 
        frameWeapon4.Font = new Font("Segoe UI", 7.5F);
        frameWeapon4.Location = new Point(154, 209);
        frameWeapon4.Name = "frameWeapon4";
        frameWeapon4.Size = new Size(48, 57);
        frameWeapon4.TabIndex = 86;
        frameWeapon4.TabStop = false;
        frameWeapon4.Text = "Weapon4";
        // 
        // frameWeapon5
        // 
        frameWeapon5.Font = new Font("Segoe UI", 7.5F);
        frameWeapon5.Location = new Point(204, 209);
        frameWeapon5.Name = "frameWeapon5";
        frameWeapon5.Size = new Size(48, 57);
        frameWeapon5.TabIndex = 87;
        frameWeapon5.TabStop = false;
        frameWeapon5.Text = "Weapon5";
        // 
        // frameWeapon6
        // 
        frameWeapon6.Font = new Font("Segoe UI", 7.5F);
        frameWeapon6.Location = new Point(254, 209);
        frameWeapon6.Name = "frameWeapon6";
        frameWeapon6.Size = new Size(48, 57);
        frameWeapon6.TabIndex = 88;
        frameWeapon6.TabStop = false;
        frameWeapon6.Text = "Weapon6";
        // 
        // frameAmmo
        // 
        frameAmmo.Font = new Font("Segoe UI", 7.5F);
        frameAmmo.Location = new Point(155, 83);
        frameAmmo.Name = "frameAmmo";
        frameAmmo.Size = new Size(48, 57);
        frameAmmo.TabIndex = 89;
        frameAmmo.TabStop = false;
        frameAmmo.Text = "Ammo";
        // 
        // frameHealth
        // 
        frameHealth.Font = new Font("Segoe UI", 7.5F);
        frameHealth.Location = new Point(205, 83);
        frameHealth.Name = "frameHealth";
        frameHealth.Size = new Size(48, 57);
        frameHealth.TabIndex = 90;
        frameHealth.TabStop = false;
        frameHealth.Text = "Health";
        // 
        // frameKey
        // 
        frameKey.Font = new Font("Segoe UI", 7.5F);
        frameKey.Location = new Point(255, 83);
        frameKey.Name = "frameKey";
        frameKey.Size = new Size(48, 57);
        frameKey.TabIndex = 91;
        frameKey.TabStop = false;
        frameKey.Text = "Key";
        // 
        // _lblX
        // 
        _lblX.AutoSize = true;
        _lblX.Font = new Font("Segoe UI", 8.5F);
        _lblX.Location = new Point(154, 281);
        _lblX.Name = "_lblX";
        _lblX.Size = new Size(46, 15);
        _lblX.TabIndex = 92;
        _lblX.Text = "BlockX:";
        // 
        // _lblY
        // 
        _lblY.AutoSize = true;
        _lblY.Font = new Font("Segoe UI", 8.5F);
        _lblY.Location = new Point(154, 301);
        _lblY.Name = "_lblY";
        _lblY.Size = new Size(46, 15);
        _lblY.TabIndex = 93;
        _lblY.Text = "BlockY:";
        //
        // MainForm
        // 
        ClientSize = new Size(1100, 845);
        Controls.Add(body);
        Controls.Add(menuStrip);
        Font = new Font("Segoe UI", 9F);
        ForeColor = Color.FromArgb(225, 225, 225);
        Icon = (Icon)resources.GetObject("$this.Icon");
        KeyPreview = true;
        MainMenuStrip = menuStrip;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Raycasting Game Maker";
        body.ResumeLayout(false);
        paletteHost.ResumeLayout(false);
        paletteHost.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private MenuStrip menuStrip;
    private Panel body;
    private Panel paletteHost;
    private FrameBox frameWalls;
    private FrameBox frameEnemies;
    private FrameBox frameNextLevel;
    private FrameBox framePlayer;
    private FrameBox frameTreasure;
    private FrameBox frameSprites;
    private FrameBox frameWeapon1;
    private FrameBox frameWeapon2;
    private FrameBox frameWeapon3;
    private FrameBox frameWeapon4;
    private FrameBox frameWeapon5;
    private FrameBox frameWeapon6;
    private FrameBox frameAmmo;
    private FrameBox frameHealth;
    private FrameBox frameKey;
    private TileToggle cellWall0;
    private TileToggle cellWall1;
    private TileToggle cellWall2;
    private TileToggle cellWall3;
    private TileToggle cellWall4;
    private TileToggle cellWall5;
    private TileToggle cellWall6;
    private TileToggle cellWall7;
    private TileToggle cellWall8;
    private TileToggle cellWall9;
    private TileToggle cellWall10;
    private TileToggle cellWall11;
    private TileToggle cellWall12;
    private TileToggle cellWall13;
    private TileToggle cellWall14;
    private TileToggle cellWall15;
    private TileToggle cellWall16;
    private TileToggle cellWall17;
    private TileToggle cellWall18;
    private TileToggle cellWall19;
    private TileToggle cellWall20;
    private TileToggle cellWall21;
    private TileToggle cellWall22;
    private TileToggle cellWall23;
    private TileToggle cellWall24;
    private TileToggle cellWall25;
    private TileToggle cellWall26;
    private TileToggle cellWall27;
    private TileToggle cellWall28;
    private TileToggle cellWall29;
    private TileToggle cellWall30;
    private TileToggle cellWall31;
    private TileToggle cellWall32;
    private TileToggle cellWall33;
    private TileToggle cellWall34;
    private TileToggle cellWall35;
    private TileToggle cellWall36;
    private TileToggle cellWall37;
    private TileToggle cellWall38;
    private TileToggle cellWall39;
    private TileToggle cellSprite0;
    private TileToggle cellSprite1;
    private TileToggle cellSprite2;
    private TileToggle cellSprite3;
    private TileToggle cellSprite4;
    private TileToggle cellSprite5;
    private TileToggle cellSprite6;
    private TileToggle cellSprite7;
    private TileToggle cellSprite8;
    private TileToggle cellSprite9;
    private TileToggle cellWeapon1;
    private TileToggle cellWeapon2;
    private TileToggle cellWeapon3;
    private TileToggle cellWeapon4;
    private TileToggle cellWeapon5;
    private TileToggle cellWeapon6;
    private TileToggle cellEnemy0;
    private TileToggle cellEnemy1;
    private TileToggle cellEnemy2;
    private TileToggle cellEnemy3;
    private TileToggle cellEnemy4;
    private TileToggle cellDoor;
    private TileToggle cellNextLevel;
    private TileToggle cellPlayer;
    private TileToggle cellTreasure0;
    private TileToggle cellTreasure1;
    private TileToggle cellTreasure2;
    private TileToggle cellTreasure3;
    private TileToggle cellTreasure4;
    private TileToggle cellAmmo;
    private TileToggle cellHealth;
    private TileToggle cellKey;
    private ToolStripMenuItem miWorld;
    private ToolStripMenuItem miNewWorld;
    private ToolStripMenuItem miLoadWorld;
    private ToolStripMenuItem miSaveWorld;
    private ToolStripSeparator miWorldSep1;
    private ToolStripMenuItem miImportPak;
    private ToolStripMenuItem miExportPak;
    private ToolStripSeparator miWorldSep2;
    private ToolStripMenuItem miQuit;
    private ToolStripMenuItem miTools;
    private ToolStripMenuItem miExchangeWalls;
    private ToolStripMenuItem miWalls;
    private ToolStripMenuItem miImportWallTextures;
    private ToolStripMenuItem miDoors;
    private ToolStripMenuItem miImportDoorTextures;
    private ToolStripMenuItem miImportNextLevelDoor;
    private ToolStripMenuItem miFloorCeiling;
    private ToolStripMenuItem miImportFloorCeiling;
    private ToolStripMenuItem miEnemies;
    private ToolStripMenuItem miEnemyAnimations;
    private ToolStripMenuItem miEnemySetup;
    private ToolStripMenuItem miInGameItems;
    private ToolStripMenuItem miImportWeapons;
    private ToolStripMenuItem miImportAmmoHealth;
    private ToolStripMenuItem miImportKey;
    private ToolStripMenuItem miImportTreasures;
    private ToolStripMenuItem miSprites;
    private ToolStripMenuItem miImportSprites;
    private ToolStripMenuItem miGameBitmaps;
    private ToolStripMenuItem miOpenGameBitmapsFolder;
    private ToolStripMenuItem miImportGameBitmaps;
    private ToolStripMenuItem miSounds;
    private ToolStripMenuItem miImportSounds;
    private ToolStripMenuItem miSettings;
    private ToolStripMenuItem miSetPassword;
    private ToolStripMenuItem miGameSettings;
    private ToolStripMenuItem miInfoText;
    private ToolStripMenuItem miDefineInfoText;
    private ToolStripMenuItem miGame;
    private ToolStripMenuItem miIcon;
    private ToolStripMenuItem miCreateGame;
    private ToolStripMenuItem miExecuteGame;
    private ToolStripMenuItem miHelpMenu;
    private ToolStripMenuItem miHelp;
    private ToolStripMenuItem miAbout;
}

