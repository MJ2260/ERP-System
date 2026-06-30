using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.ComponentModel.Com2Interop;
using Entities;
using MJERP.Products;
using MJERP.ProductVariants;
using MJERP.Sales;
using MJERPBusinessLayer;
using MJERPBusinessLayer.Common;
using MJERPBusinessLayer.Core;
using MJERPBusinessLayer.Financial_Engine;
using MJERPBusinessLayer.Product_Engine;
using MJERPBusinessLayer.Purchase_Engine;
using Shared.DTOs;
using static MJERPBusinessLayer.Security;

namespace MJERP.Purchases
{
    public partial class UCPurchaseInvoice : UserControl
    {
        private MainForm mainForm;
        private void LoadDataIncomboCashBox()
        {
            comboCashBox.Items.Clear();

            foreach
            (
                var item in
                CashBoxesService.GetAllCashBoxes()
            )
            {
                comboCashBox.Items.Add(item);
            }

            comboCashBox.SelectedIndex = 2;
        }
        public UCPurchaseInvoice(MainForm frm)
        {
            InitializeComponent();
            this.mainForm = frm;
        }
        private void LoadDataIncomboWarehouses()
        {
            comboWarehouses.Items.Clear();
            foreach (var item in BranchWarehouseService.GetWarehousesByUserID(Session.CurrentUser.UserID))
            {
                comboWarehouses.Items.Add(item);
            }
            if (comboWarehouses.Items.Count > 0)

                comboWarehouses.SelectedIndex = 0;
        }

        private void LoadSuppliers()
        {
            cmbSuppliers.Items.Clear();

            foreach (var item in SuppliersService.GetAllSuppliers())
            {
                cmbSuppliers.Items.Add(item);
            }

            if (cmbSuppliers.Items.Count > 0)
                cmbSuppliers.SelectedIndex = 0;
            cmbSuppliers.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbSuppliers.AutoCompleteSource = AutoCompleteSource.ListItems;
        }
        private void LoadDataIncomboUnits()
        {
            comboUnits.Items.Clear();
            foreach (var item in UnitsService.GetAllUnits())
            {
                comboUnits.Items.Add(item);
            }
            if (comboUnits.Items.Count > 0)

                comboUnits.SelectedIndex = 0;
        }
        private void LoadPaymentTypes()
        {
            cmbPaymentType.Items.Clear();

            foreach (var item in PaymentTypesService.GetAll())
            {
                cmbPaymentType.Items.Add(item);
            }

            if (cmbPaymentType.Items.Count > 0)
                cmbPaymentType.SelectedIndex = 0;
        }
        private void LoadDataIncomboCategory()
        {
            comboCategory.Items.Clear();
            foreach (var item in CategoriesService.GetAllCategories())
            {
                comboCategory.Items.Add(item);
            }
            if (comboCategory.Items.Count > 0)

                comboCategory.SelectedIndex = 0;
        }

        private void LoadDataIncomboProudect()
        {
            comboProudect.Items.Clear();

            var selectedCategory = comboCategory.SelectedItem as Entities.Category;

            if (selectedCategory?.CategoryID != null)
            {
                List<Product> products =
                    ProductsService.GetAllProductsByCategoryID(selectedCategory.CategoryID);

                if (products != null && products.Count > 0)
                {
                    foreach (var item in products)
                    {
                        comboProudect.Items.Add(item);
                    }

                    comboProudect.SelectedIndex = 0;
                }
            }
        }

        private void LoadDataIncomboVariants()
        {
            comboVariants.Items.Clear();
            var obj = (Product)comboProudect.SelectedItem;
            var Unit = (Unit)comboUnits.SelectedItem;
            if (obj == null || Unit == null)
                return;
            foreach (var item in ProductVariantsService.GetVariantsByProductIdAndUnitID(obj.ProductID, Unit.UnitID))
            {
                comboVariants.Items.Add(item);
            }
            if (comboVariants.Items.Count > 0)
                comboVariants.SelectedIndex = 0;
        }

        private void Return_Click(object sender, EventArgs e)
        {
            UCPurchaseDashBoard uc = new UCPurchaseDashBoard(mainForm); // اسم اليوزر كنترول مالك

            uc.Dock = DockStyle.Fill; // ياخذ كل المساحة

            mainForm.MainPanel.Controls.Clear(); // تنظيف

            mainForm.MainPanel.Controls.Add(uc); // إضافة اليوزر كنترول
        }

