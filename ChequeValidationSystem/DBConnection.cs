using Microsoft.Data.SqlClient;

namespace ChequeValidationSystem
{
    public class DBConnection
    {
        public static SqlConnection GetConnection()
        {
            string connectionString =
            @"Data Source=IDEAPAD_Himara\SQLEXPRESS;
            Initial Catalog=ChequeValidationDB;
            Integrated Security=True;
            TrustServerCertificate=True";

            return new SqlConnection(connectionString);
        }
    }
}