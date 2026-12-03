using System.Data;
using MySql.Data.MySqlClient;

namespace PharmacyApp
{
    public static class Db
    {
        public static string ConnStr =
            "server=localhost;user=root;password=;database=pharmacy_db;";

        // SELECT -> returns a table
        public static DataTable Query(string sql, params MySqlParameter[] p)
        {
            using (var conn = new MySqlConnection(ConnStr))
            {
                var da = new MySqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddRange(p);
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // INSERT / UPDATE / DELETE
        public static int Execute(string sql, params MySqlParameter[] p)
        {
            using (var conn = new MySqlConnection(ConnStr))
            {
                conn.Open();
                var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddRange(p);
                return cmd.ExecuteNonQuery();
            }
        }

        // Single value (e.g. role, count)
        public static object Scalar(string sql, params MySqlParameter[] p)
        {
            using (var conn = new MySqlConnection(ConnStr))
            {
                conn.Open();
                var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddRange(p);
                return cmd.ExecuteScalar();
            }
        }
    }
}