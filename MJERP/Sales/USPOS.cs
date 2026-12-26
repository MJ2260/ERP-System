using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Entities;
using MJERP.Customers;
using MJERPBusinessLayer.Common;
using Shared.DTOs;
using MJERPBusinessLayer.Product_Engine;
using static MJERPBusinessLayer.Security;
using System.Collections.Generic;
using MJERPBusinessLayer.Core;
using MJERPBusinessLayer.Sales_Engine;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using MJERP.DashBord;
using MJERPBusinessLayer.Common.Printing;
using Shared.Settings;
using System.IO;

namespace MJERP.Sales
{
  
    public partial class USPOS : UserControl
    {
        Timer searchTimer = new Timer();
        private int _CustomerId = 0;
        private MainForm frm;
            public USPOS(MainForm frm)
        {
            InitializeComponent();
            searchTimer.Interval = 1000;
            searchTimer.Tick += SearchTimer_Tick;
            this.frm = frm;
        }

        private void LoadDataIncomboWarehouses()
        {
            comboWarehouses.Items.Clear();
            foreach (var item in BranchWarehouseService.GetWarehousesByUserID(Session.CurrentUser.UserID))
            {
                comboWarehouses.Items.Add(item);
            }
            comboWarehouses.SelectedIndex = 0;
        }


        private void LoadDataInComboCategories()
        {
            foreach(var item in CategoriesService.GetAllCategories())
            {
                comboCategories.Items.Add(item.CategoryName);
            }
        }


       private void LoadDataInComboPayment()
        {
                  foreach(var item in PaymentTypesService.GetAll())
            {
                comboPaymentType.Items.Add(item.Name);
            }
                  comboPaymentType.SelectedIndex= 0;
        }
        private void USPOS_Load(object sender, EventArgs e)
        {
            txtSearch.Focus(); 

            dgvInvoice.CellEnter += dgvInvoice_CellEnter;
            dgvInvoice.Columns["Price"].DefaultCellStyle.Format = "N0";
            dgvInvoice.Columns["Total"].DefaultCellStyle.Format = "N0";
            LoadDataInComboPayment();
            LoadDataInComboCategories();
            LoadDataIncomboWarehouses();
        }


        private void dgvInvoice_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // تأكد أن العمود ComboBox
            if (dgvInvoice.Columns[e.ColumnIndex] is DataGridViewComboBoxColumn)
            {
                dgvInvoice.BeginEdit(true);

                System.Windows.Forms.ComboBox combo = dgvInvoice.EditingControl as System.Windows.Forms.ComboBox;
                if (combo != null)
                {
                    combo.DroppedDown = true;
                }
            }
        }

        private void LoadDataInComboSearchItems(string Search)
        {
            combosearchitems.Items.Clear();

            var list = ProductVariantsService.GetVariants(Search);

            foreach (var item in list)
            {
                combosearchitems.Items.Add(item);
            }

            if (list.Count > 0)
            {
                panelsearchitems.Visible = true;
                flowLayoutPanel1.Visible = false;

            }
            else
            {
                panelsearchitems.Visible = false;
                flowLayoutPanel1.Visible = true;

            }
        }


        private void AddItem(string barcodeOrName)
        {
            if (string.IsNullOrEmpty(barcodeOrName))
                return;

            bool isBarcode = barcodeOrName.All(char.IsDigit);
            
            if(isBarcode)
            {
               var result = VariantBarcodesService.GetVariantByBarcode(barcodeOrName);
                if (!result.Success)
                {
                    MessageBox.Show(result.Message);
                    return;
                }

                AddItemToCart(result.Data);
            }
            else
            {
                //load data in combo Box 
                LoadDataInComboSearchItems(barcodeOrName);
               

            }
          
        }

