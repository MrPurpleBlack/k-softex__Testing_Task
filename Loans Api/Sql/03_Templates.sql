USE [Loans];
GO

IF OBJECT_ID(N'dbo.Templates', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Templates
    (
        Type         int           NOT NULL,
        TemplateText nvarchar(max) NOT NULL,
        CONSTRAINT PK_Templates PRIMARY KEY (Type)
    );
END;
GO
