using System;
using Entities;
using MJERPDataLayer;
using System.Data.SqlClient;

namespace MJERPBusinessLayer.AuditLog_Engine
{
    public class AuditLogService
    {
        public OperationResult CreateAuditLog(AuditLog log, SqlConnection connection, SqlTransaction transaction)
        {
            if (log == null)
                return OperationResult.Fail("بيانات التدقيق غير صالحة");

            if (string.IsNullOrWhiteSpace(log.TableName))
                return OperationResult.Fail("اسم الجدول مطلوب");

            if (log.RecordID <= 0)
                return OperationResult.Fail("المعرف غير صالح");

            if (string.IsNullOrWhiteSpace(log.ActionType))
                return OperationResult.Fail("نوع العملية غير صالح");

            if (log.PerformedByUserID <= 0)
                return OperationResult.Fail("المستخدم غير صالح");

            if (log.ActionDate == default)
                log.ActionDate = DateTime.Now;

            try
            {
                AuditLogDAL auditDAL = new AuditLogDAL();

                auditDAL.Insert(log, connection, transaction);

                return OperationResult.Ok("تم تسجيل العملية بنجاح");
            }
            catch (Exception ex)
            {
                return OperationResult.Fail("فشل تسجيل التدقيق: " + ex.Message);
            }
        }
    }
}
