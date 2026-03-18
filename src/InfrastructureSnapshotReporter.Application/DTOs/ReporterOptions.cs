namespace InfrastructureSnapshotReporter.Application.DTOs;

public sealed class ReporterOptions
{
  public string? GroupNameFilter { get; init; }
  public string? HostNameContains { get; init; }
  public bool IncludeOnlyAvailable { get; init; }
  public string ExportFileNamePrefix { get; init; } = "infrastructure-snapshot";
}
