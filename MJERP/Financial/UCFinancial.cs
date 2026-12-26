using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Entities;
using MJERP.Financial;
using MJERP.Warehouses;
using MJERPBusinessLayer.Financial_Engine;
using Shared.DTOs;

namespace MJERP.Fininacial
{
    public partial class UCFinancial : UserControl
    {
       
            private void LoadFinancialTransactions()
            {
                try
                {
                    dgvFinancialTransactions.Rows.Clear();

                    int? transactionTypeID = null;
                    int? cashBoxID = null;

                    // 🔥 Transaction Type

                    if
                    (
                        comboTransactionType.SelectedItem
                        is FinancialTransactionType type
                    )
                    {
                        if (type.FinancialTransactionTypeID != 0)
                        {
                            transactionTypeID =
                                type.FinancialTransactionTypeID;
                        }
                    }

                    // 🔥 Cash Box

                    if
                    (
                        comboCashBox.SelectedItem
                        is CashBox cashBox
                    )
                    {
                        if (cashBox.CashBoxID != 0)
                        {
                            cashBoxID =
                                cashBox.CashBoxID;
                        }
                    }

                    List<FinancialTransactionDTO> list =

                        FinancialTransactionsService
                        .GetFinancialTransactions
                        (
                            transactionTypeID,
                            cashBoxID
                        );

                foreach (var item in list)
                {
                    int rowIndex =
                        dgvFinancialTransactions.Rows.Add();

                    var row =
                        dgvFinancialTransactions.Rows[rowIndex];

                    // 👀 Visible

                    row.Cells["TypeName"].Value =
                        item.TypeName;

                    row.Cells["Amount"].Value =
                        item.Amount;

                    row.Cells["CashBoxName"].Value =
                        item.CashBoxName;

                    row.Cells["Username"].Value =
                        item.Username;

                    row.Cells["TransactionDate"].Value =
                        item.TransactionDate;

                    row.Cells["Notes"].Value =
                        item.Notes;

                    // 🔒 Hidden

                    row.Cells["FinancialTransactionID"].Value =
                        item.FinancialTransactionID;

                    row.Cells["FinancialTransactionTypeID"].Value =
                        item.FinancialTransactionTypeID;

                    row.Cells["CashBoxID"].Value =
                        item.CashBoxID;

                    row.Cells["UserID"].Value =
                        item.UserID;

                    row.Cells["ReferenceID"].Value =
                        item.ReferenceID;

                    row.Cells["CustomerID"].Value =
                        item.CustomerID;


                    DataGridViewCell typeCell =
                        row.Cells["TypeName"];

                    switch (item.TypeName)
                    {
                        // 🟢 Incoming

                        case "بيع":

                        case "بيع آجل":

                        case "قبض زبون":

                        case "مرتجع شراء":

                        case "رصيد افتتاحي":

                        case "تسديد قسط":
                        case "تحويل وارد إلى صندوق":

                            typeCell.Style.BackColor =
                                Color.FromArgb(220, 252, 231);

                            typeCell.Style.ForeColor =
                                Color.DarkGreen;

                            break;

                        // 🔴 Outgoing

                        case "شراء":

                        case "صرف":

                        case "دفع مورد":

                        case "مرتجع بيع":
                        case "مسحوبات شخصية / تصفير صندوق":
                        case "تحويل صادر من صندوق":

                            typeCell.Style.BackColor =
                                Color.FromArgb(254, 226, 226);

                            typeCell.Style.ForeColor =
                                Color.DarkRed;

                            break;

                        // 🟡 Neutral

                        default:

                            typeCell.Style.BackColor =
                                Color.FromArgb(254, 249, 195);

                            typeCell.Style.ForeColor =
                                Color.DarkGoldenrod;

                            break;
                    }
                }
                    // 🔥 Formatting

                    dgvFinancialTransactions
                        .Columns["Amount"]
                        .DefaultCellStyle.Format = "N0";

                    dgvFinancialTransactions
                        .Columns["TransactionDate"]
                        .DefaultCellStyle.Format =
                        "yyyy/MM/dd hh:mm tt";

                    dgvFinancialTransactions.ClearSelection();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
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
                    comboCashBox.Items.Add(item);
                }

                comboCashBox.SelectedIndex = 0;
            }

        
            private void LoadDataIncomboTransactionType()
            {
                comboTransactionType.Items.Clear();

                // 🔥 ALL

                comboTransactionType.Items.Add
                (
                    new FinancialTransactionType
                    {
                        FinancialTransactionTypeID = 0,
                        TypeName = "الكل"
                    }
                );

                // 🔥 DATA

                foreach
                (
                    var item in
                    FinancialTransactionTypesService
                    .GetAllFinancialTransactionTypes()
                )
                {
                    comboTransactionType.Items.Add(item);
                }

                comboTransactionType.SelectedIndex = 0;
            }

        private MainForm mainForm;
            public UCFinancial(MainForm m)
            {
                InitializeComponent();
            mainForm = m;
            }

            private void UCFinancial_Load
            (
                object sender,
                EventArgs e
            )
            {
                LoadDataIncomboCashBox();

                LoadDataIncomboTransactionType();

                LoadFinancialTransactions();
            }

            private void comboTransactionType_SelectionChangeCommitted
            (
                object sender,
                EventArgs e
            )
            {
                LoadFinancialTransactions();
            }

            private void comboCashBox_SelectionChangeCommitted
            (
                object sender,
                EventArgs e
            )
            {
                LoadFinancialTransactions();
            }

        private void flowLayoutPanel1_Resize(object sender, EventArgs e)
        {
            int width = flowLayoutPanel1.Width;

            int cardWidth = 400; // 👈 الحجم الأساسي

            if (width > 1400)
                cardWidth = 465;


            foreach (Control ctrl in flowLayoutPanel1.Controls)
            {
                ctrl.Width = cardWidth;
            }
        }

        private void OpenReceiptVoucher(object sender, EventArgs e)
        {
            frmReceiptVoucher frm = new frmReceiptVoucher();
            frm.ShowDialog();
            LoadFinancialTransactions();

        }

        private void OpenPaymentVoucher(object sender, EventArgs e)
        {
            frmPaymentVoucher frm = new frmPaymentVoucher();
            frm.ShowDialog();
            LoadFinancialTransactions();
        }

        private void OpenCashBoxes(object sender, EventArgs e)
        {
            UCCashBoxes uc = new UCCashBoxes(mainForm); // اسم اليوزر كنترول مالك

            uc.Dock = DockStyle.Fill; // ياخذ كل المساحة

            mainForm.MainPanel.Controls.Clear(); // تنظيف

            mainForm.MainPanel.Controls.Add(uc); // إضافة اليوزر كنترول
        }
    }
    }


