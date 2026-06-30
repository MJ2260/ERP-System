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

namespace MJERP.Customers
{
    public partial class frmSearchCustomer : Form
    {
        public event Action<int> OnCustomerSelected;

        public frmSearchCustomer()
        {
            InitializeComponent();
        }

        private void frmSearchCustomer_Load(object sender, EventArgs e)
        {
            _ReFreshData();
        }

        private void _ReFreshData()
        {
            var list = CustomerIService.GetAllCustomers();

            dataGridView1.Columns.Clear();
            dataGridView1.Rows.Clear();

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.Columns.Add("ID", "رقم الزبون");
            dataGridView1.Columns.Add("FullName", "الأسم الكامل");

            // تحكم بالحجم
            dataGridView1.Columns["ID"].FillWeight = 30;
            dataGridView1.Columns["FullName"].FillWeight = 70;

            foreach (var item in list)
            {
                dataGridView1.Rows.Add(
                    item.CustomerID,
                    item.FullName
                );
            }

        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            _ReFreshData();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            OnCustomerSelected?.Invoke((int)dataGridView1.CurrentRow.Cells[0].Value);
            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            frmAddUpdateCustomer frm = new frmAddUpdateCustomer();
            frm.OnCustomerSaved += Frm_OnCustomerSaved;
            frm.ShowDialog();
        }

        private void Frm_OnCustomerSaved(int obj)
        {
            OnCustomerSelected?.Invoke(obj);
            this.Close();
        }
    }
}
