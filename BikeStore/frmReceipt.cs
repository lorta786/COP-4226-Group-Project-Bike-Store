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
    }
}