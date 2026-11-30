using System.Data.Common;

using Features.Shared.Constraints;
using Features.Shared.Data;

using Immediate.Handlers.Shared;

using Microsoft.Extensions.DependencyInjection;

namespace Features.Servers
{
    [Handler]
    public sealed partial class IsValidServerUrlQuery([FromKeyedServices(DatabaseConnectionType.Servers)] DbConnection connection)
    {
        public sealed record Query(string ServerUrl) : DefaultCachedQuery($"{nameof(IsValidServerUrlQuery)}_{ServerUrl}", false);

        private async ValueTask<bool> HandleAsync(Query query, CancellationToken cancellationToken)
        {
            var serverUrl = query.ServerUrl;

            const string sql = @"
                SELECT 1
                FROM Servers
                WHERE Url = @ServerUrl
                LIMIT 1;";

            return await connection.ExistsAsync(
                sql,
                new SqlParameters().Add("ServerUrl", serverUrl),
                cancellationToken);
        }
    }
}