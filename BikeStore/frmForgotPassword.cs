namespace BikeStore
{
    public partial class frmForgotPassword : Form
    {
        public frmForgotPassword()
        {
            InitializeComponent();
        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            // 1. Field checks (InputValidation)
            if (!InputValidation.IsRequired(txtUserName, "Username"))
                return;
            if (!InputValidation.IsRequired(txtPassword, "New password"))
                return;
            if (!InputValidation.HasMinLength(txtPassword, "New password", 8))
                return;

            string userName = txtUserName.Text.Trim();
            string newPassword = txtPassword.Text;

            try
            {
                // 2. The account must exist
                AppUser? user = UserDA.GetUserByName(userName);
                if (user == null)
                {
                    MessageBox.Show("No account uses the username \"" + userName + "\".",
                        "Account Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUserName.Focus();
                    txtUserName.SelectAll();
                    return;
                }

                // 3. The new password must be different from the current one
                if (user.CheckPassword(newPassword))
                {
                    MessageBox.Show("The new password must be different from your current password.",
                        "Same Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                // 4. Hash the new password (new salt too) and save it
                user.SetPassword(newPassword);
                if (UserDA.UpdatePassword(user))
                {
                    MessageBox.Show("Password changed. You can now log in with your new password.",
                        "Password Changed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                }
                else
                {
                    MessageBox.Show("The password could not be changed. Please try again.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                ErrorLogService.LogError(ex, userName);
                MessageBox.Show("The password could not be changed. Please try again.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}