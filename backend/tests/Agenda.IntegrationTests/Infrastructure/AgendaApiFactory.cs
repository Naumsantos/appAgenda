using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Agenda.IntegrationTests.Infrastructure;

public sealed class AgendaApiFactory(PostgresFixture postgresFixture)
    : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        var signingKey = Convert.ToBase64String(
            Enumerable.Range(0, 32).Select(value => (byte)value).ToArray());
        builder.UseSetting("ConnectionStrings:Agenda", postgresFixture.ConnectionString);
        builder.UseSetting("Jwt:SigningKey", signingKey);
    }
}
