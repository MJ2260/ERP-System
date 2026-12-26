using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Entities;
using MJERP.Category;
using MJERP.Products;
using MJERP.ProductVariants;
using MJERPBusinessLayer.Core;
using MJERPBusinessLayer.Product_Engine;
using Shared.DTOs;
using static MJERPBusinessLayer.Security;

namespace MJERP.Products_Variants
{
    public partial class UCProducts_Variants : UserControl
    {
        public UCProducts_Variants()
        {
            InitializeComponent();
        }

        private void LoadProducts(int? warehouseId = null)
        {
            try
            {
                dgvProducts.Rows.Clear();

                var list = ProductsService.GetProducts(warehouseId);

                // 🔥 الفلترة
                switch (comboFilter.Text)
                {
                    case "متوفر":
                        list = list.Where(x => x.Quantity > 0).ToList();
                        break;

                    case "غير متوفر":
                        list = list.Where(x => x.Quantity == 0).ToList();
                        break;

                    case "فعال":
                        list = list.Where(x => x.Status == "Active").ToList();
                        break;

                    case "غير فعال":
                        list = list.Where(x => x.Status == "Not Active").ToList();
                        break;

                    case "الأكثر مبيعاً":
                        list = list.OrderByDescending(x => x.SoldQuantity).ToList();
                        break;

                    case "الأقل مبيعاً":
                        list = list.OrderBy(x => x.SoldQuantity).ToList();
                        break;
                }

                foreach (var item in list)
                {
                    int rowIndex = dgvProducts.Rows.Add();
                    var row = dgvProducts.Rows[rowIndex];

                    // 👀 ظاهر
                    row.Cells["colProductName"].Value = item.ProductName;
                    row.Cells["colVariantName"].Value = item.VariantName;
                    row.Cells["colUnitName"].Value = item.UnitName;


                    row.Cells["colQuantity"].Value = item.Quantity;
                    row.Cells["colSalePrice"].Value = item.SalePrice;
                    row.Cells["colPurchasePrice"].Value = item.PurchasePrice;
                    row.Cells["colUnitID"].Value = item.UnitID;


                    row.Cells["colStatus"].Value = item.Status;

                    // 🔒 مخفي
                    row.Cells["colProductID"].Value = item.ProductID;
                    row.Cells["colVariantID"].Value = item.VariantID;
                    row.Cells["colCategoryID"].Value = item.CategoryID;
                    row.Cells["Barcode"].Value = item.Barcode;

                    // 🎨 تحسينات UI
                    if (item.Quantity == 0)
                    {
                        row.DefaultCellStyle.BackColor = Color.LightPink; // نفذ
                    }

                    if (item.Status == "Not Active")
                    {
                        row.DefaultCellStyle.ForeColor = Color.Gray; // غير فعال
                    }
                }

                // 🔥 تنسيق (مرة وحدة)
                dgvProducts.Columns["colQuantity"].DefaultCellStyle.Format = "N2";
                dgvProducts.Columns["colSalePrice"].DefaultCellStyle.Format = "N0";
                dgvProducts.Columns["colPurchasePrice"].DefaultCellStyle.Format = "N0";
                // بعد الفوريتش
                dgvProducts.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل البيانات: " + ex.Message);
            }
        }

        private void LoadDataIncomboWarehouses()
        {
            comboWarehouses.Items.Clear();
            comboWarehouses.Items.Add("الكل");
            foreach (var item in BranchWarehouseService.GetWarehousesByUserID(Session.CurrentUser.UserID))
            {
                comboWarehouses.Items.Add(item);
            }

            if (comboWarehouses.Items.Count > 1)
                comboWarehouses.SelectedIndex = 1;
            else
                comboWarehouses.SelectedIndex = 0;
        }
        private void cardpanel_Resize(object sender, EventArgs e)
        {
            int width = flowLayoutPanel1.Width;

            int cardWidth = 195; // 👈 الحجم الأساسي

            if (width > 1400)
                cardWidth = 220;


            foreach (Control ctrl in flowLayoutPanel1.Controls)
            {
                ctrl.Width = cardWidth;
            }
        }

