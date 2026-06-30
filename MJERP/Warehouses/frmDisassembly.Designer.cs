namespace MJERP.Warehouses
{
    partial class frmDisassembly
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.txtBarcode = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cbCategories = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cbProducts = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cbVariants = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txtSubItemsCount = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblPreview = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.comboFromUnit = new System.Windows.Forms.ComboBox();
            this.comboToUnit = new System.Windows.Forms.ComboBox();
            this.numQty = new System.Windows.Forms.NumericUpDown();
            this.label10 = new System.Windows.Forms.Label();
            this.comboWarehouse = new System.Windows.Forms.ComboBox();
            this.txtToUnitPurchasePrice = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.txtToUnitSalePrice = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQty)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(842, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 37);
            this.label1.TabIndex = 9;
            this.label1.Text = "البحث";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::MJERP.Properties.Resources.barcode;
            this.pictureBox1.Location = new System.Drawing.Point(804, 51);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(32, 32);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            // 
            // txtBarcode
            // 
            this.txtBarcode.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtBarcode.Location = new System.Drawing.Point(494, 85);
            this.txtBarcode.Name = "txtBarcode";
            this.txtBarcode.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtBarcode.Size = new System.Drawing.Size(410, 45);
            this.txtBarcode.TabIndex = 7;
            this.txtBarcode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBarcode_KeyDown);
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Cairo", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(351, -3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(239, 62);
            this.label2.TabIndex = 10;
            this.label2.Text = "تفكيك المنتجات";
            // 
            // cbCategories
            // 
            this.cbCategories.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCategories.FormattingEnabled = true;
            this.cbCategories.Location = new System.Drawing.Point(494, 176);
            this.cbCategories.Name = "cbCategories";
            this.cbCategories.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cbCategories.Size = new System.Drawing.Size(410, 45);
            this.cbCategories.TabIndex = 30;
            this.cbCategories.SelectedIndexChanged += new System.EventHandler(this.cbCategories_SelectedIndexChanged);
            this.cbCategories.SelectionChangeCommitted += new System.EventHandler(this.cbCategories_SelectionChangeCommitted);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Cairo", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(808, 132);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(96, 43);
            this.label6.TabIndex = 29;
            this.label6.Text = "التصنيف";
            // 
            // cbProducts
            // 
            this.cbProducts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbProducts.FormattingEnabled = true;
            this.cbProducts.Location = new System.Drawing.Point(33, 176);
            this.cbProducts.Name = "cbProducts";
            this.cbProducts.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cbProducts.Size = new System.Drawing.Size(410, 45);
            this.cbProducts.TabIndex = 28;
            this.cbProducts.SelectedIndexChanged += new System.EventHandler(this.cbProducts_SelectedIndexChanged);
            this.cbProducts.SelectionChangeCommitted += new System.EventHandler(this.cbProducts_SelectionChangeCommitted);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Cairo", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(368, 130);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(75, 43);
            this.label3.TabIndex = 27;
            this.label3.Text = "المنتج";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Cairo", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(756, 327);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(148, 43);
            this.label4.TabIndex = 26;
            this.label4.Text = "الوحدة الكبيرة";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Cairo", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(282, 327);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(161, 43);
            this.label5.TabIndex = 32;
            this.label5.Text = "الوحدة الصغيرة";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // cbVariants
            // 
            this.cbVariants.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbVariants.FormattingEnabled = true;
            this.cbVariants.Location = new System.Drawing.Point(494, 270);
            this.cbVariants.Name = "cbVariants";
            this.cbVariants.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cbVariants.Size = new System.Drawing.Size(410, 45);
            this.cbVariants.TabIndex = 35;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Cairo", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(777, 224);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(127, 43);
            this.label7.TabIndex = 34;
            this.label7.Text = "اسم الصنف";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Cairo", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(135, 224);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(224, 43);
            this.label8.TabIndex = 37;
            this.label8.Text = "الكمية المراد تفكيكها";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Cairo", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(299, 499);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(312, 43);
            this.label9.TabIndex = 39;
            this.label9.Text = "عدد القطع بداخل الوحدة الكبيرة";
            // 
            // txtSubItemsCount
            // 
            this.txtSubItemsCount.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSubItemsCount.Location = new System.Drawing.Point(213, 545);
            this.txtSubItemsCount.Name = "txtSubItemsCount";
            this.txtSubItemsCount.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtSubItemsCount.Size = new System.Drawing.Size(469, 45);
            this.txtSubItemsCount.TabIndex = 38;
            this.txtSubItemsCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtSubItemsCount.TextChanged += new System.EventHandler(this.txtSubItemsCount_TextChanged);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblPreview);
            this.panel1.Location = new System.Drawing.Point(107, 596);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(674, 54);
            this.panel1.TabIndex = 40;
            // 
            // lblPreview
            // 
            this.lblPreview.AutoSize = true;
            this.lblPreview.Font = new System.Drawing.Font("Cairo", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPreview.ForeColor = System.Drawing.Color.White;
            this.lblPreview.Location = new System.Drawing.Point(82, 0);
            this.lblPreview.Name = "lblPreview";
            this.lblPreview.Size = new System.Drawing.Size(96, 43);
            this.lblPreview.TabIndex = 43;
            this.lblPreview.Text = "التصنيف";
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Cairo", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(197, 665);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(254, 69);
            this.button2.TabIndex = 42;
            this.button2.Text = "الغاء";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Cairo", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(457, 665);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(262, 69);
            this.button1.TabIndex = 41;
            this.button1.Text = "حفظ";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.btnConfirm_Click);
            // 
            // comboFromUnit
            // 
            this.comboFromUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboFromUnit.FormattingEnabled = true;
            this.comboFromUnit.Location = new System.Drawing.Point(494, 373);
            this.comboFromUnit.Name = "comboFromUnit";
            this.comboFromUnit.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.comboFromUnit.Size = new System.Drawing.Size(410, 45);
            this.comboFromUnit.TabIndex = 43;
            // 
            // comboToUnit
            // 
            this.comboToUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboToUnit.FormattingEnabled = true;
            this.comboToUnit.Location = new System.Drawing.Point(33, 373);
            this.comboToUnit.Name = "comboToUnit";
            this.comboToUnit.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.comboToUnit.Size = new System.Drawing.Size(410, 45);
            this.comboToUnit.TabIndex = 44;
            // 
            // numQty
            // 
            this.numQty.Location = new System.Drawing.Point(33, 270);
            this.numQty.Name = "numQty";
            this.numQty.Size = new System.Drawing.Size(410, 45);
            this.numQty.TabIndex = 45;
            this.numQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numQty.ValueChanged += new System.EventHandler(this.numQty_ValueChanged);
            // 
            // label10
            // 
            this.label10.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Cairo", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.White;
            this.label10.Location = new System.Drawing.Point(373, 46);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(76, 37);
            this.label10.TabIndex = 47;
            this.label10.Text = "المخزن";
            // 
            // comboWarehouse
            // 
            this.comboWarehouse.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.comboWarehouse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboWarehouse.FormattingEnabled = true;
            this.comboWarehouse.Location = new System.Drawing.Point(33, 86);
            this.comboWarehouse.Name = "comboWarehouse";
            this.comboWarehouse.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.comboWarehouse.Size = new System.Drawing.Size(416, 45);
            this.comboWarehouse.TabIndex = 46;
            // 
            // txtToUnitPurchasePrice
            // 
            this.txtToUnitPurchasePrice.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtToUnitPurchasePrice.Location = new System.Drawing.Point(494, 460);
            this.txtToUnitPurchasePrice.Name = "txtToUnitPurchasePrice";
            this.txtToUnitPurchasePrice.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtToUnitPurchasePrice.Size = new System.Drawing.Size(410, 45);
            this.txtToUnitPurchasePrice.TabIndex = 48;
            this.txtToUnitPurchasePrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Cairo", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.White;
            this.label11.Location = new System.Drawing.Point(638, 417);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(122, 43);
            this.label11.TabIndex = 49;
            this.label11.Text = "سعر الشراء";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Cairo", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.White;
            this.label12.Location = new System.Drawing.Point(177, 417);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(106, 43);
            this.label12.TabIndex = 51;
            this.label12.Text = "سعر البيع";
            // 
            // txtToUnitSalePrice
            // 
            this.txtToUnitSalePrice.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtToUnitSalePrice.Location = new System.Drawing.Point(33, 460);
            this.txtToUnitSalePrice.Name = "txtToUnitSalePrice";
            this.txtToUnitSalePrice.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtToUnitSalePrice.Size = new System.Drawing.Size(410, 45);
            this.txtToUnitSalePrice.TabIndex = 50;
            this.txtToUnitSalePrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // frmDisassembly
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 37F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.ClientSize = new System.Drawing.Size(932, 740);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.txtToUnitSalePrice);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.txtToUnitPurchasePrice);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.comboWarehouse);
            this.Controls.Add(this.numQty);
            this.Controls.Add(this.comboToUnit);
            this.Controls.Add(this.comboFromUnit);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txtSubItemsCount);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.cbVariants);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.cbCategories);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.cbProducts);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.txtBarcode);
            this.Font = new System.Drawing.Font("Cairo", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 7, 4, 7);
            this.Name = "frmDisassembly";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "تفكيك";
            this.Load += new System.EventHandler(this.frmDisassembly_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQty)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox txtBarcode;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbCategories;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cbProducts;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbFromUnit;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cbVariants;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtSubItemsCount;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label lblPreview;
        private System.Windows.Forms.ComboBox comboFromUnit;
        private System.Windows.Forms.ComboBox comboToUnit;
        private System.Windows.Forms.NumericUpDown numQty;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox comboWarehouse;
        private System.Windows.Forms.TextBox txtToUnitPurchasePrice;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtToUnitSalePrice;
    }
}