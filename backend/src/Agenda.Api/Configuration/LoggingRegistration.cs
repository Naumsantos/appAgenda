using Serilog;
using Serilog.Events;

namespace Agenda.Api.Configuration;

public static class LoggingRegistration
{
    private static readonly HashSet<string> SensitiveProperties =
        new(StringComparer.OrdinalIgnoreCase)
        {
            "Authorization",
            "Password",
            "Token",
            "Email",
            "Phone",
            "ContactName"
        };

    public static void Configure(
        HostBuilderContext context,
        LoggerConfiguration loggerConfiguration)
    {
        loggerConfiguration
            .ReadFrom.Configuration(context.Configuration)
            .Enrich.FromLogContext()
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
            .Filter.ByExcluding(logEvent =>
                logEvent.Properties.Keys.Any(SensitiveProperties.Contains))
            .WriteTo.Console();
    }
}