        private void UCPurchaseInvoice_Load(object sender, EventArgs e)
        {
            Refresh();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var product = (Product)comboProudect.SelectedItem;
            var unit = (Unit)comboUnits.SelectedItem;
            var variant = (ProductVariant)comboVariants.SelectedItem;

            if (product == null || unit == null || variant == null)
            {
                MessageBox.Show("يجب ان تكون البيانات صحيحة");
                return;
            }



            // 🔥 هنا تجيب السعر من الداتابيس
            var price = VariantUnitPricesService.GetPrice(variant.VariantID, unit.UnitID);

            decimal buyPrice = price?.PurchasePrice ?? 0;
            decimal sellPrice = price?.SalePrice ?? 0;

            bool found = false;

            foreach (DataGridViewRow row in dgvInvoice.Rows)
            {
                if (row.IsNewRow) continue;
                if (Convert.ToInt32(row.Cells["VariantID"].Value) == variant.VariantID
&& Convert.ToInt32(row.Cells["UnitID"].Value) == unit.UnitID)
                {
                    int qty = row.Cells["Qty"].Value != null
                        ? Convert.ToInt32(row.Cells["Qty"].Value)
                        : 0;

                    qty++;

                    row.Cells["Qty"].Value = qty;
                    row.Cells["Total"].Value = qty * buyPrice;

                    found = true;
                    break;
                }
            }

            // ➕ إذا ما موجود
            if (!found)
            {
                dgvInvoice.Rows.Add(
                    variant.VariantName,
                    unit.UnitName,
                    variant.VariantID,
                    unit.UnitID,
                    variant.Barcode,
                    1,
                    buyPrice,
                    sellPrice,
                    buyPrice
                );
            }

        }

        private void comboUnits_SelectionChangeCommitted(object sender, EventArgs e)
        {
            LoadDataIncomboVariants();
        }

        private void comboProudect_SelectionChangeCommitted(object sender, EventArgs e)
        {
            LoadDataIncomboVariants();
        }

        private void comboCategory_SelectionChangeCommitted(object sender, EventArgs e)
        {
            LoadDataIncomboProudect();
            LoadDataIncomboVariants();

        }


        private void Refresh()
        {
            LoadDataIncomboWarehouses();
            LoadDataIncomboUnits();
            LoadDataIncomboCategory();
            LoadDataIncomboProudect();
            LoadDataIncomboVariants();
            LoadSuppliers();
            LoadPaymentTypes();
            LoadDataIncomboCashBox();
            dgvInvoice.Columns["BuyPrice"].DefaultCellStyle.Format = "N2";
            dgvInvoice.Columns["SellPrice"].DefaultCellStyle.Format = "N2";
            dgvInvoice.Columns["Total"].DefaultCellStyle.Format = "N2";

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            frmAddEditProduct frmAddEditProduct = new frmAddEditProduct();
            frmAddEditProduct.ShowDialog();
            Refresh();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            frmAddEditVariant frmAddEditVariant = new frmAddEditVariant();
            frmAddEditVariant.ShowDialog();
            Refresh();
        }

        private void dgvInvoice_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvInvoice.Rows[e.RowIndex];

            // 🔥 إذا تغيرت الكمية أو سعر الشراء
            if (dgvInvoice.Columns[e.ColumnIndex].Name == "Qty" ||
                dgvInvoice.Columns[e.ColumnIndex].Name == "BuyPrice")
            {
                decimal buyPrice = row.Cells["BuyPrice"].Value != null
                    ? Convert.ToDecimal(row.Cells["BuyPrice"].Value)
                    : 0;

                int qty = row.Cells["Qty"].Value != null
                    ? Convert.ToInt32(row.Cells["Qty"].Value)
                    : 0;

                row.Cells["Total"].Value = qty * buyPrice;

                // 🔥 تحديث مجموع الفاتورة
                CalculateInvoiceTotal();
            }
        }

