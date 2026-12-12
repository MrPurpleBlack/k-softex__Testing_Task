using Loans_Api.Data;

namespace Loans_Api.Repositories.Interfaces;

public interface INotificationResponseRepository
{
    Task AddAsync(NotificationResponse response, CancellationToken cancellationToken);
}
