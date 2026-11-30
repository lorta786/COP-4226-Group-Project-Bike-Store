using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace BikeStore
{
    // Creates (or updates) the maintenance stored procedures in BikeStore.mdf.
    // Runs once per app start, the first time CustomerDA or ProductDA is used,
    // so every group member's copy of the database gets the procedures
    // without running the .sql file by hand.
    // The script below is the same as Databasedocs/MaintenanceProcedures.sql.
    public static class MaintenanceProcedures
    {
        private static bool installed = false;
        private static readonly object installLock = new object();

        public static void EnsureCreated()
        {
            if (installed)
                return;

            lock (installLock)
            {
                if (installed)
                    return;

                using SqlConnection connection = BaseDA.GetConnection();
                connection.Open();

                foreach (string batch in SplitBatches(Script))
                {
                    using SqlCommand command = new SqlCommand(batch, connection);
                    command.ExecuteNonQuery();
                }

                installed = true;
            }
        }

        // Splits the script on lines that contain only GO.
        private static List<string> SplitBatches(string script)
        {
            List<string> batches = new List<string>();
            List<string> current = new List<string>();

            foreach (string line in script.Replace("\r", "").Split('\n'))
            {
                if (line.Trim().Equals("GO", StringComparison.OrdinalIgnoreCase))
                {
                    AddBatch(batches, current);
                    current.Clear();
                }
                else
                {
                    current.Add(line);
                }
            }
            AddBatch(batches, current);
            return batches;
        }

        private static void AddBatch(List<string> batches, List<string> lines)
        {
            string batch = string.Join("\n", lines).Trim();
            if (batch.Contains("CREATE", StringComparison.OrdinalIgnoreCase))
                batches.Add(batch);
        }

        private const string Script = @"
/* =====================================================================
   MaintenanceProcedures.sql  -  Customer and product maintenance
   Owner: Malkijah Gause (Maintenance)

   Safe to run more than once: every procedure uses CREATE OR ALTER.
   The app also runs this same script automatically the first time
   CustomerDA or ProductDA is used (see MaintenanceProcedures.cs), so
   it works even if nobody runs it by hand.
   ===================================================================== */

/* ---------- uspCustomerSearch ---------------------------------------
   Finds customers whose last name, first name or company contains
   the search text.                                                    */
CREATE OR ALTER PROCEDURE dbo.uspCustomerSearch
    @SearchText NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CustomerID, Title, FirstName, MiddleName, LastName, Suffix,
           CompanyName, EmailAddress, Phone, SalesPerson
    FROM SalesLT.Customer
    WHERE LastName    LIKE N'%' + @SearchText + N'%'
       OR FirstName   LIKE N'%' + @SearchText + N'%'
       OR CompanyName LIKE N'%' + @SearchText + N'%'
    ORDER BY LastName, FirstName;
END
GO

/* ---------- uspCustomerInsert ---------------------------------------
   Adds a customer and returns the new CustomerID.
   PasswordHash and PasswordSalt are NOT NULL in the table but are not
   used by the store, so they are saved as empty strings.              */
CREATE OR ALTER PROCEDURE dbo.uspCustomerInsert
    @Title        NVARCHAR(8)   = NULL,
    @FirstName    NVARCHAR(50),
    @MiddleName   NVARCHAR(50)  = NULL,
    @LastName     NVARCHAR(50),
    @Suffix       NVARCHAR(10)  = NULL,
    @CompanyName  NVARCHAR(128) = NULL,
    @EmailAddress NVARCHAR(50)  = NULL,
    @Phone        NVARCHAR(25)  = NULL,
    @SalesPerson  NVARCHAR(256) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO SalesLT.Customer
        (Title, FirstName, MiddleName, LastName, Suffix, CompanyName,
         EmailAddress, Phone, SalesPerson, PasswordHash, PasswordSalt)
    VALUES
        (@Title, @FirstName, @MiddleName, @LastName, @Suffix, @CompanyName,
         @EmailAddress, @Phone, @SalesPerson, '', '');

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS CustomerID;
END
GO

/* ---------- uspCustomerUpdate ---------------------------------------
   Saves changes to a customer. Returns rows changed (1 or 0).         */
CREATE OR ALTER PROCEDURE dbo.uspCustomerUpdate
    @CustomerID   INT,
    @Title        NVARCHAR(8)   = NULL,
    @FirstName    NVARCHAR(50),
    @MiddleName   NVARCHAR(50)  = NULL,
    @LastName     NVARCHAR(50),
    @Suffix       NVARCHAR(10)  = NULL,
    @CompanyName  NVARCHAR(128) = NULL,
    @EmailAddress NVARCHAR(50)  = NULL,
    @Phone        NVARCHAR(25)  = NULL,
    @SalesPerson  NVARCHAR(256) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE SalesLT.Customer
    SET Title        = @Title,
        FirstName    = @FirstName,
        MiddleName   = @MiddleName,
        LastName     = @LastName,
        Suffix       = @Suffix,
        CompanyName  = @CompanyName,
        EmailAddress = @EmailAddress,
        Phone        = @Phone,
        SalesPerson  = @SalesPerson,
        ModifiedDate = GETDATE()
    WHERE CustomerID = @CustomerID;

    SELECT @@ROWCOUNT AS RowsUpdated;
END
GO

/* ---------- uspCustomerDelete ---------------------------------------
   Deletes a customer. Refuses (error 50010) if the customer has
   orders. Their address links are removed first.                      */
CREATE OR ALTER PROCEDURE dbo.uspCustomerDelete
    @CustomerID INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;   -- any error rolls the whole delete back

    IF EXISTS (SELECT 1 FROM SalesLT.SalesOrderHeader WHERE CustomerID = @CustomerID)
        THROW 50010, 'This customer has orders and can''t be deleted.', 1;

    DECLARE @RowsDeleted INT;

    BEGIN TRANSACTION;
        DELETE FROM SalesLT.CustomerAddress WHERE CustomerID = @CustomerID;
        DELETE FROM SalesLT.Customer        WHERE CustomerID = @CustomerID;
        SET @RowsDeleted = @@ROWCOUNT;
    COMMIT TRANSACTION;

    SELECT @RowsDeleted AS RowsDeleted;
END
GO

/* ---------- uspProductSearch ----------------------------------------
   Finds products whose name or product number contains the text.     */
CREATE OR ALTER PROCEDURE dbo.uspProductSearch
    @SearchText NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ProductID, Name, ProductNumber, Color, StandardCost, ListPrice,
           Size, Weight, ProductCategoryID, ProductModelID,
           SellStartDate, SellEndDate, DiscontinuedDate
    FROM SalesLT.Product
    WHERE Name          LIKE N'%' + @SearchText + N'%'
       OR ProductNumber LIKE N'%' + @SearchText + N'%'
    ORDER BY Name;
END
GO

/* ---------- uspProductInsert ----------------------------------------
   Adds a product and returns the new ProductID. A duplicate Name or
   ProductNumber raises error 2627 (unique key).                       */
CREATE OR ALTER PROCEDURE dbo.uspProductInsert
    @Name              NVARCHAR(50),
    @ProductNumber     NVARCHAR(25),
    @Color             NVARCHAR(15)  = NULL,
    @StandardCost      MONEY,
    @ListPrice         MONEY,
    @Size              NVARCHAR(5)   = NULL,
    @Weight            DECIMAL(8, 2) = NULL,
    @ProductCategoryID INT           = NULL,
    @ProductModelID    INT           = NULL,
    @SellStartDate     DATETIME,
    @SellEndDate       DATETIME      = NULL,
    @DiscontinuedDate  DATETIME      = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO SalesLT.Product
        (Name, ProductNumber, Color, StandardCost, ListPrice, Size, Weight,
         ProductCategoryID, ProductModelID, SellStartDate, SellEndDate,
         DiscontinuedDate)
    VALUES
        (@Name, @ProductNumber, @Color, @StandardCost, @ListPrice, @Size, @Weight,
         @ProductCategoryID, @ProductModelID, @SellStartDate, @SellEndDate,
         @DiscontinuedDate);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS ProductID;
END
GO

/* ---------- uspProductUpdate ----------------------------------------
   Saves changes to a product. Returns rows changed (1 or 0).          */
CREATE OR ALTER PROCEDURE dbo.uspProductUpdate
    @ProductID         INT,
    @Name              NVARCHAR(50),
    @ProductNumber     NVARCHAR(25),
    @Color             NVARCHAR(15)  = NULL,
    @StandardCost      MONEY,
    @ListPrice         MONEY,
    @Size              NVARCHAR(5)   = NULL,
    @Weight            DECIMAL(8, 2) = NULL,
    @ProductCategoryID INT           = NULL,
    @ProductModelID    INT           = NULL,
    @SellStartDate     DATETIME,
    @SellEndDate       DATETIME      = NULL,
    @DiscontinuedDate  DATETIME      = NULL
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE SalesLT.Product
    SET Name              = @Name,
        ProductNumber     = @ProductNumber,
        Color             = @Color,
        StandardCost      = @StandardCost,
        ListPrice         = @ListPrice,
        Size              = @Size,
        Weight            = @Weight,
        ProductCategoryID = @ProductCategoryID,
        ProductModelID    = @ProductModelID,
        SellStartDate     = @SellStartDate,
        SellEndDate       = @SellEndDate,
        DiscontinuedDate  = @DiscontinuedDate,
        ModifiedDate      = GETDATE()
    WHERE ProductID = @ProductID;

    SELECT @@ROWCOUNT AS RowsUpdated;
END
GO

/* ---------- uspProductDelete ----------------------------------------
   Deletes a product. Refuses (error 50011) if it has been sold.       */
CREATE OR ALTER PROCEDURE dbo.uspProductDelete
    @ProductID INT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM SalesLT.SalesOrderDetail WHERE ProductID = @ProductID)
        THROW 50011, 'This product has been sold and can''t be deleted.', 1;

    DELETE FROM SalesLT.Product WHERE ProductID = @ProductID;

    SELECT @@ROWCOUNT AS RowsDeleted;
END
GO

/* ---------- uspProductCategoryList / uspProductModelList ------------
   Fill the Category and Model dropdowns.                              */
CREATE OR ALTER PROCEDURE dbo.uspProductCategoryList
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ProductCategoryID, Name
    FROM SalesLT.ProductCategory
    ORDER BY Name;
END
GO

CREATE OR ALTER PROCEDURE dbo.uspProductModelList
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ProductModelID, Name
    FROM SalesLT.ProductModel
    ORDER BY Name;
END
GO

/* ---------- uspErrorLogInsert ---------------------------------------
   Saves an error caught in the C# code to dbo.ErrorLog.
   (dbo.uspLogError only works inside a SQL CATCH block.)
   Any screen can use this.                                            */
CREATE OR ALTER PROCEDURE dbo.uspErrorLogInsert
    @UserName       SYSNAME,
    @ErrorNumber    INT,
    @ErrorMessage   NVARCHAR(4000),
    @ErrorProcedure NVARCHAR(126) = NULL,
    @ErrorSeverity  INT           = NULL,
    @ErrorState     INT           = NULL,
    @ErrorLine      INT           = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.ErrorLog
        (UserName, ErrorNumber, ErrorMessage, ErrorProcedure,
         ErrorSeverity, ErrorState, ErrorLine)
    VALUES
        (@UserName, @ErrorNumber, @ErrorMessage, @ErrorProcedure,
         @ErrorSeverity, @ErrorState, @ErrorLine);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS ErrorLogID;
END
GO
";
    }
}
