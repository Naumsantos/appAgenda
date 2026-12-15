using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace Agenda.IntegrationTests.Infrastructure;

public sealed class AgendaApiFactory(PostgresFixture postgresFixture)
    : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            var signingKey = Convert.ToBase64String(
                Enumerable.Range(0, 32).Select(value => (byte)value).ToArray());
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Agenda"] = postgresFixture.ConnectionString,
                ["Jwt:SigningKey"] = signingKey
            });
        });
    }
}
