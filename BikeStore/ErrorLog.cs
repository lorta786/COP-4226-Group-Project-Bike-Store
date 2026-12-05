
using System;

namespace BikeStore
{
    public class ErrorLog
    {
        public int ErrorLogID { get; set; }

        public DateTime ErrorTime { get; set; }

        public string UserName { get; set; } = string.Empty;

        public int ErrorNumber { get; set; }

        public string ErrorMessage { get; set; } = string.Empty;

        public string? ErrorProcedure { get; set; }

        public int? ErrorSeverity { get; set; }

        public int? ErrorState { get; set; }

        public int? ErrorLine { get; set; }
    }
}
