namespace MiniSupermarket.WinForms
{
    partial class FormLogin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelBrand = new Panel();
            lblBrandLogo = new Label();
            lblBrandSubtitle = new Label();
            panelForm = new Panel();
            lblTitle = new Label();
            lblUser = new Label();
            txtUser = new TextBox();
            lblPass = new Label();
            txtPass = new TextBox();
            btnLogin = new Button();

            panelBrand.SuspendLayout();
            panelForm.SuspendLayout();
            SuspendLayout();

            // panelBrand
            panelBrand.BackColor = Color.FromArgb(20, 120, 75);
            panelBrand.Dock = DockStyle.Left;
            panelBrand.Size = new Size(300, 440);
            panelBrand.Controls.Add(lblBrandLogo);
            panelBrand.Controls.Add(lblBrandSubtitle);

            lblBrandLogo.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblBrandLogo.ForeColor = Color.White;
            lblBrandLogo.Location = new Point(24, 155);
            lblBrandLogo.Size = new Size(252, 48);
            lblBrandLogo.Text = "🌿 GreenMart";
            lblBrandLogo.TextAlign = ContentAlignment.MiddleCenter;

            lblBrandSubtitle.Font = new Font("Segoe UI", 10.5F);
            lblBrandSubtitle.ForeColor = Color.FromArgb(209, 250, 229);
            lblBrandSubtitle.Location = new Point(24, 210);
            lblBrandSubtitle.Size = new Size(252, 50);
            lblBrandSubtitle.Text = "Hệ thống Quản lý Bán lẻ\n& Tồn kho Siêu thị Mini";
            lblBrandSubtitle.TextAlign = ContentAlignment.TopCenter;

            // panelForm
            panelForm.BackColor = Color.White;
            panelForm.Dock = DockStyle.Fill;
            panelForm.Controls.Add(lblTitle);
            panelForm.Controls.Add(lblUser);
            panelForm.Controls.Add(txtUser);
            panelForm.Controls.Add(lblPass);
            panelForm.Controls.Add(txtPass);
            panelForm.Controls.Add(btnLogin);

            // lblTitle
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(24, 30, 48);
            lblTitle.Location = new Point(60, 62);
            lblTitle.Size = new Size(380, 36);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "ĐĂNG NHẬP HỆ THỐNG";

            // lblUser
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUser.ForeColor = Color.FromArgb(55, 65, 81);
            lblUser.Location = new Point(60, 130);
            lblUser.Name = "lblUser";
            lblUser.TabIndex = 1;
            lblUser.Text = "Tài khoản";

            // txtUser
            txtUser.BorderStyle = BorderStyle.FixedSingle;
            txtUser.Font = new Font("Segoe UI", 11F);
            txtUser.Location = new Point(60, 158);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(380, 27);
            txtUser.TabIndex = 0;

            // lblPass
            lblPass.AutoSize = true;
            lblPass.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPass.ForeColor = Color.FromArgb(55, 65, 81);
            lblPass.Location = new Point(60, 208);
            lblPass.Name = "lblPass";
            lblPass.TabIndex = 2;
            lblPass.Text = "Mật khẩu";

            // txtPass
            txtPass.BorderStyle = BorderStyle.FixedSingle;
            txtPass.Font = new Font("Segoe UI", 11F);
            txtPass.Location = new Point(60, 236);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(380, 27);
            txtPass.TabIndex = 1;
            txtPass.UseSystemPasswordChar = true;

            // btnLogin
            btnLogin.BackColor = Color.FromArgb(20, 120, 75);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(60, 296);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(380, 42);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "ĐĂNG NHẬP";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;

            // FormLogin
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 440);
            Controls.Add(panelForm);
            Controls.Add(panelBrand);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập hệ thống - GreenMart";

            panelBrand.ResumeLayout(false);
            panelForm.ResumeLayout(false);
            panelForm.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelBrand = null!;
        private Label lblBrandLogo = null!;
        private Label lblBrandSubtitle = null!;
        private Panel panelForm = null!;
        private Label lblTitle = null!;
        private Label lblUser = null!;
        private Label lblPass = null!;
        private TextBox txtUser = null!;
        private TextBox txtPass = null!;
        private Button btnLogin = null!;
    }
}
