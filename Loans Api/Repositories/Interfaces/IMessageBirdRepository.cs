using Loans_Api.Data;

namespace Loans_Api.Repositories.Interfaces;

public interface IMessageBirdRepository
{
    Task AddAsync(MessageBirdResponse response, CancellationToken cancellationToken);
}
