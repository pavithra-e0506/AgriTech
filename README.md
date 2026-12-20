# AgriTechPlatform — Agricultural Operations & Profitability Management System

## 1. Project Overview

**AgriTechPlatform** is a console-based agricultural operations management application built with **C# (.NET 11)**, **ADO.NET (`Microsoft.Data.SqlClient`)**, and **Microsoft SQL Server (`AgriTechDB`)**.

It manages the complete farm-to-market lifecycle: master data registration (Farmers, Plots, Crops, Inputs, Buyers), non-overlapping crop cycle planning, input usage with pesticide safety lockouts, harvest recording, produce lot listing, atomic transactional sales with commission tracking, automated harvest/safety alerts, audit logging, and executive profitability reports. The solution follows a clean layered architecture (`Entity`, `Dao`, `Services`, `Exceptions`, `Util`, `Main`) with decoupled interfaces, custom domain exceptions, parameterized SQL queries, and 24 automated NUnit + Moq unit tests.

---

## 2. Problem Statement & Objectives

### 2.1 Problem Statement

Agricultural operations managed through manual logs or disconnected spreadsheets frequently run into four core issues:

* **Plot Double-Booking:** Overlapping crop cycles are accidentally scheduled on the same plot, disrupting planting and harvest timelines.
* **Pesticide Safety Violations:** Restricted pesticides are applied too close to expected harvest dates, creating food safety and compliance risks.
* **Inventory Over-Listing:** Produce lots are listed for sale with quantities that exceed the actual harvested yield remaining for a cycle.
* **Revenue & Margin Leakage:** Lots are sold below reserve prices or without atomic updates to sale records, lot/cycle statuses, and audit trails.

### 2.2 Project Objectives

1. **Centralized Master Data Registry (FR1):** Maintain a normalized SQL Server catalog of farmers, plots, crops, agricultural inputs, and buyers with strict field and foreign-key validation.
2. **Compliant Crop Cycle & Input Tracking (FR2):** Schedule crop cycles with overlap protection (`BR1`) and enforce a 14-day pre-harvest lockout on restricted pesticides (`BR2`).
3. **Controlled Harvest-to-Lot Workflow (FR3):** Record actual harvests with date/status guards and ensure listed produce lots never exceed available un-lotted harvest (`BR3`).
4. **Atomic Sales & Profitability Reporting (FR4 & FR5):** Process sales at or above reserve price (`BR4`) inside a single `SqlTransaction` (`Commit` / `Rollback`), automatically compute commissions and net profit, trigger harvest/safety alerts, and log all state-changing actions in `AuditLogs`.

---

## 3. Main Features & Business Rules

### 3.1 Core Operations & Analytics

* **Full Master Data Operations:** Register and view `Farmer`, `Plot`, `Crop`, `Input`, and `Buyer` records with existence checks (`FarmerExists`, `PlotExists`, `CropExists`, `BuyerExists`).
* **Crop Cycle Lifecycle:** Plan cycles in `Planned` status, transition them to `Sown`, record actual harvests (`Harvested`), and automatically mark cycles `Sold` when all associated lots are sold.
* **Automated Cost & Commission Calculations:** Input usage costs (`UnitCost * Quantity`) and sale commissions (`Math.Round(salePrice * commissionRate, 2)`) strictly use C# `decimal` and SQL `DECIMAL` types.
* **Atomic Multi-Table Transactions:** `AgriTechDaoImpl.RecordSaleTransaction` inserts into `Sales`, updates `ProduceLots.Status` to `'Sold'`, conditionally updates `CropCycles.Status` to `'Sold'`, and writes an `AuditLogs` entry inside one `SqlTransaction` with automatic rollback on failure.
* **Automated Alerts & Smart Analytics:**
  * Startup alerts classify upcoming/overdue cycles into `HARVEST OVERDUE`, `HARVEST SOON`, and `PESTICIDE LOCKOUT (14d)`.
  * `GetYieldBenchmark` compares a cycle's yield per acre against the crop's historical average.
  * `GetSuggestedReservePrice` allocates input costs proportionally to lot size and applies the requested target profit margin.

### 3.2 Executive SQL Reports (R1–R3)

Powered by T-SQL joins, aggregations, grouping, and the `vw_CropCycleProfitability` SQL view:

1. **`GetYieldPerAcreReport()` (R1):** Aggregates harvested quantity and plot acreage per crop to rank crops by yield per acre.
2. **`GetCostVsRevenueReport()` (R2):** Reads from `vw_CropCycleProfitability` to display cycle-level `InputCost`, `Revenue`, `Commission`, and `NetProfit`.
3. **`GetMostProfitableCropsReport()` (R3):** Groups profitability data by crop to rank crops by total net profit across all cycles.

### 3.3 Business Rules (BR1 – BR4)

