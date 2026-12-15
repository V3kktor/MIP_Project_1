using Microsoft.Data.Sqlite;
using ProjectModerator;

namespace Repository
{
    public record ModerationLogEntry(DateTime CreatedAt, string Text, Verdict Verdict);

    public sealed class ModerationLogRepository
    {
        private static readonly Lazy<ModerationLogRepository> _instance =
            new(() => new ModerationLogRepository());

        private readonly string connectionString;

        public static ModerationLogRepository Instance => _instance.Value;

        private ModerationLogRepository()
        {
            connectionString = "Data Source=moderator.db";
        }

        public async Task InitializeAsync()
        {
            await using var connection = new SqliteConnection(connectionString);
            await connection.OpenAsync();

            await using var command = connection.CreateCommand();
            command.CommandText = """
                CREATE TABLE IF NOT EXISTS Moderations (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    CreatedAt TEXT NOT NULL,
                    Text TEXT NOT NULL,
                    Verdict TEXT NOT NULL
                );
                """;

            await command.ExecuteNonQueryAsync();
        }

        public async Task LogAsync(ModerationResult result)
        {
            ArgumentNullException.ThrowIfNull(result);
            var originalText = result.Text
                ?? throw new InvalidOperationException("Moderation result text cannot be null.");

            await using var connection = new SqliteConnection(connectionString);
            await connection.OpenAsync();

            await using var command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO Moderations (CreatedAt, Text, Verdict)
                VALUES (@createdAt, @text, @verdict);
                """;
            command.Parameters.AddWithValue("@createdAt", DateTime.UtcNow.ToString("o"));
            command.Parameters.AddWithValue("@text", originalText);
            command.Parameters.AddWithValue("@verdict", result.Verdict.ToString());

            await command.ExecuteNonQueryAsync();
        }

        public async Task<List<ModerationLogEntry>> GetRecentAsync(int count)
        {
            var entries = new List<ModerationLogEntry>();

            await using var connection = new SqliteConnection(connectionString);
            await connection.OpenAsync();

            await using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT CreatedAt, Text, Verdict
                FROM Moderations
                ORDER BY Id DESC
                LIMIT @count;
                """;
            command.Parameters.AddWithValue("@count", count);

            await using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                entries.Add(new ModerationLogEntry(
                    DateTime.Parse(reader.GetString(0)),
                    reader.GetString(1),
                    Enum.Parse<Verdict>(reader.GetString(2))));
            }

            return entries;
        }
    }
}