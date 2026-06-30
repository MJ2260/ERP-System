namespace MJERP.Fininacial
{
    partial class UCFinancial
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.Invoicecard = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.label7 = new System.Windows.Forms.Label();
            this.Purchescard = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.lbtitle = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.panel8 = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.comboCashBox = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.comboTransactionType = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dgvFinancialTransactions = new System.Windows.Forms.DataGridView();
            this.TypeName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CashBoxName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Username = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TransactionDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Notes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FinancialTransactionID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FinancialTransactionTypeID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CashBoxID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.UserID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ReferenceID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CustomerID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.flowLayoutPanel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            this.Invoicecard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.Purchescard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panel8.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFinancialTransactions)).BeginInit();
            this.SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.panel2);
            this.flowLayoutPanel1.Controls.Add(this.Invoicecard);
            this.flowLayoutPanel1.Controls.Add(this.Purchescard);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Padding = new System.Windows.Forms.Padding(10);
            this.flowLayoutPanel1.Size = new System.Drawing.Size(1310, 134);
            this.flowLayoutPanel1.TabIndex = 5;
            this.flowLayoutPanel1.Resize += new System.EventHandler(this.flowLayoutPanel1_Resize);
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.pictureBox5);
            this.panel2.Controls.Add(this.panel4);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.panel2.Location = new System.Drawing.Point(21, 21);
            this.panel2.Margin = new System.Windows.Forms.Padding(11);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(400, 100);
            this.panel2.TabIndex = 6;
            this.panel2.Click += new System.EventHandler(this.OpenPaymentVoucher);
            // 
            // pictureBox5
            // 
            this.pictureBox5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox5.Image = global::MJERP.Properties.Resources.usd_circle;
            this.pictureBox5.Location = new System.Drawing.Point(333, 25);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(47, 47);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox5.TabIndex = 2;
            this.pictureBox5.TabStop = false;
            this.pictureBox5.Click += new System.EventHandler(this.OpenPaymentVoucher);
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(70)))), ((int)(((byte)(80)))));
            this.panel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel4.Location = new System.Drawing.Point(0, 0);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(398, 4);
            this.panel4.TabIndex = 0;
            this.panel4.Click += new System.EventHandler(this.OpenPaymentVoucher);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Cairo", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(3, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(145, 56);
            this.label1.TabIndex = 5;
            this.label1.Text = "سند صرف";
            this.label1.Click += new System.EventHandler(this.OpenPaymentVoucher);
            // 
            // Invoicecard
            // 
            this.Invoicecard.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Invoicecard.BackColor = System.Drawing.Color.White;
            this.Invoicecard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Invoicecard.Controls.Add(this.panel3);
            this.Invoicecard.Controls.Add(this.pictureBox3);
            this.Invoicecard.Controls.Add(this.label7);
            this.Invoicecard.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.Invoicecard.Location = new System.Drawing.Point(443, 21);
            this.Invoicecard.Margin = new System.Windows.Forms.Padding(11);
            this.Invoicecard.Name = "Invoicecard";
            this.Invoicecard.Size = new System.Drawing.Size(400, 100);
            this.Invoicecard.TabIndex = 1;
            this.Invoicecard.Click += new System.EventHandler(this.OpenCashBoxes);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(175)))), ((int)(((byte)(55)))));
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(398, 4);
            this.panel3.TabIndex = 15;
            this.panel3.Click += new System.EventHandler(this.OpenCashBoxes);
            // 
            // pictureBox3
            // 
            this.pictureBox3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox3.Image = global::MJERP.Properties.Resources.government;
            this.pictureBox3.Location = new System.Drawing.Point(333, 25);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(47, 47);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 10;
            this.pictureBox3.TabStop = false;
            this.pictureBox3.Click += new System.EventHandler(this.OpenCashBoxes);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Cairo", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(3, 20);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(219, 56);
            this.label7.TabIndex = 9;
            this.label7.Text = "الصناديق المالية";
            this.label7.Click += new System.EventHandler(this.OpenCashBoxes);
            // 
            // Purchescard
            // 
            this.Purchescard.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Purchescard.BackColor = System.Drawing.Color.White;
            this.Purchescard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Purchescard.Controls.Add(this.pictureBox2);
            this.Purchescard.Controls.Add(this.lbtitle);
            this.Purchescard.Controls.Add(this.panel5);
            this.Purchescard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Purchescard.Location = new System.Drawing.Point(865, 21);
            this.Purchescard.Margin = new System.Windows.Forms.Padding(11);
            this.Purchescard.Name = "Purchescard";
            this.Purchescard.Size = new System.Drawing.Size(400, 100);
            this.Purchescard.TabIndex = 2;
            this.Purchescard.Click += new System.EventHandler(this.OpenReceiptVoucher);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox2.Image = global::MJERP.Properties.Resources.plus__3_;
            this.pictureBox2.Location = new System.Drawing.Point(333, 25);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(47, 47);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 6;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new System.EventHandler(this.OpenReceiptVoucher);
            // 
            // lbtitle
            // 
            this.lbtitle.AutoSize = true;
            this.lbtitle.Font = new System.Drawing.Font("Cairo", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbtitle.Location = new System.Drawing.Point(16, 16);
            this.lbtitle.Name = "lbtitle";
            this.lbtitle.Size = new System.Drawing.Size(145, 56);
            this.lbtitle.TabIndex = 1;
            this.lbtitle.Text = "سند قبض";
            this.lbtitle.Click += new System.EventHandler(this.OpenReceiptVoucher);
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.panel5.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel5.Location = new System.Drawing.Point(0, 0);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(398, 4);
            this.panel5.TabIndex = 0;
            this.panel5.Click += new System.EventHandler(this.OpenReceiptVoucher);
            // 
            // panel8
            // 
            this.panel8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.panel8.Controls.Add(this.label6);
            this.panel8.Controls.Add(this.comboCashBox);
            this.panel8.Controls.Add(this.label2);
            this.panel8.Controls.Add(this.comboTransactionType);
            this.panel8.Controls.Add(this.label3);
            this.panel8.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel8.Location = new System.Drawing.Point(0, 134);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(1310, 81);
            this.panel8.TabIndex = 8;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(118, -3);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(90, 37);
            this.label6.TabIndex = 4;
            this.label6.Text = "الصندوق";
            // 
            // comboCashBox
            // 
            this.comboCashBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboCashBox.FormattingEnabled = true;
            this.comboCashBox.Location = new System.Drawing.Point(20, 33);
            this.comboCashBox.Name = "comboCashBox";
            this.comboCashBox.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.comboCashBox.Size = new System.Drawing.Size(276, 45);
            this.comboCashBox.TabIndex = 3;
            this.comboCashBox.SelectionChangeCommitted += new System.EventHandler(this.comboCashBox_SelectionChangeCommitted);
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(1098, -3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(103, 37);
            this.label2.TabIndex = 2;
            this.label2.Text = "نوع الحركة";
            // 
            // comboTransactionType
            // 
            this.comboTransactionType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.comboTransactionType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboTransactionType.FormattingEnabled = true;
            this.comboTransactionType.Location = new System.Drawing.Point(1000, 33);
            this.comboTransactionType.Name = "comboTransactionType";
            this.comboTransactionType.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.comboTransactionType.Size = new System.Drawing.Size(276, 45);
            this.comboTransactionType.TabIndex = 1;
            this.comboTransactionType.SelectionChangeCommitted += new System.EventHandler(this.comboTransactionType_SelectionChangeCommitted);
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Cairo", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(644, 12);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(82, 53);
            this.label3.TabIndex = 0;
            this.label3.Text = "فلترة";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dgvFinancialTransactions);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 215);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1310, 527);
            this.panel1.TabIndex = 9;
            // 
            // dgvFinancialTransactions
            // 
            this.dgvFinancialTransactions.AllowUserToAddRows = false;
            this.dgvFinancialTransactions.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.dgvFinancialTransactions.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvFinancialTransactions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFinancialTransactions.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Cairo", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvFinancialTransactions.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvFinancialTransactions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFinancialTransactions.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.TypeName,
            this.Amount,
            this.CashBoxName,
            this.Username,
            this.TransactionDate,
            this.Notes,
            this.FinancialTransactionID,
            this.FinancialTransactionTypeID,
            this.CashBoxID,
            this.UserID,
            this.ReferenceID,
            this.CustomerID});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Cairo", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvFinancialTransactions.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvFinancialTransactions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvFinancialTransactions.EnableHeadersVisualStyles = false;
            this.dgvFinancialTransactions.Location = new System.Drawing.Point(0, 0);
            this.dgvFinancialTransactions.Name = "dgvFinancialTransactions";
            this.dgvFinancialTransactions.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvFinancialTransactions.RowHeadersVisible = false;
            this.dgvFinancialTransactions.RowHeadersWidth = 51;
            this.dgvFinancialTransactions.RowTemplate.Height = 24;
            this.dgvFinancialTransactions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFinancialTransactions.Size = new System.Drawing.Size(1310, 527);
            this.dgvFinancialTransactions.TabIndex = 3;
            // 
            // TypeName
            // 
            this.TypeName.HeaderText = "نوع الحركة";
            this.TypeName.MinimumWidth = 6;
            this.TypeName.Name = "TypeName";
            // 
            // Amount
            // 
            this.Amount.HeaderText = "المبلغ";
            this.Amount.MinimumWidth = 6;
            this.Amount.Name = "Amount";
            // 
            // CashBoxName
            // 
            this.CashBoxName.HeaderText = "الصندوق";
            this.CashBoxName.MinimumWidth = 6;
            this.CashBoxName.Name = "CashBoxName";
            // 
            // Username
            // 
            this.Username.HeaderText = "المستخدم";
            this.Username.MinimumWidth = 6;
            this.Username.Name = "Username";
            // 
            // TransactionDate
            // 
            this.TransactionDate.HeaderText = "التاريخ";
            this.TransactionDate.MinimumWidth = 6;
            this.TransactionDate.Name = "TransactionDate";
            // 
            // Notes
            // 
            this.Notes.HeaderText = "الملاحظات";
            this.Notes.MinimumWidth = 6;
            this.Notes.Name = "Notes";
            // 
            // FinancialTransactionID
            // 
            this.FinancialTransactionID.HeaderText = "FinancialTransactionID";
            this.FinancialTransactionID.MinimumWidth = 6;
            this.FinancialTransactionID.Name = "FinancialTransactionID";
            this.FinancialTransactionID.Visible = false;
            // 
            // FinancialTransactionTypeID
            // 
            this.FinancialTransactionTypeID.HeaderText = "FinancialTransactionTypeID";
            this.FinancialTransactionTypeID.MinimumWidth = 6;
            this.FinancialTransactionTypeID.Name = "FinancialTransactionTypeID";
            this.FinancialTransactionTypeID.Visible = false;
            // 
            // CashBoxID
            // 
            this.CashBoxID.HeaderText = "CashBoxID";
            this.CashBoxID.MinimumWidth = 6;
            this.CashBoxID.Name = "CashBoxID";
            this.CashBoxID.Visible = false;
            // 
            // UserID
            // 
            this.UserID.HeaderText = "UserID";
            this.UserID.MinimumWidth = 6;
            this.UserID.Name = "UserID";
            this.UserID.Visible = false;
            // 
            // ReferenceID
            // 
            this.ReferenceID.HeaderText = "ReferenceID";
            this.ReferenceID.MinimumWidth = 6;
            this.ReferenceID.Name = "ReferenceID";
            this.ReferenceID.Visible = false;
            // 
            // CustomerID
            // 
            this.CustomerID.HeaderText = "CustomerID";
            this.CustomerID.MinimumWidth = 6;
            this.CustomerID.Name = "CustomerID";
            this.CustomerID.Visible = false;
            // 
            // UCFinancial
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 37F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel8);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Font = new System.Drawing.Font("Cairo", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 7, 4, 7);
            this.Name = "UCFinancial";
            this.Size = new System.Drawing.Size(1310, 742);
            this.Load += new System.EventHandler(this.UCFinancial_Load);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            this.Invoicecard.ResumeLayout(false);
            this.Invoicecard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.Purchescard.ResumeLayout(false);
            this.Purchescard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panel8.ResumeLayout(false);
            this.panel8.PerformLayout();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFinancialTransactions)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel Invoicecard;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel Purchescard;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label lbtitle;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox comboCashBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox comboTransactionType;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dgvFinancialTransactions;
        private System.Windows.Forms.DataGridViewTextBoxColumn TypeName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Amount;
        private System.Windows.Forms.DataGridViewTextBoxColumn CashBoxName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Username;
        private System.Windows.Forms.DataGridViewTextBoxColumn TransactionDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Notes;
        private System.Windows.Forms.DataGridViewTextBoxColumn FinancialTransactionID;
        private System.Windows.Forms.DataGridViewTextBoxColumn FinancialTransactionTypeID;
        private System.Windows.Forms.DataGridViewTextBoxColumn CashBoxID;
        private System.Windows.Forms.DataGridViewTextBoxColumn UserID;
        private System.Windows.Forms.DataGridViewTextBoxColumn ReferenceID;
        private System.Windows.Forms.DataGridViewTextBoxColumn CustomerID;
    }
}
