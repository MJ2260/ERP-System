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
using System.Windows.Forms.DataVisualization.Charting;

namespace MJERP.Financial
{
    public partial class frmAddEditCashBox : Form
    {
        private int _CashBoxID = -1;

        public frmAddEditCashBox()
        {
            InitializeComponent();
        }

        // 🔥 Update Mode

        public frmAddEditCashBox(int cashBoxID)
        {
            InitializeComponent();

            _CashBoxID = cashBoxID;
        }

        private void frmAddEditCashBox_Load
        (
            object sender,
            EventArgs e
        )
        {
            // ✅ Add Mode

            if (_CashBoxID == -1)
            {
                lbTitle.Text =
                    "إضافة صندوق";
                this.Text =
                    "إضافة صندوق";

                txtCashBoxName.Clear();

                return;
            }

            // ✅ Update Mode

            lbTitle.Text =
                "تعديل صندوق";
            this.Text =
             "تعديل صندوق";


            CashBox cashBox =
                CashBoxesService
                .GetCashBoxByID(_CashBoxID);

            if (cashBox != null)
            {
                txtCashBoxName.Text =
                    cashBox.CashBoxName;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CashBoxesService service =
                new CashBoxesService();

            // ✅ Add Mode

            if (_CashBoxID == -1)
            {
                CashBox cashBox =
                    new CashBox();

                cashBox.CashBoxName =
                    txtCashBoxName.Text.Trim();

                var result =
                    service.CreateCashBox(cashBox);

                MessageBox.Show(result.Message);

                if (result.Success)
                {
                    this.Close();
                }

                return;
            }

            // ✅ Update Mode

            CashBox updatedCashBox =
                new CashBox();

            updatedCashBox.CashBoxID =
                _CashBoxID;

            updatedCashBox.CashBoxName =
                txtCashBoxName.Text.Trim();

            var updateResult =
                service.UpdateCashBox
                (
                    updatedCashBox
                );

            MessageBox.Show(updateResult.Message);

            if (updateResult.Success)
            {
                this.Close();
            }
        
    }
    }
}
