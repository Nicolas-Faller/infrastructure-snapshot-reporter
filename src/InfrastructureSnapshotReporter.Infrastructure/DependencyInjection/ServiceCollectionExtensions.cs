using System.Net.Http.Headers;
using Microsoft.Extensions.DependencyInjection;
using InfrastructureSnapshotReporter.Application.Abstractions.Clients;
using InfrastructureSnapshotReporter.Application.Abstractions.Services;
using InfrastructureSnapshotReporter.Infrastructure.Clients;
using InfrastructureSnapshotReporter.Infrastructure.Exports.Excel;

namespace InfrastructureSnapshotReporter.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
  public static IServiceCollection AddInfrastructure(this IServiceCollection services)
  {
    services.AddHttpClient<IInfrastructureDataClient, InfrastructureDataClient>(client =>
    {
      client.Timeout = TimeSpan.FromSeconds(60);
      client.DefaultRequestHeaders.Accept.Clear();
      client.DefaultRequestHeaders.Accept.Add(
              new MediaTypeWithQualityHeaderValue("application/json"));
    });

    services.AddScoped<ISnapshotExcelExporter, SnapshotExcelExporter>();

    return services;
  }
}
