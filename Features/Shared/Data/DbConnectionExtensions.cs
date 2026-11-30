using System.Data;
using System.Data.Common;

namespace Features.Shared.Data
{
    public static class DbConnectionExtensions
    {
        public static async Task<List<T>> ReadListAsync<T>(
            this DbConnection connection,
            string sql,
            SqlParameters? parameters,
            Func<DbDataReader, T> map,
            CancellationToken cancellationToken)
        {
            await using var command = CreateCommand(connection, sql, parameters);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            return await ReadRowsAsync(reader, map, cancellationToken);
        }

        public static async Task<T?> ReadFirstOrDefaultAsync<T>(
            this DbConnection connection,
            string sql,
            SqlParameters? parameters,
            Func<DbDataReader, T> map,
            CancellationToken cancellationToken)
        {
            await using var command = CreateCommand(connection, sql, parameters);
            await using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow, cancellationToken);
            return await reader.ReadAsync(cancellationToken) ? map(reader) : default;
        }

        public static async Task<int> ReadCountAsync(
            this DbConnection connection,
            string sql,
            SqlParameters? parameters,
            CancellationToken cancellationToken)
        {
            await using var command = CreateCommand(connection, sql, parameters);
            var result = await command.ExecuteScalarAsync(cancellationToken);
            return result is null or DBNull ? 0 : Convert.ToInt32(result);
        }

        public static async Task<bool> ExistsAsync(
            this DbConnection connection,
            string sql,
            SqlParameters? parameters,
            CancellationToken cancellationToken)
        {
            await using var command = CreateCommand(connection, sql, parameters);
            var result = await command.ExecuteScalarAsync(cancellationToken);
            return result is not null and not DBNull;
        }

        public static async Task<string?> ReadFirstStringAsync(
            this DbConnection connection,
            string sql,
            SqlParameters? parameters,
            CancellationToken cancellationToken)
        {
            await using var command = CreateCommand(connection, sql, parameters);
            var result = await command.ExecuteScalarAsync(cancellationToken);
            return result is null or DBNull ? null : Convert.ToString(result);
        }

        /// <summary>
        /// Runs a two-statement script: the first returns the total count, the second returns the page rows.
        /// </summary>
        public static async Task<(int TotalCount, List<T> Items)> ReadPagedAsync<T>(
            this DbConnection connection,
            string sql,
            SqlParameters? parameters,
            Func<DbDataReader, T> map,
            CancellationToken cancellationToken)
        {
            await using var command = CreateCommand(connection, sql, parameters);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            var totalCount = 0;
            if (await reader.ReadAsync(cancellationToken))
            {
                totalCount = Convert.ToInt32(reader.GetValue(0));
            }

            await reader.NextResultAsync(cancellationToken);
            var items = await ReadRowsAsync(reader, map, cancellationToken);
            return (totalCount, items);
        }

        private static async Task<List<T>> ReadRowsAsync<T>(DbDataReader reader, Func<DbDataReader, T> map, CancellationToken cancellationToken)
        {
            var items = new List<T>();
            while (await reader.ReadAsync(cancellationToken))
            {
                items.Add(map(reader));
            }
            return items;
        }

        private static DbCommand CreateCommand(DbConnection connection, string sql, SqlParameters? parameters)
        {
            var command = connection.CreateCommand();
            command.CommandText = sql;
            if (parameters is not null)
            {
                foreach (var parameter in parameters.Items)
                {
                    command.Parameters.Add(parameter);
                }
            }
            return command;
        }
    }
}
