namespace Loans_Api.Data;

public sealed class NotificationResponse
{
    public int Id { get; set; }

    public required string CreditNumber { get; set; }

    public Customer? Customer { get; set; }

    public required string Provider { get; set; }

    public required string ProviderMessageId { get; set; }

    public required string Status { get; set; }

    public DateTime StatusDatetimeUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; }
}
