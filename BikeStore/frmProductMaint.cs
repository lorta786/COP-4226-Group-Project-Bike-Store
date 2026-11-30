using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace BikeStore
{
    /// <summary>
    /// Product maintenance: search, add, edit and delete products.
    /// Uses ProductDA (stored procedures) and shows + logs any error.
    /// </summary>
    public partial class frmProductMaint : Form
    {
        // ID of the product on screen; 0 = a new product not saved yet
        private int currentProductID = 0;

        public frmProductMaint()
        {
            InitializeComponent();
            this.Load += new EventHandler(frmProductMaint_Load);
            cboResults.SelectedIndexChanged += cboResults_SelectedIndexChanged;
        }

        // Fill the Category and Model dropdowns from the database.
        private void frmProductMaint_Load(object? sender, EventArgs e)
        {
            try
            {
                cboCategory.Items.Clear();
                foreach (ProductCategory category in ProductDA.GetCategories())
                    cboCategory.Items.Add(category);

                cboModel.Items.Clear();
                foreach (ProductModel model in ProductDA.GetModels())
                    cboModel.Items.Add(model);
            }
            catch (Exception ex)
            {
                MaintenanceLog.Log(ex, "Product Load");
            }
        }

        // ---------- Validation ------------------------------------------

        private bool IsValidData()
        {
            // Required fields, and prices must be numbers of 0 or more.
            if (!(Validator.IsPresent(txtName, "Name") &&
                  Validator.IsPresent(txtProductNumber, "Product #") &&
                  Validator.IsPresent(txtStandardCost, "Standard cost") &&
                  Validator.IsDecimal(txtStandardCost, "Standard cost") &&
                  Validator.IsWithinRange(txtStandardCost, "Standard cost", 0m, 1000000m) &&
                  Validator.IsPresent(txtListPrice, "List price") &&
                  Validator.IsDecimal(txtListPrice, "List price") &&
                  Validator.IsWithinRange(txtListPrice, "List price", 0m, 1000000m)))
            {
                return false;
            }

            // Weight is optional, but the database requires it to be more than 0 (decimal 8,2).
            if (txtWeight.Text.Trim() != "")
            {
                if (!(Validator.IsDecimal(txtWeight, "Weight") &&
                      Validator.IsWithinRange(txtWeight, "Weight", 0.01m, 999999.99m)))
                {
                    return false;
                }
            }

            // Sell end and discontinued dates are optional, but can't be before sell start.
            if (dtpSellEnd.Checked &&
                !Validator.IsDateOnOrAfter(dtpSellEnd, dtpSellStart, "Sell end date", "the sell start date"))
            {
                return false;
            }

            if (dtpDiscontinued.Checked &&
                !Validator.IsDateOnOrAfter(dtpDiscontinued, dtpSellStart, "Discontinued date", "the sell start date"))
            {
                return false;
            }

            return true;
        }

        // ---------- Moving data between the screen and a Product --------

        private void DisplayProduct(Product product)
        {
            currentProductID = product.ProductID;

            txtName.Text = product.Name;
            txtProductNumber.Text = product.ProductNumber;
            txtColor.Text = product.Color ?? "";
            txtSize.Text = product.Size ?? "";
            txtWeight.Text = product.Weight.HasValue ? product.Weight.Value.ToString("0.00") : "";
            txtStandardCost.Text = product.StandardCost.ToString("0.00");
            txtListPrice.Text = product.ListPrice.ToString("0.00");

            SelectCategory(product.ProductCategoryID);
            SelectModel(product.ProductModelID);

            dtpSellStart.Value = product.SellStartDate;
            SetOptionalDate(dtpSellEnd, product.SellEndDate);
            SetOptionalDate(dtpDiscontinued, product.DiscontinuedDate);
        }

        private void SelectCategory(int? categoryID)
        {
            cboCategory.SelectedIndex = -1;
            for (int i = 0; i < cboCategory.Items.Count; i++)
            {
                if (cboCategory.Items[i] is ProductCategory c && c.ProductCategoryID == categoryID)
                {
                    cboCategory.SelectedIndex = i;
                    break;
                }
            }
        }

        private void SelectModel(int? modelID)
        {
            cboModel.SelectedIndex = -1;
            for (int i = 0; i < cboModel.Items.Count; i++)
            {
                if (cboModel.Items[i] is ProductModel m && m.ProductModelID == modelID)
                {
                    cboModel.SelectedIndex = i;
                    break;
                }
            }
        }

        // A checked date picker means "has a date"; unchecked means NULL.
        private static void SetOptionalDate(DateTimePicker picker, DateTime? date)
        {
            if (date.HasValue)
            {
                picker.Value = date.Value;
                picker.Checked = true;
            }
            else
            {
                picker.Value = DateTime.Today;
                picker.Checked = false;
            }
        }

        private Product GetProductFromScreen()
        {
            return new Product
            {
                ProductID = currentProductID,
                Name = txtName.Text.Trim(),
                ProductNumber = txtProductNumber.Text.Trim(),
                Color = txtColor.Text,
                Size = txtSize.Text,
                Weight = txtWeight.Text.Trim() == "" ? null : Convert.ToDecimal(txtWeight.Text),
                StandardCost = Convert.ToDecimal(txtStandardCost.Text),
                ListPrice = Convert.ToDecimal(txtListPrice.Text),
                ProductCategoryID = (cboCategory.SelectedItem as ProductCategory)?.ProductCategoryID,
                ProductModelID = (cboModel.SelectedItem as ProductModel)?.ProductModelID,
                SellStartDate = dtpSellStart.Value.Date,
                SellEndDate = dtpSellEnd.Checked ? dtpSellEnd.Value.Date : null,
                DiscontinuedDate = dtpDiscontinued.Checked ? dtpDiscontinued.Value.Date : null
            };
        }

        private void ClearProduct()
        {
            string search = txtSearch.Text;
            Validator.ClearScreen(this);
            txtSearch.Text = search;            // keep the search text and results
            currentProductID = 0;
            txtName.Focus();
        }

        // ---------- Buttons ---------------------------------------------

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (!Validator.IsPresent(txtSearch, "Search text"))
                return;

            try
            {
                List<Product> products = ProductDA.Search(txtSearch.Text);

                cboResults.Items.Clear();
                foreach (Product product in products)
                    cboResults.Items.Add(product);

                if (products.Count == 0)
                {
                    MessageBox.Show("No products found for \"" + txtSearch.Text.Trim() + "\".", "Search");
                    ClearProduct();
                }
                else
                {
                    cboResults.SelectedIndex = 0;   // shows the first match
                    if (products.Count > 1)
                        cboResults.DroppedDown = true;
                }
            }
            catch (Exception ex)
            {
                MaintenanceLog.Log(ex, "Product Search");
            }
        }

        private void cboResults_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cboResults.SelectedItem is Product product)
                DisplayProduct(product);
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            cboResults.SelectedIndex = -1;
            ClearProduct();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!IsValidData())
                return;

            Product product = GetProductFromScreen();

            try
            {
                if (product.IsNew)
                {
                    product.ProductID = ProductDA.Insert(product);
                    currentProductID = product.ProductID;
                    cboResults.Items.Add(product);
                    cboResults.SelectedItem = product;
                    MessageBox.Show(product.Name + " was added as product #" + product.ProductID + ".", "Product Saved");
                }
                else if (ProductDA.Update(product))
                {
                    int index = cboResults.SelectedIndex;
                    if (index >= 0)
                        cboResults.Items[index] = product;   // refresh the name in the list
                    MessageBox.Show(product.Name + " was updated.", "Product Saved");
                }
                else
                {
                    MessageBox.Show("This product no longer exists. It may have been deleted.", "Product Not Found");
                }
            }
            catch (Exception ex)
            {
                // e.g. a duplicate Name or Product #
                MaintenanceLog.Log(ex, "Product Save");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (currentProductID == 0)
            {
                MessageBox.Show("Search for and select a product before deleting.", "Delete");
                txtSearch.Focus();
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Delete " + txtName.Text + "?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
                return;

            try
            {
                ProductDA.Delete(currentProductID);

                if (cboResults.SelectedIndex >= 0)
                    cboResults.Items.RemoveAt(cboResults.SelectedIndex);
                cboResults.SelectedIndex = -1;
                ClearProduct();
                MessageBox.Show("Product deleted.", "Delete");
            }
            catch (Exception ex)
            {
                // e.g. "This product has been sold and can't be deleted."
                MaintenanceLog.Log(ex, "Product Delete");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            cboResults.Items.Clear();
            Validator.ClearScreen(this);
            currentProductID = 0;
            txtSearch.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
