
using MySql.Data.MySqlClient;

namespace SistemaSupermercado
{
    public class Database
    {
        public static MySqlConnection GetConnection()
        {
            string connectionString =
                "server=localhost;database=supermercado;uid=root;pwd=123456;";

            return new MySqlConnection(connectionString);
        }
    }
}
