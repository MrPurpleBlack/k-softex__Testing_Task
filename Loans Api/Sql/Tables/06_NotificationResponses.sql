USE [Loans];
GO

IF OBJECT_ID(N'dbo.NotificationResponses', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.NotificationResponses
    (
        Id                int           NOT NULL IDENTITY(1, 1),
        CreditNumber      nvarchar(100) NOT NULL,
        Provider          nvarchar(max) NOT NULL,
        ProviderMessageId nvarchar(max) NOT NULL,
        Status            nvarchar(max) NOT NULL,
        StatusDatetimeUtc datetime2     NOT NULL,
        CreatedAtUtc      datetime2     NOT NULL,
        CONSTRAINT PK_NotificationResponses PRIMARY KEY (Id),
        CONSTRAINT FK_NotificationResponses_Customers_CreditNumber
            FOREIGN KEY (CreditNumber) REFERENCES dbo.Customers (CreditNumber)
    );
END;
GO
