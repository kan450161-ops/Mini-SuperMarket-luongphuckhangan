namespace MiniSupermarket.WinForms
{
    partial class FormMainShell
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
            panelSidebar = new Panel();
            lblLogo = new Label();
            btnPOS = new Button();
            btnCategory = new Button();
            btnProduct = new Button();
            btnCustomer = new Button();
            btnOrders = new Button();
            btnReports = new Button();
            btnUserManage = new Button();
            panelUserFooter = new Panel();
            btnLogout = new Button();
            panelTopHeader = new Panel();
            lblTitle = new Label();
            lblUserInfo = new Label();
            panelMainContent = new Panel();

            panelSidebar.SuspendLayout();
            panelUserFooter.SuspendLayout();
            panelTopHeader.SuspendLayout();
            SuspendLayout();

            // panelSidebar
            panelSidebar.BackColor = Color.FromArgb(24, 30, 48);
            panelSidebar.Controls.Add(lblLogo);
            panelSidebar.Controls.Add(btnPOS);
            panelSidebar.Controls.Add(btnCategory);
            panelSidebar.Controls.Add(btnProduct);
            panelSidebar.Controls.Add(btnCustomer);
            panelSidebar.Controls.Add(btnOrders);
            panelSidebar.Controls.Add(btnReports);
            panelSidebar.Controls.Add(btnUserManage);
            panelSidebar.Controls.Add(panelUserFooter);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 0);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(230, 681);
            panelSidebar.TabIndex = 0;

            // lblLogo
            lblLogo.BackColor = Color.FromArgb(20, 120, 75);
            lblLogo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(0, 0);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(230, 60);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "🌿 GreenMart POS";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;

            // btnPOS
            ConfigureSidebarButton(btnPOS, "btnPOS", "  🛒 Bán hàng (POS)", 70, 1);
            btnPOS.Click += btnPOS_Click;

            // btnCategory
            ConfigureSidebarButton(btnCategory, "btnCategory", "  📁 Quản lý Danh mục", 120, 2);
            btnCategory.Click += btnCategory_Click;

            // btnProduct
            ConfigureSidebarButton(btnProduct, "btnProduct", "  📦 Quản lý Sản phẩm", 170, 3);
            btnProduct.Click += btnProduct_Click;

            // btnCustomer
            ConfigureSidebarButton(btnCustomer, "btnCustomer", "  👥 Quản lý Khách hàng", 220, 4);
            btnCustomer.Click += btnCustomer_Click;

            // btnOrders
            ConfigureSidebarButton(btnOrders, "btnOrders", "  🧾 Quản lý Đơn hàng", 270, 5);
            btnOrders.Click += btnOrders_Click;

            // btnReports
            ConfigureSidebarButton(btnReports, "btnReports", "  📊 Báo cáo Doanh thu", 320, 6);
            btnReports.Click += btnReports_Click;

            // btnUserManage
            ConfigureSidebarButton(btnUserManage, "btnUserManage", "  🛡 Quản trị Tài khoản", 370, 7);
            btnUserManage.Click += btnUserManage_Click;

            // panelUserFooter
            panelUserFooter.BackColor = Color.FromArgb(18, 23, 38);
            panelUserFooter.Controls.Add(btnLogout);
            panelUserFooter.Dock = DockStyle.Bottom;
            panelUserFooter.Location = new Point(0, 621);
            panelUserFooter.Name = "panelUserFooter";
            panelUserFooter.Size = new Size(230, 60);
            panelUserFooter.TabIndex = 7;

            // btnLogout
            btnLogout.BackColor = Color.FromArgb(18, 23, 38);
            btnLogout.Dock = DockStyle.Fill;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnLogout.ForeColor = Color.FromArgb(255, 128, 128);
            btnLogout.Name = "btnLogout";
            btnLogout.TabIndex = 0;
            btnLogout.Text = "  🚪 Đăng xuất";
            btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;

            // panelTopHeader
            panelTopHeader.BackColor = Color.White;
            var headerBorder = new Panel
            {
                BackColor = Color.FromArgb(229, 231, 235),
                Dock = DockStyle.Bottom,
                Height = 1
            };
            panelTopHeader.Controls.Add(headerBorder);
            panelTopHeader.Controls.Add(lblUserInfo);
            panelTopHeader.Controls.Add(lblTitle);
            panelTopHeader.Dock = DockStyle.Top;
            panelTopHeader.Location = new Point(230, 0);
            panelTopHeader.Name = "panelTopHeader";
            panelTopHeader.Size = new Size(1034, 60);
            panelTopHeader.TabIndex = 1;

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(24, 30, 48);
            lblTitle.Location = new Point(20, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(260, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "BÀN LÀM VIỆC HỆ THỐNG";

            // lblUserInfo
            lblUserInfo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUserInfo.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblUserInfo.ForeColor = Color.FromArgb(64, 64, 64);
            lblUserInfo.Location = new Point(620, 18);
            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.Size = new Size(394, 24);
            lblUserInfo.TabIndex = 1;
            lblUserInfo.Text = "Xin chào: ...";
            lblUserInfo.TextAlign = ContentAlignment.MiddleRight;

            // panelMainContent
            panelMainContent.BackColor = Color.FromArgb(244, 245, 247);
            panelMainContent.Dock = DockStyle.Fill;
            panelMainContent.Location = new Point(230, 60);
            panelMainContent.Name = "panelMainContent";
            panelMainContent.Size = new Size(1034, 621);
            panelMainContent.TabIndex = 2;

            // FormMainShell
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1264, 681);
            Controls.Add(panelMainContent);
            Controls.Add(panelTopHeader);
            Controls.Add(panelSidebar);
            Name = "FormMainShell";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ thống Quản lý Bán lẻ & Tồn kho - Siêu thị Mini xanh GreenMart";
            Load += FormMainShell_Load;

            panelSidebar.ResumeLayout(false);
            panelUserFooter.ResumeLayout(false);
            panelTopHeader.ResumeLayout(false);
            panelTopHeader.PerformLayout();
            ResumeLayout(false);
        }

        private static void ConfigureSidebarButton(Button btn, string name, string text, int top, int tabIndex)
        {
            btn.BackColor = Color.FromArgb(24, 30, 48);
            btn.Cursor = Cursors.Hand;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            btn.ForeColor = Color.White;
            btn.Location = new Point(0, top);
            btn.Name = name;
            btn.Size = new Size(230, 45);
            btn.TabIndex = tabIndex;
            btn.Text = text;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.UseVisualStyleBackColor = false;
        }

        private Panel panelSidebar = null!;
        private Label lblLogo = null!;
        private Button btnPOS = null!;
        private Button btnCategory = null!;
        private Button btnProduct = null!;
        private Button btnCustomer = null!;
        private Button btnOrders = null!;
        private Button btnReports = null!;
        private Button btnUserManage = null!;
        private Panel panelUserFooter = null!;
        private Button btnLogout = null!;
        private Panel panelTopHeader = null!;
        private Label lblTitle = null!;
        private Label lblUserInfo = null!;
        private Panel panelMainContent = null!;
    }
}
