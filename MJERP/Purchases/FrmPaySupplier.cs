using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Entities;
using MJERPBusinessLayer.Financial_Engine;
using MJERPBusinessLayer.Purchase_Engine;

namespace MJERP.Purchases
{
    public partial class FrmPaySupplier : Form
    {
        private PurchaseInvoice _invoice;
        private string _supplier;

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
        public FrmPaySupplier(PurchaseInvoice invoice,string Supplier)
        {
            InitializeComponent();
            _invoice = invoice;
            _supplier = Supplier;
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            decimal amount;

            if (!decimal.TryParse(txtAmount.Text, out amount))
            {
                MessageBox.Show("أدخل مبلغ صحيح");
                return;
            }

            if (amount > _invoice.RemainingAmount)
            {
                MessageBox.Show("المبلغ أكبر من المتبقي");
                return;
            }

            _invoice.CashBoxID = ((CashBox)comboBox1.SelectedItem).CashBoxID;

            if (amount > CashBoxesService.GetCashBoxBalance(_invoice.CashBoxID).CurrentBalance)
            {
                MessageBox.Show("لا توجد سيولة كافيه في هذا الصندوق " + CashBoxesService.GetCashBoxBalance(_invoice.CashBoxID).CashBoxName);
                return;
            }




            PurchaseInvoicesService service = new PurchaseInvoicesService();
            var result = service.PaySupplier(_invoice, amount);

            if (result.Success)
            {
                MessageBox.Show("تم التسديد بنجاح");
                this.Close();
            }
            else
            {
                MessageBox.Show(result.Message);
            }
        }

        private void FrmPaySupplier_Load(object sender, EventArgs e)
        {
            lbMoney.Text = _invoice.RemainingAmount.ToString("N0");
            label2.Text = _invoice.PaidAmount.ToString("N0");
            lbTotal.Text = (_invoice.PaidAmount + _invoice.RemainingAmount).ToString("N0");
            textBox2.Text = _invoice.InvoiceNumber;
            textBox1.Text = _supplier;
            LoadCashBoxes();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtAmount.Text = _invoice.RemainingAmount.ToString();
        }
    }
}
