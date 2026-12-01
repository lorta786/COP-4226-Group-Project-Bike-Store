using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;

namespace BikeStore
{
    public static class OrderDA
    {
        public static int SaveOrder(
            int customerID,
            IEnumerable<CartItem> cartItems,
            string shipMethod = "Standard")
        {
            if (customerID <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(customerID),
                    "A valid customer must be selected.");

            if (cartItems == null)
                throw new ArgumentNullException(nameof(cartItems));

            List<CartItem> items = cartItems.ToList();

            if (items.Count == 0)
                throw new InvalidOperationException(
                    "Cannot save an empty order.");

            if (items.Any(item =>
                string.IsNullOrWhiteSpace(item.ProductNumber) ||
                item.Quantity <= 0 ||
                item.Quantity > short.MaxValue ||
                item.UnitPrice < 0))
            {
                throw new InvalidOperationException(
                    "The cart contains invalid products or quantities.");
            }

            string normalizedShipMethod = string.IsNullOrWhiteSpace(shipMethod)
                ? "Standard"
                : shipMethod.Trim();

            if (normalizedShipMethod.Length > 50)
                throw new ArgumentException(
                    "Ship method cannot exceed 50 characters.",
                    nameof(shipMethod));

            decimal subtotal = items.Sum(item => item.ListPrice);
            decimal tax = Math.Round(
                subtotal * 0.07m,
                2,
                MidpointRounding.AwayFromZero);

            using var connection = BaseDA.GetConnection();
            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                int orderID;

                using (var command = new SqlCommand(
                    "dbo.uspBikeStoreCreateOrder",
                    connection,
                    transaction))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add(
                        "@CustomerID", SqlDbType.Int).Value = customerID;

                    command.Parameters.Add(
                        "@SubTotal", SqlDbType.Money).Value = subtotal;

                    command.Parameters.Add(
                        "@TaxAmt", SqlDbType.Money).Value = tax;

                    command.Parameters.Add(
                        "@ShipMethod", SqlDbType.NVarChar, 50).Value = normalizedShipMethod;

                    object result = command.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                        throw new InvalidOperationException(
                            "The database did not return an order ID.");

                    orderID = Convert.ToInt32(result);
                }

                foreach (CartItem item in items)
                {
                    using var command = new SqlCommand(
                        "dbo.uspBikeStoreAddOrderItem",
                        connection,
                        transaction);

                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add(
                        "@SalesOrderID", SqlDbType.Int).Value = orderID;

                    command.Parameters.Add(
                        "@ProductNumber", SqlDbType.NVarChar, 25)
                        .Value = item.ProductNumber.Trim();

                    command.Parameters.Add(
                        "@OrderQty", SqlDbType.SmallInt)
                        .Value = (short)item.Quantity;

                    command.Parameters.Add(
                        "@UnitPrice", SqlDbType.Money)
                        .Value = item.UnitPrice;

                    command.ExecuteNonQuery();
                }

                transaction.Commit();
                return orderID;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}