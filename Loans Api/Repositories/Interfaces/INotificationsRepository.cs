using Loans_Api.Data;

namespace Loans_Api.Repositories.Interfaces;

public interface INotificationsRepository
{
    Task<string> GetNotificationTemplateAsync(string typeName, CancellationToken cancellationToken);

    Task AddNotificationAsync(Notification notification, CancellationToken cancellationToken);

    Task AddTemplateAsync(Template template, CancellationToken cancellationToken);

    Task<Template> UpdateTemplateAsync(string typeName, string templateText, CancellationToken cancellationToken);

    Task DeleteTemplateAsync(string typeName, CancellationToken cancellationToken);
}
