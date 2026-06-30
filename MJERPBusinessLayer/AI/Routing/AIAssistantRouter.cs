using MJERPBusinessLayer.AI.Models;
using MJERPDataLayer;
using System;
using System.Data;

namespace MJERPBusinessLayer.AI.Routing
{
    public class AIAssistantRouter
    {
        public AIExecutionResult
        Execute(
            AIIntent intent
        )
        {
            try
            {
                switch (
                    intent.Action
                )
                {
                    case "sales_period":

                        return
                            ExecuteSalesPeriod(
                                intent
                            );

                    case "daily_sales":

                        return
                            ExecuteDailySales();

                    case "daily_sales_summary":

                        return
                            ExecuteDailySalesSummary();

                    case "weekly_sales_summary":

                        return
                            ExecuteWeeklySalesSummary();

                    case "monthly_sales_summary":

                        return
                            ExecuteMonthlySalesSummary();

                    case "yearly_sales_summary":

                        return
                            ExecuteYearlySalesSummary();

                    case "smart_sales_overview":

                        return
                            ExecuteSmartSalesOverview();

                    case "purchase_period":

                        return
                            ExecutePurchasePeriod(
                                intent
                            );

                    case "daily_purchase_summary":

                        return
                            ExecuteDailyPurchaseSummary();

                    case "weekly_purchase_summary":

                        return
                            ExecuteWeeklyPurchaseSummary();

                    case "monthly_purchase_summary":

                        return
                            ExecuteMonthlyPurchaseSummary();

                    case "yearly_purchase_summary":

                        return
                            ExecuteYearlyPurchaseSummary();

                    case "smart_purchase_overview":

                        return
                            ExecuteSmartPurchaseOverview();

                    case "least_selling_products":

                        return
                            ExecuteLeastSellingProducts();

                    case "slow_moving_products":

                        return
                            ExecuteSlowMovingProducts();

                    case "expenses_period":

                        return
                            ExecuteExpensesPeriod(
                                intent
                            );

                    case "top_products":

                        return
                            ExecuteTopProducts(
                                intent
                            );

                    case "products_list":

                        return
                            ExecuteProductsList();

                    case "products_count":

                        return
                            ExecuteProductsCount();

                    default:

                        return
                            new AIExecutionResult
                            {
                                Success = false,
                                ErrorMessage =
                                    "Unsupported action."
                            };
                }
            }
            catch (
                Exception ex
            )
            {
                return
                    new AIExecutionResult
                    {
                        Success = false,
                        ErrorMessage =
                            ex.Message
                    };
            }
        }

        private AIExecutionResult
        ExecuteSalesPeriod(
            AIIntent intent
        )
        {
            DataTable data =
                ReportsDAL
                .GetSalesByPeriod(
                    intent.Parameters
                    .FromDate,
                    intent.Parameters
                    .ToDate
                );

            return new AIExecutionResult
            {
                Success = true,
                Data = data
            };
        }

        private AIExecutionResult
        ExecuteDailySales()
        {
            return new AIExecutionResult
            {
                Success = true,
                Data =
                    ReportsDAL
                    .GetDailySales()
            };
        }

        private AIExecutionResult
        ExecuteDailySalesSummary()
        {
            return new AIExecutionResult
            {
                Success = true,
                Data =
                    ReportsDAL
                    .GetDailySales()
            };
        }

        private AIExecutionResult
        ExecuteWeeklySalesSummary()
        {
            return new AIExecutionResult
            {
                Success = true,
                Data =
                    ReportsDAL
                    .GetWeeklySales()
            };
        }

        private AIExecutionResult
        ExecuteMonthlySalesSummary()
        {
            return new AIExecutionResult
            {
                Success = true,
                Data =
                    ReportsDAL
                    .GetMonthlySales()
            };
        }

