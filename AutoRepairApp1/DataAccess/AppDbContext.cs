using System.Configuration;
using System.Data.SqlClient;

namespace AutoRepairApp1.DataAccess // Пространство имён проекта.AutoRepairApp1.DataAccess
{
    public class AppDbContext
    {
        private readonly string _connectionString;

        public AppDbContext()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["AutoRepairDBConnection"].ConnectionString;
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}