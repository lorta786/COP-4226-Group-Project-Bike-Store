
using System;
using System.Windows.Forms;

namespace BikeStore
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Handle Windows Forms UI thread exceptions
            Application.ThreadException += (sender, e) =>
            {
                ErrorLogService.LogError(e.Exception);

                MessageBox.Show(
                    "An unexpected error occurred:\n" +
                    e.Exception.Message,
                    "Application Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            };

            // Handle non-UI thread exceptions
            AppDomain.CurrentDomain.UnhandledException +=
                (sender, e) =>
                {
                    if (e.ExceptionObject is Exception ex)
                    {
                        ErrorLogService.LogError(ex);
                    }
                };

            Application.Run(new frmLogin());
        }
    }
}
