using System.Data.Common;

using Features.Shared.Constraints;
using Features.Shared.Data;

using Immediate.Handlers.Shared;

using Microsoft.Extensions.DependencyInjection;

namespace Features.Servers
{
    [Handler]
    public sealed partial class GetServerCountQuery([FromKeyedServices(DatabaseConnectionType.Servers)] DbConnection connection)
    {
        public sealed record Query() : DefaultCachedQuery(nameof(GetServerCountQuery), false);

        private async ValueTask<int> HandleAsync(Query query, CancellationToken cancellationToken)
        {
            const string sql = "SELECT COUNT(*) FROM Servers;";

            return await connection.ReadCountAsync(sql, null, cancellationToken);
        }
    }
}