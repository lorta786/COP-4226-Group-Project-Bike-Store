using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace BikeStore
{
    // Shows an error to the user AND saves it to dbo.ErrorLog
    // (through dbo.uspErrorLogInsert), as the requirements ask.
    public static class MaintenanceLog
    {
        public static void Log(Exception ex, string source)
        {
            MessageBox.Show(FriendlyMessage(ex), source + " Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);

            try
            {
                SqlException? sqlEx = ex as SqlException;

                using SqlConnection connection = BaseDA.GetConnection();
                using SqlCommand command = new SqlCommand("dbo.uspErrorLogInsert", connection);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@UserName", SqlDbType.NVarChar, 128).Value = Environment.UserName;
                command.Parameters.Add("@ErrorNumber", SqlDbType.Int).Value = sqlEx?.Number ?? 0;
                command.Parameters.Add("@ErrorMessage", SqlDbType.NVarChar, 4000).Value = Truncate(ex.Message, 4000);
                command.Parameters.Add("@ErrorProcedure", SqlDbType.NVarChar, 126).Value =
                    Truncate(sqlEx?.Procedure is { Length: > 0 } proc ? proc : source, 126);
                command.Parameters.Add("@ErrorSeverity", SqlDbType.Int).Value =
                    sqlEx != null ? (object)(int)sqlEx.Class : DBNull.Value;
                command.Parameters.Add("@ErrorState", SqlDbType.Int).Value =
                    sqlEx != null ? (object)(int)sqlEx.State : DBNull.Value;
                command.Parameters.Add("@ErrorLine", SqlDbType.Int).Value =
                    sqlEx != null ? (object)sqlEx.LineNumber : DBNull.Value;

                connection.Open();
                command.ExecuteNonQuery();
            }
            catch
            {
                // If the database itself is unreachable, the message above
                // was still shown; there is nowhere else to save the error.
            }
        }

        // Turns database errors into plain messages for the user.
        public static string FriendlyMessage(Exception ex)
        {
            if (ex is SqlException sqlEx)
            {
                if (sqlEx.Number >= 50000)              // our own THROW messages
                    return sqlEx.Message;
                if (sqlEx.Number == 2627 || sqlEx.Number == 2601)
                    return "That name or number is already used by another record.";
                if (sqlEx.Number == 547)
                    return "This record is used elsewhere in the database, so the change was refused.";
                return "A database error occurred: " + sqlEx.Message;
            }
            return ex.Message;
        }

        private static string Truncate(string text, int max) =>
            text.Length <= max ? text : text.Substring(0, max);
    }
}
