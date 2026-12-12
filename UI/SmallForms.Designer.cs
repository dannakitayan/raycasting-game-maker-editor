namespace RaycastingGameMaker.UI;

partial class LevelNumberForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.label1 = new Label();
        this._num = new TextBox();
        this.ok = new Button();
        this.cancel = new Button();
        this.SuspendLayout();
        //
        // label1
        //
        this.label1.AutoSize = true;
        this.label1.Left = 20;
        this.label1.Top = 25;
        //
        // _num
        //
        this._num.Left = 75;
        this._num.Top = 50;
        this._num.Width = 28;
        this._num.MaxLength = 2;
        //
        // ok
        //
        this.ok.Left = 20;
        this.ok.Top = 85;
        this.ok.Width = 60;
        this.ok.Height = 22;
        //
        // cancel
        //
        this.cancel.Text = "cancel";
        this.cancel.Left = 90;
        this.cancel.Top = 85;
        this.cancel.Width = 60;
        this.cancel.Height = 22;
        this.cancel.DialogResult = DialogResult.Cancel;
        //
        // LevelNumberForm
        //
        this.Font = new Font("Segoe UI", 8.5f);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.StartPosition = FormStartPosition.CenterParent;
        this.ClientSize = new Size(170, 120);
        this.Controls.Add(this.label1);
        this.Controls.Add(this._num);
        this.Controls.Add(this.ok);
        this.Controls.Add(this.cancel);
        this.AcceptButton = this.ok;
        this.CancelButton = this.cancel;
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private Label label1;
    private TextBox _num;
    private Button ok;
    private Button cancel;
}

partial class AboutForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.pic = new PictureBox();
        this.SuspendLayout();
        //
        // pic
        //
        this.pic.Dock = DockStyle.Fill;
        this.pic.SizeMode = PictureBoxSizeMode.Normal;
        //
        // AboutForm
        //
        this.Text = "Info";
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.ClientSize = new Size(280, 174);
        this.Controls.Add(this.pic);
        this.ResumeLayout(false);
    }

    private PictureBox pic;
}

partial class InfoTextForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.label1 = new Label();
        this._text = new TextBox();
        this.ok = new Button();
        this.cancel = new Button();
        this.SuspendLayout();
        //
        // label1
        //
        this.label1.Left = 25;
        this.label1.Top = 8;
        this.label1.Width = 350;
        this.label1.Height = 52;
        this.label1.Text = "The Infotext appears in the info menu of the game window. If the text is empty, the menu will be hidden! " +
                            "The Infotext is not visible in Fullscreen or Fullwindow mode!";
        //
        // _text
        //
        this._text.Multiline = true;
        this._text.ScrollBars = ScrollBars.Vertical;
        this._text.AcceptsReturn = true;
        this._text.Left = 15;
        this._text.Top = 65;
        this._text.Width = 370;
        this._text.Height = 220;
        //
        // ok
        //
        this.ok.Text = "ok";
        this.ok.Left = 140;
        this.ok.Top = 300;
        this.ok.Width = 55;
        this.ok.Height = 22;
        //
        // cancel
        //
        this.cancel.Text = "cancel";
        this.cancel.Left = 205;
        this.cancel.Top = 300;
        this.cancel.Width = 55;
        this.cancel.Height = 22;
        this.cancel.DialogResult = DialogResult.Cancel;
        //
        // InfoTextForm
        //
        this.Text = "";
        this.Font = new Font("Segoe UI", 8.5f);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.StartPosition = FormStartPosition.CenterParent;
        this.ClientSize = new Size(400, 330);
        this.Controls.Add(this.label1);
        this.Controls.Add(this._text);
        this.Controls.Add(this.ok);
        this.Controls.Add(this.cancel);
        this.CancelButton = this.cancel;
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private Label label1;
    private TextBox _text;
    private Button ok;
    private Button cancel;
}

partial class ImportingForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.label1 = new Label();
        this._bar = new ProgressBar();
        this.SuspendLayout();
        //
        // label1
        //
        this.label1.AutoSize = true;
        this.label1.Left = 20;
        this.label1.Top = 14;
        this.label1.Text = "Importing...";
        //
        // _bar
        //
        this._bar.Left = 20;
        this._bar.Top = 40;
        this._bar.Width = 260;
        this._bar.Height = 20;
        //
        // ImportingForm
        //
        this.Text = "Info";
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.ControlBox = false;
        this.StartPosition = FormStartPosition.CenterParent;
        this.ClientSize = new Size(300, 80);
        this.Controls.Add(this.label1);
        this.Controls.Add(this._bar);
        this.ResumeLayout(false);
    }

    private Label label1;
    private ProgressBar _bar;
}
