
using System;
using System.Data;
using System.Windows.Forms;

namespace BikeStore
{
    public partial class frmErrorLog : Form
    {
        private readonly ErrorLogDA errorLogDA = new ErrorLogDA();

        public frmErrorLog()
        {
            InitializeComponent();
        }

        // Form Load
        private void frmErrorLog_Load(object sender, EventArgs e)
        {
            dtpStartDate.Value = DateTime.Today;
            dtpEndDate.Value = DateTime.Today;

            mtxtStartTime.Text = "00:00";
            mtxtEndTime.Text = "23:59";

            dgvErrorLogs.ReadOnly = true;
            dgvErrorLogs.AllowUserToAddRows = false;
            dgvErrorLogs.AllowUserToDeleteRows = false;

            dgvErrorLogs.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvErrorLogs.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvErrorLogs.MultiSelect = false;
            dgvErrorLogs.AutoGenerateColumns = true;
        }

        // Validate Search Input
        private bool ValidateSearch()
        {
            // Validate time format
            if (!TimeSpan.TryParse(
                mtxtStartTime.Text, out TimeSpan startTime) ||
                !TimeSpan.TryParse(
                mtxtEndTime.Text, out TimeSpan endTime))
            {
                MessageBox.Show(
                    "Please enter valid times in HH:mm format.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            // Validate time range
            if (startTime < TimeSpan.Zero ||
                endTime < TimeSpan.Zero ||
                startTime >= TimeSpan.FromDays(1) ||
                endTime >= TimeSpan.FromDays(1))
            {
                MessageBox.Show(
                    "Time must be between 00:00 and 23:59.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            // Validate start and end date/time
            if (!ErrorLogValidation.IsValidDateTimeRange(
                dtpStartDate.Value,
                DateTime.Today.Add(startTime),
                dtpEndDate.Value,
                DateTime.Today.Add(endTime)))
            {
                MessageBox.Show(
                    "Start date and time cannot be later than end date and time.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            return true;
        }

        // Search Button
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (!ValidateSearch())
                return;

            try
            {
                DateTime startDate =
                    dtpStartDate.Value.Date +
                    TimeSpan.Parse(mtxtStartTime.Text);

                DateTime endDate =
                    dtpEndDate.Value.Date +
                    TimeSpan.Parse(mtxtEndTime.Text);

                DataTable result =
                    errorLogDA.GetErrorLogs(startDate, endDate);

                dgvErrorLogs.DataSource = result;

                if (result.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "No error logs found.",
                        "Search Results",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                ErrorLogService.LogError(ex);

                MessageBox.Show(
                    "Unable to search error logs:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Clear Button
        private void btnClear_Click(object sender, EventArgs e)
        {
            dtpStartDate.Value = DateTime.Today;
            dtpEndDate.Value = DateTime.Today;

            mtxtStartTime.Text = "00:00";
            mtxtEndTime.Text = "23:59";

            dgvErrorLogs.DataSource = null;
            dgvErrorLogs.ClearSelection();
        }
    }
}
