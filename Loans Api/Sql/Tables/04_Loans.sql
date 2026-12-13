USE [Loans];
GO

IF OBJECT_ID(N'dbo.Loans', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Loans
    (
        Id            int            NOT NULL IDENTITY(1, 1),
        CreditNumber  nvarchar(100)  NOT NULL,
        Amount        decimal(18, 2) NOT NULL,
        Currency      nvarchar(3)    NOT NULL,
        DueDate       date           NOT NULL,
        ClosedTimeUtc datetime2      NULL,
        CONSTRAINT PK_Loans PRIMARY KEY (Id),
        CONSTRAINT FK_Loans_Customers_CreditNumber
            FOREIGN KEY (CreditNumber) REFERENCES dbo.Customers (CreditNumber)
    );
END;
GO