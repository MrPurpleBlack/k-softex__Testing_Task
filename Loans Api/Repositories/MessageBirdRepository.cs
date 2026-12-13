using Loans_Api.Data;
using Loans_Api.Repositories.Interfaces;

namespace Loans_Api.Repositories;

public class MessageBirdRepository : IMessageBirdRepository
{
    private readonly LoansDbContext _db;

    public MessageBirdRepository(LoansDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(MessageBirdResponse response, CancellationToken cancellationToken)
    {
        _db.MessageBirdResponses.Add(response);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
