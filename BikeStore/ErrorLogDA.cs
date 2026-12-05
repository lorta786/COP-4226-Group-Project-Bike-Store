
using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace BikeStore
{
    internal class ErrorLogDA
    {
        // Save an error to the database
        public int InsertErrorLog(ErrorLog error)
        {
            using (SqlConnection connection = BaseDA.GetConnection())
            using (SqlCommand command = new SqlCommand(
                "dbo.uspErrorLogInsert", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@UserName", SqlDbType.NVarChar, 128)
                    .Value = error.UserName ?? "Unknown";

                command.Parameters.Add("@ErrorNumber", SqlDbType.Int)
                    .Value = error.ErrorNumber;

                command.Parameters.Add("@ErrorMessage", SqlDbType.NVarChar, 4000)
                    .Value = error.ErrorMessage ?? "";

                command.Parameters.Add("@ErrorProcedure", SqlDbType.NVarChar, 126)
                    .Value = (object?)error.ErrorProcedure ?? DBNull.Value;

                command.Parameters.Add("@ErrorSeverity", SqlDbType.Int)
                    .Value = (object?)error.ErrorSeverity ?? DBNull.Value;

                command.Parameters.Add("@ErrorState", SqlDbType.Int)
                    .Value = (object?)error.ErrorState ?? DBNull.Value;

                command.Parameters.Add("@ErrorLine", SqlDbType.Int)
                    .Value = (object?)error.ErrorLine ?? DBNull.Value;

                connection.Open();

                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        // Search errors by date and time
        public DataTable GetErrorLogs(
            DateTime startDate,
            DateTime endDate)
        {
            DataTable table = new DataTable();

            using (SqlConnection connection = BaseDA.GetConnection())
            using (SqlCommand command = new SqlCommand(
                @"SELECT ErrorLogID, ErrorTime, UserName,
                         ErrorNumber, ErrorMessage, ErrorProcedure,
                         ErrorSeverity, ErrorState, ErrorLine
                  FROM dbo.ErrorLog
                  WHERE ErrorTime >= @StartDate
                    AND ErrorTime <= @EndDate
                  ORDER BY ErrorTime DESC", connection))
            {
                command.Parameters.Add("@StartDate", SqlDbType.DateTime)
                    .Value = startDate;

                command.Parameters.Add("@EndDate", SqlDbType.DateTime)
                    .Value = endDate;

                using (SqlDataAdapter adapter =
                    new SqlDataAdapter(command))
                {
                    adapter.Fill(table);
                }
            }

            return table;
        }
    }
}
