namespace RaycastingGameMaker.UI;

partial class ReplaceWallsForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.frameReplace = new FrameBox();
        this.frameFill = new FrameBox();
        this.frameFillBorder = new FrameBox();
        this.labelReplaceWall = new Label();
        this.labelWithWall = new Label();
        this.labelFillWall = new Label();
        this.labelFillBorderWall = new Label();
        this.labelErase = new Label();
        this._from = new TextBox();
        this._to = new TextBox();
        this._fill = new TextBox();
        this._border = new TextBox();
        this.replaceButton = new Button();
        this.fillButton = new Button();
        this.fillBorderButton = new Button();
        this.close = new Button();
        this.SuspendLayout();
        //
        // frameReplace
        //
        this.frameReplace.Text = "Replace Walls";
        this.frameReplace.Left = 30;
        this.frameReplace.Top = 54;
        this.frameReplace.Width = 346;
        this.frameReplace.Height = 44;
        //
        // frameFill
        //
        this.frameFill.Text = "Fill World with Walls, don't replace existing";
        this.frameFill.Left = 30;
        this.frameFill.Top = 110;
        this.frameFill.Width = 346;
        this.frameFill.Height = 34;
        //
        // frameFillBorder
        //
        this.frameFillBorder.Text = "Fill Border with Walls and replace existing Walls";
        this.frameFillBorder.Left = 30;
        this.frameFillBorder.Top = 167;
        this.frameFillBorder.Width = 346;
        this.frameFillBorder.Height = 34;
        //
        // labelReplaceWall
        //
        this.labelReplaceWall.AutoSize = true;
        this.labelReplaceWall.Text = "Replace Wall";
        this.labelReplaceWall.Left = 40;
        this.labelReplaceWall.Top = 71;
        //
        // labelWithWall
        //
        this.labelWithWall.AutoSize = true;
        this.labelWithWall.Text = "with Wall";
        this.labelWithWall.Left = 170;
        this.labelWithWall.Top = 71;
        //
        // labelFillWall
        //
        this.labelFillWall.AutoSize = true;
        this.labelFillWall.Text = "Wall";
        this.labelFillWall.Left = 80;
        this.labelFillWall.Top = 127;
        //
        // labelFillBorderWall
        //
        this.labelFillBorderWall.AutoSize = true;
        this.labelFillBorderWall.Text = "Wall";
        this.labelFillBorderWall.Left = 80;
        this.labelFillBorderWall.Top = 184;
        //
        // labelErase
        //
        this.labelErase.AutoSize = true;
        this.labelErase.Text = "Wall 0 = erase Wall";
        this.labelErase.Left = 30;
        this.labelErase.Top = 222;
        //
        // _from
        //
        this._from.Width = 26;
        this._from.Height = 20;
        this._from.MaxLength = 2;
        this._from.Text = "0";
        this._from.Left = 117;
        this._from.Top = 70;
        //
        // _to
        //
        this._to.Width = 26;
        this._to.Height = 20;
        this._to.MaxLength = 2;
        this._to.Text = "0";
        this._to.Left = 226;
        this._to.Top = 70;
        //
        // _fill
        //
        this._fill.Width = 26;
        this._fill.Height = 20;
        this._fill.MaxLength = 2;
        this._fill.Text = "0";
        this._fill.Left = 117;
        this._fill.Top = 126;
        //
        // _border
        //
        this._border.Width = 26;
        this._border.Height = 20;
        this._border.MaxLength = 2;
        this._border.Text = "0";
        this._border.Left = 117;
        this._border.Top = 183;
        //
        // replaceButton
        //
        this.replaceButton.Text = "Replace";
        this.replaceButton.Width = 68;
        this.replaceButton.Height = 20;
        this.replaceButton.Left = 277;
        this.replaceButton.Top = 70;
        //
        // fillButton
        //
        this.fillButton.Text = "Fill";
        this.fillButton.Width = 68;
        this.fillButton.Height = 20;
        this.fillButton.Left = 277;
        this.fillButton.Top = 126;
        //
        // fillBorderButton
        //
        this.fillBorderButton.Text = "Fill Border";
        this.fillBorderButton.Width = 68;
        this.fillBorderButton.Height = 20;
        this.fillBorderButton.Left = 277;
        this.fillBorderButton.Top = 183;
        //
        // close
        //
        this.close.Text = "close";
        this.close.Left = 178;
        this.close.Top = 242;
        this.close.Width = 52;
        this.close.Height = 22;
        this.close.DialogResult = DialogResult.Cancel;
        //
        // ReplaceWallsForm
        //
        this.Text = "Replace Walls";
        this.Font = new Font("Segoe UI", 8.5f);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.StartPosition = FormStartPosition.CenterParent;
        this.ClientSize = new Size(406, 276);
        this.Controls.Add(this.labelReplaceWall);
        this.Controls.Add(this.labelWithWall);
        this.Controls.Add(this.labelFillWall);
        this.Controls.Add(this.labelFillBorderWall);
        this.Controls.Add(this.labelErase);
        this.Controls.Add(this._from);
        this.Controls.Add(this._to);
        this.Controls.Add(this._fill);
        this.Controls.Add(this._border);
        this.Controls.Add(this.replaceButton);
        this.Controls.Add(this.fillButton);
        this.Controls.Add(this.fillBorderButton);
        this.Controls.Add(this.close);
        this.Controls.Add(this.frameReplace);
        this.Controls.Add(this.frameFill);
        this.Controls.Add(this.frameFillBorder);
        // frames added last so they naturally sit behind the controls placed inside them
        this.CancelButton = this.close;
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private FrameBox frameReplace;
    private FrameBox frameFill;
    private FrameBox frameFillBorder;
    private Label labelReplaceWall;
    private Label labelWithWall;
    private Label labelFillWall;
    private Label labelFillBorderWall;
    private Label labelErase;
    private TextBox _from;
    private TextBox _to;
    private TextBox _fill;
    private TextBox _border;
    private Button replaceButton;
    private Button fillButton;
    private Button fillBorderButton;
    private Button close;
}
