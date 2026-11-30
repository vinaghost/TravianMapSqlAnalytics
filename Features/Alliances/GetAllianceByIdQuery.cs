using System.Data.Common;

using Features.Shared.Constraints;
using Features.Shared.Data;

using Immediate.Handlers.Shared;

using Microsoft.Extensions.DependencyInjection;

namespace Features.Alliances
{
    [Handler]
    public sealed partial class GetAllianceByIdQuery([FromKeyedServices(DatabaseConnectionType.Villages)] DbConnection connection)
    {
        public sealed record Query(int AllianceId)
            : DefaultCachedQuery($"{nameof(GetAllianceByIdQuery)}_{AllianceId}");

        private async ValueTask<AllianceDto?> HandleAsync(Query query, CancellationToken cancellationToken)
        {
            const string sql = @"
                SELECT
                    Id AS AllianceId,
                    Name AS AllianceName,
                    PlayerCount
                FROM Alliances
                WHERE Id = @allianceId
                LIMIT 1;";
            return await connection.ReadFirstOrDefaultAsync(
                sql,
                new SqlParameters().Add("allianceId", query.AllianceId),
                DtoReaders.ReadAlliance,
                cancellationToken);
        }
    }
}