using Loans_Api.Data;

namespace Loans_Api.Repositories.Interfaces;

public interface ICustomerRepository
{
    Task<List<Customer>> GetAllAsync(CancellationToken cancellationToken);

    Task<Customer> GetByCreditNumberAsync(string creditNumber, CancellationToken cancellationToken);

    Task AddAsync(Customer customer, CancellationToken cancellationToken);

    Task UpdateAsync(Customer customer, CancellationToken cancellationToken);

    Task RemoveAsync(string creditNumber, CancellationToken cancellationToken);
}
