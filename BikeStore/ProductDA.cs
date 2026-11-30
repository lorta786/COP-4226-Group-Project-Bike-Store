using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace BikeStore
{
    // Reads and saves products through the product stored procedures.
    public static class ProductDA
    {
        // uspProductSearch: products whose name or product number contains the text
        public static List<Product> Search(string searchText)
        {
            MaintenanceProcedures.EnsureCreated();
            List<Product> products = new List<Product>();

            using SqlConnection connection = BaseDA.GetConnection();
            using SqlCommand command = new SqlCommand("dbo.uspProductSearch", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@SearchText", SqlDbType.NVarChar, 50).Value = searchText.Trim();

            connection.Open();
            using SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                products.Add(new Product
                {
                    ProductID = reader.GetInt32(reader.GetOrdinal("ProductID")),
                    Name = reader.GetString(reader.GetOrdinal("Name")),
                    ProductNumber = reader.GetString(reader.GetOrdinal("ProductNumber")),
                    Color = GetString(reader, "Color"),
                    StandardCost = reader.GetDecimal(reader.GetOrdinal("StandardCost")),
                    ListPrice = reader.GetDecimal(reader.GetOrdinal("ListPrice")),
                    Size = GetString(reader, "Size"),
                    Weight = GetDecimal(reader, "Weight"),
                    ProductCategoryID = GetInt(reader, "ProductCategoryID"),
                    ProductModelID = GetInt(reader, "ProductModelID"),
                    SellStartDate = reader.GetDateTime(reader.GetOrdinal("SellStartDate")),
                    SellEndDate = GetDate(reader, "SellEndDate"),
                    DiscontinuedDate = GetDate(reader, "DiscontinuedDate")
                });
            }
            return products;
        }

        // uspProductInsert: returns the new ProductID
        public static int Insert(Product product)
        {
            MaintenanceProcedures.EnsureCreated();

            using SqlConnection connection = BaseDA.GetConnection();
            using SqlCommand command = new SqlCommand("dbo.uspProductInsert", connection);
            command.CommandType = CommandType.StoredProcedure;
            AddProductParameters(command, product);

            connection.Open();
            object result = command.ExecuteScalar()
                ?? throw new InvalidOperationException("The database did not return a product ID.");
            return Convert.ToInt32(result);
        }

        // uspProductUpdate: returns true if the product was found and saved
        public static bool Update(Product product)
        {
            MaintenanceProcedures.EnsureCreated();

            using SqlConnection connection = BaseDA.GetConnection();
            using SqlCommand command = new SqlCommand("dbo.uspProductUpdate", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@ProductID", SqlDbType.Int).Value = product.ProductID;
            AddProductParameters(command, product);

            connection.Open();
            return Convert.ToInt32(command.ExecuteScalar()) > 0;
        }

        // uspProductDelete: the procedure refuses if the product has been sold
        public static bool Delete(int productID)
        {
            MaintenanceProcedures.EnsureCreated();

            using SqlConnection connection = BaseDA.GetConnection();
            using SqlCommand command = new SqlCommand("dbo.uspProductDelete", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@ProductID", SqlDbType.Int).Value = productID;

            connection.Open();
            return Convert.ToInt32(command.ExecuteScalar()) > 0;
        }

        // uspProductCategoryList: fills the Category dropdown
        public static List<ProductCategory> GetCategories()
        {
            MaintenanceProcedures.EnsureCreated();
            List<ProductCategory> categories = new List<ProductCategory>();

            using SqlConnection connection = BaseDA.GetConnection();
            using SqlCommand command = new SqlCommand("dbo.uspProductCategoryList", connection);
            command.CommandType = CommandType.StoredProcedure;

            connection.Open();
            using SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                categories.Add(new ProductCategory
                {
                    ProductCategoryID = reader.GetInt32(0),
                    Name = reader.GetString(1)
                });
            }
            return categories;
        }

        // uspProductModelList: fills the Model dropdown
        public static List<ProductModel> GetModels()
        {
            MaintenanceProcedures.EnsureCreated();
            List<ProductModel> models = new List<ProductModel>();

            using SqlConnection connection = BaseDA.GetConnection();
            using SqlCommand command = new SqlCommand("dbo.uspProductModelList", connection);
            command.CommandType = CommandType.StoredProcedure;

            connection.Open();
            using SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                models.Add(new ProductModel
                {
                    ProductModelID = reader.GetInt32(0),
                    Name = reader.GetString(1)
                });
            }
            return models;
        }

        private static void AddProductParameters(SqlCommand command, Product p)
        {
            command.Parameters.Add("@Name", SqlDbType.NVarChar, 50).Value = p.Name.Trim();
            command.Parameters.Add("@ProductNumber", SqlDbType.NVarChar, 25).Value = p.ProductNumber.Trim();
            command.Parameters.Add("@Color", SqlDbType.NVarChar, 15).Value = DbText(p.Color);
            command.Parameters.Add("@StandardCost", SqlDbType.Money).Value = p.StandardCost;
            command.Parameters.Add("@ListPrice", SqlDbType.Money).Value = p.ListPrice;
            command.Parameters.Add("@Size", SqlDbType.NVarChar, 5).Value = DbText(p.Size);

            SqlParameter weight = command.Parameters.Add("@Weight", SqlDbType.Decimal);
            weight.Precision = 8;
            weight.Scale = 2;
            weight.Value = p.Weight.HasValue ? p.Weight.Value : DBNull.Value;

            command.Parameters.Add("@ProductCategoryID", SqlDbType.Int).Value =
                p.ProductCategoryID.HasValue ? p.ProductCategoryID.Value : DBNull.Value;
            command.Parameters.Add("@ProductModelID", SqlDbType.Int).Value =
                p.ProductModelID.HasValue ? p.ProductModelID.Value : DBNull.Value;
            command.Parameters.Add("@SellStartDate", SqlDbType.DateTime).Value = p.SellStartDate;
            command.Parameters.Add("@SellEndDate", SqlDbType.DateTime).Value =
                p.SellEndDate.HasValue ? p.SellEndDate.Value : DBNull.Value;
            command.Parameters.Add("@DiscontinuedDate", SqlDbType.DateTime).Value =
                p.DiscontinuedDate.HasValue ? p.DiscontinuedDate.Value : DBNull.Value;
        }

        // Empty text is saved as NULL
        private static object DbText(string? value) =>
            string.IsNullOrWhiteSpace(value) ? DBNull.Value : value.Trim();

        private static string? GetString(SqlDataReader reader, string column)
        {
            int i = reader.GetOrdinal(column);
            return reader.IsDBNull(i) ? null : reader.GetString(i);
        }

        private static decimal? GetDecimal(SqlDataReader reader, string column)
        {
            int i = reader.GetOrdinal(column);
            return reader.IsDBNull(i) ? null : reader.GetDecimal(i);
        }

        private static int? GetInt(SqlDataReader reader, string column)
        {
            int i = reader.GetOrdinal(column);
            return reader.IsDBNull(i) ? null : reader.GetInt32(i);
        }

        private static DateTime? GetDate(SqlDataReader reader, string column)
        {
            int i = reader.GetOrdinal(column);
            return reader.IsDBNull(i) ? null : reader.GetDateTime(i);
        }
    }
}
