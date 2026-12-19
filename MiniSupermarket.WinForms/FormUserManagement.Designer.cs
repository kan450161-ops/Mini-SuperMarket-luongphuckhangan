namespace MiniSupermarket.WinForms
{
    partial class FormUserManagement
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

        private void InitializeComponent()
        {
            panelGrid = new Panel();
            dgvUsers = new DataGridView();
            panelForm = new Panel();
            lblFormTitle = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblRole = new Label();
            cboRole = new ComboBox();
            btnAddUser = new Button();
            btnResetPassword = new Button();
            btnToggleLock = new Button();

            panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            panelForm.SuspendLayout();
            SuspendLayout();

            // panelGrid
            panelGrid.Dock = DockStyle.Fill;
            panelGrid.Padding = new Padding(16);
            panelGrid.Controls.Add(dgvUsers);

            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // panelForm
            panelForm.BackColor = Color.White;
            panelForm.Dock = DockStyle.Right;
            panelForm.Width = 330;
            panelForm.Padding = new Padding(16);
            panelForm.Controls.Add(lblFormTitle);
            panelForm.Controls.Add(lblUsername);
            panelForm.Controls.Add(txtUsername);
            panelForm.Controls.Add(lblFullName);
            panelForm.Controls.Add(txtFullName);
            panelForm.Controls.Add(lblPassword);
            panelForm.Controls.Add(txtPassword);
            panelForm.Controls.Add(lblRole);
            panelForm.Controls.Add(cboRole);
            panelForm.Controls.Add(btnAddUser);
            panelForm.Controls.Add(btnResetPassword);
            panelForm.Controls.Add(btnToggleLock);

            lblFormTitle.AutoSize = true;
            lblFormTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblFormTitle.Location = new Point(16, 16);
            lblFormTitle.Text = "QUẢN LÝ TÀI KHOẢN";

            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(16, 56);
            lblUsername.Text = "Tên đăng nhập (Username):";
            txtUsername.Location = new Point(16, 78);
            txtUsername.Size = new Size(295, 23);

            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(16, 112);
            lblFullName.Text = "Họ và tên nhân viên:";
            txtFullName.Location = new Point(16, 134);
            txtFullName.Size = new Size(295, 23);

            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(16, 168);
            lblPassword.Text = "Mật khẩu:";
            txtPassword.Location = new Point(16, 190);
            txtPassword.Size = new Size(295, 23);
            txtPassword.UseSystemPasswordChar = true;

            lblRole.AutoSize = true;
            lblRole.Location = new Point(16, 224);
            lblRole.Text = "Vai trò (Role):";
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.Location = new Point(16, 246);
            cboRole.Size = new Size(295, 23);

            btnAddUser.BackColor = Color.FromArgb(25, 135, 84);
            btnAddUser.FlatAppearance.BorderSize = 0;
            btnAddUser.FlatStyle = FlatStyle.Flat;
            btnAddUser.ForeColor = Color.White;
            btnAddUser.Location = new Point(16, 296);
            btnAddUser.Size = new Size(295, 38);
            btnAddUser.Text = "Tạo tài khoản mới";
            btnAddUser.Click += btnAddUser_Click;

            btnResetPassword.BackColor = Color.FromArgb(13, 110, 253);
            btnResetPassword.FlatAppearance.BorderSize = 0;
            btnResetPassword.FlatStyle = FlatStyle.Flat;
            btnResetPassword.ForeColor = Color.White;
            btnResetPassword.Location = new Point(16, 346);
            btnResetPassword.Size = new Size(295, 38);
            btnResetPassword.Text = "Đặt lại mật khẩu (123456)";
            btnResetPassword.Click += btnResetPassword_Click;

            btnToggleLock.BackColor = Color.FromArgb(220, 53, 69);
            btnToggleLock.FlatAppearance.BorderSize = 0;
            btnToggleLock.FlatStyle = FlatStyle.Flat;
            btnToggleLock.ForeColor = Color.White;
            btnToggleLock.Location = new Point(16, 396);
            btnToggleLock.Size = new Size(295, 38);
            btnToggleLock.Text = "Khóa / Mở khóa tài khoản";
            btnToggleLock.Click += btnToggleLock_Click;

            // FormUserManagement
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1034, 621);
            Controls.Add(panelGrid);
            Controls.Add(panelForm);
            Name = "FormUserManagement";
            Text = "Quản trị Tài khoản & Phân quyền";
            Load += FormUserManagement_Load;

            panelGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            panelForm.ResumeLayout(false);
            panelForm.PerformLayout();
            ResumeLayout(false);
        }

        private Panel panelGrid = null!;
        private DataGridView dgvUsers = null!;
        private Panel panelForm = null!;
        private Label lblFormTitle = null!;
        private Label lblUsername = null!;
        private TextBox txtUsername = null!;
        private Label lblFullName = null!;
        private TextBox txtFullName = null!;
        private Label lblPassword = null!;
        private TextBox txtPassword = null!;
        private Label lblRole = null!;
        private ComboBox cboRole = null!;
        private Button btnAddUser = null!;
        private Button btnResetPassword = null!;
        private Button btnToggleLock = null!;
    }
}
