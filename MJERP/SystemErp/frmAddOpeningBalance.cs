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

namespace MJERP.SystemErp
{
    public partial class frmAddOpeningBalance : Form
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
        public frmAddOpeningBalance()
        {
            InitializeComponent();
        }

        private void frmAddOpeningBalance_Load(object sender, EventArgs e)
        {
            LoadDataIncomboCashBox();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FinancialTransaction transaction = new FinancialTransaction();
            
            if(Convert.ToDecimal(txtAmount.Text) <=0)
            {
                MessageBox.Show("يجب وضع مبلغ اكبر من صفر");
                return;
            }
            transaction.Amount = Convert.ToDecimal(txtAmount.Text);
            transaction.CashBoxID = ((CashBox)comboCashBox.SelectedItem).CashBoxID;
            transaction.CreatedByUserID = Session.CurrentUser.UserID;
            transaction.FinancialTransactionTypeID = 6;

            var result = FinancialTransactionsService.CreateOpeningBalance(transaction);
            if(!result.Success)
            {
                MessageBox.Show("حدث خطأ في حفظ الرصيد الافتتاحي");
                return;
            }
            MessageBox.Show("تمت العميلة بنجاح");


        }
    }
}
