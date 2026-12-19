namespace MiniSupermarket.WinForms
{
    partial class FormOrderManagement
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
            panelTop = new Panel();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnRefresh = new Button();
            panelOrders = new Panel();
            dgvOrders = new DataGridView();
            panelDetails = new Panel();
            lblDetailTitle = new Label();
            dgvOrderDetails = new DataGridView();

            panelTop.SuspendLayout();
            panelOrders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            panelDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).BeginInit();
            SuspendLayout();

            // panelTop
            panelTop.BackColor = Color.White;
            panelTop.Dock = DockStyle.Top;
            panelTop.Height = 56;
            panelTop.Controls.Add(lblSearch);
            panelTop.Controls.Add(txtSearch);
            panelTop.Controls.Add(btnSearch);
            panelTop.Controls.Add(btnRefresh);

            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(16, 18);
            lblSearch.Text = "Tìm đơn hàng (Mã HĐ / Khách / Thu ngân):";

            txtSearch.Location = new Point(270, 15);
            txtSearch.Size = new Size(260, 23);
            txtSearch.KeyDown += txtSearch_KeyDown;

            btnSearch.BackColor = Color.FromArgb(41, 100, 180);
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(544, 13);
            btnSearch.Size = new Size(96, 28);
            btnSearch.Text = "Tìm kiếm";
            btnSearch.Click += btnSearch_Click;

            btnRefresh.BackColor = Color.FromArgb(108, 117, 125);
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(650, 13);
            btnRefresh.Size = new Size(96, 28);
            btnRefresh.Text = "Tải lại";
            btnRefresh.Click += btnRefresh_Click;

            // panelOrders
            panelOrders.Dock = DockStyle.Fill;
            panelOrders.Padding = new Padding(16);
            panelOrders.Controls.Add(dgvOrders);

            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.AllowUserToDeleteRows = false;
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrders.BackgroundColor = Color.White;
            dgvOrders.Dock = DockStyle.Fill;
            dgvOrders.ReadOnly = true;
            dgvOrders.RowHeadersVisible = false;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.CellClick += dgvOrders_CellClick;

            // panelDetails
            panelDetails.BackColor = Color.White;
            panelDetails.Dock = DockStyle.Bottom;
            panelDetails.Height = 230;
            panelDetails.Padding = new Padding(16, 8, 16, 16);
            panelDetails.Controls.Add(dgvOrderDetails);
            panelDetails.Controls.Add(lblDetailTitle);

            lblDetailTitle.Dock = DockStyle.Top;
            lblDetailTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblDetailTitle.Height = 30;
            lblDetailTitle.Text = "CHI TIẾT ĐƠN HÀNG (Chọn một hóa đơn phía trên để xem)";
            lblDetailTitle.TextAlign = ContentAlignment.MiddleLeft;

            dgvOrderDetails.AllowUserToAddRows = false;
            dgvOrderDetails.AllowUserToDeleteRows = false;
            dgvOrderDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrderDetails.BackgroundColor = Color.White;
            dgvOrderDetails.Dock = DockStyle.Fill;
            dgvOrderDetails.ReadOnly = true;
            dgvOrderDetails.RowHeadersVisible = false;
            dgvOrderDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // FormOrderManagement
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1034, 621);
            Controls.Add(panelOrders);
            Controls.Add(panelDetails);
            Controls.Add(panelTop);
            Name = "FormOrderManagement";
            Text = "Quản lý Đơn hàng";
            Load += FormOrderManagement_Load;

            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelOrders.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            panelDetails.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).EndInit();
            ResumeLayout(false);
        }

        private Panel panelTop = null!;
        private Label lblSearch = null!;
        private TextBox txtSearch = null!;
        private Button btnSearch = null!;
        private Button btnRefresh = null!;
        private Panel panelOrders = null!;
        private DataGridView dgvOrders = null!;
        private Panel panelDetails = null!;
        private Label lblDetailTitle = null!;
        private DataGridView dgvOrderDetails = null!;
    }
}
