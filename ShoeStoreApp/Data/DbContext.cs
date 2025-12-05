using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoeStoreApp.Data
{
    public class DbContext
    {
        // ВАЖНО: Замените эту строку подключения на реальные данные вашей БД PostgreSQL
        private const string ConnectionString = "Host=localhost;Port=5432;Database=your_db_name;Username=your_user;Password=your_password";

        public static NpgsqlConnection GetConnection()
        {
            var conn = new NpgsqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        // Метод для выполнения запросов SELECT
        public static DataTable ExecuteQuery(string sql, NpgsqlParameter[] parameters = null)
        {
            var dataTable = new DataTable();
            using (var conn = GetConnection())
            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                using (var adapter = new NpgsqlDataAdapter(cmd))
                {
                    adapter.Fill(dataTable);
                }
            }
            return dataTable;
        }

        // Метод для выполнения запросов INSERT, UPDATE, DELETE
        public static int ExecuteNonQuery(string sql, NpgsqlParameter[] parameters = null)
        {
            using (var conn = GetConnection())
            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
