using ClosedXML.Excel;
using InfrastructureSnapshotReporter.Application.Abstractions.Services;
using InfrastructureSnapshotReporter.Domain.Entities;
using InfrastructureSnapshotReporter.Domain.ValueObjects;

namespace InfrastructureSnapshotReporter.Infrastructure.Exports.Excel;

public class SnapshotExcelExporter : ISnapshotExcelExporter
{
  public Task<string> ExportAsync(
      IReadOnlyList<InfrastructureSnapshot> snapshots,
      SnapshotExecutionSummary summary,
      string fileNamePrefix,
      CancellationToken cancellationToken = default)
  {
    var baseDirectory = Directory.GetCurrentDirectory();
    var outputDirectory = Path.Combine(baseDirectory, "samples", "outputs");

    Directory.CreateDirectory(outputDirectory);

    var safePrefix = string.IsNullOrWhiteSpace(fileNamePrefix)
        ? "infrastructure-snapshot"
        : fileNamePrefix.Trim();

    var fileName = $"{safePrefix}-{DateTime.UtcNow:yyyyMMdd-HHmmss}.xlsx";
    var filePath = Path.Combine(outputDirectory, fileName);

    using var workbook = new XLWorkbook();

    BuildSnapshotsWorksheet(workbook, snapshots);
    BuildSummaryWorksheet(workbook, summary);

    workbook.SaveAs(filePath);

    return Task.FromResult(filePath);
  }

  private static void BuildSnapshotsWorksheet(
      XLWorkbook workbook,
      IReadOnlyList<InfrastructureSnapshot> snapshots)
  {
    var worksheet = workbook.Worksheets.Add("Snapshots");

    var headers = new[]
    {
            "HostName",
            "GroupName",
            "CpuUsagePercent",
            "MemoryUsagePercent",
            "DiskUsagePercent",
            "AvailabilityPercent",
            "Status",
            "CollectedAtUtc"
        };

    for (var i = 0; i < headers.Length; i++)
    {
      worksheet.Cell(1, i + 1).Value = headers[i];
    }

    var headerRange = worksheet.Range(1, 1, 1, headers.Length);
    headerRange.Style.Font.Bold = true;
    headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;

    var row = 2;

    foreach (var snapshot in snapshots)
    {
      worksheet.Cell(row, 1).Value = snapshot.HostName;
      worksheet.Cell(row, 2).Value = snapshot.GroupName;
      worksheet.Cell(row, 3).Value = snapshot.CpuUsagePercent;
      worksheet.Cell(row, 4).Value = snapshot.MemoryUsagePercent;
      worksheet.Cell(row, 5).Value = snapshot.DiskUsagePercent;
      worksheet.Cell(row, 6).Value = snapshot.AvailabilityPercent;
      worksheet.Cell(row, 7).Value = snapshot.Status;
      worksheet.Cell(row, 8).Value = snapshot.CollectedAtUtc;

      row++;
    }

    if (row > 2)
    {
      worksheet.Range(1, 1, row - 1, headers.Length).SetAutoFilter();
    }

    worksheet.SheetView.FreezeRows(1);
    worksheet.Columns().AdjustToContents();
  }

  private static void BuildSummaryWorksheet(
      XLWorkbook workbook,
      SnapshotExecutionSummary summary)
  {
    var worksheet = workbook.Worksheets.Add("Summary");

    worksheet.Cell(1, 1).Value = "Metric";
    worksheet.Cell(1, 2).Value = "Value";

    var headerRange = worksheet.Range(1, 1, 1, 2);
    headerRange.Style.Font.Bold = true;
    headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;

    worksheet.Cell(2, 1).Value = "TotalHosts";
    worksheet.Cell(2, 2).Value = summary.TotalHosts;

    worksheet.Cell(3, 1).Value = "AvailableHosts";
    worksheet.Cell(3, 2).Value = summary.AvailableHosts;

    worksheet.Cell(4, 1).Value = "UnavailableHosts";
    worksheet.Cell(4, 2).Value = summary.UnavailableHosts;

    worksheet.Cell(5, 1).Value = "AverageCpuUsagePercent";
    worksheet.Cell(5, 2).Value = summary.AverageCpuUsagePercent;

    worksheet.Cell(6, 1).Value = "AverageMemoryUsagePercent";
    worksheet.Cell(6, 2).Value = summary.AverageMemoryUsagePercent;

    worksheet.Cell(7, 1).Value = "AverageDiskUsagePercent";
    worksheet.Cell(7, 2).Value = summary.AverageDiskUsagePercent;

    worksheet.Columns().AdjustToContents();
  }
}
