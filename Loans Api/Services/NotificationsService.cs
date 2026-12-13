using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Loans_Api.Exceptions;
using Loans_Api.Notifications;
using Loans_Api.Repositories.Interfaces;
using Loans.proto;
using NotificationEntity = Loans_Api.Data.Notification;
using Notification = Loans.proto.Notification;
using TemplateEntity = Loans_Api.Data.Template;
using Template = Loans.proto.Template;

namespace Loans_Api.Services;

public class NotificationsService : NotificationService.NotificationServiceBase
{
    private readonly INotificationsRepository _repository;
    private readonly IEnumerable<INotificationStrategy> _notificationStrategies;

    public NotificationsService(INotificationsRepository repository, IEnumerable<INotificationStrategy> notificationStrategies)
    {
        _repository = repository;
        _notificationStrategies = notificationStrategies;
    }

        public override async Task<GetNotificationsResponse> GetNotifications(
        GetNotificationsRequest request,
        ServerCallContext context)
    {
        var creditNumber = request.CreditNumber?.Trim();

        if (string.IsNullOrWhiteSpace(creditNumber))
        {
            throw new InvalidArgumentException("Credit number is required.");
        }

        if (request.FromUtc is null)
        {
            throw new InvalidArgumentException("From UTC is required.");
        }

        if (request.ToUtc is null)
        {
            throw new InvalidArgumentException("To UTC is required.");
        }

        var fromUtc = request.FromUtc.ToDateTime();
        var toUtc = request.ToUtc.ToDateTime();

        if (fromUtc > toUtc)
        {
            throw new InvalidArgumentException("From UTC must be before or equal to To UTC.");
        }

        var notifications = await _repository.GetNotificationsAsync(
            creditNumber,
            fromUtc,
            toUtc,
            context.CancellationToken);

        return new GetNotificationsResponse
        {
            Notifications = { notifications.Select(ToProto) }
        };
    }

    public override async Task<Notification> CreateNotification(CreateNotificationRequest request, ServerCallContext context)
    {
        var creditNumber = request.CreditNumber?.Trim();
        var notificationType = request.NotificationType;

        if (string.IsNullOrWhiteSpace(creditNumber))
        {
            throw new InvalidArgumentException("Credit number is required.");
        }

        if (notificationType == NotificationType.Unknown)
        {
            throw new InvalidArgumentException("Notification type is required.");
        }

        var notification = new NotificationEntity
        {
            CreditNumber = creditNumber,
            Type = notificationType,
            SentDateUtc = DateTime.UtcNow
        };

        var templateText = await _repository.GetNotificationTemplateAsync(notification.Type, context.CancellationToken);

        foreach (var notificationStrategy in _notificationStrategies)
        {
            await notificationStrategy.SendAsync(notification.CreditNumber, templateText, context.CancellationToken);
        }

        await _repository.AddNotificationAsync(notification, context.CancellationToken);

        return ToProto(notification);
    }

    public override async Task<Template> UpdateNotificationTemplate(Template request, ServerCallContext context)
    {
        if (request.Type == NotificationType.Unknown)
        {
            throw new InvalidArgumentException("Notification type is required.");
        }

        if (string.IsNullOrWhiteSpace(request.TemplateText))
        {
            throw new InvalidArgumentException("Template text is required.");
        }

        var template = new TemplateEntity
        {
            Type = request.Type,
            TemplateText = request.TemplateText
        };

        var saved = await _repository.UpdateNotificationTemplateAsync(template, context.CancellationToken);

        return ToProto(saved);
    }

    private static Notification ToProto(NotificationEntity notification)
    {
        return new Notification
        {
            Id = notification.Id,
            CreditNumber = notification.CreditNumber,
            NotificationType = notification.Type,
            SentDateUtc = Timestamp.FromDateTime(notification.SentDateUtc)
        };
    }

    private static Template ToProto(TemplateEntity template)
    {
        return new Template
        {
            Type = template.Type,
            TemplateText = template.TemplateText
        };
    }
}
