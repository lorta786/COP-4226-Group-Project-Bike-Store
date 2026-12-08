
-- =============================================
-- BikeStore Project - Error Log Module
-- Phase 4
-- Created by: Cat Doan Nguyen
-- =============================================

-- 1. CREATE ERROR LOG TABLE
IF OBJECT_ID('dbo.ErrorLog', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ErrorLog
    (
        ErrorLogID INT IDENTITY(1,1) PRIMARY KEY,

        ErrorTime DATETIME2(0) NOT NULL
            CONSTRAINT DF_ErrorLog_ErrorTime
            DEFAULT SYSDATETIME(),

        UserName NVARCHAR(128) NOT NULL
            CONSTRAINT DF_ErrorLog_UserName
            DEFAULT 'Unknown',

        ErrorNumber INT NOT NULL,

        ErrorMessage NVARCHAR(4000) NOT NULL,

        ErrorProcedure NVARCHAR(126) NULL,

        ErrorSeverity INT NULL,

        ErrorState INT NULL,

        ErrorLine INT NULL
    );
END;
GO


-- 2. CREATE INDEX FOR SEARCH
IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = 'IX_ErrorLog_ErrorTime'
      AND object_id = OBJECT_ID('dbo.ErrorLog')
)
BEGIN
    CREATE INDEX IX_ErrorLog_ErrorTime
    ON dbo.ErrorLog(ErrorTime);
END;
GO


-- 3. INSERT ERROR LOG STORED PROCEDURE
CREATE OR ALTER PROCEDURE dbo.uspErrorLogInsert
    @UserName NVARCHAR(128),
    @ErrorNumber INT,
    @ErrorMessage NVARCHAR(4000),
    @ErrorProcedure NVARCHAR(126) = NULL,
    @ErrorSeverity INT = NULL,
    @ErrorState INT = NULL,
    @ErrorLine INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.ErrorLog
    (
        UserName,
        ErrorNumber,
        ErrorMessage,
        ErrorProcedure,
        ErrorSeverity,
        ErrorState,
        ErrorLine
    )
    VALUES
    (
        @UserName,
        @ErrorNumber,
        @ErrorMessage,
        @ErrorProcedure,
        @ErrorSeverity,
        @ErrorState,
        @ErrorLine
    );

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS ErrorLogID;
END;
GO


-- 4. VERIFY ERROR LOG TABLE
SELECT *
FROM dbo.ErrorLog;
GO


-- 5. VERIFY STORED PROCEDURE
SELECT
    name AS ProcedureName
FROM sys.procedures
WHERE name = 'uspErrorLogInsert';
GO

