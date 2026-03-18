using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using InfrastructureSnapshotReporter.Application.Abstractions.Clients;
using InfrastructureSnapshotReporter.Application.Abstractions.Services;
using InfrastructureSnapshotReporter.Application.DTOs;
using InfrastructureSnapshotReporter.Domain.Entities;
using InfrastructureSnapshotReporter.Domain.ValueObjects;

namespace InfrastructureSnapshotReporter.Application.Services;

public class SnapshotRunner : ISnapshotRunner
{
  private readonly ILogger<SnapshotRunner> _logger;
  private readonly IInfrastructureDataClient _infrastructureDataClient;
  private readonly ISnapshotExcelExporter _snapshotExcelExporter;
  private readonly IOptionsMonitor<MonitoringSourceOptions> _sourceOptionsMonitor;
  private readonly IOptions<ReporterOptions> _reporterOptions;

  public SnapshotRunner(
      ILogger<SnapshotRunner> logger,
      IInfrastructureDataClient infrastructureDataClient,
      ISnapshotExcelExporter snapshotExcelExporter,
      IOptionsMonitor<MonitoringSourceOptions> sourceOptionsMonitor,
      IOptions<ReporterOptions> reporterOptions)
  {
    _logger = logger;
    _infrastructureDataClient = infrastructureDataClient;
    _snapshotExcelExporter = snapshotExcelExporter;
    _sourceOptionsMonitor = sourceOptionsMonitor;
    _reporterOptions = reporterOptions;
  }

  public async Task RunAsync(CancellationToken cancellationToken = default)
  {
    var source = _sourceOptionsMonitor.Get("Source");
    var reporter = _reporterOptions.Value;

    ValidateSource(source);

    _logger.LogInformation("Infrastructure Snapshot Reporter started.");
    _logger.LogInformation("Source URL: {Url}", source.Url);
    _logger.LogInformation("GroupNameFilter: {GroupNameFilter}", reporter.GroupNameFilter);
    _logger.LogInformation("HostNameContains: {HostNameContains}", reporter.HostNameContains);
    _logger.LogInformation("IncludeOnlyAvailable: {IncludeOnlyAvailable}", reporter.IncludeOnlyAvailable);
    _logger.LogInformation("ExportFileNamePrefix: {ExportFileNamePrefix}", reporter.ExportFileNamePrefix);

    var authToken = await _infrastructureDataClient.AuthenticateAsync(source, cancellationToken);

    _logger.LogInformation("Authentication succeeded. Token length: {Length}", authToken.Length);

    var snapshots = await _infrastructureDataClient.GetSnapshotsAsync(
        source,
        authToken,
        reporter.GroupNameFilter,
        reporter.HostNameContains,
        reporter.IncludeOnlyAvailable,
        cancellationToken);

    _logger.LogInformation("Retrieved {Count} infrastructure snapshots.", snapshots.Count);

    foreach (var snapshot in snapshots.Take(5))
    {
      _logger.LogInformation(
          "Host: {HostName} | Group: {GroupName} | CPU: {Cpu}% | Memory: {Memory}% | Disk: {Disk}% | Availability: {Availability}% | Status: {Status}",
          snapshot.HostName,
          snapshot.GroupName,
          snapshot.CpuUsagePercent,
          snapshot.MemoryUsagePercent,
          snapshot.DiskUsagePercent,
          snapshot.AvailabilityPercent,
          snapshot.Status);
    }

    var summary = BuildSummary(snapshots);

    _logger.LogInformation("Snapshot summary:");
    _logger.LogInformation("TotalHosts: {TotalHosts}", summary.TotalHosts);
    _logger.LogInformation("AvailableHosts: {AvailableHosts}", summary.AvailableHosts);
    _logger.LogInformation("UnavailableHosts: {UnavailableHosts}", summary.UnavailableHosts);
    _logger.LogInformation("AverageCpuUsagePercent: {AverageCpuUsagePercent}", summary.AverageCpuUsagePercent);
    _logger.LogInformation("AverageMemoryUsagePercent: {AverageMemoryUsagePercent}", summary.AverageMemoryUsagePercent);
    _logger.LogInformation("AverageDiskUsagePercent: {AverageDiskUsagePercent}", summary.AverageDiskUsagePercent);

    var exportPath = await _snapshotExcelExporter.ExportAsync(
        snapshots,
        summary,
        reporter.ExportFileNamePrefix,
        cancellationToken);

    _logger.LogInformation("Excel report saved at: {ExportPath}", exportPath);
  }

  private static SnapshotExecutionSummary BuildSummary(
      IReadOnlyList<InfrastructureSnapshot> snapshots)
  {
    if (snapshots.Count == 0)
    {
      return new SnapshotExecutionSummary(
          TotalHosts: 0,
          AvailableHosts: 0,
          UnavailableHosts: 0,
          AverageCpuUsagePercent: 0,
          AverageMemoryUsagePercent: 0,
          AverageDiskUsagePercent: 0);
    }

    var availableHosts = snapshots.Count(x => x.Status.Equals("Available", StringComparison.OrdinalIgnoreCase));
    var unavailableHosts = snapshots.Count - availableHosts;

    return new SnapshotExecutionSummary(
        TotalHosts: snapshots.Count,
        AvailableHosts: availableHosts,
        UnavailableHosts: unavailableHosts,
        AverageCpuUsagePercent: Math.Round(snapshots.Average(x => x.CpuUsagePercent), 2),
        AverageMemoryUsagePercent: Math.Round(snapshots.Average(x => x.MemoryUsagePercent), 2),
        AverageDiskUsagePercent: Math.Round(snapshots.Average(x => x.DiskUsagePercent), 2));
  }

  private static void ValidateSource(MonitoringSourceOptions options)
  {
    if (string.IsNullOrWhiteSpace(options.Url))
      throw new InvalidOperationException("Source:Url is required.");

    if (string.IsNullOrWhiteSpace(options.Username))
      throw new InvalidOperationException("Source:Username is required.");

    if (string.IsNullOrWhiteSpace(options.Password))
      throw new InvalidOperationException("Source:Password is required.");
  }
}
