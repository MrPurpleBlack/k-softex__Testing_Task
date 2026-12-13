using Loans_Api.Data;
using Loans_Api.Exceptions;
using Loans_Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using NotificationType = Loans.proto.NotificationType;

namespace Loans_Api.Repositories;

public class NotificationsRepository : INotificationsRepository
{
    private readonly LoansDbContext _db;

    public NotificationsRepository(LoansDbContext db)
    {
        _db = db;
    }

    public async Task<string> GetNotificationTemplateAsync(NotificationType type, CancellationToken cancellationToken)
    {
        var template = await _db.Templates.SingleOrDefaultAsync(t => t.Type == type, cancellationToken);

        if (template is null)
        {
            throw new InvalidArgumentException($"Template {type} does not exist.");
        }

        return template.TemplateText;
    }

    public Task<List<Notification>> GetNotificationsAsync(string creditNumber, DateTime? fromUtc, DateTime? toUtc, CancellationToken cancellationToken)
    {
        return _db.Notifications
            .AsNoTracking()
            .Where(notification =>
                (string.IsNullOrEmpty(creditNumber) || notification.CreditNumber == creditNumber) &&
                (fromUtc == null || notification.SentDateUtc >= fromUtc) &&
                (fromUtc == null || notification.SentDateUtc <= toUtc))
            .OrderByDescending(notification => notification.SentDateUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task AddNotificationAsync(Notification notification, CancellationToken cancellationToken)
    {
        _db.Notifications.Add(notification);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<Template> UpdateNotificationTemplateAsync(Template template, CancellationToken cancellationToken)
    {
        var existing = await _db.Templates.SingleOrDefaultAsync(t => t.Type == template.Type, cancellationToken);

        if (existing is null)
        {
            _db.Templates.Add(template);
            await _db.SaveChangesAsync(cancellationToken);

            return template;
        }

        existing.TemplateText = template.TemplateText;

        await _db.SaveChangesAsync(cancellationToken);

        return existing;
    }
}
