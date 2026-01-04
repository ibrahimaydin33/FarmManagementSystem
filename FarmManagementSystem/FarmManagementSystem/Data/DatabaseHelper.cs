using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient; // SQL kütüphanesini ekledik
using System.Data;

namespace FarmManagementSystem.Data
{
    public class DatabaseHelper
    {
        
        
        

        private static string connectionString = @"Server=AYDIN\MSSQLSERVER02;Database=FarmDB;Integrated Security=True;";

        // Bağlantı nesnesini döndüren fonksiyon
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        // Veri tabanı bağlantısının çalışıp çalışmadığını test eden fonksiyon
        
        public static bool TestConnection()
        {
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open(); // Kapıyı çalıyoruz
                    return true; // Kapı açıldı, bağlantı başarılı
                }
                catch (Exception)
                {
                    return false; // Hata var, kapı açılmadı
                }
            }
        }
    }
}