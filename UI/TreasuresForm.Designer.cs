namespace RaycastingGameMaker.UI;

partial class TreasuresForm
{
    private void InitializeComponent()
    {
        this.frame = new FrameBox();
        this.pic0 = new RaisedButton();
        this.pts0 = new TextBox();
        this.labelPoints0 = new Label();
        this.pic1 = new RaisedButton();
        this.pts1 = new TextBox();
        this.labelPoints1 = new Label();
        this.pic2 = new RaisedButton();
        this.pts2 = new TextBox();
        this.labelPoints2 = new Label();
        this.pic3 = new RaisedButton();
        this.pts3 = new TextBox();
        this.labelPoints3 = new Label();
        this.pic4 = new RaisedButton();
        this.pts4 = new TextBox();
        this.labelPoints4 = new Label();
        this.use = new Button();
        this.cancel = new Button();
        this.SuspendLayout();
        //
        // frame
        //
        this.frame.Text = "Treasures (max. 9000 Points)";
        this.frame.Left = 17;
        this.frame.Top = 22;
        this.frame.Width = 166;
        this.frame.Height = 252;
        //
        // treasure 1
        //
        this.pic0.Left = 36;
        this.pic0.Top = 40;
        this.pic0.Width = 28;
        this.pic0.Height = 28;
        this.pic0.Padding = new Padding(0);
        this.pic0.Margin = new Padding(0);
        this.pic0.Cursor = Cursors.Hand;
        this.pic0.TabStop = false;
        this.pts0.Left = 76;
        this.pts0.Top = 43;
        this.pts0.Width = 42;
        this.pts0.MaxLength = 4;
        this.labelPoints0.Text = "Points";
        this.labelPoints0.Left = 130;
        this.labelPoints0.Top = 47;
        this.labelPoints0.AutoSize = true;
        //
        // treasure 2
        //
        this.pic1.Left = 36;
        this.pic1.Top = 86;
        this.pic1.Width = 28;
        this.pic1.Height = 28;
        this.pic1.Padding = new Padding(0);
        this.pic1.Margin = new Padding(0);
        this.pic1.Cursor = Cursors.Hand;
        this.pic1.TabStop = false;
        this.pts1.Left = 76;
        this.pts1.Top = 89;
        this.pts1.Width = 42;
        this.pts1.MaxLength = 4;
        this.labelPoints1.Text = "Points";
        this.labelPoints1.Left = 130;
        this.labelPoints1.Top = 93;
        this.labelPoints1.AutoSize = true;
        //
        // treasure 3
        //
        this.pic2.Left = 36;
        this.pic2.Top = 132;
        this.pic2.Width = 28;
        this.pic2.Height = 28;
        this.pic2.Padding = new Padding(0);
        this.pic2.Margin = new Padding(0);
        this.pic2.Cursor = Cursors.Hand;
        this.pic2.TabStop = false;
        this.pts2.Left = 76;
        this.pts2.Top = 135;
        this.pts2.Width = 42;
        this.pts2.MaxLength = 4;
        this.labelPoints2.Text = "Points";
        this.labelPoints2.Left = 130;
        this.labelPoints2.Top = 139;
        this.labelPoints2.AutoSize = true;
        //
        // treasure 4
        //
        this.pic3.Left = 36;
        this.pic3.Top = 178;
        this.pic3.Width = 28;
        this.pic3.Height = 28;
        this.pic3.Padding = new Padding(0);
        this.pic3.Margin = new Padding(0);
        this.pic3.Cursor = Cursors.Hand;
        this.pic3.TabStop = false;
        this.pts3.Left = 76;
        this.pts3.Top = 181;
        this.pts3.Width = 42;
        this.pts3.MaxLength = 4;
        this.labelPoints3.Text = "Points";
        this.labelPoints3.Left = 130;
        this.labelPoints3.Top = 185;
        this.labelPoints3.AutoSize = true;
        //
        // treasure 5
        //
        this.pic4.Left = 36;
        this.pic4.Top = 224;
        this.pic4.Width = 28;
        this.pic4.Height = 28;
        this.pic4.Padding = new Padding(0);
        this.pic4.Margin = new Padding(0);
        this.pic4.Cursor = Cursors.Hand;
        this.pic4.TabStop = false;
        this.pts4.Left = 76;
        this.pts4.Top = 227;
        this.pts4.Width = 42;
        this.pts4.MaxLength = 4;
        this.labelPoints4.Text = "Points";
        this.labelPoints4.Left = 130;
        this.labelPoints4.Top = 231;
        this.labelPoints4.AutoSize = true;
        //
        // use
        //
        this.use.Text = "use";
        this.use.Left = 36;
        this.use.Top = 288;
        this.use.Width = 46;
        this.use.Height = 24;
        //
        // cancel
        //
        this.cancel.Text = "cancel";
        this.cancel.Left = 104;
        this.cancel.Top = 288;
        this.cancel.Width = 52;
        this.cancel.Height = 24;
        this.cancel.DialogResult = DialogResult.Cancel;
        //
        // TreasuresForm
        //
        this.Text = "Import Treasures";
        this.Font = new Font("Segoe UI", 8.5f);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.StartPosition = FormStartPosition.CenterParent;
        this.ClientSize = new Size(200, 320);
        this.Controls.Add(this.pic0);
        this.Controls.Add(this.pts0);
        this.Controls.Add(this.labelPoints0);
        this.Controls.Add(this.pic1);
        this.Controls.Add(this.pts1);
        this.Controls.Add(this.labelPoints1);
        this.Controls.Add(this.pic2);
        this.Controls.Add(this.pts2);
        this.Controls.Add(this.labelPoints2);
        this.Controls.Add(this.pic3);
        this.Controls.Add(this.pts3);
        this.Controls.Add(this.labelPoints3);
        this.Controls.Add(this.pic4);
        this.Controls.Add(this.pts4);
        this.Controls.Add(this.labelPoints4);
        this.Controls.Add(this.use);
        this.Controls.Add(this.cancel);
        this.Controls.Add(this.frame); // added last so it naturally sits behind the pictures/points
        this.AcceptButton = this.use;
        this.CancelButton = this.cancel;
        this.ResumeLayout(false);
    }

    private FrameBox frame;
    private Label labelPoints0;
    private Label labelPoints1;
    private Label labelPoints2;
    private Label labelPoints3;
    private Label labelPoints4;
    private Button use;
    private Button cancel;
    private Button pic0;
    private Button pic1;
    private Button pic2;
    private Button pic3;
    private Button pic4;
    private TextBox pts0;
    private TextBox pts1;
    private TextBox pts2;
    private TextBox pts3;
    private TextBox pts4;
}

