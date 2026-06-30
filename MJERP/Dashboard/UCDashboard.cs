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

                lbnumber.Text =
                    row["AlertsCount"]
                    .ToString();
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
        }

        private void cardpanel_Resize(object sender, EventArgs e)
        {
            int width = flowLayoutPanel1.Width;

            int cardWidth = 300; // 👈 الحجم الأساسي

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
                        $"({topProducts.Rows[1]["TotalSold"] :N2})";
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
            // نوع الشارت (أعمدة)
            chart1.Series[0].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;

            // عرض الأعمدة
            chart1.Series[0]["PointWidth"] = "0.6";

            // لون الأعمدة (أخضر)
            chart1.Series[0].Color = Color.FromArgb(40, 167, 69);

            // Gradient خفيف (اختياري)
            chart1.Series[0].BackGradientStyle = System.Windows.Forms.DataVisualization.Charting.GradientStyle.TopBottom;
            chart1.Series[0].BackSecondaryColor = Color.LightGreen;

            // إظهار القيم فوق الأعمدة
            chart1.Series[0].IsValueShownAsLabel = true;

            // تنظيف الخطوط
            chart1.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
            chart1.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.LightGray;

            // إزالة الخطوط السوداء
            chart1.ChartAreas[0].AxisX.LineWidth = 0;
            chart1.ChartAreas[0].AxisY.LineWidth = 0;

            // خلفية نفس البانيل
            chart1.BackColor = chartPanel.BackColor;
            chart1.ChartAreas[0].BackColor = chartPanel.BackColor;

            // حذف الـ Legend (Series1)
            chart1.Legends[0].Enabled = false;

            // العنوان
            chart1.Titles.Clear();
            chart1.Titles.Add("مبيعات الأسبوع");

            // خط العنوان
            chart1.Titles[0].Font = new Font("Cairo", 12, FontStyle.Bold);

            // خط المحاور
            chart1.ChartAreas[0].AxisX.LabelStyle.Font = new Font("Cairo", 9);
            chart1.ChartAreas[0].AxisY.LabelStyle.Font = new Font("Cairo", 9);

            // لون الخط
            chart1.ChartAreas[0].AxisX.LabelStyle.ForeColor = Color.DimGray;
            chart1.ChartAreas[0].AxisY.LabelStyle.ForeColor = Color.DimGray;

            // تنسيق الأرقام (فواصل)
            chart1.ChartAreas[0].AxisY.LabelStyle.Format = "N0";
        }
        private void LoadChartData()
        {
            try
            {
                chart1.Series[0]
                    .Points.Clear();

                DataTable dt =
                    ReportsService
                    .GetDashboardWeeklyChart();

                foreach (
                    DataRow row
                    in dt.Rows)
                {
                    chart1.Series[0]
                        .Points.AddXY(

                        row["DayName"]
                        .ToString(),

                        Convert.ToDecimal(
                            row["TotalSales"])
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



    }
}
