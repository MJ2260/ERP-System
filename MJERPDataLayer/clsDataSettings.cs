using System;

namespace MJERPDataLayer
{
    public class clsDataSettings
    {

        private static string dbPath = System.IO.Path.Combine(
          Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
          @"MJERP\MJERP_Test.mdf"
      );


        //// مسار الحفظ في ProgramData للعميل
        //private static string dbPath = System.IO.Path.Combine(
        //    Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
        //    @"MJERP\MJERP.mdf"
        //);

        // نص الاتصال الخاص بـ LocalDB
        public static string ConnectionString = $@"Server=(localdb)\MSSQLLocalDB;AttachDbFilename={dbPath};Integrated Security=True;Connect Timeout=30;TrustServerCertificate=True;";
    }
}