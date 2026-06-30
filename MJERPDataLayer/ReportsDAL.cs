using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MJERPDataLayer
{
    public class ReportsDAL
    {
        public static DataTable GetSupplierDebts(
    string search = null)
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetSupplierDebts",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    command.Parameters.AddWithValue(
                        "@Search",
                        string.IsNullOrWhiteSpace(search)
                        ? (object)DBNull.Value
                        : search);

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }


        public static DataTable GetSupplierPayments(
    string search = null,
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetSupplierPayments",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    command.Parameters.AddWithValue(
                        "@Search",
                        string.IsNullOrWhiteSpace(search)
                        ? (object)DBNull.Value
                        : search);

                    command.Parameters.AddWithValue(
                        "@FromDate",
                        fromDate.HasValue
                        ? (object)fromDate.Value.Date
                        : DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@ToDate",
                        toDate.HasValue
                        ? (object)toDate.Value.Date
                        : DBNull.Value);

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }

        public static DataTable GetTopSuppliers()
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetTopSuppliers",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }

        public static DataTable GetSupplierStatement(
    int supplierID,
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetSupplierStatement",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    command.Parameters.AddWithValue(
                        "@SupplierID",
                        supplierID);

                    command.Parameters.AddWithValue(
                        "@FromDate",
                        fromDate.HasValue
                        ? (object)fromDate.Value.Date
                        : DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@ToDate",
                        toDate.HasValue
                        ? (object)toDate.Value.Date
                        : DBNull.Value);

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }

        public static DataTable GetCustomerDebts(
    string search = null)
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetCustomerDebts",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    command.Parameters.AddWithValue(
                        "@Search",
                        string.IsNullOrWhiteSpace(search)
                        ? (object)DBNull.Value
                        : search);

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetCustomerPayments(
    string search = null,
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetCustomerPayments",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    command.Parameters.AddWithValue(
                        "@Search",
                        string.IsNullOrWhiteSpace(search)
                        ? (object)DBNull.Value
                        : search);

                    command.Parameters.AddWithValue(
                        "@FromDate",
                        fromDate.HasValue
                        ? (object)fromDate.Value.Date
                        : DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@ToDate",
                        toDate.HasValue
                        ? (object)toDate.Value.Date
                        : DBNull.Value);

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetCustomerStatement(
    int customerID,
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetCustomerStatement",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    command.Parameters.AddWithValue(
                        "@CustomerID",
                        customerID);

                    command.Parameters.AddWithValue(
                        "@FromDate",
                        fromDate.HasValue
                        ? (object)
                        fromDate.Value.Date
                        : DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@ToDate",
                        toDate.HasValue
                        ? (object)
                        toDate.Value.Date
                        : DBNull.Value);

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetDailySales()
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetDailySales",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetWeeklySales()
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetWeeklySales",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetMonthlySales()
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetMonthlySales",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetYearlySales()
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetYearlySales",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetSalesByPeriod(
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetSalesByPeriod",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    command.Parameters.AddWithValue(
                        "@FromDate",
                        fromDate.HasValue
                        ? (object)
                        fromDate.Value.Date
                        : DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@ToDate",
                        toDate.HasValue
                        ? (object)
                        toDate.Value.Date
                        : DBNull.Value);

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetSalesByCustomer(
    int customerID)
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetSalesByCustomer",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    command.Parameters.AddWithValue(
                        "@CustomerID",
                        customerID);

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetSalesByProduct(
    int variantID)
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetSalesByProduct",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    command.Parameters.AddWithValue(
                        "@VariantID",
                        variantID);

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetTopSellingProducts(DateTime? fromDate = null, DateTime? toDate = null)
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_GetTopSellingProducts", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@FromDate", fromDate.HasValue ? (object)fromDate.Value.Date : DBNull.Value);
                    command.Parameters.AddWithValue("@ToDate", toDate.HasValue ? (object)toDate.Value.Date : DBNull.Value);

                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetLeastSellingProducts(
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetLeastSellingProducts",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    command.Parameters.AddWithValue(
                        "@FromDate",
                        fromDate.HasValue
                        ? (object)
                        fromDate.Value.Date
                        : DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@ToDate",
                        toDate.HasValue
                        ? (object)
                        toDate.Value.Date
                        : DBNull.Value);

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }

        public static DataTable GetInvoiceProfitByNumber(string invoiceNumber = null, DateTime? fromDate = null, DateTime? toDate = null)
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("GetInvoiceProfitByNumber", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@InvoiceNumber", string.IsNullOrEmpty(invoiceNumber) ? (object)DBNull.Value : invoiceNumber);
                    command.Parameters.AddWithValue("@FromDate", fromDate.HasValue ? (object)fromDate.Value : DBNull.Value);
                    command.Parameters.AddWithValue("@ToDate", toDate.HasValue ? (object)toDate.Value : DBNull.Value);

                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetCancelledInvoices(DateTime? fromDate = null, DateTime? toDate = null)
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_GetCancelledInvoices", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@FromDate", fromDate.HasValue ? (object)fromDate.Value.Date : DBNull.Value);
                    command.Parameters.AddWithValue("@ToDate", toDate.HasValue ? (object)toDate.Value.Date : DBNull.Value);

                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetSalesReturns(DateTime? fromDate = null, DateTime? toDate = null)
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_GetSalesReturns", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@FromDate", fromDate.HasValue ? (object)fromDate.Value.Date : DBNull.Value);
                    command.Parameters.AddWithValue("@ToDate", toDate.HasValue ? (object)toDate.Value.Date : DBNull.Value);

                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(dt);
                }
            }

            return dt;
        }

        public static DataTable GetDailyPurchases()
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetDailyPurchases",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetWeeklyPurchases()
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetWeeklyPurchases",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetMonthlyPurchases()
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetMonthlyPurchases",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetYearlyPurchases()
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetYearlyPurchases",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetPurchasesBySupplier(
    int supplierID,
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetPurchasesBySupplier",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    command.Parameters.AddWithValue(
                        "@SupplierID",
                        supplierID);

                    command.Parameters.AddWithValue(
                        "@FromDate",
                        fromDate.HasValue
                        ? (object)
                        fromDate.Value.Date
                        : DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@ToDate",
                        toDate.HasValue
                        ? (object)
                        toDate.Value.Date
                        : DBNull.Value);

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetPurchasesByPeriod(
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetPurchasesByPeriod",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    command.Parameters.AddWithValue(
                        "@FromDate",
                        fromDate.HasValue
                        ? (object)
                        fromDate.Value.Date
                        : DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@ToDate",
                        toDate.HasValue
                        ? (object)
                        toDate.Value.Date
                        : DBNull.Value);

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetPurchaseReturns(
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetPurchaseReturns",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    command.Parameters.AddWithValue(
                        "@FromDate",
                        fromDate.HasValue
                        ? (object)
                        fromDate.Value.Date
                        : DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@ToDate",
                        toDate.HasValue
                        ? (object)
                        toDate.Value.Date
                        : DBNull.Value);

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetRevenues(
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetRevenues",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    command.Parameters.AddWithValue(
                        "@FromDate",
                        fromDate.HasValue
                        ? (object)
                        fromDate.Value.Date
                        : DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@ToDate",
                        toDate.HasValue
                        ? (object)
                        toDate.Value.Date
                        : DBNull.Value);

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetExpensesReport(
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetExpensesReport",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    command.Parameters.AddWithValue(
                        "@FromDate",
                        fromDate.HasValue
                        ? (object)
                        fromDate.Value.Date
                        : DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@ToDate",
                        toDate.HasValue
                        ? (object)
                        toDate.Value.Date
                        : DBNull.Value);

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetProfitAndLossSummary(
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetProfitAndLossSummary",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    command.Parameters.AddWithValue(
                        "@FromDate",
                        fromDate.HasValue
                        ? (object)
                        fromDate.Value.Date
                        : DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@ToDate",
                        toDate.HasValue
                        ? (object)
                        toDate.Value.Date
                        : DBNull.Value);

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetProfitAnalysis(
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetProfitAnalysis",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    command.Parameters.AddWithValue(
                        "@FromDate",
                        fromDate.HasValue
                        ? (object)
                        fromDate.Value.Date
                        : DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@ToDate",
                        toDate.HasValue
                        ? (object)
                        toDate.Value.Date
                        : DBNull.Value);

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetCashFlowReport(
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetCashFlowReport",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    command.Parameters.AddWithValue(
                        "@FromDate",
                        fromDate.HasValue
                        ? (object)
                        fromDate.Value.Date
                        : DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@ToDate",
                        toDate.HasValue
                        ? (object)
                        toDate.Value.Date
                        : DBNull.Value);

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetCashBoxStatement(
    int cashBoxID,
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetCashBoxStatement",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    command.Parameters.AddWithValue(
                        "@CashBoxID",
                        cashBoxID);

                    command.Parameters.AddWithValue(
                        "@FromDate",
                        fromDate.HasValue
                        ? (object)
                        fromDate.Value.Date
                        : DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@ToDate",
                        toDate.HasValue
                        ? (object)
                        toDate.Value.Date
                        : DBNull.Value);

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetDailyClosingReport(
    DateTime reportDate)
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetDailyClosingReport",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    command.Parameters.AddWithValue(
                        "@ReportDate",
                        reportDate.Date);

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetMonthlyClosingReport(
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetMonthlyClosingReport",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    command.Parameters.AddWithValue(
                        "@FromDate",
                        fromDate.HasValue
                        ? (object)
                        fromDate.Value.Date
                        : DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@ToDate",
                        toDate.HasValue
                        ? (object)
                        toDate.Value.Date
                        : DBNull.Value);

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetAllProductsReport()
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_GetAllProductsReport", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetLowStockProductsReport()
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_GetLowStockProductsReport", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetOutOfStockProductsReport()
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_GetOutOfStockProductsReport", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetSlowMovingProductsReport(DateTime? fromDate = null, DateTime? toDate = null)
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_GetSlowMovingProductsReport", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // تمرير بارامترات الفلترة بالتاريخ بذكاء
                    command.Parameters.AddWithValue("@FromDate", fromDate.HasValue ? (object)fromDate.Value.Date : DBNull.Value);
                    command.Parameters.AddWithValue("@ToDate", toDate.HasValue ? (object)toDate.Value.Date : DBNull.Value);

                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetProductMovement(
    int variantID,
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetProductMovement",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    command.Parameters.AddWithValue(
                        "@VariantID",
                        variantID);

                    command.Parameters.AddWithValue(
                        "@FromDate",
                        fromDate.HasValue
                        ? (object)
                        fromDate.Value.Date
                        : DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@ToDate",
                        toDate.HasValue
                        ? (object)
                        toDate.Value.Date
                        : DBNull.Value);

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetProductCostReport()
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetProductCostReport",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetProductsByCategoryReport()
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetProductsByCategoryReport",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetStockInOutReport(
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetStockInOutReport",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    command.Parameters.AddWithValue(
                        "@FromDate",
                        fromDate.HasValue
                        ? (object)
                        fromDate.Value.Date
                        : DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@ToDate",
                        toDate.HasValue
                        ? (object)
                        toDate.Value.Date
                        : DBNull.Value);

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetInventoryValuationReport()
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetInventoryValuationReport",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetCurrentStockReport()
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetCurrentStockReport",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetStockAdjustmentReport(
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetStockAdjustmentReport",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    command.Parameters.AddWithValue(
                        "@FromDate",
                        fromDate.HasValue
                        ? (object)
                        fromDate.Value.Date
                        : DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@ToDate",
                        toDate.HasValue
                        ? (object)
                        toDate.Value.Date
                        : DBNull.Value);

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetWarehousesReport()
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetWarehousesReport",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable GetStockMovementReport(
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetStockMovementReport",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    command.Parameters.AddWithValue(
                        "@FromDate",
                        fromDate.HasValue
                        ? (object)
                        fromDate.Value.Date
                        : DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@ToDate",
                        toDate.HasValue
                        ? (object)
                        toDate.Value.Date
                        : DBNull.Value);

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable
GetDashboardDailySummary()
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetDashboardDailySummary",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable
GetDashboardWeeklyChart()
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetDashboardWeeklyChart",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }
        public static DataTable
GetDashboardTopSelling()
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetDashboardTopSelling",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }

        public static DataTable
        GetDashboardTopExpenses()
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection connection =
                new SqlConnection(
                    clsDataSettings.ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(
                        "sp_GetDashboardTopExpenses",
                        connection))
                {
                    command.CommandType =
                        CommandType.StoredProcedure;

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(command);

                    adapter.Fill(dt);
                }
            }

            return dt;
        }
    }
}
