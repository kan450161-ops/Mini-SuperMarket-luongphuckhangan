namespace MiniSupermarket.WinForms
{
    partial class FormQuickReport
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
            panelFilter = new Panel();
            lblDate = new Label();
            dtpReportDate = new DateTimePicker();
            btnRunReport = new Button();
            panelCards = new Panel();
            cardOrders = new Panel();
            lblOrdersCaption = new Label();
            lblTotalOrders = new Label();
            cardRevenue = new Panel();
            lblRevenueCaption = new Label();
            lblTotalRevenue = new Label();
            cardBestSeller = new Panel();
            lblBestSellerCaption = new Label();
            lblBestSeller = new Label();

            panelFilter.SuspendLayout();
            panelCards.SuspendLayout();
            cardOrders.SuspendLayout();
            cardRevenue.SuspendLayout();
            cardBestSeller.SuspendLayout();
            SuspendLayout();

            // panelFilter
            panelFilter.BackColor = Color.White;
            panelFilter.Dock = DockStyle.Top;
            panelFilter.Height = 68;
            panelFilter.Controls.Add(lblDate);
            panelFilter.Controls.Add(dtpReportDate);
            panelFilter.Controls.Add(btnRunReport);

            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblDate.Location = new Point(24, 22);
            lblDate.Text = "Chọn ngày báo cáo:";

            dtpReportDate.Font = new Font("Segoe UI", 10.5F);
            dtpReportDate.Format = DateTimePickerFormat.Short;
            dtpReportDate.Location = new Point(185, 19);
            dtpReportDate.Size = new Size(160, 26);

            btnRunReport.BackColor = Color.FromArgb(41, 100, 180);
            btnRunReport.FlatAppearance.BorderSize = 0;
            btnRunReport.FlatStyle = FlatStyle.Flat;
            btnRunReport.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnRunReport.ForeColor = Color.White;
            btnRunReport.Location = new Point(365, 16);
            btnRunReport.Size = new Size(150, 34);
            btnRunReport.Text = "Xem báo cáo";
            btnRunReport.Click += btnRunReport_Click;

            // panelCards
            panelCards.Dock = DockStyle.Fill;
            panelCards.Padding = new Padding(24);
            var tableCards = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 175,
                ColumnCount = 3,
                RowCount = 1
            };
            tableCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tableCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tableCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            tableCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            cardOrders.Dock = DockStyle.Fill;
            cardOrders.Margin = new Padding(0, 0, 12, 0);
            cardRevenue.Dock = DockStyle.Fill;
            cardRevenue.Margin = new Padding(6, 0, 6, 0);
            cardBestSeller.Dock = DockStyle.Fill;
            cardBestSeller.Margin = new Padding(12, 0, 0, 0);

            tableCards.Controls.Add(cardOrders, 0, 0);
            tableCards.Controls.Add(cardRevenue, 1, 0);
            tableCards.Controls.Add(cardBestSeller, 2, 0);
            panelCards.Controls.Add(tableCards);

            // cardOrders
            cardOrders.BackColor = Color.FromArgb(13, 110, 253);
            cardOrders.Location = new Point(24, 24);
            cardOrders.Size = new Size(300, 160);
            cardOrders.Controls.Add(lblOrdersCaption);
            cardOrders.Controls.Add(lblTotalOrders);

            lblOrdersCaption.AutoSize = true;
            lblOrdersCaption.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblOrdersCaption.ForeColor = Color.White;
            lblOrdersCaption.Location = new Point(20, 20);
            lblOrdersCaption.Text = "TỔNG SỐ HÓA ĐƠN";

            lblTotalOrders.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblTotalOrders.ForeColor = Color.White;
            lblTotalOrders.Location = new Point(20, 62);
            lblTotalOrders.Size = new Size(260, 70);
            lblTotalOrders.Text = "0";

            // cardRevenue
            cardRevenue.BackColor = Color.FromArgb(25, 135, 84);
            cardRevenue.Location = new Point(348, 24);
            cardRevenue.Size = new Size(320, 160);
            cardRevenue.Controls.Add(lblRevenueCaption);
            cardRevenue.Controls.Add(lblTotalRevenue);

            lblRevenueCaption.AutoSize = true;
            lblRevenueCaption.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblRevenueCaption.ForeColor = Color.White;
            lblRevenueCaption.Location = new Point(20, 20);
            lblRevenueCaption.Text = "TỔNG DOANH THU";

            lblTotalRevenue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTotalRevenue.ForeColor = Color.White;
            lblTotalRevenue.Location = new Point(20, 62);
            lblTotalRevenue.Size = new Size(280, 70);
            lblTotalRevenue.Text = "0 đ";

            // cardBestSeller
            cardBestSeller.BackColor = Color.FromArgb(253, 126, 20);
            cardBestSeller.Location = new Point(692, 24);
            cardBestSeller.Size = new Size(318, 160);
            cardBestSeller.Controls.Add(lblBestSellerCaption);
            cardBestSeller.Controls.Add(lblBestSeller);

            lblBestSellerCaption.AutoSize = true;
            lblBestSellerCaption.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblBestSellerCaption.ForeColor = Color.White;
            lblBestSellerCaption.Location = new Point(20, 20);
            lblBestSellerCaption.Text = "MẶT HÀNG BÁN CHẠY NHẤT";

            lblBestSeller.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblBestSeller.ForeColor = Color.White;
            lblBestSeller.Location = new Point(20, 62);
            lblBestSeller.Size = new Size(278, 80);
            lblBestSeller.Text = "Chưa có dữ liệu";

            // FormQuickReport
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1034, 621);
            Controls.Add(panelCards);
            Controls.Add(panelFilter);
            Name = "FormQuickReport";
            Text = "Báo cáo Doanh thu nhanh";
            Load += FormQuickReport_Load;

            panelFilter.ResumeLayout(false);
            panelFilter.PerformLayout();
            panelCards.ResumeLayout(false);
            cardOrders.ResumeLayout(false);
            cardOrders.PerformLayout();
            cardRevenue.ResumeLayout(false);
            cardRevenue.PerformLayout();
            cardBestSeller.ResumeLayout(false);
            cardBestSeller.PerformLayout();
            ResumeLayout(false);
        }

        private Panel panelFilter = null!;
        private Label lblDate = null!;
        private DateTimePicker dtpReportDate = null!;
        private Button btnRunReport = null!;
        private Panel panelCards = null!;
        private Panel cardOrders = null!;
        private Label lblOrdersCaption = null!;
        private Label lblTotalOrders = null!;
        private Panel cardRevenue = null!;
        private Label lblRevenueCaption = null!;
        private Label lblTotalRevenue = null!;
        private Panel cardBestSeller = null!;
        private Label lblBestSellerCaption = null!;
        private Label lblBestSeller = null!;
    }
}
