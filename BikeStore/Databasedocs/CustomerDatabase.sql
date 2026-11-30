
-- Customer search procedure
-- Returns customers whose last names match the search.

CREATE OR ALTER PROCEDURE dbo.uspBikeStoreSearchCustomers
    @LastName NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CustomerID,
        Title,
        FirstName,
        MiddleName,
        LastName,
        Suffix,
        CompanyName,
        EmailAddress,
        Phone,
        SalesPerson
    FROM SalesLT.Customer
    WHERE LastName LIKE '%' + @LastName + '%'
    ORDER BY LastName, FirstName;
END;
GO

