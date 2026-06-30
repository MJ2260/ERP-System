using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MJERPBusinessLayer;
using MJERPBusinessLayer.Purchase_Engine;
using Shared.DTOs;

namespace MJERP.Suppliers
{
    public partial class UCSuppliers : UserControl
    {

        private void _Refresh()
        {
            lbTotalDebts.Text =
                PurchaseInvoicesService
                .GetTotalDebt()
                .ToString("N2");

            lbSuppliersCount.Text =
                SuppliersService
                .GetSuppliersCount()
                .ToString();

            var topSupplier =
                SuppliersService
                .GetTopSupplierDebt();

            if (topSupplier != null)
            {
                lbTopSupplier.Text =
                    topSupplier.SupplierName;

                lbTopSupplierDebt.Text =
                    topSupplier.TotalDebt
                    .ToString("N0");

                // 🔥 ألوان الدين

                lbTopSupplierDebt.BackColor =
                    Color.FromArgb(254, 226, 226);

                lbTopSupplierDebt.ForeColor =
                    Color.DarkRed;
            }
            else
            {
                lbTopSupplier.Text = "---";

                lbTopSupplierDebt.Text = "0";

                lbTopSupplierDebt.BackColor =
                    Color.FromArgb(243, 244, 246);

                lbTopSupplierDebt.ForeColor =
                    Color.DimGray;
            }

            // 🔥 لون إجمالي الديون

            decimal totalDebt =
                PurchaseInvoicesService
                .GetTotalDebt();

            if (totalDebt > 0)
            {
                lbTotalDebts.BackColor =
                    Color.FromArgb(254, 226, 226);

                lbTotalDebts.ForeColor =
                    Color.DarkRed;
            }
            else
            {
                lbTotalDebts.BackColor =
                    Color.FromArgb(220, 252, 231);

                lbTotalDebts.ForeColor =
                    Color.DarkGreen;
            }
        }
        private void LoadSuppliers()
        {
            try
            {
                dgvSuppliers.Rows.Clear();

                string search = null;

                if
                (
                    !string.IsNullOrWhiteSpace
                    (
                        txtSearch.Text
                    )
                )
                {
                    search =
                        txtSearch.Text.Trim();
                }

                List<SupplierDTO> list =

                    SuppliersService
                    .GetAllSuppliers(search);

                foreach (var item in list)
                {
                    int rowIndex =
                        dgvSuppliers.Rows.Add();

                    DataGridViewRow row =
                        dgvSuppliers.Rows[rowIndex];

                    // 👀 Visible

                    row.Cells["SupplierName"].Value =
                        item.SupplierName;

                    row.Cells["Phone"].Value =
                        item.Phone;

                    row.Cells["CurrentBalance"].Value =
                        item.CurrentBalance;

                    row.Cells["LastTransactionDate"].Value =
                        item.LastTransactionDate;

                    row.Cells["IsActiveText"].Value =
                        item.IsActiveText;

                    // 🔒 Hidden

                    row.Cells["SupplierID"].Value =
                        item.SupplierID;

                    row.Cells["Address"].Value =
                        item.Address;

                    row.Cells["Notes"].Value =
                        item.Notes;

                    row.Cells["IsActive"].Value =
                        item.IsActive;

                    row.Cells["CreatedDate"].Value =
                        item.CreatedDate;

                    row.Cells["CreatedByUserID"].Value =
                        item.CreatedByUserID;

                    // 🎨 Balance Colors

                    DataGridViewCell balanceCell =
                        row.Cells["CurrentBalance"];

                    if (item.CurrentBalance > 0)
                    {
                        // 🔴 دين علينا

                        balanceCell.Style.BackColor =
                            Color.FromArgb(254, 226, 226);

                        balanceCell.Style.ForeColor =
                            Color.DarkRed;
                    }
                    else if (item.CurrentBalance == 0)
                    {
                        // 🟢 صفر

                        balanceCell.Style.BackColor =
                            Color.FromArgb(220, 252, 231);

                        balanceCell.Style.ForeColor =
                            Color.DarkGreen;
                    }
                    else
                    {
                        // 🟡 المورد مطلوب إلنا

                        balanceCell.Style.BackColor =
                            Color.FromArgb(254, 249, 195);

                        balanceCell.Style.ForeColor =
                            Color.DarkGoldenrod;
                    }
                }

                // 🔥 Formatting

                dgvSuppliers
                    .Columns["CurrentBalance"]
                    .DefaultCellStyle.Format = "N0";

                dgvSuppliers
                    .Columns["LastTransactionDate"]
                    .DefaultCellStyle.Format =
                    "yyyy/MM/dd hh:mm tt";

                dgvSuppliers.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public UCSuppliers()
        {
            InitializeComponent();
        }

        private void UCSuppliers_Load(object sender, EventArgs e)
        {
            LoadSuppliers();

            _Refresh();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            LoadSuppliers();
            _Refresh();

        }

        private void Add(object sender, EventArgs e)
        {
            frmAddUpdateSupplier frmAddUpdateSupplier = new frmAddUpdateSupplier();
            frmAddUpdateSupplier.ShowDialog();
            _Refresh();
            LoadSuppliers();

        }

        private void Edit(object sender, EventArgs e)
        {
            frmAddUpdateSupplier frmAddUpdateSupplier = new frmAddUpdateSupplier((int)dgvSuppliers.CurrentRow.Cells[0].Value);
            frmAddUpdateSupplier.ShowDialog();
            _Refresh();
            LoadSuppliers();
        }
    }
}
