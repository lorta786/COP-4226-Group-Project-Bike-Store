
using System;
using Microsoft.Data.SqlClient;

namespace BikeStore
{
    public static class ErrorLogService
    {
        private static readonly ErrorLogDA errorLogDA =
            new ErrorLogDA();

        public static void LogError(
            Exception exception,
            string userName = "Unknown")
        {
            if (exception == null)
                return;

            try
            {
                ErrorLog error = new ErrorLog
                {
                    UserName = string.IsNullOrWhiteSpace(userName)
                        ? "Unknown" : userName,

                    ErrorNumber = exception is SqlException sqlException
                        ? sqlException.Number
                        : exception.HResult,

                    ErrorMessage = exception.Message,

                    ErrorProcedure = exception is SqlException sqlEx
                        ? sqlEx.Procedure
                        : exception.TargetSite?.Name,

                    ErrorSeverity = exception is SqlException sqlSeverity
                        ? sqlSeverity.Class
                        : null,

                    ErrorState = exception is SqlException sqlState
                        ? sqlState.State
                        : null,

                    ErrorLine = exception is SqlException sqlLine
                        ? sqlLine.LineNumber
                        : null,

                    ErrorTime = DateTime.Now
                };

                errorLogDA.InsertErrorLog(error);
            }
            catch (Exception loggingException)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Error logging failed: " +
                    loggingException.Message);
            }
        }
    }
}
