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
using MJERPBusinessLayer.Product_Engine;
using static MJERPBusinessLayer.Security;

namespace MJERP.ProductVariants
{
    public partial class frmAddEditVariant : Form
    {
        public enum enMode { Add, Edit };
        public enMode _Mode = enMode.Add;

        private ProductVariant _variant;
        private List<VariantBarcode> LBarcode = new List<VariantBarcode>();
        private int _CategoryID;

        public frmAddEditVariant()
        {
            InitializeComponent();
            _Mode = enMode.Add;
        }

        public frmAddEditVariant(ProductVariant variant, int CategoryId)
        {
            InitializeComponent();
            _Mode = enMode.Edit;
            _variant = variant;
            _CategoryID = CategoryId;
        }

        private void HandleScreen()
        {
            if (_Mode == enMode.Add)
            {
                this.Text = "إضافة صنف";
                chkDetails.Checked = false;
                chkDetails.Enabled = true; // تكدر تضيف مخزون أول المدة بالإضافة
            }
            else
            {
                this.Text = "تعديل صنف";
                txtProductName.Text = _variant.VariantName;

                // 1. قفل خيار المخزون الافتتاحي بالتعديل لأن التعديل ميسوي قيد أول المدة جديد
                chkDetails.Checked = false;
                chkDetails.Enabled = false;

                if (_variant.SKU != null)
                    txtsku.Text = _variant.SKU;

                // 2. جلب كل الباركودات والوحدات المرتبطة بهذا الـ VariantID من السيرفر
                LBarcode = VariantBarcodesService.GetBarcodesByVariant(_variant.VariantID) ?? new List<VariantBarcode>();

                // 3. جلب الأسعار والكميات الحالية للوحدات
                var allProducts = ProductsService.GetProducts(null)
                    .Where(x => x.VariantID == _variant.VariantID)
                    .ToList();

                dataGridView1.Rows.Clear();
                foreach (var b in LBarcode)
                {
                    int rowIndex = dataGridView1.Rows.Add();
                    var row = dataGridView1.Rows[rowIndex];

                    var unit = UnitsService.GetUnitByID(b.UnitID);
                    var existingInfo = allProducts.FirstOrDefault(x => x.UnitID == b.UnitID);

                    row.Cells["Unit"].Value = unit != null ? unit.UnitName : "";
                    row.Cells["Barcode"].Value = b.Barcode;
                    row.Cells["Quantity"].Value = existingInfo != null ? existingInfo.Quantity : 0;
                    row.Cells["BuyPrice"].Value = existingInfo != null ? existingInfo.PurchasePrice : 0;
                    row.Cells["SellPrice"].Value = existingInfo != null ? existingInfo.SalePrice : 0;
                }
            }

            ApplyGridMode();
        }

        private void ApplyGridMode()
        {
            bool isOpeningStock = (_Mode == enMode.Add && chkDetails.Checked);
            bool showPrices = (_Mode == enMode.Edit || chkDetails.Checked);

            dataGridView1.Columns["Barcode"].Visible = true;
            dataGridView1.Columns["Unit"].Visible = true;

            dataGridView1.Columns["BuyPrice"].Visible = showPrices;
            dataGridView1.Columns["SellPrice"].Visible = showPrices;
            dataGridView1.Columns["Quantity"].Visible = showPrices;

            // 🔒 بوضع التعديل الكمية للعرض فقط (تعديل الكمية يتم من شاشة الجرد)
            dataGridView1.Columns["Quantity"].ReadOnly = (_Mode == enMode.Edit);

            if (showPrices)
            {
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.IsNewRow) continue;
                    if (row.Cells["Quantity"].Value == null || row.Cells["Quantity"].Value == DBNull.Value)
                        row.Cells["Quantity"].Value = 0;
                    if (row.Cells["BuyPrice"].Value == null || row.Cells["BuyPrice"].Value == DBNull.Value)
                        row.Cells["BuyPrice"].Value = 0;
                    if (row.Cells["SellPrice"].Value == null || row.Cells["SellPrice"].Value == DBNull.Value)
                        row.Cells["SellPrice"].Value = 0;
                }
            }

