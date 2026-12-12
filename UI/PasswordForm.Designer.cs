namespace RaycastingGameMaker.UI;

partial class PasswordForm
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
        this._pw = new TextBox();
        this.ok = new Button();
        this.cancel = new Button();
        this.SuspendLayout();
        //
        // label1
        //
        this.label1.AutoSize = true;
        this.label1.Left = 30;
        this.label1.Top = 15;
        this.label1.Text = "Password (min 4 chars, case sensitive)";
        //
        // _pw
        //
        this._pw.Left = 30;
        this._pw.Top = 35;
        this._pw.Width = 200;
        this._pw.Height = 25;
        //
        // ok
        //
        this.ok.Text = "OK";
        this.ok.Left = 55;
        this.ok.Top = 85;
        this.ok.Width = 60;
        this.ok.Height = 25;
        //
        // cancel
        //
        this.cancel.Text = "Cancel";
        this.cancel.Left = 140;
        this.cancel.Top = 85;
        this.cancel.Width = 60;
        this.cancel.Height = 25;
        this.cancel.DialogResult = DialogResult.Cancel;
        //
        // PasswordForm
        //
        this.Text = "Set GamePak Password";
        this.Font = new Font("Segoe UI", 8.5f);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.StartPosition = FormStartPosition.CenterParent;
        this.ClientSize = new Size(258, 125);
        this.Controls.Add(this.label1);
        this.Controls.Add(this._pw);
        this.Controls.Add(this.ok);
        this.Controls.Add(this.cancel);
        this.AcceptButton = this.ok;
        this.CancelButton = this.cancel;
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private Label label1;
    private TextBox _pw;
    private Button ok;
    private Button cancel;
}
