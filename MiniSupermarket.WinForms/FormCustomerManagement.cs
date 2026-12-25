
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormCustomerManagement : Form
    {
        // ==========================================
        // 1. CẤU HÌNH HTTP CLIENT VÀ JWT TOKEN
        // ==========================================

        // Phương thức cấu hình HttpClient có gắn kèm Token bảo mật
        private HttpClient GetAuthenticatedClient()
        {
            var client = new HttpClient
            {
                // Địa chỉ kết nối trực tiếp đến Web API
                BaseAddress = new Uri("https://localhost:7257/api/")
            };

            // Đính kèm Token vào Header theo chuẩn Bearer Authentication
            if (!string.IsNullOrEmpty(SessionManager.JwtToken))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            }

            return client;
        }

        // ==========================================
        // 2. KHỞI TẠO FORM
        // ==========================================

        public FormCustomerManagement()
        {
            InitializeComponent();
            UiStyler.StyleDataGridView(dgvCustomers);
        }

        // Tự động tải danh sách khách hàng khi mở Form
        private async void FormCustomerManagement_Load(object sender, EventArgs e)
        {
            // Phân quyền giao diện: Chỉ Admin mới được phép thao tác nút Xóa khách hàng
            if (SessionManager.CurrentRole != "Admin")
            {
                btnDelete.Enabled = false;
                btnDelete.Text = "Xóa (Chỉ Admin)";
            }
            else
            {
                btnDelete.Enabled = true;
                btnDelete.Text = "Xóa";
            }

            // Hiển thị thông tin vai trò đang đăng nhập trên tiêu đề Form
            this.Text = $"Quản lý Khách hàng - Quyền hiện tại: {SessionManager.CurrentRole}";

            // Xóa trắng các ô nhập liệu khi mở Form
            ClearInputs();

            // Tự động tải danh sách khách hàng từ API
            await LoadCustomersAsync();
        }

        // ==========================================
        // 3. READ - LẤY DANH SÁCH KHÁCH HÀNG
        // ==========================================

        // Hàm dùng chung: Gọi API GET lấy danh sách khách hàng đổ lên DataGridView
        private async Task LoadCustomersAsync()
        {
            try
            {
                // Tạo HttpClient có đính kèm JWT Token
                using var client = GetAuthenticatedClient();

                // Gọi API lấy danh sách khách hàng
                var response = await client.GetAsync("customers");

                // Đọc nội dung JSON trả về
                string json = await response.Content.ReadAsStringAsync();

                // Kiểm tra HTTP Status Code
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        $"API trả về lỗi: {(int)response.StatusCode}\n{json}",
                        "Lỗi API",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    return;
                }

                // Chuyển JSON thành danh sách CustomerDto
                var customers = System.Text.Json.JsonSerializer.Deserialize<List<CustomerDto>>(
                    json,
                    new System.Text.Json.JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }
                );

                // Kiểm tra dữ liệu có null không
                if (customers == null)
                {
                    MessageBox.Show("Dữ liệu Customer nhận được đang là null!\nJSON: " + json);
                    return;
                }

                // Hiển thị dữ liệu lên DataGridView
                dgvCustomers.DataSource = null;
                dgvCustomers.DataSource = customers;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi khi tải danh sách khách hàng: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Nút Tải lại danh sách
        private async void btnLoad_Click(object sender, EventArgs e)
        {
            await LoadCustomersAsync();
        }

        // ==========================================
        // 4. HIỂN THỊ CHI TIẾT KHÁCH HÀNG
        // ==========================================

        // Khi click vào một dòng trên DataGridView: Hiển thị dữ liệu lên các ô nhập liệu
        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];

                txtCustomerId.Text =
                    row.Cells["CustomerId"].Value?.ToString() ?? string.Empty;

                txtCustomerName.Text =
                    row.Cells["CustomerName"].Value?.ToString() ?? string.Empty;

                txtPhoneNumber.Text =
                    row.Cells["PhoneNumber"].Value?.ToString() ?? string.Empty;

                txtAddress.Text =
                    row.Cells["Address"].Value?.ToString() ?? string.Empty;

                txtRewardPoints.Text =
                    row.Cells["RewardPoints"].Value?.ToString() ?? "0";

                cboMembershipRank.Text =
                    row.Cells["MembershipRank"].Value?.ToString() ?? "Chuẩn";
            }
        }

        // ==========================================
        // 5. CREATE - THÊM KHÁCH HÀNG
        // ==========================================

        // Nút THÊM MỚI (CREATE)
        private async void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // Lấy điểm tích lũy từ TextBox
                int.TryParse(txtRewardPoints.Text, out int points);

                // Tạo đối tượng khách hàng mới
                var newCustomer = new
                {
                    CustomerName = txtCustomerName.Text.Trim(),
                    PhoneNumber = txtPhoneNumber.Text.Trim(),
                    Address = txtAddress.Text.Trim(),
                    RewardPoints = points,
                    MembershipRank = string.IsNullOrWhiteSpace(cboMembershipRank.Text)
                        ? "Chuẩn"
                        : cboMembershipRank.Text
                };

                // Sử dụng HttpClient đã gắn Bearer Token
                using var client = GetAuthenticatedClient();

                // Gửi yêu cầu POST thêm khách hàng
                var response = await client.PostAsJsonAsync("customers", newCustomer);

                // Kiểm tra kết quả trả về
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        "Thêm khách hàng mới thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    // Tải lại danh sách sau khi thêm
                    await LoadCustomersAsync();

                    // Xóa trắng các ô nhập liệu
                    ClearInputs();
                }
                else
                {
                    // Đọc nội dung lỗi từ API
                    string error = await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        "Thêm mới thất bại!\n" + error,
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi quyền truy cập hoặc mất kết nối: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ==========================================
        // 6. UPDATE - CẬP NHẬT KHÁCH HÀNG
        // ==========================================

        // Nút CẬP NHẬT (UPDATE)
        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            // Kiểm tra ID khách hàng
            if (!int.TryParse(txtCustomerId.Text, out int id))
            {
                MessageBox.Show(
                    "Vui lòng chọn khách hàng cần sửa!",
                    "Cảnh báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            try
            {
                // Lấy điểm tích lũy từ TextBox
                int.TryParse(txtRewardPoints.Text, out int points);

                // Tạo đối tượng cập nhật khách hàng
                var updateCustomer = new
                {
                    CustomerId = id,
                    CustomerName = txtCustomerName.Text.Trim(),
                    PhoneNumber = txtPhoneNumber.Text.Trim(),
                    Address = txtAddress.Text.Trim(),
                    RewardPoints = points,
                    MembershipRank = string.IsNullOrWhiteSpace(cboMembershipRank.Text)
                        ? "Chuẩn"
                        : cboMembershipRank.Text
                };

                // Sử dụng HttpClient đã gắn Bearer Token
                using var client = GetAuthenticatedClient();

                // Gửi yêu cầu PUT cập nhật khách hàng
                var response = await client.PutAsJsonAsync(
                    $"customers/{id}",
                    updateCustomer
                );

                // Kiểm tra kết quả trả về
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        "Cập nhật khách hàng thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    // Tải lại danh sách sau khi cập nhật
                    await LoadCustomersAsync();

                    // Xóa trắng các ô nhập liệu
                    ClearInputs();
                }
                else
                {
                    // Đọc nội dung lỗi từ API
                    string error = await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        "Cập nhật thất bại!\n" + error,
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi quyền truy cập hoặc mất kết nối: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ==========================================
        // 7. DELETE - XÓA KHÁCH HÀNG
        // ==========================================

        // Nút XÓA (DELETE)
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            // Kiểm tra quyền Admin trước khi thực hiện thao tác xóa
            if (SessionManager.CurrentRole != "Admin")
            {
                MessageBox.Show(
                    "Bạn không có quyền xóa khách hàng!",
                    "Từ chối truy cập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            // Kiểm tra ID khách hàng
            if (!int.TryParse(txtCustomerId.Text, out int id))
            {
                MessageBox.Show(
                    "Vui lòng chọn khách hàng cần xóa!",
                    "Cảnh báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            // Xác nhận trước khi xóa
            var confirm = MessageBox.Show(
                $"Bạn có chắc muốn xóa khách hàng ID = {id}?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    // Sử dụng HttpClient đã gắn Bearer Token
                    using var client = GetAuthenticatedClient();

                    // Gửi yêu cầu DELETE xóa khách hàng
                    var response = await client.DeleteAsync($"customers/{id}");

                    // Kiểm tra kết quả trả về
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show(
                            "Xóa khách hàng thành công!",
                            "Thông báo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        // Tải lại danh sách sau khi xóa
                        await LoadCustomersAsync();

                        // Xóa trắng các ô nhập liệu
                        ClearInputs();
                    }
                    else
                    {
                        // Đọc nội dung lỗi từ API
                        string error = await response.Content.ReadAsStringAsync();

                        MessageBox.Show(
                            "Xóa thất bại!\n" + error,
                            "Lỗi",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Lỗi quyền truy cập hoặc mất kết nối: " + ex.Message,
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        // ==========================================
        // 8. SEARCH - TÌM KIẾM KHÁCH HÀNG
        // ==========================================

        // Nút TÌM KIẾM (SEARCH theo Tên hoặc Số điện thoại)
        private async void btnSearch_Click(object sender, EventArgs e)
        {
            // Lấy từ khóa tìm kiếm
            string keyword = txtKeyword.Text.Trim();

            // Nếu không nhập từ khóa thì tải lại toàn bộ danh sách
            if (string.IsNullOrEmpty(keyword))
            {
                await LoadCustomersAsync();
                return;
            }

            try
            {
                // Sử dụng HttpClient đã gắn Bearer Token
                using var client = GetAuthenticatedClient();

                // Gửi yêu cầu GET tìm kiếm khách hàng
                var result = await client.GetFromJsonAsync<List<CustomerDto>>(
                    $"customers/search?keyword={Uri.EscapeDataString(keyword)}"
                );

                // Hiển thị kết quả tìm kiếm
                dgvCustomers.DataSource = null;
                dgvCustomers.DataSource = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tìm kiếm hoặc mất kết nối: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ==========================================
        // 9. HÀM PHỤ TRỢ
        // ==========================================

        // Hàm phụ trợ: Xóa trắng các ô nhập liệu
        private void ClearInputs()
        {
            txtCustomerId.Text = "";
            txtCustomerName.Text = "";
            txtPhoneNumber.Text = "";
            txtAddress.Text = "";
            txtRewardPoints.Text = "0";

            if (cboMembershipRank.Items.Count > 0)
            {
                cboMembershipRank.SelectedIndex = 0;
            }
        }

        // ==========================================
        // 10. CHUYỂN SANG FORM QUẢN LÝ NHÓM HÀNG
        // ==========================================

        // Chuyển sang màn hình Quản lý Nhóm hàng
        private void btnSwitchCategory_Click(object sender, EventArgs e)
        {
           this.Close();
        }
    }

    // ==========================================
    // 11. DTO - ĐỐI TƯỢNG NHẬN DỮ LIỆU API
    // ==========================================

    // Lớp DTO trung gian tại Client hứng dữ liệu JSON trả về từ Server
    public class CustomerDto
    {
        public int CustomerId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string? Address { get; set; }

        public int RewardPoints { get; set; }

        public string MembershipRank { get; set; } = "Chuẩn";
    }
}
