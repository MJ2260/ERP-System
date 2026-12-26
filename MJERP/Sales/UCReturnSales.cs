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
using MJERPBusinessLayer.Financial_Engine;
using MJERPBusinessLayer.Inventory_Engine;
using MJERPBusinessLayer.Product_Engine;
using MJERPBusinessLayer.Returns_Engins.SalesReturns_Engin;
using MJERPBusinessLayer.Sales_Engine;
using Shared.DTOs;
using static MJERPBusinessLayer.Security;

namespace MJERP.Sales
{
    public partial class UCReturnSales : UserControl
    {
        public enum AdjustmentTypeEnum
        {
            Damaged = 1,
            Expired = 2,
            Broken = 3,
            Lost = 4
        }


        private MainForm mainForm;
        private SalesInvoice _SaleInvoic;
        private List<SalesInvoiceItem> _Items;
        public UCReturnSales(MainForm mfrm)
        {
            InitializeComponent();
            mainForm = mfrm;
        }


        private void HandlePicBox()
        {

            PictureBox pic = new PictureBox();

            pic.Location = new Point(539, 265);
            pic.Size = new Size(290, 100);

            pic.Image = MJERP.Properties.Resources.MJ_Word1;

            pic.SizeMode = PictureBoxSizeMode.Zoom;
            pic.BackColor = Color.Transparent;
            pic.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

            panelImage.Controls.Add(pic);
        }

        private void LoadGrid(List<SalesReturnItemDTO> items)
        {
            dgvReturn.Rows.Clear();

            foreach (var item in items)
            {
                int rowIndex = dgvReturn.Rows.Add();
                var row = dgvReturn.Rows[rowIndex];

                // ✅ جلب اسم الوحدة وإضافته بين قوسين يم اسم المنتج
                string unitName = UnitsService.GetUnitByID(item.UnitID)?.UnitName;
                row.Cells["ProductName"].Value = string.IsNullOrWhiteSpace(unitName)
                    ? item.ProductName
                    : $"{item.ProductName} ({unitName})";

                row.Cells["SoldQuantity"].Value = item.SoldQuantity;
                row.Cells["ReturnedQuantity"].Value = item.ReturnedQuantity;
                row.Cells["RemainingQuantity"].Value = item.RemainingQuantity;

                row.Cells["ReturnQuantity"].Value = 0;
                row.Cells["ConditionStatus"].Value = DBNull.Value;
                row.Cells["AdjustmentType"].Value = DBNull.Value;

                row.Cells["UnitPrice"].Value = item.UnitPrice;
                row.Cells["TotalAmount"].Value = 0;

                // 🔒 مخفي
                row.Cells["SalesInvoiceItemID"].Value = item.SalesInvoiceItemID;
                row.Cells["VariantID"].Value = item.VariantID;
                row.Cells["UnitID"].Value = item.UnitID;

                dgvReturn.Columns["UnitPrice"].DefaultCellStyle.Format = "N2";
                dgvReturn.Columns["SoldQuantity"].DefaultCellStyle.Format = "N2";
                dgvReturn.Columns["ReturnedQuantity"].DefaultCellStyle.Format = "N2";
                dgvReturn.Columns["RemainingQuantity"].DefaultCellStyle.Format = "N2";
                dgvReturn.Columns["ReturnQuantity"].DefaultCellStyle.Format = "N2";
                dgvReturn.Columns["TotalAmount"].DefaultCellStyle.Format = "N2";
            }
        }
     
        private void CalculateTotalPrice()
        {
            if(_SaleInvoic.PaymentTypeID == 2)
            {
                lblRefundAmount.Text = "سيتم انقاص المبلغ من الدين المتبقي";
                return;
            }
            decimal total = 0;
            foreach (DataGridViewRow row in dgvReturn.Rows)
            {
                total += Convert.ToDecimal(row.Cells["TotalAmount"].Value);
            }

            lblRefundAmount.Text = total.ToString("N0");
        }
        private void DoesInvoiceNumberExist(object sender, EventArgs e)
        {
            _SaleInvoic = SalesInvoicesService.GetSalesInvoiceByInvoiceNumber(txtserch.Text.Trim());
            if(_SaleInvoic == null)
            {
                MessageBox.Show("لا توجد فاتورة بهذا الرقم، يرجى التأكد من صحة الإدخال");
                return;
            }
            var items = SalesReturnsService.GetInvoiceItemsForReturn(_SaleInvoic.SalesInvoiceID);
            if(items.Count() <=0)
            {
                MessageBox.Show("لا توجد عناصر في الفاتورة");
                return;
            }
            PanelMain.Visible = true;
            LoadGrid(items);
            CalculateTotalPrice();
        }


