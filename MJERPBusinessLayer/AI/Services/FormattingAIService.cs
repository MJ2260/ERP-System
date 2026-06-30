using MJERPBusinessLayer.AI.Models;
using System;
using System.Data;
using System.Text;

namespace MJERPBusinessLayer.AI.Services
{
    public class FormattingAIService
    {
        public string
        FormatResult(
            AIIntent intent,
            AIExecutionResult result
        )
        {
            if (!result.Success)
            {
                return
                    "حدث خطأ أثناء تنفيذ الطلب.";
            }

            bool hasData =
                result.Data != null
                &&
                result.Data.Rows.Count > 0;

            bool hasMetadata =
                result.Metadata != null;

            if (!hasData && !hasMetadata)
            {
                return
                    "لا توجد بيانات.";
            }

            switch (intent.Action)
            {
                case "sales_period":
                    return
                        FormatSalesPeriod(
                            result.Data
                        );

                case "daily_sales":
                    return
                        FormatDailySales(
                            result.Data
                        );

                case "daily_sales_summary":
                    return
                        FormatDailySalesSummary(
                            result.Data
                        );

                case "weekly_sales_summary":
                    return
                        FormatWeeklySalesSummary(
                            result.Data
                        );

                case "monthly_sales_summary":
                    return
                        FormatMonthlySalesSummary(
                            result.Data
                        );

                case "yearly_sales_summary":
                    return
                        FormatYearlySalesSummary(
                            result.Data
                        );

                case "smart_sales_overview":
                    return
                        FormatSmartSalesOverview(
                            result.Metadata
                        );

                case "purchase_period":
                    return
                        FormatPurchasePeriod(
                            result.Data
                        );

                case "daily_purchase_summary":
                    return
                        FormatDailyPurchaseSummary(
                            result.Data
                        );

                case "weekly_purchase_summary":
                    return
                        FormatWeeklyPurchaseSummary(
                            result.Data
                        );

                case "monthly_purchase_summary":
                    return
                        FormatMonthlyPurchaseSummary(
                            result.Data
                        );

                case "yearly_purchase_summary":
                    return
                        FormatYearlyPurchaseSummary(
                            result.Data
                        );

                case "smart_purchase_overview":
                    return
                        FormatSmartPurchaseOverview(
                            result.Metadata
                        );

                case "least_selling_products":
                    return
                        FormatLeastSellingProducts(
                            result.Data
                        );

                case "slow_moving_products":
                    return
                        FormatSlowMovingProducts(
                            result.Data
                        );

                case "expenses_period":
                    return
                        FormatExpensesPeriod(
                            result.Data
                        );

                case "top_products":
                    return
                        FormatTopProducts(
                            result.Data
                        );

                case "products_list":
                    return
                        FormatProductsList(
                            result.Data
                        );

                case "products_count":
                    return
                        FormatProductsCount(
                            result.Data
                        );

                default:
                    return
                        "تم تنفيذ الطلب بنجاح.";
            }
        }

        private string
        FormatDailySalesSummary(
            DataTable data
        )
        {
            return
                BuildSalesSummary(
                    data,
                    "📈 مبيعات اليوم"
                );
        }

        private string
        FormatWeeklySalesSummary(
            DataTable data
        )
        {
            return
                BuildSalesSummary(
                    data,
                    "📈 مبيعات الأسبوع"
                );
        }

        private string
        FormatMonthlySalesSummary(
            DataTable data
        )
        {
            return
                BuildSalesSummary(
                    data,
                    "📈 مبيعات الشهر"
                );
        }

        private string
        FormatYearlySalesSummary(
            DataTable data
        )
        {
            return
                BuildSalesSummary(
                    data,
                    "📆 مبيعات السنة"
                );
        }

        private string
        BuildSalesSummary(
            DataTable data,
            string title
        )
        {
            int totalInvoices =
                data.Rows.Count;

            int totalItems =
                0;

            decimal totalSales =
                0;

            string lastInvoice =
                "غير متوفر";

            foreach (
                DataRow row
                in data.Rows
            )
            {
                totalItems +=
                    Convert.ToInt32(
                        row["ItemsCount"]
                    );

                totalSales +=
                    Convert.ToDecimal(
                        row["NetAmount"]
                    );
            }

            if (data.Rows.Count > 0)
            {
                lastInvoice =
                    data.Rows[0]
                    ["InvoiceNumber"]
                    .ToString();
            }

            return
                title
                + Environment.NewLine
                + Environment.NewLine
                + "عدد الفواتير: "
                + totalInvoices
                + Environment.NewLine
                + "عدد المنتجات المباعة: "
                + totalItems
                + Environment.NewLine
                + "إجمالي المبيعات: "
                + totalSales
                .ToString("N0")
                + " د.ع"
                + Environment.NewLine
                + "آخر فاتورة: "
                + lastInvoice;
        }

