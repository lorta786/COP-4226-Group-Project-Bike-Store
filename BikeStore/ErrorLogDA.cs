
using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace BikeStore
{
    internal class ErrorLogDA
    {
        // Insert error log into database
        public int InsertErrorLog(ErrorLog error)
        {
            if (error == null)
                throw new ArgumentNullException(nameof(error));

            using (SqlConnection connection = BaseDA.GetConnection())
            using (SqlCommand command = new SqlCommand(
                "dbo.uspErrorLogInsert", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@UserName", SqlDbType.NVarChar, 128)
                    .Value = string.IsNullOrWhiteSpace(error.UserName)
                    ? "Unknown" : error.UserName;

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

                object? result = command.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                    throw new InvalidOperationException(
                        "The stored procedure did not return an ErrorLogID.");

                return Convert.ToInt32(result);
            }
        }

        // Search error logs by date and time

        public DataTable GetErrorLogs(
            DateTime startDate,
            DateTime endDate)
        {
            if (startDate > endDate)
                throw new ArgumentException(
                    "Start date cannot be later than end date.");

            DataTable table = new DataTable();

            using (SqlConnection connection = BaseDA.GetConnection())
            using (SqlCommand command = new SqlCommand(
                @"SELECT ErrorLogID, ErrorTime, UserName,
                 ErrorNumber, ErrorMessage, ErrorProcedure,
                 ErrorSeverity, ErrorState, ErrorLine
          FROM dbo.ErrorLog
          WHERE ErrorTime >= @StartDate
            AND ErrorTime < @EndDateExclusive
          ORDER BY ErrorTime DESC", connection))
            {
                command.Parameters.Add("@StartDate", SqlDbType.DateTime2)
                    .Value = startDate;

                command.Parameters.Add("@EndDateExclusive", SqlDbType.DateTime2)
                    .Value = endDate.AddMinutes(1);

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
