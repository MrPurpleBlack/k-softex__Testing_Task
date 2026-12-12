using Loans_Api.Data;
using Loans_Api.Exceptions;
using Loans_Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Loans_Api.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly LoansDbContext _db;

    public CustomerRepository(LoansDbContext db)
    {
        _db = db;
    }

    public Task<List<Customer>> GetAllAsync(CancellationToken cancellationToken)
    {
        return _db.Customers
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<Customer> GetByCreditNumberAsync(string creditNumber, CancellationToken cancellationToken)
    {
        var customer = await _db.Customers
            .AsNoTracking()
            .SingleOrDefaultAsync(customer => customer.CreditNumber == creditNumber, cancellationToken);

        if (customer is null)
        {
            throw new NotFoundException($"Customer {creditNumber} was not found.");
        }

        return customer;
    }

    public async Task AddAsync(Customer customer, CancellationToken cancellationToken)
    {
        if (await _db.Customers.AnyAsync(c => c.CreditNumber == customer.CreditNumber, cancellationToken))
        {
            throw new AlreadyExistsException($"Customer {customer.CreditNumber} already exists.");
        }

        _db.Customers.Add(customer);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Customer customer, CancellationToken cancellationToken)
    {
        var existing = await _db.Customers
            .SingleOrDefaultAsync(c => c.CreditNumber == customer.CreditNumber, cancellationToken);

        if (existing is null)
        {
            throw new NotFoundException($"Customer {customer.CreditNumber} was not found.");
        }

        existing.Name = customer.Name;
        existing.PhoneNumber = customer.PhoneNumber;

        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveAsync(string creditNumber, CancellationToken cancellationToken)
    {
        var customer = await _db.Customers
            .SingleOrDefaultAsync(c => c.CreditNumber == creditNumber, cancellationToken);

        if (customer is null)
        {
            throw new NotFoundException($"Customer {creditNumber} was not found.");
        }

        _db.Customers.Remove(customer);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
