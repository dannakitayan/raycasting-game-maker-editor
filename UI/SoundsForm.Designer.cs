namespace RaycastingGameMaker.UI;

partial class SoundsForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.titleLabel = new Label();
        this._list = new ComboBox();
        this._load = new Button();
        this._midi = new CheckBox();
        this.close = new Button();
        this.SuspendLayout();
        //
        // titleLabel
        //
        this.titleLabel.Text = "Import Sounds";
        this.titleLabel.Left = 130;
        this.titleLabel.Top = 10;
        this.titleLabel.Width = 190;
        this.titleLabel.Height = 24;
        this.titleLabel.TextAlign = ContentAlignment.TopCenter;
        this.titleLabel.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
        //
        // _list
        //
        this._list.DropDownStyle = ComboBoxStyle.DropDownList;
        this._list.Left = 20;
        this._list.Top = 60;
        this._list.Width = 160;
        this._list.MaxDropDownItems = 20;
        //
        // _load
        //
        this._load.Text = "Load Sound";
        this._load.Left = 190;
        this._load.Top = 60;
        this._load.Width = 170;
        this._load.Height = 22;
        this._load.Enabled = false;
        //
        // _midi
        //
        this._midi.Text = "use Midi Music in Levels";
        this._midi.Left = 50;
        this._midi.Top = 150;
        this._midi.AutoSize = true;
        //
        // close
        //
        this.close.Text = "close";
        this.close.Left = 200;
        this.close.Top = 205;
        this.close.Width = 70;
        this.close.Height = 22;
        this.close.DialogResult = DialogResult.Cancel;
        //
        // SoundsForm
        //
        this.Text = "Import Sounds";
        this.Font = new Font("Segoe UI", 8.5f);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.StartPosition = FormStartPosition.CenterParent;
        this.ClientSize = new Size(452, 244);
        this.Controls.Add(this.titleLabel);
        this.Controls.Add(this._list);
        this.Controls.Add(this._load);
        this.Controls.Add(this._midi);
        this.Controls.Add(this.close);
        this.CancelButton = this.close;
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private Label titleLabel;
    private ComboBox _list;
    private Button _load;
    private CheckBox _midi;
    private Button close;
}
