using ShoeStore.Views;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace ShoeStore
{
    static class Program
    {
        [STAThread]
        static void Main()

        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string sqlFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ShoeStoreDB.sql");

            // --- Kết nối đến master để tạo DB nếu chưa có ---
            string masterConn = @"Data Source=.\SQLEXPRESS;Initial Catalog=master;Integrated Security=True;TrustServerCertificate=True";

            try
            {
                SqlRunner.ExecuteSqlFile(masterConn, sqlFile);
            }
            catch
            {

            }


            Application.Run(new frmDangNhap());

        }
    }
}
