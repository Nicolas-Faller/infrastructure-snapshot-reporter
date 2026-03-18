namespace InfrastructureSnapshotReporter.Domain.Entities;

public sealed record InfrastructureSnapshot(
    string HostName,
    string GroupName,
    double CpuUsagePercent,
    double MemoryUsagePercent,
    double DiskUsagePercent,
    double AvailabilityPercent,
    string Status,
    DateTime CollectedAtUtc);
