using MySqlConnector;

namespace DapperPractice.Console;

public abstract class BaseRepository<T>
{
    private readonly string _connectionString;

    protected BaseRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    protected MySqlConnection CreateConnection()
    {
        return new MySqlConnection(_connectionString);
    }

    protected async Task<MySqlConnection> CreateOpenConnectionAsync()
    {
        var connection = CreateConnection();

        try
        {
            await connection.OpenAsync();
            return connection;
        }
        catch
        {
            await connection.DisposeAsync();
            throw;
        }
    }
}