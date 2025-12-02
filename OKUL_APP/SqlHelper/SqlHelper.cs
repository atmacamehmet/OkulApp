using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CedBiletProje.Helpers
{

    class SqlHelper
    {
        private SqlConnection sqlConnection = null;

        public SqlHelper(string sqlConnectionString)
        {
            sqlConnection = new SqlConnection(sqlConnectionString.ToString());
        }

        public void ExecuteNonQuery(string commnadText, Dictionary<string, object> parameters = null)
        {
            int? affected = null;
            SqlCommand sqlCommand = CreateCommand(commnadText, parameters);
            using (sqlCommand.Connection)
            {
                sqlCommand.Connection.Open();
                affected = sqlCommand.ExecuteNonQuery();
                sqlCommand.Connection.Close();
            }
        }

        public DataTable GetTable(string commnadText, Dictionary<string, object> parameters = null)
        {
            DataTable dataTable = new DataTable();
            SqlCommand sqlCommand = CreateCommand(commnadText, parameters);
            using (sqlCommand.Connection)
            {
                sqlCommand.Connection.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = sqlCommand;
                da.Fill(dataTable);
                sqlCommand.Connection.Close();
                return dataTable;
            }
        }

        public object ExecuteScalar(string commnadText, Dictionary<string, object> parameters = null)
        {
            SqlCommand sqlCommand = CreateCommand(commnadText, parameters);
            object value;
            using (sqlCommand.Connection)
            {
                sqlCommand.Connection.Open();
                value = sqlCommand.ExecuteScalar();
                sqlCommand.Connection.Close();
                return value;
            }
        }

        private SqlCommand CreateCommand(string commnadText, Dictionary<string, object> parameters = null)
        {
            SqlCommand sqlCommand = sqlConnection.CreateCommand();
            sqlCommand.CommandText = commnadText;
            sqlCommand.CommandType = CommandType.StoredProcedure;
            AddParametersCommand(sqlCommand, parameters);
            return sqlCommand;
        }

        private void AddParametersCommand(SqlCommand sqlCommand, Dictionary<string, object> parameters = null)
        {
            if (parameters != null)
            {
                foreach (var parameter in parameters)
                {
                    sqlCommand.Parameters.AddWithValue(parameter.Key, parameter.Value);
                }
            }
        }
        public void BulkInsert(DataTable table, string sql_table_name, Dictionary<string, string> columnMappings, string connection)
        {
            using (sqlConnection = new SqlConnection(connection))
            {
                sqlConnection.Open();
                using (SqlBulkCopy bulkCopy = new SqlBulkCopy(sqlConnection))
                {

                    foreach (var columnMapping in columnMappings)
                    {
                        bulkCopy.ColumnMappings.Add(columnMapping.Key, columnMapping.Value);
                    }
                    bulkCopy.DestinationTableName = sql_table_name.ToString();
                    bulkCopy.WriteToServer(table);
                }
                sqlConnection.Close();
                sqlConnection.Dispose();
            }
        }
    }
}