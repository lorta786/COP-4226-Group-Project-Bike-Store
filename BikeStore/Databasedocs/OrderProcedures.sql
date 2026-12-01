CREATE OR ALTER PROCEDURE dbo.uspBikeStoreCreateOrder
    @CustomerID INT,
    @SubTotal MONEY,
    @TaxAmt MONEY,
    @ShipMethod NVARCHAR(50) = N'Standard'
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1
        FROM SalesLT.Customer
        WHERE CustomerID = @CustomerID
    )
        THROW 50001, 'Customer not found.', 1;

    IF @SubTotal < 0 OR @TaxAmt < 0
        THROW 50002, 'Invalid order totals.', 1;

    INSERT INTO SalesLT.SalesOrderHeader
    (
        CustomerID,
        OrderDate,
        DueDate,
        ShipDate,
        Status,
        OnlineOrderFlag,
        ShipMethod,
        SubTotal,
        TaxAmt,
        Freight
    )
    VALUES
    (
        @CustomerID,
        GETDATE(),
        DATEADD(DAY, 14, GETDATE()),
        DATEADD(DAY, 7, GETDATE()),
        1,
        0,
        @ShipMethod,
        @SubTotal,
        @TaxAmt,
        0
    );

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS SalesOrderID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.uspBikeStoreAddOrderItem
    @SalesOrderID INT,
    @ProductNumber NVARCHAR(25),
    @OrderQty SMALLINT,
    @UnitPrice MONEY
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @ProductID INT;

    SELECT @ProductID = ProductID
    FROM SalesLT.Product
    WHERE ProductNumber = @ProductNumber;

    IF @ProductID IS NULL
        THROW 50003, 'Product not found.', 1;

    IF @OrderQty <= 0 OR @UnitPrice < 0
        THROW 50004, 'Invalid item quantity or price.', 1;

    IF NOT EXISTS (
        SELECT 1
        FROM SalesLT.SalesOrderHeader
        WHERE SalesOrderID = @SalesOrderID
    )
        THROW 50005, 'Order not found.', 1;

    INSERT INTO SalesLT.SalesOrderDetail
    (
        SalesOrderID,
        OrderQty,
        ProductID,
        UnitPrice,
        UnitPriceDiscount
    )
    VALUES
    (
        @SalesOrderID,
        @OrderQty,
        @ProductID,
        @UnitPrice,
        0
    );
END;
GO