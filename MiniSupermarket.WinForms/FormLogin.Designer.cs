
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
            lblTitle = new Label();
            lblUser = new Label();
            lblPass = new Label();
            txtUser = new TextBox();
            txtPass = new TextBox();
            btnLogin = new Button();

            SuspendLayout();

            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.Black;
            lblTitle.Location = new Point(27, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(300, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "ĐĂNG NHẬP HỆ THỐNG";

            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI", 9F);
            lblUser.ForeColor = Color.Black;
            lblUser.Location = new Point(100, 130);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(65, 15);
            lblUser.TabIndex = 1;
            lblUser.Text = "Tài khoản:";

            // 
            // txtUser
            // 
            txtUser.Font = new Font("Segoe UI", 9F);
            txtUser.Location = new Point(220, 125);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(400, 23);
            txtUser.TabIndex = 0;
            txtUser.BorderStyle = BorderStyle.FixedSingle;

            // 
            // lblPass
            // 
            lblPass.AutoSize = true;
            lblPass.Font = new Font("Segoe UI", 9F);
            lblPass.ForeColor = Color.Black;
            lblPass.Location = new Point(100, 185);
            lblPass.Name = "lblPass";
            lblPass.Size = new Size(61, 15);
            lblPass.TabIndex = 2;
            lblPass.Text = "Mật khẩu:";

            // 
            // txtPass
            // 
            txtPass.Font = new Font("Segoe UI", 9F);
            txtPass.Location = new Point(220, 180);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(400, 23);
            txtPass.TabIndex = 1;
            txtPass.BorderStyle = BorderStyle.FixedSingle;
            txtPass.UseSystemPasswordChar = true;

            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Standard;
            btnLogin.Font = new Font("Segoe UI", 9F);
            btnLogin.ForeColor = Color.Black;
            btnLogin.Location = new Point(220, 250);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(150, 32);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "Đăng nhập";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Click += btnLogin_Click;

            // 
            // FormLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 240, 240);
            ClientSize = new Size(844, 500);

            Controls.Add(lblTitle);
            Controls.Add(lblUser);
            Controls.Add(txtUser);
            Controls.Add(lblPass);
            Controls.Add(txtPass);
            Controls.Add(btnLogin);

            AcceptButton = btnLogin;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập hệ thống - GreenMart";

            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblUser;
        private Label lblPass;
        private TextBox txtUser;
        private TextBox txtPass;
        private Button btnLogin;
    }
}
