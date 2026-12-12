USE [Loans];
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Templates WHERE Type = 3)
BEGIN
    INSERT INTO dbo.Templates (Type, TemplateText)
    VALUES
    (
        3,
        N'{CreditNumber}
Dear {Name},

as the amount of {Amount} remains unpaid despite our payment notice, we hereby terminate the contract with immediate effect.

Kind regards,
Vexcash'
    );
END;
GO
