namespace Strata.Utility
{
  using System.Data;
  using System.Data.SqlClient;

  public static class Database
  {
    public static string GetDatabaseNameFromConnectionString(string connectionString)
    {
      return new SqlConnectionStringBuilder(connectionString).InitialCatalog;
    }

    public static bool ValidateSqlConnectionString(string connectionString)
    {
      var result = false;

      try
      {
        using (var connection = new SqlConnection(connectionString))
        {
          try
          {
            connection.Open();

            result = connection.State == ConnectionState.Open;
          }
          catch (SqlException) { }
        }
      }
      catch
      {
        // result is already defaulted to false
      }

      return result;
    }
  }
}