        private string
        FormatDailyPurchaseSummary(
            DataTable data
        )
        {
            return
                BuildPurchaseSummary(
                    data,
                    "🛒 مشتريات اليوم"
                );
        }

        private string
        FormatWeeklyPurchaseSummary(
            DataTable data
        )
        {
            return
                BuildPurchaseSummary(
                    data,
                    "🛒 مشتريات الأسبوع"
                );
        }

        private string
        FormatMonthlyPurchaseSummary(
            DataTable data
        )
        {
            return
                BuildPurchaseSummary(
                    data,
                    "🛒 مشتريات الشهر"
                );
        }

        private string
        FormatYearlyPurchaseSummary(
            DataTable data
        )
        {
            return
                BuildPurchaseSummary(
                    data,
                    "🛒 مشتريات السنة"
                );
        }

        private string
        BuildPurchaseSummary(
            DataTable data,
            string title
        )
        {
            int totalInvoices =
                data.Rows.Count;

            int totalItems =
                0;

            decimal totalPurchases =
                0;

            string lastInvoice =
                "غير متوفر";

            foreach (
                DataRow row
                in data.Rows
            )
            {
                totalItems +=
                    Convert.ToInt32(
                        row["ItemsCount"]
                    );

                totalPurchases +=
                    Convert.ToDecimal(
                        row["TotalAmount"]
                    );
            }

            if (data.Rows.Count > 0)
            {
                lastInvoice =
                    data.Rows[0]
                    ["InvoiceNumber"]
                    .ToString();
            }

            return
                title
                + Environment.NewLine
                + Environment.NewLine
                + "عدد الفواتير: "
                + totalInvoices
                + Environment.NewLine
                + "عدد المواد المشتراة: "
                + totalItems
                + Environment.NewLine
                + "إجمالي المشتريات: "
                + totalPurchases
                .ToString("N0")
                + " د.ع"
                + Environment.NewLine
                + "آخر فاتورة: "
                + lastInvoice;
        }

        private string
        FormatSmartSalesOverview(
            object metadata
        )
        {
            dynamic data =
                metadata;

            decimal daily =
                0;
            decimal weekly =
                0;
            decimal monthly =
                0;

            foreach (DataRow row in data.Daily.Rows)
            {
                daily +=
                    Convert.ToDecimal(
                        row["NetAmount"]
                    );
            }

            foreach (DataRow row in data.Weekly.Rows)
            {
                weekly +=
                    Convert.ToDecimal(
                        row["NetAmount"]
                    );
            }

            foreach (DataRow row in data.Monthly.Rows)
            {
                monthly +=
                    Convert.ToDecimal(
                        row["NetAmount"]
                    );
            }

            return
                "📊 نظرة عامة على المبيعات"
                + Environment.NewLine
                + Environment.NewLine
                + "📅 اليوم: "
                + daily.ToString("N0")
                + " د.ع"
                + Environment.NewLine
                + "📆 الأسبوع: "
                + weekly.ToString("N0")
                + " د.ع"
                + Environment.NewLine
                + "🗓 الشهر: "
                + monthly.ToString("N0")
                + " د.ع";
        }

        private string
        FormatSmartPurchaseOverview(
            object metadata
        )
        {
            dynamic data =
                metadata;

            decimal daily =
                0;
            decimal weekly =
                0;
            decimal monthly =
                0;

            foreach (DataRow row in data.Daily.Rows)
            {
                daily +=
                    Convert.ToDecimal(
                        row["TotalAmount"]
                    );
            }

            foreach (DataRow row in data.Weekly.Rows)
            {
                weekly +=
                    Convert.ToDecimal(
                        row["TotalAmount"]
                    );
            }

            foreach (DataRow row in data.Monthly.Rows)
            {
                monthly +=
                    Convert.ToDecimal(
                        row["TotalAmount"]
                    );
            }

            return
                "🛒 نظرة عامة على المشتريات"
                + Environment.NewLine
                + Environment.NewLine
                + "📅 اليوم: "
                + daily.ToString("N0")
                + " د.ع"
                + Environment.NewLine
                + "📆 الأسبوع: "
                + weekly.ToString("N0")
                + " د.ع"
                + Environment.NewLine
                + "🗓 الشهر: "
                + monthly.ToString("N0")
                + " د.ع";
        }

        private string
     FormatLeastSellingProducts(
         DataTable data
     )
        {
            StringBuilder builder =
                new StringBuilder();

            builder.AppendLine(
                "📉 أقل المنتجات مبيعًا"
            );

            builder.AppendLine();

            int counter = 1;

            int limit =
                Math.Min(
                    data.Rows.Count,
                    10
                );

            for (
                int i = 0;
                i < limit;
                i++
            )
            {
                DataRow row =
                    data.Rows[i];

                string productName =
                    row["ProductName"]
                    .ToString();

                int quantity =
                    Convert.ToInt32(
                        row[
                            "TotalSoldQuantity"
                        ]
                    );

                builder.AppendLine(
                    counter
                    + ". "
                    + productName
                    + " — "
                    + quantity
                    + " مبيعة"
                );

                counter++;
            }

            return
                builder.ToString();
        }

