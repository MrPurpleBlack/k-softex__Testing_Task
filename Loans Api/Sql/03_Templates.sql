USE [Loans];
GO

IF OBJECT_ID(N'dbo.Templates', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Templates
    (
        TypeName     nvarchar(450) NOT NULL,
        TemplateText nvarchar(max) NOT NULL,
        CONSTRAINT PK_Templates PRIMARY KEY (TypeName)
    );
END;
GO
