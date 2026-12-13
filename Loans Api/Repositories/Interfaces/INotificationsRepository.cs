using Loans_Api.Data;
using NotificationType = Loans.proto.NotificationType;

namespace Loans_Api.Repositories.Interfaces;

public interface INotificationsRepository
{
    Task<string> GetNotificationTemplateAsync(NotificationType type, CancellationToken cancellationToken);

    Task<List<Notification>> GetNotificationsAsync(string creditNumber, DateTime? fromUtc, DateTime? toUtc, CancellationToken cancellationToken);

    Task AddNotificationAsync(Notification notification, CancellationToken cancellationToken);

    Task<Template> UpdateNotificationTemplateAsync(Template template, CancellationToken cancellationToken);
}
