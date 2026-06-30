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
using MJERPBusinessLayer.Expense_Engine;
using MJERPBusinessLayer.Financial_Engine;
using static MJERPBusinessLayer.Security;

namespace MJERP.Financial
{
    public partial class frmPaymentVoucher : Form
    {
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

                if (item.CashBoxName == "دين")
                    continue;

                comboCashBox.Items.Add(item);
            }

            if (comboCashBox.Items.Count > 0)
            {
                comboCashBox.SelectedIndex = 0;
            }
        }
        private void LoadDataInComboExpenseTypesBox()
        {
            comboExpenseTypesBox.Items.Clear ();
            foreach(var item in ExpenseTypesService.GetAllExpenseTypes())
                {
                comboExpenseTypesBox.Items.Add(item);
            }
            comboExpenseTypesBox.SelectedIndex = 0;
        }
        public frmPaymentVoucher()
        {
            InitializeComponent();
        }
        private void frmPaymentVoucher_Load(object sender, EventArgs e)
        {
            LoadDataInComboExpenseTypesBox();
            LoadDataIncomboCashBox();

        }
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // 🚫 Validation

                if (comboCashBox.SelectedItem == null)
                {
                    MessageBox.Show
                    (
                        "يرجى اختيار الصندوق"
                    );

                    return;
                }

                if (comboExpenseTypesBox.SelectedItem == null)
                {
                    MessageBox.Show
                    (
                        "يرجى اختيار نوع الصرف"
                    );

                    return;
                }

                if
                (
                    !decimal.TryParse
                    (
                        txtAmount.Text,
                        out decimal amount
                    )
                )
                {
                    MessageBox.Show
                    (
                        "المبلغ غير صالح"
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

                // 🔒 Selected Objects

                CashBox cashBox =
                    (CashBox)comboCashBox.SelectedItem;

                ExpenseType expenseType =
                    (ExpenseType)comboExpenseTypesBox.SelectedItem;

                // 🔥 Expense Object

                Expense expense =
                    new Expense
                    {
                        ExpenseTypeID =
                            expenseType.ExpenseTypeID,

                        Amount =
                            amount,

                        Notes =
                            txtNotes.Text,

                        CashBoxID =
                            cashBox.CashBoxID,

                        CreatedByUserID = Session.CurrentUser.UserID
                    };

                // 🚀 Service

                ExpensesService service =
                    new ExpensesService();

                OperationResult result =
                    service.CreateExpense(expense);

                // 👀 Result

                MessageBox.Show(result.Message);

                if (result.Success)
                {
                    // 🧹 Clear

                    txtAmount.Text = "0";

                    txtNotes.Clear();

                    comboExpenseTypesBox.SelectedIndex = 0;

                    txtAmount.Focus();

                    txtAmount.SelectAll();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
    
}