* **BR1 (`OverlappingCropCycleException`):** A plot cannot have two overlapping crop cycles.
* **BR2 (`RestrictedPesticideException`):** Restricted pesticides (`IsRestrictedPesticide = 1`) cannot be applied within **14 days** before a cycle's expected harvest date.
* **BR3 (`InsufficientHarvestException`):** The quantity of a newly listed produce lot cannot exceed the cycle's remaining un-lotted harvested quantity.
* **BR4 (`PriceBelowReserveException`):** A produce lot cannot be sold at a price lower than its `ReservePrice`.

### 3.4 Custom Exception Handling

All business rule violations and validation errors raise domain exceptions caught cleanly in `MainModule.cs` so the console app never crashes unexpectedly:

| Exception Class | Trigger Condition | Handling Behavior |
| :--- | :--- | :--- |
| `InvalidOperationRuleException` | Missing required fields, non-positive quantities/areas, early harvest date, already-`Sold` cycle/lot, invalid commission rate, negative margin | Rejects operation and displays a clear validation message |
| `RecordNotFoundException` | Querying or referencing a non-existent `FarmerId`, `PlotId`, `CropId`, `BuyerId`, `CycleId`, `InputId`, or `LotId` | Stops execution before DB writes and reports missing record |
| `OverlappingCropCycleException` | Planning a crop cycle whose dates overlap an existing cycle on the same plot (BR1) | Blocks cycle insertion |
| `RestrictedPesticideException` | Applying a restricted pesticide `< 14` days before expected harvest (BR2) | Blocks input usage logging |
| `InsufficientHarvestException` | Listing a produce lot larger than remaining un-lotted harvest (BR3) | Blocks lot creation |
| `PriceBelowReserveException` | Recording a sale below the lot's `ReservePrice` (BR4) | Rejects sale before starting SQL transaction |

---

## 4. System Architecture & Layered Design

The solution enforces clean separation of concerns (`Entity` → `Dao` → `Services` → `Main`):

* **`Entity/`:** Pure domain models (`Farmer`, `Plot`, `Crop`, `Input`, `Buyer`, `CropCycle`, `InputUsage`, `ProduceLot`, `Sale`, `AuditLog`) with zero database access logic.
* **`Exceptions/`:** Custom exception hierarchy representing business rule violations and missing records.
* **`Util/`:** `PropertyUtil.cs` manages SQL Server connection string loading.
* **`Dao/`:** `IAgriTechDao` interface and parameterized ADO.NET implementation (`AgriTechDaoImpl`), including `SqlTransaction` commit/rollback for sales.
* **`Services/`:** `IAgriTechService` interface and `AgriTechServiceImpl` containing all validation guards, BR1–BR4 enforcement, cost/commission calculations, alerts, and analytics.
* **`Main/`:** `MainModule.cs` interactive console UI driving master data, cycle planning, harvest/sales workflows, alerts, audit logs, and reports.

---

## 5. Project Folder Structure

```text
AgriTechPlatform/
├── .gitignore
├── README.md
├── Database/
│   ├── 01_Schema.sql              # 10-table AgriTechDB schema, constraints & indexes
│   ├── 02_SampleData.sql          # Seed records with dynamic alert date for Cycle 9
│   └── 03_Reports.sql             # vw_CropCycleProfitability view & R1–R3 queries
├── AgriTechPlatform.App/
│   ├── AgriTechPlatform.App.csproj
│   ├── Dao/
│   │   ├── IAgriTechDao.cs        # Data access interface
│   │   └── AgriTechDaoImpl.cs     # Parameterized ADO.NET & SqlTransaction implementation
│   ├── Entity/
│   │   ├── AuditLog.cs
│   │   ├── Buyer.cs
│   │   ├── Crop.cs
│   │   ├── CropCycle.cs
│   │   ├── Farmer.cs
│   │   ├── Input.cs
│   │   ├── InputUsage.cs
│   │   ├── Plot.cs
│   │   ├── ProduceLot.cs
│   │   └── Sale.cs
│   ├── Exceptions/                # Custom domain & validation exceptions
│   ├── Main/
│   │   └── MainModule.cs          # Interactive console UI
│   ├── Services/
│   │   ├── IAgriTechService.cs    # Service interface
│   │   └── AgriTechServiceImpl.cs # Business rules (BR1–BR4), guards & analytics
│   └── Util/
│       └── PropertyUtil.cs        # Connection string configuration
├── AgriTechPlatform.Tests/
│   ├── AgriTechPlatform.Tests.csproj
│   ├── AgriTechPlatform.cs        # 24 NUnit + Moq unit tests
│   └── TestResults/               # Generated (ignored by .gitignore)
└── coveragereport/                # Generated HTML coverage report (ignored by .gitignore)
```

---

## 6. Database Design (`AgriTechDB`)

### 6.1 Table Summary (10 Tables)

