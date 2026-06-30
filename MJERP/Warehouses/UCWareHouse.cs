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
using Shared.DTOs;
using static MJERPBusinessLayer.Security;

namespace MJERP.Warehouses
{
    public partial class UCWareHouse : UserControl
    {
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


        private void LoadInventory(int? warehouseId = null)
        {
            try
            {
                dgvInventory.Rows.Clear();

                var list = WarehousesService
                    .GetInventory(warehouseId);

                foreach (var item in list)
                {
                    int rowIndex = dgvInventory.Rows.Add();

                    var row = dgvInventory.Rows[rowIndex];

                    // 👀 ظاهر
                    row.Cells["WarehouseName"].Value =
                        item.WarehouseName;

                    row.Cells["ProductName"].Value =
                        item.ProductName;

                    row.Cells["VariantName"].Value =
                        item.VariantName;

                    row.Cells["Quantity"].Value =
                        item.Quantity;

                    row.Cells["SellPrice"].Value =
                        item.SalePrice;

                    row.Cells["CostPrice"].Value =
                        item.PurchasePrice;

                    row.Cells["CategoryName"].Value =
                        item.CategoryName;

                    row.Cells["UnitName"].Value =
                        item.UnitName;

                    // 🔒 مخفي
                    row.Cells["WarehouseID"].Value =
                        item.WarehouseID;

                    row.Cells["ProductID"].Value =
                        item.ProductID;

                    row.Cells["VariantID"].Value =
                        item.VariantID;

                    row.Cells["CategoryID"].Value =
                        item.CategoryID;

                    row.Cells["UnitID"].Value =
                        item.UnitID;

                    row.Cells["Barcode"].Value =
                        item.Barcode;

                    // 🎨 إذا الكمية صفر
                    if (item.Quantity == 0)
                    {
                        row.DefaultCellStyle.BackColor =
                            Color.LightPink;
                    }

                    // 🎨 غير فعال
                    if (!item.IsActive)
                    {
                        row.DefaultCellStyle.ForeColor =
                            Color.Gray;
                    }
                }

                // 🔥 تنسيق
                dgvInventory.Columns["Quantity"]
                    .DefaultCellStyle.Format = "N2";

                dgvInventory.Columns["SellPrice"]
                    .DefaultCellStyle.Format = "N0";

                dgvInventory.Columns["CostPrice"]
                    .DefaultCellStyle.Format = "N0";

                dgvInventory.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطأ في تحميل البيانات: " + ex.Message);
            }
        }

        private MainForm mainfrom;
        public UCWareHouse(MainForm mainfrom)
        {
            InitializeComponent();
            this.mainfrom = mainfrom;
        }

        private void _Refresh()
        {
            LoadDataIncomboWarehouses();
            LoadInventory(((WarehouseDTO)comboWarehouses.SelectedItem).WarehouseID);
        }

        private void UCWareHouse_Load(object sender, EventArgs e)
        {
            _Refresh();
        }

        private void comboWarehouses_SelectionChangeCommitted(object sender, EventArgs e)
        {
            LoadInventory(((WarehouseDTO)comboWarehouses.SelectedItem).WarehouseID);
        }

        private void cardpanel_Resize(object sender, EventArgs e)
        {
            int width = flowLayoutPanel1.Width;

            int cardWidth = 190; // 👈 الحجم الأساسي

            if (width > 1400)
                cardWidth = 220;


            foreach (Control ctrl in flowLayoutPanel1.Controls)
            {
                ctrl.Width = cardWidth;
            }
        }

        private void AddWareHouse(object sender, EventArgs e)
        {
            frmAddEditWareHouse frm = new frmAddEditWareHouse();
            frm.ShowDialog();
            _Refresh();

        }

        private void EditWareHouse(object sender, EventArgs e)
        {
            Warehouse ware = WarehousesService.GetWarehouseByID(((WarehouseDTO)comboWarehouses.SelectedItem).WarehouseID);
            if (ware != null)
            {
                frmAddEditWareHouse frm = new frmAddEditWareHouse(ware);
                frm.ShowDialog();
                _Refresh();
            }
            else
            {
                MessageBox.Show("لايوجد مخزن بهذا الرقم يرجى التحديد مرز اخرى");
            }

        }

        private void OpenStockMovment(object sender, EventArgs e)
        {
            UCStockMovment uc = new UCStockMovment(mainfrom); // اسم اليوزر كنترول مالك

            uc.Dock = DockStyle.Fill; // ياخذ كل المساحة

            mainfrom.MainPanel.Controls.Clear(); // تنظيف

            mainfrom.MainPanel.Controls.Add(uc); // إضافة اليوزر كنترول
        }

        private void OpenTranfer(object sender, EventArgs e)
        {
            UCTrnsferBWareHouse uc = new UCTrnsferBWareHouse(mainfrom); // اسم اليوزر كنترول مالك

            uc.Dock = DockStyle.Fill; // ياخذ كل المساحة

            mainfrom.MainPanel.Controls.Clear(); // تنظيف

            mainfrom.MainPanel.Controls.Add(uc); // إضافة اليوزر كنترول
        }

        private void OpenAdjesmnt(object sender, EventArgs e)
        {
            UCAdjesmnt uc = new UCAdjesmnt(mainfrom); // اسم اليوزر كنترول مالك

            uc.Dock = DockStyle.Fill; // ياخذ كل المساحة

            mainfrom.MainPanel.Controls.Clear(); // تنظيف

            mainfrom.MainPanel.Controls.Add(uc); // إضافة اليوزر كنترول
        }

        private void label2_Click(object sender, EventArgs e)
        {
            frmDisassembly frm = new frmDisassembly();
            frm.ShowDialog();
            _Refresh();

        }
    }
    
}
