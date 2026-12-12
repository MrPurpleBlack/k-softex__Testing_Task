using Loans_Api.Data;
using Loans_Api.Repositories.Interfaces;

namespace Loans_Api.Repositories;

public class NotificationResponseRepository : INotificationResponseRepository
{
    private readonly LoansDbContext _db;

    public NotificationResponseRepository(LoansDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(NotificationResponse response, CancellationToken cancellationToken)
    {
        _db.NotificationResponses.Add(response);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
