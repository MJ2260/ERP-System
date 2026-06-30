using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;
using MJERPDataLayer;

namespace MJERPBusinessLayer.Inventory_Engine
{
    public class AdjustmentTypesService
    {
        public static List<AdjustmentType> GetAll()
        {
            return AdjustmentTypesDAL.GetAll();
        }

        public static AdjustmentType GetByID(int id)
        {
            return AdjustmentTypesDAL.GetByID(id);
        }

        public OperationResult CreateAdjustmentType(AdjustmentType type)
        {
            if (type == null)
                return OperationResult.Fail("بيانات نوع الجرد غير صالحة");

            if (string.IsNullOrWhiteSpace(type.TypeName))
                return OperationResult.Fail("اسم النوع مطلوب");

            if (AdjustmentTypesDAL.ExistsByName(type.TypeName))
                return OperationResult.Fail("هذا النوع موجود مسبقاً");

            int newID = AdjustmentTypesDAL.Insert(type);

            if (newID <= 0)
                return OperationResult.Fail("فشل في إنشاء النوع");

            type.AdjustmentTypeID = newID;

            return OperationResult.Ok("تم إنشاء نوع الجرد بنجاح");
        }
    }
}
