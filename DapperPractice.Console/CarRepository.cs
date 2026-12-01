using Dapper;
using DefaultNamespace;

namespace DapperPractice.Console;

public class CarRepository : BaseRepository<Car>, ICarRepository
{
    public CarRepository(string connectionString)
        : base(connectionString)
    {

    }

    public async Task<Car> Insert(Car car)
    {
        using var connection = await CreateOpenConnectionAsync();

        string sql = """
                     INSERT INTO cars (Name, MaxSpeed)
                     VALUES (@Name, @MaxSpeed); 

                     SELECT LAST_INSERT_ID();
                     """;

        int newId = await connection.ExecuteScalarAsync<int>(sql, new
        {
            car.Name,
            car.MaxSpeed
        });

        car.Id = newId;

        return car;
    }

    public async Task<Car?> Get(string name)
    {
        using var connection = await CreateOpenConnectionAsync();

        string sql = """
                     SELECT Id, Name, MaxSpeed
                     FROM cars
                     WHERE Name = @Name
                     ORDER BY Id
                     LIMIT 1
                     """;

        Car? car = await connection.QueryFirstOrDefaultAsync<Car>(
            sql,
            new { Name = name });

        return car;
    }

    public async Task<IEnumerable<Car>> Select()
    {
        using var connection = await CreateOpenConnectionAsync();

        string sql = """
                     SELECT Id, Name, MaxSpeed
                     FROM cars
                     ORDER BY Id
                     """;

        return await connection.QueryAsync<Car>(sql);
    }

    public async Task<Car?> Delete(string name)
    {
        using var connection = await CreateOpenConnectionAsync();

        string sql = """
                     SELECT Id, Name, MaxSpeed
                     FROM cars
                     WHERE Name = @Name
                     ORDER BY Id
                     LIMIT 1
                     """;

        Car? car = await connection.QueryFirstOrDefaultAsync<Car>(
            sql,
            new { Name = name });

        if (car is null)
        {
            return null;
        }

        string deleteSql = """
                           DELETE FROM cars
                           WHERE Id = @Id;
                           """;

        int affectedRows = await connection.ExecuteAsync(
            deleteSql,
            new { car.Id });

        return affectedRows > 0 ? car : null;
    }

    public async Task<Car?> Update(string name, string newName)
    {
        using var connection = await CreateOpenConnectionAsync();

        string selectSql = """
                           SELECT Id, Name, MaxSpeed
                           FROM cars
                           WHERE Name = @Name
                           ORDER BY Id
                           LIMIT 1
                           """;

        Car? car = await connection.QueryFirstOrDefaultAsync<Car>(
            selectSql,
            new { Name = name });

        if (car is null)
        {
            return null;
        }

        string updateSql = """
                           UPDATE cars
                           SET Name = @NewName
                           WHERE Id = @Id;
                           """;

        await connection.ExecuteAsync(updateSql, new
        {
            car.Id,
            NewName = newName
        });

        string getUpdatedSql = """
                               SELECT Id, Name, MaxSpeed
                               FROM cars
                               WHERE Id = @Id;
                               """;

        return await connection.QueryFirstOrDefaultAsync<Car>(
            getUpdatedSql,
            new { car.Id }
        );
    }
}