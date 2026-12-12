USE [Loans];
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Templates WHERE Type = 1)
BEGIN
    INSERT INTO dbo.Templates (Type, TemplateText)
    VALUES
    (
        1,
        N'{CreditNumber}
Dear {Name},

please repay the outstanding amount of {Amount} by {DueDate}.

Kind regards,
Vexcash'
    );
END;
GO
