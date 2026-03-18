namespace InfrastructureSnapshotReporter.Domain.ValueObjects;

public sealed record SnapshotExecutionSummary(
    int TotalHosts,
    int AvailableHosts,
    int UnavailableHosts,
    double AverageCpuUsagePercent,
    double AverageMemoryUsagePercent,
    double AverageDiskUsagePercent);