            button1.Text = isOpeningStock ? "حفظ وإضافة للمخزون" : "حفظ المنتج";
        }

      

        private void SelectCategoryByID(int categoryId)
        {
            for (int i = 0; i < comboCategory.Items.Count; i++)
            {
                var item = (Entities.Category)comboCategory.Items[i];
                if (item.CategoryID == categoryId)
                {
                    comboCategory.SelectedIndex = i;
                    return;
                }
            }
        }

        private void SelectProductByID(int productId)
        {
            for (int i = 0; i < comboProudect.Items.Count; i++)
            {
                var item = (Product)comboProudect.Items[i];
                if (item.ProductID == productId)
                {
                    comboProudect.SelectedIndex = i;
                    return;
                }
            }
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

        private void LoadDataIncomboProudect()
        {
            comboProudect.Items.Clear();
            if (comboCategory.SelectedItem == null) return;

            foreach (var item in ProductsService.GetAllProductsByCategoryID(((Entities.Category)comboCategory.SelectedItem).CategoryID))
            {
                comboProudect.Items.Add(item);
            }
            if (comboProudect.Items.Count > 0)
                comboProudect.SelectedIndex = 0;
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

        private void frmAddEditVariant_Load(object sender, EventArgs e)
        {
            // 🚨 ترتيب الاستدعاء مهم جداً هنا لضمان عدم تصفير الكومبوبوكس بالتعديل
            LoadDataIncomboUnits();
            LoadDataIncomboCategory();

            if (_Mode == enMode.Edit)
            {
                SelectCategoryByID(_CategoryID);
                LoadDataIncomboProudect(); // نحدث المنتجات بناءً على الكاتيجوري الصحيح أولاً
                SelectProductByID(_variant.ProductID);
            }
            else
            {
                LoadDataIncomboProudect();
            }

            HandleScreen();
        }

        private void btnAddBarcode_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBarcode.Text))
            {
                MessageBox.Show("أدخل باركود");
                txtBarcode.Focus();
                return;
            }

            if (comboUnits.SelectedItem == null)
            {
                MessageBox.Show("اختر وحدة");
                return;
            }

            string newBarcode = txtBarcode.Text.Trim();

            // فحص التكرار بالـ Grid
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;
                if (row.Cells["Barcode"].Value?.ToString() == newBarcode)
                {
                    MessageBox.Show("تمت إضافة هذا الباركود بالفعل");
                    return;
                }
            }

            int rowIndex = dataGridView1.Rows.Add();
            DataGridViewRow newRow = dataGridView1.Rows[rowIndex];

            newRow.Cells["Unit"].Value = comboUnits.Text;
            newRow.Cells["Barcode"].Value = newBarcode;

            var selectedUnit = (Unit)comboUnits.SelectedItem;

            LBarcode.Add(new VariantBarcode
            {
                Barcode = newBarcode,
                UnitID = selectedUnit.UnitID
            });

            if (chkDetails.Checked || _Mode == enMode.Edit)
            {
                newRow.Cells["Quantity"].Value = 0;
                newRow.Cells["BuyPrice"].Value = 0;
                newRow.Cells["SellPrice"].Value = 0;
            }
            else
            {
                newRow.Cells["Quantity"].Value = DBNull.Value;
                newRow.Cells["BuyPrice"].Value = DBNull.Value;
                newRow.Cells["SellPrice"].Value = DBNull.Value;
            }

            txtBarcode.Clear();
            txtBarcode.Focus();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void comboCategory_SelectionChangeCommitted(object sender, EventArgs e)
        {
            LoadDataIncomboProudect();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("يرجى إدخال اسم النسخة");
                txtProductName.Focus();
                return;
            }

            if (comboProudect.SelectedItem == null)
            {
                MessageBox.Show("يرجى اختيار المنتج");
                return;
            }

            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("يجب إدخال باركود واحد على الأقل في الجدول");
                return;
            }

            var product = (Product)comboProudect.SelectedItem;

            // بناء الكائن بناءً على الوضع الحالي
            ProductVariant variant = new ProductVariant
            {
                ProductID = product.ProductID,
                VariantName = txtProductName.Text.Trim(),
                SKU = string.IsNullOrWhiteSpace(txtsku.Text) ? null : txtsku.Text.Trim(),
                CreatedByUserID = Session.CurrentUser.UserID,
                VariantID = (_Mode == enMode.Edit) ? _variant.VariantID : 0
            };

            ProductVariantsService service = new ProductVariantsService();

            if (_Mode == enMode.Add)
            {
                var result = service.CreateVariant(variant, LBarcode, chkDetails.Checked, dataGridView1, 1);

                if (!result.Success)
                {
                    MessageBox.Show(result.Message);
                    return;
                }

                MessageBox.Show("تمت الإضافة بنجاح");
            }
            else
            {
                var result = service.UpdateVariant(variant, LBarcode, dataGridView1);
                // بوضع التعديل نرسل اللستة الجديدة كاملة للسيرفر حتى يمسح القديم وينزل الجديد

                if (!result.Success)
                {
                    MessageBox.Show(result.Message);
                    return;
                }

                MessageBox.Show("تم التعديل بنجاح");
                this.Close(); // بوضع التعديل نغلق الفورم فوراً بعد النجاح
                return;
            }

            // إعادة تهيئة الحقول (بوضع الإضافة فقط)
            LBarcode.Clear();
            dataGridView1.Rows.Clear();
            txtProductName.Clear();
            txtsku.Clear();
            txtBarcode.Clear();
            comboUnits.SelectedIndex = 0;
            txtProductName.Focus();
        }

        private void حذفToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                string barcodeToDelete = dataGridView1.CurrentRow.Cells["Barcode"].Value?.ToString();

                // مسح الباركود من اللستة البرمجية همين مو بس من الجريد
                LBarcode.RemoveAll(x => x.Barcode == barcodeToDelete);

                dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
            }
        }

        private void chkDetails_CheckedChanged(object sender, EventArgs e)
        {
            ApplyGridMode();
        }
    }
}