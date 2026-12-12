using System.Globalization;
using Loans_Api.Data;
using Loans_Api.Exceptions;
using Loans_Api.Repositories.Interfaces;
using MessageBird;
using MessageBird.Exceptions;
using Microsoft.Extensions.Options;

namespace Loans_Api.Notifications;

public sealed class SmsNotificationStrategy : INotificationStrategy
{
    private readonly ILoanRepository _loanRepository;
    private readonly INotificationResponseRepository _responseRepository;
    private readonly IOptionsMonitor<MessageBirdOptions> _options;
    private readonly IOptionsMonitor<NotificationOptions> _notificationOptions;
    private readonly ILogger<SmsNotificationStrategy> _logger;

    public SmsNotificationStrategy(
        ILoanRepository loanRepository,
        INotificationResponseRepository responseRepository,
        IOptionsMonitor<MessageBirdOptions> options,
        IOptionsMonitor<NotificationOptions> notificationOptions,
        ILogger<SmsNotificationStrategy> logger)
    {
        _loanRepository = loanRepository;
        _responseRepository = responseRepository;
        _options = options;
        _notificationOptions = notificationOptions;
        _logger = logger;
    }

    public async Task SendAsync(string creditNumber, string templateText, CancellationToken cancellationToken)
    {
        var options = _options.CurrentValue;

        if (!options.Enabled)
        {
            _logger.LogInformation("MessageBird is disabled; SMS for {CreditNumber} was not sent.", creditNumber);
            return;
        }

        var loan = await _loanRepository.GetLoanByCreditNumberAsync(creditNumber, cancellationToken);

        if (loan is null)
        {
            throw new InvalidArgumentException($"No open loan found for credit number {creditNumber}.");
        }

        var customer = loan.Customer ?? throw new InternalException($"Customer {creditNumber} was not found.");

        if (string.IsNullOrWhiteSpace(options.ApiKey))
        {
            throw new InternalException("The MessageBird API key is not configured.");
        }

        var digits = new string([.. customer.PhoneNumber.Where(char.IsDigit)]);

        if (!long.TryParse(digits, out var recipient))
        {
            throw new InternalException($"SMS to {customer.PhoneNumber} could not be sent: not a valid MSISDN.");
        }

        var notificationOptions = _notificationOptions.CurrentValue;
        var culture = CultureInfo.GetCultureInfo(notificationOptions.DefaultCulture);

        var text = templateText
            .Replace("{CreditNumber}", creditNumber, StringComparison.OrdinalIgnoreCase)
            .Replace("{Name}", customer.Name, StringComparison.OrdinalIgnoreCase)
            .Replace("{Amount}", loan.Amount.ToString("C", culture), StringComparison.OrdinalIgnoreCase)
            .Replace("{DueDate}", loan.DueDate.ToString("d", culture), StringComparison.OrdinalIgnoreCase);

        try
        {
            var client = Client.CreateDefault(options.ApiKey);
            var sms = client.SendMessage(options.Originator, text, [recipient]);
            _logger.LogInformation("SMS sent to {PhoneNumber} with MessageBird id {MessageId}.", customer.PhoneNumber, sms.Id);

            var status = sms.Recipients?.Items?.FirstOrDefault();

            var response = new NotificationResponse
            {
                CreditNumber = creditNumber,
                Provider = "MessageBird",
                ProviderMessageId = sms.Id,
                Status = status?.Status?.ToString() ?? "unknown",
                StatusDatetimeUtc = status?.StatusDatetime ?? sms.Created ?? DateTime.UtcNow,
                CreatedAtUtc = DateTime.UtcNow
            };

            await _responseRepository.AddAsync(response, cancellationToken);
        }
        catch (ErrorException exception)
        {
            _logger.LogError(exception, "MessageBird rejected the SMS to {PhoneNumber}.", customer.PhoneNumber);
            throw new InternalException($"SMS to {customer.PhoneNumber} could not be sent.");
        }
    }
}
