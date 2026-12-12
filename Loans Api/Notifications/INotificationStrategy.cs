namespace Loans_Api.Notifications;

public interface INotificationStrategy
{
    Task SendAsync(string creditNumber, string templateText, CancellationToken cancellationToken);
}
