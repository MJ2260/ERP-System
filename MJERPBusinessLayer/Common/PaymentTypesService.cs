using System;
using System.Collections.Generic;
using Entities;
using MJERPDataLayer;

namespace MJERPBusinessLayer.Common
{
    public class PaymentTypesService
    {
          public static List<PaymentType> GetAll()
            {
                return PaymentTypesDAL.GetAll();
            }

            public static PaymentType GetByID(int id)
            {
                return PaymentTypesDAL.GetPaymentTypeByID(id);
            }

        public OperationResult CreatePaymentType(PaymentType type)
        {
            if (type == null)
                return OperationResult.Fail("بيانات نوع الدفع غير صالحة");

            if (string.IsNullOrWhiteSpace(type.Name))
                return OperationResult.Fail("اسم نوع الدفع مطلوب");

            if (PaymentTypesDAL.PaymentTypeExistsByName(type.Name))
                return OperationResult.Fail("نوع الدفع موجود مسبقاً");

            int newID = PaymentTypesDAL.Insert(type);

            if (newID <= 0)
                return OperationResult.Fail("فشل في إنشاء نوع الدفع");

            type.PaymentTypeID = newID;

            return OperationResult.Ok("تم إنشاء نوع الدفع بنجاح");
        }
    }
    }

