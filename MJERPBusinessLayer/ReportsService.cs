using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MJERPDataLayer;

namespace MJERPBusinessLayer
{
    public class ReportsService
    {
        public static DataTable GetSupplierDebts(
     string search = null)
        {
            return ReportsDAL
                .GetSupplierDebts(search);
        }

        public static DataTable GetSupplierPayments(
    string search = null,
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            return ReportsDAL
                .GetSupplierPayments(
                    search,
                    fromDate,
                    toDate);
        }

        public static DataTable GetTopSuppliers()
        {
            return ReportsDAL
                .GetTopSuppliers();
        }

        public static DataTable GetSupplierStatement(
    int supplierID,
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            return ReportsDAL
                .GetSupplierStatement(
                    supplierID,
                    fromDate,
                    toDate);
        }
        public static DataTable GetCustomerDebts(
    string search = null)
        {
            return ReportsDAL
                .GetCustomerDebts(search);
        }
        public static DataTable GetCustomerPayments(
    string search = null,
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            return ReportsDAL
                .GetCustomerPayments(
                    search,
                    fromDate,
                    toDate);
        }
        public static DataTable GetCustomerStatement(
    int customerID,
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            return ReportsDAL
                .GetCustomerStatement(
                    customerID,
                    fromDate,
                    toDate);
        }
        public static DataTable GetDailySales()
        {
            return ReportsDAL
                .GetDailySales();
        }
        public static DataTable GetWeeklySales()
        {
            return ReportsDAL
                .GetWeeklySales();
        }
        public static DataTable GetMonthlySales()
        {
            return ReportsDAL
                .GetMonthlySales();
        }
        public static DataTable GetYearlySales()
        {
            return ReportsDAL
                .GetYearlySales();
        }
        public static DataTable GetSalesByPeriod(
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            return ReportsDAL
                .GetSalesByPeriod(
                    fromDate,
                    toDate);
        }
        public static DataTable GetSalesByCustomer(
    int customerID)
        {
            return ReportsDAL
                .GetSalesByCustomer(
                    customerID);
        }
        public static DataTable GetSalesByProduct(
    int variantID)
        {
            return ReportsDAL
                .GetSalesByProduct(
                    variantID);
        }
        public static DataTable GetTopSellingProducts(
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            return ReportsDAL
                .GetTopSellingProducts(
                    fromDate,
                    toDate);
        }
        public static DataTable GetLeastSellingProducts(
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            return ReportsDAL
                .GetLeastSellingProducts(
                    fromDate,
                    toDate);
        }
        public static DataTable GetInvoiceProfitByNumber(string invoiceNumber = null, DateTime? fromDate = null, DateTime? toDate = null)
        {
            return ReportsDAL.GetInvoiceProfitByNumber(invoiceNumber, fromDate, toDate);
        }
        public static DataTable GetCancelledInvoices(DateTime? fromDate = null, DateTime? toDate = null)
        {
            return ReportsDAL.GetCancelledInvoices(fromDate, toDate);
        }
        public static DataTable GetSalesReturns(DateTime? fromDate = null, DateTime? toDate = null)
        {
            return ReportsDAL.GetSalesReturns(fromDate, toDate);
        }
        public static DataTable GetDailyPurchases()
        {
            return ReportsDAL
                .GetDailyPurchases();
        }
        public static DataTable GetWeeklyPurchases()
        {
            return ReportsDAL
                .GetWeeklyPurchases();
        }
        public static DataTable GetMonthlyPurchases()
        {
            return ReportsDAL
                .GetMonthlyPurchases();
        }
        public static DataTable GetYearlyPurchases()
        {
            return ReportsDAL
                .GetYearlyPurchases();
        }
        public static DataTable GetPurchasesBySupplier(
    int supplierID,
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            return ReportsDAL
                .GetPurchasesBySupplier(
                    supplierID,
                    fromDate,
                    toDate);
        }
        public static DataTable GetPurchasesByPeriod(
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            return ReportsDAL
                .GetPurchasesByPeriod(
                    fromDate,
                    toDate);
        }
        public static DataTable GetPurchaseReturns(
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            return ReportsDAL
                .GetPurchaseReturns(
                    fromDate,
                    toDate);
        }
        public static DataTable GetRevenues(
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            return ReportsDAL
                .GetRevenues(
                    fromDate,
                    toDate);
        }
        public static DataTable GetExpensesReport(
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            return ReportsDAL
                .GetExpensesReport(
                    fromDate,
                    toDate);
        }
        public static DataTable GetProfitAndLossSummary(
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            return ReportsDAL
                .GetProfitAndLossSummary(
                    fromDate,
                    toDate);
        }
        public static DataTable GetProfitAnalysis(
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            return ReportsDAL
                .GetProfitAnalysis(
                    fromDate,
                    toDate);
        }
        public static DataTable GetCashFlowReport(
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            return ReportsDAL
                .GetCashFlowReport(
                    fromDate,
                    toDate);
        }
        public static DataTable GetCashBoxStatement(
    int cashBoxID,
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            return ReportsDAL
                .GetCashBoxStatement(
                    cashBoxID,
                    fromDate,
                    toDate);
        }
        public static DataTable GetDailyClosingReport(
    DateTime reportDate)
        {
            return ReportsDAL
                .GetDailyClosingReport(
                    reportDate);
        }
        public static DataTable GetMonthlyClosingReport(
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            return ReportsDAL
                .GetMonthlyClosingReport(
                    fromDate,
                    toDate);
        }
        public static DataTable GetAllProductsReport()
        {
            return ReportsDAL.GetAllProductsReport();
        }
        public static DataTable GetLowStockProductsReport()
        {
            return ReportsDAL.GetLowStockProductsReport();
        }
        public static DataTable GetOutOfStockProductsReport()
        {
            return ReportsDAL.GetOutOfStockProductsReport();
        }
        public static DataTable GetSlowMovingProductsReport(DateTime? fromDate = null, DateTime? toDate = null)
        {
            return ReportsDAL.GetSlowMovingProductsReport(fromDate, toDate);
        }
        public static DataTable GetProductMovement(
    int variantID,
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            return ReportsDAL
                .GetProductMovement(
                    variantID,
                    fromDate,
                    toDate);
        }
        public static DataTable GetProductCostReport()
        {
            return ReportsDAL
                .GetProductCostReport();
        }
        public static DataTable GetProductsByCategoryReport()
        {
            return ReportsDAL
                .GetProductsByCategoryReport();
        }
        public static DataTable GetStockInOutReport(
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            return ReportsDAL
                .GetStockInOutReport(
                    fromDate,
                    toDate);
        }
        public static DataTable GetInventoryValuationReport()
        {
            return ReportsDAL
                .GetInventoryValuationReport();
        }
        public static DataTable GetCurrentStockReport()
        {
            return ReportsDAL
                .GetCurrentStockReport();
        }
        public static DataTable GetStockAdjustmentReport(
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            return ReportsDAL
                .GetStockAdjustmentReport(
                    fromDate,

                    toDate);
        }
        public static DataTable GetWarehousesReport()
        {
            return ReportsDAL
                .GetWarehousesReport();
        }
        public static DataTable GetStockMovementReport(
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            return ReportsDAL
                .GetStockMovementReport(
                    fromDate,
                    toDate);
        }
        public static DataTable
GetDashboardDailySummary()
        {
            return ReportsDAL
                .GetDashboardDailySummary();
        }
        public static DataTable
GetDashboardWeeklyChart()
        {
            return ReportsDAL
                .GetDashboardWeeklyChart();
        }
        public static DataTable
GetDashboardTopSelling()
        {
            return ReportsDAL
                .GetDashboardTopSelling();
        }

        public static DataTable
        GetDashboardTopExpenses()
        {
            return ReportsDAL
                .GetDashboardTopExpenses();
        }
    }
}
