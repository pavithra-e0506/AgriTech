using Microsoft.Data.SqlClient;

namespace AgriTechPlatform.App.Util
{
    public static class DBConnection
    {
        private static SqlConnection? _connection;

        public static SqlConnection GetConnection()
        {
            string connectionString = PropertyUtil.GetConnectionString();

            if (_connection == null || string.IsNullOrEmpty(_connection.ConnectionString))
            {
                _connection = new SqlConnection(connectionString);
            }

            return _connection;
        }

        public static SqlConnection CreateOpenConnection()
        {
            var conn = new SqlConnection(PropertyUtil.GetConnectionString());
            conn.Open();
            return conn;
        }
    }
}