using System.Data.Common;

using Features.Alliances;
using Features.Players;
using Features.Servers;
using Features.Villages;

namespace Features.Shared.Data
{
    /// <summary>
    /// Maps rows to DTOs by column position. The SELECT column order must match the DTO constructor order.
    /// </summary>
    public static class DtoReaders
    {
        public static AllianceDto ReadAlliance(DbDataReader reader) => new(
            reader.Int(0),
            reader.Text(1),
            reader.Int(2));

        public static PlayerDto ReadPlayer(DbDataReader reader) => new(
            reader.Int(0),
            reader.Text(1),
            reader.Int(2),
            reader.Text(3),
            reader.Int(4),
            reader.Int(5));

        public static ServerDto ReadServer(DbDataReader reader) => new(
            reader.Int(0),
            reader.Text(1));

        public static VillageDto ReadVillage(DbDataReader reader) => new(
            reader.Int(0),
            reader.Int(1),
            reader.Text(2),
            reader.Int(3),
            reader.Int(4),
            (Tribe)reader.Int(5),
            reader.Int(6),
            reader.Flag(7));

        public static DetailVillageDto ReadDetailVillage(DbDataReader reader) => new(
            reader.Int(0),
            reader.Text(1),
            reader.Int(2),
            reader.Text(3),
            reader.Int(4),
            reader.Int(5),
            reader.Text(6),
            reader.Int(7),
            reader.Int(8),
            reader.Flag(9),
            (Tribe)reader.Int(10),
            reader.Int(11),
            reader.Real(12));

        private static int Int(this DbDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? 0 : Convert.ToInt32(reader.GetValue(ordinal));

        private static double Real(this DbDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? 0 : Convert.ToDouble(reader.GetValue(ordinal));

        private static bool Flag(this DbDataReader reader, int ordinal)
            => !reader.IsDBNull(ordinal) && Convert.ToBoolean(reader.GetValue(ordinal));

        private static string Text(this DbDataReader reader, int ordinal)
            => reader.IsDBNull(ordinal) ? string.Empty : reader.GetString(ordinal);
    }
}
