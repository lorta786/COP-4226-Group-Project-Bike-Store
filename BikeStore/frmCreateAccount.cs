using Microsoft.Data.SqlClient;

namespace BikeStore
{
    public partial class frmCreateAccount : Form
    {
        public frmCreateAccount()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            // 1. Field checks (InputValidation)
            if (!InputValidation.IsRequired(txtFirstName, "First name"))
                return;
            if (!InputValidation.IsRequired(txtLastName, "Last name"))
                return;
            if (!InputValidation.IsRequired(txtUserName, "Username"))
                return;
            if (!InputValidation.IsRequired(txtPassword, "Password"))
                return;
            if (!InputValidation.HasMinLength(txtPassword, "Password", 8))
                return;

            // 2. Build the new user; only the hash and salt of the password are kept
            AppUser user = new()
            {
                FirstName = txtFirstName.Text.Trim(),
                LastName = txtLastName.Text.Trim(),
                UserName = txtUserName.Text.Trim()
            };
            user.SetPassword(txtPassword.Text);

            // 3. Object checks (AppUser.Validate, which includes Person's checks)
            List<string> errors = user.Validate();
            if (errors.Count > 0)
            {
                MessageBox.Show(string.Join("\n", errors), "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 4. The username must not be taken
                if (UserDA.UserNameExists(user.UserName))
                {
                    ShowUserNameTaken();
                    return;
                }

                // 5. Save the account
                UserDA.InsertUser(user);

                MessageBox.Show("Account created for " + user.UserName + ". You can now log in.",
                    "Account Created", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                // Someone took the username between step 4 and step 5
                ShowUserNameTaken();
            }
            catch (Exception ex)
            {
                // Saves the error to dbo.ErrorLog (Cat's ErrorLogService); shows no details
                ErrorLogService.LogError(ex, user.UserName);
                MessageBox.Show("The account could not be created. Please try again.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowUserNameTaken()
        {
            MessageBox.Show("That username is already taken. Please choose another one.",
                "Username Taken", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtUserName.Focus();
            txtUserName.SelectAll();
        }
    }
}