using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MJERP.Sales
{
    public partial class frmPayment : Form
    {
       private decimal _InvoiceAmount;
        public frmPayment(decimal invoiceAmount)
        {
            InitializeComponent();
            _InvoiceAmount = invoiceAmount;
        }

        private void panel25000_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            txtAmount.Clear();
        }


        private void HandelPrice(int price)
        {
            decimal totalprice = 0;
            if (!string.IsNullOrWhiteSpace(txtAmount.Text))
            {
                decimal textBoxAmount = Convert.ToDecimal(txtAmount.Text);
                totalprice = textBoxAmount+price;
            }else
            {
                totalprice=price;
            }

            txtAmount.Text = totalprice.ToString();
        }
        private void frmPayment_Load(object sender, EventArgs e)
        {
           lbInvoiceAmount.Text =_InvoiceAmount.ToString();
        }

     

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            HandelPrice(Convert.ToInt32(panel250.Tag));
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            HandelPrice(Convert.ToInt32(panel500.Tag));

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            HandelPrice(Convert.ToInt32(panel1000.Tag));
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            HandelPrice(Convert.ToInt32(panel5000.Tag));
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            HandelPrice(Convert.ToInt32(panel10000.Tag));
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            HandelPrice(Convert.ToInt32(panel25000.Tag));
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            HandelPrice(Convert.ToInt32(panel50000.Tag));
        }

        private void txtAmount_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace( txtAmount.Text))
            {
                lbMoney.Text = "0";
                return;
            }
            decimal txtamount = Convert.ToDecimal(txtAmount.Text);
            if (_InvoiceAmount > txtamount)
                return;
            
            lbMoney.Text = (txtamount - _InvoiceAmount).ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtAmount_Enter(object sender, EventArgs e)
        {
            HandelPrice(0);
        }
    }
}
