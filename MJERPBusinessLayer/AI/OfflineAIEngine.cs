using System;
using System.Data;
using System.Text;
using MJERPDataLayer;

namespace MJERPBusinessLayer.AI
{
    public class OfflineAIEngine
    {
        public string ProcessOffline(string userMessage)
        {
            string msg = (userMessage ?? "").Trim().ToLower();

            // 1. نبض المحل / المبيعات / الأرباح / السيولة
            if (msg.Contains("نبض") || msg.Contains("ملخص") || msg.Contains("وضع المحل") ||
                msg.Contains("مبيعات") || msg.Contains("ربح") || msg.Contains("سيول"))
            {
                return BuildBusinessPulseReport();
            }

            // 2. النواقص / شنو أطلب / المخزون / الراكدة
            if (msg.Contains("نواقص") || msg.Contains("اطلب") || msg.Contains("أطلب") ||
                msg.Contains("يخلص") || msg.Contains("راكد") || msg.Contains("مخزون"))
            {
                return BuildInventoryAlertsReport();
            }

            // 3. البحث عن مادة بالمخزن (مثل: بحث عن طحين / سعر جبن)
            if (msg.StartsWith("بحث ") || msg.StartsWith("سعر ") || msg.Contains("موجود "))
            {
                string keyword = msg.Replace("بحث ", "").Replace("سعر ", "").Replace("موجود ", "").Trim();
                return BuildInventorySearchReport(keyword);
            }

            // افتراضياً: نعطي ملخص سريع أوفلاين + تنبيه إن الإنترنت مقطوع للمحادثة الحرة
            return BuildBusinessPulseReport()
                   + Environment.NewLine + Environment.NewLine
                   + "⚠️ (وضع الأوفلاين نشط حالياً — للأسئلة الحرة والوصفات والبدائل يرجى التأكد من اتصال الإنترنت).";
        }

        public string BuildBusinessPulseReport()
        {
            DataSet ds = AIDAL.GetBusinessPulse();
            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                return "لا توجد بيانات مالية متاحة حالياً.";

            DataRow row = ds.Tables[0].Rows[0];
            decimal todaySales = Convert.ToDecimal(row["TodaySales"]);
            int todayInvoices = Convert.ToInt32(row["TodayInvoicesCount"]);
            decimal todayProfit = Convert.ToDecimal(row["TodayGrossProfit"]);
            decimal monthSales = Convert.ToDecimal(row["MonthSales"]);
            decimal todayExpenses = Convert.ToDecimal(row["TodayExpenses"]);
            decimal monthExpenses = Convert.ToDecimal(row["MonthExpenses"]);
            decimal liquidity = Convert.ToDecimal(row["TotalLiquidity"]);
            decimal customersDebt = Convert.ToDecimal(row["CustomersDebt"]);
            decimal suppliersDebt = Convert.ToDecimal(row["SuppliersDebt"]);

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("📊 نبض المحل الشامل (بيانات حية):");
            sb.AppendLine($"• مبيعات اليوم: {todaySales:N0} د.ع ({todayInvoices} فاتورة)");
            sb.AppendLine($"• ربح اليوم الإجمالي: {todayProfit:N0} د.ع");
            sb.AppendLine($"• مصروفات اليوم: {todayExpenses:N0} د.ع");
            sb.AppendLine($"• مبيعات الشهر الحالي: {monthSales:N0} د.ع (مصروفات الشهر: {monthExpenses:N0} د.ع)");
            sb.AppendLine($"• السيولة الكلية بالصناديق: {liquidity:N0} د.ع");
            sb.AppendLine($"• ديون الزبائن لنا: {customersDebt:N0} د.ع");
            sb.AppendLine($"• ديون الموردين علينا: {suppliersDebt:N0} د.ع");

            if (ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("🔥 أكثر 5 مواد مبيعاً آخر 30 يوم:");
                int i = 1;
                foreach (DataRow prod in ds.Tables[1].Rows)
                {
                    sb.AppendLine($"{i}. {prod["FullProductName"]} — الكمية: {Convert.ToDecimal(prod["SoldQty"]):0.##} (الإيراد: {Convert.ToDecimal(prod["TotalRevenue"]):N0} د.ع)");
                    i++;
                }
            }

            return sb.ToString();
        }

        public string BuildInventoryAlertsReport()
        {
            DataSet ds = AIDAL.GetInventoryAlerts();
            StringBuilder sb = new StringBuilder();

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                sb.AppendLine("⚠️ مواد أوشكت على النفاد (أولوية الطلب):");
                foreach (DataRow r in ds.Tables[0].Rows)
                {
                    int days = Convert.ToInt32(r["EstimatedDaysLeft"]);
                    string daysText = days >= 999 ? "رصيد منخفض" : $"يكفي تقريباً {days} يوم";
                    sb.AppendLine($"• {r["FullProductName"]} | المتوفر: {Convert.ToDecimal(r["CurrentStock"]):0.##} | ({daysText})");
                }
            }
            else
            {
                sb.AppendLine("✅ لا توجد نواقص حرجة بالمخزن حالياً.");
            }

            if (ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("🐢 مواد راكدة (لم تُبع منذ 30 يوم):");
                foreach (DataRow r in ds.Tables[1].Rows)
                {
                    sb.AppendLine($"• {r["FullProductName"]} | الكمية المجمدة: {Convert.ToDecimal(r["CurrentStock"]):0.##} | السعر: {Convert.ToDecimal(r["SalePrice"]):N0} د.ع");
                }
            }

            return sb.ToString();
        }

        public string BuildInventorySearchReport(string keyword)
        {
            string normalized = NormalizeIraqiTerms(keyword);
            DataTable dt = AIDAL.SearchInventory(normalized);

            if (dt.Rows.Count == 0)
                return $"❌ لم يتم العثور على مواد مطابقة لكلمة ({keyword}) في المخزن.";

            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"🔍 نتائج البحث في المخزن عن ({keyword}):");
            foreach (DataRow r in dt.Rows)
            {
                decimal qty = Convert.ToDecimal(r["AvailableQuantity"]);
                string status = qty > 0 ? $"متوفر ({qty:0.##} {r["UnitName"]})" : "نافد من المخزن (0)";
                sb.AppendLine($"• {r["FullProductName"]} — السعر: {Convert.ToDecimal(r["SalePrice"]):N0} د.ع — [{status}]");
            }
            return sb.ToString();
        }

        private string NormalizeIraqiTerms(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return text;

            return text
                .Replace("تمن", "أرز")
                .Replace("طماطة", "طماطم")
                .Replace("بتيتة", "بطاطا")
                .Replace("شكر", "سكر")
                .Replace("چاي", "شاي")
                .Replace("دهن", "زيت");
        }
    }
}