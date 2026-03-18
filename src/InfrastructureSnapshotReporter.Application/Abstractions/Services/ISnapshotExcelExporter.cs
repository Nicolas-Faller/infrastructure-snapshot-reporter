using InfrastructureSnapshotReporter.Domain.Entities;
using InfrastructureSnapshotReporter.Domain.ValueObjects;

namespace InfrastructureSnapshotReporter.Application.Abstractions.Services;

public interface ISnapshotExcelExporter
{
  Task<string> ExportAsync(
      IReadOnlyList<InfrastructureSnapshot> snapshots,
      SnapshotExecutionSummary summary,
      string fileNamePrefix,
      CancellationToken cancellationToken = default);
}
