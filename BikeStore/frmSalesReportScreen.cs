using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ClosedXML.Excel;

namespace BikeStore
{
    public partial class frmSalesReportScreen : Form
    {
        public frmSalesReportScreen()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(fileTextBox.Text))
            {
                MessageBox.Show("Please select a file path to save the sales report.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DateTime startDate = dateTimePicker1.Value.Date;
            DateTime endDate = dateTimePicker2.Value.Date;

            if (startDate > endDate)
            {
                MessageBox.Show("Start date cannot be later than end date.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string filePath = fileTextBox.Text;

            if (!string.Equals(Path.GetExtension(filePath), ".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                filePath = Path.ChangeExtension(filePath, ".xlsx");
                fileTextBox.Text = filePath;
            }

            try
            {
                DataTable salesData = generateSalesReport(startDate, endDate);

                if (salesData.Rows.Count == 0)
                {
                    MessageBox.Show("No sales data found for the selected date range.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                ExportDataTableToXlsx(salesData, filePath);

                if (MessageBox.Show("Sales report generated successfully. Do you want to open the file?", "Success", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                    {
                        FileName = filePath,
                        UseShellExecute = true
                    });
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while generating the sales report: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static DataTable generateSalesReport(DateTime startDate, DateTime endDate)
        {
            const string query = @"
                SELECT
                    c.CustomerID,
                    c.FirstName,
                    c.LastName,
                    soh.*
                FROM SalesLT.SalesOrderHeader AS soh
                LEFT JOIN SalesLT.Customer AS c
                    ON soh.CustomerID = c.CustomerID
                WHERE CAST(soh.OrderDate AS DATE)
                    BETWEEN @OrderDate AND @ShipDate
                ORDER BY soh.SalesOrderID;";

            using var connection = BaseDA.GetConnection();
            using var command = new SqlCommand(query, connection);

            command.Parameters.Add("@OrderDate", SqlDbType.Date).Value = startDate.Date;
            command.Parameters.Add("@ShipDate", SqlDbType.Date).Value = endDate.Date;

            using var adapter = new SqlDataAdapter(command);
            DataTable salesData = new DataTable();
            adapter.Fill(salesData);
            salesData.Columns.Remove("CustomerID1");
            return salesData;
        }

        private static void ExportDataTableToXlsx(DataTable table, string filePath)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Sales Orders");


            for (int col = 0; col < table.Columns.Count; col++)
            {
                var headerCell = worksheet.Cell(1, col + 1);
                headerCell.Value = table.Columns[col].ColumnName;
                headerCell.Style.Font.Bold = true;
            }


            for (int row = 0; row < table.Rows.Count; row++)
            {
                for (int col = 0; col < table.Columns.Count; col++)
                {
                    object rawValue = table.Rows[row][col];
                    var cell = worksheet.Cell(row + 2, col + 1);

                    if (rawValue == DBNull.Value)
                    {
                        cell.Value = Blank.Value;
                        continue;
                    }

                    switch (rawValue)
                    {
                        case DateTime dt:
                            cell.Value = dt;
                            cell.Style.DateFormat.Format = "mm-dd-yyyy hh:mm";
                            break;
                        case decimal dec:
                            cell.Value = dec;
                            cell.Style.NumberFormat.Format = "$#,##0.00";
                            break;
                        case int i:
                            cell.Value = i;
                            break;
                        case short s:
                            cell.Value = s;
                            break;
                        case byte b:
                            cell.Value = b;
                            break;
                        case bool flag:
                            cell.Value = flag;
                            break;
                        default:
                            cell.Value = rawValue.ToString();
                            break;
                    }
                }
            }

            worksheet.Columns().AdjustToContents();
            workbook.SaveAs(filePath);
        }

        private void browseButton_Click(object sender, EventArgs e)
        {
            using var saveFileDialog = new SaveFileDialog()
            {
                Filter = "Excel Files|*.xlsx;*.xls",
                Title = "Save Sales Report",
                DefaultExt = "xlsx",
                FileName = "SalesReport_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx",
                AddExtension = true,
                OverwritePrompt = true
            };

            if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                fileTextBox.Text = saveFileDialog.FileName;
            }

        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
