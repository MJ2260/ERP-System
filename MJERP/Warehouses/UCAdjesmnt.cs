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
using Shared.DTOs;
using static MJERPBusinessLayer.Security;

namespace MJERP.Warehouses
{
    public partial class UCAdjesmnt : UserControl
    {
        private MainForm mainForm;
        private void LoadDataIncomboWarehouses()
        {
            comboWarehouses.Items.Clear();

            foreach (var item in BranchWarehouseService.GetWarehousesByUserID(Session.CurrentUser.UserID))
            {
                comboWarehouses.Items.Add(item);

            }
            comboWarehouses.SelectedIndex = 0;

        }


        private void LoadDataIncomboDmageType()
        {
            comboDamageType.Items.Clear();

            foreach (var item in AdjustmentTypesService.GetAll())
            {
                comboDamageType.Items.Add(item);

            }
            comboDamageType.SelectedIndex = 0;

        }
        public UCAdjesmnt(MainForm mainForm)
        {
            InitializeComponent();
            this.mainForm = mainForm;
        }

        private void UCAdjesmnt_Load(object sender, EventArgs e)
        {
            LoadDataIncomboDmageType();
            LoadDataIncomboWarehouses();
        }

        private void txtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;

            AddItem();

            txtBarcode.Clear();

            txtBarcode.Focus();
        }


        private void btnSave_Click(
    object sender,
    EventArgs e)
        {
            if (dgv.Rows.Count == 0)
            {
                MessageBox.Show(
                    "لا توجد عناصر");

                return;
            }

            StockAdjustment adjustment =
                new StockAdjustment();

            adjustment.WarehouseID =
                ((WarehouseDTO)
                comboWarehouses.SelectedItem)
                .WarehouseID;

            adjustment.CreatedByUserID =
                Session.CurrentUser.UserID;

            adjustment.AdjustmentTypeID =
                ((AdjustmentType)
                comboDamageType.SelectedItem)
                .AdjustmentTypeID;

            adjustment.AffectStock = true;
            adjustment.MovementTypeID = 7;

            foreach (DataGridViewRow row
                     in dgv.Rows)
            {
                if (row.IsNewRow)
                    continue;

                decimal currentQty =
                    Convert.ToDecimal(
                        row.Cells[
                            "CurrentStock"
                        ].Value);

                decimal actualQty =
                    Convert.ToDecimal(
                        row.Cells[
                            "QuantityDifference"
                        ].Value);

                // الفرق الحقيقي
                decimal difference =
                    actualQty - currentQty;

                // إذا ماكو فرق لا تحفظ
                if (difference == 0)
                    continue;

                adjustment.Items.Add(
                    new StockAdjustmentItem
                    {
                        VariantID =
                            Convert.ToInt32(
                                row.Cells[
                                    "VariantID"
                                ].Value),

                        UnitID =
                            Convert.ToInt32(
                                row.Cells[
                                    "UnitID"
                                ].Value),

                        QuantityDifference =
                            difference
                    });
            }

            if (adjustment.Items.Count == 0)
            {
                MessageBox.Show(
                    "لا يوجد فرق بالمخزون");

                return;
            }

            StockAdjustmentsService service =
                new StockAdjustmentsService();

            var result =
                service.CreateAdjustment(
                    adjustment);

            MessageBox.Show(
                result.Message);

            if (result.Success)
            {
                dgv.Rows.Clear();

                txtBarcode.Clear();

                txtBarcode.Focus();
            }
        }
        private void AddItem()
        {
            if (string.IsNullOrWhiteSpace(
                txtBarcode.Text))
            {
                return;
            }

            var item =
                StockAdjustmentsService
                .GetAdjustmentItemByBarcode(
                    txtBarcode.Text,((WarehouseDTO)comboWarehouses.SelectedItem).WarehouseID
                   );

            if (item == null)
            {
                MessageBox.Show(
                    "المنتج غير موجود");

                return;
            }

            // 🔥 إذا موجود مسبقاً زيد الكمية

            foreach (DataGridViewRow row
                     in dgv.Rows)
            {
                if (
    Convert.ToInt32(
        row.Cells["VariantID"]
        .Value)
    == item.VariantID

    &&

    Convert.ToInt32(
        row.Cells["UnitID"]
        .Value)
    == item.UnitID
)
                {
                    int qty =
                        Convert.ToInt32(
                            row.Cells[
                                "QuantityDifference"
                            ].Value);

                    qty++;

                    row.Cells[
                        "QuantityDifference"
                    ].Value = qty;

                    return;
                }
            }

            // 🔥 إضافة صف جديد

            dgv.Rows.Add(
      item.VariantID,

      item.UnitID,

      item.Barcode,

      item.ProductName
      + " - " +
      item.VariantName,

      item.UnitName,

      item.CurrentStock,

item.CurrentStock,
      "X"
  );
            
        }

        private void Back(object sender, EventArgs e)
        {
            UCTrnsferBWareHouse uc = new UCTrnsferBWareHouse(mainForm); // اسم اليوزر كنترول مالك

            uc.Dock = DockStyle.Fill; // ياخذ كل المساحة

            mainForm.MainPanel.Controls.Clear(); // تنظيف

            mainForm.MainPanel.Controls.Add(uc); // إضافة اليوزر كنترول
        }
    }
}
