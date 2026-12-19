namespace MiniSupermarket.WinForms
{
    partial class FormPOS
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
            panelLeft = new Panel();
            panelBarcodeBar = new Panel();
            lblBarcode = new Label();
            txtBarcode = new TextBox();
            dgvCart = new DataGridView();
            panelRight = new Panel();
            lblCustomerTitle = new Label();
            lblPhone = new Label();
            txtCustomerPhone = new TextBox();
            btnLookupCustomer = new Button();
            lblCustomerName = new Label();
            lblTotalTitle = new Label();
            lblTotalAmount = new Label();
            lblCashTitle = new Label();
            txtCashReceived = new TextBox();
            lblChangeTitle = new Label();
            lblChange = new Label();
            btnCheckout = new Button();
            btnClearCart = new Button();

            panelLeft.SuspendLayout();
            panelBarcodeBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            panelRight.SuspendLayout();
            SuspendLayout();

            // panelLeft (65%)
            panelLeft.Dock = DockStyle.Fill;
            panelLeft.Padding = new Padding(16);
            panelLeft.Controls.Add(dgvCart);
            panelLeft.Controls.Add(panelBarcodeBar);
            panelLeft.Name = "panelLeft";

            // panelBarcodeBar
            panelBarcodeBar.Dock = DockStyle.Top;
            panelBarcodeBar.Height = 60;
            panelBarcodeBar.Controls.Add(lblBarcode);
            panelBarcodeBar.Controls.Add(txtBarcode);
            panelBarcodeBar.Name = "panelBarcodeBar";

            lblBarcode.AutoSize = true;
            lblBarcode.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBarcode.Location = new Point(0, 14);
            lblBarcode.Name = "lblBarcode";
            lblBarcode.Text = "Quét mã vạch (Enter):";

            txtBarcode.Font = new Font("Segoe UI", 11F);
            txtBarcode.Location = new Point(175, 10);
            txtBarcode.Name = "txtBarcode";
            txtBarcode.PlaceholderText = "Nhập hoặc quét Barcode (VD: 893456789001)...";
            txtBarcode.Size = new Size(440, 27);
            txtBarcode.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtBarcode.KeyDown += txtBarcode_KeyDown;

            // dgvCart
            dgvCart.AllowUserToAddRows = false;
            dgvCart.AllowUserToDeleteRows = false;
            dgvCart.BackgroundColor = Color.White;
            dgvCart.Dock = DockStyle.Fill;
            dgvCart.Name = "dgvCart";
            dgvCart.ReadOnly = true;
            dgvCart.RowHeadersVisible = false;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // panelRight (35%)
            panelRight.BackColor = Color.White;
            panelRight.Dock = DockStyle.Right;
            panelRight.Padding = new Padding(20);
            panelRight.Width = 360;
            panelRight.Name = "panelRight";
            panelRight.Controls.Add(lblCustomerTitle);
            panelRight.Controls.Add(lblPhone);
            panelRight.Controls.Add(txtCustomerPhone);
            panelRight.Controls.Add(btnLookupCustomer);
            panelRight.Controls.Add(lblCustomerName);
            panelRight.Controls.Add(lblTotalTitle);
            panelRight.Controls.Add(lblTotalAmount);
            panelRight.Controls.Add(lblCashTitle);
            panelRight.Controls.Add(txtCashReceived);
            panelRight.Controls.Add(lblChangeTitle);
            panelRight.Controls.Add(lblChange);
            panelRight.Controls.Add(btnCheckout);
            panelRight.Controls.Add(btnClearCart);

            lblCustomerTitle.AutoSize = true;
            lblCustomerTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblCustomerTitle.Location = new Point(20, 20);
            lblCustomerTitle.Text = "THÔNG TIN KHÁCH HÀNG";

            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 9.5F);
            lblPhone.Location = new Point(20, 55);
            lblPhone.Text = "SĐT khách hàng thân thiết:";

            txtCustomerPhone.Font = new Font("Segoe UI", 10.5F);
            txtCustomerPhone.Location = new Point(20, 80);
            txtCustomerPhone.Size = new Size(235, 26);
            txtCustomerPhone.Name = "txtCustomerPhone";
            txtCustomerPhone.KeyDown += txtCustomerPhone_KeyDown;

            btnLookupCustomer.BackColor = Color.FromArgb(41, 100, 180);
            btnLookupCustomer.FlatStyle = FlatStyle.Flat;
            btnLookupCustomer.FlatAppearance.BorderSize = 0;
            btnLookupCustomer.ForeColor = Color.White;
            btnLookupCustomer.Location = new Point(262, 79);
            btnLookupCustomer.Size = new Size(78, 28);
            btnLookupCustomer.Text = "Tìm";
            btnLookupCustomer.Click += btnLookupCustomer_Click;

            lblCustomerName.AutoSize = true;
            lblCustomerName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCustomerName.ForeColor = Color.FromArgb(0, 102, 204);
            lblCustomerName.Location = new Point(20, 118);
            lblCustomerName.Text = "Khách vãng lai";

            lblTotalTitle.AutoSize = true;
            lblTotalTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTotalTitle.Location = new Point(20, 170);
            lblTotalTitle.Text = "TỔNG THANH TOÁN:";

            lblTotalAmount.AutoSize = false;
            lblTotalAmount.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.FromArgb(200, 40, 40);
            lblTotalAmount.Location = new Point(20, 198);
            lblTotalAmount.Size = new Size(320, 45);
            lblTotalAmount.Text = "0 đ";

            lblCashTitle.AutoSize = true;
            lblCashTitle.Font = new Font("Segoe UI", 10F);
            lblCashTitle.Location = new Point(20, 260);
            lblCashTitle.Text = "Tiền khách đưa:";

            txtCashReceived.Font = new Font("Segoe UI", 12F);
            txtCashReceived.Location = new Point(20, 285);
            txtCashReceived.Size = new Size(320, 29);
            txtCashReceived.Name = "txtCashReceived";
            txtCashReceived.TextChanged += txtCashReceived_TextChanged;

            lblChangeTitle.AutoSize = true;
            lblChangeTitle.Font = new Font("Segoe UI", 10F);
            lblChangeTitle.Location = new Point(20, 330);
            lblChangeTitle.Text = "Tiền thừa trả lại khách:";

            lblChange.AutoSize = false;
            lblChange.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblChange.Location = new Point(20, 355);
            lblChange.Size = new Size(320, 32);
            lblChange.Text = "0 đ";

            btnCheckout.BackColor = Color.FromArgb(25, 135, 84);
            btnCheckout.FlatAppearance.BorderSize = 0;
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnCheckout.ForeColor = Color.White;
            btnCheckout.Location = new Point(20, 420);
            btnCheckout.Size = new Size(320, 48);
            btnCheckout.Text = "THANH TOÁN (F9)";
            btnCheckout.Click += btnCheckout_Click;

            btnClearCart.BackColor = Color.FromArgb(220, 53, 69);
            btnClearCart.FlatAppearance.BorderSize = 0;
            btnClearCart.FlatStyle = FlatStyle.Flat;
            btnClearCart.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnClearCart.ForeColor = Color.White;
            btnClearCart.Location = new Point(20, 480);
            btnClearCart.Size = new Size(320, 40);
            btnClearCart.Text = "HỦY GIỎ HÀNG";
            btnClearCart.Click += btnClearCart_Click;

            // FormPOS
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1034, 621);
            Controls.Add(panelLeft);
            Controls.Add(panelRight);
            KeyPreview = true;
            Name = "FormPOS";
            Text = "Bán hàng Quầy POS";
            KeyDown += FormPOS_KeyDown;

            panelLeft.ResumeLayout(false);
            panelBarcodeBar.ResumeLayout(false);
            panelBarcodeBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            panelRight.ResumeLayout(false);
            panelRight.PerformLayout();
            ResumeLayout(false);
        }

        private Panel panelLeft = null!;
        private Panel panelBarcodeBar = null!;
        private Label lblBarcode = null!;
        private TextBox txtBarcode = null!;
        private DataGridView dgvCart = null!;
        private Panel panelRight = null!;
        private Label lblCustomerTitle = null!;
        private Label lblPhone = null!;
        private TextBox txtCustomerPhone = null!;
        private Button btnLookupCustomer = null!;
        private Label lblCustomerName = null!;
        private Label lblTotalTitle = null!;
        private Label lblTotalAmount = null!;
        private Label lblCashTitle = null!;
        private TextBox txtCashReceived = null!;
        private Label lblChangeTitle = null!;
        private Label lblChange = null!;
        private Button btnCheckout = null!;
        private Button btnClearCart = null!;
    }
}
