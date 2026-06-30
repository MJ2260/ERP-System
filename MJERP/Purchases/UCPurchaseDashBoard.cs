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
using MJERP.Sales;
using MJERPBusinessLayer.Purchase_Engine;
using static MJERPBusinessLayer.Security;

namespace MJERP.Purchases
{
    public partial class UCPurchaseDashBoard : UserControl
    {
        private MainForm frm;
        public UCPurchaseDashBoard(MainForm frm)
        {
            InitializeComponent();
            this.frm = frm;
        }
        private void cardpanel_Resize(object sender, EventArgs e)
        {
            int width = flowLayoutPanel1.Width;

            int cardWidth = 240; // 👈 الحجم الأساسي

            if (width > 1400)
                cardWidth = 270;


            foreach (Control ctrl in flowLayoutPanel1.Controls)
            {
                ctrl.Width = cardWidth;
            }
        }
        void LoadData()
        {
            dataGridView1.Rows.Clear();

            var list = PurchaseInvoicesService.GetAllPurchaseInvoices();

            foreach (var item in list)
            {
                dataGridView1.Rows.Add(
                    item.InvoiceNumber,
                     item.PurchaseInvoiceID,
                    item.SupplierInfo.SupplierName, // 🔥 الاسم بدل ID
                    item.InvoiceDate.ToShortDateString(),
                    item.TotalAmount,
                    item.PaidAmount,
                    item.RemainingAmount,
                    GetStatus(item)
                );
            }

            dataGridView1.Columns["TotalAmount"].DefaultCellStyle.Format = "N2";
            dataGridView1.Columns["PaidAmount"].DefaultCellStyle.Format = "N2";
            dataGridView1.Columns["RemainingAmount"].DefaultCellStyle.Format = "N2";
        }
        string GetStatus(PurchaseInvoice item)
        {
            if (item.RemainingAmount == 0)
                return "مسدد";

            else if (item.PaidAmount == 0)
                return "غير مسدد";

            else
                return "جزئي";
        }


        private void btnPay_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("اختر فاتورة");
                return;
            }

            var row = dataGridView1.CurrentRow;

            PurchaseInvoice invoice = new PurchaseInvoice
            {
                PurchaseInvoiceID = Convert.ToInt32(row.Cells["colPurchaseInvoiceID"].Value),
                PaidAmount = Convert.ToDecimal(row.Cells["PaidAmount"].Value),
                RemainingAmount = Convert.ToDecimal(row.Cells["RemainingAmount"].Value),
                InvoiceNumber = row.Cells["InvoiceNumber"].Value.ToString(),

                CashBoxID = Session.CurrentUser.CashBoxID ?? 0,
                CreatedByUserID = Session.CurrentUser.UserID
            };

            FrmPaySupplier frm = new FrmPaySupplier(invoice, dataGridView1.CurrentRow.Cells[2].Value.ToString());
            frm.ShowDialog();

            LoadData(); // تحديث بعد التسديد
            LoadDept();
        }
        void FillGrid(List<PurchaseInvoice> list)
        {
            dataGridView1.Rows.Clear();

            foreach (var item in list)
            {
                dataGridView1.Rows.Add(
                    item.InvoiceNumber,
                    item.PurchaseInvoiceID,
                    item.SupplierInfo.SupplierName,
                    item.InvoiceDate.ToShortDateString(),
                    item.TotalAmount,
                    item.PaidAmount,
                    item.RemainingAmount,
                    GetStatus(item)
                );
            }
        }
        void Search()
        {
            var list = PurchaseInvoicesService.GetAllPurchaseInvoices();

            string value = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(value))
            {
                LoadData();
                return;
            }

            if (comboBox1.Text == "رقم الفاتورة")
            {
                list = list.Where(x => x.InvoiceNumber.Contains(value)).ToList();
            }
            else if (comboBox1.Text == "اسم المورد")
            {
                list = list.Where(x => x.SupplierInfo.SupplierName.Contains(value)).ToList();
            }

            FillGrid(list);
            labelInvoice.Text = "بحث";

        }
        private void LoadDept()
        {
            lbMoney.Text = Convert.ToString(PurchaseInvoicesService.GetTotalDebt());
        }
        private void UCPurchaseDashBoard_Load(object sender, EventArgs e)
        {
            LoadData();
            LoadDept();
        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            Search();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            var list = PurchaseInvoicesService.GetAllPurchaseInvoices();
            labelInvoice.Text ="بحث";
            string selected = comboBox1.SelectedItem.ToString();

            if (selected == "مسدد")
               { list = list.Where(x => x.RemainingAmount == 0).ToList(); labelInvoice.Text = "المسددة"; }

            else if (selected == "غير مسدد")
               { list = list.Where(x => x.PaidAmount == 0).ToList(); labelInvoice.Text = "غير المسددة"; }

            else if (selected == "جزئي")
                { list = list.Where(x => x.PaidAmount > 0 && x.RemainingAmount > 0).ToList(); labelInvoice.Text = "الجزئية"; }

            FillGrid(list);
        }

        private void PurchaseClick(object sender, EventArgs e)
        {
            UCPurchaseInvoice uc = new UCPurchaseInvoice(frm); // اسم اليوزر كنترول مالك

            uc.Dock = DockStyle.Fill; // ياخذ كل المساحة

            frm.MainPanel.Controls.Clear(); // تنظيف

            frm.MainPanel.Controls.Add(uc); // إضافة اليوزر كنترول
            LoadData();
            LoadDept();
        }

        private void PurchaseReturnClick(object sender, EventArgs e)
        {
            UCReturnPurchase uc = new UCReturnPurchase(frm); // اسم اليوزر كنترول مالك

            uc.Dock = DockStyle.Fill; // ياخذ كل المساحة

            frm.MainPanel.Controls.Clear(); // تنظيف

            frm.MainPanel.Controls.Add(uc); // إضافة اليوزر كنترول
            LoadData();
            LoadDept();
        }
    }
}
