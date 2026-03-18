using Microsoft.Extensions.Logging;
using InfrastructureSnapshotReporter.Application.Abstractions.Clients;
using InfrastructureSnapshotReporter.Application.DTOs;
using InfrastructureSnapshotReporter.Domain.Entities;

namespace InfrastructureSnapshotReporter.Infrastructure.Clients;

public class InfrastructureDataClient : IInfrastructureDataClient
{
  private readonly HttpClient _httpClient;
  private readonly ILogger<InfrastructureDataClient> _logger;

  public InfrastructureDataClient(
      HttpClient httpClient,
      ILogger<InfrastructureDataClient> logger)
  {
    _httpClient = httpClient;
    _logger = logger;
  }

  public async Task<string> AuthenticateAsync(
      MonitoringSourceOptions options,
      CancellationToken cancellationToken = default)
  {
    if (options.UseMock)
    {
      _logger.LogInformation("Mock authentication enabled for {Url}", options.Url);
      await Task.Delay(50, cancellationToken);
      return $"mock-token-{Guid.NewGuid():N}";
    }

    _logger.LogInformation("Authenticating against {Url}", options.Url);
    throw new NotImplementedException("Real API authentication will be implemented in the next step.");
  }

  public async Task<IReadOnlyList<InfrastructureSnapshot>> GetSnapshotsAsync(
      MonitoringSourceOptions options,
      string authToken,
      string? groupNameFilter,
      string? hostNameContains,
      bool includeOnlyAvailable,
      CancellationToken cancellationToken = default)
  {
    if (options.UseMock)
    {
      _logger.LogInformation("Mock snapshot retrieval enabled for {Url}", options.Url);

      var snapshots = CreateMockSnapshots();

      if (!string.IsNullOrWhiteSpace(groupNameFilter))
      {
        snapshots = snapshots
            .Where(x => x.GroupName.Equals(groupNameFilter, StringComparison.OrdinalIgnoreCase))
            .ToList();
      }

      if (!string.IsNullOrWhiteSpace(hostNameContains))
      {
        var term = hostNameContains.Trim();

        snapshots = snapshots
            .Where(x => x.HostName.Contains(term, StringComparison.OrdinalIgnoreCase))
            .ToList();
      }

      if (includeOnlyAvailable)
      {
        snapshots = snapshots
            .Where(x => x.Status.Equals("Available", StringComparison.OrdinalIgnoreCase))
            .ToList();
      }

      await Task.Delay(100, cancellationToken);

      return snapshots;
    }

    _logger.LogInformation("Retrieving infrastructure snapshots from {Url}", options.Url);
    throw new NotImplementedException("Real API snapshot retrieval will be implemented in the next step.");
  }

  private static List<InfrastructureSnapshot> CreateMockSnapshots()
  {
    return
    [
        new InfrastructureSnapshot(
                HostName: "app-prod-01",
                GroupName: "Production Servers",
                CpuUsagePercent: 42.5,
                MemoryUsagePercent: 67.3,
                DiskUsagePercent: 58.1,
                AvailabilityPercent: 99.98,
                Status: "Available",
                CollectedAtUtc: DateTime.UtcNow),

            new InfrastructureSnapshot(
                HostName: "db-prod-01",
                GroupName: "Production Servers",
                CpuUsagePercent: 76.2,
                MemoryUsagePercent: 81.4,
                DiskUsagePercent: 72.9,
                AvailabilityPercent: 99.50,
                Status: "Available",
                CollectedAtUtc: DateTime.UtcNow),

            new InfrastructureSnapshot(
                HostName: "cache-dev-01",
                GroupName: "Development Servers",
                CpuUsagePercent: 19.7,
                MemoryUsagePercent: 34.8,
                DiskUsagePercent: 40.0,
                AvailabilityPercent: 97.40,
                Status: "Unavailable",
                CollectedAtUtc: DateTime.UtcNow),

            new InfrastructureSnapshot(
                HostName: "web-prod-02",
                GroupName: "Production Servers",
                CpuUsagePercent: 55.1,
                MemoryUsagePercent: 63.2,
                DiskUsagePercent: 61.7,
                AvailabilityPercent: 99.90,
                Status: "Available",
                CollectedAtUtc: DateTime.UtcNow)
    ];
  }
}
