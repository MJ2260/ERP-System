using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Entities;
using Button = System.Windows.Forms.Button;
using MJERPBusinessLayer.Financial_Engine;
using static MJERPBusinessLayer.Security;

namespace MJERP.Financial
{
    public class frmTransferCashBox : Form
    {
        private ComboBox comboFromCashBox;
        private ComboBox comboToCashBox;
        private Label lblSourceBalance;
        private TextBox txtAmount;
        private TextBox txtNotes;
        private Button btnAllBalance;
        private Button btnTransfer;
        private Button btnCancel;

        private int? _initialFromCashBoxID;

        public frmTransferCashBox(int? initialFromCashBoxID = null)
        {
            _initialFromCashBoxID = initialFromCashBoxID;
            BuildUI();
            LoadCashBoxes();
        }

        private void BuildUI()
        {
            // إعدادات النافذة الأساسية (Dark Blue Theme + Cairo Font)
            this.Text = "تحويل رصيد بين الصناديق";
            this.ClientSize = new Size(520, 490);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.BackColor = Color.FromArgb(15, 23, 42); // Slate 900
            this.ForeColor = Color.White;
            this.Font = new Font("Cairo", 10.5f, FontStyle.Regular);

            Font labelFont = new Font("Cairo", 10f, FontStyle.Bold);
            Color inputBg = Color.FromArgb(30, 41, 59); // Slate 800

            int marginX = 30;
            int fullWidth = 460;

            // العنوان
            Label lblTitle = new Label
            {
                Text = "تحويل نقدي بين الصناديق",
                Font = new Font("Cairo", 14f, FontStyle.Bold),
                ForeColor = Color.FromArgb(56, 189, 248),
                AutoSize = false,
                Size = new Size(fullWidth, 42),
                Location = new Point(marginX, 15),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // من صندوق
            Label lblFrom = new Label
            {
                Text = "من صندوق (المصدر):",
                Font = labelFont,
                Location = new Point(marginX, 70),
                AutoSize = true
            };

            comboFromCashBox = new ComboBox
            {
                Location = new Point(marginX, 100),
                Size = new Size(fullWidth, 38),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = inputBg,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            comboFromCashBox.SelectedIndexChanged += (s, e) => UpdateSourceBalance();

            // عرض الرصيد المتوفر في المصدر
            lblSourceBalance = new Label
            {
                Text = "الرصيد المتوفر: 0",
                Font = new Font("Cairo", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(74, 222, 128),
                Location = new Point(marginX, 144),
                AutoSize = true
            };

            // إلى صندوق
            Label lblTo = new Label
            {
                Text = "إلى صندوق (الوجهة):",
                Font = labelFont,
                Location = new Point(marginX, 182),
                AutoSize = true
            };

            comboToCashBox = new ComboBox
            {
                Location = new Point(marginX, 212),
                Size = new Size(fullWidth, 38),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = inputBg,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            // المبلغ + زر كل الرصيد
            Label lblAmount = new Label
            {
                Text = "المبلغ المراد تحويله:",
                Font = labelFont,
                Location = new Point(marginX, 264),
                AutoSize = true
            };

            txtAmount = new TextBox
            {
                Location = new Point(155, 294),
                Size = new Size(335, 38),
                BackColor = inputBg,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = HorizontalAlignment.Center
            };

            btnAllBalance = new Button
            {
                Text = "كل الرصيد",
                Location = new Point(marginX, 293),
                Size = new Size(115, 38),
                BackColor = Color.FromArgb(51, 65, 85),
                ForeColor = Color.FromArgb(250, 204, 21),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Cairo", 9.5f, FontStyle.Bold)
            };
            btnAllBalance.FlatAppearance.BorderSize = 0;
            btnAllBalance.Click += BtnAllBalance_Click;

            // ملاحظات
            Label lblNotes = new Label
            {
                Text = "ملاحظات (اختياري):",
                Font = labelFont,
                Location = new Point(marginX, 344),
                AutoSize = true
            };

            txtNotes = new TextBox
            {
                Location = new Point(marginX, 374),
                Size = new Size(fullWidth, 38),
                BackColor = inputBg,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // أزرار التنفيذ والإلغاء
            btnTransfer = new Button
            {
                Text = "تنفيذ التحويل",
                Location = new Point(265, 430),
                Size = new Size(225, 44),
                BackColor = Color.FromArgb(14, 165, 233),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = labelFont
            };
            btnTransfer.FlatAppearance.BorderSize = 0;
            btnTransfer.Click += BtnTransfer_Click;

            btnCancel = new Button
            {
                Text = "إلغاء",
                Location = new Point(marginX, 430),
                Size = new Size(220, 44),
                BackColor = Color.FromArgb(51, 65, 85),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = labelFont
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[]
            {
        lblTitle, lblFrom, comboFromCashBox, lblSourceBalance,
        lblTo, comboToCashBox, lblAmount, txtAmount, btnAllBalance,
        lblNotes, txtNotes, btnTransfer, btnCancel
            });
        }

        private void LoadCashBoxes()
        {
            var boxes = CashBoxesService.GetAllCashBoxes()
                .Where(c => c.CashBoxID != 0 && c.IsActive)
                .ToList();

            comboFromCashBox.Items.Clear();
            comboToCashBox.Items.Clear();

            foreach (var box in boxes)
            {
                comboFromCashBox.Items.Add(box);
                comboToCashBox.Items.Add(box);
            }

            if (comboFromCashBox.Items.Count > 0)
            {
                if (_initialFromCashBoxID.HasValue)
                {
                    var selected = boxes.FirstOrDefault(b => b.CashBoxID == _initialFromCashBoxID.Value);
                    comboFromCashBox.SelectedItem = selected ?? comboFromCashBox.Items[0];
                }
                else
                {
                    comboFromCashBox.SelectedIndex = 0;
                }
            }

            if (comboToCashBox.Items.Count > 1)
                comboToCashBox.SelectedIndex = 1;
            else if (comboToCashBox.Items.Count > 0)
                comboToCashBox.SelectedIndex = 0;

            UpdateSourceBalance();
        }

        private void UpdateSourceBalance()
        {
            if (comboFromCashBox.SelectedItem is CashBox fromBox)
            {
                decimal bal = FinancialTransactionsService.GetCashBoxBalance(fromBox.CashBoxID);
                lblSourceBalance.Text = $"الرصيد المتوفر: {bal:N0}";
                lblSourceBalance.ForeColor = bal > 0
                    ? Color.FromArgb(74, 222, 128)
                    : Color.FromArgb(248, 113, 113);
            }
        }

        private void BtnAllBalance_Click(object sender, EventArgs e)
        {
            if (comboFromCashBox.SelectedItem is CashBox fromBox)
            {
                decimal bal = FinancialTransactionsService.GetCashBoxBalance(fromBox.CashBoxID);
                txtAmount.Text = bal > 0 ? bal.ToString("0.##") : "0";
            }
        }

        private void BtnTransfer_Click(object sender, EventArgs e)
        {
            if (!(comboFromCashBox.SelectedItem is CashBox fromBox) ||
                !(comboToCashBox.SelectedItem is CashBox toBox))
            {
                MessageBox.Show("يرجى اختيار الصناديق بشكل صحيح", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("يرجى إدخال مبلغ صحيح أكبر من صفر", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAmount.Focus();
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"هل تريد تحويل مبلغ {amount:N0} من ({fromBox.CashBoxName}) إلى ({toBox.CashBoxName})؟",
                "تأكيد التحويل",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            var result = FinancialTransactionsService.TransferBetweenCashBoxes(
                fromBox.CashBoxID,
                toBox.CashBoxID,
                amount,
                Session.CurrentUser.UserID,
                txtNotes.Text.Trim()
            );

            MessageBox.Show(result.Message, result.Success ? "تم" : "خطأ", MessageBoxButtons.OK,
                result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Error);

            if (result.Success)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}