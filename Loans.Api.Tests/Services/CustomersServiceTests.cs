using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Loans_Api.Data;
using Loans_Api.Exceptions;
using Loans_Api.Repositories;
using Loans_Api.Services;
using Loans.proto;
using Microsoft.EntityFrameworkCore;
using Moq;
using CustomerEntity = Loans_Api.Data.Customer;

namespace Loans.Api.Tests.Services;

public class CustomersServiceTests
{
    private readonly CustomersService _service;

    private readonly CustomerEntity _testCustomer = new()
    {
        CreditNumber = "Test",
        Name = "Test Name",
        PhoneNumber = "+00000000000000"
    };

    private ServerCallContext _serverCallContext = new Mock<ServerCallContext>().Object;

    public CustomersServiceTests()
    {
        var options = new DbContextOptionsBuilder<LoansDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var db = new LoansDbContext(options);
        _service = new CustomersService(new CustomerRepository(db));

        db.Customers.Add(_testCustomer);
        db.SaveChanges();
    }

    [Fact]
    public async Task GetCustomers_ReturnsCustomers()
    {
        var response = await _service.GetCustomers(new Empty(), _serverCallContext);

        var customer = Assert.Single(response.Customers);
        Assert.Equal(_testCustomer.CreditNumber, customer.CreditNumber);
        Assert.Equal(_testCustomer.Name, customer.Name);
        Assert.Equal(_testCustomer.PhoneNumber, customer.PhoneNumber);
    }

    [Fact]
    public async Task GetCustomer_ReturnsCustomer()
    {
        var customer = await _service.GetCustomer(
            new GetCustomerRequest { CreditNumber = _testCustomer.CreditNumber },
            _serverCallContext);

        Assert.Equal(_testCustomer.CreditNumber, customer.CreditNumber);
        Assert.Equal(_testCustomer.Name, customer.Name);
        Assert.Equal(_testCustomer.PhoneNumber, customer.PhoneNumber);
    }

    [Fact]
    public async Task GetCustomer_NotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.GetCustomer(
                new GetCustomerRequest { CreditNumber = "Test1" },
                _serverCallContext));
    }

    [Fact]
    public async Task CreateCustomer_CreatesCustomer()
    {
        var created = await _service.CreateCustomer(
            new CreateCustomerRequest
            {
                CreditNumber = " Test1 ",
                Name = " Test Name ",
                PhoneNumber = " +00000000000000 "
            },
            _serverCallContext);

        var customer = await _service.GetCustomer(
            new GetCustomerRequest { CreditNumber = "Test1" },
            _serverCallContext);        
        Assert.Equal("Test1", customer.CreditNumber);
        Assert.Equal("Test Name", customer.Name);
        Assert.Equal("+00000000000000", customer.PhoneNumber);
    }

    [Fact]
    public async Task CreateCustomer_InvalidArgument()
    {
        var request = new CreateCustomerRequest
        {
            CreditNumber = " ",
            Name = "Test Name",
            PhoneNumber = "+00000000000000"
        };

        var exception = await Assert.ThrowsAsync<InvalidArgumentException>(
            () => _service.CreateCustomer(request, _serverCallContext));

        Assert.Contains("Credit number is required.", exception.Status.Detail);

        request.CreditNumber = "Test";
        request.Name = string.Empty;

        exception = await Assert.ThrowsAsync<InvalidArgumentException>(
            () => _service.CreateCustomer(request, _serverCallContext));

        Assert.Contains("Name is required.", exception.Status.Detail);

        request.Name = "Test Name";
        request.PhoneNumber = string.Empty;

        exception = await Assert.ThrowsAsync<InvalidArgumentException>(
            () => _service.CreateCustomer(request, _serverCallContext));

        Assert.Contains("Phone number is required.", exception.Status.Detail);
    }

    [Fact]
    public async Task CreateCustomer_AlreadyExists()
    {
        var request = new CreateCustomerRequest
        {
            CreditNumber = "Test",
            Name = "Test Name",
            PhoneNumber = "+00000000000000"
        };

        await Assert.ThrowsAsync<AlreadyExistsException>(
            () => _service.CreateCustomer(request, _serverCallContext));
    }

    [Fact]
    public async Task UpdateCustomer_UpdatesCustomer()
    {
        var result = await _service.UpdateCustomer(
            new UpdateCustomerRequest
            {
                CreditNumber = " Test ",
                Name = " Updated Name ",
                PhoneNumber = " +11111111111111 "
            },
            _serverCallContext);

        var customer = await _service.GetCustomer(
            new GetCustomerRequest { CreditNumber = "Test" },
            _serverCallContext); 
        Assert.Equal("Updated Name", customer.Name);
        Assert.Equal("+11111111111111", customer.PhoneNumber);
        Assert.Equal("Test", result.CreditNumber);
    }

    [Fact]
    public async Task UpdateCustomer_NotFound()
    {
        var request = new UpdateCustomerRequest
        {
            CreditNumber = "Test1",
            Name = "Test Name",
            PhoneNumber = "+00000000000000"
        };

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.UpdateCustomer(request, _serverCallContext));
    }

    [Fact]
    public async Task DeleteCustomer_DeletesCustomer()
    {
        await _service.DeleteCustomer(
            new DeleteCustomerRequest { CreditNumber = " Test " },
            _serverCallContext);

        var response = await _service.GetCustomers(new Empty(), _serverCallContext);

        Assert.Empty(response.Customers);
    }

    [Fact]
    public async Task DeleteCustomer_NotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.DeleteCustomer(
                new DeleteCustomerRequest { CreditNumber = "Test1" },
                _serverCallContext));
    }
}
