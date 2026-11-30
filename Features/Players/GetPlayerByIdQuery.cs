using System.Data.Common;

using Features.Shared.Constraints;
using Features.Shared.Data;

using Immediate.Handlers.Shared;

using Microsoft.Extensions.DependencyInjection;

namespace Features.Players
{
    [Handler]
    public sealed partial class GetPlayerByIdQuery([FromKeyedServices(DatabaseConnectionType.Villages)] DbConnection connection)
    {
        public sealed record Query(int PlayerId)
            : DefaultCachedQuery($"{nameof(GetPlayerByIdQuery)}_{PlayerId}");

        private async ValueTask<PlayerDto?> HandleAsync(Query query, CancellationToken cancellationToken)
        {
            var playerId = query.PlayerId;
            const string sql = @"
                SELECT
                    a.Id AS AllianceId,
                    a.Name AS AllianceName,
                    p.Id AS PlayerId,
                    p.Name AS PlayerName,
                    p.VillageCount,
                    p.Population
                FROM Players p
                INNER JOIN Alliances a ON p.AllianceId = a.Id
                WHERE p.Id = @PlayerId
                LIMIT 1;";

            return await connection.ReadFirstOrDefaultAsync(
                sql,
                new SqlParameters().Add("PlayerId", playerId),
                DtoReaders.ReadPlayer,
                cancellationToken);
        }
    }
}