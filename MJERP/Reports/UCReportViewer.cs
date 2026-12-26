using System;
using System.Windows.Forms;
using MJERP.Suppliers;
using MJERP.Helpers;
using MJERPBusinessLayer;
using MJERPBusinessLayer.Core;
using MJERPBusinessLayer.Financial_Engine;
using MJERPBusinessLayer.Product_Engine;

namespace MJERP.Reports
{
    public partial class UCReportViewer : UserControl
    {
        public enum ReportModule
        {
            Sales,
            Purchase,
            Products,
            Inventory,
            Financial,
            Customers,
            Suppliers
        }

        private ReportModule _module;

        private MainForm mainForm;
        public UCReportViewer(MainForm m , ReportModule module)
        {
            InitializeComponent();
            mainForm = m;
            _module = module;
            InitializeDatePickers();
            InitializeEntityComboBox();
        }
        private void InitializeDatePickers()
        {
            dtpDateFrom.Format =
                DateTimePickerFormat.Custom;

            dtpDateFrom.CustomFormat =
                " ";

            dtpDateTo.Format =
                DateTimePickerFormat.Custom;

            dtpDateTo.CustomFormat =
                " ";
        }
        private void InitializeEntityComboBox()
        {
            cmbEntities.AutoCompleteMode =
                AutoCompleteMode.SuggestAppend;

            cmbEntities.AutoCompleteSource =
                AutoCompleteSource.ListItems;

            cmbEntities.DropDownStyle =
                ComboBoxStyle.DropDown;
        }
        private void LoadEntities()
        {
            cmbEntities.DataSource =
                SuppliersService
                .GetAllSuppliers();

            cmbEntities.DisplayMember =
                "SupplierName";

            cmbEntities.ValueMember =
                "SupplierID";

            cmbEntities.SelectedIndex =
                -1;

            cmbEntities.Text = "";
        }
        private void LoadCustomers()
        {
            cmbEntities.DataSource =
                CustomerIService
                .GetAllCustomers();

            cmbEntities.DisplayMember =
                "FullName";

            cmbEntities.ValueMember =
                "CustomerID";

            cmbEntities.SelectedIndex =
                -1;

            cmbEntities.Text = "";
        }
        private void LoadSuppliers()
        {
            cmbEntities.DataSource =
                SuppliersService
                .GetAllSuppliers();

            cmbEntities.DisplayMember =
                "SupplierName";

            cmbEntities.ValueMember =
                "SupplierID";

            cmbEntities.SelectedIndex =
                -1;

            cmbEntities.Text = "";
        }
        private void LoadProducts()
        {
            cmbEntities.DataSource =
                ProductVariantsService
                .GetVariants("");

            cmbEntities.DisplayMember =
                "ProductVName";

            cmbEntities.ValueMember =
                "VariantID";

            cmbEntities.SelectedIndex =
                -1;

            cmbEntities.Text = "";
        }
        private void back(object sender, EventArgs e)
        {
            UCReports uc = new UCReports(mainForm); // اسم اليوزر كنترول مالك

            uc.Dock = DockStyle.Fill; // ياخذ كل المساحة

            mainForm.MainPanel.Controls.Clear(); // تنظيف

            mainForm.MainPanel.Controls.Add(uc); // إضافة اليوزر كنترول
        }

        private void UCReportViewer_Load(object sender, EventArgs e)
        {
            LoadReports();

        }
        private void LoadReports()
        {
            cmbReportFilter.Items.Clear();

            switch (_module)
            {
                case ReportModule.Sales:

                    cmbReportFilter.Items.Add("المبيعات اليومية");
                    cmbReportFilter.Items.Add("المبيعات الأسبوعية");
                    cmbReportFilter.Items.Add("المبيعات الشهرية");
                    cmbReportFilter.Items.Add("المبيعات السنوية");
                    cmbReportFilter.Items.Add("حسب الفترة");
                    cmbReportFilter.Items.Add("حسب العميل");
                    cmbReportFilter.Items.Add("حسب المنتج");
                    cmbReportFilter.Items.Add("الأكثر مبيعاً");
                    cmbReportFilter.Items.Add("الأقل مبيعاً");
                    cmbReportFilter.Items.Add("أرباح المبيعات");
                    cmbReportFilter.Items.Add("الفواتير الملغاة");
                    cmbReportFilter.Items.Add("مرتجعات المبيعات");

                    break;

                case ReportModule.Purchase:

                    cmbReportFilter.Items.Add("المشتريات اليومية");
                    cmbReportFilter.Items.Add("المشتريات الأسبوعية");
                    cmbReportFilter.Items.Add("المشتريات الشهرية");
                    cmbReportFilter.Items.Add("المشتريات السنوية");
                    cmbReportFilter.Items.Add("حسب المورد");
                    cmbReportFilter.Items.Add("حسب الفترة");
                    cmbReportFilter.Items.Add("مدفوعات الموردين");
                    cmbReportFilter.Items.Add("مرتجعات المشتريات");

                    break;

                case ReportModule.Products:

                    cmbReportFilter.Items.Add("جميع المنتجات");
                    cmbReportFilter.Items.Add("قليلة الكمية");
                    cmbReportFilter.Items.Add("المنتجات النافدة");
                    cmbReportFilter.Items.Add("الأكثر مبيعاً");
                    cmbReportFilter.Items.Add("المنتجات الراكدة");
                    cmbReportFilter.Items.Add("حركة المنتج");
                    cmbReportFilter.Items.Add("تكلفة المنتجات");
                    cmbReportFilter.Items.Add("حسب التصنيف");

                    break;

                case ReportModule.Inventory:

                    cmbReportFilter.Items.Add("حركة المخزون");
                    cmbReportFilter.Items.Add("المخزون الحالي");
                    cmbReportFilter.Items.Add("المخازن");
                    cmbReportFilter.Items.Add("تقييم المخزون");
                    cmbReportFilter.Items.Add("الوارد والصادر");
                    cmbReportFilter.Items.Add("تعديل المخزون");

                    break;

                case ReportModule.Financial:

                    cmbReportFilter.Items.Add("الإيرادات");
                    cmbReportFilter.Items.Add("المصروفات");
                    cmbReportFilter.Items.Add("الأرباح والخسائر");
                    cmbReportFilter.Items.Add("تحليل الأرباح");
                    cmbReportFilter.Items.Add("التدفق النقدي");
                    cmbReportFilter.Items.Add("كشف الصندوق");
                    cmbReportFilter.Items.Add("الإغلاق اليومي");
                    cmbReportFilter.Items.Add("الإغلاق الشهري");
                  

                    break;

                case ReportModule.Customers:

                    cmbReportFilter.Items.Add("كشف الحساب");
                    cmbReportFilter.Items.Add("مدفوعات العملاء");
                    cmbReportFilter.Items.Add("ديون العملاء");

                    break;

                case ReportModule.Suppliers:

                    cmbReportFilter.Items.Add("كشف الحساب");
                    cmbReportFilter.Items.Add("مدفوعات الموردين");
                    cmbReportFilter.Items.Add("ديون الموردين");
                    cmbReportFilter.Items.Add("أفضل الموردين");

                    break;
            }

            cmbReportFilter.SelectedIndex = 0;
        }
        private void LoadCashBoxes()
        {
            cmbEntities.DataSource =
                CashBoxesService
                .GetAllCashBoxes();

            cmbEntities.DisplayMember =
                "CashBoxName";

            cmbEntities.ValueMember =
                "CashBoxID";

            cmbEntities.SelectedIndex = -1;

            cmbEntities.Text = "";
        }
        private void ResetFilters()
        {
            txtSearch.Visible = false;

            dtpDateFrom.Visible = false;
            dtpDateTo.Visible = false;

            lblFromDate.Visible = false;
            lblToDate.Visible = false;

            cmbEntities.Visible = false;

            cmbEntities.SelectedIndex = -1;

            cmbEntities.Text = "";

            dtpDateFrom.CustomFormat =
    " ";

            dtpDateTo.CustomFormat =
                " ";
        }
        private void cmbReportFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ResetFilters();

            string report = cmbReportFilter.Text;