| Table Name | Purpose |
| :--- | :--- |
| **`Farmers`** | Registered farmers and contact/village details |
| **`Plots`** | Agricultural plots linked to farmers with acreage and soil type |
| **`Crops`** | Crop master catalog with category, expected duration, and unit |
| **`Inputs`** | Seeds, fertilizers, and pesticides including `IsRestrictedPesticide` flag |
| **`Buyers`** | Registered produce buyers and company/contact details |
| **`CropCycles`** | Crop planting schedules, status (`Planned`, `Sown`, `Harvested`, `Sold`), and harvest quantities |
| **`InputUsages`** | Input applications per cycle with calculated `TotalCost` |
| **`ProduceLots`** | Marketable lots carved out of harvested cycles with `ReservePrice` and status |
| **`Sales`** | Completed lot sales with `SalePrice`, `CommissionAmt`, and `SaleDate` |
| **`AuditLogs`** | Chronological audit trail of state-changing actions (`ActionName`, `EntityName`, `PerformedBy`) |

### 6.2 Integrity Constraints, Indexes & Views

* **Check Constraints:** Includes `CK_CropCycles_ActualHarvest` and `CK_Sales_Commission` alongside positive quantity/area and status checks.
* **Performance Indexes:** Added on key lookup/foreign-key columns to speed up overlap checks, joins, and reporting.
* **SQL View (`vw_CropCycleProfitability`):** Computes cycle-level `TotalRevenue`, `TotalInputCost`, `TotalCommission`, and `NetProfit` for profitability reporting.

---

## 7. Prerequisites & Setup

### 7.1 Requirements

* **.NET 11 SDK** (`net11.0`)
* **Microsoft SQL Server** (Express, Developer, or LocalDB) & **SQL Server Management Studio (SSMS)**
* **Git**

### 7.2 NuGet Packages

* **Main App (`AgriTechPlatform.App`):** `Microsoft.Data.SqlClient`
* **Test Project (`AgriTechPlatform.Tests`):** `NUnit`, `NUnit3TestAdapter`, `Moq`, `coverlet.collector`

### 7.3 Database Initialization

Run the SQL scripts in **SSMS** in the following order:

1. `Database/01_Schema.sql` — Creates `AgriTechDB`, all 10 tables, constraints, and indexes.
2. `Database/02_SampleData.sql` — Loads sample data (including dynamic alert date for Cycle 9).
3. `Database/03_Reports.sql` — Creates `vw_CropCycleProfitability` and verifies R1–R3 reports.

Update your local SQL Server connection string in `AgriTechPlatform.App/Util/PropertyUtil.cs` (or its backing config) before running the console app.

---

## 8. Running the Application

```powershell
# Restore & build the solution
dotnet restore
dotnet build

# Run the console application
dotnet run --project AgriTechPlatform.App
```

---

## 9. Unit Testing & Code Coverage

### 9.1 NUnit + Moq Test Suite (24 Passing Tests)

`AgriTechPlatform.Tests` verifies all business rules (`BR1`–`BR4`), edge-case guards, audit calls, alert mapping, and pricing calculations using mocked `IAgriTechDao` interactions:

* **FR1 (Master Data):** Farmer/Plot/Crop validation, missing `FarmerId`, zero plot area, invalid crop duration.
* **FR2 (BR1 & BR2):** Date-order check, missing `CropId`, overlapping cycles, `MarkCycleSown` guard, restricted pesticide `< 14` days (blocked) vs. `= 14` days (allowed).
* **FR3 (BR3):** Negative harvest qty, harvest date before `StartDate`, over-listing lot quantity vs. valid listing.
* **FR4 (BR4):** Price below reserve, already-`Sold` lot, non-existent `BuyerId`, valid sale commission calculation.
* **FR5 & Analytics:** Profit breakdown, alert classification (`HARVEST OVERDUE`, `HARVEST SOON`, `PESTICIDE LOCKOUT (14d)`), reserve price calculation, and negative margin guard.

### 9.2 Running Tests & Generating HTML Coverage Report

```powershell
# Run all 24 unit tests
dotnet test

# Collect Coverlet Cobertura coverage
dotnet test --collect:"XPlat Code Coverage"

# Generate filtered HTML report (Services & Exceptions)
reportgenerator `
  -reports:"AgriTechPlatform.Tests\TestResults\**\coverage.cobertura.xml" `
  -targetdir:"coveragereport" `
  -reporttypes:Html `
  -classfilters:"+AgriTechPlatform.App.Services.*;+AgriTechPlatform.App.Exceptions.*"

# Open HTML report in browser
start coveragereport\index.html
```

* **Service & Exception Coverage:** **71% line coverage / 60.8% branch coverage**.
* **UI & ADO.NET DAO Layers:** Excluded from unit test metrics and verified via SSMS script execution and manual console walkthroughs.

---

## 10. Assumptions 

* **Assumptions:**
  * Restricted pesticide compliance is enforced against the cycle's `ExpectedHarvestDate` with a strict 14-day minimum lockout window.
  * Commission rates are passed as decimals between `0` and `1` (e.g., `0.05` = 5%).
  * All monetary and quantity calculations use `decimal` in C# and `DECIMAL` in SQL Server to avoid floating-point precision loss.
