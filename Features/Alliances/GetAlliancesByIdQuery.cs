using System.Data.Common;

using Features.Shared.Constraints;
using Features.Shared.Data;
using Features.Shared.Parameters;

using FluentValidation;

using Immediate.Handlers.Shared;

using Microsoft.Extensions.DependencyInjection;

namespace Features.Alliances
{
    public record GetAlliancesByIdParameters(IList<int> Ids) : IParameters
    {
        public string Key() => string.Join(',', Ids.Distinct().Order());
    }

    [Handler]
    public sealed partial class GetAlliancesByIdQuery([FromKeyedServices(DatabaseConnectionType.Villages)] DbConnection connection)
    {
        public sealed record Query(GetAlliancesByIdParameters Parameters)
            : DefaultCachedQuery($"{nameof(GetAlliancesByIdQuery)}_{Parameters.Key()}");

        private async ValueTask<IList<AllianceDto>> HandleAsync(Query query, CancellationToken cancellationToken)
        {
            var ids = query.Parameters.Ids.Distinct().ToList();
            if (ids.Count == 0) return [];

            var parameters = new SqlParameters();
            var idList = parameters.AddList("Ids", ids);

            var sql = $@"
                SELECT Id AS AllianceId, Name AS AllianceName, PlayerCount
                FROM Alliances
                WHERE Id IN {idList}";

            var alliances = await connection.ReadListAsync(
                sql,
                parameters,
                DtoReaders.ReadAlliance,
                cancellationToken);

            return alliances;
        }
    }

    public class GetAlliancesByIdParametersValidator : AbstractValidator<GetAlliancesByIdParameters>
    {
        public GetAlliancesByIdParametersValidator()
        {
            RuleFor(x => x.Ids).NotEmpty();
        }
    }
}