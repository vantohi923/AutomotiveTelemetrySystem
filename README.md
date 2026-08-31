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

## Getting Started

### Prerequisites
* Visual Studio 2022 / 2019 with `.NET desktop development` workload installed.
* .NET Framework runtime environment.

### Running the Application
1. Clone the repository:
   ```bash
   git clone [https://github.com/vantohi923/AutomotiveTelemetrySystem.git](https://github.com/vantohi923/AutomotiveTelemetrySystem.git)