        private string
  FormatSlowMovingProducts(
      DataTable data
  )
        {
            StringBuilder builder =
                new StringBuilder();

            builder.AppendLine(
                "🐢 المنتجات الراكدة"
            );

            builder.AppendLine();

            int counter = 1;

            int limit =
                Math.Min(
                    data.Rows.Count,
                    10
                );

            for (
                int i = 0;
                i < limit;
                i++
            )
            {
                DataRow row =
                    data.Rows[i];

                string productName =
                    row["ProductName"]
                    .ToString();

                int quantity =
                    Convert.ToInt32(
                        row[
                            "TotalSoldQuantity"
                        ]
                    );

                builder.AppendLine(
                    counter
                    + ". "
                    + productName
                    + " — الكمية: "
                    + quantity
                );

                counter++;
            }

            return
                builder.ToString();
        }

        private string
     FormatSalesPeriod(
         DataTable data
     )
        {
            decimal totalSales =
                0;

            foreach (
                DataRow row
                in data.Rows
            )
            {
                totalSales +=
                    Convert.ToDecimal(
                        row["NetAmount"]
                    );
            }

            return
                "📈 مبيعات الفترة"
                + Environment.NewLine
                + Environment.NewLine
                + "عدد الفواتير: "
                + data.Rows.Count
                + Environment.NewLine
                + "إجمالي المبيعات: "
                + totalSales
                .ToString("N0")
                + " د.ع";
        }

        private string
 FormatExpensesPeriod(
     DataTable data
 )
        {
            decimal totalExpenses =
                0;

            foreach (
                DataRow row
                in data.Rows
            )
            {
                totalExpenses +=
                    Convert.ToDecimal(
                        row["Amount"]
                    );
            }

            StringBuilder builder =
                new StringBuilder();

            builder.AppendLine(
                "💸 مصروفات الفترة"
            );

            builder.AppendLine();

            builder.AppendLine(
                "عدد المصروفات: "
                + data.Rows.Count
            );

            builder.AppendLine(
                "إجمالي المصروفات: "
                + totalExpenses
                .ToString("N0")
                + " د.ع"
            );

            builder.AppendLine();

            int limit =
                Math.Min(
                    data.Rows.Count,
                    5
                );

            builder.AppendLine(
                "آخر المصروفات:"
            );

            builder.AppendLine();

            for (
                int i = 0;
                i < limit;
                i++
            )
            {
                DataRow row =
                    data.Rows[i];

                builder.AppendLine(
                    "- "
                    + row[
                        "ExpenseType"
                    ]
                    + " | "
                    + Convert
                    .ToDecimal(
                        row["Amount"]
                    )
                    .ToString("N0")
                    + " د.ع"
                );
            }

            return
                builder.ToString();
        }

        private string
   FormatTopProducts(
       DataTable data
   )
        {
            StringBuilder builder =
                new StringBuilder();

            builder.AppendLine(
                "🔥 المنتجات الأكثر مبيعًا"
            );

            builder.AppendLine();

            int counter = 1;

            foreach (
                DataRow row
                in data.Rows
            )
            {
                builder.AppendLine(
                    counter
                    + ". "
                    + row["ProductName"]
                    + " — "
                    + row[
                        "TotalSoldQuantity"
                    ]
                    + " مبيعة"
                );

                counter++;
            }

            return
                builder.ToString();
        }

        private string
   FormatProductsList(
       DataTable data
   )
        {
            StringBuilder builder =
                new StringBuilder();

            builder.AppendLine(
                "📦 المنتجات الموجودة:"
            );

            builder.AppendLine();

            int counter = 1;

            foreach (
                DataRow row
                in data.Rows
            )
            {
                builder.AppendLine(
                    counter
                    + ". "
                    + row[
                        "FullProductName"
                    ]
                );

                counter++;
            }

            return
                builder.ToString();
        }

        private string FormatProductsCount(DataTable data)
        {
            return
                "📦 عدد المنتجات: "
                + data.Rows.Count;
        }

        private string
FormatPurchasePeriod(
    DataTable data
)
        {
            decimal totalPurchases =
                0;

            foreach (
                DataRow row
                in data.Rows
            )
            {
                totalPurchases +=
                    Convert.ToDecimal(
                        row["TotalAmount"]
                    );
            }

            return
                "🛒 مشتريات الفترة"
                + Environment.NewLine
                + Environment.NewLine
                + "عدد الفواتير: "
                + data.Rows.Count
                + Environment.NewLine
                + "إجمالي المشتريات: "
                + totalPurchases
                .ToString("N0")
                + " د.ع";
        }

        private string FormatDailySales(DataTable data)
        {
            return
                "عدد مبيعات اليوم: "
                + data.Rows.Count;
        }
    }
}