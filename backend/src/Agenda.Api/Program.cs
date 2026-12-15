using Agenda.Api.Configuration;
using Agenda.Api.Errors;
using Agenda.Api.Health;
using Agenda.Application;
using Agenda.Infrastructure;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog(LoggingRegistration.Configure);
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddAgendaAuthentication(builder.Configuration, builder.Environment);
builder.Services.AddAgendaOpenApi();
builder.Services.AddExceptionHandler<ProblemDetailsExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddControllers();
builder.Services.AddHealthChecks().AddCheck<ReadinessHealthCheck>("database");

var app = builder.Build();

await app.ApplyDatabaseMigrationsAsync();

app.UseExceptionHandler();
app.UseSerilogRequestLogging();
app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");
app.Run();

public partial class Program { }
