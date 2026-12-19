using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using MiniSupermarket.WinForms.Models;

namespace MiniSupermarket.WinForms
{
    public partial class FormOrderManagement : Form
    {
        private List<OrderSummaryDto> _orders = new();

        public FormOrderManagement()
        {
            InitializeComponent();
            SetupGrids();
        }

        private void SetupGrids()
        {
            dgvOrders.AutoGenerateColumns = false;
            dgvOrders.Columns.Clear();
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "OrderId", HeaderText = "ID", Width = 60 });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "OrderCode", HeaderText = "Mã Hóa Đơn", Width = 150 });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CreatedDate", HeaderText = "Ngày Lập", Width = 140 });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CashierUsername", HeaderText = "Thu Ngân", Width = 110 });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CustomerName", HeaderText = "Khách Hàng", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TotalItems", HeaderText = "SL SP", Width = 70 });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "FinalAmount", HeaderText = "Tổng Tiền", Width = 120 });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "RewardPoints", HeaderText = "Điểm", Width = 70 });

            dgvOrderDetails.AutoGenerateColumns = false;
            dgvOrderDetails.Columns.Clear();
            dgvOrderDetails.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "OrderDetailId", HeaderText = "Mã CT", Width = 70 });
            dgvOrderDetails.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductId", HeaderText = "Mã SP", Width = 80 });
            dgvOrderDetails.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductName", HeaderText = "Tên Sản Phẩm", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvOrderDetails.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Quantity", HeaderText = "Số Lượng", Width = 90 });
            dgvOrderDetails.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UnitPrice", HeaderText = "Đơn Giá", Width = 120 });
            dgvOrderDetails.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "LineTotal", HeaderText = "Thành Tiền", Width = 130 });
        }

        private async void FormOrderManagement_Load(object? sender, EventArgs e)
        {
            await LoadOrdersAsync();
        }

        private async Task LoadOrdersAsync()
        {
            try
            {
                _orders = await ApiClientService.Client.GetFromJsonAsync<List<OrderSummaryDto>>("orders/with-details") ?? new();
                BindOrders(_orders);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BindOrders(List<OrderSummaryDto> list)
        {
            dgvOrders.DataSource = null;
            dgvOrders.DataSource = list;

            if (list.Count > 0)
            {
                ShowOrderDetails(list[0]);
            }
            else
            {
                lblDetailTitle.Text = "CHI TIẾT ĐƠN HÀNG (Không có dữ liệu)";
                dgvOrderDetails.DataSource = null;
            }
        }

        private void ShowOrderDetails(OrderSummaryDto order)
        {
            lblDetailTitle.Text = $"CHI TIẾT ĐƠN HÀNG: {order.OrderCode} - Khách: {order.CustomerName}";
            dgvOrderDetails.DataSource = null;
            dgvOrderDetails.DataSource = order.Details;
        }

        private void dgvOrders_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvOrders.Rows[e.RowIndex].DataBoundItem is OrderSummaryDto selected)
            {
                ShowOrderDetails(selected);
            }
        }

        private void txtSearch_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                FilterOrders();
            }
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            FilterOrders();
        }

        private void FilterOrders()
        {
            string keyword = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                BindOrders(_orders);
                return;
            }

            var filtered = _orders.Where(o =>
                o.OrderCode.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                o.CustomerName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                o.CashierUsername.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();

            BindOrders(filtered);
        }

        private async void btnRefresh_Click(object? sender, EventArgs e)
        {
            txtSearch.Clear();
            await LoadOrdersAsync();
        }
    }
}
