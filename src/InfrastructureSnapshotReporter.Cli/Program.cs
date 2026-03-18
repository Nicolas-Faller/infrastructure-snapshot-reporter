using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using InfrastructureSnapshotReporter.Application.Abstractions.Services;
using InfrastructureSnapshotReporter.Application.DTOs;
using InfrastructureSnapshotReporter.Application.Services;
using InfrastructureSnapshotReporter.Infrastructure.DependencyInjection;

var settings = new HostApplicationBuilderSettings
{
  Args = args,
  ContentRootPath = AppContext.BaseDirectory
};

var builder = Host.CreateApplicationBuilder(settings);

builder.Services.Configure<MonitoringSourceOptions>(
    "Source",
    builder.Configuration.GetSection("Source"));

builder.Services.Configure<ReporterOptions>(
    builder.Configuration.GetSection("Reporter"));

builder.Services.AddInfrastructure();
builder.Services.AddScoped<ISnapshotRunner, SnapshotRunner>();

using var host = builder.Build();
using var scope = host.Services.CreateScope();

var runner = scope.ServiceProvider.GetRequiredService<ISnapshotRunner>();
await runner.RunAsync();
