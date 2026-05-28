namespace WinFormsApp1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label    labelUsername;
        private System.Windows.Forms.Label    labelPassword;
        private System.Windows.Forms.TextBox  textBoxUsername;
        private System.Windows.Forms.TextBox  textBoxPassword;
        private System.Windows.Forms.Button   button1;
        private System.Windows.Forms.Button   button2;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            groupBox1       = new System.Windows.Forms.GroupBox { Visible = false };
            labelUsername   = new System.Windows.Forms.Label    { Visible = false };
            labelPassword   = new System.Windows.Forms.Label    { Visible = false };
            textBoxUsername = new System.Windows.Forms.TextBox  { Visible = false };
            textBoxPassword = new System.Windows.Forms.TextBox  { Visible = false };
            button1         = new System.Windows.Forms.Button   { Visible = false };
            button2         = new System.Windows.Forms.Button   { Visible = false };

            this.SetStyle(System.Windows.Forms.ControlStyles.UserPaint |
                          System.Windows.Forms.ControlStyles.AllPaintingInWmPaint |
                          System.Windows.Forms.ControlStyles.OptimizedDoubleBuffer, true);
            this.Paint += BaStaTheme.PaintBackground;
            this.ResizeRedraw = true;

            // brand — fixed top-left, no Anchor needed (never moves)
            var lblBrand = new System.Windows.Forms.Label
            {
                Text      = "BaSta",
                Font      = BaStaTheme.FontBrand,
                ForeColor = BaStaTheme.AccentPink,
                AutoSize  = true,
                Location  = new System.Drawing.Point(20, 16),
                BackColor = System.Drawing.Color.Transparent,
            };

            // top-right buttons — NO Anchor, repositioned only by Resize
            var btnTopLogin = new BaStaGhostButton
            {
                Text   = "Log In",
                Width  = 100,
                Height = 34,
            };
            var btnTopSignup = new BaStaButton
            {
                Text   = "Sign Up",
                Width  = 100,
                Height = 34,
            };
            btnTopLogin.Click  += (s, e) => button1_Click(s, e);
            btnTopSignup.Click += (s, e) => button2_Click(s, e);

            // login card
            var card = new System.Windows.Forms.Panel
            {
                Size      = new System.Drawing.Size(384, 420),
                BackColor = System.Drawing.Color.Transparent,
            };
            card.Paint += (s, e) =>
            {
                if (card.Width <= 0 || card.Height <= 0) return;
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                var r = new System.Drawing.Rectangle(0, 0, card.Width - 1, card.Height - 1);
                using var path  = BaStaTheme.RoundedRect(r, 22);
                using var brush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(55, 28, 82));
                using var pen   = new System.Drawing.Pen(System.Drawing.Color.FromArgb(80, 150, 90, 210), 1.5f);
                e.Graphics.FillPath(brush, path);
                e.Graphics.DrawPath(pen, path);
                card.Region = new System.Drawing.Region(path);
            };

            var lblTitle = new System.Windows.Forms.Label
            {
                Text      = "Welcome back",
                Font      = BaStaTheme.FontH1,
                ForeColor = BaStaTheme.TextPrimary,
                AutoSize  = false,
                Size      = new System.Drawing.Size(324, 46),
                Location  = new System.Drawing.Point(30, 28),
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                BackColor = System.Drawing.Color.Transparent,
            };
            var lblSub = new System.Windows.Forms.Label
            {
                Text      = "Please enter your details.",
                Font      = BaStaTheme.FontBody,
                ForeColor = BaStaTheme.TextMuted,
                AutoSize  = false,
                Size      = new System.Drawing.Size(324, 24),
                Location  = new System.Drawing.Point(30, 76),
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                BackColor = System.Drawing.Color.Transparent,
            };
            var lblName = new System.Windows.Forms.Label
            {
                Text      = "Name",
                Font      = BaStaTheme.FontBody,
                ForeColor = BaStaTheme.TextMuted,
                AutoSize  = true,
                Location  = new System.Drawing.Point(30, 116),
                BackColor = System.Drawing.Color.Transparent,
            };
            var inputName = new BaStaIconInput("👤", false, "Enter your name")
            {
                Size     = new System.Drawing.Size(324, 44),
                Location = new System.Drawing.Point(30, 136),
            };
            inputName.Inner.TextChanged += (s, e) => textBoxUsername.Text = inputName.Inner.Text;

            var lblPass = new System.Windows.Forms.Label
            {
                Text      = "Password",
                Font      = BaStaTheme.FontBody,
                ForeColor = BaStaTheme.TextMuted,
                AutoSize  = true,
                Location  = new System.Drawing.Point(30, 196),
                BackColor = System.Drawing.Color.Transparent,
            };
            var inputPass = new BaStaIconInput("🔒", true, "Enter password")
            {
                Size     = new System.Drawing.Size(324, 44),
                Location = new System.Drawing.Point(30, 216),
            };
            inputPass.Inner.TextChanged += (s, e) => textBoxPassword.Text = inputPass.Inner.Text;

            var lblForgot = new System.Windows.Forms.Label
            {
                Text      = "Forgot Password?",
                Font      = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Underline),
                ForeColor = BaStaTheme.AccentLilac,
                AutoSize  = true,
                Location  = new System.Drawing.Point(220, 272),
                Cursor    = System.Windows.Forms.Cursors.Hand,
                BackColor = System.Drawing.Color.Transparent,
            };
            var btnLogin = new BaStaButton
            {
                Text     = "Log In",
                Size     = new System.Drawing.Size(324, 48),
                Location = new System.Drawing.Point(30, 300),
            };
            btnLogin.Click += (s, e) => button1_Click(s, e);

            var lblLink = new System.Windows.Forms.Label
            {
                Text      = "Don't have an account?  Sign up",
                Font      = BaStaTheme.FontBody,
                ForeColor = BaStaTheme.TextMuted,
                AutoSize  = false,
                Size      = new System.Drawing.Size(324, 28),
                Location  = new System.Drawing.Point(30, 362),
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                Cursor    = System.Windows.Forms.Cursors.Hand,
                BackColor = System.Drawing.Color.Transparent,
            };
            lblLink.Click += (s, e) => button2_Click(s, e);

            card.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                lblTitle, lblSub, lblName, inputName,
                lblPass, inputPass, lblForgot, btnLogin, lblLink,
            });

            // Form
            this.ClientSize      = new System.Drawing.Size(870, 520);
            this.MinimumSize     = new System.Drawing.Size(600, 460);
            this.Text            = "BaSta — Login";
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.BackColor       = BaStaTheme.BgDeep;

            this.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                groupBox1, textBoxUsername, textBoxPassword, button1, button2,
                lblBrand, btnTopLogin, btnTopSignup, card,
            });

            // Single Resize handler — no Anchor conflict
            void Reposition()
            {
                const int RightPad = 16, Gap = 12;
                int signupX = ClientSize.Width - btnTopSignup.Width - RightPad;
                int loginX  = signupX - Gap - btnTopLogin.Width;
                // Guard: never let Log In button overlap the BaSta brand label
                loginX = Math.Max(lblBrand.Right + 20, loginX);
                btnTopSignup.Location = new System.Drawing.Point(signupX, 12);
                btnTopLogin.Location  = new System.Drawing.Point(loginX,  12);
                card.Location = new System.Drawing.Point(
                    (ClientSize.Width  - card.Width)  / 2,
                    (ClientSize.Height - card.Height) / 2 + 14);
            }
            // Do NOT call Reposition() here — lblBrand.Right is 0 until layout completes.
            // The Load event fires after layout, so measurements are valid there.
            this.Resize += (s, e) => Reposition();

            this.Load += (s, e) => { Reposition(); Form1_Load(s, e); };
            ResumeLayout(false);
        }
    }
}
