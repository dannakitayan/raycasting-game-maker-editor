using RaycastingGameMaker.Core;

namespace RaycastingGameMaker.UI;

/// <summary>"Set GamePak Password" (original window 258 x 140): min 4 characters, case sensitive, stored in pakpassword.txt.</summary>
public sealed partial class PasswordForm : ThemedForm
{
    private readonly Workspace _ws;

    /// <summary>Used by the Visual Studio form designer only; the real window always needs a Workspace.</summary>
    public PasswordForm() => InitializeComponent();

    public PasswordForm(Workspace ws) : this()
    {
        _ws = ws;
        _pw.Text = ws.EnsurePassword();
        ok.Click += (_, _) =>
        {
            if (_pw.Text.Length < 4)
            {
                MessageBox.Show(this, "invalid Password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _pw.Focus();
                return; // the window stays open, like in the original
            }
            _ws.SetPassword(_pw.Text);
            DialogResult = DialogResult.OK;
        };
    }
}
