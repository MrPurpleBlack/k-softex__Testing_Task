USE [Loans];
GO

IF OBJECT_ID(N'dbo.Notifications', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Notifications
    (
        Id           int           NOT NULL IDENTITY(1, 1),
        CreditNumber nvarchar(100) NOT NULL,
        Type         nvarchar(100) NOT NULL,
        SentDateUtc  datetime2     NOT NULL,
        CONSTRAINT PK_Notifications PRIMARY KEY (Id),
        CONSTRAINT FK_Notifications_Customers_CreditNumber
            FOREIGN KEY (CreditNumber) REFERENCES dbo.Customers (CreditNumber),
        CONSTRAINT FK_Notifications_Templates_Type
            FOREIGN KEY (Type) REFERENCES dbo.Templates (TypeName)
    );
END;
GO
