using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Header;
using Microsoft.Data.SqlClient;

namespace BikeStore
{
    public partial class frmReceipt : Form
    {
        private BindingList<CartItem> _receiptItems = new();

        public frmReceipt(
            BindingList<CartItem> receiptItems,
            string customerName,
            int customerID,
            string companyName,
            decimal subtotal,
            decimal tax,
            decimal total,
            int orderID)
        {
            InitializeComponent();

            _receiptItems = receiptItems ?? new BindingList<CartItem>();

            receiptItemList.DataSource = _receiptItems;
            customerTextBox.Text = customerName;
            companyTextBox.Text = companyName;
            ordernumTextBox.Text = orderID.ToString();
            sbtotalTextBox.Text = subtotal.ToString("C");
            taxTextBox.Text = tax.ToString("C");
            totalTextBox.Text = total.ToString("C");

            InitializeReceiptGrid();

            ordateTextBox.Text = DateTime.Today.ToString("MM/dd/yyyy");

            var (shipDate, shipMethod) = GetOrderShippingInfo(orderID);
            shipdateTextBox.Text = shipDate.HasValue
                ? shipDate.Value.ToString("MM/dd/yyyy")
                : string.Empty;
            shipmethodTextBox.Text = string.IsNullOrWhiteSpace(shipMethod)
                ? string.Empty
                : shipMethod;
        }

        private static (DateTime? ShipDate, string? ShipMethod) GetOrderShippingInfo(int salesOrderID)
        {
            using var connection = BaseDA.GetConnection();
            connection.Open();

            using var command = new SqlCommand(
                "SELECT ShipDate, ShipMethod FROM SalesLT.SalesOrderHeader WHERE SalesOrderID = @SalesOrderID",
                connection);

            command.Parameters.Add("@SalesOrderID", SqlDbType.Int).Value = salesOrderID;

            using var reader = command.ExecuteReader();
            if (!reader.Read())
                return (null, null);

            DateTime? shipDate = reader["ShipDate"] == DBNull.Value
                ? null
                : Convert.ToDateTime(reader["ShipDate"]);

            string? shipMethod = reader["ShipMethod"] == DBNull.Value
                ? null
                : reader["ShipMethod"]?.ToString();

            return (shipDate, shipMethod);
        }

        private void InitializeReceiptGrid()
        {
            receiptItemList.AutoGenerateColumns = false;
            receiptItemList.AllowUserToAddRows = false;
            receiptItemList.AllowUserToDeleteRows = false;
            receiptItemList.ReadOnly = true;
            receiptItemList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            receiptItemList.MultiSelect = false;
            receiptItemList.RowHeadersVisible = false;
            receiptItemList.DataSource = _receiptItems;
            receiptItemList.ClearSelection();
            receiptItemList.CurrentCell = null;
            receiptItemList.Enabled = false;

            receiptItemList.Columns.Clear();

            receiptItemList.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(CartItem.ProductNumber),
                HeaderText = "Product #",
                Width = 115
            });

            receiptItemList.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(CartItem.ProductName),
                HeaderText = "Name",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            receiptItemList.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(CartItem.Quantity),
                HeaderText = "Qty",
                Width = 65,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            receiptItemList.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(CartItem.UnitPrice),
                HeaderText = "Unit Price",
                Width = 110,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "C2",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });

            receiptItemList.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(CartItem.ListPrice),
                HeaderText = "List Price",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "C2",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void printBtn_Click(object sender, EventArgs e)
        {
            using SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*",
                DefaultExt = "csv",
                AddExtension = true,
                Title = "Save Receipt As",
                FileName = $"Receipt_{ordernumTextBox.Text.Trim()}.csv"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = saveFileDialog.FileName;
                try
                {
                    StringBuilder csvContent = new StringBuilder();
                    csvContent.AppendLine("Field,Value");
                    csvContent.AppendLine($"Order #,{EscapeCsvField(ordernumTextBox.Text)}");
                    csvContent.AppendLine($"Customer Name,{EscapeCsvField(customerTextBox.Text)}");
                    csvContent.AppendLine($"Company Name,{EscapeCsvField(companyTextBox.Text)}");
                    csvContent.AppendLine($"Order Date,{EscapeCsvField(ordateTextBox.Text)}");
                    csvContent.AppendLine($"Ship Date,{EscapeCsvField(shipdateTextBox.Text)}");
                    csvContent.AppendLine($"Ship Method,{EscapeCsvField(shipmethodTextBox.Text)}");
                    csvContent.AppendLine();

                    csvContent.AppendLine("Product #,Name,Qty,Unit Price,List Price");
                    foreach (var item in _receiptItems)
                    {
                        csvContent.AppendLine(
                            $"{EscapeCsvField(item.ProductNumber)}," +
                            $"{EscapeCsvField(item.ProductName)}," +
                            $"{item.Quantity}," +
                            $"{EscapeCsvField(item.UnitPrice.ToString("C2"))}," +
                            $"{EscapeCsvField(item.ListPrice.ToString("C2"))}");
                    }
                    csvContent.AppendLine();

                    csvContent.AppendLine($"Subtotal,{EscapeCsvField(sbtotalTextBox.Text)}");
                    csvContent.AppendLine($"Tax,{EscapeCsvField(taxTextBox.Text)}");
                    csvContent.AppendLine($"Total,{EscapeCsvField(totalTextBox.Text)}");

                    File.WriteAllText(filePath, csvContent.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));

                    MessageBox.Show($"Receipt saved successfully to {filePath}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error saving receipt: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static string EscapeCsvField(string field)
        {
            if (field.Contains(",") || field.Contains("\"") || field.Contains("\n"))
            {
                field = field.Replace("\"", "\"\"");
                return $"\"{field}\"";
            }
            return field;
        }
    }
}