        private void AddItemToCart(VariantGridDto Item)
        {
            bool found = false;

            foreach (DataGridViewRow v in dgvInvoice.Rows)
            {
                if (v.Cells["Barcode"].Value?.ToString() == Item.Barcode)
                {
                    int qty = v.Cells["Qty"].Value != null
                        ? Convert.ToInt32(v.Cells["Qty"].Value)
                        : 0; qty++;

                    v.Cells["Qty"].Value = qty;
                    v.Cells["Total"].Value = qty * Item.Price;

                    found = true;
                    break;
                }
            }

            if (!found)
            {
               

                dgvInvoice.Rows.Add(Item.ProductVName,Item.VariantID,Item.UnitID,Item.Barcode,Item.UnitName, 1, Item.Price, 0,"مبلغ" , Item.Price);
            }

            CalculateTotalPrice();
        }
   
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                AddItem(txtSearch.Text);
                txtSearch.Clear();
                txtSearch.Focus();
            }
        }

        private void CalculateTotalPrice()
        {
            decimal total = 0;
            foreach(DataGridViewRow row  in dgvInvoice.Rows)
            {
                total += Convert.ToDecimal(row.Cells["Total"].Value);
            }

            lbTotalPrice.Text = total.ToString("N0");
        }

        private decimal CalculateTotalPricedes()
        {
            decimal total = 0;
            foreach (DataGridViewRow row in dgvInvoice.Rows)
            {
                total += Convert.ToDecimal(row.Cells["Total"].Value);
            }

           return total;
        }

        private void dgvInvoice_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvInvoice.Rows[e.RowIndex];

            if (row.Cells["Price"].Value == null || row.Cells["Qty"].Value == null)
                return;

            // 🚨 التعديل الأساسي: حولنا الـ Qty إلى decimal حتى تقبل الكسور بدون مشاكل
            decimal price = Convert.ToDecimal(row.Cells["Price"].Value);
            decimal qty = Convert.ToDecimal(row.Cells["Qty"].Value);

            // الحسبة هسة راح تطلع دقيقة مية بالمية حتى لو الكمية كسر (مثال: 1.5 * 1000)
            decimal subtotal = price * qty;

            decimal discount = 0;
            decimal.TryParse(row.Cells["Discount"].Value?.ToString(), out discount);

            string discountType = row.Cells["DiscountType"].Value?.ToString();

            decimal discountAmount = 0;

            if (discount > 0)
            {
                if (discountType == "%")
                {
                    if (discount <= 100)
                        discountAmount = subtotal * (discount / 100m);
                    else
                        row.Cells["Discount"].Value = 0;
                }
                else
                {
                    if (discount <= subtotal)
                        discountAmount = discount;
                    else
                        row.Cells["Discount"].Value = 0;
                }
            }

            row.Cells["Total"].Value = subtotal - discountAmount;

            CalculateTotalPrice();
            ApplyInvoiceDiscount();
        }
        
        private void OnlyNumbers_KeyPress(object sender, KeyPressEventArgs e)
        {
            System.Windows.Forms.TextBox textBox = sender as System.Windows.Forms.TextBox;
            if (textBox == null) return;

            // كودك القديم معدل: اسمح بالكونترول، والارقام، والنقطة بشرط ما تكون مكررة
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true; // ارفض أي حرف ثاني
            }

            // هنا نشيك: إذا داس نقطة، وهي اصلاً موجودة بالتيكست، ارفضها
            if (e.KeyChar == '.' && textBox.Text.Contains("."))
            {
                e.Handled = true; // ارفض النقطة المكررة
            }
        }
        private void dgvInvoice_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dgvInvoice.CurrentCell.ColumnIndex == dgvInvoice.Columns["Qty"].Index ||
        dgvInvoice.CurrentCell.ColumnIndex == dgvInvoice.Columns["Discount"].Index)
            {
                System.Windows.Forms.TextBox txt = e.Control as System.Windows.Forms.TextBox;

                if (txt != null)
                {
                    txt.KeyPress -= OnlyNumbers_KeyPress;
                    txt.KeyPress += OnlyNumbers_KeyPress;
                }
            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnInvoiceDiscount_Click(object sender, EventArgs e)
        {
            ApplyInvoiceDiscount();
        }
        private void ApplyInvoiceDiscount()
        {
            decimal subtotal = CalculateTotalPricedes();

            if (subtotal <= 0)
                return;

            if (string.IsNullOrWhiteSpace(txtDiscount.Text))
                return;

            decimal discount = 0;
            decimal.TryParse(txtDiscount.Text, out discount);

            decimal discountAmount = 0;

            if (comboFilterDiscount.SelectedIndex == 0) // %
            {
                if (discount > 100)
                {
                    txtDiscount.Text = "0";
                    return;
                }

                discountAmount = subtotal * (discount / 100m);
            }
            else // مبلغ
            {
                if (discount > subtotal)
                {
                    txtDiscount.Text = "0";
                    return;
                }

                discountAmount = discount;
            }

            decimal total = subtotal - discountAmount;

            lbTotalPrice.Text = total.ToString("N0");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            dgvInvoice.Rows.Clear();
            CalculateTotalPrice();
            txtSearch.Focus();
        }

        private void حذفالمنتجToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvInvoice.CurrentRow == null)
                return;

            if (dgvInvoice.CurrentRow.Index >= 0)
            {
                dgvInvoice.Rows.RemoveAt(dgvInvoice.CurrentRow.Index);
            }
            txtSearch.Focus();
            CalculateTotalPrice() ;
        }

        private void btnsale_Click(object sender, EventArgs e)
        {
            if (dgvInvoice.Rows.Count == 0)
            {
                MessageBox.Show("السلة فارغة!");
                return;
            }

            decimal total = Convert.ToDecimal(lbTotalPrice.Text);

            frmPayment frm = new frmPayment(total);
            frm.ShowDialog();


        }


        private void ResetInvoiceForm()
        {
            dgvInvoice.Rows.Clear();
            txtDiscount.Text = "";
            lbTotalPrice.Text = 0.ToString();
            _CustomerId = 0;
            txtSearch.Focus();
            comboPaymentType.SelectedIndex = 0;
            comboWarehouses.SelectedIndex = 0;
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            if (dgvInvoice.Rows.Count <= 1)
            {
                MessageBox.Show("لايمكن أصدار فاتورة بدون عناصر");
                return;
            }
            if (_CustomerId == 0 && comboPaymentType.SelectedIndex == 1)
            {
                MessageBox.Show("يجب تسجيل الزبون في النظام");
                return;
            }
            SalesInvoice invoice = new SalesInvoice();

            SalesInvoicesService salesInvoicesService = new SalesInvoicesService();

            //invoice.CustomerID = (comboPaymentType.SelectedIndex == 1) ? _CustomerId : 0;
            invoice.CustomerID = comboPaymentType.SelectedIndex == 1 ? _CustomerId : 1;
            invoice.BranchID = Session.CurrentUser.BranchID;
            invoice.CreatedByUserID = Session.CurrentUser.UserID;
            var warehouse = (WarehouseDTO)comboWarehouses.SelectedItem;
            invoice.WarehouseID = warehouse.WarehouseID;

            foreach (DataGridViewRow row in dgvInvoice.Rows)
            {
                if (!row.IsNewRow)
                {
                    invoice.Items.Add(new SalesInvoiceItem
                    {
                        VariantID = Convert.ToInt32(row.Cells["VariantID"].Value),
                        UnitID = Convert.ToInt32(row.Cells["UnitID"].Value),

                        // 🚨 التعديل الأول: حولنا الكمية إلى Decimal لعناصر الفاتورة
                        Quantity = Convert.ToDecimal(row.Cells["Qty"].Value),

                        UnitPrice = Convert.ToDecimal(row.Cells["Price"].Value),
                        DiscountValue = Convert.ToDecimal(row.Cells["Discount"].Value),
                        DiscountType = row.Cells["DiscountType"].Value?.ToString() == "%" ? 1 : 0
                    });
                }
            }
            invoice.InvoiceDiscountValue =
                decimal.TryParse(txtDiscount.Text, out decimal d) ? d : 0;

            invoice.InvoiceDiscountType =
                comboFilterDiscount.SelectedItem?.ToString() == "%" ? 1 : 0;

            invoice.PaymentTypeID = comboPaymentType.SelectedIndex + 1;

            if (invoice.PaymentTypeID == 2)
                invoice.CashBoxID = 0;
            else if (invoice.PaymentTypeID == 3)
                invoice.CashBoxID = 1;
            else
            {
                int? cashid = Session.CurrentUser.CashBoxID;
                if (cashid != null)
                    invoice.CashBoxID = cashid.Value;
            }
            invoice.StatusID = 1;

            var Result = salesInvoicesService.CreateSale(invoice);
            if (!Result.Success)
            {
                MessageBox.Show(Result.Message);
                return;
            }

            List<ReceiptItemDto> items = new List<ReceiptItemDto>();

            foreach (DataGridViewRow row in dgvInvoice.Rows)
            {
                if (row.IsNewRow)
                    continue;

                items.Add(new ReceiptItemDto
                {
                    ProductName = row.Cells["ProductName"].Value?.ToString(),
                    UnitName = row.Cells["UnitName"].Value?.ToString(),

                    // 🚨 التعديل الثاني: حولنا الكمية إلى Decimal للـ Receipt (طباعة الوصل)
                    Quantity = Convert.ToDecimal(row.Cells["Qty"].Value),

                    Price = Convert.ToDecimal(row.Cells["Price"].Value),
                    Total = Convert.ToDecimal(row.Cells["Total"].Value)
                });
            }

            StoreSettings settings = new StoreSettings
            {
                StoreName = "سُوبَرمَارِكِت فُلَّة",
                StoreDescription = "كل ما تحتاجه بجودة عالية",
                Address = "كربلاء - حي السلام",
                PhoneNumber = "0780 471 19118",
                LogoPath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Assets",
                    "logo.png")
            };

            // ===== طباعة الفاتورة =====
            ReceiptPrinter printer = new ReceiptPrinter(
                items,
                invoice.InvoiceNumber,
                Session.CurrentUser.FullName,
                invoice.TotalAmount,
                comboPaymentType.Text,
                settings,
                invoice.InvoiceDiscountValue,
                invoice.InvoiceDiscountType);

            printer.Print();
            ResetInvoiceForm();
        
        }

        private void comboPaymentType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(comboPaymentType.SelectedIndex == 1)
            {
                btnAddCustomer.Visible = true;

            }else
            {
                btnAddCustomer.Visible = false;

            }
        }

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            frmSearchCustomer frm = new frmSearchCustomer();
            frm.OnCustomerSelected += Frm_OnCustomerSelected;
            frm.ShowDialog();
        }

        private void Frm_OnCustomerSelected(int obj)
        {
            _CustomerId = obj;
        }

      
        private void LoadProductsToFlow(List<VariantGridDto> products)
        {
            flowLayoutPanel1.Controls.Clear();
            foreach (var p in products)
            {
                System.Windows.Forms.Button btn = new System.Windows.Forms.Button();

                btn.Size = new Size(130, 100);
                btn.Text = $"{p.ProductVName}\n{p.UnitName}";
                // 🔥 أهم سطر
                btn.TextAlign = ContentAlignment.MiddleCenter;

                // 🔥 يخلي النص يترسم صح
                btn.UseCompatibleTextRendering = true;
                btn.MouseEnter += (s, e) =>
                {
                    btn.BackColor = Color.FromArgb(9, 74, 158);
                    btn.ForeColor = Color.White;
                };

                btn.MouseLeave += (s, e) =>
                {
                    btn.BackColor = Color.White;
                    btn.ForeColor = Color.Black;

                };
                btn.BackColor = Color.White;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderColor = Color.LightGray;
                btn.FlatAppearance.BorderSize = 0;
                btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                btn.Margin = new Padding(8);

                // نخزن المنتج
                btn.Tag = p;

                // Event
                btn.Click += Product_Click;
                flowLayoutPanel1.Controls.Add(btn);
            }
        }
        private void Product_Click(object sender, EventArgs e)
        {
            Control ctrl = (Control)sender;

            VariantGridDto p = ctrl.Tag as VariantGridDto;

            if (p != null)
            {
                AddItemToCart(p);
            }

            txtSearch.Focus();
        }

        private void comboCategories_SelectedIndexChanged_1(object sender, EventArgs e)
            {
            if (comboCategories.SelectedItem == null)
                return;

            string category = comboCategories.SelectedItem.ToString();

            // 🔥 تنادي السيرفس
            var result = CategoriesService.GetProductsByCategory(category);

            // إذا ماكو بيانات
            if (!result.Success)
            {
                MessageBox.Show(result.Message);
                return;
            }

            // 🔥 تحميل المنتجات للفلو
            LoadProductsToFlow(result.Data);
        }

        private void combosearchitems_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (combosearchitems.SelectedItem == null)
                return;

            var selected = (VariantGridDto)combosearchitems.SelectedItem;

            AddItemToCart(selected);

            combosearchitems.Items.Clear();
            panelsearchitems.Visible = false;
            flowLayoutPanel1.Visible = true;
            txtSearch.Clear();
        }

        private void combosearchitems_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && combosearchitems.SelectedItem != null)
            {
                var selected = (VariantGridDto)combosearchitems.SelectedItem;

                AddItemToCart(selected);

                combosearchitems.Items.Clear();
                panelsearchitems.Visible = false;
                flowLayoutPanel1.Visible = true;
                txtSearch.Clear();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            searchTimer.Stop();
            searchTimer.Start();
        }
        private void SearchTimer_Tick(object sender, EventArgs e)
        {
            searchTimer.Stop();

            if (string.IsNullOrWhiteSpace(txtSearch.Text))
                return;

            AddItem(txtSearch.Text);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            UCReturnSales uc = new UCReturnSales(frm); // اسم اليوزر كنترول مالك

            uc.Dock = DockStyle.Fill; // ياخذ كل المساحة

            frm.MainPanel.Controls.Clear(); // تنظيف

            frm.MainPanel.Controls.Add(uc); // إضافة اليوزر كنترول

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dgvInvoice.Rows.Count <= 1)
            {
                MessageBox.Show("لايمكن أصدار فاتورة بدون عناصر");
                return;
            }
            if (_CustomerId == 0 && comboPaymentType.SelectedIndex == 1)
            {
                MessageBox.Show("يجب تسجيل الزبون في النظام");
                return;
            }
            SalesInvoice invoice = new SalesInvoice();

            SalesInvoicesService salesInvoicesService = new SalesInvoicesService();

            invoice.CustomerID = (comboPaymentType.SelectedIndex == 1) ? _CustomerId : 1;
            // invoice.CustomerID = comboPaymentType.SelectedIndex == 1 ? _CustomerId : 1;
            invoice.BranchID = Session.CurrentUser.BranchID;
            invoice.CreatedByUserID = Session.CurrentUser.UserID;
            var warehouse = (WarehouseDTO)comboWarehouses.SelectedItem;
            invoice.WarehouseID = warehouse.WarehouseID;

            foreach (DataGridViewRow row in dgvInvoice.Rows)
            {
                if (!row.IsNewRow)
                {
                    invoice.Items.Add(new SalesInvoiceItem
                    {
                        VariantID = Convert.ToInt32(row.Cells["VariantID"].Value),
                        UnitID = Convert.ToInt32(row.Cells["UnitID"].Value),

                        // 🚨 التعديل الأول: حولنا الكمية إلى Decimal لعناصر الفاتورة
                        Quantity = Convert.ToDecimal(row.Cells["Qty"].Value),

                        UnitPrice = Convert.ToDecimal(row.Cells["Price"].Value),
                        DiscountValue = Convert.ToDecimal(row.Cells["Discount"].Value),
                        DiscountType = row.Cells["DiscountType"].Value?.ToString() == "%" ? 1 : 0
                    });
                }
            }
            invoice.InvoiceDiscountValue =
                decimal.TryParse(txtDiscount.Text, out decimal d) ? d : 0;

            invoice.InvoiceDiscountType =
                comboFilterDiscount.SelectedItem?.ToString() == "%" ? 1 : 0;

            invoice.PaymentTypeID = comboPaymentType.SelectedIndex + 1;

            if (invoice.PaymentTypeID == 2)
                invoice.CashBoxID = 0;
            else if (invoice.PaymentTypeID == 3)
                invoice.CashBoxID = 1;
            else
            {
                int? cashid = Session.CurrentUser.CashBoxID;
                if (cashid != null)
                    invoice.CashBoxID = cashid.Value;
            }
            invoice.StatusID = 1;

            var Result = salesInvoicesService.CreateSale(invoice);
            if (!Result.Success)
            {
                MessageBox.Show(Result.Message);
                return;
            }
            ResetInvoiceForm();

        }
    }
    
}
