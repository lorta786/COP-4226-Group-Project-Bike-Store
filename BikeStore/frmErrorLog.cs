
using System;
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

        private void frmErrorLog_Load(object sender, EventArgs e)
        {
            dtpStartDate.Value = DateTime.Today;
            dtpEndDate.Value = DateTime.Today;

            mtxtStartTime.Text = "00:00";
            mtxtEndTime.Text = "23:59";

            dgvErrorLogs.ReadOnly = true;
            dgvErrorLogs.AllowUserToAddRows = false;
            dgvErrorLogs.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }

        private bool ValidateSearch()
        {
            if (!TimeSpan.TryParse(
                mtxtStartTime.Text, out TimeSpan startTime) ||
                !TimeSpan.TryParse(
                mtxtEndTime.Text, out TimeSpan endTime))
            {
                MessageBox.Show("Please enter valid times.");
                return false;
            }

            if (startTime < TimeSpan.Zero ||
                endTime < TimeSpan.Zero ||
                startTime >= TimeSpan.FromDays(1) ||
                endTime >= TimeSpan.FromDays(1))
            {
                MessageBox.Show(
                    "Time must be between 00:00 and 23:59.");
                return false;
            }

            DateTime start =
                dtpStartDate.Value.Date + startTime;

            DateTime end =
                dtpEndDate.Value.Date + endTime;

            if (start > end)
            {
                MessageBox.Show(
                    "Start date and time cannot be later than end date and time.");
                return false;
            }

            return true;
        }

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

                dgvErrorLogs.DataSource =
                    errorLogDA.GetErrorLogs(startDate, endDate);

                if (dgvErrorLogs.Rows.Count == 0)
                {
                    MessageBox.Show("No error logs found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to search error logs: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            dtpStartDate.Value = DateTime.Today;
            dtpEndDate.Value = DateTime.Today;

            mtxtStartTime.Text = "00:00";
            mtxtEndTime.Text = "23:59";

            dgvErrorLogs.DataSource = null;
            dgvErrorLogs.ClearSelection();
        }

        private void grpErrorDetails_Enter(object sender, EventArgs e)
        {

        }
    }
}
