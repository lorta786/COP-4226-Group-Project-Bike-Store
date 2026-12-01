
using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace BikeStore
{
    internal class ErrorLogDA
    {
        // Save an error to the database
        public void InsertErrorLog(ErrorLog error)
        {
            using (SqlConnection connection = BaseDA.GetConnection())
            {
                using (SqlCommand command = new SqlCommand(
                    "uspErrorLogInsert", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue(
                        "@ErrorDate", error.ErrorDate);

                    command.Parameters.AddWithValue(
                        "@ErrorMessage", error.ErrorMessage ?? "");

                    command.Parameters.AddWithValue(
                        "@ErrorDetails", error.ErrorDetails ?? "");

                    command.Parameters.AddWithValue(
                        "@UserID", error.UserID);

                    command.Parameters.AddWithValue(
                        "@ModuleName", error.ModuleName ?? "");

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        // Get errors within a selected date and time range
        public DataTable GetErrorLogs(DateTime startDate, DateTime endDate)
        {
            DataTable table = new DataTable();

            using (SqlConnection connection = BaseDA.GetConnection())
            {
                using (SqlCommand command = new SqlCommand(
                    "uspErrorLogSearch", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue(
                        "@StartDate", startDate);

                    command.Parameters.AddWithValue(
                        "@EndDate", endDate);

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(command))
                    {
                        adapter.Fill(table);
                    }
                }
            }

            return table;
        }
    }
}
