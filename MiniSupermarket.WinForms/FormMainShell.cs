using System;
using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormMainShell : Form
    {
        private Form? _activeForm = null;

        public FormMainShell()
        {
            InitializeComponent();
        }

        private void FormMainShell_Load(object sender, EventArgs e)
        {
            lblUserInfo.Text = $"Nhân viên: {SessionManager.CurrentUsername} | Vai trò: [{SessionManager.CurrentRole}]";
            ApplyRolePermissions(SessionManager.CurrentRole);
            OpenDefaultScreenByRole(SessionManager.CurrentRole);
        }

        /// <summary>
        /// Nhúng động một Form con vào vùng panelMainContent.
        /// </summary>
        private void OpenChildForm(Form childForm, string screenTitle, Button senderButton)
        {
            if (_activeForm != null)
            {
                _activeForm.Close();
            }

            HighlightActiveButton(senderButton);
            _activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            panelMainContent.Controls.Clear();
            panelMainContent.Controls.Add(childForm);
            panelMainContent.Tag = childForm;

            lblTitle.Text = screenTitle;
            childForm.BringToFront();
            childForm.Show();
        }

        /// <summary>
        /// Làm nổi bật nút menu bên Sidebar đang được chọn.
        /// </summary>
        private void HighlightActiveButton(Button activeButton)
        {
            foreach (Control ctrl in panelSidebar.Controls)
            {
                if (ctrl is Button btn && btn != btnLogout)
                {
                    btn.BackColor = Color.FromArgb(24, 30, 48);
                }
            }
            activeButton.BackColor = UiStyler.PrimaryGreen;
        }

        /// <summary>
        /// Sắp xếp lại vị trí các nút menu đang hiển thị để không có khoảng trống.
        /// </summary>
        private void ArrangeSidebarButtons()
        {
            Button[] orderedButtons = { btnPOS, btnCategory, btnProduct, btnCustomer, btnOrders, btnReports, btnUserManage };
            int currentTop = 72;
            foreach (var btn in orderedButtons)
            {
                if (btn.Visible)
                {
                    btn.Location = new Point(0, currentTop);
                    currentTop += 48;
                }
            }
        }

        /// <summary>
        /// Phân định quyền truy cập hiển thị theo vai trò người dùng.
        /// </summary>
        private void ApplyRolePermissions(string role)
        {
            switch (role.ToUpperInvariant())
            {
                case "ADMIN":
                    btnPOS.Visible = true;
                    btnCategory.Visible = true;
                    btnProduct.Visible = true;
                    btnCustomer.Visible = true;
                    btnOrders.Visible = true;
                    btnReports.Visible = true;
                    btnUserManage.Visible = true;
                    break;

                case "CASHIER":
                    btnPOS.Visible = true;
                    btnCustomer.Visible = true;
                    btnOrders.Visible = true;
                    btnCategory.Visible = false;
                    btnProduct.Visible = true;
                    btnReports.Visible = false;
                    btnUserManage.Visible = false;
                    break;

                case "WAREHOUSE":
                    btnPOS.Visible = false;
                    btnCustomer.Visible = false;
                    btnOrders.Visible = false;
                    btnReports.Visible = false;
                    btnUserManage.Visible = false;
                    btnCategory.Visible = true;
                    btnProduct.Visible = true;
                    break;

                default:
                    MessageBox.Show("Tài khoản chưa được cấp quyền hạn hợp lệ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Close();
                    return;
            }

            ArrangeSidebarButtons();
        }

        /// <summary>
        /// Điều hướng ngay vào màn hình mặc định theo vai trò.
        /// </summary>
        private void OpenDefaultScreenByRole(string role)
        {
            switch (role.ToUpperInvariant())
            {
                case "ADMIN":
                    OpenChildForm(new FormCategoryManagement(), "QUẢN LÝ DANH MỤC NHÓM HÀNG", btnCategory);
                    break;
                case "WAREHOUSE":
                    OpenChildForm(new FormProductManagement(), "QUẢN LÝ THÔNG TIN SẢN PHẨM & KHO HÀNG", btnProduct);
                    break;
                case "CASHIER":
                    OpenChildForm(new FormPOS(), "HỆ THỐNG QUẦY BÁN HÀNG & THU NGÂN (POS)", btnPOS);
                    break;
            }
        }

        private bool HasAnyRole(params string[] allowedRoles)
        {
            foreach (var role in allowedRoles)
            {
                if (SessionManager.CurrentRole.Equals(role, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        private void btnCategory_Click(object? sender, EventArgs e)
        {
            if (!HasAnyRole("Admin", "Warehouse"))
            {
                MessageBox.Show("Bạn không có quyền quản lý danh mục!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormCategoryManagement(), "QUẢN LÝ DANH MỤC NHÓM HÀNG", btnCategory);
        }

        private void btnPOS_Click(object? sender, EventArgs e)
        {
            if (!HasAnyRole("Admin", "Cashier"))
            {
                MessageBox.Show("Bạn không có quyền truy cập màn hình bán hàng POS!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormPOS(), "HỆ THỐNG QUẦY BÁN HÀNG & THU NGÂN (POS)", btnPOS);
        }

        private void btnProduct_Click(object? sender, EventArgs e)
        {
            if (!HasAnyRole("Admin", "Warehouse", "Cashier"))
            {
                MessageBox.Show("Bạn không có quyền quản lý sản phẩm & kho hàng!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormProductManagement(), "QUẢN LÝ THÔNG TIN SẢN PHẨM & KHO HÀNG", btnProduct);
        }

        private void btnCustomer_Click(object? sender, EventArgs e)
        {
            if (!HasAnyRole("Admin", "Cashier"))
            {
                MessageBox.Show("Bạn không có quyền quản lý khách hàng!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormCustomerManagement(), "QUẢN LÝ KHÁCH HÀNG & TÍCH ĐIỂM", btnCustomer);
        }

        private void btnOrders_Click(object? sender, EventArgs e)
        {
            if (!HasAnyRole("Admin", "Cashier"))
            {
                MessageBox.Show("Bạn không có quyền quản lý đơn hàng!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormOrderManagement(), "QUẢN LÝ ĐƠN HÀNG & CHI TIẾT HÓA ĐƠN", btnOrders);
        }

        private void btnReports_Click(object? sender, EventArgs e)
        {
            if (!HasAnyRole("Admin"))
            {
                MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của siêu thị!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormQuickReport(), "BÁO CÁO DOANH THU & HIỆU SUẤT CA BÁN", btnReports);
        }

        private void btnUserManage_Click(object? sender, EventArgs e)
        {
            if (!HasAnyRole("Admin"))
            {
                MessageBox.Show("Bạn không có quyền quản trị tài khoản hệ thống!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormUserManagement(), "QUẢN TRỊ TÀI KHOẢN VÀ PHÂN QUYỀN HỆ THỐNG", btnUserManage);
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất phiên làm việc?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                SessionManager.Clear();
                Hide();
                new FormLogin().ShowDialog();
                Close();
            }
        }
    }
}
