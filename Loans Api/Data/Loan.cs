namespace Loans_Api.Data;

public sealed class Loan
{
    public int Id { get; set; }

    public required string CreditNumber { get; set; }

    public Customer? Customer { get; set; }

    public decimal Amount { get; set; }

    public required string Currency { get; set; }

    public DateOnly DueDate { get; set; }

    public DateTime? ClosedTimeUtc { get; set; }
}