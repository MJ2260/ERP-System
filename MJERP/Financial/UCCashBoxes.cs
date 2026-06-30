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
using MJERP.Fininacial;
using MJERPBusinessLayer.Core;
using MJERPBusinessLayer.Financial_Engine;
using Shared.DTOs;

namespace MJERP.Financial
{
    public partial class UCCashBoxes : UserControl
    {
        private MainForm mainForm;
        public UCCashBoxes(MainForm mainForm)
        {
            InitializeComponent();
            this.mainForm = mainForm;
        }

        private void _Refresh()
        {
            lbRMoney.Text =

                 CustomerIService
                 .GetTotalCustomersDebts()
                 .ToString("N2");
            lbTotalExpenses.Text =
    FinancialTransactionsService
    .GetTotalExpenses()
    .ToString("N2");
            lbTotalLiquidity.Text =
    FinancialTransactionsService
    .GetTotalLiquidity()
    .ToString("N2");

            LoadCashBoxesCombo();

            LoadCashBoxesOrStatement();
        }
        private void LoadCashBoxesCombo()
        {
            comboCashBoxes.Items.Clear();

            // 🔥 All Option

            comboCashBoxes.Items.Add
            (
                new CashBox
                {
                    CashBoxID = 0,
                    CashBoxName = "كل الصناديق"
                }
            );

            // 🔥 Real Cash Boxes

            foreach
            (
                var item in
                CashBoxesService.GetAllCashBoxes()
            )
            {
                comboCashBoxes.Items.Add(item);
            }

            comboCashBoxes.SelectedIndex = 0;
        }
        private void LoadCashBoxesOrStatement()
        {
            try
            {
                dgvCashBoxes.Rows.Clear();

                int? cashBoxID = null;

                // 🎯 إذا المستخدم مختار صندوق

                if
                (
                    comboCashBoxes.SelectedItem
                    is CashBox selectedCashBox
                )
                {
                    // 🚫 إذا مو "الكل"

                    if (selectedCashBox.CashBoxID != 0)
                    {
                        cashBoxID =
                            selectedCashBox.CashBoxID;
                    }
                }

                // 🔥 Load Data

                List<CashBoxTransactionDTO> list =

                    CashBoxesService
                    .GetCashInventoryOrStatement
                    (
                        cashBoxID
                    );

                foreach (var item in list)
                {
                    int rowIndex =
                        dgvCashBoxes.Rows.Add();

                    DataGridViewRow row =
                        dgvCashBoxes.Rows[rowIndex];

                    // 👀 Visible

                    row.Cells["CashBoxName"].Value =
                        item.CashBoxName;

                    row.Cells["TransactionType"].Value =
                        item.TransactionType;

                    row.Cells["Amount"].Value =
                        item.Amount;

                    row.Cells["TransactionDate"].Value =
                        item.TransactionDate;

                    row.Cells["UserName"].Value =
                        item.UserName;

                    row.Cells["Notes"].Value =
                        item.Notes;

                    // 🔒 Hidden

                    row.Cells["CashBoxID"].Value =
                        item.CashBoxID;

                    row.Cells["FinancialTransactionID"].Value =
                        item.FinancialTransactionID;

                    row.Cells["ReferenceID"].Value =
                        item.ReferenceID;

                    row.Cells["IsActive"].Value =
                        item.IsActive;

                    // 🎨 Amount Colors

                    DataGridViewCell amountCell =
                        row.Cells["Amount"];

                    switch (item.TransactionType)
                    {
                        // 🟢 Incoming Cash

                        case "بيع":

                        case "قبض زبون":

                        case "تسديد قسط":

                        case "رصيد افتتاحي":

                        case "مرتجع شراء":

                            amountCell.Style.BackColor =
                                Color.FromArgb(220, 252, 231);

                            amountCell.Style.ForeColor =
                                Color.DarkGreen;

                            break;

                        // 🔴 Outgoing Cash

                        case "شراء":

                        case "صرف":

                        case "مرتجع بيع":

                        case "دفع مورد":

                            amountCell.Style.BackColor =
                                Color.FromArgb(254, 226, 226);

                            amountCell.Style.ForeColor =
                                Color.DarkRed;

                            break;

                        // ⚪ Neutral

                        default:

                            amountCell.Style.BackColor =
                                Color.FromArgb(254, 249, 195);

                            amountCell.Style.ForeColor =
                                Color.DarkGoldenrod;

                            break;
                    }
                }

                // 🔥 Formatting

                dgvCashBoxes
                    .Columns["Amount"]
                    .DefaultCellStyle.Format = "N0";

                dgvCashBoxes
                    .Columns["TransactionDate"]
                    .DefaultCellStyle.Format =
                    "yyyy/MM/dd hh:mm tt";

                dgvCashBoxes.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void Back(object sender, EventArgs e)
        {
            UCFinancial uc = new UCFinancial(mainForm); // اسم اليوزر كنترول مالك

            uc.Dock = DockStyle.Fill; // ياخذ كل المساحة

            mainForm.MainPanel.Controls.Clear(); // تنظيف

            mainForm.MainPanel.Controls.Add(uc); // إضافة اليوزر كنترول
        }

        private void dgvCashBoxes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void UCCashBoxes_Load(object sender, EventArgs e)
        {
            
            _Refresh();

        }

        private void comboCashBoxes_SelectionChangeCommitted(object sender, EventArgs e)
        {
            LoadCashBoxesOrStatement();
        }

        private void Add(object sender, EventArgs e)
        {
            frmAddEditCashBox frmAddEditCashBox = new frmAddEditCashBox();
            frmAddEditCashBox.ShowDialog();
            _Refresh();
         

        }

        private void Edit(object sender, EventArgs e)
        {
            // ✅ تأكد مختار صندوق

            CashBox selectedCashBox =
         comboCashBoxes.SelectedItem
         as CashBox;
            if (selectedCashBox == null)
            {
                MessageBox.Show
                (
                    "اختر صندوق أولاً"
                );

                return;
            }

            // 🚫 منع "كل الصناديق"

            if (selectedCashBox.CashBoxID == 0)
            {
                MessageBox.Show
                (
                    "لا يمكن تعديل كل الصناديق"
                );

                return;
            }

            // 🔥 Open Update Form

            frmAddEditCashBox frm =
                new frmAddEditCashBox
                (
                    selectedCashBox.CashBoxID
                );

            frm.ShowDialog();

            // 🔄 Refresh

            _Refresh();
        }
        
    }
}
