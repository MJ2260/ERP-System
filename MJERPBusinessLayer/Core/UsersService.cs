using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;
using MJERPDataLayer;

namespace MJERPBusinessLayer.Core
{
    public class UsersService
    {
        public static List<User> GetAllUsers()
        {
            return UsersDAL.GetAllUsers();
        }

        public static User GetUserById(int id)
        {
            return UsersDAL.GetUserById(id);
        }
        public OperationResult CreateUser(User user, string rawPassword)
        {
            if (string.IsNullOrWhiteSpace(user.FullName))
                return OperationResult.Fail("الاسم الكامل مطلوب");

            if (string.IsNullOrWhiteSpace(user.Username))
                return OperationResult.Fail("أسم المستخدم مطلوب");

            if (string.IsNullOrWhiteSpace(rawPassword))
                return OperationResult.Fail("الرقم السري مطلوب");

            if (rawPassword.Length < 6)
                return OperationResult.Fail("يجب ان يكون طول الرمز السري على الاقل 6 أحرف");

            if (UsersDAL.UsernameExists(user.Username))
                return OperationResult.Fail("أسم المستخدم مستخدم بالفعل");

            user.PasswordHash = PasswordHelper.Hash(rawPassword);
            user.CreatedDate = DateTime.Now;
            user.IsActive = true;

            int newId = UsersDAL.Insert(user);

            if (newId <= 0)
                return OperationResult.Fail("حدث خطأ أثناء الحفظ");

            user.UserID = newId;

            return OperationResult.Ok("User created successfully");
        }

        public OperationResult UpdateUser(User user)
        {
            if (user.UserID <= 0)
                return OperationResult.Fail("معرف المستخدم غير صالح");

            if (string.IsNullOrWhiteSpace(user.FullName))
                return OperationResult.Fail("الاسم الكامل مطلوب");

            if (string.IsNullOrWhiteSpace(user.Username))
                return OperationResult.Fail("اسم المستخدم مطلوب");

            // نتأكد إذا الاسم مستخدم من شخص آخر
            if (UsersDAL.UsernameExistsForAnotherUser(user.Username, user.UserID))
                return OperationResult.Fail("اسم المستخدم مستخدم بالفعل");

            bool updated = UsersDAL.Update(user);

            if (!updated)
                return OperationResult.Fail("حدث خطأ أثناء التحديث");

            return OperationResult.Ok("تم تحديث المستخدم بنجاح");
        }

        public OperationResult DeactivateUser(int userId)
        {
            if (userId <= 0)
                return OperationResult.Fail("معرف المستخدم غير صالح");

            bool deactivated = UsersDAL.SetUserActiveStatus(userId, false);

            if (!deactivated)
                return OperationResult.Fail("فشل في تعطيل المستخدم");

            return OperationResult.Ok("تم تعطيل المستخدم بنجاح");
        }

        public OperationResult ActivateUser(int userId)
        {
            if (userId <= 0)
                return OperationResult.Fail("معرف المستخدم غير صالح");

            bool deactivated = UsersDAL.SetUserActiveStatus(userId,true );

            if (!deactivated)
                return OperationResult.Fail("فشل في تفعيل المستخدم");

            return OperationResult.Ok("تم تفعيل المستخدم بنجاح");
        }

        public OperationResult ChangePassword(int userId, string oldPassword, string newPassword)
        {
            if (userId <= 0)
                return OperationResult.Fail("معرف المستخدم غير صالح");

            if (string.IsNullOrWhiteSpace(newPassword))
                return OperationResult.Fail("يجب ادخال الرقم السري الجديد");

            if (newPassword.Length < 6)
                return OperationResult.Fail("الرقم السري يجب ان يكون على الاقل 6 احرف");

            string currentHash = UsersDAL.GetPasswordHash(userId);

            if (currentHash != PasswordHelper.Hash(oldPassword))
                return OperationResult.Fail("الرقم السري الحالي غير صحيح");

            string newHash = PasswordHelper.Hash(newPassword);

            bool updated = UsersDAL.ChangePassword(userId, newHash);

            if (!updated)
                return OperationResult.Fail("حدث خطأ في تغيير الرقم السري");

            return OperationResult.Ok("تم تغيير الرقم السري بنجاح");
        }

        public OperationResult<User> Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                return OperationResult<User>.Fail("اسم المستخدم أو كلمة المرور غير صحيحة");
            }

            User user = UsersDAL.GetUserByUserName(username);

            if (user == null)
                return OperationResult<User>.Fail("اسم المستخدم أو كلمة المرور غير صحيحة");

            if (!user.IsActive)
                return OperationResult<User>.Fail("الحساب معطل، راجع الإدارة");

            string inputHash = PasswordHelper.Hash(password);

            if (user.PasswordHash != inputHash)
                return OperationResult<User>.Fail("اسم المستخدم أو كلمة المرور غير صحيحة");


            return OperationResult<User>.Ok(user, "تم تسجيل الدخول بنجاح");
        }
    }
}
