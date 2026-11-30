using System.Data.Common;

using Features.Shared.Constraints;
using Features.Shared.Data;

using Immediate.Handlers.Shared;

using Microsoft.Extensions.DependencyInjection;

namespace Features.Servers
{
    [Handler]
    public sealed partial class GetServerByIdQuery([FromKeyedServices(DatabaseConnectionType.Servers)] DbConnection connection)
    {
        public sealed record Query(int ServerId) :
            DefaultCachedQuery($"{nameof(GetServerByIdQuery)}_{ServerId}", false);

        private async ValueTask<ServerDto?> HandleAsync(Query query, CancellationToken cancellationToken)
        {
            var serverId = query.ServerId;

            const string sql = @"
                SELECT Id, Url
                FROM Servers
                WHERE Id = @ServerId
                LIMIT 1;";

            return await connection.ReadFirstOrDefaultAsync(
                sql,
                new SqlParameters().Add("ServerId", serverId),
                DtoReaders.ReadServer,
                cancellationToken);
        }
    }
}