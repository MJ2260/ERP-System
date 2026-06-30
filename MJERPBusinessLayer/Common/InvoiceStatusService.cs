using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;
using MJERPDataLayer;

namespace MJERPBusinessLayer.Common
{
    public class InvoiceStatusService
    {
            public static List<InvoiceStatus> GetAll()
            {
                return InvoiceStatusDAL.GetAll();
            }

            public static InvoiceStatus GetByID(int id)
            {
                return InvoiceStatusDAL.GetByID(id);
            }

            public OperationResult CreateStatus(InvoiceStatus status)
            {
                if (status == null)
                    return OperationResult.Fail("بيانات الحالة غير صالحة");

                if (string.IsNullOrWhiteSpace(status.Name))
                    return OperationResult.Fail("اسم الحالة مطلوب");

                var existing = InvoiceStatusDAL.GetAll()
                    .Find(x => x.Name.ToLower() == status.Name.ToLower());

                if (existing != null)
                    return OperationResult.Fail("الحالة موجودة مسبقاً");

                int newID = InvoiceStatusDAL.Insert(status);

                if (newID <= 0)
                    return OperationResult.Fail("فشل في إنشاء الحالة");

                status.StatusID = newID;

                return OperationResult.Ok("تم إنشاء الحالة بنجاح");
            }
        }
    
}
