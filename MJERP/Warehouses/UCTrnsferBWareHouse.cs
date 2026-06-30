using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DocumentFormat.OpenXml.VariantTypes;
using Entities;
using MJERPBusinessLayer.Core;
using MJERPBusinessLayer.Inventory_Engine;
using MJERPBusinessLayer.Product_Engine;
using Shared.DTOs;
using static MJERPBusinessLayer.Security;

namespace MJERP.Warehouses
{
    public partial class UCTrnsferBWareHouse : UserControl
    {
        private MainForm mainForm;
        public UCTrnsferBWareHouse(MainForm mainForm)
        {
            InitializeComponent();
            this.mainForm = mainForm;
        }


        private void LoadDataIncomboWarehouses()
        {
            comboToWarehouses.Items.Clear();
            comboFromWarehouses.Items.Clear();

            foreach (var item in BranchWarehouseService.GetWarehousesByUserID(Session.CurrentUser.UserID))
            {
                comboFromWarehouses.Items.Add(item);
                comboToWarehouses.Items.Add(item);

            }
            comboToWarehouses.SelectedIndex = 0;
            comboFromWarehouses.SelectedIndex = 0;

        }

        private void Back(object sender, EventArgs e)
        {
            UCWareHouse uc = new UCWareHouse(mainForm); // اسم اليوزر كنترول مالك

            uc.Dock = DockStyle.Fill; // ياخذ كل المساحة

            mainForm.MainPanel.Controls.Clear(); // تنظيف

            mainForm.MainPanel.Controls.Add(uc); // إضافة اليوزر كنترول
        }

        private void UCTrnsferBWareHouse_Load(object sender, EventArgs e)
        {
            LoadDataIncomboWarehouses();
        }
        private void AddItem(string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode))
                return;

            var result =
                VariantBarcodesService
                .GetVariantByBarcode(
                    barcode
                );

            if (!result.Success)
            {
                MessageBox.Show(result.Message);
                return;
            }

            AddItemToGrid(result.Data);
        }

        private void AddItemToGrid(
      VariantGridDto item)
        {
            bool found = false;

            foreach (DataGridViewRow row
                     in dgv.Rows)
            {
                if (row.Cells["colBarcode"]
                    .Value?.ToString()
                    == item.Barcode)
                {
                    decimal qty =
                        Convert.ToDecimal(
                            row.Cells["colQuantity"]
                            .Value);

                    qty++;

                    row.Cells["colQuantity"]
                        .Value = qty;

                   

                    found = true;

                    break;
                }
            }

            if (!found)
            {
                int rowIndex =
                    dgv.Rows.Add(
                        item.VariantID,
                        item.Barcode,
                        item.ProductVName,
                        1
                    );

                var row =
                    dgv.Rows[rowIndex];

                // 🎨 تنسيق الكمية

                DataGridViewCell qtyCell =
                    row.Cells["colQuantity"];

                qtyCell.Style.BackColor =
                    Color.FromArgb(254, 249, 195);

                qtyCell.Style.ForeColor =
                    Color.DarkOrange;

                qtyCell.Style.Font =
                    new Font(
                        dgv.Font,
                        FontStyle.Bold
                    );
            }
        }


        private void btnSave_Click(
    object sender,
    EventArgs e)
        {
            try
            {
                // ✅ تحقق من المخازن

                if (comboFromWarehouses.SelectedItem == null)
                {
                    MessageBox.Show(
                        "اختر المخزن المصدر");
                    return;
                }

                if (comboToWarehouses.SelectedItem == null)
                {
                    MessageBox.Show(
                        "اختر المخزن الهدف");
                    return;
                }

                int fromWarehouseID =((WarehouseDTO)comboFromWarehouses.SelectedItem).WarehouseID;

                int toWarehouseID = ((WarehouseDTO)comboToWarehouses.SelectedItem).WarehouseID;

                if (fromWarehouseID ==
                    toWarehouseID)
                {
                    MessageBox.Show(
                        "لا يمكن التحويل لنفس المخزن");
                    return;
                }

                // ✅ تحقق من المنتجات

                if (dgv.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "لا توجد منتجات");
                    return;
                }

                // ✅ إنشاء التحويل

                StockTransfer transfer =
                    new StockTransfer();

                transfer.FromWarehouseID =
                    fromWarehouseID;

                transfer.ToWarehouseID =
                    toWarehouseID;

                transfer.TransferDate =
                    DateTime.Now;

                transfer.Notes =
                    textBox1.Text.Trim();

                transfer.CreatedByUserID =
                    Session.CurrentUser.UserID;

              

                transfer.Items =
                    new List<StockTransferItem>();

                // ✅ العناصر

                foreach (DataGridViewRow row
                         in dgv.Rows)
                {
                    if (row.IsNewRow)
                        continue;

                    decimal qty =
                        Convert.ToDecimal(
                            row.Cells["colQuantity"]
                            .Value);

                    if (qty <= 0)
                    {
                        MessageBox.Show(
                            "الكمية غير صحيحة");
                        return;
                    }

                    int VarId = Convert.ToInt32(
                                row.Cells["colVariantID"]
                                .Value);
                    int UNITID = ProductVariantsService.GetVariantByIDin(VarId).UnitID;
                    MessageBox.Show(UNITID.ToString());
                    transfer.Items.Add(
                        new StockTransferItem
                        {
                            VariantID =
                            Convert.ToInt32(
                                row.Cells["colVariantID"]
                                .Value),
                            UnitId = ProductVariantsService.GetVariantByIDin(VarId).UnitID,
                       

                            Quantity = qty
                        });
                }

                // ✅ الحفظ

                StockTransfersService service =
                    new StockTransfersService();

                var result =
                    service.CreateTransfer(
                        transfer);

                // ✅ النتيجة

                MessageBox.Show(result.Message);

                if (result.Success)
                {
                    dgv.Rows.Clear();

                    txtBarcode.Clear();

                    textBox1.Clear();

                    txtBarcode.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطأ: " + ex.Message);
            }
        }
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                AddItem(txtBarcode.Text);

                txtBarcode.Clear();

                txtBarcode.Focus();

                e.SuppressKeyPress = true;
            }
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