        private void LoadAdjustmentTypes()
        {
            var list = AdjustmentTypesService.GetAll();

            var col = (DataGridViewComboBoxColumn)dgvReturn.Columns["AdjustmentType"];

            // 🔥 تنظيف العمود (مهم جداً)
            col.DataSource = null;
            col.Items.Clear();

            // 🟢 ربط البيانات
            col.DataSource = list;
            col.DisplayMember = "TypeName";          // الاسم
            col.ValueMember = "AdjustmentTypeID";    // الايدي

            // 🔥 مهم جداً حتى يخزن int مو نص
            col.ValueType = typeof(int);

            // 🟡 حتى ما يطلع Error إذا القيمة null
            col.DefaultCellStyle.NullValue = null;

            // 🟣 (اختياري) يظهر فارغ بالبداية
            col.FlatStyle = FlatStyle.Flat;
        }

        private void LoadRefundCashBoxes()
        {
            cbRefundCashBox.DataSource =
                CashBoxesService
                .GetAllCashBoxes()
                .Where(c => c.CashBoxID != 0)
                .ToList();

            cbRefundCashBox.DisplayMember =
                "CashBoxName";

            cbRefundCashBox.ValueMember =
                "CashBoxID";
        }
        private void UCReturnSales_Load(object sender, EventArgs e)
        {
            HandlePicBox();
            LoadDataIncomboWarehouses();
            LoadAdjustmentTypes();
            LoadRefundCashBoxes();
        }
        private void Return_Click(object sender, EventArgs e)
        {
            USPOS uc = new USPOS(mainForm); // اسم اليوزر كنترول مالك

            uc.Dock = DockStyle.Fill; // ياخذ كل المساحة

            mainForm.MainPanel.Controls.Clear(); // تنظيف

            mainForm.MainPanel.Controls.Add(uc); // إضافة اليوزر كنترول
        }

        private void txtserch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                DoesInvoiceNumberExist(sender, e);

