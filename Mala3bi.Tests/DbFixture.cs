using Mala3bi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
namespace Mala3bi.Tests;

public class DbFixture : IAsyncLifetime
{
    private string _connectionString = string.Empty;
    private static readonly SemaphoreSlim Gate = new(1, 1);
    private static bool _migrated;





    public async Task InitializeAsync()
    {
        var config = new ConfigurationBuilder()
            .AddUserSecrets<DbFixture>(optional: true)
            .AddEnvironmentVariables()
            .Build();

        _connectionString = config["MALA3BI_TEST_DB"]
            ?? throw new InvalidOperationException(
                 "MALA3BI_TEST_DB is not set. Put it in the Tests project's User Secrets");

        await MigrateOnce(_connectionString);
    }




    public Task DisposeAsync() => Task.CompletedTask;

    private async Task MigrateOnce(string cs)
    {
        await Gate.WaitAsync();
        try
        {
            if (_migrated) return;
            await using var db = CreateContext();
            await db.Database.MigrateAsync();
            _migrated = true;
        }
        finally { Gate.Release(); }
    }




    public AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(_connectionString, npgsql => npgsql.MigrationsAssembly("Mala3bi.Infrastructure")).Options;

        return new AppDbContext(options);

    }
}

