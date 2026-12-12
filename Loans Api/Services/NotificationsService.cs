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

    public override async Task<Notification> CreateNotification(CreateNotificationRequest request, ServerCallContext context)
    {
        var creditNumber = request.CreditNumber?.Trim();
        var notificationType = request.NotificationType?.Trim();

        if (string.IsNullOrWhiteSpace(creditNumber))
        {
            throw new InvalidArgumentException("Credit number is required.");
        }

        if (string.IsNullOrWhiteSpace(notificationType))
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

    public override async Task<Template> CreateTemplate(Template request, ServerCallContext context)
    {
        var typeName = request.TypeName?.Trim();

        if (string.IsNullOrWhiteSpace(typeName))
        {
            throw new InvalidArgumentException("Template type name is required.");
        }

        if (string.IsNullOrWhiteSpace(request.TemplateText))
        {
            throw new InvalidArgumentException("Template text is required.");
        }

        var template = new TemplateEntity
        {
            TypeName = typeName,
            TemplateText = request.TemplateText
        };

        await _repository.AddTemplateAsync(template, context.CancellationToken);

        return ToProto(template);
    }

    public override async Task<Template> UpdateTemplate(Template request, ServerCallContext context)
    {
        var typeName = request.TypeName?.Trim();

        if (string.IsNullOrWhiteSpace(typeName))
        {
            throw new InvalidArgumentException("Template type name is required.");
        }

        if (string.IsNullOrWhiteSpace(request.TemplateText))
        {
            throw new InvalidArgumentException("Template text is required.");
        }

        var template = await _repository.UpdateTemplateAsync(typeName, request.TemplateText, context.CancellationToken);

        return ToProto(template);
    }

    public override async Task<Empty> DeleteTemplate(DeleteTemplateRequest request, ServerCallContext context)
    {
        var typeName = request.TypeName?.Trim();

        if (string.IsNullOrWhiteSpace(typeName))
        {
            throw new InvalidArgumentException("Template type name is required.");
        }

        await _repository.DeleteTemplateAsync(typeName, context.CancellationToken);

        return new Empty();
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
            TypeName = template.TypeName,
            TemplateText = template.TemplateText
        };
    }
}
