namespace RaycastingGameMaker.UI;

partial class AmmoHealthForm
{
    private void InitializeComponent()
    {
        this.frameAmmo = new FrameBox();
        this.frameHealth = new FrameBox();
        this._ammoPic = new RaisedButton();
        this._ammo = new TextBox();
        this._healthPic = new RaisedButton();
        this._health = new TextBox();
        this.labelAmmoPack = new Label();
        this.labelHealthPack = new Label();
        this.use = new Button();
        this.cancel = new Button();
        this.SuspendLayout();
        //
        // frameAmmo
        //
        this.frameAmmo.Text = "Ammo (1-99)";
        this.frameAmmo.Left = 20;
        this.frameAmmo.Top = 30;
        this.frameAmmo.Width = 205;
        this.frameAmmo.Height = 55;
        //
        // frameHealth
        //
        this.frameHealth.Text = "Health (1-100)";
        this.frameHealth.Left = 20;
        this.frameHealth.Top = 90;
        this.frameHealth.Width = 205;
        this.frameHealth.Height = 55;
        //
        // _ammoPic / _ammo (created as field initializers in AmmoHealthForm.cs; only positioned and parented here)
        //
        this._ammoPic.Left = 35;
        this._ammoPic.Top = 47;
        this._ammoPic.Width = 28;
        this._ammoPic.Height = 28;
        this._ammoPic.Padding = new Padding(0);
        this._ammoPic.Margin = new Padding(0);
        this._ammoPic.Cursor = Cursors.Hand;
        this._ammoPic.TabStop = false;
        this._ammo.Left = 78;
        this._ammo.Top = 52;
        this._ammo.Width = 28;
        this._ammo.MaxLength = 2;
        //
        // _healthPic / _health
        //
        this._healthPic.Left = 35;
        this._healthPic.Top = 107;
        this._healthPic.Width = 28;
        this._healthPic.Height = 28;
        this._healthPic.Padding = new Padding(0);
        this._healthPic.Margin = new Padding(0);
        this._healthPic.Cursor = Cursors.Hand;
        this._healthPic.TabStop = false;
        this._health.Left = 78;
        this._health.Top = 112;
        this._health.Width = 28;
        this._health.MaxLength = 3;
        //
        // labelAmmoPack
        //
        this.labelAmmoPack.AutoSize = true;
        this.labelAmmoPack.Text = "Size of Ammopack";
        this.labelAmmoPack.Left = 112;
        this.labelAmmoPack.Top = 55;
        //
        // labelHealthPack
        //
        this.labelHealthPack.AutoSize = true;
        this.labelHealthPack.Text = "Size of Healthpack";
        this.labelHealthPack.Left = 112;
        this.labelHealthPack.Top = 115;
        //
        // use
        //
        this.use.Text = "use";
        this.use.Left = 55;
        this.use.Top = 175;
        this.use.Width = 52;
        this.use.Height = 24;
        //
        // cancel
        //
        this.cancel.Text = "cancel";
        this.cancel.Left = 145;
        this.cancel.Top = 175;
        this.cancel.Width = 52;
        this.cancel.Height = 24;
        this.cancel.DialogResult = DialogResult.Cancel;
        //
        // AmmoHealthForm
        //
        this.Text = "Size of Ammo- and Healthpacks";
        this.Font = new Font("Segoe UI", 8.5f);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.StartPosition = FormStartPosition.CenterParent;
        this.ClientSize = new Size(246, 212);
        this.Controls.Add(this._ammoPic);
        this.Controls.Add(this._ammo);
        this.Controls.Add(this._healthPic);
        this.Controls.Add(this._health);
        this.Controls.Add(this.labelAmmoPack);
        this.Controls.Add(this.labelHealthPack);
        this.Controls.Add(this.use);
        this.Controls.Add(this.cancel);
        this.Controls.Add(this.frameAmmo);
        this.Controls.Add(this.frameHealth);
        this.AcceptButton = this.use;
        this.CancelButton = this.cancel;
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private FrameBox frameAmmo;
    private FrameBox frameHealth;
    private Button _ammoPic;
    private TextBox _ammo;
    private Button _healthPic;
    private TextBox _health;
    private Label labelAmmoPack;
    private Label labelHealthPack;
    private Button use;
    private Button cancel;
}
