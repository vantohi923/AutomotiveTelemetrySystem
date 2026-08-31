# Automotive Telemetry Processing & Risk Evaluation System

An automotive telemetry analysis desktop application built in C# (.NET) following a modular multi-tier architecture, unit-tested with MSTest, and featuring real-time data visualization via LiveCharts.

## System Architecture

The solution is decoupled into three primary layers:

* **`TelemetryCore` (.NET Class Library):**
  * Core domain entities (`SensorTelemetry`, `WarningLevel`).
  * Risk evaluation business logic (`TelemetryProcessor` via `ITelemetryProcessor`).
  * CSV data streaming and ingestion (`CsvTelemetryReader`).
* **`AutomotiveTelemetryUI` (Windows Forms Application):**
  * Interactive UI with telemetry grid mapping using data binding.
  * Real-time metrics visualization (Speed vs. Distance) powered by `LiveCharts.WinForms`.
  * External CSV file import capabilities.
* **`TelemetryCore.Tests` (MSTest Suite):**
  * Automated unit tests covering edge-case risk evaluations (`EmergencyBrake`, `Warning`, `Safe`, `Idle`).

## Risk Evaluation Matrix

| Condition | Risk Level | Description |
|---|---|---|
| `Speed <= 0` | `Idle` | Vehicle is stationary |
| `Distance <= 5m` | `EmergencyBrake` | Critical collision threshold |
| `Distance <= 15m` AND `Speed >= 50 km/h` | `Warning` | High closure speed / braking caution |
| Otherwise | `Safe` | Standard operational bounds |

## CSV Data Format

The CSV ingestion parser expects comma-separated telemetry streams formatted as follows:

```csv
TimestampSeconds,DistanceMeters,SpeedKmph
1,35.0,50.0
2,22.0,52.0
3,14.0,55.0
4,3.5,40.0
