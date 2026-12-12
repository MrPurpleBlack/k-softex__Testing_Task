using Loans_Api.Data;

namespace Loans_Api.Repositories.Interfaces;

public interface ILoanRepository
{
    Task<List<Loan>> GetAllAsync(CancellationToken cancellationToken);

    Task<Loan?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<Loan?> GetLoanByCreditNumberAsync(string creditNumber, CancellationToken cancellationToken);

    Task AddAsync(Loan loan, CancellationToken cancellationToken);

    Task UpdateAsync(Loan loan, CancellationToken cancellationToken);

    Task RemoveAsync(Loan loan, CancellationToken cancellationToken);
}
