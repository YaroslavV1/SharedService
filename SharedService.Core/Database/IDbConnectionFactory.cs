using System.Data;

namespace SharedService.Core.Database;

public interface IDbConnectionFactory
{
    Task<IDbConnection> CreateConnectionAsync(
        CancellationToken cancellationToken = default);
}