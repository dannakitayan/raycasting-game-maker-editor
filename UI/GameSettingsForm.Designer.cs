namespace RaycastingGameMaker.UI;

partial class GameSettingsForm
{
    private void InitializeComponent()
    {
        this.frameTitle = new FrameBox();
        this.frameLevels = new FrameBox();
        this.frameDisplay = new FrameBox();
        this.frameWalkForward = new FrameBox();
        this.frameWalkBack = new FrameBox();
        this.frameMoveSide = new FrameBox();
        this.frameTurn = new FrameBox();
        this.frameLook = new FrameBox();
        this.frameShoot = new FrameBox();
        this.frameShader = new FrameBox();
        this.frameOpenDoor = new FrameBox();
        this.frameShowMap = new FrameBox();
        this.frameSensitivity = new FrameBox();
        this.frameScreenFx = new FrameBox();
        this.labelWindowTitle = new Label();
        this.labelGodMode = new Label();
        this.labelMaxLevels = new Label();
        this.labelLevelsRange = new Label();
        this.labelWalkForward = new Label();
        this.labelWalkBack = new Label();
        this.labelMoveLeft = new Label();
        this.labelMoveRight = new Label();
        this.labelTurnLeft = new Label();
        this.labelTurnRight = new Label();
        this.labelLookUp = new Label();
        this.labelLookDown = new Label();
        this.labelShoot = new Label();
        this.labelOpenDoor = new Label();
        this.labelShowMap = new Label();
        this.labelSensitivity = new Label();
        this.labelSensitivityRange = new Label();
        this.labelWalkForwardSpeed = new Label();
        this.labelWalkBackSpeed = new Label();
        this.labelMoveSideSpeed = new Label();
        this.labelTurnSpeed = new Label();
        this.labelLookSpeed = new Label();
        this.numMouseSensitivity = new TextBox();
        this.numWalkForwardSpeed = new TextBox();
        this.numWalkBackSpeed = new TextBox();
        this.numMoveSideSpeed = new TextBox();
        this.numTurnSpeed = new TextBox();
        this.numLookSpeed = new TextBox();
        this.flagWalkForwardMouse = new CheckBox();
        this.flagWalkBackMouse = new CheckBox();
        this.flagTurnMouse = new CheckBox();
        this.flagLookMouse = new CheckBox();
        this.flagUseShader = new CheckBox();
        this.flagRedScreen = new CheckBox();
        this.flagBrightScreen = new CheckBox();
        this.keyWalkForward = new ComboBox();
        this.keyWalkBack = new ComboBox();
        this.keyMoveLeft = new ComboBox();
        this.keyMoveRight = new ComboBox();
        this.keyTurnLeft = new ComboBox();
        this.keyTurnRight = new ComboBox();
        this.keyLookUp = new ComboBox();
        this.keyLookDown = new ComboBox();
        this.keyShoot = new ComboBox();
        this.keyOpenDoor = new ComboBox();
        this.keyShowMap = new ComboBox();
        this.use = new Button();
        this.cancel = new Button();
        this.SuspendLayout();
        //
        // frameTitle
        //
        this.frameTitle.Left = 17;
        this.frameTitle.Top = 8;
        this.frameTitle.Width = 445;
        this.frameTitle.Height = 30;
        //
        // frameLevels
        //
        this.frameLevels.Left = 17;
        this.frameLevels.Top = 48;
        this.frameLevels.Width = 233;
        this.frameLevels.Height = 30;
        //
        // frameDisplay
        //
        this.frameDisplay.Left = 259;
        this.frameDisplay.Top = 48;
        this.frameDisplay.Width = 203;
        this.frameDisplay.Height = 30;
        //
        // frameWalkForward
        //
        this.frameWalkForward.Left = 17;
        this.frameWalkForward.Top = 87;
        this.frameWalkForward.Width = 445;
        this.frameWalkForward.Height = 30;
        //
        // frameWalkBack
        //
        this.frameWalkBack.Left = 17;
        this.frameWalkBack.Top = 127;
        this.frameWalkBack.Width = 445;
        this.frameWalkBack.Height = 30;
        //
        // frameMoveSide
        //
        this.frameMoveSide.Left = 17;
        this.frameMoveSide.Top = 166;
        this.frameMoveSide.Width = 445;
        this.frameMoveSide.Height = 70;
        //
        // frameTurn
        //
        this.frameTurn.Left = 17;
        this.frameTurn.Top = 246;
        this.frameTurn.Width = 445;
        this.frameTurn.Height = 70;
        //
        // frameLook
        //
        this.frameLook.Left = 17;
        this.frameLook.Top = 326;
        this.frameLook.Width = 445;
        this.frameLook.Height = 70;
        //
        // frameShoot
        //
        this.frameShoot.Left = 17;
        this.frameShoot.Top = 411;
        this.frameShoot.Width = 233;
        this.frameShoot.Height = 30;
        //
        // frameShader
        //
        this.frameShader.Left = 259;
        this.frameShader.Top = 411;
        this.frameShader.Width = 203;
        this.frameShader.Height = 30;
        //
        // frameOpenDoor
        //
        this.frameOpenDoor.Left = 17;
        this.frameOpenDoor.Top = 451;
        this.frameOpenDoor.Width = 233;
        this.frameOpenDoor.Height = 30;
        //
        // frameShowMap
        //
        this.frameShowMap.Left = 259;
        this.frameShowMap.Top = 451;
        this.frameShowMap.Width = 203;
        this.frameShowMap.Height = 30;
        //
        // frameSensitivity
        //
        this.frameSensitivity.Left = 17;
        this.frameSensitivity.Top = 490;
        this.frameSensitivity.Width = 233;
        this.frameSensitivity.Height = 30;
        //
        // frameScreenFx
        //
        this.frameScreenFx.Left = 259;
        this.frameScreenFx.Top = 481;
        this.frameScreenFx.Width = 203;
        this.frameScreenFx.Height = 44;
        this.labelWindowTitle.Text = "Window Title";
        this.labelWindowTitle.Left = 24;
        this.labelWindowTitle.Top = 15;
        this.labelWindowTitle.AutoSize = true;
        this.labelGodMode.Text = "God Mode";
        this.labelGodMode.Left = 263;
        this.labelGodMode.Top = 15;
        this.labelGodMode.AutoSize = true;
        this.labelMaxLevels.Text = "Max. Levels";
        this.labelMaxLevels.Left = 24;
        this.labelMaxLevels.Top = 55;
        this.labelMaxLevels.AutoSize = true;
        this.labelLevelsRange.Text = "(1-20)";
        this.labelLevelsRange.Left = 180;
        this.labelLevelsRange.Top = 55;
        this.labelLevelsRange.AutoSize = true;
        this.labelWalkForward.Text = "walkforward";
        this.labelWalkForward.Left = 24;
        this.labelWalkForward.Top = 94;
        this.labelWalkForward.AutoSize = true;
        this.labelWalkBack.Text = "walkbackward";
        this.labelWalkBack.Left = 24;
        this.labelWalkBack.Top = 134;
        this.labelWalkBack.AutoSize = true;
        this.labelMoveLeft.Text = "moveleft";
        this.labelMoveLeft.Left = 24;
        this.labelMoveLeft.Top = 176;
        this.labelMoveLeft.AutoSize = true;
        this.labelMoveRight.Text = "moveright";
        this.labelMoveRight.Left = 24;
        this.labelMoveRight.Top = 216;
        this.labelMoveRight.AutoSize = true;
        this.labelTurnLeft.Text = "turn left";
        this.labelTurnLeft.Left = 24;
        this.labelTurnLeft.Top = 256;
        this.labelTurnLeft.AutoSize = true;
        this.labelTurnRight.Text = "turn right";
        this.labelTurnRight.Left = 24;
        this.labelTurnRight.Top = 296;
        this.labelTurnRight.AutoSize = true;
        this.labelLookUp.Text = "look up";
        this.labelLookUp.Left = 24;
        this.labelLookUp.Top = 336;
        this.labelLookUp.AutoSize = true;
        this.labelLookDown.Text = "look down";
        this.labelLookDown.Left = 24;
        this.labelLookDown.Top = 376;
        this.labelLookDown.AutoSize = true;
        this.labelShoot.Text = "Shoot";
        this.labelShoot.Left = 24;
        this.labelShoot.Top = 418;
        this.labelShoot.AutoSize = true;
        this.labelOpenDoor.Text = "Open Door";
        this.labelOpenDoor.Left = 24;
        this.labelOpenDoor.Top = 458;
        this.labelOpenDoor.AutoSize = true;
        this.labelShowMap.Text = "show Map";
        this.labelShowMap.Left = 266;
        this.labelShowMap.Top = 458;
        this.labelShowMap.AutoSize = true;
        this.labelSensitivity.Text = "Mouse Sensivity";
        this.labelSensitivity.Left = 24;
        this.labelSensitivity.Top = 497;
        this.labelSensitivity.AutoSize = true;
        this.labelSensitivityRange.Text = "(1-10)";
        this.labelSensitivityRange.Left = 180;
        this.labelSensitivityRange.Top = 497;
        this.labelSensitivityRange.AutoSize = true;
        this.labelWalkForwardSpeed.Text = "speed";
        this.labelWalkForwardSpeed.Left = 372;
        this.labelWalkForwardSpeed.Top = 94;
        this.labelWalkForwardSpeed.AutoSize = true;
        this.labelWalkBackSpeed.Text = "speed";
        this.labelWalkBackSpeed.Left = 372;
        this.labelWalkBackSpeed.Top = 134;
        this.labelWalkBackSpeed.AutoSize = true;
        this.labelMoveSideSpeed.Text = "speed";
        this.labelMoveSideSpeed.Left = 372;
        this.labelMoveSideSpeed.Top = 198;
        this.labelMoveSideSpeed.AutoSize = true;
        this.labelTurnSpeed.Text = "speed";
        this.labelTurnSpeed.Left = 372;
        this.labelTurnSpeed.Top = 278;
        this.labelTurnSpeed.AutoSize = true;
        this.labelLookSpeed.Text = "speed";
        this.labelLookSpeed.Left = 372;
        this.labelLookSpeed.Top = 356;
        this.labelLookSpeed.AutoSize = true;
        this._title.Left = 118;
        this._title.Top = 12;
        this._cheat.Left = 324;
        this._cheat.Top = 12;
        this._levels.Left = 118;
        this._levels.Top = 52;
        this.numMouseSensitivity.Width = 34;
        this.numMouseSensitivity.MaxLength = 2;
        this.numMouseSensitivity.Left = 118;
        this.numMouseSensitivity.Top = 494;
        this.numWalkForwardSpeed.Width = 24;
        this.numWalkForwardSpeed.MaxLength = 2;
        this.numWalkForwardSpeed.Left = 418;
        this.numWalkForwardSpeed.Top = 92;
        this.numWalkBackSpeed.Width = 24;
        this.numWalkBackSpeed.MaxLength = 2;
        this.numWalkBackSpeed.Left = 418;
        this.numWalkBackSpeed.Top = 132;
        this.numMoveSideSpeed.Width = 24;
        this.numMoveSideSpeed.MaxLength = 2;
        this.numMoveSideSpeed.Left = 418;
        this.numMoveSideSpeed.Top = 196;
        this.numTurnSpeed.Width = 24;
        this.numTurnSpeed.MaxLength = 2;
        this.numTurnSpeed.Left = 418;
        this.numTurnSpeed.Top = 276;
        this.numLookSpeed.Width = 24;
        this.numLookSpeed.MaxLength = 2;
        this.numLookSpeed.Left = 418;
        this.numLookSpeed.Top = 354;
        this._noBorder.Left = 273;
        this._noBorder.Top = 55;
        this._fullWindow.Left = 370;
        this._fullWindow.Top = 55;
        this.flagWalkForwardMouse.Text = "use Mouse";
        this.flagWalkForwardMouse.AutoSize = true;
        this.flagWalkForwardMouse.Left = 273;
        this.flagWalkForwardMouse.Top = 94;
        this.flagWalkBackMouse.Text = "use Mouse";
        this.flagWalkBackMouse.AutoSize = true;
        this.flagWalkBackMouse.Left = 273;
        this.flagWalkBackMouse.Top = 134;
        this.flagTurnMouse.Text = "use Mouse";
        this.flagTurnMouse.AutoSize = true;
        this.flagTurnMouse.Left = 268;
        this.flagTurnMouse.Top = 276;
        this.flagLookMouse.Text = "use Mouse";
        this.flagLookMouse.AutoSize = true;
        this.flagLookMouse.Left = 268;
        this.flagLookMouse.Top = 360;
        this.flagUseShader.Text = "use Shader";
        this.flagUseShader.AutoSize = true;
        this.flagUseShader.Left = 273;
        this.flagUseShader.Top = 418;
        this.flagRedScreen.Text = "Red Screen when hit by Enemy";
        this.flagRedScreen.AutoSize = true;
        this.flagRedScreen.Left = 266;
        this.flagRedScreen.Top = 484;
        this.flagBrightScreen.Text = "Bright Screen when found item";
        this.flagBrightScreen.AutoSize = true;
        this.flagBrightScreen.Left = 266;
        this.flagBrightScreen.Top = 502;
        this.keyWalkForward.DropDownStyle = ComboBoxStyle.DropDownList;
        this.keyWalkForward.Width = 108;
        this.keyWalkForward.Left = 118;
        this.keyWalkForward.Top = 91;
        this.keyWalkBack.DropDownStyle = ComboBoxStyle.DropDownList;
        this.keyWalkBack.Width = 108;
        this.keyWalkBack.Left = 118;
        this.keyWalkBack.Top = 131;
        this.keyMoveLeft.DropDownStyle = ComboBoxStyle.DropDownList;
        this.keyMoveLeft.Width = 108;
        this.keyMoveLeft.Left = 118;
        this.keyMoveLeft.Top = 172;
        this.keyMoveRight.DropDownStyle = ComboBoxStyle.DropDownList;
        this.keyMoveRight.Width = 108;
        this.keyMoveRight.Left = 118;
        this.keyMoveRight.Top = 212;
        this.keyTurnLeft.DropDownStyle = ComboBoxStyle.DropDownList;
        this.keyTurnLeft.Width = 108;
        this.keyTurnLeft.Left = 118;
        this.keyTurnLeft.Top = 252;
        this.keyTurnRight.DropDownStyle = ComboBoxStyle.DropDownList;
        this.keyTurnRight.Width = 108;
        this.keyTurnRight.Left = 118;
        this.keyTurnRight.Top = 292;
        this.keyLookUp.DropDownStyle = ComboBoxStyle.DropDownList;
        this.keyLookUp.Width = 108;
        this.keyLookUp.Left = 118;
        this.keyLookUp.Top = 332;
        this.keyLookDown.DropDownStyle = ComboBoxStyle.DropDownList;
        this.keyLookDown.Width = 108;
        this.keyLookDown.Left = 118;
        this.keyLookDown.Top = 372;
        this.keyShoot.DropDownStyle = ComboBoxStyle.DropDownList;
        this.keyShoot.Width = 108;
        this.keyShoot.Left = 118;
        this.keyShoot.Top = 415;
        this.keyOpenDoor.DropDownStyle = ComboBoxStyle.DropDownList;
        this.keyOpenDoor.Width = 108;
        this.keyOpenDoor.Left = 118;
        this.keyOpenDoor.Top = 455;
        this.keyShowMap.DropDownStyle = ComboBoxStyle.DropDownList;
        this.keyShowMap.Width = 105;
        this.keyShowMap.Left = 336;
        this.keyShowMap.Top = 455;
        //
        // use
        //
        this.use.Text = "use";
        this.use.Left = 180;
        this.use.Top = 536;
        this.use.Width = 52;
        this.use.Height = 22;
        //
        // cancel
        //
        this.cancel.Text = "cancel";
        this.cancel.Left = 259;
        this.cancel.Top = 536;
        this.cancel.Width = 52;
        this.cancel.Height = 22;
        this.cancel.DialogResult = DialogResult.Cancel;
        //
        // GameSettingsForm
        //
        this.Text = "Game Settings";
        this.Font = new Font("Segoe UI", 8.5f);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.StartPosition = FormStartPosition.CenterParent;
        this.ClientSize = new Size(478, 568);
        this.Controls.Add(this.labelWindowTitle);
        this.Controls.Add(this.labelGodMode);
        this.Controls.Add(this.labelMaxLevels);
        this.Controls.Add(this.labelLevelsRange);
        this.Controls.Add(this.labelWalkForward);
        this.Controls.Add(this.labelWalkBack);
        this.Controls.Add(this.labelMoveLeft);
        this.Controls.Add(this.labelMoveRight);
        this.Controls.Add(this.labelTurnLeft);
        this.Controls.Add(this.labelTurnRight);
        this.Controls.Add(this.labelLookUp);
        this.Controls.Add(this.labelLookDown);
        this.Controls.Add(this.labelShoot);
        this.Controls.Add(this.labelOpenDoor);
        this.Controls.Add(this.labelShowMap);
        this.Controls.Add(this.labelSensitivity);
        this.Controls.Add(this.labelSensitivityRange);
        this.Controls.Add(this.labelWalkForwardSpeed);
        this.Controls.Add(this.labelWalkBackSpeed);
        this.Controls.Add(this.labelMoveSideSpeed);
        this.Controls.Add(this.labelTurnSpeed);
        this.Controls.Add(this.labelLookSpeed);
        this.Controls.Add(this._title);
        this.Controls.Add(this._cheat);
        this.Controls.Add(this._levels);
        this.Controls.Add(this.numMouseSensitivity);
        this.Controls.Add(this.numWalkForwardSpeed);
        this.Controls.Add(this.numWalkBackSpeed);
        this.Controls.Add(this.numMoveSideSpeed);
        this.Controls.Add(this.numTurnSpeed);
        this.Controls.Add(this.numLookSpeed);
        this.Controls.Add(this._noBorder);
        this.Controls.Add(this._fullWindow);
        this.Controls.Add(this.flagWalkForwardMouse);
        this.Controls.Add(this.flagWalkBackMouse);
        this.Controls.Add(this.flagTurnMouse);
        this.Controls.Add(this.flagLookMouse);
        this.Controls.Add(this.flagUseShader);
        this.Controls.Add(this.flagRedScreen);
        this.Controls.Add(this.flagBrightScreen);
        this.Controls.Add(this.keyWalkForward);
        this.Controls.Add(this.keyWalkBack);
        this.Controls.Add(this.keyMoveLeft);
        this.Controls.Add(this.keyMoveRight);
        this.Controls.Add(this.keyTurnLeft);
        this.Controls.Add(this.keyTurnRight);
        this.Controls.Add(this.keyLookUp);
        this.Controls.Add(this.keyLookDown);
        this.Controls.Add(this.keyShoot);
        this.Controls.Add(this.keyOpenDoor);
        this.Controls.Add(this.keyShowMap);
        this.Controls.Add(this.use);
        this.Controls.Add(this.cancel);
        this.Controls.Add(this.frameTitle);
        this.Controls.Add(this.frameLevels);
        this.Controls.Add(this.frameDisplay);
        this.Controls.Add(this.frameWalkForward);
        this.Controls.Add(this.frameWalkBack);
        this.Controls.Add(this.frameMoveSide);
        this.Controls.Add(this.frameTurn);
        this.Controls.Add(this.frameLook);
        this.Controls.Add(this.frameShoot);
        this.Controls.Add(this.frameShader);
        this.Controls.Add(this.frameOpenDoor);
        this.Controls.Add(this.frameShowMap);
        this.Controls.Add(this.frameSensitivity);
        this.Controls.Add(this.frameScreenFx);
        // frames added last so they naturally sit behind the controls placed inside them
        this.AcceptButton = this.use;
        this.CancelButton = this.cancel;
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private FrameBox frameTitle;
    private FrameBox frameLevels;
    private FrameBox frameDisplay;
    private FrameBox frameWalkForward;
    private FrameBox frameWalkBack;
    private FrameBox frameMoveSide;
    private FrameBox frameTurn;
    private FrameBox frameLook;
    private FrameBox frameShoot;
    private FrameBox frameShader;
    private FrameBox frameOpenDoor;
    private FrameBox frameShowMap;
    private FrameBox frameSensitivity;
    private FrameBox frameScreenFx;
    private Label labelWindowTitle;
    private Label labelGodMode;
    private Label labelMaxLevels;
    private Label labelLevelsRange;
    private Label labelWalkForward;
    private Label labelWalkBack;
    private Label labelMoveLeft;
    private Label labelMoveRight;
    private Label labelTurnLeft;
    private Label labelTurnRight;
    private Label labelLookUp;
    private Label labelLookDown;
    private Label labelShoot;
    private Label labelOpenDoor;
    private Label labelShowMap;
    private Label labelSensitivity;
    private Label labelSensitivityRange;
    private Label labelWalkForwardSpeed;
    private Label labelWalkBackSpeed;
    private Label labelMoveSideSpeed;
    private Label labelTurnSpeed;
    private Label labelLookSpeed;
    private TextBox numMouseSensitivity;
    private TextBox numWalkForwardSpeed;
    private TextBox numWalkBackSpeed;
    private TextBox numMoveSideSpeed;
    private TextBox numTurnSpeed;
    private TextBox numLookSpeed;
    private CheckBox flagWalkForwardMouse;
    private CheckBox flagWalkBackMouse;
    private CheckBox flagTurnMouse;
    private CheckBox flagLookMouse;
    private CheckBox flagUseShader;
    private CheckBox flagRedScreen;
    private CheckBox flagBrightScreen;
    private ComboBox keyWalkForward;
    private ComboBox keyWalkBack;
    private ComboBox keyMoveLeft;
    private ComboBox keyMoveRight;
    private ComboBox keyTurnLeft;
    private ComboBox keyTurnRight;
    private ComboBox keyLookUp;
    private ComboBox keyLookDown;
    private ComboBox keyShoot;
    private ComboBox keyOpenDoor;
    private ComboBox keyShowMap;
    private Button use;
    private Button cancel;
}

