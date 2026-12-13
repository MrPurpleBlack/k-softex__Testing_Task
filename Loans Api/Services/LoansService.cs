using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Loans_Api.Exceptions;
using Loans_Api.Repositories.Interfaces;
using Loans.proto;
using LoanEntity = Loans_Api.Data.Loan;
using Loan = Loans.proto.Loan;
using Date = Google.Type.Date;
using Money = Google.Type.Money;

namespace Loans_Api.Services;

public class LoansService : LoanService.LoanServiceBase
{
    private readonly ILoanRepository _repository;

    public LoansService(ILoanRepository repository)
    {
        _repository = repository;
    }

    public override async Task<GetLoansResponse> GetLoans(Empty request, ServerCallContext context)
    {
        var loans = await _repository.GetAllAsync(context.CancellationToken);

        return new GetLoansResponse
        {
            Loans = { loans.Select(ToProto) }
        };
    }

    public override async Task<Loan> GetLoan(GetLoanRequest request, ServerCallContext context)
    {
        var loan = await _repository.GetByIdAsync(request.Id, context.CancellationToken);

        if (loan is null)
        {
            throw new NotFoundException($"Loan {request.Id} was not found.");
        }

        return ToProto(loan);
    }

    public override async Task<Loan> CreateLoan(CreateLoanRequest request, ServerCallContext context)
    {
        var loan = ToLoanEntity(
            request.CreditNumber,
            request.Amount,
            request.DueDate,
            request.ClosedTimeUtc);

        await _repository.AddAsync(loan, context.CancellationToken);

        return ToProto(loan);
    }

    public override async Task<Loan> UpdateLoan(Loan request, ServerCallContext context)
    {
        var loan = ToLoanEntity(
            request.CreditNumber,
            request.Amount,
            request.DueDate,
            request.ClosedTimeUtc);

        loan.Id = request.Id;

        await _repository.UpdateAsync(loan, context.CancellationToken);

        return ToProto(loan);
    }

    public override async Task<Empty> DeleteLoan(DeleteLoanRequest request, ServerCallContext context)
    {
        var loan = await _repository.GetByIdAsync(request.Id, context.CancellationToken);

        if (loan is null)
        {
            throw new NotFoundException($"Loan {request.Id} was not found.");
        }

        await _repository.RemoveAsync(loan, context.CancellationToken);

        return new Empty();
    }

    private static LoanEntity ToLoanEntity(
        string creditNumber,
        Money? amount,
        Date? dueDate,
        Timestamp? closedTimeUtc)
    {
        if (string.IsNullOrWhiteSpace(creditNumber))
        {
            throw new InvalidArgumentException("Credit number is required.");
        }

        if (amount is null)
        {
            throw new InvalidArgumentException("Amount is required.");
        }

        if (amount.DecimalValue <= 0)
        {
            throw new InvalidArgumentException("Amount must be greater than zero.");
        }

        var currency = amount.CurrencyCode?.Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(currency) || currency.Length != 3 || !currency.All(char.IsLetter))
        {
            throw new InvalidArgumentException("Amount.Currency must be a three-letter ISO 4217 code.");
        }

        if (dueDate is null)
        {
            throw new InvalidArgumentException("Due date is required.");
        }

        return new LoanEntity
        {
            CreditNumber = creditNumber.Trim(),
            Amount = amount.DecimalValue,
            Currency = currency,
            DueDate = new DateOnly(dueDate.Year, dueDate.Month, dueDate.Day),
            ClosedTimeUtc = closedTimeUtc?.ToDateTime()
        };
    }

    private static Loan ToProto(LoanEntity loan)
    {
        return new Loan
        {
            Id = loan.Id,
            CreditNumber = loan.CreditNumber,
            Amount = new Money
            {
                DecimalValue = loan.Amount,
                CurrencyCode = loan.Currency,
            },
            DueDate = new Date { Year = loan.DueDate.Year, Month = loan.DueDate.Month, Day = loan.DueDate.Day },
            ClosedTimeUtc = loan.ClosedTimeUtc is { } closedTimeUtc
                ? Timestamp.FromDateTime(closedTimeUtc)
                : null
        };
    }
}