            switch (report)
            {
                case "كشف الصندوق":

                    cmbEntities.Visible = true;

                    dtpDateFrom.Visible = true;
                    dtpDateTo.Visible = true;

                    lblFromDate.Visible = true;
                    lblToDate.Visible = true;

                    txtSearch.Visible = false;

                    LoadCashBoxes();

                    break;
                case "الوارد والصادر":

                    dtpDateFrom.Visible = true;
                    dtpDateTo.Visible = true;

                    lblFromDate.Visible = true;
                    lblToDate.Visible = true;

                    break;
                case "تعديل المخزون":

                    dtpDateFrom.Visible = true;
                    dtpDateTo.Visible = true;

                    lblFromDate.Visible = true;
                    lblToDate.Visible = true;

                    break;
                case "حركة المخزون":

                    dtpDateFrom.Visible = true;
                    dtpDateTo.Visible = true;

                    lblFromDate.Visible = true;
                    lblToDate.Visible = true;

                    break;
                // ======================
                // تقارير تحتاج تاريخ فقط
                // ======================


                case "الإيرادات":
                case "المصروفات":
                case "الأرباح والخسائر":
                case "التدفق النقدي":
                case "حسب الفترة":
                case "الفواتير الملغاة":
                case "مرتجعات المبيعات":
                case "مرتجعات المشتريات":
                
                case "الأكثر مبيعاً":
                case "الأقل مبيعاً":


                    dtpDateFrom.Visible = true;
                    dtpDateTo.Visible = true;

                    lblFromDate.Visible = true;
                    lblToDate.Visible = true;

                    break;

                case "كشف الحساب":

                    cmbEntities.Visible = true;

                    txtSearch.Visible = false;

                    dtpDateFrom.Visible = true;
                    dtpDateTo.Visible = true;

                    lblFromDate.Visible = true;
                    lblToDate.Visible = true;

                    if (_module ==
                        ReportModule.Suppliers)
                    {
                        LoadSuppliers();
                    }
                    else if (_module ==
                             ReportModule.Customers)
                    {
                        LoadCustomers();
                    }

                    break;
                case "حسب العميل":

                    cmbEntities.Visible = true;

                    txtSearch.Visible = false;

                    LoadCustomers();

                    break;

                case "حسب المورد":

                    cmbEntities.Visible = true;

                    txtSearch.Visible = false;

                    dtpDateFrom.Visible = true;
                    dtpDateTo.Visible = true;

                    lblFromDate.Visible = true;
                    lblToDate.Visible = true;

                    LoadSuppliers();

                    break;
                // ======================
                // تحتاج بحث + تاريخ
                // ======================


                case "مدفوعات العملاء":
                case "مدفوعات الموردين":
                case "أرباح المبيعات":


                    txtSearch.Visible = true;

                    dtpDateFrom.Visible = true;
                    dtpDateTo.Visible = true;

                    lblFromDate.Visible = true;
                    lblToDate.Visible = true;

                    break;
                case "حسب المنتج":

                    cmbEntities.Visible = true;

                    txtSearch.Visible = false;

                    LoadProducts();

                    break;


                case "حركة المنتج":

                    cmbEntities.Visible = true;

                    txtSearch.Visible = false;

                    dtpDateFrom.Visible = true;
                    dtpDateTo.Visible = true;

                    lblFromDate.Visible = true;
                    lblToDate.Visible = true;

                    LoadProducts();

                    break;

                case "حسب التصنيف":

                    txtSearch.Visible = true;

                    break;


                // ======================
                // تحتاج بحث فقط
                // ======================

                case "ديون العملاء":
                case "ديون الموردين":
               

                    txtSearch.Visible = true;

                    break;


                // ======================
                // بدون فلاتر
                // ======================
                case "المبيعات اليومية":
                case "المبيعات الأسبوعية":
                case "المبيعات الشهرية":
                case "المبيعات السنوية":
                case "المشتريات اليومية":
                case "المشتريات الأسبوعية":
                case "المشتريات الشهرية":
                case "المشتريات السنوية":
                case "أفضل العملاء":
                case "أفضل الموردين":
                case "المنتجات النافدة":
                case "قليلة الكمية":
                case "المنتجات الراكدة":
                case "المخزون الحالي":
                case "المخازن":
                case "تقييم المخزون":
               

                    break;
                case "الإغلاق اليومي":

                    dtpDateFrom.Visible = true;

                    lblFromDate.Visible = true;

                    dtpDateTo.Visible = false;
                    lblToDate.Visible = false;

                    break;

                case "الإغلاق الشهري":

                    dtpDateFrom.Visible = true;
                    dtpDateTo.Visible = true;

                    lblFromDate.Visible = true;
                    lblToDate.Visible = true;

                    break;
            }
           ApplyReportUI(report);
            LoadReportData();

        }
        private void ApplyReportUI(string report)
        {
            switch (report)
            {
                // ======================
                // تقارير الموردين
                // ======================
                case "الإغلاق اليومي":

                    SetupDailyClosingColumns();

                    break;

                case "كشف الحساب":

    if (_module ==
        ReportModule.Suppliers)
            {
                SetupSupplierStatementColumns();
            }
            else if (_module ==
                     ReportModule.Customers)
            {
                SetupSupplierStatementColumns();
            }

            break;

                case "مدفوعات الموردين":

                    SetupSupplierPaymentsColumns();

                    break;

                case "ديون الموردين":

                    SetupSupplierDebtColumns();

                    break;

                case "أفضل الموردين":

                    SetupTopSuppliersColumns();

                    break;
                case "ديون العملاء":

                    SetupCustomerDebtColumns();

                    break;
                case "مدفوعات العملاء":

                    SetupCustomerPaymentsColumns();

                    break;
                case "المبيعات اليومية":

                    SetupDailySalesColumns();

                    break;
                case "المبيعات الأسبوعية":

                    SetupDailySalesColumns();

                    break;
                case "المبيعات الشهرية":

                    SetupDailySalesColumns();

                    break;
                case "المبيعات السنوية":

                    SetupDailySalesColumns();

                    break;
                case "حسب الفترة":

                    if (_module ==
                        ReportModule.Purchase)
                    {
                        SetupDailyPurchasesColumns();
                    }
                    else
                    {
                        SetupDailySalesColumns();
                    }

                    break;
                case "حسب العميل":

                    SetupDailySalesColumns();

                    break;
                case "حسب المنتج":

                    SetupSalesByProductColumns();

                    break;
                case "الأكثر مبيعاً":

                    SetupTopSellingProductsColumns();

                    break;
                case "الأقل مبيعاً":

                    SetupLeastSellingProductsColumns(); 

                    break;
                case "أرباح المبيعات":
                    SetupInvoiceProfitColumns();
                    break;
                case "الفواتير الملغاة":
                    SetupCancelledInvoicesColumns();
                    break;
                case "مرتجعات المبيعات":
                    SetupSalesReturnsColumns();
                    break;
                case "المشتريات اليومية":

                    SetupDailyPurchasesColumns();

                    break;
                case "المشتريات الأسبوعية":

                    SetupDailyPurchasesColumns();

                    break;
                case "المشتريات الشهرية":

                    SetupDailyPurchasesColumns();

                    break;
                case "المشتريات السنوية":

                    SetupDailyPurchasesColumns();

                    break;
                case "حسب المورد":

                    SetupDailyPurchasesColumns();

                    break;
                case "مرتجعات المشتريات":

                    SetupPurchaseReturnsColumns();

                    break;
                case "الإيرادات":

                    SetupRevenuesColumns();

                    break;
                case "المصروفات":

                    SetupExpensesColumns();

                    break;
                case "الأرباح والخسائر":

                    SetupProfitAndLossColumns();

                    break;
                case "تحليل الأرباح":

                    SetupProfitAnalysisColumns();

                    break;
                case "التدفق النقدي":

                    SetupCashFlowColumns();

                    break;
                case "كشف الصندوق":

                    bool isDebtBox = false;

                    if (cmbEntities.SelectedItem
                        is Entities.CashBox cashBox)
                    {
                        isDebtBox =
                            cashBox.CashBoxID == 0;
                    }

                    SetupCashBoxColumns(
                        isDebtBox
                    );

                    break;
                case "الإغلاق الشهري":

                    SetupMonthlyClosingColumns();

                    break;
                case "جميع المنتجات":
                    SetupAllProductsColumns();
                    break;
                case "قليلة الكمية":
                    SetupLowStockColumns();
                    break;
                case "المنتجات النافدة":
                    SetupOutOfStockColumns();
                    break;
                case "المنتجات الراكدة":
                    SetupSlowMovingProductsColumns();
                    break;
                case "حركة المنتج":

                    SetupProductMovementColumns();

                    break;
                case "تكلفة المنتجات":

                    SetupProductCostColumns();

                    break;
                case "حسب التصنيف":

                    SetupProductsByCategoryColumns();

                    break;
                case "الوارد والصادر":

                    SetupStockInOutColumns();

                    break;
                case "تقييم المخزون":

                    SetupInventoryValuationColumns();

                    break;
                case "المخزون الحالي":

                    SetupCurrentStockColumns();

                    break;
                case "تعديل المخزون":

                    SetupStockAdjustmentColumns();

                    break;
                case "المخازن":

                    SetupWarehousesColumns();

                    break;
                case "حركة المخزون":

                    SetupStockMovementColumns();

                    break;
            }
        }
        private void SetupSupplierDebtColumns()
        {
            dgvReports.Columns.Clear();

            dgvReports.AutoGenerateColumns = false;

            // ID مخفي
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "PurchaseInvoiceID",
                DataPropertyName = "PurchaseInvoiceID",
                Visible = false
            });

            // رقم الفاتورة
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "InvoiceNumber",
                HeaderText = "رقم الفاتورة",
                DataPropertyName = "InvoiceNumber",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            // اسم المورد
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SupplierName",
                HeaderText = "اسم المورد",
                DataPropertyName = "SupplierName",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            // تاريخ الفاتورة
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "InvoiceDate",
                HeaderText = "تاريخ الفاتورة",
                DataPropertyName = "InvoiceDate",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "yyyy/MM/dd"
                }
            });

            // الإجمالي
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TotalAmount",
                HeaderText = "الإجمالي",
                DataPropertyName = "TotalAmount",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            // المدفوع
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "PaidAmount",
                HeaderText = "المدفوع",
                DataPropertyName = "PaidAmount",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            // المتبقي
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "RemainingAmount",
                HeaderText = "المتبقي",
                DataPropertyName = "RemainingAmount",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });
        }
        private void SetupCustomerDebtColumns()
        {
            dgvReports.Columns.Clear();

            dgvReports.AutoGenerateColumns = false;

            // Hidden ID
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "CustomerID",
                DataPropertyName = "CustomerID",
                Visible = false
            });

            // اسم العميل
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "CustomerName",
                HeaderText = "اسم العميل",
                DataPropertyName = "CustomerName",
                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            // البيع الآجل
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "TotalCreditSales",
                HeaderText = "البيع الآجل",
                DataPropertyName =
                "TotalCreditSales",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            // المقبوض
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "TotalPayments",
                HeaderText = "المقبوض",
                DataPropertyName =
                "TotalPayments",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            // المرتجع
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "TotalReturns",
                HeaderText = "مرتجع البيع",
                DataPropertyName =
                "TotalReturns",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            // إرجاع مبلغ
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "TotalRefunds",
                HeaderText = "إرجاع مبلغ",
                DataPropertyName =
                "TotalRefunds",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            // المتبقي
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "RemainingBalance",
                HeaderText = "المتبقي",
                DataPropertyName =
                "RemainingBalance",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });
        }

        private void LoadReportData()
        {
            string report = cmbReportFilter.Text;

            switch (report)
            {
                case "ديون الموردين":

                    dgvReports.DataSource =
                        ReportsService.GetSupplierDebts(
                            string.IsNullOrWhiteSpace(
                                txtSearch.Text)
                            ? null
                            : txtSearch.Text);

                    break;
                case "مدفوعات الموردين":

                    dgvReports.DataSource =
                        ReportsService.GetSupplierPayments(
                            string.IsNullOrWhiteSpace(
                                txtSearch.Text)
                            ? null
                            : txtSearch.Text,

                            dtpDateFrom.CustomFormat == " "
                            ? (DateTime?)null
                            : dtpDateFrom.Value.Date,

                            dtpDateTo.CustomFormat == " "
                            ? (DateTime?)null
                            : dtpDateTo.Value.Date
                        );

                    break;
                case "أفضل الموردين":

                    dgvReports.DataSource =
                        ReportsService
                        .GetTopSuppliers();

                    break;
                case "كشف الحساب":

                    if (cmbEntities.SelectedValue == null)
                    {
                        dgvReports.DataSource = null;
                        break;
                    }

                    if (_module ==
                        ReportModule.Suppliers)
                    {
                        int sId =
                           ((Entities.Supplier)
                           cmbEntities.SelectedItem)
                           .SupplierID;
                        dgvReports.DataSource =
                            ReportsService
                            .GetSupplierStatement(
sId,

                                dtpDateFrom.CustomFormat == " "
                                ? (DateTime?)null
                                : dtpDateFrom.Value.Date,

                                dtpDateTo.CustomFormat == " "
                                ? (DateTime?)null
                                : dtpDateTo.Value.Date
                            );
                    }
                    else if (_module ==
                             ReportModule.Customers)
                    {
                        int customerID =
                            ((Entities.Customer)
                            cmbEntities.SelectedItem)
                            .CustomerID;

                        dgvReports.DataSource =
                            ReportsService
                            .GetCustomerStatement(

                                customerID,

                                dtpDateFrom.CustomFormat == " "
                                ? (DateTime?)null
                                : dtpDateFrom.Value.Date,

                                dtpDateTo.CustomFormat == " "
                                ? (DateTime?)null
                                : dtpDateTo.Value.Date
                            );
                    }

                    break;
                    
                case "ديون العملاء":

                    dgvReports.DataSource =
                        ReportsService.GetCustomerDebts(

                            string.IsNullOrWhiteSpace(
                                txtSearch.Text)
                            ? null
                            : txtSearch.Text
                        );

                    break;
                case "مدفوعات العملاء":

                    dgvReports.DataSource =
                        ReportsService
                        .GetCustomerPayments(

                            string.IsNullOrWhiteSpace(
                                txtSearch.Text)
                            ? null
                            : txtSearch.Text,

                            dtpDateFrom.CustomFormat == " "
                            ? (DateTime?)null
                            : dtpDateFrom.Value.Date,

                            dtpDateTo.CustomFormat == " "
                            ? (DateTime?)null
                            : dtpDateTo.Value.Date
                        );

                    break;
                case "المبيعات اليومية":

                    dgvReports.DataSource =
                        ReportsService
                        .GetDailySales();

                    break;
                case "المبيعات الأسبوعية":

                    dgvReports.DataSource =
                        ReportsService
                        .GetWeeklySales();

                    break;
                case "المبيعات الشهرية":

                    dgvReports.DataSource =
                        ReportsService
                        .GetMonthlySales();

                    break;
                case "المبيعات السنوية":

                    dgvReports.DataSource =
                        ReportsService
                        .GetYearlySales();

                    break;
                case "حسب الفترة":

                    if (_module ==
                        ReportModule.Purchase)
                    {
                        dgvReports.DataSource =
                            ReportsService
                            .GetPurchasesByPeriod(

                                dtpDateFrom.CustomFormat
                                == " "
                                ? (DateTime?)null
                                : dtpDateFrom.Value.Date,

                                dtpDateTo.CustomFormat
                                == " "
                                ? (DateTime?)null
                                : dtpDateTo.Value.Date
                            );
                    }
                    else
                    {
                        dgvReports.DataSource =
                            ReportsService
                            .GetSalesByPeriod(

                                dtpDateFrom.CustomFormat
                                == " "
                                ? (DateTime?)null
                                : dtpDateFrom.Value.Date,

                                dtpDateTo.CustomFormat
                                == " "
                                ? (DateTime?)null
                                : dtpDateTo.Value.Date
                            );
                    }

                    break;
                case "حسب العميل":

                    if (cmbEntities.SelectedItem
                        == null)
                    {
                        dgvReports.DataSource =
                            null;

                        break;
                    }

                    int selectedCustomerID =
                        ((Entities.Customer)
                        cmbEntities.SelectedItem)
                        .CustomerID;

                    dgvReports.DataSource =
                        ReportsService
                        .GetSalesByCustomer(
                            selectedCustomerID);

                    break;
                case "حسب المنتج":

                    if (cmbEntities.SelectedItem
                        == null)
                    {
                        dgvReports.DataSource =
                            null;

                        break;
                    }

                    int selectedVariantID =
    ((Shared.DTOs.VariantGridDto)
    cmbEntities.SelectedItem)
    .VariantID;

                    dgvReports.DataSource =
                        ReportsService
                        .GetSalesByProduct(
                            selectedVariantID);

                    break;
                case "الأكثر مبيعاً":

                    dgvReports.DataSource =
                        ReportsService
                        .GetTopSellingProducts(

                            dtpDateFrom.CustomFormat
                            == " "
                            ? (DateTime?)null
                            : dtpDateFrom.Value.Date,

                            dtpDateTo.CustomFormat
                            == " "
                            ? (DateTime?)null
                            : dtpDateTo.Value.Date
                        );

                    break;
                case "الأقل مبيعاً":

                    dgvReports.DataSource =
                        ReportsService
                        .GetLeastSellingProducts(

                            dtpDateFrom.CustomFormat
                            == " "
                            ? (DateTime?)null
                            : dtpDateFrom.Value.Date,

                            dtpDateTo.CustomFormat
                            == " "
                            ? (DateTime?)null
                            : dtpDateTo.Value.Date
                        );

                    break;
                case "أرباح المبيعات":
                 
                    dgvReports.DataSource = ReportsService.GetInvoiceProfitByNumber(string.IsNullOrWhiteSpace(
                                txtSearch.Text)
                            ? null
                            : txtSearch.Text,
                    dtpDateFrom.CustomFormat == " " ? (DateTime?)null : dtpDateFrom.Value.Date,
                        dtpDateTo.CustomFormat == " " ? (DateTime?)null : dtpDateTo.Value.Date
                    ); if (dgvReports.Columns.Contains("SalesInvoiceID"))
                    {
                        dgvReports.Columns["SalesInvoiceID"].Visible = false;
                    }
                    break;
                case "الفواتير الملغاة":
                   

                    dgvReports.DataSource = ReportsService.GetCancelledInvoices(
                        dtpDateFrom.CustomFormat == " " ? (DateTime?)null : dtpDateFrom.Value.Date,
                        dtpDateTo.CustomFormat == " " ? (DateTime?)null : dtpDateTo.Value.Date
                    ); if (dgvReports.Columns.Contains("SalesInvoiceID"))
                    {
                        dgvReports.Columns["SalesInvoiceID"].Visible = false;
                    }
                    break;
                case "مرتجعات المبيعات":
                  
                    dgvReports.DataSource = ReportsService.GetSalesReturns(
                        dtpDateFrom.CustomFormat == " " ? (DateTime?)null : dtpDateFrom.Value.Date,
                        dtpDateTo.CustomFormat == " " ? (DateTime?)null : dtpDateTo.Value.Date
                    ); if (dgvReports.Columns.Contains("SalesReturnID"))
                    {
                        dgvReports.Columns["SalesReturnID"].Visible = false;
                    }
                    break;
                case "المشتريات اليومية":

                    dgvReports.DataSource =
                        ReportsService
                        .GetDailyPurchases(); if (dgvReports.Columns.Contains("PurchaseInvoiceID"))
                    {
                        dgvReports.Columns["PurchaseInvoiceID"].Visible = false;
                    }

                    break;
                case "المشتريات الأسبوعية":

                    dgvReports.DataSource =
                        ReportsService
                        .GetWeeklyPurchases();
                    if (dgvReports.Columns.Contains("PurchaseInvoiceID"))
                    {
                        dgvReports.Columns["PurchaseInvoiceID"].Visible = false;
                    }

                    break;
                case "المشتريات الشهرية":

                    dgvReports.DataSource =
                        ReportsService
                        .GetMonthlyPurchases();
                    if (dgvReports.Columns.Contains("PurchaseInvoiceID"))
                    {
                        dgvReports.Columns["PurchaseInvoiceID"].Visible = false;
                    }

                    break;
                case "المشتريات السنوية":

                    dgvReports.DataSource =
                        ReportsService
                        .GetYearlyPurchases();
                    if (dgvReports.Columns.Contains("PurchaseInvoiceID"))
                    {
                        dgvReports.Columns["PurchaseInvoiceID"].Visible = false;
                    }

                    break;
                case "حسب المورد":

                    if (cmbEntities.SelectedItem
                        == null)
                    {
                        dgvReports.DataSource =
                            null;

                        break;
                    }

                    int supplierID =
                        ((Entities.Supplier)
                        cmbEntities.SelectedItem)
                        .SupplierID;

                    dgvReports.DataSource =
                        ReportsService
                        .GetPurchasesBySupplier(

                            supplierID,

                            dtpDateFrom.CustomFormat
                            == " "
                            ? (DateTime?)null
                            : dtpDateFrom.Value.Date,

                            dtpDateTo.CustomFormat
                            == " "
                            ? (DateTime?)null
                            : dtpDateTo.Value.Date
                        );

                    break;
                case "مرتجعات المشتريات":

                    dgvReports.DataSource =
                        ReportsService
                        .GetPurchaseReturns(

                            dtpDateFrom.CustomFormat
                            == " "
                            ? (DateTime?)null
                            : dtpDateFrom.Value.Date,

                            dtpDateTo.CustomFormat
                            == " "
                            ? (DateTime?)null
                            : dtpDateTo.Value.Date
                        );

                    if (dgvReports.Columns
                        .Contains(
                        "PurchaseReturnID"))
                    {
                        dgvReports.Columns[
                            "PurchaseReturnID"]
                            .Visible = false;
                    }

                    break;
                case "الإيرادات":

                    dgvReports.DataSource =
                        ReportsService
                        .GetRevenues(

                            dtpDateFrom.CustomFormat
                            == " "
                            ? (DateTime?)null
                            : dtpDateFrom.Value.Date,

                            dtpDateTo.CustomFormat
                            == " "
                            ? (DateTime?)null
                            : dtpDateTo.Value.Date
                        );

                    break;
                case "المصروفات":

                    dgvReports.DataSource =
                        ReportsService
                        .GetExpensesReport(

                            dtpDateFrom.CustomFormat
                            == " "
                            ? (DateTime?)null
                            : dtpDateFrom.Value.Date,

                            dtpDateTo.CustomFormat
                            == " "
                            ? (DateTime?)null
                            : dtpDateTo.Value.Date
                        ); if (dgvReports.Columns
                        .Contains(
                        "ExpenseID"))
                    {
                        dgvReports.Columns[
                            "ExpenseID"]
                            .Visible = false;
                    }


                    break;
                case "الأرباح والخسائر":

                    dgvReports.DataSource =
                        ReportsService
                        .GetProfitAndLossSummary(

                            dtpDateFrom.CustomFormat
                            == " "
                            ? (DateTime?)null
                            : dtpDateFrom.Value.Date,

                            dtpDateTo.CustomFormat
                            == " "
                            ? (DateTime?)null
                            : dtpDateTo.Value.Date
                        );

                    break;
                case "تحليل الأرباح":

                    dgvReports.DataSource =
                        ReportsService
                        .GetProfitAnalysis(

                            dtpDateFrom.CustomFormat
                            == " "
                            ? (DateTime?)null
                            : dtpDateFrom.Value.Date,

                            dtpDateTo.CustomFormat
                            == " "
                            ? (DateTime?)null
                            : dtpDateTo.Value.Date
                        ); if (dgvReports.Columns.Contains("SalesInvoiceID"))
                    {
                        dgvReports.Columns["SalesInvoiceID"].Visible = false;
                    }

                    break;
                case "التدفق النقدي":

                    dgvReports.DataSource =
                        ReportsService
                        .GetCashFlowReport(

                            dtpDateFrom.CustomFormat
                            == " "
                            ? (DateTime?)null
                            : dtpDateFrom.Value.Date,

                            dtpDateTo.CustomFormat
                            == " "
                            ? (DateTime?)null
                            : dtpDateTo.Value.Date
                        );

                    break;
                case "كشف الصندوق":

                    if (cmbEntities.SelectedValue
                        == null)
                    {
                        dgvReports.DataSource =
                            null;

                        break;
                    }

                    int cashBoxID =
     ((Entities.CashBox)
     cmbEntities.SelectedItem)
     .CashBoxID;
                    dgvReports.DataSource =
                        ReportsService
                        .GetCashBoxStatement(

                            cashBoxID,

                            dtpDateFrom.CustomFormat
                            == " "
                            ? (DateTime?)null
                            : dtpDateFrom.Value.Date,

                            dtpDateTo.CustomFormat
                            == " "
                            ? (DateTime?)null
                            : dtpDateTo.Value.Date
                        );

                    break;
                case "الإغلاق اليومي":

                    if (dtpDateFrom.CustomFormat
                        == " ")
                    {
                        dgvReports.DataSource =
                            null;

                        break;
                    }

                    dgvReports.DataSource =
                        ReportsService
                        .GetDailyClosingReport(
                            dtpDateFrom.Value.Date
                        );

                    break;
                case "الإغلاق الشهري":

                    dgvReports.DataSource =
                        ReportsService
                        .GetMonthlyClosingReport(

                            dtpDateFrom.CustomFormat
                            == " "
                            ? (DateTime?)null
                            : dtpDateFrom.Value.Date,

                            dtpDateTo.CustomFormat
                            == " "
                            ? (DateTime?)null
                            : dtpDateTo.Value.Date
                        );

                    break;
                case "جميع المنتجات":
                    dgvReports.DataSource = ReportsService.GetAllProductsReport();
                    break;
                case "قليلة الكمية":
                    dgvReports.DataSource = ReportsService.GetLowStockProductsReport();
                    handelv(dgvReports);

                    break;
                case "المنتجات النافدة":
                    dgvReports.DataSource = ReportsService.GetOutOfStockProductsReport();
                    handelv(dgvReports);
                    
                    break;
                case "المنتجات الراكدة":
                    dgvReports.DataSource = ReportsService.GetSlowMovingProductsReport(
                        dtpDateFrom.CustomFormat == " " ? (DateTime?)null : dtpDateFrom.Value.Date,
                        dtpDateTo.CustomFormat == " " ? (DateTime?)null : dtpDateTo.Value.Date
                    );
                    break;
                case "حركة المنتج":

                    if (cmbEntities.SelectedItem
                        == null)
                    {
                        dgvReports.DataSource =
                            null;

                        break;
                    }

                    int variantID =
                        ((Shared.DTOs.VariantGridDto)
                        cmbEntities.SelectedItem)
                        .VariantID;

                    dgvReports.DataSource =
                        ReportsService
                        .GetProductMovement(

                            variantID,

                            dtpDateFrom.CustomFormat
                            == " "
                            ? (DateTime?)null
                            : dtpDateFrom.Value.Date,

                            dtpDateTo.CustomFormat
                            == " "
                            ? (DateTime?)null
                            : dtpDateTo.Value.Date
                        );

                    break;
                case "تكلفة المنتجات":

                    dgvReports.DataSource =
                        ReportsService
                        .GetProductCostReport();

                    break;
                case "حسب التصنيف":

                    dgvReports.DataSource =
                        ReportsService
                        .GetProductsByCategoryReport();

                    break;
                case "الوارد والصادر":

                    dgvReports.DataSource =
                        ReportsService
                        .GetStockInOutReport(

                            dtpDateFrom.CustomFormat
                            == " "
                            ? (DateTime?)null
                            : dtpDateFrom.Value.Date,

                            dtpDateTo.CustomFormat
                            == " "
                            ? (DateTime?)null
                            : dtpDateTo.Value.Date
                        );

                    break;
                case "تقييم المخزون":

                    dgvReports.DataSource =
                        ReportsService
                        .GetInventoryValuationReport();

                    break;
                case "المخزون الحالي":

                    dgvReports.DataSource =
                        ReportsService
                        .GetCurrentStockReport();

                    break;
                case "تعديل المخزون":

                    dgvReports.DataSource =
                        ReportsService
                        .GetStockAdjustmentReport(

                            dtpDateFrom.CustomFormat
                            == " "
                            ? (DateTime?)null
                            : dtpDateFrom.Value.Date,

                            dtpDateTo.CustomFormat
                            == " "
                            ? (DateTime?)null
                            : dtpDateTo.Value.Date
                        );

                    break;
                case "المخازن":

                    dgvReports.DataSource =
                        ReportsService
                        .GetWarehousesReport();

                    break;
                case "حركة المخزون":

                    dgvReports.DataSource =
                        ReportsService
                        .GetStockMovementReport(

                            dtpDateFrom.CustomFormat
                            == " "
                            ? (DateTime?)null
                            : dtpDateFrom.Value.Date,

                            dtpDateTo.CustomFormat
                            == " "
                            ? (DateTime?)null
                            : dtpDateTo.Value.Date
                        );

                    break;

            }
        }
        private void handelv(DataGridView d)
        {
            if (dgvReports.Columns
                       .Contains(
                       "VariantID"))
            {
                dgvReports.Columns[
                    "VariantID"]
                    .Visible = false;
            }

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadReportData();
        }

        private void dtpDateTo_ValueChanged(object sender, EventArgs e)
        {
            dtpDateTo.CustomFormat =
              "yyyy/MM/dd";
            LoadReportData();
        }

        private void dtpDateFrom_ValueChanged(object sender, EventArgs e)
        {
            dtpDateFrom.CustomFormat =
                "yyyy/MM/dd";
            LoadReportData();
        }
        private void SetupTopSuppliersColumns()
        {
            dgvReports.Columns.Clear();

            dgvReports.AutoGenerateColumns = false;

            // Hidden ID
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "SupplierID",
                DataPropertyName =
                "SupplierID",
                Visible = false
            });

            // اسم المورد
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "SupplierName",
                HeaderText =
                "اسم المورد",
                DataPropertyName =
                "SupplierName",
                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            // عدد الفواتير
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "InvoicesCount",
                HeaderText =
                "عدد الفواتير",
                DataPropertyName =
                "InvoicesCount",
                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            // إجمالي المشتريات
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "TotalPurchases",
                HeaderText =
                "إجمالي المشتريات",
                DataPropertyName =
                "TotalPurchases",
                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            // إجمالي المدفوع
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "TotalPaid",
                HeaderText =
                "إجمالي المدفوع",
                DataPropertyName =
                "TotalPaid",
                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            // المتبقي
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "RemainingAmount",
                HeaderText =
                "المتبقي",
                DataPropertyName =
                "RemainingAmount",
                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });
        }
        private void SetupSupplierPaymentsColumns()
        {
            dgvReports.Columns.Clear();

            dgvReports.AutoGenerateColumns = false;

            // Hidden ID
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "FinancialTransactionID",
                DataPropertyName = "FinancialTransactionID",
                Visible = false
            });

            // اسم المورد
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SupplierName",
                HeaderText = "اسم المورد",
                DataPropertyName = "SupplierName",
                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            // رقم الفاتورة
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "InvoiceNumber",
                HeaderText = "رقم الفاتورة",
                DataPropertyName = "InvoiceNumber",
                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            // تاريخ الدفع
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TransactionDate",
                HeaderText = "تاريخ الدفع",
                DataPropertyName = "TransactionDate",
                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "yyyy/MM/dd"
                }
            });

            // الدفعة الحالية
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CurrentPayment",
                HeaderText = "الدفعة الحالية",
                DataPropertyName = "CurrentPayment",
                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            // المتبقي
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "RemainingAmount",
                HeaderText = "المتبقي",
                DataPropertyName = "RemainingAmount",
                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            // إجمالي الفاتورة
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TotalAmount",
                HeaderText = "إجمالي الفاتورة",
                DataPropertyName = "TotalAmount",
                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            // إجمالي المدفوع
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "PaidAmount",
                HeaderText = "إجمالي المدفوع",
                DataPropertyName = "PaidAmount",
                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            // تاريخ الفاتورة
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "InvoiceDate",
                HeaderText = "تاريخ الفاتورة",
                DataPropertyName = "InvoiceDate",
                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "yyyy/MM/dd"
                }
            });
        }
        private void SetupCustomerPaymentsColumns()
        {
            dgvReports.Columns.Clear();

            dgvReports.AutoGenerateColumns = false;

            // Hidden ID
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "FinancialTransactionID",
                DataPropertyName =
                "FinancialTransactionID",
                Visible = false
            });

            // اسم العميل
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "CustomerName",
                HeaderText =
                "اسم العميل",

                DataPropertyName =
                "CustomerName",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            // تاريخ القبض
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "TransactionDate",
                HeaderText =
                "تاريخ القبض",

                DataPropertyName =
                "TransactionDate",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "yyyy/MM/dd"
                }
            });

            // مبلغ القبض
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "CurrentPayment",
                HeaderText =
                "مبلغ القبض",

                DataPropertyName =
                "CurrentPayment",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            // الملاحظات
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "Notes",
                HeaderText =
                "الملاحظات",

                DataPropertyName =
                "Notes",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            // الصندوق
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "CashBoxName",
                HeaderText =
                "الصندوق",

                DataPropertyName =
                "CashBoxName",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });
        }
        private void SetupSupplierStatementColumns()
        {
            dgvReports.Columns.Clear();

            dgvReports.AutoGenerateColumns = false;

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "MovementDate",
                HeaderText = "التاريخ",
                DataPropertyName =
                "MovementDate",
                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "yyyy/MM/dd"
                }
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "MovementType",
                HeaderText = "نوع الحركة",
                DataPropertyName =
                "MovementType",
                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "ReferenceNumber",
                HeaderText = "المرجع",
                DataPropertyName =
                "ReferenceNumber",
                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "Debit",
                HeaderText = "مدين",
                DataPropertyName =
                "Debit",
                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "Credit",
                HeaderText = "دائن",
                DataPropertyName =
                "Credit",
                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "Balance",
                HeaderText = "الرصيد",
                DataPropertyName =
                "Balance",
                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });
        }
        private void SetupDailySalesColumns()
        {
            dgvReports.Columns.Clear();

            dgvReports.AutoGenerateColumns = false;

            // Hidden ID
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "SalesInvoiceID",
                DataPropertyName =
                "SalesInvoiceID",
                Visible = false
            });

            // رقم الفاتورة
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "InvoiceNumber",
                HeaderText =
                "رقم الفاتورة",

                DataPropertyName =
                "InvoiceNumber",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            // العميل
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "CustomerName",
                HeaderText =
                "العميل",

                DataPropertyName =
                "CustomerName",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            // التاريخ
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "InvoiceDate",
                HeaderText =
                "التاريخ",

                DataPropertyName =
                "InvoiceDate",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "yyyy/MM/dd"
                }
            });

            // نوع الدفع
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "PaymentType",
                HeaderText =
                "نوع الدفع",

                DataPropertyName =
                "PaymentType",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            // عدد الأصناف
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "ItemsCount",
                HeaderText =
                "عدد الأصناف",

                DataPropertyName =
                "ItemsCount",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            // قبل الخصم
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "TotalBeforeDiscount",
                HeaderText =
                "الإجمالي",

                DataPropertyName =
                "TotalBeforeDiscount",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            // الخصم
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "DiscountAmount",
                HeaderText =
                "الخصم",

                DataPropertyName =
                "DiscountAmount",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            // الصافي
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "NetAmount",
                HeaderText =
                "الصافي",

                DataPropertyName =
                "NetAmount",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            // المستخدم
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "CreatedBy",
                HeaderText =
                "المستخدم",

                DataPropertyName =
                "CreatedBy",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });
        }
        private void cmbEntities_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbReportFilter.Text
        == "كشف الصندوق")
            {
                bool isDebtBox = false;

                if (cmbEntities.SelectedItem
                    is Entities.CashBox cashBox)
                {
                    isDebtBox =
                        cashBox.CashBoxID == 0;
                }
             

                SetupCashBoxColumns(
                    isDebtBox
                );
            }
            LoadReportData();

        }
        private void SetupSalesByProductColumns()
        {
            dgvReports.Columns.Clear();

            dgvReports.AutoGenerateColumns =
                false;

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "InvoiceNumber",
                HeaderText =
                "رقم الفاتورة",

                DataPropertyName =
                "InvoiceNumber",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "InvoiceDate",
                HeaderText =
                "التاريخ",

                DataPropertyName =
                "InvoiceDate",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "yyyy/MM/dd"
                }
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "CustomerName",
                HeaderText =
                "العميل",

                DataPropertyName =
                "CustomerName",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "Quantity",
                HeaderText =
                "الكمية",

                DataPropertyName =
                "Quantity",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "UnitPrice",
                HeaderText =
                "سعر البيع",

                DataPropertyName =
                "UnitPrice",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "TotalPrice",
                HeaderText =
                "الإجمالي",

                DataPropertyName =
                "TotalPrice",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });
        }
        private void SetupTopSellingProductsColumns()
        {
            dgvReports.Columns.Clear();

            dgvReports.AutoGenerateColumns =
                false;

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "ProductName",
                HeaderText =
                "المنتج",

                DataPropertyName =
                "ProductName",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "TotalSoldQuantity",
                HeaderText =
                "الكمية المباعة",

                DataPropertyName =
                "TotalSoldQuantity",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            }); dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "UnitName",
                HeaderText = "الوحدة",
                DataPropertyName = "UnitName",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "SalesCount",
                HeaderText =
                "مرات البيع",

                DataPropertyName =
                "SalesCount",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "TotalRevenue",
                HeaderText =
                "الإيراد",

                DataPropertyName =
                "TotalRevenue",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });
        }
        private void SetupLeastSellingProductsColumns()
        {
            dgvReports.Columns.Clear();

            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "VariantID",
                HeaderText = "رقم المنتج",
                DataPropertyName = "VariantID",
                Visible = false
            });

            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ProductName",
                HeaderText = "اسم المنتج",
                DataPropertyName = "ProductName",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "UnitName",
                HeaderText = "الوحدة",
                DataPropertyName = "UnitName",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TotalSoldQuantity",
                HeaderText = "الكمية المباعة",
                DataPropertyName = "TotalSoldQuantity"
            });

            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SalesCount",
                HeaderText = "عدد الفواتير",
                DataPropertyName = "SalesCount"
            });

            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TotalRevenue",
                HeaderText = "إجمالي الإيراد",
                DataPropertyName = "TotalRevenue"
            });
        }
        private void SetupCancelledInvoicesColumns()
        {
            dgvReports.Columns.Clear();
            dgvReports.AutoGenerateColumns = false;
            // ID مخفي
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SalesInvoiceID",
                DataPropertyName = "SalesInvoiceID",
                Visible = false
            });

            // رقم الفاتورة
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "InvoiceNumber",
                HeaderText = "رقم الفاتورة",
                DataPropertyName = "InvoiceNumber",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            // العميل
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CustomerName",
                HeaderText = "العميل",
                DataPropertyName = "CustomerName",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            // تاريخ الفاتورة
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "InvoiceDate",
                HeaderText = "تاريخ الفاتورة",
                DataPropertyName = "InvoiceDate",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy/MM/dd" }
            });

            // إجمالي الفاتورة
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TotalAmount",
                HeaderText = "الإجمالي",
                DataPropertyName = "TotalAmount",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
            });

            // المستخدم الذي ألغى الفاتورة
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CancelledBy",
                HeaderText = "المستخدم",
                DataPropertyName = "CancelledBy",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
        }
        private void SetupInvoiceProfitColumns()
        {
            dgvReports.Columns.Clear();
            dgvReports.AutoGenerateColumns = false;


            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SalesInvoiceID",
                DataPropertyName = "SalesInvoiceID",
                Visible = false,
            });

            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "InvoiceNumber",
                HeaderText = "رقم الفاتورة",
                DataPropertyName = "InvoiceNumber",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "InvoiceDate",
                HeaderText = "تاريخ الفاتورة",
                DataPropertyName = "InvoiceDate",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy/MM/dd" }
            });

            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TotalOriginalItems",
                HeaderText = "إجمالي الأصناف الأصلية",
                DataPropertyName = "TotalOriginalItems",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TotalReturnedItems",
                HeaderText = "إجمالي المرتجعات",
                DataPropertyName = "TotalReturnedItems",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TotalGoodReturns",
                HeaderText = "المرتجعات السليمة",
                DataPropertyName = "TotalGoodReturns",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TotalDamagedReturns",
                HeaderText = "المرتجعات التالفة",
                DataPropertyName = "TotalDamagedReturns",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "GrossSalesAfterReturn",
                HeaderText = "إجمالي المبيعات بعد المرتجعات",
                DataPropertyName = "GrossSalesAfterReturn",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
            });

            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TotalCostAfterReturn",
                HeaderText = "إجمالي التكلفة بعد المرتجعات",
                DataPropertyName = "TotalCostAfterReturn",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
            });

            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "InvoiceDiscountAmount",
                HeaderText = "خصم الفاتورة",
                DataPropertyName = "InvoiceDiscountAmount",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
            });

            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "NetRevenue",
                HeaderText = "صافي الإيراد",
                DataPropertyName = "NetRevenue",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
            });

            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "NetProfit",
                HeaderText = "صافي الربح",
                DataPropertyName = "NetProfit",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
            });
        }
        private void SetupSalesReturnsColumns()
        {
            dgvReports.Columns.Clear();

            // ID مخفي
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SalesReturnID",
                DataPropertyName = "SalesReturnID",
                Visible = false
            });

            // رقم الفاتورة الأصلية
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "InvoiceNumber",
                HeaderText = "رقم الفاتورة الأصلية",
                DataPropertyName = "InvoiceNumber",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            // العميل
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CustomerName",
                HeaderText = "العميل",
                DataPropertyName = "CustomerName",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            // تاريخ المرتجع
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ReturnDate",
                HeaderText = "تاريخ المرتجع",
                DataPropertyName = "ReturnDate",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy/MM/dd" }
            });

            // إجمالي المرتجع
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TotalReturnAmount",
                HeaderText = "إجمالي المرتجع",
                DataPropertyName = "TotalReturnAmount",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
            });

            // المستخدم الذي سجل المرتجع
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CreatedBy",
                HeaderText = "المستخدم",
                DataPropertyName = "CreatedBy",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
        }
        private void SetupDailyPurchasesColumns()
        {
            dgvReports.Columns.Clear();

            dgvReports.AutoGenerateColumns =
                false;

            // Hidden ID
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "PurchaseInvoiceID",
                DataPropertyName =
                "PurchaseInvoiceID",
                Visible = false
            });

            // رقم الفاتورة
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "InvoiceNumber",
                HeaderText =
                "رقم الفاتورة",

                DataPropertyName =
                "InvoiceNumber",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            // المورد
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "SupplierName",
                HeaderText =
                "المورد",

                DataPropertyName =
                "SupplierName",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            // التاريخ
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "InvoiceDate",
                HeaderText =
                "التاريخ",

                DataPropertyName =
                "InvoiceDate",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "yyyy/MM/dd"
                }
            });

            // نوع الدفع
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "PaymentType",
                HeaderText =
                "نوع الدفع",

                DataPropertyName =
                "PaymentType",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            // عدد الأصناف
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "ItemsCount",
                HeaderText =
                "عدد الأصناف",

                DataPropertyName =
                "ItemsCount",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            // الإجمالي
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "TotalAmount",
                HeaderText =
                "الإجمالي",

                DataPropertyName =
                "TotalAmount",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            // المدفوع
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "PaidAmount",
                HeaderText =
                "المدفوع",

                DataPropertyName =
                "PaidAmount",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            // المتبقي
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "RemainingAmount",
                HeaderText =
                "المتبقي",

                DataPropertyName =
                "RemainingAmount",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            // المستخدم
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "CreatedBy",
                HeaderText =
                "المستخدم",

                DataPropertyName =
                "CreatedBy",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });
        }
        private void SetupPurchaseReturnsColumns()
        {
            dgvReports.Columns.Clear();

            dgvReports.AutoGenerateColumns =
                false;

            // ID مخفي
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "PurchaseReturnID",
                DataPropertyName =
                "PurchaseReturnID",
                Visible = false
            });

            // رقم الفاتورة الأصلية
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "InvoiceNumber",
                HeaderText =
                "رقم الفاتورة الأصلية",

                DataPropertyName =
                "InvoiceNumber",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            // المورد
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "SupplierName",
                HeaderText =
                "المورد",

                DataPropertyName =
                "SupplierName",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            // تاريخ المرتجع
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "ReturnDate",
                HeaderText =
                "تاريخ المرتجع",

                DataPropertyName =
                "ReturnDate",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "yyyy/MM/dd"
                }
            });

            // إجمالي المرتجع
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "TotalReturnAmount",
                HeaderText =
                "إجمالي المرتجع",

                DataPropertyName =
                "TotalReturnAmount",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            // المستخدم
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "CreatedBy",
                HeaderText =
                "المستخدم",

                DataPropertyName =
                "CreatedBy",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });
        }
        private void SetupRevenuesColumns()
        {
            dgvReports.Columns.Clear();

            dgvReports.AutoGenerateColumns =
                false;

            // ID مخفي
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "SalesInvoiceID",
                DataPropertyName =
                "SalesInvoiceID",
                Visible = false
            });

            // رقم الفاتورة
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "InvoiceNumber",
                HeaderText =
                "رقم الفاتورة",

                DataPropertyName =
                "InvoiceNumber",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            // الزبون
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "CustomerName",
                HeaderText =
                "الزبون",

                DataPropertyName =
                "CustomerName",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            // التاريخ
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "InvoiceDate",
                HeaderText =
                "التاريخ",

                DataPropertyName =
                "InvoiceDate",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "yyyy/MM/dd"
                }
            });

            // نوع الدفع
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "PaymentType",
                HeaderText =
                "نوع الدفع",

                DataPropertyName =
                "PaymentType",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            // السعر قبل الخصومات
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "GrossAmount",
                HeaderText =
                "الإجمالي قبل الخصم",

                DataPropertyName =
                "GrossAmount",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            // خصم المنتجات
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "ItemDiscountAmount",
                HeaderText =
                "خصم المنتجات",

                DataPropertyName =
                "ItemDiscountAmount",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            // خصم الفاتورة
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "InvoiceDiscountAmount",
                HeaderText =
                "خصم الفاتورة",

                DataPropertyName =
                "InvoiceDiscountAmount",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            // إجمالي الخصومات
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "TotalDiscountAmount",
                HeaderText =
                "إجمالي الخصومات",

                DataPropertyName =
                "TotalDiscountAmount",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            // الصافي النهائي
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "NetRevenue",
                HeaderText =
                "صافي البيع",

                DataPropertyName =
                "NetRevenue",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            // حالة الدفع
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "PaymentStatus",
                HeaderText =
                "الحالة",

                DataPropertyName =
                "PaymentStatus",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            // المستخدم
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "CreatedBy",
                HeaderText =
                "المستخدم",

                DataPropertyName =
                "CreatedBy",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });
        }
        private void SetupExpensesColumns()
        {
            dgvReports.Columns.Clear();

            dgvReports.AutoGenerateColumns =
                false;

            // ID مخفي
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "ExpenseID",
                DataPropertyName =
                "ExpenseID",

                Visible = false
            });

            // التاريخ
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "ExpenseDate",
                HeaderText =
                "التاريخ",

                DataPropertyName =
                "ExpenseDate",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "yyyy/MM/dd"
                }
            });

            // نوع المصروف
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "ExpenseType",
                HeaderText =
                "نوع المصروف",

                DataPropertyName =
                "ExpenseType",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            // المبلغ
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "Amount",
                HeaderText =
                "المبلغ",

                DataPropertyName =
                "Amount",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            // الملاحظات
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "Notes",
                HeaderText =
                "الملاحظات",

                DataPropertyName =
                "Notes",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            // المستخدم
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "CreatedBy",
                HeaderText =
                "المستخدم",

                DataPropertyName =
                "CreatedBy",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });
        }
        private void SetupProfitAndLossColumns()
        {
            dgvReports.Columns.Clear();

            dgvReports.AutoGenerateColumns =
                false;

            // البيان
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "StatementName",

                HeaderText =
                "البيان",

                DataPropertyName =
                "StatementName",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            // القيمة
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "Amount",

                HeaderText =
                "القيمة",

                DataPropertyName =
                "Amount",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });
        }
        private void SetupProfitAnalysisColumns()
        {
            dgvReports.Columns.Clear();

            dgvReports.AutoGenerateColumns =
                false;

            // ID مخفي
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "SalesInvoiceID",
                DataPropertyName =
                "SalesInvoiceID",

                Visible = false
            });

            // رقم الفاتورة
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "InvoiceNumber",
                HeaderText =
                "رقم الفاتورة",

                DataPropertyName =
                "InvoiceNumber",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            // الزبون
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "CustomerName",
                HeaderText =
                "الزبون",

                DataPropertyName =
                "CustomerName",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            // التاريخ
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "InvoiceDate",
                HeaderText =
                "التاريخ",

                DataPropertyName =
                "InvoiceDate",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "yyyy/MM/dd"
                }
            });

            // نوع الدفع
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "PaymentType",
                HeaderText =
                "نوع الدفع",

                DataPropertyName =
                "PaymentType",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            // قبل الخصومات
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "GrossAmount",
                HeaderText =
                "قبل الخصومات",

                DataPropertyName =
                "GrossAmount",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            // خصم المنتجات
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "ItemDiscountAmount",
                HeaderText =
                "خصم المنتجات",

                DataPropertyName =
                "ItemDiscountAmount",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            // خصم الفاتورة
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "InvoiceDiscountAmount",
                HeaderText =
                "خصم الفاتورة",

                DataPropertyName =
                "InvoiceDiscountAmount",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            // إجمالي الخصومات
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "TotalDiscountAmount",
                HeaderText =
                "إجمالي الخصومات",

                DataPropertyName =
                "TotalDiscountAmount",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            // صافي البيع
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "NetRevenue",
                HeaderText =
                "صافي البيع",

                DataPropertyName =
                "NetRevenue",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            // التكلفة
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "COGS",
                HeaderText =
                "التكلفة",

                DataPropertyName =
                "COGS",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            // الربح
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "Profit",
                HeaderText =
                "الربح",

                DataPropertyName =
                "Profit",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            // هامش الربح
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "ProfitMargin",
                HeaderText =
                "هامش الربح %",

                DataPropertyName =
                "ProfitMargin",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            // الحالة
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "ProfitStatus",
                HeaderText =
                "الحالة",

                DataPropertyName =
                "ProfitStatus",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            // المستخدم
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "CreatedBy",
                HeaderText =
                "المستخدم",

                DataPropertyName =
                "CreatedBy",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });
        }
        private void SetupCashFlowColumns()
        {
            dgvReports.Columns.Clear();

            dgvReports.AutoGenerateColumns =
                false;

            // ID مخفي
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "FinancialTransactionID",

                DataPropertyName =
                "FinancialTransactionID",

                Visible = false
            });

            // التاريخ
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "TransactionDate",

                HeaderText =
                "التاريخ",

                DataPropertyName =
                "TransactionDate",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "yyyy/MM/dd HH:mm"
                }
            });

            // نوع الحركة
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "TransactionType",

                HeaderText =
                "نوع الحركة",

                DataPropertyName =
                "TransactionType",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            // دخل
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "CashIn",

                HeaderText =
                "دخل",

                DataPropertyName =
                "CashIn",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            // خرج
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "CashOut",

                HeaderText =
                "خرج",

                DataPropertyName =
                "CashOut",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            // صافي الحركة
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "NetAmount",

                HeaderText =
                "صافي الحركة",

                DataPropertyName =
                "NetAmount",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            // الرصيد الجاري
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "RunningBalance",

                HeaderText =
                "الرصيد الجاري",

                DataPropertyName =
                "RunningBalance",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            // المرجع
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "ReferenceText",

                HeaderText =
                "المرجع",

                DataPropertyName =
                "ReferenceText",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            // الملاحظات
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "Notes",

                HeaderText =
                "الملاحظات",

                DataPropertyName =
                "Notes",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            // المستخدم
            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "CreatedBy",

                HeaderText =
                "المستخدم",

                DataPropertyName =
                "CreatedBy",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });
        }
        private void SetupCashBoxColumns(
    bool isDebtBox)
        {
            dgvReports.Columns.Clear();

            dgvReports.AutoGenerateColumns =
                false;

            if (!isDebtBox)
            {
                // =====================
                // CASH BOX
                // =====================

                dgvReports.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name =
                    "TransactionDate",

                    HeaderText =
                    "التاريخ",

                    DataPropertyName =
                    "TransactionDate",

                    AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.Fill,

                    DefaultCellStyle =
                    new DataGridViewCellStyle
                    {
                        Format =
                        "yyyy/MM/dd HH:mm"
                    }
                });

                dgvReports.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name =
                    "TransactionType",

                    HeaderText =
                    "نوع الحركة",

                    DataPropertyName =
                    "TransactionType",

                    AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.Fill
                });

                dgvReports.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name =
                    "CashIn",

                    HeaderText =
                    "دخل",

                    DataPropertyName =
                    "CashIn",

                    AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.Fill,

                    DefaultCellStyle =
                    new DataGridViewCellStyle
                    {
                        Format = "N2"
                    }
                });

                dgvReports.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name =
                    "CashOut",

                    HeaderText =
                    "خرج",

                    DataPropertyName =
                    "CashOut",

                    AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.Fill,

                    DefaultCellStyle =
                    new DataGridViewCellStyle
                    {
                        Format = "N2"
                    }
                });

                dgvReports.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name =
                    "RunningBalance",

                    HeaderText =
                    "الرصيد بعد الحركة",

                    DataPropertyName =
                    "RunningBalance",

                    AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.Fill,

                    DefaultCellStyle =
                    new DataGridViewCellStyle
                    {
                        Format = "N2"
                    }
                });

                dgvReports.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name =
                    "ReferenceText",

                    HeaderText =
                    "المرجع",

                    DataPropertyName =
                    "ReferenceText",

                    AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.Fill
                });

                dgvReports.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name =
                    "Notes",

                    HeaderText =
                    "الملاحظات",

                    DataPropertyName =
                    "Notes",

                    AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.Fill
                });

                dgvReports.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name =
                    "CreatedBy",

                    HeaderText =
                    "المستخدم",

                    DataPropertyName =
                    "CreatedBy",

                    AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.Fill
                });
            }
            else
            {
                // =====================
                // DEBT BOX
                // =====================

                dgvReports.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name =
                    "TransactionDate",

                    HeaderText =
                    "التاريخ",

                    DataPropertyName =
                    "TransactionDate",

                    AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.Fill,

                    DefaultCellStyle =
                    new DataGridViewCellStyle
                    {
                        Format =
                        "yyyy/MM/dd HH:mm"
                    }
                });

                dgvReports.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name =
                    "TransactionType",

                    HeaderText =
                    "الحركة",

                    DataPropertyName =
                    "TransactionType",

                    AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.Fill
                });

                dgvReports.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name =
                    "CustomerName",

                    HeaderText =
                    "الزبون",

                    DataPropertyName =
                    "CustomerName",

                    AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.Fill
                });

                dgvReports.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name =
                    "DebitAmount",

                    HeaderText =
                    "مدين",

                    DataPropertyName =
                    "DebitAmount",

                    AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.Fill,

                    DefaultCellStyle =
                    new DataGridViewCellStyle
                    {
                        Format = "N2"
                    }
                });

                dgvReports.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name =
                    "CreditAmount",

                    HeaderText =
                    "دائن",

                    DataPropertyName =
                    "CreditAmount",

                    AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.Fill,

                    DefaultCellStyle =
                    new DataGridViewCellStyle
                    {
                        Format = "N2"
                    }
                });

                dgvReports.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name =
                    "RunningBalance",

                    HeaderText =
                    "الرصيد المتبقي",

                    DataPropertyName =
                    "RunningBalance",

                    AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.Fill,

                    DefaultCellStyle =
                    new DataGridViewCellStyle
                    {
                        Format = "N2"
                    }
                });

                dgvReports.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name =
                    "ReferenceText",

                    HeaderText =
                    "المرجع",

                    DataPropertyName =
                    "ReferenceText",

                    AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.Fill
                });
            }
        }
        private void SetupDailyClosingColumns()
        {
            dgvReports.Columns.Clear();

            dgvReports.AutoGenerateColumns =
                false;

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "ReportDate",
                HeaderText = "التاريخ",
                DataPropertyName =
                "ReportDate",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "yyyy/MM/dd"
                }
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "CashBoxName",
                HeaderText = "الصندوق",
                DataPropertyName =
                "CashBoxName",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "OpeningBalance",
                HeaderText = "الرصيد الافتتاحي",
                DataPropertyName =
                "OpeningBalance",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "TotalCashIn",
                HeaderText = "إجمالي الداخل",
                DataPropertyName =
                "TotalCashIn",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "TotalCashOut",
                HeaderText = "إجمالي الخارج",
                DataPropertyName =
                "TotalCashOut",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "NetMovement",
                HeaderText = "صافي الحركة",
                DataPropertyName =
                "NetMovement",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "ClosingBalance",
                HeaderText = "الرصيد الختامي",
                DataPropertyName =
                "ClosingBalance",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });
        }
        private void SetupMonthlyClosingColumns()
        {
            dgvReports.Columns.Clear();

            dgvReports.AutoGenerateColumns =
                false;

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "ReportDate",
                HeaderText = "التاريخ",
                DataPropertyName =
                "ReportDate",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "yyyy/MM/dd"
                }
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "CashBoxName",
                HeaderText = "الصندوق",
                DataPropertyName =
                "CashBoxName",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "OpeningBalance",
                HeaderText =
                "الرصيد الافتتاحي",

                DataPropertyName =
                "OpeningBalance",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "TotalCashIn",
                HeaderText =
                "إجمالي الداخل",

                DataPropertyName =
                "TotalCashIn",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "TotalCashOut",
                HeaderText =
                "إجمالي الخارج",

                DataPropertyName =
                "TotalCashOut",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "NetMovement",
                HeaderText =
                "صافي الحركة",

                DataPropertyName =
                "NetMovement",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "ClosingBalance",
                HeaderText =
                "الرصيد الختامي",

                DataPropertyName =
                "ClosingBalance",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });
        }
        private void SetupAllProductsColumns()
        {
            dgvReports.Columns.Clear();
            dgvReports.AutoGenerateColumns = false;

            // ID مخفي
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "VariantID",
                DataPropertyName = "VariantID",
                Visible = false
            });

            // 1. الباركود (كبرنا حجم الخلية بـ 4 مرات وصارت راهية وعريضة)
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Barcode",
                HeaderText = "الباركود",
                DataPropertyName = "Barcode",
                Width = 160, // 👈 انطيناه عرض ثابت وراهي جداً ليظهر الباركود بشكل كبير ومريح
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            // 2. اسم المنتج الكامل (ياخذ كل مساحة الشاشة الباقية)
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "FullProductName",
                HeaderText = "اسم المنتج / البديل",
                DataPropertyName = "FullProductName",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, // 👈 يملي باقي الشاشة
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleLeft }
            });

            // 3. التصنيف (ملموم)
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CategoryName",
                HeaderText = "التصنيف",
                DataPropertyName = "CategoryName",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            // 4. سعر الشراء الافتراضي
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "PurchasePrice",
                HeaderText = "سعر الشراء",
                DataPropertyName = "PurchasePrice",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            // 5. سعر البيع الافتراضي
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SalePrice",
                HeaderText = "سعر البيع",
                DataPropertyName = "SalePrice",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            // 6. الحالة
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "StatusText",
                HeaderText = "الحالة",
                DataPropertyName = "StatusText",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
        }
        private void SetupLowStockColumns()
        {
            dgvReports.Columns.Clear();
            dgvReports.AutoGenerateColumns = false;

            // ID مخفي
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "VariantID",
                DataPropertyName = "VariantID",
                Visible = false
            });

            // 1. الباركود (العرض عريض بـ 160 بكسل حتى ترتاح العين)
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Barcode",
                HeaderText = "الباركود",
                DataPropertyName = "Barcode",
                Width = 160,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            // 2. اسم المنتج الكامل (ياخذ باقي مساحة الشاشة بالكامل)
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "FullProductName",
                HeaderText = "اسم المنتج / البديل",
                DataPropertyName = "FullProductName",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleLeft }
            });

            // 3. التصنيف
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CategoryName",
                HeaderText = "التصنيف",
                DataPropertyName = "CategoryName",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            // 4. الكمية المتبقية (بلون برتقالي تحذيري لأنها قليلة)
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TotalQuantity",
                HeaderText = "الكمية المتبقية",
                DataPropertyName = "TotalQuantity",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter, ForeColor = System.Drawing.Color.DarkOrange, Font = new System.Drawing.Font(dgvReports.Font, System.Drawing.FontStyle.Bold) }
            });

            // 5. الوحدة
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "UnitName",
                HeaderText = "الوحدة",
                DataPropertyName = "UnitName",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            // 6. حد الإنذار (اللي ثبتناه 3)
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ReorderLevel",
                HeaderText = "حد الإنذار",
                DataPropertyName = "ReorderLevel",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
        }
        private void SetupOutOfStockColumns()
        {
            dgvReports.Columns.Clear();
            dgvReports.AutoGenerateColumns = false;

            // ID مخفي
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "VariantID",
                DataPropertyName = "VariantID",
                Visible = false
            });

            // 1. الباركود (العرض عريض بـ 160 بكسل تماشياً مع التصميم)
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Barcode",
                HeaderText = "الباركود",
                DataPropertyName = "Barcode",
                Width = 160,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            // 2. اسم المنتج الكامل (ياخذ باقي مساحة الشاشة بالكامل)
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "FullProductName",
                HeaderText = "اسم المنتج / البديل",
                DataPropertyName = "FullProductName",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleLeft }
            });

            // 3. التصنيف
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CategoryName",
                HeaderText = "التصنيف",
                DataPropertyName = "CategoryName",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            // 4. الكمية الحالية (بما أنها صفر، منطيها لون أحمر خطر وخط عريض Bold)
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TotalQuantity",
                HeaderText = "الكمية الحالية",
                DataPropertyName = "TotalQuantity",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter, ForeColor = System.Drawing.Color.Red, Font = new System.Drawing.Font(dgvReports.Font, System.Drawing.FontStyle.Bold) }
            });

            // 5. الوحدة
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "UnitName",
                HeaderText = "الوحدة",
                DataPropertyName = "UnitName",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
        }
        private void SetupSlowMovingProductsColumns()
        {
            dgvReports.Columns.Clear();
            dgvReports.AutoGenerateColumns = false;

            // 1. اسم المنتج الراكد (ياخذ الـ Fill الكامل للشاشة ليتناسق التصميم)
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ProductName",
                HeaderText = "اسم المنتج الراكد",
                DataPropertyName = "ProductName",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, // 👈 يفرش بباقي الواجهة
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleLeft }
            });

            // 2. الوحدة
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "UnitName",
                HeaderText = "الوحدة",
                DataPropertyName = "UnitName",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            // 3. الكمية الراكدة المتوفرة حالياً بالمخزن (بلون أزرق مريح وخط Bold)
            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TotalSoldQuantity", // يربط مع الحقل القادم من الستور الجديد
                HeaderText = "الكمية المتوفرة بالمخزن",
                DataPropertyName = "TotalSoldQuantity",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter, ForeColor = System.Drawing.Color.Blue, Font = new System.Drawing.Font(dgvReports.Font, System.Drawing.FontStyle.Bold) }
            });
        }
        private void SetupProductMovementColumns()
        {
            dgvReports.Columns.Clear();

            dgvReports.AutoGenerateColumns =
                false;

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "MovementDate",
                HeaderText = "التاريخ",
                DataPropertyName =
                "MovementDate",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "yyyy/MM/dd"
                }
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "MovementType",
                HeaderText = "نوع الحركة",
                DataPropertyName =
                "MovementType",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "ReferenceType",
                HeaderText = "نوع المرجع",
                DataPropertyName =
                "ReferenceType",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "ReferenceID",
                HeaderText = "رقم المرجع",
                DataPropertyName =
                "ReferenceID",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "QtyIn",
                HeaderText = "داخل",
                DataPropertyName =
                "QtyIn",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "QtyOut",
                HeaderText = "خارج",
                DataPropertyName =
                "QtyOut",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "RunningBalance",
                HeaderText = "الرصيد",
                DataPropertyName =
                "RunningBalance",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "UnitName",
                HeaderText = "الوحدة",
                DataPropertyName =
                "UnitName",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });
        }
        private void SetupProductCostColumns()
        {
            dgvReports.Columns.Clear();

            dgvReports.AutoGenerateColumns =
                false;

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "VariantID",
                DataPropertyName =
                "VariantID",

                Visible = false
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "ProductName",
                HeaderText =
                "المنتج",

                DataPropertyName =
                "ProductName",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "UnitName",
                HeaderText =
                "الوحدة",

                DataPropertyName =
                "UnitName",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "Quantity",
                HeaderText =
                "الكمية الحالية",

                DataPropertyName =
                "Quantity",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "UnitCost",
                HeaderText =
                "تكلفة الوحدة",

                DataPropertyName =
                "UnitCost",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "TotalCost",
                HeaderText =
                "إجمالي التكلفة",

                DataPropertyName =
                "TotalCost",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });
        }
        private void SetupProductsByCategoryColumns()
        {
            dgvReports.Columns.Clear();

            dgvReports.AutoGenerateColumns =
                false;

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "CategoryID",
                DataPropertyName =
                "CategoryID",

                Visible = false
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "CategoryName",
                HeaderText =
                "التصنيف",

                DataPropertyName =
                "CategoryName",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "ProductCount",
                HeaderText =
                "عدد الأصناف",

                DataPropertyName =
                "ProductCount",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "TotalQuantity",
                HeaderText =
                "إجمالي الكمية",

                DataPropertyName =
                "TotalQuantity",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "TotalInventoryCost",
                HeaderText =
                "قيمة المخزون",

                DataPropertyName =
                "TotalInventoryCost",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });
        }
        private void SetupStockInOutColumns()
        {
            dgvReports.Columns.Clear();

            dgvReports.AutoGenerateColumns =
                false;

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "VariantID",
                DataPropertyName =
                "VariantID",

                Visible = false
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "ProductName",
                HeaderText =
                "المنتج",

                DataPropertyName =
                "ProductName",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "UnitName",
                HeaderText =
                "الوحدة",

                DataPropertyName =
                "UnitName",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "TotalIn",
                HeaderText =
                "الوارد",

                DataPropertyName =
                "TotalIn",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "TotalOut",
                HeaderText =
                "الصادر",

                DataPropertyName =
                "TotalOut",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "NetQuantity",
                HeaderText =
                "الصافي",

                DataPropertyName =
                "NetQuantity",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });
        }
        private void SetupInventoryValuationColumns()
        {
            dgvReports.Columns.Clear();

            dgvReports.AutoGenerateColumns =
                false;

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "WarehouseID",
                DataPropertyName =
                "WarehouseID",

                Visible = false
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "WarehouseName",
                HeaderText =
                "المخزن",

                DataPropertyName =
                "WarehouseName",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "ProductCount",
                HeaderText =
                "عدد الأصناف",

                DataPropertyName =
                "ProductCount",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "TotalQuantity",
                HeaderText =
                "إجمالي الكمية",

                DataPropertyName =
                "TotalQuantity",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "InventoryValue",
                HeaderText =
                "قيمة المخزون",

                DataPropertyName =
                "InventoryValue",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });
        }
        private void SetupCurrentStockColumns()
        {
            dgvReports.Columns.Clear();

            dgvReports.AutoGenerateColumns =
                false;

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "VariantID",
                DataPropertyName =
                "VariantID",

                Visible = false
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "ProductName",
                HeaderText =
                "المنتج",

                DataPropertyName =
                "ProductName",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "UnitName",
                HeaderText =
                "الوحدة",

                DataPropertyName =
                "UnitName",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "WarehouseName",
                HeaderText =
                "المخزن",

                DataPropertyName =
                "WarehouseName",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "Quantity",
                HeaderText =
                "الكمية الحالية",

                DataPropertyName =
                "Quantity",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "UnitCost",
                HeaderText =
                "تكلفة الوحدة",

                DataPropertyName =
                "UnitCost",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "TotalCost",
                HeaderText =
                "قيمة المخزون",

                DataPropertyName =
                "TotalCost",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });
        }
        private void SetupStockAdjustmentColumns()
        {
            dgvReports.Columns.Clear();

            dgvReports.AutoGenerateColumns =
                false;

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "AdjustmentDate",
                HeaderText =
                "التاريخ",

                DataPropertyName =
                "AdjustmentDate",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "yyyy/MM/dd"
                }
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "ProductName",
                HeaderText =
                "المنتج",

                DataPropertyName =
                "ProductName",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "UnitName",
                HeaderText =
                "الوحدة",

                DataPropertyName =
                "UnitName",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "WarehouseName",
                HeaderText =
                "المخزن",

                DataPropertyName =
                "WarehouseName",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "AdjustmentType",
                HeaderText =
                "نوع التعديل",

                DataPropertyName =
                "AdjustmentType",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "Quantity",
                HeaderText =
                "الكمية",

                DataPropertyName =
                "Quantity",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "Notes",
                HeaderText =
                "الملاحظات",

                DataPropertyName =
                "Notes",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });
        }
        private void SetupWarehousesColumns()
        {
            dgvReports.Columns.Clear();

            dgvReports.AutoGenerateColumns =
                false;

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "WarehouseID",
                DataPropertyName =
                "WarehouseID",

                Visible = false
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "WarehouseName",
                HeaderText =
                "المخزن",

                DataPropertyName =
                "WarehouseName",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "Location",
                HeaderText =
                "الموقع",

                DataPropertyName =
                "Location",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "ProductCount",
                HeaderText =
                "عدد الأصناف",

                DataPropertyName =
                "ProductCount",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "TotalQuantity",
                HeaderText =
                "إجمالي الكمية",

                DataPropertyName =
                "TotalQuantity",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "InventoryValue",
                HeaderText =
                "قيمة المخزون",

                DataPropertyName =
                "InventoryValue",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "N2"
                }
            });
        }
        private void SetupStockMovementColumns()
        {
            dgvReports.Columns.Clear();

            dgvReports.AutoGenerateColumns =
                false;

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "MovementDate",
                HeaderText =
                "التاريخ",

                DataPropertyName =
                "MovementDate",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill,

                DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "yyyy/MM/dd"
                }
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "ProductName",
                HeaderText =
                "المنتج",

                DataPropertyName =
                "ProductName",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "UnitName",
                HeaderText =
                "الوحدة",

                DataPropertyName =
                "UnitName",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "WarehouseName",
                HeaderText =
                "المخزن",

                DataPropertyName =
                "WarehouseName",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "MovementType",
                HeaderText =
                "الحركة",

                DataPropertyName =
                "MovementType",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "QtyIn",
                HeaderText =
                "داخل",

                DataPropertyName =
                "QtyIn",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "QtyOut",
                HeaderText =
                "خارج",

                DataPropertyName =
                "QtyOut",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "ReferenceType",
                HeaderText =
                "نوع المرجع",

                DataPropertyName =
                "ReferenceType",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });

            dgvReports.Columns.Add(
            new DataGridViewTextBoxColumn
            {
                Name = "ReferenceID",
                HeaderText =
                "رقم المرجع",

                DataPropertyName =
                "ReferenceID",

                AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill
            });
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string reportTitle = string.IsNullOrWhiteSpace(cmbReportFilter.Text) ? "تقرير" : cmbReportFilter.Text;
            ReportExportHelper.ExportToExcel(dgvReports, reportTitle);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string reportTitle = string.IsNullOrWhiteSpace(cmbReportFilter.Text) ? "تقرير" : cmbReportFilter.Text;
            ReportExportHelper.ExportToPdf(dgvReports, reportTitle);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string reportTitle = string.IsNullOrWhiteSpace(cmbReportFilter.Text) ? "تقرير" : cmbReportFilter.Text;
            ReportExportHelper.PrintDataGridView(dgvReports, reportTitle);
        }
    
    }
    
}
