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
using Date = Google.Type.Date;
using Loan = Loans.proto.Loan;
using LoanEntity = Loans_Api.Data.Loan;
using Money = Google.Type.Money;

namespace Loans.Api.Tests.Services;

public class LoansServiceTests
{
    private readonly LoansService _service;

    private readonly CustomerEntity _testCustomer = new()
    {
        CreditNumber = "Test",
        Name = "Test Name",
        PhoneNumber = "+00000000000000"
    };

    private readonly LoanEntity _testLoan = new()
    {
        Id = 1,
        CreditNumber = "Test",
        Amount = 100m,
        Currency = "USD",
        DueDate = new DateOnly(2027, 1, 1)
    };

    private ServerCallContext _serverCallContext = new Mock<ServerCallContext>().Object;

    public LoansServiceTests()
    {
        var options = new DbContextOptionsBuilder<LoansDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var db = new LoansDbContext(options);
        _service = new LoansService(new LoanRepository(db));

        db.Customers.Add(_testCustomer);
        db.Loans.Add(_testLoan);
        db.SaveChanges();
    }

    [Fact]
    public async Task GetLoans_ReturnsLoans()
    {
        var response = await _service.GetLoans(new Empty(), _serverCallContext);

        var loan = Assert.Single(response.Loans);
        Assert.Equal(_testLoan.Id, loan.Id);
        Assert.Equal(_testLoan.CreditNumber, loan.CreditNumber);
        Assert.Equal(_testLoan.Amount, loan.Amount.DecimalValue);
        Assert.Equal(_testLoan.Currency, loan.Amount.CurrencyCode);
        Assert.Equal(_testLoan.DueDate.Year, loan.DueDate.Year);
        Assert.Equal(_testLoan.DueDate.Month, loan.DueDate.Month);
        Assert.Equal(_testLoan.DueDate.Day, loan.DueDate.Day);
    }

    [Fact]
    public async Task GetLoan_ReturnsLoan()
    {
        var loan = await _service.GetLoan(
            new GetLoanRequest { Id = _testLoan.Id },
            _serverCallContext);

        Assert.Equal(_testLoan.Id, loan.Id);
        Assert.Equal(_testLoan.CreditNumber, loan.CreditNumber);
        Assert.Equal(_testLoan.Amount, loan.Amount.DecimalValue);
        Assert.Equal(_testLoan.Currency, loan.Amount.CurrencyCode);
    }

    [Fact]
    public async Task GetLoan_NotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.GetLoan(
                new GetLoanRequest { Id = 2 },
                _serverCallContext));
    }

    [Fact]
    public async Task CreateLoan_CreatesLoan()
    {
        var created = await _service.CreateLoan(
            new CreateLoanRequest
            {
                CreditNumber = " Test ",
                Amount = new Money { CurrencyCode = "EUR", DecimalValue = 100m },
                DueDate = new Date { Year = 2027, Month = 1, Day = 1 }
            },
            _serverCallContext);

        var loan = await _service.GetLoan(
            new GetLoanRequest { Id = created.Id },
            _serverCallContext);

        Assert.Equal("Test", loan.CreditNumber);
        Assert.Equal(100m, loan.Amount.DecimalValue);
        Assert.Equal("EUR", loan.Amount.CurrencyCode);
        Assert.Equal(2027, loan.DueDate.Year);
        Assert.Equal(1, loan.DueDate.Month);
        Assert.Equal(1, loan.DueDate.Day);
    }

    [Fact]
    public async Task CreateLoan_InvalidArgument()
    {
        var request = new CreateLoanRequest
        {
            CreditNumber = " ",
            Amount = new Money { CurrencyCode = "EUR", DecimalValue = 100m },
            DueDate = new Date { Year = 2027, Month = 1, Day = 1 }
        };

        var exception = await Assert.ThrowsAsync<InvalidArgumentException>(
            () => _service.CreateLoan(request, _serverCallContext));

        Assert.Contains("Credit number is required.", exception.Status.Detail);

        request.CreditNumber = "Test";
        request.Amount = null;

        exception = await Assert.ThrowsAsync<InvalidArgumentException>(
            () => _service.CreateLoan(request, _serverCallContext));

        Assert.Contains("Amount is required.", exception.Status.Detail);

        request.Amount = new Money { CurrencyCode = "EUR", DecimalValue = 0m };

        exception = await Assert.ThrowsAsync<InvalidArgumentException>(
            () => _service.CreateLoan(request, _serverCallContext));

        Assert.Contains("Amount must be greater than zero.", exception.Status.Detail);

        request.Amount = new Money { CurrencyCode = "EU", DecimalValue = 100m };

        exception = await Assert.ThrowsAsync<InvalidArgumentException>(
            () => _service.CreateLoan(request, _serverCallContext));

        Assert.Contains("Amount.Currency must be a three-letter ISO 4217 code.", exception.Status.Detail);

        request.Amount = new Money { CurrencyCode = "EUR", DecimalValue = 100m };
        request.DueDate = null;

        exception = await Assert.ThrowsAsync<InvalidArgumentException>(
            () => _service.CreateLoan(request, _serverCallContext));

        Assert.Contains("Due date is required.", exception.Status.Detail);
    }

    [Fact]
    public async Task UpdateLoan_UpdatesLoan()
    {
        var response = await _service.UpdateLoan(
            new Loan
            {
                Id = _testLoan.Id,
                CreditNumber = "Test",
                Amount = new Money { CurrencyCode = "EUR", DecimalValue = 200m },
                DueDate = new Date { Year = 2027, Month = 2, Day = 1 }
            },
            _serverCallContext);

        var loan = await _service.GetLoan(
            new GetLoanRequest { Id = _testLoan.Id },
            _serverCallContext);

        Assert.Equal(200m, loan.Amount.DecimalValue);
        Assert.Equal("EUR", loan.Amount.CurrencyCode);
        Assert.Equal(2027, loan.DueDate.Year);
        Assert.Equal(2, loan.DueDate.Month);
        Assert.Equal(1, loan.DueDate.Day);
        Assert.Equal(_testLoan.Id, response.Id);
    }

    [Fact]
    public async Task UpdateLoan_NotFound()
    {
        var request = new Loan
        {
            Id = 2,
            CreditNumber = "Test1",
            Amount = new Money { CurrencyCode = "USD", DecimalValue = 100m },
            DueDate = new Date { Year = 2027, Month = 1, Day = 1 }
        };

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.UpdateLoan(request, _serverCallContext));
    }

    [Fact]
    public async Task DeleteLoan_DeletesLoan()
    {
        await _service.DeleteLoan(
            new DeleteLoanRequest { Id = _testLoan.Id },
            _serverCallContext);

        var response = await _service.GetLoans(new Empty(), _serverCallContext);

        Assert.Empty(response.Loans);
    }

    [Fact]
    public async Task DeleteLoan_NotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.DeleteLoan(
                new DeleteLoanRequest { Id = 2 },
                _serverCallContext));
    }
}
