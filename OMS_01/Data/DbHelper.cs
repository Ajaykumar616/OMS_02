using Microsoft.Data.SqlClient;
using System.Data;

namespace OMS_01.Data
{
    public class DbHelper
    {
        private readonly string _connectionString;
        public DbHelper(string connectionString)
        {
              _connectionString = connectionString;
        }
        public SqlDataReader ExecuteReader(string query, SqlParameter[] parameters = null) 
        { 
            
            var conn = new SqlConnection(_connectionString);
            var cmd = new SqlCommand(query, conn);
            if (parameters != null)
                cmd.Parameters.AddRange(parameters);
            conn.Open();
            return cmd.ExecuteReader(CommandBehavior.CloseConnection);
        }
        public int ExecuteNonQuery(string query, SqlParameter[] parameters = null) 
        {
            using var conn = new SqlConnection(_connectionString);
            
            using var cmd = new SqlCommand(query, conn);
            if (parameters != null) cmd.Parameters.AddRange(parameters);
            conn.Open(); 
            return cmd.ExecuteNonQuery();
        }
        public IEnumerable<T> ExecuteReader<T>(string query, SqlParameter[] parameters, Func<SqlDataReader, T> map)
        { 
            var results = new List<T>(); 
            using (var conn = new SqlConnection(_connectionString)) 
            using (var cmd = new SqlCommand(query, conn))
            { 
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);
                conn.Open();
                using (var reader = cmd.ExecuteReader()) 
                { 
                    while (reader.Read()) 
                    { 
                        results.Add(map(reader));
                    } 
                } 
            }
            return results; 
        }

        public T ExecuteSingle<T>(string query, SqlParameter[] parameters, Func<SqlDataReader, T> map) 
        { 
            using (var conn = new SqlConnection(_connectionString)) 
            using (var cmd = new SqlCommand(query, conn))
            { 
                if (parameters != null) cmd.Parameters.AddRange(parameters); 
                conn.Open(); 
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read()) 
                    { 
                        return map(reader); 
                    } 
                } 
            } 
            return default;
        }







    }
}