                e.SuppressKeyPress = true; // يمنع صوت ding 🔕
            }
        }

    

        private void ReturnQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;

            if (char.IsControl(e.KeyChar))
                return;

            if (char.IsDigit(e.KeyChar))
                return;

            if (e.KeyChar == '.' && !txt.Text.Contains("."))
                return;

            e.Handled = true;
        }
        private void dgvReturn_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var colName = dgvReturn.Columns[e.ColumnIndex].Name;

            if (colName != "SoldQuantity" &&
                colName != "ReturnedQuantity" &&
                colName != "RemainingQuantity" &&
                colName != "ReturnQuantity"&&
                 colName != "TotalAmount")
                return;

            var row = dgvReturn.Rows[e.RowIndex];

            if (row.Cells["UnitID"].Value == null || e.Value == null)
                return;

            int unitId = Convert.ToInt32(row.Cells["UnitID"].Value);

            decimal value;
            if (!decimal.TryParse(e.Value.ToString(), out value))
                return;

            // 🔴 قطعة أو كارتون
            if (unitId == 1 || unitId == 3)
            {
                e.Value = ((int)value).ToString(); // بدون كسور
            }
            else
            {
                // 🟢 كيلو أو متر
                e.Value = value.ToString("0.00");
            }

            e.FormattingApplied = true;
        }

        private void dgvReturn_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dgvReturn.CurrentCell.ColumnIndex == dgvReturn.Columns["ReturnQuantity"].Index)
            {
                TextBox txt = e.Control as TextBox;

                if (txt != null)
                {
                    txt.KeyPress -= ReturnQty_KeyPress;
                    txt.KeyPress += ReturnQty_KeyPress;
                }
            }
        }

        private void dgvReturn_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // نتحقق إذا التغيير صار بعمود الكمية
            if (dgvReturn.Columns[e.ColumnIndex].Name != "ReturnQuantity")
                return;

            var row = dgvReturn.Rows[e.RowIndex];

            decimal qty = 0;
            decimal price = 0;

            decimal.TryParse(row.Cells["ReturnQuantity"].Value?.ToString(), out qty);
            decimal.TryParse(row.Cells["UnitPrice"].Value?.ToString(), out price);

            // 🟢 نحسب المجموع
            row.Cells["TotalAmount"].Value = qty * price;
        }
        private void LoadDataIncomboWarehouses()
        {
            comboWarehouses.Items.Clear();
            foreach (var item in BranchWarehouseService.GetWarehousesByUserID(Session.CurrentUser.UserID))
            {
                comboWarehouses.Items.Add(item);
            }
            comboWarehouses.SelectedIndex = 0;
        }
        private void dgvReturn_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string colName = dgvReturn.Columns[e.ColumnIndex].Name;

            // 🟢 نخليها تشتغل بس لهذني الأعمدة
            if (colName == "ConditionStatus" || colName == "AdjustmentType")
            {
                dgvReturn.BeginEdit(true);

                ComboBox combo = dgvReturn.EditingControl as ComboBox;
                if (combo != null)
                {
                    combo.DroppedDown = true; // 🔥 يفتح مباشرة
                }
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (_SaleInvoic == null)
            {
                MessageBox.Show("لا توجد فاتورة محملة للإرجاع");
                return;
            }

            // 1️⃣ التأكد من اختيار الصندوق (بما إنه مرئي دائماً)
            if (cbRefundCashBox.SelectedValue == null)
            {
                MessageBox.Show("الرجاء اختيار الصندوق أولاً");
                return;
            }
            int selectedCashBoxId = Convert.ToInt32(cbRefundCashBox.SelectedValue);

            // مهم جداً: اعتماد أي تعديل معلق داخل الجريد (مثل اختيار الكومبو بوكس) قبل القراءة
            dgvReturn.EndEdit();

            List<SalesReturnItem> items = new List<SalesReturnItem>();
            decimal totalReturnAmount = 0;

            // 2️⃣ تجميع المواد المرتجعة وحساب مبالغها الصافية
            foreach (DataGridViewRow row in dgvReturn.Rows)
            {
                if (row.IsNewRow) continue;

                decimal qty = 0;
                decimal.TryParse(row.Cells["ReturnQuantity"].Value?.ToString(), out qty);

                if (qty <= 0) continue;

                // التحقق من الكمية المتبقية
                decimal remaining = Convert.ToDecimal(row.Cells["RemainingQuantity"].Value);
                if (qty > remaining)
                {
                    MessageBox.Show($"الكمية المرتجعة للمنتج ({row.Cells["ProductName"].Value}) أكبر من المتبقي!");
                    return;
                }

                decimal unitPriceNet = Convert.ToDecimal(row.Cells["UnitPrice"].Value);
                decimal totalPriceRow = qty * unitPriceNet;

                totalReturnAmount += totalPriceRow;

                // قراءة حالة المادة من النص الظاهر بالكومبو بوكس
                string conditionArabic = row.Cells["ConditionStatus"].FormattedValue?.ToString()?.Trim();
                bool isDamaged = (conditionArabic == "متضرر");
                string conditionEnglish = isDamaged ? "Damaged" : "Good";

                // تحديد نوع الضرر حسب الحالة
                int? adjustmentTypeId = null;

                if (isDamaged)
                {
                    object adjVal = row.Cells["AdjustmentType"].Value;

                    if (adjVal == null || adjVal == DBNull.Value || !int.TryParse(adjVal.ToString(), out int parsedAdjId) || parsedAdjId <= 0)
                    {
                        MessageBox.Show($"الرجاء اختيار نوع الضرر للمنتج ({row.Cells["ProductName"].Value})!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    adjustmentTypeId = parsedAdjId;
                }

                items.Add(new SalesReturnItem
                {
                    SalesInvoiceItemID = Convert.ToInt32(row.Cells["SalesInvoiceItemID"].Value),
                    VariantID = Convert.ToInt32(row.Cells["VariantID"].Value),
                    UnitID = Convert.ToInt32(row.Cells["UnitID"].Value),
                    Quantity = qty,
                    UnitPrice = unitPriceNet,
                    TotalPrice = totalPriceRow,
                    ConditionStatus = conditionEnglish,
                    AdjustmentTypeID = adjustmentTypeId
                });
            }

            if (items.Count == 0)
            {
                MessageBox.Show("لم يتم اختيار أي كمية إرجاع!");
                return;
            }

            // 3️⃣ تطبيق منطق الصندوق والديون ذكياً (حسب نوع دفع الفاتورة الأصلية)
            int finalCashBoxId = 0;

            if (_SaleInvoic.PaymentTypeID == 1 || _SaleInvoic.PaymentTypeID == 3) // 🟢 الفاتورة الأصلية كانت نقدي
            {
                finalCashBoxId = selectedCashBoxId;
            }
            else // 🟡 الفاتورة الأصلية كانت آجل (دين)
            {
                finalCashBoxId = 0;
            }

            if (MessageBox.Show("هل أنت متأكد من إتمام عملية المرتجع؟", "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            // 4️⃣ بناء كائن الهيدر وإرساله للسيرفيس
            SalesReturn returnObj = new SalesReturn
            {
                SalesInvoiceID = _SaleInvoic.SalesInvoiceID,
                ReturnDate = DateTime.Now,
                TotalReturnAmount = totalReturnAmount,
                Notes = txtNotes.Text,
                CreatedByUserID = Session.CurrentUser.UserID,
                CashBox = finalCashBoxId,
                Items = items
            };

            var result = SalesReturnsService.CreateSalesReturns(returnObj);

            if (result.Success)
            {
                MessageBox.Show("تم تسجيل عملية المرتجع بنجاح وتحديث الحسابات والمخازن! ✅", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dgvReturn.Rows.Clear();
                lblRefundAmount.Text = "0";
                txtNotes.Clear();
            }
            else
            {
                MessageBox.Show($"فشلت العملية: {result.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private void UpdateTotalRefundAmount()
        {
            decimal totalRefund = 0;

            foreach (DataGridViewRow row in dgvReturn.Rows)
            {
                if (row.IsNewRow) continue;

                decimal rowTotal = 0;
                decimal.TryParse(row.Cells["TotalAmount"].Value?.ToString(), out rowTotal);

                totalRefund += rowTotal;
            }

            // تحديث الليبل أسفل الشاشة (تأكد من اسم الليبل مال المبلغ المرجع عندك)
            // N0 تعني يطبع الرقم مع فواصل الآلاف وبدون كسور مزعجة (مثل 5,400)
            lblRefundAmount.Text = totalRefund.ToString("N0");
        }
        private void dgvReturn_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
    // التأكد إن التعديل صار داخل أسطر حقيقية مو بالرأس
            if (e.RowIndex < 0) return;

            // 1️⃣ الفحص: هل المستخدم جاي يعدل بعمود الكمية المرتجعة؟
            if (dgvReturn.Columns[e.ColumnIndex].Name == "ReturnQuantity")
            {
                var row = dgvReturn.Rows[e.RowIndex];

                decimal qty = 0;
                decimal unitPriceNet = 0;

                // قراءة الكمية اللي كتبها المستخدم هسة
                decimal.TryParse(row.Cells["ReturnQuantity"].Value?.ToString(), out qty);

                // قراءة السعر الصافي اللي جاي من البروسيجر (الـ 2700 أو 157.5)
                decimal.TryParse(row.Cells["UnitPrice"].Value?.ToString(), out unitPriceNet);

                // 2️⃣ حساب مجموع هذا السطر وتحديث خليه "المجموع"
                decimal rowTotal = qty * unitPriceNet;
                row.Cells["TotalAmount"].Value = rowTotal; // تأكد من اسم عمود المجموع عندك بالـ DGV

                // 3️⃣ استدعاء دالة تحديث الإجمالي الكلي أسفل الشاشة
                UpdateTotalRefundAmount();
            }
        }
    }
    
    
    
}
