using System.Threading.Tasks;
using Xunit;
using Testcontainers.PostgreSql;
using Npgsql;
using Dapper;

public class PostgreSqlContainerTests : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgresContainer;

    public PostgreSqlContainerTests()
    {
        _postgresContainer = new PostgreSqlBuilder()
            .WithDatabase("testdb")
            .WithUsername("postgres")
            .WithPassword("postgres")
            .Build();
    }

    public async Task InitializeAsync()
    {
        await _postgresContainer.StartAsync();
    }

    public async Task DisposeAsync()
    {
        await _postgresContainer.DisposeAsync();
    }

    [Fact]
    public async Task Should_Insert_And_Retrieve_Data()
    {
        await using var connection = new NpgsqlConnection(_postgresContainer.GetConnectionString());
        await connection.OpenAsync();

        await connection.ExecuteAsync("CREATE TABLE flights (id SERIAL PRIMARY KEY, airline TEXT);");
        await connection.ExecuteAsync("INSERT INTO flights (airline) VALUES ('IndiGo');");

        var airline = await connection.QuerySingleAsync<string>("SELECT airline FROM flights WHERE id = 1;");

        Assert.Equal("IndiGo", airline);
    }
}
