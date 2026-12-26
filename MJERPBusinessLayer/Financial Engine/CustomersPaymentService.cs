using System;
using System.Data.SqlClient;
using Entities;
using MJERPBusinessLayer.Core;
using Shared.DTOs;
using MJERPDataLayer;
using static MJERPBusinessLayer.Security;


namespace MJERPBusinessLayer.Financial_Engine
{
    public class CustomersPaymentService
    {
        public OperationResult CreateCustomerPayment(CustomerPaymentDto dto)
        {
            if (dto == null)
                return OperationResult.Fail("بيانات الدفع غير صالحة");

            if (dto.CashBoxID <= 0)
                return OperationResult.Fail("لا يمكن استلام دفعة نقدية على صندوق الدين");

            if (dto.Amount <= 0)
                return OperationResult.Fail("يجب أن يكون مبلغ الدفع أكبر من صفر");

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnectionString))
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                     
                        var customer = CustomerIService.GetCustomerByID(dto.CustomerID);
                        if (customer == null)
                            return OperationResult.Fail("العميل المحدد غير موجود");

                     
                        var cashBox = CashBoxesService.GetCashBoxByID(dto.CashBoxID);
                        if (cashBox == null)
                            return OperationResult.Fail("الصندوق المحدد غير موجود");

                      
                        var user = UsersService.GetUserById(Session.CurrentUser.UserID);
                        if (user == null)
                            return OperationResult.Fail("المستخدم غير موجود");

                        // 🔹 التحقق من رصيد العميل
                        var balance = FinancialTransactionsService.GetCustomerBalance(dto.CustomerID);
                        if (!dto.AllowOverPayment && dto.Amount > balance)
                        {
                            return OperationResult.Fail("لا يمكن دفع مبلغ أكبر من الدين");
                        }
                        // 🔹 إنشاء الحركة المالية
                        var financial = new FinancialTransaction
                        {
                            CustomerID = dto.CustomerID,
                            Amount = dto.Amount,
                            CashBoxID = dto.CashBoxID,
                            CreatedByUserID = Session.CurrentUser.UserID,
                            Notes = dto.Notes,
                            TransactionDate = DateTime.Now,
                            FinancialTransactionTypeID =8
                        };

                        var financialService = new FinancialTransactionsService();
                        var result = financialService.CreateFinancialTransaction(financial, connection, transaction);

                        if (!result.Success)
                        {
                            transaction.Rollback();
                            return OperationResult.Fail(result.Message);
                        }

                        transaction.Commit();
                        return OperationResult.Ok("تم تسجيل دفعة العميل بنجاح");
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        return OperationResult.Fail("حدث خطأ غير متوقع أثناء تسجيل الدفعة");
                    }
                }
            }

        }

    }
}
