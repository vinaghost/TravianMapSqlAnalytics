using System.Data.Common;

using Features.Shared.Constraints;
using Features.Shared.Data;

using Immediate.Handlers.Shared;

using Microsoft.Extensions.DependencyInjection;

namespace Features.Populations
{
    [Handler]
    public sealed partial class GetVillagesPopulationHistoryQuery([FromKeyedServices(DatabaseConnectionType.Villages)] DbConnection connection)
    {
        public sealed record Query(PopulationParameters Parameters)
            : DefaultCachedQuery($"{nameof(GetVillagesPopulationHistoryQuery)}_{Parameters.Key()}");

        private async ValueTask<Dictionary<int, List<PopulationDto>>> HandleAsync(Query query, CancellationToken cancellationToken)
        {
            var ids = query.Parameters.Ids;
            if (ids is null || ids.Count == 0)
            {
                return [];
            }

            var filterDate = DateTime.Today.AddDays(-query.Parameters.Days);

            var parameters = new SqlParameters();
            var idList = parameters.AddList("Ids", ids);
            parameters.Add("FilterDate", filterDate);

            var sql = $@"
                SELECT
                    VillagesId,
                    SnapshotDate,
                    Population,
                    ChangePopulation
                FROM VillagesHistory
                WHERE VillagesId IN {idList}
                  AND SnapshotDate >= @FilterDate
                ORDER BY SnapshotDate DESC;";

            var rawHistory = await connection.ReadListAsync(
                sql,
                parameters,
                reader => new HistoryRow(
                    reader.GetInt32(0),
                    reader.GetDateTime(1),
                    reader.GetInt32(2),
                    reader.GetInt32(3)),
                cancellationToken);

            return rawHistory
                .GroupBy(x => x.VillagesId)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(row => new PopulationDto(
                        row.SnapshotDate,
                        row.Population,
                        row.ChangePopulation
                    )).ToList()
                );
        }

        private sealed record HistoryRow(int VillagesId, DateTime SnapshotDate, int Population, int ChangePopulation);
    }
}