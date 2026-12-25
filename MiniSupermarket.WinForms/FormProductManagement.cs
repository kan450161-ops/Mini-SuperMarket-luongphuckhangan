using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using MiniSupermarket.WinForms.Models;

namespace MiniSupermarket.WinForms
{
    public partial class FormProductManagement : Form
    {
        private List<ProductDto> _allProducts = new();

        public FormProductManagement()
        {
            InitializeComponent();
            SetupProductsGrid();
        }

        private void SetupProductsGrid()
        {
            UiStyler.StyleDataGridView(dgvProducts);
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.Columns.Clear();
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "ProductId", DataPropertyName = "ProductId", HeaderText = "ID", Width = 55 });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "Barcode", DataPropertyName = "Barcode", HeaderText = "Mã Vạch", Width = 120 });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "ProductName", DataPropertyName = "ProductName", HeaderText = "Tên Sản Phẩm", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });

            var colPrice = new DataGridViewTextBoxColumn { Name = "SellingPrice", DataPropertyName = "SellingPrice", HeaderText = "Giá Bán", Width = 105 };
            colPrice.DefaultCellStyle.Format = "N0";
            colPrice.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvProducts.Columns.Add(colPrice);

            var colStock = new DataGridViewTextBoxColumn { Name = "StockQuantity", DataPropertyName = "StockQuantity", HeaderText = "Tồn Kho", Width = 80 };
            colStock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvProducts.Columns.Add(colStock);

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "Unit", DataPropertyName = "Unit", HeaderText = "ĐVT", Width = 65 });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "CategoryName", DataPropertyName = "CategoryName", HeaderText = "Danh Mục", Width = 140 });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "CategoryId", DataPropertyName = "CategoryId", Visible = false });
        }

        private async void FormProductManagement_Load(object? sender, EventArgs e)
        {
            if (!SessionManager.CurrentRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                btnDelete.Enabled = false;
                btnDelete.Text = "Xóa (Chỉ Admin)";
            }

            await LoadCategoriesToComboAsync();
            await LoadProductsAsync();
        }

        private async Task LoadCategoriesToComboAsync()
        {
            try
            {
                var categories = await ApiClientService.Client.GetFromJsonAsync<List<CategoryDto>>("categories") ?? new();
                cboCategory.DataSource = categories.ToList();
                cboCategory.DisplayMember = "CategoryName";
                cboCategory.ValueMember = "CategoryId";

                var filterList = new List<CategoryDto> { new CategoryDto { CategoryId = 0, CategoryName = "-- Tất cả --" } };
                filterList.AddRange(categories);
                cboFilterCategory.DataSource = filterList;
                cboFilterCategory.DisplayMember = "CategoryName";
                cboFilterCategory.ValueMember = "CategoryId";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp danh mục: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadProductsAsync()
        {
            try
            {
                _allProducts = await ApiClientService.Client.GetFromJsonAsync<List<ProductDto>>("products/with-category") ?? new();
                dgvProducts.DataSource = _allProducts;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            string keyword = txtSearchBarcode.Text.Trim();
            int filterCategoryId = cboFilterCategory.SelectedValue is int catId ? catId : 0;

            IEnumerable<ProductDto> query = _allProducts;
            if (filterCategoryId > 0)
            {
                query = query.Where(p => p.CategoryId == filterCategoryId);
            }
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(p =>
                    p.Barcode.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    p.ProductName.Contains(keyword, StringComparison.OrdinalIgnoreCase));
            }

            dgvProducts.DataSource = query.ToList();
        }

        private async void btnLoad_Click(object? sender, EventArgs e)
        {
            txtSearchBarcode.Clear();
            if (cboFilterCategory.Items.Count > 0) cboFilterCategory.SelectedIndex = 0;
            await LoadProductsAsync();
            ClearInputs();
        }

        private void dgvProducts_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvProducts.Rows[e.RowIndex];
                txtId.Text = row.Cells["ProductId"].Value?.ToString();
                txtBarcode.Text = row.Cells["Barcode"].Value?.ToString();
                txtProductName.Text = row.Cells["ProductName"].Value?.ToString();
                nudPrice.Value = Convert.ToDecimal(row.Cells["SellingPrice"].Value ?? 0);
                nudStock.Value = Convert.ToInt32(row.Cells["StockQuantity"].Value ?? 0);
                txtUnit.Text = row.Cells["Unit"].Value?.ToString() ?? "Cái";
                if (row.Cells["CategoryId"].Value is int catId)
                {
                    cboCategory.SelectedValue = catId;
                }
            }
        }

        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            if (cboCategory.SelectedValue is not int categoryId)
            {
                MessageBox.Show("Vui lòng chọn danh mục!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var newProd = new
            {
                Barcode = txtBarcode.Text.Trim(),
                ProductName = txtProductName.Text.Trim(),
                CostPrice = Math.Round(nudPrice.Value * 0.8m, 2),
                SellingPrice = nudPrice.Value,
                StockQuantity = (int)nudStock.Value,
                Unit = string.IsNullOrWhiteSpace(txtUnit.Text) ? "Cái" : txtUnit.Text.Trim(),
                CategoryId = categoryId
            };

            var res = await ApiClientService.Client.PostAsJsonAsync("products", newProd);
            if (res.IsSuccessStatusCode)
            {
                MessageBox.Show("Thêm mới sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadProductsAsync();
                ClearInputs();
            }
            else
            {
                var err = await res.Content.ReadAsStringAsync();
                MessageBox.Show($"Thêm sản phẩm thất bại: {err}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text) || cboCategory.SelectedValue is not int categoryId) return;
            int id = int.Parse(txtId.Text);

            var updateProd = new
            {
                ProductId = id,
                Barcode = txtBarcode.Text.Trim(),
                ProductName = txtProductName.Text.Trim(),
                CostPrice = Math.Round(nudPrice.Value * 0.8m, 2),
                SellingPrice = nudPrice.Value,
                StockQuantity = (int)nudStock.Value,
                Unit = string.IsNullOrWhiteSpace(txtUnit.Text) ? "Cái" : txtUnit.Text.Trim(),
                CategoryId = categoryId
            };

            var res = await ApiClientService.Client.PutAsJsonAsync($"products/{id}", updateProd);
            if (res.IsSuccessStatusCode)
            {
                MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadProductsAsync();
            }
            else
            {
                var err = await res.Content.ReadAsStringAsync();
                MessageBox.Show($"Cập nhật thất bại: {err}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text)) return;
            int id = int.Parse(txtId.Text);

            if (MessageBox.Show($"Xác nhận xóa sản phẩm ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var res = await ApiClientService.Client.DeleteAsync($"products/{id}");
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show("Đã xóa sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadProductsAsync();
                    ClearInputs();
                }
                else
                {
                    var err = await res.Content.ReadAsStringAsync();
                    MessageBox.Show($"Xóa thất bại: {err}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ClearInputs()
        {
            txtId.Clear();
            txtBarcode.Clear();
            txtProductName.Clear();
            nudPrice.Value = 0;
            nudStock.Value = 0;
            txtUnit.Text = "Cái";
        }
    }
}
