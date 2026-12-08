namespace BikeStore
{
    public partial class frmForgotUserName : Form
    {
        public frmForgotUserName()
        {
            InitializeComponent();
        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            // 1. Field check (InputValidation)
            if (!InputValidation.IsRequired(txtUserName, "Username"))
                return;

            string userName = txtUserName.Text.Trim();

            try
            {
                // 2. Is it an active account?
                if (UserDA.UserNameExists(userName))
                {
                    MessageBox.Show("\"" + userName + "\" is an active account. You can log in with it.",
                        "Account Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                }
                else
                {
                    MessageBox.Show("No account uses the username \"" + userName + "\".\n" +
                        "Check the spelling, or use Create Account to make one.",
                        "Account Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUserName.Focus();
                    txtUserName.SelectAll();
                }
            }
            catch (Exception ex)
            {
                ErrorLogService.LogError(ex, userName);
                MessageBox.Show("Unable to check the username right now. Please try again.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}