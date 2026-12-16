using System.Net.Http.Headers;
using Microsoft.AspNetCore.Mvc.Testing;
using Testcontainers.PostgreSql;

namespace CarWebApi.Tests;

public sealed class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private const string ConnectionStringVariable = "DatabaseConfig__PostgreSQLConnection";
    private const string ApplyMigrationsVariable = "Database__ApplyMigrations";
    private const string SigningKeyVariable = "Jwt__SigningKey";
    private const string LifetimeVariable = "Jwt__Lifetime";

    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:16").Build();

    private int _disposed;

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();
        Environment.SetEnvironmentVariable(ConnectionStringVariable, _postgres.GetConnectionString());
        Environment.SetEnvironmentVariable(ApplyMigrationsVariable, "true");
        Environment.SetEnvironmentVariable(SigningKeyVariable, TestJwt.SigningKey);
        Environment.SetEnvironmentVariable(LifetimeVariable, TestJwt.Lifetime.ToString("c", System.Globalization.CultureInfo.InvariantCulture));
    }

    public override async ValueTask DisposeAsync()
    {
        if (Interlocked.Exchange(ref _disposed, 1) == 1)
        {
            return;
        }

        Environment.SetEnvironmentVariable(ConnectionStringVariable, null);
        Environment.SetEnvironmentVariable(ApplyMigrationsVariable, null);
        Environment.SetEnvironmentVariable(SigningKeyVariable, null);
        Environment.SetEnvironmentVariable(LifetimeVariable, null);
        await _postgres.DisposeAsync();
        await base.DisposeAsync();
    }

    async Task IAsyncLifetime.DisposeAsync() => await DisposeAsync();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["DatabaseConfig:PostgreSQLConnection"] = _postgres.GetConnectionString(),
                ["Database:ApplyMigrations"] = "true",
                ["Jwt:SigningKey"] = TestJwt.SigningKey,
                ["Jwt:Lifetime"] = TestJwt.Lifetime.ToString("c", System.Globalization.CultureInfo.InvariantCulture)
            });
        });
    }

    protected override void ConfigureClient(HttpClient client)
    {
        base.ConfigureClient(client);
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", TestJwt.Create());
    }
}
