using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace BikeStore
{
    // Reads and saves customers through the customer stored procedures.
    public static class CustomerDA
    {
        // uspCustomerSearch: customers whose name or company contains the text
        public static List<Customer> Search(string searchText)
        {
            MaintenanceProcedures.EnsureCreated();
            List<Customer> customers = new List<Customer>();

            using SqlConnection connection = BaseDA.GetConnection();
            using SqlCommand command = new SqlCommand("dbo.uspCustomerSearch", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@SearchText", SqlDbType.NVarChar, 50).Value = searchText.Trim();

            connection.Open();
            using SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                customers.Add(new Customer
                {
                    CustomerID = reader.GetInt32(reader.GetOrdinal("CustomerID")),
                    Title = GetString(reader, "Title"),
                    FirstName = GetString(reader, "FirstName") ?? "",
                    MiddleName = GetString(reader, "MiddleName"),
                    LastName = GetString(reader, "LastName") ?? "",
                    Suffix = GetString(reader, "Suffix"),
                    CompanyName = GetString(reader, "CompanyName"),
                    EmailAddress = GetString(reader, "EmailAddress"),
                    Phone = GetString(reader, "Phone"),
                    SalesPerson = GetString(reader, "SalesPerson")
                });
            }
            return customers;
        }

        // uspCustomerInsert: returns the new CustomerID
        public static int Insert(Customer customer)
        {
            MaintenanceProcedures.EnsureCreated();

            using SqlConnection connection = BaseDA.GetConnection();
            using SqlCommand command = new SqlCommand("dbo.uspCustomerInsert", connection);
            command.CommandType = CommandType.StoredProcedure;
            AddCustomerParameters(command, customer);

            connection.Open();
            object result = command.ExecuteScalar()
                ?? throw new InvalidOperationException("The database did not return a customer ID.");
            return Convert.ToInt32(result);
        }

        // uspCustomerUpdate: returns true if the customer was found and saved
        public static bool Update(Customer customer)
        {
            MaintenanceProcedures.EnsureCreated();

            using SqlConnection connection = BaseDA.GetConnection();
            using SqlCommand command = new SqlCommand("dbo.uspCustomerUpdate", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@CustomerID", SqlDbType.Int).Value = customer.CustomerID;
            AddCustomerParameters(command, customer);

            connection.Open();
            return Convert.ToInt32(command.ExecuteScalar()) > 0;
        }

        // uspCustomerDelete: the procedure refuses if the customer has orders
        public static bool Delete(int customerID)
        {
            MaintenanceProcedures.EnsureCreated();

            using SqlConnection connection = BaseDA.GetConnection();
            using SqlCommand command = new SqlCommand("dbo.uspCustomerDelete", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@CustomerID", SqlDbType.Int).Value = customerID;

            connection.Open();
            return Convert.ToInt32(command.ExecuteScalar()) > 0;
        }

        private static void AddCustomerParameters(SqlCommand command, Customer c)
        {
            command.Parameters.Add("@Title", SqlDbType.NVarChar, 8).Value = DbText(c.Title);
            command.Parameters.Add("@FirstName", SqlDbType.NVarChar, 50).Value = c.FirstName.Trim();
            command.Parameters.Add("@MiddleName", SqlDbType.NVarChar, 50).Value = DbText(c.MiddleName);
            command.Parameters.Add("@LastName", SqlDbType.NVarChar, 50).Value = c.LastName.Trim();
            command.Parameters.Add("@Suffix", SqlDbType.NVarChar, 10).Value = DbText(c.Suffix);
            command.Parameters.Add("@CompanyName", SqlDbType.NVarChar, 128).Value = DbText(c.CompanyName);
            command.Parameters.Add("@EmailAddress", SqlDbType.NVarChar, 50).Value = DbText(c.EmailAddress);
            command.Parameters.Add("@Phone", SqlDbType.NVarChar, 25).Value = DbText(c.Phone);
            command.Parameters.Add("@SalesPerson", SqlDbType.NVarChar, 256).Value = DbText(c.SalesPerson);
        }

        // Empty text is saved as NULL
        private static object DbText(string? value) =>
            string.IsNullOrWhiteSpace(value) ? DBNull.Value : value.Trim();

        private static string? GetString(SqlDataReader reader, string column)
        {
            int i = reader.GetOrdinal(column);
            return reader.IsDBNull(i) ? null : reader.GetString(i);
        }
    }
}
