using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MJERPBusinessLayer.Core;
using MJERPBusinessLayer.Inventory_Engine;
using Shared.DTOs;
using static MJERPBusinessLayer.Security;

namespace MJERP.Warehouses
{
    public partial class UCStockMovment : UserControl
    {
        private void LoadDataIncomboWarehouses()
        {
            comboWarehouses.Items.Clear();
            foreach (var item in BranchWarehouseService.GetWarehousesByUserID(Session.CurrentUser.UserID))
            {
                comboWarehouses.Items.Add(item);
            }
            comboWarehouses.SelectedIndex = 0;
        }

        private MainForm mainForm;
        public UCStockMovment(MainForm mainForm)
        {
            InitializeComponent();
            this.mainForm = mainForm;
        }

        private string GetMovementTypeArabic(
    string type)
        {
            switch (type)
            {
                case "Purchase":
                    return "شراء";

                case "Sale":
                    return "بيع";

                case "TransferOut":
                    return "تحويل صادر";

                case "TransferIn":
                    return "تحويل وارد";

                case "ReturnFromCustomer":
                    return "مرتجع زبون";

                case "ReturnToSupplier":
                    return "مرتجع مورد";

                case "AdjustmentIncrease":
                    return "زيادة جرد";

                case "AdjustmentDecrease":
                    return "نقصان جرد";

                case "Damage":
                    return "تالف";

                case "CancelSale":
                    return "إلغاء بيع";

                case "ReturnDamaged":
                    return "إرجاع تالف";
                case "DisassemblyOut":
                    return "تفكيك صادر";

                case "DisassemblyIn":
                    return "تفكيك وارد";

                default:
                    return type;
            }
        }
        private string GetReferenceTypeArabic(
    string type)
        {
            switch (type)
            {
                case "SalesInvoice":
                    return "فاتورة بيع";

                case "PurchaseInvoice":
                    return "فاتورة شراء";

                case "StockTransfer":
                    return "تحويل مخزني";

                case "StockAdjustment":
                    return "تسوية مخزون";

                case "SalesReturn":
                    return "مرتجع بيع";

                case "PurchaseReturn":
                    return "مرتجع شراء";

                case "Expense":
                    return "مصروف";

                case "InstallmentPayment":
                    return "دفعة تقسيط";
           
                default:
                    return type;
            }
        }
        private void LoadMovements(int? warehouseId = null)
        {
            try
            {
                dgvMovements.Rows.Clear();

                if (warehouseId == null)
                {
                    warehouseId = ((WarehouseDTO)comboWarehouses.SelectedItem).WarehouseID;

                }

                var list =
                    StockMovementsService
                    .GetMovementsViewByWarehouse(
                        warehouseId.Value
                    );

                foreach (var item in list)
                {
                    int rowIndex =
                        dgvMovements.Rows.Add();

                    var row =
                        dgvMovements.Rows[rowIndex];

                    // 👀 البيانات

                    row.Cells["colMovementID"].Value =
                        item.ID;

                    row.Cells["colProduct"].Value =
                        item.Product;

                    row.Cells["colWarehouse"].Value =
                        item.Warehouse;

                    row.Cells["colMovementType"].Value =
                        GetMovementTypeArabic(
                            item.Type
                        );

                    row.Cells["colQuantity"].Value =
                        item.Quantity;

                    row.Cells["colReferenceType"].Value =
                        GetReferenceTypeArabic(
                            item.ReferenceType
                        );

                    row.Cells["colReferenceID"].Value =
                        item.ReferenceID;

                    row.Cells["colUser"].Value =
                        item.User;

                    row.Cells["colCreatedDate"].Value =
                        item.Date;

                    row.Cells["colNotes"].Value =
                        item.Notes;

                    // 🎨 تلوين نوع الحركة فقط

                    DataGridViewCell typeCell =
                        row.Cells["colMovementType"];

                    if (item.AffectDirection > 0)
                    {
                        typeCell.Style.BackColor =
                            Color.FromArgb(220, 252, 231);

                        typeCell.Style.ForeColor =
                            Color.DarkGreen;
                    }

                    else if (item.AffectDirection < 0)
                    {
                        typeCell.Style.BackColor =
                            Color.FromArgb(254, 226, 226);

                        typeCell.Style.ForeColor =
                            Color.DarkRed;
                    }

                    else
                    {
                        typeCell.Style.BackColor =
                            Color.FromArgb(254, 249, 195);

                        typeCell.Style.ForeColor =
                            Color.DarkGoldenrod;
                    }
                }

                // 🔥 تنسيق

                dgvMovements.Columns["colQuantity"]
                    .DefaultCellStyle.Format = "N2";

                dgvMovements.Columns["colCreatedDate"]
                    .DefaultCellStyle.Format =
                    "yyyy/MM/dd hh:mm tt";

                dgvMovements.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطأ في تحميل الحركات: "
                    + ex.Message
                );
            }
        }
        private void Back(object sender, EventArgs e)
        {
            UCWareHouse uc = new UCWareHouse(mainForm); // اسم اليوزر كنترول مالك

            uc.Dock = DockStyle.Fill; // ياخذ كل المساحة

            this.mainForm.MainPanel.Controls.Clear(); // تنظيف

            this.mainForm.MainPanel.Controls.Add(uc); // إضافة اليوزر كنترول
        }

        private void UCStockMovment_Load(object sender, EventArgs e)
        {
            LoadDataIncomboWarehouses();
            LoadMovements();
        }

        private void comboWarehouses_SelectionChangeCommitted(object sender, EventArgs e)
        {
            LoadMovements();

        }
    }
}
