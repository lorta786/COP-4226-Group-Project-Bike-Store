namespace BikeStore
{
    public partial class frmLogin : Form
    {
        // Error number saved for failed logins (50000+ is the range for app-defined errors)
        private const int LoginFailedErrorNumber = 50001;

        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnLogIn_Click(object sender, EventArgs e)
        {
            // 1. Field checks (InputValidation)
            if (!InputValidation.IsRequired(txtUserName, "Username"))
                return;
            if (!InputValidation.IsRequired(txtPassword, "Password"))
                return;

            string userName = txtUserName.Text.Trim();

            // 2. Look up the user
            AppUser? user;
            try
            {
                user = UserDA.GetUserByName(userName);
            }
            catch (Exception ex)
            {
                ErrorLogService.LogError(ex, userName);
                MessageBox.Show("Unable to log in right now. Please try again.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 3. Same message whether the username or the password is wrong
            if (user == null || !user.CheckPassword(txtPassword.Text))
            {
                LogFailedLogin(userName, user == null ? "unknown username" : "incorrect password");

                MessageBox.Show("The username or password is incorrect.",
                    "Log In Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            // 4. Success: open the main form, then end the app when it closes
            Hide();
            using frmBikeStore mainForm = new();
            mainForm.Text += " - " + user.FullName;
            mainForm.ShowDialog();
            Close();
        }

        // Saves a failed login to dbo.ErrorLog through Cat's ErrorLogDA.
        // Never shows anything and never stops the login screen.
        private static void LogFailedLogin(string userName, string reason)
        {
            try
            {
                ErrorLogDA errorLogDA = new();
                errorLogDA.InsertErrorLog(new ErrorLog
                {
                    UserName = userName,
                    ErrorNumber = LoginFailedErrorNumber,
                    ErrorMessage = "Login failed: " + reason,
                    ErrorProcedure = "Log In"
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Failed-login logging failed: " + ex.Message);
            }
        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            using frmCreateAccount createAccount = new();
            createAccount.ShowDialog();
        }

        private void btnForgotUser_Click(object sender, EventArgs e)
        {
            using frmForgotUserName forgotUserName = new();
            forgotUserName.ShowDialog();
        }

        private void btnForgotPassword_Click(object sender, EventArgs e)
        {
            using frmForgotPassword forgotPassword = new();
            forgotPassword.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void LogIn_Load(object sender, EventArgs e)
        {
        }
    }
}