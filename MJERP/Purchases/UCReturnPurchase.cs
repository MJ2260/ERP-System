using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Entities;
using MJERPBusinessLayer.Core;
using MJERPBusinessLayer.Purchase_Engine;
using MJERPBusinessLayer.Returns_Engins.PurchaseReturns_Engin;
using Shared.DTOs;
using static MJERPBusinessLayer.Security;

namespace MJERP.Purchases
{
    public partial class UCReturnPurchase : UserControl
    {

        private PurchaseInvoice _PurchaseInvoice;
        private List<PurchaseInvoice> _Items;
        private MainForm mainForm;


        public UCReturnPurchase(MainForm mainForm)
        {
            InitializeComponent();
            this.mainForm = mainForm;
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


        private void LoadGrid(List<PurchaseReturnItemDTO> items)
        {
            dgvReturn.Rows.Clear();

            foreach (var item in items)
            {
                int rowIndex = dgvReturn.Rows.Add();
                var row = dgvReturn.Rows[rowIndex];

                // 👀 ظاهر
                row.Cells["colProductName"].Value = item.ProductName;
                row.Cells["colPurchasedQty"].Value = item.PurchasedQuantity;
                row.Cells["colReturnedQty"].Value = item.ReturnedQuantity;
                row.Cells["colRemainingQty"].Value = item.RemainingQuantity;
                row.Cells["colStockQty"].Value = item.StockQuantity;

                row.Cells["colReturnQty"].Value = 0;

                row.Cells["colUnitPrice"].Value = item.UnitPrice;
                row.Cells["colTotal"].Value = 0;

                // 🔒 مخفي
                row.Cells["colPurchaseInvoiceItemID"].Value = item.PurchaseInvoiceItemID;
                row.Cells["colVariantID"].Value = item.VariantID;
                row.Cells["colUnitID"].Value = item.UnitID;
            }

            // 🎯 تنسيقات
            dgvReturn.Columns["colUnitPrice"].DefaultCellStyle.Format = "N2";
            dgvReturn.Columns["colPurchasedQty"].DefaultCellStyle.Format = "N2";
            dgvReturn.Columns["colReturnedQty"].DefaultCellStyle.Format = "N2";
            dgvReturn.Columns["colRemainingQty"].DefaultCellStyle.Format = "N2";
            dgvReturn.Columns["colStockQty"].DefaultCellStyle.Format = "N2";
            dgvReturn.Columns["colReturnQty"].DefaultCellStyle.Format = "N2";
            dgvReturn.Columns["colTotal"].DefaultCellStyle.Format = "N2";
        }


        private void CalculateTotalPrice()
        {
            if (_PurchaseInvoice == null)
                return;

            // 💰 إذا الفاتورة آجلة
            if (_PurchaseInvoice.PaymentTypeID == 2)
            {
                lbTotalPrice.Text = "سيتم خصم المبلغ من دين المورد";
                return;
            }

            decimal total = 0;

            foreach (DataGridViewRow row in dgvReturn.Rows)
            {
                if (row.Cells["colTotal"].Value != null)
                {
                    total += Convert.ToDecimal(row.Cells["colTotal"].Value);
                }
            }

            lbTotalPrice.Text = total.ToString("N0");
        }

        private void SetupGrid()
        {
            dgvReturn.Columns.Clear();
            dgvReturn.AutoGenerateColumns = false;

            // 👀 الظاهر
            dgvReturn.Columns.Add("colProductName", "المنتج");
            dgvReturn.Columns.Add("colPurchasedQty", "المشتراة");
            dgvReturn.Columns.Add("colReturnedQty", "المرتجع");
            dgvReturn.Columns.Add("colRemainingQty", "المتبقي");
            dgvReturn.Columns.Add("colStockQty", "المخزن");
            dgvReturn.Columns.Add("colReturnQty", "الإرجاع");
            dgvReturn.Columns.Add("colUnitPrice", "السعر");
            dgvReturn.Columns.Add("colTotal", "المجموع");

            // 🔒 مخفي
            dgvReturn.Columns.Add("colPurchaseInvoiceItemID", "");
            dgvReturn.Columns["colPurchaseInvoiceItemID"].Visible = false;

            dgvReturn.Columns.Add("colVariantID", "");
            dgvReturn.Columns["colVariantID"].Visible = false;

            dgvReturn.Columns.Add("colUnitID", "");
            dgvReturn.Columns["colUnitID"].Visible = false;

            // 🔓 خلي فقط هذا Editable
            foreach (DataGridViewColumn col in dgvReturn.Columns)
                col.ReadOnly = true;

            dgvReturn.Columns["colReturnQty"].ReadOnly = false;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtserch.Text))
            {
                MessageBox.Show("يرجى إدخال رقم فاتورة الشراء أولاً", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtserch.Focus();
                return;
            }

            if (comboWarehouses.SelectedItem == null)
            {
                MessageBox.Show("يرجى اختيار المخزن أولاً", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _PurchaseInvoice = PurchaseInvoicesService
                .GetPurchaseInvoiceByInvoiceNumber(txtserch.Text.Trim());

            if (_PurchaseInvoice == null)
            {
                MessageBox.Show("لا توجد فاتورة شراء بهذا الرقم", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // تحديد مخزن الفاتورة تلقائياً إن وجد ضمن مخازن المستخدم لضمان التطابق
            for (int i = 0; i < comboWarehouses.Items.Count; i++)
            {
                if (((WarehouseDTO)comboWarehouses.Items[i]).WarehouseID == _PurchaseInvoice.WarehouseID)
                {
                    comboWarehouses.SelectedIndex = i;
                    break;
                }
            }

            int selectedWarehouseID = ((WarehouseDTO)comboWarehouses.SelectedItem).WarehouseID;

            var items = PurchaseReturnsService
                .GetInvoiceItemsForReturn(_PurchaseInvoice.PurchaseInvoiceID, selectedWarehouseID);

            if (items == null || items.Count == 0)
            {
                MessageBox.Show("لا توجد عناصر متاحة للإرجاع في هذه الفاتورة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            LoadGrid(items);
            CalculateTotalPrice();
        }



        private void Return_Click(object sender, EventArgs e)
        {
            UCPurchaseDashBoard uc = new UCPurchaseDashBoard(mainForm); // اسم اليوزر كنترول مالك

            uc.Dock = DockStyle.Fill; // ياخذ كل المساحة

            mainForm.MainPanel.Controls.Clear(); // تنظيف

            mainForm.MainPanel.Controls.Add(uc); // إضافة اليوزر كنترول
        }

        private void UCReturnPurchase_Load(object sender, EventArgs e)
        {
            SetupGrid();
            LoadDataIncomboWarehouses();
        }
        private void OnlyNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) &&
                !char.IsDigit(e.KeyChar) &&
                e.KeyChar != '.')
            {
                e.Handled = true;
            }
        }
        private void dgvReturn_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dgvReturn.CurrentCell.ColumnIndex == dgvReturn.Columns["colReturnQty"].Index)
            {
                TextBox tb = e.Control as TextBox;
                if (tb != null)
                {
                    tb.KeyPress -= OnlyNumber_KeyPress;
                    tb.KeyPress += OnlyNumber_KeyPress;
                }
            }
        }

        private void dgvReturn_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvReturn.Columns[e.ColumnIndex].Name == "colReturnQty")
            {
                var row = dgvReturn.Rows[e.RowIndex];

                decimal qty = 0;
                decimal price = 0;

                decimal.TryParse(row.Cells["colReturnQty"].Value?.ToString(), out qty);
                decimal.TryParse(row.Cells["colUnitPrice"].Value?.ToString(), out price);

                row.Cells["colTotal"].Value = qty * price;

                CalculateTotalPrice();
            }
        }

