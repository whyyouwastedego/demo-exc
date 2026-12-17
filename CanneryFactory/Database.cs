using System.Configuration;
using System.Data;
using System.Data.SqlClient;
namespace CanneryFactory {
 internal static class Database {
  internal static string ConnectionString { get { return ConfigurationManager.ConnectionStrings["CanneryDB"].ConnectionString; } }
  internal static DataTable Query(string sql, params SqlParameter[] parameters) {
   using (var c = new SqlConnection(ConnectionString))
   using (var a = new SqlDataAdapter(sql, c)) {
    if (parameters != null) a.SelectCommand.Parameters.AddRange(parameters);
    var t = new DataTable(); a.Fill(t); return t;
   }
  }
  internal static int Execute(string sql, params SqlParameter[] parameters) {
   using (var c = new SqlConnection(ConnectionString))
   using (var cmd = new SqlCommand(sql, c)) {
    if (parameters != null) cmd.Parameters.AddRange(parameters);
    c.Open(); return cmd.ExecuteNonQuery();
   }
  }
  internal static SqlParameter P(string name, object value) { return new SqlParameter(name, value ?? System.DBNull.Value); }
 }
}
