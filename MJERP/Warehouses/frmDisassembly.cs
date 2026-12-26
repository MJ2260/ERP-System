using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Entities;
using MJERPBusinessLayer.Core;
using MJERPBusinessLayer.Inventory_Engine;
using MJERPBusinessLayer.Product_Engine;
using Shared.DTOs;
using static MJERPBusinessLayer.Security;

namespace MJERP.Warehouses
{
    public partial class frmDisassembly : Form
    {
        private void LoadDataIncomboWarehouses()
        {
            comboWarehouse.Items.Clear();
            foreach (var item in BranchWarehouseService.GetWarehousesByUserID(Session.CurrentUser.UserID))
            {
                comboWarehouse.Items.Add(item);
            }
            comboWarehouse.SelectedIndex = 0;
        }
        private void LoadDataIncomboCategory()
        {
            cbCategories.Items.Clear();
            foreach (var item in CategoriesService.GetAllCategories())
            {
                cbCategories.Items.Add(item);
            }
            if (cbCategories.Items.Count > 0)

                cbCategories.SelectedIndex = 0;
        }
        private void LoadDataIncomboProudect()
        {
            cbProducts.Items.Clear();
            foreach (var item in ProductsService.GetAllProductsByCategoryID(((Entities.Category)cbCategories.SelectedItem).CategoryID))
            {
                cbProducts.Items.Add(item);
            }
            if (cbProducts.Items.Count > 0)

                cbProducts.SelectedIndex = 0;
        }

        private void LoadDataIncomboVariants()
        {
            cbVariants.Items.Clear();
            foreach(var  item in ProductVariantsService .GetVariantsByProductID(((Product)cbProducts.SelectedItem).ProductID))
            {
                cbVariants.Items.Add(item);
            }
            if (cbVariants.Items.Count > 0)

                cbVariants.SelectedIndex = 0;
        }
        private void LoadDataIncomboUnits()
        {
            comboFromUnit.Items.Clear();
            comboToUnit.Items.Clear();

            foreach (var item in UnitsService.GetAllUnits())
            {
                comboFromUnit.Items.Add(item);
                comboToUnit.Items.Add(item);

            }
            if (comboFromUnit.Items.Count > 0 && comboToUnit.Items.Count > 0)
{
                comboFromUnit.SelectedIndex = 0;
                comboToUnit.SelectedIndex = 0;

            }
        }
        public frmDisassembly()
        {
            InitializeComponent();
        }
        private void UpdatePreviewLabel()
        {
            // 1. نقرأ الكمية من الـ NumericUpDown
            decimal qty = numQty.Value;

            // 2. نشيك إذا المحاسب كاتب رقم صحيح بـ تيكست بوكس السعة
            if (decimal.TryParse(txtSubItemsCount.Text, out decimal subItems) && qty > 0)
            {
                // نحسب الحسبة (الكمية × السعة)
                decimal totalAdded = qty * subItems;

                // نحدث نص الليبل وننطيه لون ينبه المستخدم
                lblPreview.Text = $"⚠️ سيتم خصم ({qty}) من الوحدة الكبيرة، وإضافة ({totalAdded}) قطعة/كيلو للمخزن الحركي.";
                lblPreview.ForeColor = Color.DarkOrange; // لون برتقالي للتنبيه
            }
            else
            {
                // إذا الحقول فارغة أو صفر، يختفي النص
                lblPreview.Text = "يرجى اختيار مادة وإدخال الكميات لعرض المعاينة...";
                lblPreview.ForeColor = Color.Gray;
            }
        }
        private void label5_Click(object sender, EventArgs e)
        {

        }

       
        private void txtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // إلغاء صوت الـ Beep مال الويندوز
                string barcode = txtBarcode.Text.Trim();

                if (string.IsNullOrEmpty(barcode)) return;

                // 1. استدعاء السيرفيس المباشر مالتنا
                var scannedItem = ProductVariantsService.GetVariantDetailsByBarcode(barcode);

