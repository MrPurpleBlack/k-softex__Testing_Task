using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Loans_Api.Exceptions;
using Loans_Api.Repositories.Interfaces;
using Loans.proto;
using CustomerEntity = Loans_Api.Data.Customer;
using Customer = Loans.proto.Customer;

namespace Loans_Api.Services;

public class CustomersService : CustomerService.CustomerServiceBase
{
    private readonly ICustomerRepository _repository;

    public CustomersService(ICustomerRepository repository)
    {
        _repository = repository;
    }

    public override async Task<GetCustomersResponse> GetCustomers(Empty request, ServerCallContext context)
    {
        var customers = await _repository.GetAllAsync(context.CancellationToken);

        return new GetCustomersResponse
        {
            Customers = { customers.Select(ToProto) }
        };
    }

    public override async Task<Customer> GetCustomer(GetCustomerRequest request, ServerCallContext context)
    {
        var customer = await _repository.GetByCreditNumberAsync(request.CreditNumber, context.CancellationToken);

        return ToProto(customer);
    }

    public override async Task<Customer> CreateCustomer(CreateCustomerRequest request, ServerCallContext context)
    {
        var customer = new CustomerEntity
        {
            CreditNumber = request.CreditNumber.Trim(),
            Name = request.Name.Trim(),
            PhoneNumber = request.PhoneNumber.Trim()
        };

        Validate(customer);

        await _repository.AddAsync(customer, context.CancellationToken);

        return ToProto(customer);
    }

    public override async Task<Customer> UpdateCustomer(UpdateCustomerRequest request, ServerCallContext context)
    {
        var customer = new CustomerEntity
        {
            CreditNumber = request.CreditNumber.Trim(),
            Name = request.Name.Trim(),
            PhoneNumber = request.PhoneNumber.Trim()
        };

        Validate(customer);

        await _repository.UpdateAsync(customer, context.CancellationToken);

        return ToProto(customer);
    }

    public override async Task<Empty> DeleteCustomer(DeleteCustomerRequest request, ServerCallContext context)
    {
        await _repository.RemoveAsync(request.CreditNumber.Trim(), context.CancellationToken);

        return new Empty();
    }

    private static void Validate(CustomerEntity customer)
    {
        if (string.IsNullOrEmpty(customer.CreditNumber))
        {
            throw new InvalidArgumentException("Credit number is required.");
        }

        if (string.IsNullOrEmpty(customer.Name))
        {
            throw new InvalidArgumentException("Name is required.");
        }

        if (string.IsNullOrEmpty(customer.PhoneNumber))
        {
            throw new InvalidArgumentException("Phone number is required.");
        }
    }

    private static Customer ToProto(CustomerEntity customer)
    {
        return new Customer
        {
            CreditNumber = customer.CreditNumber,
            Name = customer.Name,
            PhoneNumber = customer.PhoneNumber
        };
    }
}
