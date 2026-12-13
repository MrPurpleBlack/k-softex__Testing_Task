using Loans_Api.Data;
using Loans_Api.Exceptions;
using Loans_Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Loans_Api.Repositories;

public class LoanRepository : ILoanRepository
{
    private readonly LoansDbContext _db;

    public LoanRepository(LoansDbContext db)
    {
        _db = db;
    }

    public Task<List<Loan>> GetAllAsync(CancellationToken cancellationToken)
    {
        return _db.Loans
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public Task<Loan?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return _db.Loans
            .AsNoTracking()
            .SingleOrDefaultAsync(loan => loan.Id == id, cancellationToken);
    }

    public Task<Loan?> GetLoanByCreditNumberAsync(string creditNumber, CancellationToken cancellationToken)
    {
        return _db.Loans
            .AsNoTracking()
            .Include(loan => loan.Customer)
            .Where(loan => loan.CreditNumber == creditNumber && loan.ClosedTimeUtc == null)
            .OrderByDescending(loan => loan.DueDate)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task AddAsync(Loan loan, CancellationToken cancellationToken)
    {
        _db.Loans.Add(loan);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Loan loan, CancellationToken cancellationToken)
    {
        var existing = await _db.Loans.SingleOrDefaultAsync(l => l.Id == loan.Id, cancellationToken);

        if (existing is null)
        {
            throw new NotFoundException($"Loan {loan.Id} was not found.");
        }

        if (!await _db.Customers.AnyAsync(c => c.CreditNumber == loan.CreditNumber, cancellationToken))
        {
            throw new InvalidArgumentException($"Customer {loan.CreditNumber} does not exist.");
        }

        existing.CreditNumber = loan.CreditNumber;
        existing.Amount = loan.Amount;
        existing.Currency = loan.Currency;
        existing.DueDate = loan.DueDate;
        existing.ClosedTimeUtc = loan.ClosedTimeUtc;

        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveAsync(Loan loan, CancellationToken cancellationToken)
    {
        _db.Loans.Remove(loan);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
