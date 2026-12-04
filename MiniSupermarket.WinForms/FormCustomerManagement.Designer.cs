namespace MiniSupermarket.WinForms
{
    partial class FormCustomerManagement
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtCustomerId = new TextBox();
            txtPhoneNumber = new TextBox();
            txtCustomerName = new TextBox();
            txtAddress = new TextBox();
            txtRewardPoints = new TextBox();
            dgvCustomers = new DataGridView();
            txtKeyword = new TextBox();
            btnLoad = new Button();
            btnSearch = new Button();
            btnDelete = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            cboMembershipRank = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            SuspendLayout();
            // 
            // txtCustomerId
            // 
            txtCustomerId.Location = new Point(46, 30);
            txtCustomerId.Name = "txtCustomerId";
            txtCustomerId.Size = new Size(100, 23);
            txtCustomerId.TabIndex = 0;
            txtCustomerId.TextChanged += textBox1_TextChanged;
            // 
            // txtPhoneNumber
            // 
            txtPhoneNumber.Location = new Point(46, 79);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(100, 23);
            txtPhoneNumber.TabIndex = 0;
            txtPhoneNumber.TextChanged += textBox2_TextChanged;
            // 
            // txtCustomerName
            // 
            txtCustomerName.Location = new Point(190, 30);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(215, 23);
            txtCustomerName.TabIndex = 0;
            txtCustomerName.TextChanged += textBox3_TextChanged;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(190, 79);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(215, 23);
            txtAddress.TabIndex = 0;
            txtAddress.TextChanged += textBox4_TextChanged;
            // 
            // txtRewardPoints
            // 
            txtRewardPoints.Location = new Point(46, 124);
            txtRewardPoints.Name = "txtRewardPoints";
            txtRewardPoints.Size = new Size(100, 23);
            txtRewardPoints.TabIndex = 0;
            txtRewardPoints.TextChanged += textBox5_TextChanged;
            // 
            // dgvCustomers
            // 
            dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomers.Location = new Point(12, 251);
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.Size = new Size(776, 187);
            dgvCustomers.TabIndex = 1;
            dgvCustomers.CellContentClick += dataGridView1_CellContentClick;
            // 
            // txtKeyword
            // 
            txtKeyword.Location = new Point(519, 30);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Size = new Size(174, 23);
            txtKeyword.TabIndex = 2;
            txtKeyword.TextChanged += txtKeyword_TextChanged;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(46, 211);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(75, 23);
            btnLoad.TabIndex = 3;
            btnLoad.Text = "Tải lên";
            btnLoad.UseVisualStyleBackColor = true;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(713, 30);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 23);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(263, 211);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(376, 211);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Thêm ";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(147, 211);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 23);
            btnUpdate.TabIndex = 3;
            btnUpdate.Text = "Cập nhật\r\n\r\n";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // cboMembershipRank
            // 
            cboMembershipRank.FormattingEnabled = true;
            cboMembershipRank.Location = new Point(190, 124);
            cboMembershipRank.Name = "cboMembershipRank";
            cboMembershipRank.Size = new Size(121, 23);
            cboMembershipRank.TabIndex = 4;
            // 
            // FormCustomerManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(cboMembershipRank);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(btnDelete);
            Controls.Add(btnSearch);
            Controls.Add(btnLoad);
            Controls.Add(txtKeyword);
            Controls.Add(dgvCustomers);
            Controls.Add(txtRewardPoints);
            Controls.Add(txtAddress);
            Controls.Add(txtCustomerName);
            Controls.Add(txtPhoneNumber);
            Controls.Add(txtCustomerId);
            Name = "FormCustomerManagement";
            Text = "FormCustomerManagement";
            Load += FormCustomerManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCustomerId;
        private TextBox txtPhoneNumber;
        private TextBox txtCustomerName;
        private TextBox txtAddress;
        private TextBox txtRewardPoints;
        private DataGridView dgvCustomers;
        private TextBox txtKeyword;
        private Button btnLoad;
        private Button btnSearch;
        private Button btnDelete;
        private Button btnAdd;
        private Button btnUpdate;
        private ComboBox cboMembershipRank;
    }
}