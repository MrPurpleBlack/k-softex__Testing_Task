namespace Loans_Api.Data;

public sealed class Notification
{
    public int Id { get; set; }

    public required string CreditNumber { get; set; }

    public Customer? Customer { get; set; }

    public required string Type { get; set; }

    public Template? Template { get; set; }

    public DateTime SentDateUtc { get; set; }
}
