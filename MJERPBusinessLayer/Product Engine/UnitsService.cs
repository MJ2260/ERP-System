using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;
using MJERPDataLayer;

namespace MJERPBusinessLayer.Product_Engine
{
    public class UnitsService
    {
        public static List<Unit> GetAllUnits()
        {
            return UnitsDAL.GetAllUnits();
        }
        public static Unit GetUnitByID(int id)
        {
            return UnitsDAL.GetUnitByID(id);
        }
        public OperationResult CreateUnit(Unit unit)
        {
            if (unit == null)
                return OperationResult.Fail("بيانات الوحدة غير صالحة");

            unit.UnitName = unit.UnitName?.Trim();
            unit.UnitSymbol = string.IsNullOrWhiteSpace(unit.UnitSymbol)
                                ? null
                                : unit.UnitSymbol.Trim();

            if (string.IsNullOrWhiteSpace(unit.UnitName))
                return OperationResult.Fail("اسم الوحدة مطلوب");

            if (UnitsDAL.UnitExistsByName(unit.UnitName))
                return OperationResult.Fail("اسم الوحدة موجود بالفعل");

            if (unit.UnitSymbol != null && UnitsDAL.UnitSymbolExistsByName(unit.UnitSymbol))
                return OperationResult.Fail("رمز الوحدة موجود بالفعل");

            unit.IsActive = true;
            unit.CreatedDate = DateTime.Now;

            int id = UnitsDAL.Insert(unit);

            if (id <= 0)
                return OperationResult.Fail("فشل في إضافة الوحدة");

            unit.UnitID = id;

            return OperationResult.Ok("تمت إضافة الوحدة بنجاح");
        }
        public OperationResult UpdateUnit(Unit unit)
        {
            if (unit.UnitID <= 0)
                return OperationResult.Fail("معرف الوحدة غير صالح");

            unit.UnitName = unit.UnitName?.Trim();
            unit.UnitSymbol = string.IsNullOrWhiteSpace(unit.UnitSymbol)
                                ? null
                                : unit.UnitSymbol.Trim();

            if (string.IsNullOrWhiteSpace(unit.UnitName))
                return OperationResult.Fail("اسم الوحدة مطلوب");

            if (UnitsDAL.UnitExistsByNameExceptID(unit))
                return OperationResult.Fail("اسم الوحدة موجود بالفعل");

            if (unit.UnitSymbol != null &&
                UnitsDAL.UnitExistsByNameExceptID(unit))
                return OperationResult.Fail("رمز الوحدة موجود بالفعل");

            bool updated = UnitsDAL.Update(unit);

            if (!updated)
                return OperationResult.Fail("فشل في تحديث الوحدة");

            return OperationResult.Ok("تم تحديث الوحدة بنجاح");
        }

        public OperationResult ActivateUnit(int unitID)
        {
            if (unitID <= 0)
                return OperationResult.Fail("معرف الوحدة غير صالح");

            bool activated = UnitsDAL.SetUnitActiveStatus(unitID, true);

            if (!activated)
                return OperationResult.Fail("فشل في تفعيل الوحدة");

            return OperationResult.Ok("تم تفعيل الوحدة");
        }

        public OperationResult DeactivateUnit(int unitID)
        {
            if (unitID <= 0)
                return OperationResult.Fail("معرف الوحدة غير صالح");

            bool deactivated = UnitsDAL.SetUnitActiveStatus(unitID, false);

            if (!deactivated)
                return OperationResult.Fail("فشل في تعطيل الوحدة");

            return OperationResult.Ok("تم تعطيل الوحدة");
        }
    }
}
