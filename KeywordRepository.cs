using DoNotDelete;
using Microsoft.Data.Sqlite;

namespace Repository;

public sealed class KeywordRepository
{
    private static readonly Lazy<KeywordRepository> _instance =
        new(() => new KeywordRepository());

    private readonly string connectionString;

    public static KeywordRepository Instance => _instance.Value;

    private KeywordRepository()
    {
        connectionString = "Data Source=moderator.db";
    }

    public async Task InitializeAsync()
    {
        await using var connection = new SqliteConnection(connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS Keywords (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Keyword TEXT NOT NULL UNIQUE COLLATE NOCASE
            );
            """;

        await command.ExecuteNonQueryAsync();
    }

    public async Task<List<string>> GetAllAsync()
    {
        var keywords = new List<string>();

        await using var connection = new SqliteConnection(connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT Keyword FROM Keywords";

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            keywords.Add(reader.GetString(0));
        }

        return keywords;
    }

    public async Task<bool> AddAsync(string keyword)
    {
        await using var connection = new SqliteConnection(connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = "INSERT OR IGNORE INTO Keywords (Keyword) VALUES (@keyword)";
        command.Parameters.AddWithValue("@keyword", keyword);

        return await command.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> DeleteAsync(string keyword)
    {
        Console.WriteLine("Sigur vrei sa stergi cuvantul?(Y/N)");
        bool deleteok=false;
        while(!deleteok)
        {
            string? confirm= Console.ReadLine();
            if (confirm == null)
            {
                Console.WriteLine("Raspunsul nu poate fi null!");
            }else if (confirm.IsWhiteSpace())
            {
                Console.WriteLine("Raspunsul nu poate fi gol!");
            }else if (confirm.Trim().ToLower().Equals("y"))
            {
                
            await using var connection = new SqliteConnection(connectionString);
            await connection.OpenAsync();

            await using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Keywords WHERE Keyword = @keyword";
            command.Parameters.AddWithValue("@keyword", keyword);
            return await command.ExecuteNonQueryAsync() > 0;
            }
            else
            {
                throw new DoNotDeleteException("Cuvantul nu a fost sters!");
            }
        }
        return false;
        
    }
    public async Task<bool> Afisare()
    {
        await using var connection = new SqliteConnection(connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT Keyword FROM Keywords";

        return await command.ExecuteNonQueryAsync() >0;
    }
}