        private AIExecutionResult
        ExecuteYearlySalesSummary()
        {
            return new AIExecutionResult
            {
                Success = true,
                Data =
                    ReportsDAL
                    .GetYearlySales()
            };
        }

        private AIExecutionResult
        ExecuteSmartSalesOverview()
        {
            return new AIExecutionResult
            {
                Success = true,
                Metadata =
                    new
                    {
                        Daily =
                            ReportsDAL
                            .GetDailySales(),

                        Weekly =
                            ReportsDAL
                            .GetWeeklySales(),

                        Monthly =
                            ReportsDAL
                            .GetMonthlySales()
                    }
            };
        }

        private AIExecutionResult
        ExecutePurchasePeriod(
            AIIntent intent
        )
        {
            return new AIExecutionResult
            {
                Success = true,
                Data =
                    ReportsDAL
                    .GetPurchasesByPeriod(
                        intent.Parameters
                        .FromDate,
                        intent.Parameters
                        .ToDate
                    )
            };
        }

        private AIExecutionResult
        ExecuteDailyPurchaseSummary()
        {
            return new AIExecutionResult
            {
                Success = true,
                Data =
                    ReportsDAL
                    .GetDailyPurchases()
            };
        }

        private AIExecutionResult
        ExecuteWeeklyPurchaseSummary()
        {
            return new AIExecutionResult
            {
                Success = true,
                Data =
                    ReportsDAL
                    .GetWeeklyPurchases()
            };
        }

        private AIExecutionResult
        ExecuteMonthlyPurchaseSummary()
        {
            return new AIExecutionResult
            {
                Success = true,
                Data =
                    ReportsDAL
                    .GetMonthlyPurchases()
            };
        }

        private AIExecutionResult
        ExecuteYearlyPurchaseSummary()
        {
            return new AIExecutionResult
            {
                Success = true,
                Data =
                    ReportsDAL
                    .GetYearlyPurchases()
            };
        }

        private AIExecutionResult
        ExecuteSmartPurchaseOverview()
        {
            return new AIExecutionResult
            {
                Success = true,
                Metadata =
                    new
                    {
                        Daily =
                            ReportsDAL
                            .GetDailyPurchases(),

                        Weekly =
                            ReportsDAL
                            .GetWeeklyPurchases(),

                        Monthly =
                            ReportsDAL
                            .GetMonthlyPurchases()
                    }
            };
        }

        private AIExecutionResult
        ExecuteLeastSellingProducts()
        {
            return new AIExecutionResult
            {
                Success = true,
                Data =
                    ReportsDAL
                    .GetLeastSellingProducts()
            };
        }

        private AIExecutionResult
        ExecuteSlowMovingProducts()
        {
            return new AIExecutionResult
            {
                Success = true,
                Data =
                    ReportsDAL
                    .GetSlowMovingProductsReport()
            };
        }

        private AIExecutionResult
        ExecuteExpensesPeriod(
            AIIntent intent
        )
        {
            return new AIExecutionResult
            {
                Success = true,
                Data =
                    ReportsDAL
                    .GetExpensesReport(
                        intent.Parameters
                        .FromDate,
                        intent.Parameters
                        .ToDate
                    )
            };
        }

        private AIExecutionResult
        ExecuteTopProducts(
            AIIntent intent
        )
        {
            return new AIExecutionResult
            {
                Success = true,
                Data =
                    ReportsDAL
                    .GetTopSellingProducts(
                        intent.Parameters
                        .FromDate,
                        intent.Parameters
                        .ToDate
                    )
            };
        }

        private AIExecutionResult
        ExecuteProductsList()
        {
            return new AIExecutionResult
            {
                Success = true,
                Data =
                    ReportsDAL
                    .GetAllProductsReport()
            };
        }

        private AIExecutionResult
        ExecuteProductsCount()
        {
            return new AIExecutionResult
            {
                Success = true,
                Data =
                    ReportsDAL
                    .GetAllProductsReport()
            };
        }
    }
}