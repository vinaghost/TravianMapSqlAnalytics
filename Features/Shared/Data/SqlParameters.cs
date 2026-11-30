using System.Globalization;

using MySqlConnector;

namespace Features.Shared.Data
{
    public sealed class SqlParameters
    {
        private readonly List<MySqlParameter> _items = [];

        public IReadOnlyList<MySqlParameter> Items => _items;

        public SqlParameters Add(string name, object? value)
        {
            _items.Add(new MySqlParameter(name, value ?? DBNull.Value));
            return this;
        }

        /// <summary>
        /// Adds one parameter per value and returns the SQL fragment to use in place of the list, e.g. "(@Ids_0,@Ids_1)".
        /// </summary>
        public string AddList(string name, IEnumerable<int> values)
        {
            var names = new List<string>();
            foreach (var value in values)
            {
                var parameterName = string.Create(CultureInfo.InvariantCulture, $"{name}_{names.Count}");
                Add(parameterName, value);
                names.Add($"@{parameterName}");
            }

            if (names.Count == 0)
            {
                throw new ArgumentException("List parameter must contain at least one value.", nameof(values));
            }

            return $"({string.Join(',', names)})";
        }
    }
}
