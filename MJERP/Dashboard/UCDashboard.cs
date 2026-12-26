using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using MJERPBusinessLayer;

namespace MJERP.DashBord
{
    public partial class UCDashboard : UserControl
    {
        public UCDashboard()
        {
            InitializeComponent();
        }

        private void LoadDailyDashboard()
        {
            try
            {
                DataTable dt =
                    ReportsService
                    .GetDashboardDailySummary();

                if (dt.Rows.Count == 0)
                    return;

                DataRow row =
                    dt.Rows[0];

                lbMoney.Text =
                    Convert.ToDecimal(
                        row["TodaySales"])
                    .ToString("N0");

                lbMoneyB.Text =
                    Convert.ToDecimal(
                        row["TodayProfit"])
                    .ToString("N0");

                int alertsCount =
                    Convert.ToInt32(
                        row["AlertsCount"]);

                lbnumber.Text =
                    alertsCount.ToString();

                if (alertsCount > 0)
                {
                    lbnumber.ForeColor = Color.FromArgb(239, 68, 68);
                    lbnumber.Cursor = Cursors.Hand;
                    if (lbnumber.Parent != null)
                        lbnumber.Parent.Cursor = Cursors.Hand;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Dashboard Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void UCDashboard_Load(object sender, EventArgs e)
        {
            SetupChart();
            LoadChartData();
            LoadDailyDashboard();
            LoadDashboardLists();
            BindSmartAnalysisCard();
            lbnumber.Click += ShowAlertsPopup;
            if (lbnumber.Parent != null)
                lbnumber.Parent.Click += ShowAlertsPopup;
        }

        private void cardpanel_Resize(object sender, EventArgs e)
        {
            int width = flowLayoutPanel1.Width;

            int cardWidth = 300;

            if (width > 1400)
                cardWidth = 345;

            foreach (Control ctrl in flowLayoutPanel1.Controls)
            {
                ctrl.Width = cardWidth;
            }
        }

        private void LoadDashboardLists()
        {
            try
            {
                // Top Selling
                DataTable topProducts =
                    ReportsService
                    .GetDashboardTopSelling();

                if (topProducts.Rows.Count > 0)
                {
                    lbNumberFirstProduct.Text =
                        $"{topProducts.Rows[0]["VariantName"]} " +
                        $"({topProducts.Rows[0]["TotalSold"]:N2})";
                }

                if (topProducts.Rows.Count > 1)
                {
                    NumberSecondProduct.Text =
                        $"{topProducts.Rows[1]["VariantName"]} " +
                        $"({topProducts.Rows[1]["TotalSold"]:N2})";
                }

                if (topProducts.Rows.Count > 2)
                {
                    lbNumberThirdProduct.Text =
                        $"{topProducts.Rows[2]["VariantName"]} " +
                        $"({topProducts.Rows[2]["TotalSold"]:N2})";
                }

                // Top Expenses
                DataTable topExpenses =
                    ReportsService
                    .GetDashboardTopExpenses();

                if (topExpenses.Rows.Count > 0)
                {
                    lb1Money.Text =
                        $"{topExpenses.Rows[0]["ExpenseType"]}" +
                        $" - " +
                        $"{Convert.ToDecimal(topExpenses.Rows[0]["TotalAmount"]):N2}";
                }

                if (topExpenses.Rows.Count > 1)
                {
                    lb2Money.Text =
                        $"{topExpenses.Rows[1]["ExpenseType"]}" +
                        $" - " +
                        $"{Convert.ToDecimal(topExpenses.Rows[1]["TotalAmount"]):N2}";
                }

                if (topExpenses.Rows.Count > 2)
                {
                    lb3Money.Text =
                        $"{topExpenses.Rows[2]["ExpenseType"]}" +
                        $" - " +
                        $"{Convert.ToDecimal(topExpenses.Rows[2]["TotalAmount"]):N2}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Dashboard Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void SetupChart()
        {
            chart1.Series[0].ChartType = SeriesChartType.Column;
            chart1.Series[0]["PointWidth"] = "0.6";
            chart1.Series[0].Color = Color.FromArgb(40, 167, 69);
            chart1.Series[0].BackGradientStyle = GradientStyle.TopBottom;
            chart1.Series[0].BackSecondaryColor = Color.LightGreen;
            chart1.Series[0].IsValueShownAsLabel = true;

            chart1.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
            chart1.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.LightGray;
            chart1.ChartAreas[0].AxisX.LineWidth = 0;
            chart1.ChartAreas[0].AxisY.LineWidth = 0;

            chart1.BackColor = chartPanel.BackColor;
            chart1.ChartAreas[0].BackColor = chartPanel.BackColor;
            chart1.Legends[0].Enabled = false;

            chart1.Titles.Clear();
            chart1.Titles.Add("مبيعات الأسبوع");
            chart1.Titles[0].Font = new Font("Cairo", 12, FontStyle.Bold);

            chart1.ChartAreas[0].AxisX.LabelStyle.Font = new Font("Cairo", 9);
            chart1.ChartAreas[0].AxisY.LabelStyle.Font = new Font("Cairo", 9);
            chart1.ChartAreas[0].AxisX.LabelStyle.ForeColor = Color.DimGray;
            chart1.ChartAreas[0].AxisY.LabelStyle.ForeColor = Color.DimGray;
            chart1.ChartAreas[0].AxisY.LabelStyle.Format = "N0";
        }

        private void LoadChartData()
        {
            try
            {
                chart1.Series[0].Points.Clear();

                DataTable dt =
                    ReportsService
                    .GetDashboardWeeklyChart();

                foreach (DataRow row in dt.Rows)
                {
                    chart1.Series[0].Points.AddXY(
                        row["DayName"].ToString(),
                        Convert.ToDecimal(row["TotalSales"])
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Chart Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ShowAlertsPopup(object sender, EventArgs e)
        {
            try
            {
                DataTable lowStock = ReportsService.GetLowStockProductsReport();
                DataTable outOfStock = ReportsService.GetOutOfStockProductsReport();

                if (lowStock.Rows.Count == 0 && outOfStock.Rows.Count == 0)
                {
                    MessageBox.Show("لا توجد تنبيهات مخزنية حالياً، جميع الأصناف ضمن الحد الآمن.", "تنبيهات المخزون", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                Form popup = new Form
                {
                    Text = "تنبيهات المخزون والنواقص",
                    Size = new Size(850, 520),
                    StartPosition = FormStartPosition.CenterParent,
                    RightToLeft = RightToLeft.Yes,
                    RightToLeftLayout = true,
                    BackColor = Color.FromArgb(24, 30, 44),
                    ForeColor = Color.White,
                    Font = new Font("Cairo", 10f),
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    MaximizeBox = false,
                    MinimizeBox = false
                };

                TabControl tabs = new TabControl
                {
                    Dock = DockStyle.Fill,
                    Font = new Font("Cairo", 10f, FontStyle.Bold)
                };

                TabPage tabLow = new TabPage($"قريبة من النفاد ({lowStock.Rows.Count})");
                tabLow.BackColor = Color.FromArgb(24, 30, 44);
                tabLow.Controls.Add(CreateAlertsGrid(lowStock));

                TabPage tabOut = new TabPage($"نافدة من المخزن ({outOfStock.Rows.Count})");
                tabOut.BackColor = Color.FromArgb(24, 30, 44);
                tabOut.Controls.Add(CreateAlertsGrid(outOfStock));

                tabs.TabPages.Add(tabLow);
                tabs.TabPages.Add(tabOut);

                popup.Controls.Add(tabs);
                popup.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ في جلب التنبيهات", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DataGridView CreateAlertsGrid(DataTable dt)
        {
            DataGridView dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                DataSource = dt,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.FromArgb(30, 38, 56),
                BorderStyle = BorderStyle.None,
                EnableHeadersVisualStyles = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(17, 24, 39);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Cairo", 10f, FontStyle.Bold);
            dgv.DefaultCellStyle.BackColor = Color.FromArgb(30, 38, 56);
            dgv.DefaultCellStyle.ForeColor = Color.White;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(59, 130, 246);

            return dgv;
        }
        private void BindSmartAnalysisCard()
        {
            foreach (Control card in flowLayoutPanel1.Controls)
            {
                bool isAiCard = card.Controls.Cast<Control>()
                    .Any(c => c.Text != null && (c.Text.Contains("تحليل ذكي") || c.Text.Contains("ابدأ التحليل")));

                if (isAiCard)
                {
                    card.Cursor = Cursors.Hand;
                    card.Click += OpenAIScreen;

                    foreach (Control child in card.Controls)
                    {
                        child.Cursor = Cursors.Hand;
                        child.Click += OpenAIScreen;
                    }
                    break;
                }
            }
        }

        private void OpenAIScreen(object sender, EventArgs e)
        {
            Form mainForm = this.FindForm();
            if (mainForm == null) return;

            Control[] found = mainForm.Controls.Find("btnAI", true);
            if (found.Length > 0 && found[0] is System.Windows.Forms.Button btnAI)
            {
                btnAI.PerformClick();
            }
        }
    }

}