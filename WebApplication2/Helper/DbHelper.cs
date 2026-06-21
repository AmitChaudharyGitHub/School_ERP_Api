using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace WebApplication2.Helper
{
  public class DbHelper
  {
    private readonly string _connectionString;

    public DbHelper()
    {
      _connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
    }

    public DataTable ExecuteProcedure(string procedureName, Dictionary<string, object> parameters)
    {
      using (SqlConnection con = new SqlConnection(_connectionString))
      using (SqlCommand cmd = new SqlCommand(procedureName, con))
      {
        cmd.CommandType = CommandType.StoredProcedure;

        if (parameters != null)
        {
          foreach (var param in parameters)
          {
            cmd.Parameters.AddWithValue("@" + param.Key,
                param.Value ?? DBNull.Value);
          }
        }

        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);

        return dt;
      }
    }

    public void ExecuteNonQuery(string procedureName, Dictionary<string, object> parameters)
    {
      using (SqlConnection con = new SqlConnection(_connectionString))
      using (SqlCommand cmd = new SqlCommand(procedureName, con))
      {
        cmd.CommandType = CommandType.StoredProcedure;

        foreach (var param in parameters)
        {
          cmd.Parameters.AddWithValue("@" + param.Key,
              param.Value ?? DBNull.Value);
        }

        con.Open();
        cmd.ExecuteNonQuery();
      }
    }
  }
}