        private void dgvReturn_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvReturn.Columns[e.ColumnIndex].Name == "colReturnQty")
            {
                var row = dgvReturn.Rows[e.RowIndex];

                decimal qty = 0;
                decimal price = 0;

                decimal.TryParse(row.Cells["colReturnQty"].Value?.ToString(), out qty);
                decimal.TryParse(row.Cells["colUnitPrice"].Value?.ToString(), out price);

                row.Cells["colTotal"].Value = qty * price;

                CalculateTotalPrice(); // 🔥 يحدث الإجمالي
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (_PurchaseInvoice == null)
            {
                MessageBox.Show("يرجى البحث عن فاتورة شراء أولاً", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<PurchaseReturnItem> items = new List<PurchaseReturnItem>();

            foreach (DataGridViewRow row in dgvReturn.Rows)
            {
                if (row.IsNewRow) continue;

                decimal qty = 0;
                decimal.TryParse(row.Cells["colReturnQty"].Value?.ToString(), out qty);

                if (qty <= 0)
                    continue;

                decimal remaining = Convert.ToDecimal(row.Cells["colRemainingQty"].Value);
                decimal stock = Convert.ToDecimal(row.Cells["colStockQty"].Value);

                if (qty > remaining)
                {
                    MessageBox.Show($"الكمية المرتجعة للصنف ({row.Cells["colProductName"].Value}) أكبر من المتبقي في الفاتورة!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (qty > stock)
                {
                    MessageBox.Show($"الكمية المرتجعة للصنف ({row.Cells["colProductName"].Value}) أكبر من المتوفر بالمخزن!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal unitPrice = Convert.ToDecimal(row.Cells["colUnitPrice"].Value);

                items.Add(new PurchaseReturnItem
                {
                    PurchaseInvoiceItemID = Convert.ToInt32(row.Cells["colPurchaseInvoiceItemID"].Value),
                    VariantID = Convert.ToInt32(row.Cells["colVariantID"].Value),
                    UnitID = Convert.ToInt32(row.Cells["colUnitID"].Value),
                    Quantity = qty,
                    UnitPrice = unitPrice,
                    TotalPrice = qty * unitPrice
                });
            }

            if (items.Count == 0)
            {
                MessageBox.Show("لم يتم إدخال أي كمية للإرجاع", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int cashBoxId = Session.CurrentUser.CashBoxID ?? 0;

            if (_PurchaseInvoice.PaymentTypeID == 1 && cashBoxId == 0)
            {
                MessageBox.Show("لا يوجد صندوق مرتبط بالمستخدم لاستلام مبلغ المرتجع النقدي", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("هل أنت متأكد من إتمام عملية إرجاع المشتريات؟", "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            PurchaseReturn returnObj = new PurchaseReturn
            {
                PurchaseInvoiceID = _PurchaseInvoice.PurchaseInvoiceID,
                CashBoxID = cashBoxId,
                Notes = "",
                CreatedByUserID = Session.CurrentUser.UserID,
                ReturnDate = DateTime.Now,
                Items = items
            };

            PurchaseReturnsService service = new PurchaseReturnsService();
            var result = service.CreatePurchaseReturn(returnObj);

            if (result.Success)
            {
                MessageBox.Show("تم إرجاع المشتريات بنجاح ✅", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                dgvReturn.Rows.Clear();
                lbTotalPrice.Text = "0";
                txtserch.Clear();
                _PurchaseInvoice = null;
            }
            else
            {
                MessageBox.Show(result.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
