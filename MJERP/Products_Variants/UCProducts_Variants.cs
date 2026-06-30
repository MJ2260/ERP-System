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
            comboWarehouses.SelectedIndex = 1;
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
            if (dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("يرجى اختيار عنصر");
                return;
            }
            ProductVariant variant = ProductVariantsService.GetVariantByID(Convert.ToInt32(dgvProducts.CurrentRow.Cells[9].Value));
            variant.ProductID = Convert.ToInt32(dgvProducts.CurrentRow.Cells[8].Value);
            variant.VariantName = dgvProducts.CurrentRow.Cells[2].Value.ToString();
            variant.VariantID = Convert.ToInt32(dgvProducts.CurrentRow.Cells[9].Value);
            variant.Barcode = dgvProducts.CurrentRow.Cells[1].Value.ToString();
            variant.UnitID = Convert.ToInt32(dgvProducts.CurrentRow.Cells[11].Value);

            frmAddEditVariant frm = new frmAddEditVariant(variant, Convert.ToInt32(dgvProducts.CurrentRow.Cells[10].Value));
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
            Product product = new Product();
            product.ProductID = Convert.ToInt32(dgvProducts.CurrentRow.Cells[8].Value);
            product.ProductName = dgvProducts.CurrentRow.Cells[0].Value.ToString();
            product.CategoryID = Convert.ToInt32(dgvProducts.CurrentRow.Cells[10].Value);
            product.BaseUnitID = Convert.ToInt32(dgvProducts.CurrentRow.Cells[11].Value);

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
            Entities.Category category = new Entities.Category();
            category.CategoryID = Convert.ToInt32(dgvProducts.CurrentRow.Cells[10].Value);
            category.CategoryName = CategoriesService.GetCategoryByID(category.CategoryID).CategoryName;
            category.Description = CategoriesService.GetCategoryByID(category.CategoryID).Description;

            frmAddEditCategory Category = new frmAddEditCategory(category);
            Category.ShowDialog();
            LoadProducts(GetSelectedWarehouse());
        }

        private void Invoicecard_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
