using Agenda.Application.Authentication;
using Agenda.Application.Contacts;
using Agenda.Application.Contacts.Queries;
using Agenda.Infrastructure.Authentication;
using Agenda.Infrastructure.Contacts;
using Agenda.Infrastructure.Contacts.Queries;
using Agenda.Infrastructure.Identity;
using Agenda.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Agenda.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Agenda")
            ?? throw new InvalidOperationException("ConnectionStrings:Agenda is required.");

        services.AddDbContext<AgendaDbContext>(options =>
            options.UseNpgsql(
                connectionString,
                postgres => postgres.MigrationsAssembly(typeof(AgendaDbContext).Assembly.FullName)));

        services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 8;
                options.Password.RequiredUniqueChars = 1;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<AgendaDbContext>();

        services.AddScoped<IIdentityAuthService, IdentityAuthService>();
        services.AddSingleton<IAccessTokenService, JwtTokenService>();
        services.AddScoped<IContactCommandRepository, ContactCommandRepository>();
        services.AddScoped<IContactUpdateRepository, ContactUpdateRepository>();
        services.AddScoped<IContactLifecycleRepository, ContactLifecycleRepository>();
        services.AddScoped<IContactReadRepository, ContactReadRepository>();
        services.AddScoped<IDeletedContactReadRepository, DeletedContactReadRepository>();
        services.AddSingleton<IDbConnectionFactory>(
            _ => new DapperConnectionFactory(connectionString));

        return services;
    }
}
