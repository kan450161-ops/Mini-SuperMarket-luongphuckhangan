namespace MiniSupermarket.WinForms
{
    partial class FormProductManagement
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
            txtSearchBarcode = new TextBox();
            lblFilterCat = new Label();
            cboFilterCategory = new ComboBox();
            btnSearch = new Button();
            panelCenter = new Panel();
            dgvProducts = new DataGridView();
            panelDetail = new Panel();
            lblDetailTitle = new Label();
            lblId = new Label();
            txtId = new TextBox();
            lblBarcode = new Label();
            txtBarcode = new TextBox();
            lblProductName = new Label();
            txtProductName = new TextBox();
            lblPrice = new Label();
            nudPrice = new NumericUpDown();
            lblStock = new Label();
            nudStock = new NumericUpDown();
            lblUnit = new Label();
            txtUnit = new TextBox();
            lblCategory = new Label();
            cboCategory = new ComboBox();
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();

            panelTop.SuspendLayout();
            panelCenter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            panelDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudStock).BeginInit();
            SuspendLayout();

            // panelTop
            panelTop.BackColor = Color.White;
            panelTop.Dock = DockStyle.Top;
            panelTop.Height = 56;
            panelTop.Controls.Add(lblSearch);
            panelTop.Controls.Add(txtSearchBarcode);
            panelTop.Controls.Add(lblFilterCat);
            panelTop.Controls.Add(cboFilterCategory);
            panelTop.Controls.Add(btnSearch);

            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(16, 18);
            lblSearch.Text = "Tìm (Mã vạch / Tên):";

            txtSearchBarcode.Location = new Point(150, 15);
            txtSearchBarcode.Size = new Size(220, 23);

            lblFilterCat.AutoSize = true;
            lblFilterCat.Location = new Point(390, 18);
            lblFilterCat.Text = "Nhóm hàng:";

            cboFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterCategory.Location = new Point(470, 15);
            cboFilterCategory.Size = new Size(200, 23);

            btnSearch.BackColor = Color.FromArgb(41, 100, 180);
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(685, 13);
            btnSearch.Size = new Size(90, 28);
            btnSearch.Text = "Tìm kiếm";
            btnSearch.Click += btnSearch_Click;

            // panelCenter
            panelCenter.Dock = DockStyle.Fill;
            panelCenter.Padding = new Padding(16);
            panelCenter.Controls.Add(dgvProducts);

            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.CellClick += dgvProducts_CellClick;

            // panelDetail (32%)
            panelDetail.BackColor = Color.White;
            panelDetail.Dock = DockStyle.Right;
            panelDetail.Width = 330;
            panelDetail.Padding = new Padding(16);
            panelDetail.Controls.Add(lblDetailTitle);
            panelDetail.Controls.Add(lblId);
            panelDetail.Controls.Add(txtId);
            panelDetail.Controls.Add(lblBarcode);
            panelDetail.Controls.Add(txtBarcode);
            panelDetail.Controls.Add(lblProductName);
            panelDetail.Controls.Add(txtProductName);
            panelDetail.Controls.Add(lblPrice);
            panelDetail.Controls.Add(nudPrice);
            panelDetail.Controls.Add(lblStock);
            panelDetail.Controls.Add(nudStock);
            panelDetail.Controls.Add(lblUnit);
            panelDetail.Controls.Add(txtUnit);
            panelDetail.Controls.Add(lblCategory);
            panelDetail.Controls.Add(cboCategory);
            panelDetail.Controls.Add(btnLoad);
            panelDetail.Controls.Add(btnAdd);
            panelDetail.Controls.Add(btnUpdate);
            panelDetail.Controls.Add(btnDelete);

            lblDetailTitle.AutoSize = true;
            lblDetailTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDetailTitle.Location = new Point(16, 16);
            lblDetailTitle.Text = "CHI TIẾT SẢN PHẨM";

            lblId.AutoSize = true;
            lblId.Location = new Point(16, 52);
            lblId.Text = "Mã SP:";
            txtId.Location = new Point(16, 72);
            txtId.ReadOnly = true;
            txtId.Size = new Size(295, 23);

            lblBarcode.AutoSize = true;
            lblBarcode.Location = new Point(16, 104);
            lblBarcode.Text = "Mã vạch (Barcode):";
            txtBarcode.Location = new Point(16, 124);
            txtBarcode.Size = new Size(295, 23);

            lblProductName.AutoSize = true;
            lblProductName.Location = new Point(16, 156);
            lblProductName.Text = "Tên sản phẩm:";
            txtProductName.Location = new Point(16, 176);
            txtProductName.Size = new Size(295, 23);

            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(16, 208);
            lblPrice.Text = "Đơn giá bán (VNĐ):";
            nudPrice.Location = new Point(16, 228);
            nudPrice.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            nudPrice.ThousandsSeparator = true;
            nudPrice.Size = new Size(295, 23);

            lblStock.AutoSize = true;
            lblStock.Location = new Point(16, 260);
            lblStock.Text = "Số lượng tồn kho:";
            nudStock.Location = new Point(16, 280);
            nudStock.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudStock.Size = new Size(140, 23);

            lblUnit.AutoSize = true;
            lblUnit.Location = new Point(170, 260);
            lblUnit.Text = "Đơn vị tính:";
            txtUnit.Location = new Point(170, 280);
            txtUnit.Size = new Size(141, 23);
            txtUnit.Text = "Cái";

            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(16, 312);
            lblCategory.Text = "Danh mục nhóm hàng:";
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.Location = new Point(16, 332);
            cboCategory.Size = new Size(295, 23);

            btnLoad.BackColor = Color.FromArgb(108, 117, 125);
            btnLoad.FlatAppearance.BorderSize = 0;
            btnLoad.FlatStyle = FlatStyle.Flat;
            btnLoad.ForeColor = Color.White;
            btnLoad.Location = new Point(16, 380);
            btnLoad.Size = new Size(140, 36);
            btnLoad.Text = "Tải lại";
            btnLoad.Click += btnLoad_Click;

            btnAdd.BackColor = Color.FromArgb(25, 135, 84);
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(171, 380);
            btnAdd.Size = new Size(140, 36);
            btnAdd.Text = "Thêm mới";
            btnAdd.Click += btnAdd_Click;

            btnUpdate.BackColor = Color.FromArgb(13, 110, 253);
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(16, 428);
            btnUpdate.Size = new Size(140, 36);
            btnUpdate.Text = "Cập nhật";
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.BackColor = Color.FromArgb(220, 53, 69);
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(171, 428);
            btnDelete.Size = new Size(140, 36);
            btnDelete.Text = "Xóa";
            btnDelete.Click += btnDelete_Click;

            // FormProductManagement
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1034, 621);
            Controls.Add(panelCenter);
            Controls.Add(panelDetail);
            Controls.Add(panelTop);
            Name = "FormProductManagement";
            Text = "Quản lý Sản phẩm & Kho hàng";
            Load += FormProductManagement_Load;

            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelCenter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            panelDetail.ResumeLayout(false);
            panelDetail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudStock).EndInit();
            ResumeLayout(false);
        }

        private Panel panelTop = null!;
        private Label lblSearch = null!;
        private TextBox txtSearchBarcode = null!;
        private Label lblFilterCat = null!;
        private ComboBox cboFilterCategory = null!;
        private Button btnSearch = null!;
        private Panel panelCenter = null!;
        private DataGridView dgvProducts = null!;
        private Panel panelDetail = null!;
        private Label lblDetailTitle = null!;
        private Label lblId = null!;
        private TextBox txtId = null!;
        private Label lblBarcode = null!;
        private TextBox txtBarcode = null!;
        private Label lblProductName = null!;
        private TextBox txtProductName = null!;
        private Label lblPrice = null!;
        private NumericUpDown nudPrice = null!;
        private Label lblStock = null!;
        private NumericUpDown nudStock = null!;
        private Label lblUnit = null!;
        private TextBox txtUnit = null!;
        private Label lblCategory = null!;
        private ComboBox cboCategory = null!;
        private Button btnLoad = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
    }
}