        private void dgvInvoice_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvInvoice.IsCurrentCellDirty)
            {
                dgvInvoice.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private decimal CalculateInvoiceTotalde()
        {
            decimal total = 0;

            foreach (DataGridViewRow row in dgvInvoice.Rows)
            {
                if (row.IsNewRow) continue;

                total += row.Cells["Total"].Value != null
                    ? Convert.ToDecimal(row.Cells["Total"].Value)
                    : 0;
            }

         return total;
        } 
        private void CalculateInvoiceTotal()
        {
            decimal total = 0;

            foreach (DataGridViewRow row in dgvInvoice.Rows)
            {
                if (row.IsNewRow) continue;

                total += row.Cells["Total"].Value != null
                    ? Convert.ToDecimal(row.Cells["Total"].Value)
                    : 0;
            }

            lblTotal.Text = total.ToString("N2");
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                HandleBarcode();
            }
        }

        private void HandleBarcode()
        {
            string barcode = txtBarcode.Text.Trim();

            if (string.IsNullOrWhiteSpace(barcode))
                return;

            VariantBarcodesService service = new VariantBarcodesService();

            var item = service.GetItemByBarcode(barcode);

            if (item == null)
            {
                MessageBox.Show("الباركود غير موجود");
                txtBarcode.Clear();
                txtBarcode.Focus();
                return;
            }
            Refresh();
            // 1️⃣ أول شي الوحدة
            comboUnits.SelectedItem = comboUnits.Items
                .Cast<Unit>()
                .FirstOrDefault(x => x.UnitID == item.UnitID);

            // 2️⃣ بعدها المنتج
            comboProudect.SelectedItem = comboProudect.Items
                .Cast<Product>()
                .FirstOrDefault(x => x.ProductID == item.ProductID);

            // 3️⃣ هسه نحمل الفاريانتات (بعد الاثنين)
            LoadDataIncomboVariants();

            // 4️⃣ نحدد الفاريانت
            comboVariants.SelectedItem = comboVariants.Items
                .Cast<ProductVariant>()
                .FirstOrDefault(x => x.VariantID == item.VariantID);

            // 🔥 بعدها يضيف للفاتورة
            AddToInvoice(item);

            txtBarcode.Clear();
            txtBarcode.Focus();
        }

        private void AddToInvoice(BarcodeResultDto item)
        {
            bool found = false;

            foreach (DataGridViewRow row in dgvInvoice.Rows)
            {
                if (row.IsNewRow) continue;

                if (Convert.ToInt32(row.Cells["VariantID"].Value) == item.VariantID &&
                    Convert.ToInt32(row.Cells["UnitID"].Value) == item.UnitID)
                {
                    int qty = Convert.ToInt32(row.Cells["Qty"].Value);
                    qty++;

                    row.Cells["Qty"].Value = qty;
                    row.Cells["Total"].Value = qty * item.PurchasePrice;

                    found = true;
                    break;
                }
            }

            if (!found)
            {
                dgvInvoice.Rows.Add(
                    item.VariantName,
                    item.UnitName,
                    item.VariantID,
                    item.UnitID,
                    item.Barcode,
                    1,
                    item.PurchasePrice,
                    item.SalePrice,
                    item.PurchasePrice
                );
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                PurchaseInvoice purchase = new PurchaseInvoice();

                // 🔴 بيانات الفاتورة
                purchase.SupplierID = ((Supplier)cmbSuppliers.SelectedItem).SupplierID;
                purchase.BranchID = Session.CurrentUser.BranchID;
                purchase.WarehouseID = ((WarehouseDTO)comboWarehouses.SelectedItem).WarehouseID;
                purchase.PaymentTypeID = ((PaymentType)cmbPaymentType.SelectedItem).PaymentTypeID;

                purchase.CashBoxID = ((CashBox)comboCashBox.SelectedItem).CashBoxID;
                if(purchase.CashBoxID != 0)
                {if (CalculateInvoiceTotalde() > CashBoxesService.GetCashBoxBalance(purchase.CashBoxID).CurrentBalance)
                    {
                        MessageBox.Show("لا توجد سيولة كافيه في هذا الصندوق " + CashBoxesService.GetCashBoxBalance(purchase.CashBoxID).CashBoxName);
                        return;
                    }
                }

                purchase.CreatedByUserID = Session.CurrentUser.UserID;

                // 🔵 الأصناف
                purchase.Items = new List<PurchaseInvoiceItem>();

                foreach (DataGridViewRow row in dgvInvoice.Rows)
                {
                    if (row.IsNewRow) continue;

                    PurchaseInvoiceItem item = new PurchaseInvoiceItem();

                    item.VariantID = Convert.ToInt32(row.Cells["VariantID"].Value);
                    item.UnitID = Convert.ToInt32(row.Cells["UnitID"].Value);
                    item.Quantity = Convert.ToDecimal(row.Cells["Qty"].Value);

                    // 🔥 مهم
                    item.UnitPrice = Convert.ToDecimal(row.Cells["BuyPrice"].Value);
                    item.SalePrice = Convert.ToDecimal(row.Cells["SellPrice"].Value);
                    
                    purchase.Items.Add(item);
                }

                


                // 🔥 استدعاء السيرفيس
                PurchaseInvoicesService service = new PurchaseInvoicesService();

                var result = service.CreatePurchase(purchase);

                if (!result.Success)
                {
                    MessageBox.Show(result.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show("تمت عملية الشراء بنجاح ✅", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 🧹 تنظيف الشاشة
                dgvInvoice.Rows.Clear();
                txtBarcode.Clear();
                txtBarcode.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ: " + ex.Message);
            }
        }

        private void cmbPaymentType_SelectionChangeCommitted(object sender, EventArgs e)
        {
        }
    }
}
