<div align="center">

# Infrastructure Snapshot Reporter

A .NET 8 CLI application for collecting infrastructure metrics, filtering snapshot data, calculating summary indicators, and exporting the results to Excel.

</div>

---

## Overview

**Infrastructure Snapshot Reporter** is a backend and automation-focused portfolio project designed to simulate a real operational reporting workflow for infrastructure environments.

The application retrieves infrastructure snapshot data from a monitoring source, applies optional filters, calculates summary metrics, and generates an Excel report for operational analysis.

The project currently supports:

- configuration-based monitoring source setup
- mock authentication
- mock infrastructure snapshot retrieval
- filtering by group and host name
- optional availability-only filtering
- summary calculation
- Excel report generation

This project was built to demonstrate practical backend and reporting skills in a scenario that resembles operational monitoring and infrastructure reporting workflows.

---

## Features

- Read source configuration from `appsettings.json`
- Authenticate against a monitoring source
- Retrieve infrastructure snapshot data
- Filter by group name
- Filter by host name
- Include only available hosts when needed
- Calculate summary indicators
- Export snapshots and summary data to Excel
- Run fully in mock mode without external dependencies

---

## Tech Stack

- **.NET 8**
- **C#**
- **Console / CLI application**
- **Microsoft.Extensions.Hosting**
- **Microsoft.Extensions.Options**
- **Microsoft.Extensions.DependencyInjection**
- **HttpClient**
- **ClosedXML**
- **xUnit**
- **FluentAssertions**
- **FluentValidation**

---

## Project Structure

```text
infrastructure-snapshot-reporter/
├── src/
│   ├── InfrastructureSnapshotReporter.Cli/
│   ├── InfrastructureSnapshotReporter.Application/
│   ├── InfrastructureSnapshotReporter.Domain/
│   └── InfrastructureSnapshotReporter.Infrastructure/
├── tests/
│   ├── InfrastructureSnapshotReporter.UnitTests/
│   └── InfrastructureSnapshotReporter.IntegrationTests/
├── samples/
│   ├── mock-data/
│   └── outputs/
└── README.md
```

---

## Architecture

### Domain
Core entities and value objects such as infrastructure snapshots and execution summary models.

### Application
Contracts, DTOs, and orchestration logic for snapshot collection and reporting.

### Infrastructure
Monitoring data client, mock data flow, dependency injection setup, and Excel export implementation.

### CLI
Application entry point, configuration loading, dependency injection bootstrap, and execution startup.

---

## Main Use Case

Infrastructure teams often need a quick consolidated view of host-level operational metrics such as CPU, memory, disk usage, availability, and status.

This project simulates that workflow by:

- connecting to a monitoring source
- retrieving host snapshot data
- filtering the dataset
- calculating summary metrics
- generating an Excel report for operational review

This makes the tool a strong portfolio example of:

- monitoring-oriented backend tooling
- reporting automation
- configuration-driven execution
- structured export generation

---

## Configuration

The application uses `appsettings.json`.

Example:

```json
{
  "Source": {
    "Url": "https://mock-monitoring-api.local",
    "Username": "reporter-user",
    "Password": "change-me",
    "UseMock": true
  },
  "Reporter": {
    "GroupNameFilter": "Production Servers",
    "HostNameContains": "",
    "IncludeOnlyAvailable": false,
    "ExportFileNamePrefix": "infrastructure-snapshot"
  }
}
```

### Important fields

- `UseMock`: enables local execution without a real monitoring API
- `GroupNameFilter`: filters snapshots by infrastructure group
- `HostNameContains`: filters hosts by partial name
- `IncludeOnlyAvailable`: includes only hosts marked as available
- `ExportFileNamePrefix`: defines the generated Excel file name prefix

---

## Execution Flow

1. Load configuration
2. Authenticate against the monitoring source
3. Retrieve infrastructure snapshots
4. Apply optional filters
5. Calculate summary metrics
6. Export snapshots and summary to Excel

---

## Mock Mode

Mock mode exists to make the project fully runnable without external dependencies.

When `UseMock = true`, the application:

- returns a fake authentication token
- loads mock infrastructure snapshots
- applies filters locally
- calculates summary metrics
- generates a real Excel report

This allows the full reporting flow to be demonstrated locally.

---

## Current Mock Scenario

With the default mock setup:

- group filter: `Production Servers`
- retrieved hosts: `3`
- available hosts: `3`
- unavailable hosts: `0`

Expected summary:

- `TotalHosts = 3`
- `AvailableHosts = 3`
- `UnavailableHosts = 0`
- `AverageCpuUsagePercent = 57.93`
- `AverageMemoryUsagePercent = 70.63`
- `AverageDiskUsagePercent = 64.23`

---

## Running the Project

### 1. Restore dependencies

```bash
dotnet restore
```

### 2. Build the solution

```bash
dotnet build
```

### 3. Run the CLI

```bash
dotnet run --project src/InfrastructureSnapshotReporter.Cli
```

---

## Excel Output

The application writes Excel reports to:

```text
samples/outputs/
```

Example file name:

```text
infrastructure-snapshot-YYYYMMDD-HHMMSS.xlsx
```

The generated workbook contains:

- **Snapshots** worksheet
- **Summary** worksheet

---

## Sample Console Output

```text
Infrastructure Snapshot Reporter started.
Authentication succeeded.
Retrieved 3 infrastructure snapshots.
TotalHosts: 3
AvailableHosts: 3
UnavailableHosts: 0
AverageCpuUsagePercent: 57.93
AverageMemoryUsagePercent: 70.63
AverageDiskUsagePercent: 64.23
Excel report saved at: samples/outputs/infrastructure-snapshot-YYYYMMDD-HHMMSS.xlsx
```

---

## Snapshot Fields

Each infrastructure snapshot contains:

- `HostName`
- `GroupName`
- `CpuUsagePercent`
- `MemoryUsagePercent`
- `DiskUsagePercent`
- `AvailabilityPercent`
- `Status`
- `CollectedAtUtc`

---

## Why This Project

This project was built to demonstrate practical software development skills in a realistic reporting and monitoring scenario, including:

- CLI application design
- configuration-driven execution
- mockable data collection workflows
- data filtering
- summary calculation
- Excel export generation
- operational reporting automation

---

## Future Improvements

Possible next steps for this project:

- integration with a real monitoring API
- CSV export support
- richer filtering and sorting options
- command-line arguments for runtime overrides
- JSON report generation
- test coverage expansion
- Docker support
- scheduling support for recurring snapshots

---

## Repository Goals

This repository is part of a backend and automation portfolio focused on:

- C# / .NET development
- operational tooling
- monitoring integrations
- reporting automation
- infrastructure-oriented software solutions

---

## Author

Built by **Nicolas** as part of a backend portfolio in **C# / .NET**.