                if (scannedItem != null)
                {
                    // تفكيك القيم من الـ Tuple
                    int targetCategoryID = scannedItem.CategoryID;
                    int targetProductID = scannedItem.ProductID;
                    int targetVariantID = scannedItem.VariantID;
                    int targetUnitID = scannedItem.ScannedUnitID;

                    // 🎯 أ: تعيين الكاتيجوري (التصنيف)
                    foreach (Entities.Category cat in cbCategories.Items)
                    {
                        if (cat.CategoryID == targetCategoryID)
                        {
                            cbCategories.SelectedItem = cat;
                            break;
                        }
                    }

                    // لتأكيد تحديث المنتجات بناءً على الكاتيجوري المختار
                    LoadDataIncomboProudect();

                    // 🎯 ب: تعيين المنتج
                    foreach (Entities.Product prod in cbProducts.Items)
                    {
                        if (prod.ProductID == targetProductID)
                        {
                            cbProducts.SelectedItem = prod;
                            break;
                        }
                    }

                    // لتأكيد تحديث الأصناف (الـ Variants) بناءً على المنتج المختار
                    LoadDataIncomboVariants(); // (تأكد من اسم دالة تحديث الأصناف عندك)

                    // 🎯 جـ: تعيين الصنف (الـ Variant)
                    foreach (Entities.ProductVariant variant in cbVariants.Items)
                    {
                        if (variant.VariantID == targetVariantID)
                        {
                            cbVariants.SelectedItem = variant;
                            break;
                        }
                    }

                    // 🎯 د: تعيين وحدة السحب الكبيرة (comboFromUnit) تلقائياً بالوحدة المضروبة
                    foreach (Entities.Unit unit in comboFromUnit.Items)
                    {
                        if (unit.UnitID == targetUnitID)
                        {
                            comboFromUnit.SelectedItem = unit;
                            break;
                        }
                    }

                    // تصفير خانة عدد القطع والكمية
                    txtSubItemsCount.Text = "";
                    numQty.Value = 1;

                    // انقل المؤشر فوراً للكومبو بوكس الثاني (إلى وحدة) حتى يختار الكيلو
                    comboToUnit.Focus();
                }
                else
                {
                    MessageBox.Show("عذراً، هذا الباركود غير مسجل بالنظام!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    ClearForm();
                    txtBarcode.Focus();
                }
            }
        }
        private void ClearForm()
        {
            if (cbCategories.Items.Count > 0) cbCategories.SelectedIndex = 0;
            if (cbProducts.Items.Count > 0) cbProducts.SelectedIndex = 0;
            if (cbVariants.Items.Count > 0) cbVariants.SelectedIndex = 0;
            if (comboFromUnit.Items.Count > 0) comboFromUnit.SelectedIndex = 0;
            if (comboToUnit.Items.Count > 0) comboToUnit.SelectedIndex = 0;

            txtSubItemsCount.Text = "";
            numQty.Value = 1;
            txtBarcode.Text = "";
        }
        private void frmDisassembly_Load(object sender, EventArgs e)
        {
            LoadDataIncomboUnits();
            LoadDataIncomboCategory();
            LoadDataIncomboProudect();
            LoadDataIncomboVariants();
            LoadDataIncomboWarehouses();
        }
        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (cbVariants.SelectedItem == null)
            {
                MessageBox.Show("يرجى اختيار الصنف أولاً!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (comboFromUnit.SelectedItem == null || comboToUnit.SelectedItem == null)
            {
                MessageBox.Show("يرجى اختيار الوحدات بشكل صحيح!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (comboWarehouse.SelectedItem == null)
            {
                MessageBox.Show("يرجى اختيار المخزن!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int variantID = ((Entities.ProductVariant)cbVariants.SelectedItem).VariantID;
            int fromUnitID = ((Entities.Unit)comboFromUnit.SelectedItem).UnitID;
            int toUnitID = ((Entities.Unit)comboToUnit.SelectedItem).UnitID;
            int currentWarehouseID = ((WarehouseDTO)comboWarehouse.SelectedItem).WarehouseID;
            decimal qty = numQty.Value;

            // 🚫 منع التفكيك لنفس الوحدة
            if (fromUnitID == toUnitID)
            {
                MessageBox.Show("لا يمكن التفكيك إلى نفس الوحدة! اختر وحدة أصغر.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 🚫 منع الكمية صفر أو سالب
            if (qty <= 0)
            {
                MessageBox.Show("يجب أن تكون الكمية المراد تفكيكها أكبر من صفر!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtToUnitPurchasePrice.Text, out decimal toUnitPurchasePrice) || toUnitPurchasePrice < 0)
            {
                MessageBox.Show("يرجى إدخال سعر شراء صحيح للوحدة الجديدة!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtToUnitPurchasePrice.Focus();
                return;
            }
            if (!decimal.TryParse(txtToUnitSalePrice.Text, out decimal toUnitSalePrice) || toUnitSalePrice < 0)
            {
                MessageBox.Show("يرجى إدخال سعر بيع صحيح للوحدة الجديدة!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtToUnitSalePrice.Focus();
                return;
            }

            if (!decimal.TryParse(txtSubItemsCount.Text, out decimal subItemsCount) || subItemsCount <= 0)
            {
                MessageBox.Show("يرجى إدخال سعة وحدة صالحة!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSubItemsCount.Focus();
                return;
            }

            string msg = $"هل أنت متأكد من تفكيك ({qty}) وحدة كبيرة وتحويلها إلى ({qty * subItemsCount}) بالأسعار الجديدة؟";
            if (MessageBox.Show(msg, "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;

            try
            {
                int currentUserID = Session.CurrentUser.UserID;

                StockService stockService = new StockService();
                var result = stockService.CreateDisassembly(variantID, fromUnitID, toUnitID, qty, subItemsCount, currentWarehouseID, currentUserID, toUnitPurchasePrice, toUnitSalePrice);

                if (result.Success)
                {
                    MessageBox.Show(result.Message, "تمت العملية بنجاح 🚀", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    txtToUnitPurchasePrice.Text = "";
                    txtToUnitSalePrice.Text = "";
                    txtBarcode.Focus();
                }
                else
                {
                    MessageBox.Show(result.Message, "فشل في التنفيذ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cbCategories_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cbCategories.SelectedItem != null)
            {
                LoadDataIncomboProudect();
            }
        }

        private void cbProducts_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cbProducts.SelectedItem != null)
            {
                LoadDataIncomboVariants();
            }
        }

        private void numQty_ValueChanged(object sender, EventArgs e)
        {
            UpdatePreviewLabel();
        }

        private void txtSubItemsCount_TextChanged(object sender, EventArgs e)
        {
            UpdatePreviewLabel();
        }

        private void cbProducts_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDataIncomboVariants();

        }

        private void cbCategories_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDataIncomboProudect();

        }
    }
    
}
