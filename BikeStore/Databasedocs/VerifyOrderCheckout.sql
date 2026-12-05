
-- BikeStore Final Checkout Verification
-- Read-only tests: no data will be modified.

-- TEST 1: Identify the active database and MDF file
SELECT DB_NAME() AS ConnectedDatabase;

SELECT name, physical_name
FROM sys.database_files
WHERE type_desc = 'ROWS';


-- TEST 2: Check required stored procedures
SELECT
    name AS ProcedureName
FROM sys.procedures
WHERE name IN (
    'uspBikeStoreCreateOrder',
    'uspBikeStoreAddOrderItem'
);


-- TEST 3: Show the 10 most recent orders
SELECT TOP (10)
    SalesOrderID,
    CustomerID,
    OrderDate,
    ShipMethod,
    SubTotal,
    TaxAmt,
    TotalDue
FROM SalesLT.SalesOrderHeader
ORDER BY SalesOrderID DESC;


-- TEST 4: Verify a specific saved order
-- Replace NULL with the order ID shown at checkout.
DECLARE @OrderID INT = NULL;

IF @OrderID IS NOT NULL
BEGIN
    SELECT
        SalesOrderID,
        CustomerID,
        OrderDate,
        SubTotal,
        TaxAmt,
        TotalDue
    FROM SalesLT.SalesOrderHeader
    WHERE SalesOrderID = @OrderID;

    SELECT
        d.SalesOrderID,
        p.ProductNumber,
        p.Name AS ProductName,
        d.OrderQty,
        d.UnitPrice,
        d.LineTotal
    FROM SalesLT.SalesOrderDetail AS d
    INNER JOIN SalesLT.Product AS p
        ON d.ProductID = p.ProductID
    WHERE d.SalesOrderID = @OrderID;
END;
