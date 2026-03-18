using InfrastructureSnapshotReporter.Application.DTOs;
using InfrastructureSnapshotReporter.Domain.Entities;

namespace InfrastructureSnapshotReporter.Application.Abstractions.Clients;

public interface IInfrastructureDataClient
{
  Task<string> AuthenticateAsync(
      MonitoringSourceOptions options,
      CancellationToken cancellationToken = default);

  Task<IReadOnlyList<InfrastructureSnapshot>> GetSnapshotsAsync(
      MonitoringSourceOptions options,
      string authToken,
      string? groupNameFilter,
      string? hostNameContains,
      bool includeOnlyAvailable,
      CancellationToken cancellationToken = default);
}
