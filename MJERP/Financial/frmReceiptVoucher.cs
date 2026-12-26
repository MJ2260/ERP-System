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
using MJERPBusinessLayer;
using MJERPBusinessLayer.Core;
using MJERPBusinessLayer.Financial_Engine;
using Shared.DTOs;

namespace MJERP.Financial
{
    public partial class frmReceiptVoucher : Form
    {
        private void LoadCustomers(string search = null)
        {
            try
            {
                dgvCustomers.Rows.Clear();

                List<CustomerBalanceDTO> list =

                    CustomerIService
                    .GetCustomersWithBalance(search);

                foreach (var item in list)
                {
                    int rowIndex =
                        dgvCustomers.Rows.Add();

                    var row =
                        dgvCustomers.Rows[rowIndex];

                    // 👀 Visible

                    row.Cells["FullName"].Value =
                        item.FullName;

                    row.Cells["Phone"].Value =
                        item.Phone;

                    row.Cells["CurrentBalance"].Value =
                        item.CurrentBalance;

                    // 🔒 Hidden

                    row.Cells["CustomerID"].Value =
                        item.CustomerID;

                    row.Cells["Address"].Value =
                        item.Address;

                    // 🎨 Balance Colors

                    DataGridViewCell balanceCell =
                        row.Cells["CurrentBalance"];

                    if (item.CurrentBalance > 0)
                    {
                        balanceCell.Style.BackColor =
                            Color.FromArgb(254, 226, 226);

                        balanceCell.Style.ForeColor =
                            Color.DarkRed;
                    }
                    else if (item.CurrentBalance < 0)
                    {
                        balanceCell.Style.BackColor =
                            Color.FromArgb(220, 252, 231);

                        balanceCell.Style.ForeColor =
                            Color.DarkGreen;
                    }
                    else
                    {
                        balanceCell.Style.BackColor =
                            Color.FromArgb(254, 249, 195);

                        balanceCell.Style.ForeColor =
                            Color.DarkGoldenrod;
                    }
                }

                // 🔥 Formatting

                dgvCustomers
                    .Columns["CurrentBalance"]
                    .DefaultCellStyle.Format = "N0";

                dgvCustomers.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public frmReceiptVoucher()
        {
            InitializeComponent();
        }

        private void frmReceiptVoucher_Load(object sender, EventArgs e)
        {
            LoadDataIncomboCashBox();
            LoadCustomers();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            LoadCustomers(txtSearch.Text);
        }
        private int _SelectedCustomerID;
        private void dgvCustomers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // 🚫 Ignore Header

            if (e.RowIndex < 0)
                return;

            DataGridViewRow row =
                dgvCustomers.Rows[e.RowIndex];

            // 🔒 Customer ID

            _SelectedCustomerID =
                Convert.ToInt32
                (
                    row.Cells["CustomerID"].Value
                );

            // 👀 Customer Info

            txtCustomerName.Text =
                row.Cells["FullName"].Value.ToString();

            txtPhone.Text =
                row.Cells["Phone"].Value.ToString();

            decimal balance =
                Convert.ToDecimal
                (
                    row.Cells["CurrentBalance"].Value
                );

            txtCurrentBalance.Text =
                balance.ToString("N0");

            // 🎨 Balance Colors

            if (balance > 0)
            {
                txtCurrentBalance.BackColor =
                    Color.FromArgb(254, 226, 226);

                txtCurrentBalance.ForeColor =
                    Color.DarkRed;
            }
            else if (balance < 0)
            {
                txtCurrentBalance.BackColor =
                    Color.FromArgb(220, 252, 231);

                txtCurrentBalance.ForeColor =
                    Color.DarkGreen;
            }
            else
            {
                txtCurrentBalance.BackColor =
                    Color.FromArgb(254, 249, 195);

                txtCurrentBalance.ForeColor =
                    Color.DarkGoldenrod;
            }

            // 🔥 Focus Amount

            txtAmount.Focus();

            txtAmount.SelectAll();
        
    }
        private void LoadDataIncomboCashBox()
        {
            comboCashBox.Items.Clear();

            foreach
            (
                var item in
                CashBoxesService.GetAllCashBoxes()
            )
            {
                // 🚫 Ignore Debt CashBox

                if (item.CashBoxID == 0)
                    continue;

                comboCashBox.Items.Add(item);
            }

            if (comboCashBox.Items.Count > 0)
            {
                comboCashBox.SelectedIndex = 0;
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // 🚫 Validation

                if (_SelectedCustomerID <= 0)
                {
                    MessageBox.Show
                    (
                        "يرجى اختيار زبون"
                    );

                    return;
                }

                if (!decimal.TryParse
                (
                    txtAmount.Text,
                    out decimal amount
                ))
                {
                    MessageBox.Show
                    (
                        "مبلغ غير صالح"
                    );

                    return;
                }

                if (amount <= 0)
                {
                    MessageBox.Show
                    (
                        "يجب أن يكون المبلغ أكبر من صفر"
                    );

                    return;
                }

                if (comboCashBox.SelectedItem == null)
                {
                    MessageBox.Show
                    (
                        "يرجى اختيار الصندوق"
                    );

                    return;
                }

                // 🔒 Selected CashBox

                CashBox cashBox =
                    (CashBox)comboCashBox.SelectedItem;

                // 🔥 DTO

                CustomerPaymentDto dto =
                    new CustomerPaymentDto
                    {
                        CustomerID =
                            _SelectedCustomerID,

                        Amount =
                            amount,

                        CashBoxID =
                            cashBox.CashBoxID,


                        Notes =
                            txtNotes.Text,

                        AllowOverPayment =
                            false
                    };

                // 🚀 Service

                CustomersPaymentService service =
                    new CustomersPaymentService();

                OperationResult result =
                    service.CreateCustomerPayment(dto);

                // 👀 Result

                MessageBox.Show(result.Message);

                if (result.Success)
                {
                    // 🔄 Reload

                    LoadCustomers(txtSearch.Text);

                    // 🧹 Clear

                    txtCustomerName.Clear();

                    txtPhone.Clear();

                    txtCurrentBalance.Clear();

                    txtAmount.Text = "0";

                    txtNotes.Clear();

                    _SelectedCustomerID = 0;

                    txtSearch.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ارجاعمبلغللزبونToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.CurrentRow == null) return;

            decimal amount = Convert.ToDecimal(dgvCustomers.CurrentRow.Cells["CurrentBalance"].Value);
            int id = Convert.ToInt32(dgvCustomers.CurrentRow.Cells["CustomerID"].Value);
            string name = dgvCustomers.CurrentRow.Cells["FullName"].Value.ToString();

            if (amount >= 0)
            {
                MessageBox.Show("يجب ان يكون الدين الحالي اقل من 0");
                return;
            }

            frmReturnPaymentToCustomer frm = new frmReturnPaymentToCustomer(id, amount, name);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadCustomers(txtSearch.Text);
            }
        }
    }
}
