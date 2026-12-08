USE [Loans];
GO

IF OBJECT_ID(N'dbo.Customers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Customers
    (
        CreditNumber nvarchar(450) NOT NULL,
        Name         nvarchar(max) NOT NULL,
        PhoneNumber  nvarchar(max) NOT NULL,
        CONSTRAINT PK_Customers PRIMARY KEY (CreditNumber)
    );
END;
GO
