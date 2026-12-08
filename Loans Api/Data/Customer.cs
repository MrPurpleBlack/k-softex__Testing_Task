namespace Loans_Api.Data;

public sealed class Customer
{
    public required string CreditNumber { get; set; }

    public required string Name { get; set; }

    public required string PhoneNumber { get; set; }

    public ICollection<Loan> Loans { get; } = new List<Loan>();
}
