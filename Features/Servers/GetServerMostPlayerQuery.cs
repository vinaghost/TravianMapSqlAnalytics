using System.Data.Common;

using Features.Shared.Constraints;
using Features.Shared.Data;

using Immediate.Handlers.Shared;

using Microsoft.Extensions.DependencyInjection;

namespace Features.Servers
{
    [Handler]
    public sealed partial class GetMostPlayerServerQuery([FromKeyedServices(DatabaseConnectionType.Servers)] DbConnection connection)
    {
        public sealed record Query() : DefaultCachedQuery(nameof(GetMostPlayerServerQuery), false);

        private async ValueTask<string> HandleAsync(Query query, CancellationToken cancellationToken)
        {
            const string sql = @"
                SELECT Url
                FROM Servers
                ORDER BY PlayerCount DESC
                LIMIT 1;";

            var serverUrl = await connection.ReadFirstStringAsync(sql, null, cancellationToken);

            return serverUrl ?? "";
        }
    }
}