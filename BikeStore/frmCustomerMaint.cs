using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace BikeStore
{
    /// <summary>
    /// Customer maintenance: search, add, edit and delete customers.
    /// Uses CustomerDA (stored procedures) and shows + logs any error.
    /// </summary>
    public partial class frmCustomerMaint : Form
    {
        public frmCustomerMaint()
        {
            InitializeComponent();
            cboResults.SelectedIndexChanged += cboResults_SelectedIndexChanged;
        }

        // ---------- Validation ------------------------------------------

        private bool IsValidData()
        {
            return Validator.IsPresent(txtFirstName, "First name") &&
                   Validator.IsPresent(txtLastName, "Last name") &&
                   Validator.IsValidEmail(txtEmail, "Email") &&
                   Validator.IsMaskComplete(mtbPhone, "Phone");
        }

        // ---------- Moving data between the screen and a Customer -------

        private void DisplayCustomer(Customer customer)
        {
            txtCustomerID.Text = customer.CustomerID.ToString();

            // Older customers may have a title that isn't in the list (e.g. "Sr.")
            if (!string.IsNullOrWhiteSpace(customer.Title) && !cboTitle.Items.Contains(customer.Title))
                cboTitle.Items.Add(customer.Title);
            cboTitle.SelectedItem = string.IsNullOrWhiteSpace(customer.Title) ? null : customer.Title;

            txtFirstName.Text = customer.FirstName;
            txtMiddleName.Text = customer.MiddleName ?? "";
            txtLastName.Text = customer.LastName;
            txtSuffix.Text = customer.Suffix ?? "";
            txtCompanyName.Text = customer.CompanyName ?? "";
            txtEmail.Text = customer.EmailAddress ?? "";
            txtSalesPerson.Text = customer.SalesPerson ?? "";
            DisplayPhone(customer.Phone);
        }

        // The database stores phones in different formats; show the last 10 digits.
        private void DisplayPhone(string? phone)
        {
            string digits = new string((phone ?? "").Where(char.IsDigit).ToArray());
            mtbPhone.Text = digits.Length >= 10 ? digits.Substring(digits.Length - 10) : "";
        }

        private Customer GetCustomerFromScreen()
        {
            int.TryParse(txtCustomerID.Text, out int id);

            return new Customer
            {
                CustomerID = id,
                Title = cboTitle.SelectedItem?.ToString(),
                FirstName = txtFirstName.Text.Trim(),
                MiddleName = txtMiddleName.Text,
                LastName = txtLastName.Text.Trim(),
                Suffix = txtSuffix.Text,
                CompanyName = txtCompanyName.Text,
                EmailAddress = txtEmail.Text,
                Phone = mtbPhone.MaskCompleted ? mtbPhone.Text : null,
                SalesPerson = txtSalesPerson.Text
            };
        }

        private void ClearCustomer()
        {
            string search = txtSearch.Text;
            Validator.ClearScreen(this);
            txtSearch.Text = search;            // keep the search text and results
            txtFirstName.Focus();
        }

        // ---------- Buttons ---------------------------------------------

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (!Validator.IsPresent(txtSearch, "Search text"))
                return;

            try
            {
                List<Customer> customers = CustomerDA.Search(txtSearch.Text);

                cboResults.Items.Clear();
                foreach (Customer customer in customers)
                    cboResults.Items.Add(customer);

                if (customers.Count == 0)
                {
                    MessageBox.Show("No customers found for \"" + txtSearch.Text.Trim() + "\".", "Search");
                    ClearCustomer();
                }
                else
                {
                    cboResults.SelectedIndex = 0;   // shows the first match
                    if (customers.Count > 1)
                        cboResults.DroppedDown = true;
                }
            }
            catch (Exception ex)
            {
                MaintenanceLog.Log(ex, "Customer Search");
            }
        }

        private void cboResults_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cboResults.SelectedItem is Customer customer)
                DisplayCustomer(customer);
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            cboResults.SelectedIndex = -1;
            ClearCustomer();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!IsValidData())
                return;

            Customer customer = GetCustomerFromScreen();

            try
            {
                if (customer.IsNew)
                {
                    customer.CustomerID = CustomerDA.Insert(customer);
                    txtCustomerID.Text = customer.CustomerID.ToString();
                    cboResults.Items.Add(customer);
                    cboResults.SelectedItem = customer;
                    MessageBox.Show(customer.FullName + " was added as customer #" + customer.CustomerID + ".", "Customer Saved");
                }
                else if (CustomerDA.Update(customer))
                {
                    int index = cboResults.SelectedIndex;
                    if (index >= 0)
                        cboResults.Items[index] = customer;   // refresh the name in the list
                    MessageBox.Show(customer.FullName + " was updated.", "Customer Saved");
                }
                else
                {
                    MessageBox.Show("This customer no longer exists. It may have been deleted.", "Customer Not Found");
                }
            }
            catch (Exception ex)
            {
                MaintenanceLog.Log(ex, "Customer Save");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCustomerID.Text, out int customerID))
            {
                MessageBox.Show("Search for and select a customer before deleting.", "Delete");
                txtSearch.Focus();
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Delete " + txtFirstName.Text + " " + txtLastName.Text + "?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
                return;

            try
            {
                CustomerDA.Delete(customerID);

                if (cboResults.SelectedIndex >= 0)
                    cboResults.Items.RemoveAt(cboResults.SelectedIndex);
                cboResults.SelectedIndex = -1;
                ClearCustomer();
                MessageBox.Show("Customer deleted.", "Delete");
            }
            catch (Exception ex)
            {
                // e.g. "This customer has orders and can't be deleted."
                MaintenanceLog.Log(ex, "Customer Delete");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            cboResults.Items.Clear();
            Validator.ClearScreen(this);
            txtSearch.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
