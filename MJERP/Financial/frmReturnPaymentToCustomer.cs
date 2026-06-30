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
using MJERPBusinessLayer.Financial_Engine;
using static MJERPBusinessLayer.Security;

namespace MJERP.Financial
{
    public partial class frmReturnPaymentToCustomer : Form
    {
        private int _CustomerID;
        private decimal _Amount;
        private string _CustomerName;
        public frmReturnPaymentToCustomer(int customerID, decimal amount, string customerName)
        {
            InitializeComponent();
            _CustomerID = customerID;
            _Amount = amount;
            _CustomerName = customerName;
        }
        private void LoadCashBoxes()
        {
            

            List<CashBox> list =
                CashBoxesService
                .GetAllCashBoxes();

            // 🔥 حذف صندوق الدين

            list = list
                .Where(x => x.CashBoxName != "دين")
                .ToList();

            comboBox1.DataSource =
                list;

            comboBox1.DisplayMember =
                "CashBoxName";

            comboBox1.ValueMember =
                "CashBoxID";
        }
        private void LoadData()

        {
            LoadCashBoxes();
            txtCurrentBalance.Text = _Amount.ToString("N2");
            txtName.Text = _CustomerName;

            if (_Amount > 0)
            {
                txtCurrentBalance.BackColor =
                    Color.FromArgb(254, 226, 226);

                txtCurrentBalance.ForeColor =
                    Color.DarkRed;
            }
            else if (_Amount < 0)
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
        }

        private void frmReturnPaymentToCustomer_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox1.SelectedItem == null)
                {
                    MessageBox.Show("يجب تحديد الصندوق");
                    return;
                }

                decimal amount = 0;

                if
                (
                    !decimal.TryParse
                    (
                        txtAmount.Text,
                        out amount
                    )
                )
                {
                    MessageBox.Show("المبلغ غير صالح");
                    return;
                }

                if (amount <= 0)
                {
                    MessageBox.Show("يجب إدخال مبلغ أكبر من صفر");
                    return;
                }


                if(amount > _Amount)
                {

                    MessageBox.Show("لا يمكن دفع مبلغ اكبر من الدين");
                    return;

                }

                var CashBox = (CashBox)comboBox1.SelectedItem;
                if (CashBox.CashBoxID != 0)
                {
                    if (amount > CashBoxesService.GetCashBoxBalance(CashBox.CashBoxID).CurrentBalance)
                    {
                        MessageBox.Show("لا توجد سيولة كافيه في هذا الصندوق " + CashBoxesService.GetCashBoxBalance(CashBox.CashBoxID).CashBoxName);
                        return;
                    }
                }

                FinancialTransaction transaction =
                    new FinancialTransaction();

                transaction.CustomerID =
                    _CustomerID;

                transaction.CashBoxID =
                    Convert.ToInt32
                    (
                        comboBox1.SelectedValue
                    );

                transaction.Amount =
                    amount;

                transaction.TransactionDate =
                    DateTime.Now;

                // 🔥 Refund To Customer

                transaction.FinancialTransactionTypeID = 11;

                transaction.ReferenceID = null;

                transaction.ReferenceTypeID = null;

                transaction.CreatedByUserID =
                    Session.CurrentUser.UserID;

                transaction.Notes =
                    txtNotes.Text.Trim();

                FinancialTransactionsService service =
                    new FinancialTransactionsService();

                var result =
                    service
                    .CreateReturnPaymentToCustomer
                    (
                        transaction
                    );

                if (result.Success)
                {
                    MessageBox.Show(result.Message);

                    this.DialogResult =
                        DialogResult.OK;

                    this.Close();
                }
                else
                {
                    MessageBox.Show(result.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
