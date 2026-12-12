using Loans_Api.Data;
using Loans_Api.Exceptions;
using Loans_Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Loans_Api.Repositories;

public class NotificationsRepository : INotificationsRepository
{
    private readonly LoansDbContext _db;

    public NotificationsRepository(LoansDbContext db)
    {
        _db = db;
    }

    public async Task AddNotificationAsync(Notification notification, CancellationToken cancellationToken)
    {
        if (!await _db.Customers.AnyAsync(c => c.CreditNumber == notification.CreditNumber, cancellationToken))
        {
            throw new InvalidArgumentException($"Customer {notification.CreditNumber} does not exist.");
        }

        if (!await _db.Templates.AnyAsync(t => t.TypeName == notification.Type, cancellationToken))
        {
            throw new InvalidArgumentException($"Template {notification.Type} does not exist.");
        }

        _db.Notifications.Add(notification);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task AddTemplateAsync(Template template, CancellationToken cancellationToken)
    {
        if (await _db.Templates.AnyAsync(t => t.TypeName == template.TypeName, cancellationToken))
        {
            throw new AlreadyExistsException($"Template {template.TypeName} already exists.");
        }

        _db.Templates.Add(template);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<Template> UpdateTemplateAsync(string typeName, string templateText, CancellationToken cancellationToken)
    {
        var template = await _db.Templates.SingleOrDefaultAsync(t => t.TypeName == typeName, cancellationToken);

        if (template is null)
        {
            throw new NotFoundException($"Template {typeName} was not found.");
        }

        template.TemplateText = templateText;
        await _db.SaveChangesAsync(cancellationToken);

        return template;
    }

    public async Task DeleteTemplateAsync(string typeName, CancellationToken cancellationToken)
    {
        var template = await _db.Templates.SingleOrDefaultAsync(t => t.TypeName == typeName, cancellationToken);

        if (template is null)
        {
            throw new NotFoundException($"Template {typeName} was not found.");
        }

        if (await _db.Notifications.AnyAsync(n => n.Type == typeName, cancellationToken))
        {
            throw new InvalidArgumentException($"Template {typeName} is used by existing notifications.");
        }

        _db.Templates.Remove(template);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
