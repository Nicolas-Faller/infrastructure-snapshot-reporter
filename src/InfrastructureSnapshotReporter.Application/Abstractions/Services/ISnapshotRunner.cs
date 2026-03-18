namespace InfrastructureSnapshotReporter.Application.Abstractions.Services;

public interface ISnapshotRunner
{
  Task RunAsync(CancellationToken cancellationToken = default);
}
