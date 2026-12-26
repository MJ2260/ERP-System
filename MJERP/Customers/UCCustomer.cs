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
using Shared.DTOs;

namespace MJERP.Customers
{
    public partial class UCCustomer : UserControl
    {
        private void LoadCustomers()
        {
            try
            {
                dgvCustomers.Rows.Clear();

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

                List<CustomerDTO> list =

                    CustomerIService
                    .GetCustomers(search);

                foreach (var item in list)
                {
                    int rowIndex =
                        dgvCustomers.Rows.Add();

                    DataGridViewRow row =
                        dgvCustomers.Rows[rowIndex];

                    // 👀 Visible

                    row.Cells["FullName"].Value =
                        item.FullName;

                    row.Cells["Phone"].Value =
                        item.Phone;

                    row.Cells["Address"].Value =
                        item.Address;

                    row.Cells["CurrentDebt"].Value =
                        item.CurrentDebt;

                    row.Cells["LastTransactionDate"].Value =
                        item.LastTransactionDate;

                    // 🔒 Hidden

                    row.Cells["CustomerID"].Value =
                        item.CustomerID;

                    // 🎨 Debt Colors

                    DataGridViewCell debtCell =
                        row.Cells["CurrentDebt"];

                    if (item.CurrentDebt > 0)
                    {
                        debtCell.Style.BackColor =
                            Color.FromArgb(254, 226, 226);

                        debtCell.Style.ForeColor =
                            Color.DarkRed;
                    }
                    else if (item.CurrentDebt == 0)
                    {
                        debtCell.Style.BackColor =
                            Color.FromArgb(220, 252, 231);

                        debtCell.Style.ForeColor =
                            Color.DarkGreen;
                    }
                    else
                    {
                        debtCell.Style.BackColor =
                            Color.FromArgb(254, 249, 195);

                        debtCell.Style.ForeColor =
                            Color.DarkGoldenrod;
                    }
                }

                // 🔥 Formatting

                dgvCustomers
                    .Columns["CurrentDebt"]
                    .DefaultCellStyle.Format = "N0";

                dgvCustomers
                    .Columns["LastTransactionDate"]
                    .DefaultCellStyle.Format =
                    "yyyy/MM/dd hh:mm tt";

                dgvCustomers.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public UCCustomer()
        {
            InitializeComponent();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadCustomers();

        }

        private void UCCustomer_Load(object sender, EventArgs e)
        {
            LoadCustomers();
            RefreshCards();
        }

        private void Add(object sender, EventArgs e)
        {
            frmAddUpdateCustomer frmAddUpdateCustomer = new frmAddUpdateCustomer();
            frmAddUpdateCustomer.ShowDialog();
            LoadCustomers();
            RefreshCards();
        }
        private void RefreshCards()
        {
            // 👥 عدد العملاء

            lbCustomersCount.Text =

                CustomerIService
                .GetCustomersCount()
                .ToString();

            // 💰 إجمالي الديون

            lbTotalDebts.Text =

                CustomerIService
                .GetTotalCustomersDebts()
                .ToString("N2");

            // 👑 أعلى مديونية

            TopDebtCustomerDTO topCustomer =

                CustomerIService
                .GetTopDebtCustomer();

            if (topCustomer != null)
            {
                // 👤 اسم العميل

                lbTopDebtCustomer.Text =

                    topCustomer.FullName;

                // 💰 مبلغ الدين

                lbTopDebtAmount.Text =

                    topCustomer.CurrentDebt
                    .ToString("N2");
            }
            else
            {
                lbTopDebtCustomer.Text =
                    "-";

                lbTopDebtAmount.Text =
                    "0.00";
            }
        }
        private void Edit(object sender, EventArgs e)
        {
            if (dgvCustomers.CurrentRow == null)
            {
                MessageBox.Show("يرجى اختيار عميل من الجدول أولاً", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int customerID = Convert.ToInt32(dgvCustomers.CurrentRow.Cells["CustomerID"].Value);

            frmAddUpdateCustomer frmAddUpdateCustomer = new frmAddUpdateCustomer(customerID);
            frmAddUpdateCustomer.ShowDialog();
            LoadCustomers();
            RefreshCards();
        }
    }
}
