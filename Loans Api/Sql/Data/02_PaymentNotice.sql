USE [Loans];
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Templates WHERE Type = 2)
BEGIN
    INSERT INTO dbo.Templates (Type, TemplateText)
    VALUES
    (
        2,
        N'{CreditNumber}
Dear {Name},

despite our reminder, the amount of {Amount} due on {DueDate} has not been received. Please transfer the amount immediately.

Kind regards,
Vexcash'
    );
END;
GO