        private void UCProducts_Variants_Load(object sender, EventArgs e)
        {
            LoadDataIncomboWarehouses();
            comboFilter.SelectedIndex = 0;
        }

        private int? GetSelectedWarehouse()
        {
            if (comboWarehouses.Text == "الكل")
            {
               return null;
            }
            else
               return ((WarehouseDTO)comboWarehouses.SelectedItem).WarehouseID;
        }

        private void comboWarehouses_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadProducts(GetSelectedWarehouse());
        }

        private void comboFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadProducts(GetSelectedWarehouse());
        }

        private void Open_AddVairnt(object sender, EventArgs e)
        {
            frmAddEditVariant frm = new frmAddEditVariant();
            frm.ShowDialog();
            LoadProducts(GetSelectedWarehouse());
        }
        private void Edit_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null)
            {
                MessageBox.Show("يرجى اختيار عنصر أولاً", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int variantID = Convert.ToInt32(dgvProducts.CurrentRow.Cells["colVariantID"].Value);
            ProductVariant variant = ProductVariantsService.GetVariantByID(variantID);

            if (variant == null)
            {
                MessageBox.Show("الصنف غير موجود!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            variant.ProductID = Convert.ToInt32(dgvProducts.CurrentRow.Cells["colProductID"].Value);
            variant.VariantName = dgvProducts.CurrentRow.Cells["colVariantName"].Value?.ToString() ?? "";
            variant.VariantID = variantID;
            variant.Barcode = dgvProducts.CurrentRow.Cells["Barcode"].Value?.ToString() ?? "";
            variant.UnitID = Convert.ToInt32(dgvProducts.CurrentRow.Cells["colUnitID"].Value);

            int categoryID = Convert.ToInt32(dgvProducts.CurrentRow.Cells["colCategoryID"].Value);

            frmAddEditVariant frm = new frmAddEditVariant(variant, categoryID);
            frm.ShowDialog();
            LoadProducts(GetSelectedWarehouse());
        }

        private void AddProduct(object sender, EventArgs e)
        {
            frmAddEditProduct frmAddEditProduct = new frmAddEditProduct();
            frmAddEditProduct.ShowDialog();
            LoadProducts(GetSelectedWarehouse());
        }

        private void UpdateProduct(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null)
            {
                MessageBox.Show("يرجى اختيار منتج من الجدول أولاً", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Product product = new Product
            {
                ProductID = Convert.ToInt32(dgvProducts.CurrentRow.Cells["colProductID"].Value),
                ProductName = dgvProducts.CurrentRow.Cells["colProductName"].Value?.ToString() ?? "",
                CategoryID = Convert.ToInt32(dgvProducts.CurrentRow.Cells["colCategoryID"].Value),
                BaseUnitID = Convert.ToInt32(dgvProducts.CurrentRow.Cells["colUnitID"].Value)
            };

            frmAddEditProduct frmAddEditProduct = new frmAddEditProduct(product);
            frmAddEditProduct.ShowDialog();
            LoadProducts(GetSelectedWarehouse());
        }

        private void AddCategory(object sender, EventArgs e)
        {
            frmAddEditCategory category = new frmAddEditCategory();
            category.ShowDialog();
            LoadProducts(GetSelectedWarehouse());


        }

        private void EditCategory(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null)
            {
                MessageBox.Show("يرجى اختيار عنصر من الجدول أولاً", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int categoryID = Convert.ToInt32(dgvProducts.CurrentRow.Cells["colCategoryID"].Value);
            var existingCategory = CategoriesService.GetCategoryByID(categoryID);

            if (existingCategory == null)
            {
                MessageBox.Show("التصنيف غير موجود!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            frmAddEditCategory Category = new frmAddEditCategory(existingCategory);
            Category.ShowDialog();
            LoadProducts(GetSelectedWarehouse());
        }

        private void Invoicecard_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
