# AgriTechPlatform — Precision Farming and Farm-to-Market Platform

## 1. Project Overview

**AgriTechPlatform** is a console-based agricultural operations management application which manages the complete farm-to-market lifecycle: master data registration (Farmers, Plots, Crops, Inputs, Buyers), non-overlapping crop cycle planning, input usage with pesticide safety lockouts, harvest recording, produce lot listing, atomic transactional sales with commission tracking, automated harvest/safety alerts, audit logging, and executive profitability reports. 

---

## 2. Problem Statement & Objectives

### 2.1 Problem Statement

Agricultural operations managed through manual logs or disconnected spreadsheets frequently run into four core issues:

- **Plot Double-Booking:** Overlapping crop cycles are accidentally scheduled on the same plot, disrupting planting and harvest timelines.
- **Pesticide Safety Violations:** Restricted pesticides are applied too close to expected harvest dates, creating food safety and compliance risks.
- **Inventory Over-Listing:** Produce lots are listed for sale with quantities that exceed the actual harvested yield remaining for a cycle.
- **Revenue & Margin Leakage:** Lots are sold below reserve prices or without atomic updates to sale records, lot/cycle statuses, and audit trails.

### 2.2 Project Objectives

1. **Centralized Master Data Registry (FR1):** Maintain a normalized SQL Server catalog of farmers, plots, crops, agricultural inputs, and buyers with strict field and foreign-key validation.
2. **Compliant Crop Cycle & Input Tracking (FR2):** Schedule crop cycles with overlap protection (`BR1`) and enforce a 14-day pre-harvest lockout on restricted pesticides (`BR2`).
3. **Controlled Harvest-to-Lot Workflow (FR3):** Record actual harvests with date/status guards and ensure listed produce lots never exceed available un-lotted harvest (`BR3`).
4. **Atomic Sales & Profitability Reporting (FR4 & FR5):** Process sales at or above reserve price (`BR4`) inside a single `SqlTransaction` (`Commit` / `Rollback`), automatically compute commissions and net profit, trigger harvest/safety alerts, and log all state-changing actions in `AuditLogs`.

---

## 3. Core Features, Application Menu & Role-Based Access

### 3.1 Key Capabilities

- **Full Master Data Operations:** Register and view `Farmer`, `Plot`, `Crop`, `Input`, and `Buyer` records with existence checks (`FarmerExists`, `PlotExists`, `CropExists`, `BuyerExists`).
- **Crop Cycle Lifecycle:** Plan cycles in `Planned` status, transition them to `Sown`, record actual harvests (`Harvested`), and automatically mark cycles `Sold` when all associated lots are sold.
- **Automated Cost & Commission Calculations:** Input usage costs (`UnitCost * Quantity`) and sale commissions (`Math.Round(salePrice * commissionRate, 2)`) strictly use C# `decimal` and SQL `DECIMAL` types.
- **Atomic Multi-Table Transactions:** `AgriTechDaoImpl.RecordSaleTransaction` inserts into `Sales`, updates `ProduceLots.Status` to `'Sold'`, conditionally updates `CropCycles.Status` to `'Sold'`, and writes an `AuditLogs` entry inside one `SqlTransaction` with automatic rollback on failure.
- **Automated Alerts & Smart Analytics:**
  - Startup alerts classify upcoming/overdue cycles into `HARVEST OVERDUE`, `HARVEST SOON`, and `PESTICIDE LOCKOUT (14d)`.
  - `GetYieldBenchmark` compares a cycle's yield per acre against the crop's historical average.
  - `GetSuggestedReservePrice` allocates input costs proportionally to lot size and applies the requested target profit margin.
- **UI Localization (`Main/Localization.cs`):** Dictionary-based English / Tamil menu toggle isolated in the UI layer, leaving services, DAO, and unit tests untouched.

### 3.2 Application Menu (Role-Based Console Flow)

At startup, **`AgriTechPlatform`** automatically checks `AgriTechDB` and displays any active **`HARVEST OVERDUE`**, **`HARVEST SOON`**, or **`PESTICIDE LOCKOUT (14d)`** alerts before prompting you to select a role:

```text
====================================================
   AgriTechPlatform — Select Active Role
====================================================
  1. Farmer
  2. Agronomist
  3. Buyer
  4. Admin
  0. Exit
```

Once a role is selected, `Main/MainModule.cs` displays only the actions permitted for that role:

- **Farmer Menu:** Register Farmers & Plots · Plan & Mark Crop Cycles as Sown · Record Harvests · List Produce Lots · Analyse Crop Cycle Profit · View Reports (R1–R3) · View Active Alerts · Switch Role
- **Agronomist Menu:** Register Crops & Durations · Log Input Usage (Seeds / Fertilizers / Pesticides) · View Yield Benchmarks vs. Crop Average · View Reports (R1–R3) · View Active Alerts · Switch Role
- **Buyer Menu:** Register Buyers · Browse Listed Produce Lots · Record Sale of Lot (Transactional) · View Reports (R1–R3) · View Active Alerts · Switch Role
- **Admin Menu:** Full access to all Farmer, Agronomist, and Buyer actions · View Recent Audit Logs (Last 20) · Switch Role

---

## 4. Detailed Business Rules & Exception Handling

All four core business rules are enforced inside `AgriTechServiceImpl` before any write operation executes against `AgriTechDB`.

### 4.1 Business Rules (BR1–BR4)

#### BR1 — Non-Overlapping Crop Cycles (`PlanCropCycle`)
- **Rule:** A single plot cannot host two crop cycles whose date ranges (`StartDate` to `ExpectedHarvestDate`) overlap.
- **Validation Steps:**
  1. Verifies `ExpectedHarvestDate > StartDate` (otherwise throws `InvalidOperationRuleException`).
  2. Verifies `PlotExists(plotId)` and `CropExists(cropId)` (otherwise throws `RecordNotFoundException`).
  3. Calls `_dao.HasOverlappingCycle(plotId, start, end)`. If `true`, throws `OverlappingCropCycleException` and blocks `InsertCropCycle`.
- **Audit:** On success, writes a `PLAN_CYCLE` audit entry with entity `CropCycle` and the new `CycleId`.

#### BR2 — 14-Day Restricted Pesticide Lockout (`LogInputUsage`)
- **Rule:** Restricted pesticides (`IsRestrictedPesticide = 1`) cannot be applied fewer than **14 days** before a cycle's `ExpectedHarvestDate`.
- **Boundary Behavior:**
  - `< 14` days before harvest (e.g., 10 days) → **Blocked** (`RestrictedPesticideException`).
  - `= 14` days before harvest → **Allowed** (exact boundary covered by unit tests).
  - Non-restricted inputs (seeds, fertilizers) → Allowed during the active cycle.
- **Cost Calculation:** Computes `TotalCost = Quantity * UnitCost` using `decimal` before calling `_dao.InsertInputUsage(usage, totalCost)`.

#### BR3 — Harvest Quantity Cap (`ListProduceLot`)
- **Rule:** The cumulative quantity of all `ProduceLots` listed for a crop cycle cannot exceed its recorded `HarvestedQty`.
- **Validation Steps:**
  1. Fetches `harvestedQty = _dao.GetCycleHarvestedQty(cycleId)`.
  2. Fetches `alreadyListed = _dao.GetTotalListedQtyForCycle(cycleId)`.
  3. Checks `alreadyListed + lot.Quantity > harvestedQty`. If exceeded, throws `InsufficientHarvestException` and blocks `InsertProduceLot`.

#### BR4 — Reserve Price Protection & Atomic Sale (`RecordSale`)
- **Rule:** A produce lot can only be sold if its status is `Listed`, the buyer exists, and `SalePrice >= ReservePrice`.
- **Validation Steps:**
  1. Fetches `(CycleId, ReservePrice, Status)` via `_dao.GetLotForSale(lotId)`.
  2. If `Status != "Listed"` → throws `InvalidOperationRuleException`.
  3. If `SalePrice < ReservePrice` → throws `PriceBelowReserveException` (sale rejected before opening a SQL transaction).
  4. If `!_dao.BuyerExists(buyerId)` → throws `RecordNotFoundException`.
  5. Computes `commission = Math.Round(salePrice * commissionRate, 2)` and executes `_dao.RecordSaleTransaction(...)` inside a single `SqlTransaction` (`Sales` insert + `ProduceLots` → `Sold` + conditional `CropCycles` → `Sold` + `AuditLogs` insert).

### 4.2 Exception Handling Architecture

The project uses a **two-layer pattern**: the **Service layer throws** strongly typed domain exceptions (inheriting from `AgriTechException`), and the **UI layer (`MainModule.cs`) catches** them in a centralized `try/catch` loop so the app never crashes with an unhandled stack trace.

| Exception Class | Trigger Condition | UI Display / Behavior |
| :--- | :--- | :--- |
| `OverlappingCropCycleException` | Overlapping crop cycle dates on the same plot (`BR1`) | `[RULE ERROR]` — Blocks cycle insertion |
| `RestrictedPesticideException` | Restricted pesticide applied `< 14` days before harvest (`BR2`) | `[RULE ERROR]` — Blocks input usage logging |
| `InsufficientHarvestException` | Listing a lot larger than remaining un-lotted harvest (`BR3`) | `[RULE ERROR]` — Blocks lot creation |
| `PriceBelowReserveException` | Recording a sale below the lot's `ReservePrice` (`BR4`) | `[RULE ERROR]` — Rejects sale before DB transaction |
| `RecordNotFoundException` | Non-existent `FarmerId`, `PlotId`, `CropId`, `BuyerId`, `CycleId`, `InputId`, or `LotId` | `[NOT FOUND]` — Stops execution before DB writes |
| `InvalidOperationRuleException` | Missing fields, non-positive values, early harvest date, already-`Sold` cycle/lot, invalid commission/margin | `[VALIDATION ERROR]` — Rejects operation cleanly |
| `AgriTechException` | Base domain exception fallback | `[APP ERROR]` — Displays error message |

- **Input Boundary Guards:** Console helpers (`ReadNonEmptyString`, `ReadPositiveInt`, `ReadPositiveDecimal`, `ReadDate`) loop until the user enters valid formatting, catching typos before they reach the service layer.

---

## 5. System Architecture & Project Structure

### 5.1 Layered Design (`Entity` → `Dao` → `Services` → `Main`)

- **`Entity/`:** Pure domain models (`Farmer`, `Plot`, `Crop`, `Input`, `Buyer`, `CropCycle`, `InputUsage`, `ProduceLot`, `Sale`, `AuditLog`) with zero database access logic.
- **`Exceptions/`:** Custom exception hierarchy representing business rule violations and missing records.
- **`Util/`:** `PropertyUtil.cs` reads `appsettings.json` via `Microsoft.Extensions.Configuration.Json`, and `DBConnection.cs` provides SQL Server connections via `Microsoft.Data.SqlClient`.
- **`Dao/`:** `IAgriTechDao` interface and parameterized ADO.NET implementation (`AgriTechDaoImpl`), including `SqlTransaction` commit/rollback for sales.
- **`Services/`:** `IAgriTechService` interface and `AgriTechServiceImpl` containing all validation guards, `BR1`–`BR4` enforcement, cost/commission calculations, alerts, and analytics.
- **`Main/`:** `MainModule.cs` interactive console UI and `Localization.cs` English/Tamil helper.

### 5.2 Folder Structure

*(Build outputs such as `bin/`, `obj/`, `TestResults/`, and `coveragereport/` are excluded by `.gitignore`.)*

```text
AgriTechPlatform/
├── AgriTechPlatform.slnx
├── .gitignore
├── README.md
├── Database/
│   ├── schema.sql                 # 10-table AgriTechDB schema & indexes
│   ├── constraints.sql            # Check & integrity constraints
│   └── sample_data.sql            # Seed records with dynamic alert date
├── Docs/
│   └── er-diagram.png             # Database ER diagram screenshot
├── AgriTechPlatform.App/
│   ├── AgriTechPlatform.App.csproj
│   ├── appsettings.json           # AgriTechDB connection string (copied to output)
│   ├── Program.cs                 # Application entry point
│   ├── Dao/                       # IAgriTechDao & parameterized ADO.NET AgriTechDaoImpl
│   ├── Entity/                    # 10 domain model classes
│   ├── Exceptions/                # Custom domain & validation exceptions
│   ├── Main/                      # MainModule.cs (console UI) & Localization.cs
│   ├── Services/                  # IAgriTechService & AgriTechServiceImpl (BR1–BR4)
│   └── Util/                      # PropertyUtil.cs & DBConnection.cs
└── AgriTechPlatform.Tests/
    ├── AgriTechPlatform.Tests.csproj
    └── AgriTechServiceTests.cs    # 42 NUnit + Moq unit tests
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

### 6.2 Integrity Constraints, Indexes & Executive Reports (R1–R3)

- **Check Constraints (`constraints.sql`):** Includes `CK_CropCycles_ActualHarvest` and `CK_Sales_Commission` alongside positive quantity/area and status checks.
- **Performance Indexes:** Added on key lookup/foreign-key columns to speed up overlap checks, joins, and reporting.
- **SQL View (`vw_CropCycleProfitability`):** Computes cycle-level `TotalRevenue`, `TotalInputCost`, `TotalCommission`, and `NetProfit`.
- **R1 — `GetYieldPerAcreReport()`:** Aggregates harvested quantity and plot acreage per crop to rank crops by yield per acre.
- **R2 — `GetCostVsRevenueReport()`:** Reads from `vw_CropCycleProfitability` to display cycle-level `InputCost`, `Revenue`, `Commission`, and `NetProfit`.
- **R3 — `GetMostProfitableCropsReport()`:** Groups profitability data by crop to rank crops by total net profit across all cycles.

### 6.3 Database ER Diagram

![AgriTechDB ER Diagram](Docs/ER_Diagram.png)

*(Relationships shown above map `Farmer → Plot → CropCycle ← Crop`, `CropCycle → InputUsage ← Input`, and `CropCycle → ProduceLot → Sale ← Buyer`; `AuditLogs` is maintained as a standalone chronological audit table.)*

---

## 7. Setup & Execution (Application & Unit Tests)

### 7.1 Prerequisites

- **.NET 11 SDK** (`net11.0`)
- **Microsoft SQL Server** (Express, Developer, or LocalDB) & **SQL Server Management Studio (SSMS)**
- **Git**
- **ReportGenerator Global Tool** (optional, for HTML coverage reports):
  ```powershell
  dotnet tool install -g dotnet-reportgenerator-globaltool
  ```

### 7.2 NuGet Packages

- **Main App (`AgriTechPlatform.App`):** `Microsoft.Data.SqlClient`, `Microsoft.Extensions.Configuration.Json`
- **Test Project (`AgriTechPlatform.Tests`):** `NUnit`, `NUnit3TestAdapter`, `Moq`, `coverlet.collector`

### 7.3 Application Setup & Execution (`AgriTechPlatform.App`)

1. **Initialize the Database (`AgriTechDB`)** — Open **SSMS** and execute the scripts in order:
   - `Database/schema.sql` — Creates `AgriTechDB`, all 10 tables, and indexes.
   - `Database/constraints.sql` — Adds check and integrity constraints.
   - `Database/sample_data.sql` — Loads seed data (including the dynamic alert date for Cycle #9).
2. **Configure Connection String** — Open `AgriTechPlatform.App/appsettings.json` and update the SQL Server connection string to match your local instance.
3. **Restore, Build & Run** (from the solution root `AgriTechPlatform/`):
   ```powershell
   dotnet restore
   dotnet build
   dotnet run --project AgriTechPlatform.App
   ```

### 7.4 Unit Tests & Coverage Execution (`AgriTechPlatform.Tests`)

From the solution root (`AgriTechPlatform/`):

```powershell
# 1. Remove previous test & coverage artifacts (recommended for a clean single-run report)
Remove-Item -Recurse -Force AgriTechPlatform.Tests\TestResults -ErrorAction SilentlyContinue
Remove-Item -Recurse -Force coveragereport -ErrorAction SilentlyContinue

# 2. Run all 42 NUnit + Moq unit tests and collect Cobertura coverage
dotnet test --collect:"XPlat Code Coverage"

# 3. Generate the filtered HTML coverage report (Services & Exceptions layers)
reportgenerator `
  -reports:"AgriTechPlatform.Tests\TestResults\*\coverage.cobertura.xml" `
  -targetdir:"coveragereport" `
  -reporttypes:Html `
  -classfilters:"+AgriTechPlatform.App.Services.*;+AgriTechPlatform.App.Exceptions.*"

# 4. Open the report in your default browser
start coveragereport\index.html
```

> **Note:** `-classfilters` restricts the coverage report to `AgriTechPlatform.App.Services.*` and `AgriTechPlatform.App.Exceptions.*` so metrics reflect pure business logic and domain exception handling. The console UI (`MainModule.cs`) and direct SQL Server DAO (`AgriTechDaoImpl.cs`) are excluded from unit test metrics and verified via SSMS scripts and live console walkthroughs.

---

## 8. Unit Testing, Test Results & Coverage Report

### 8.1 Test Suite Overview (`AgriTechServiceTests.cs`)

`AgriTechPlatform.Tests` uses **NUnit + Moq** to isolate `AgriTechServiceImpl` from SQL Server and verify:

- **FR1 (Master Data):** Farmer (valid, missing name, missing email), Plot (valid, missing farmer, zero area), Crop (valid, invalid duration), and Buyer (valid, missing phone) validations and audit calls.
- **FR2 (`BR1` & `BR2`):** Date-order guard, missing plot/crop, overlapping cycle (`OverlappingCropCycleException`), valid plan + audit, `MarkCycleSown` (valid & invalid), zero quantity, restricted pesticide `< 14` days (blocked) vs. `= 14` days (allowed), and non-restricted inputs within 14 days.
- **FR3 (`BR3`):** Harvest negative quantity, early date, already-`Sold` cycle guard, valid harvest + audit, lot zero quantity, negative reserve price, over-listing (`InsufficientHarvestException`), and valid lot listing.
- **FR4 (`BR4`):** Negative sale price, invalid commission rate, price below reserve (`PriceBelowReserveException`), already-`Sold` lot, missing buyer, and valid sale commission calculation inside `RecordSaleTransaction`.
- **FR5 & Analytics:** Profit breakdown, alert mapping (`HARVEST OVERDUE`, `HARVEST SOON`, `PESTICIDE LOCKOUT (14d)`), suggested reserve price & negative margin guard, yield benchmark missing-cycle guard, plus delegation checks for master-data getters, audit logs, and reports.

### 8.2 Test Results & Coverage Summary

![Coverlet HTML Coverage Report](Docs/CoverageReport.png)

The **42 passing NUnit + Moq unit tests** in `AgriTechServiceTests.cs` produce the following Coverlet Cobertura coverage across the `Services` and `Exceptions` layers:

| Metric | Result |
| :--- | :---: |
| **Total Passing Tests** | **`42`** |
| **Line Coverage** | **`92.7%`** (`154 / 166`) |
| **Branch Coverage** | **`83.6%`** (`77 / 92`) |
| **Risk Hotspots** | **`0`** |

---

## 9. Live Demo Scenarios

1. **Startup Alerts (Admin / Farmer):** Run `dotnet run --project AgriTechPlatform.App` to display the automatic `[HARVEST SOON]` alert for **Cycle #9 (`East Ridge` — Groundnut, 7 days left)** triggered directly from SQL Server data.
2. **Executive Report R2 (Cost vs. Revenue):** Select **Report: Cost vs Revenue per Crop Cycle** to show live SQL profitability calculations across the seeded cycles.
3. **Rule Enforcement Live (BR2 / BR4):** Attempt to log a restricted pesticide within 14 days of harvest (`RestrictedPesticideException`) or record a sale below the lot's reserve price (`PriceBelowReserveException`).
4. **Master Data & Audit Log:** Register a new Farmer, note the generated ID, then open **Admin → View Recent Audit Logs** to verify the persisted `AuditLogs` record.
5. **Unit Tests & Coverage Report:** Open `coveragereport/index.html` to showcase **42 passing tests**, **92.7% line coverage**, **83.6% branch coverage**, and **0 risk hotspots**.

---

## 10. Assumptions & Limitations

### Assumptions
- Restricted pesticide compliance is enforced against the cycle's `ExpectedHarvestDate` with a strict 14-day minimum lockout window.
- Commission rates are passed as decimals between `0` and `1` (e.g., `0.05` = 5%).
- All monetary and quantity calculations use `decimal` in C# and `DECIMAL` in SQL Server to avoid floating-point precision loss.

### Known Limitations
- **Tamil Console Rendering:** The `Localization.cs` toggle outputs valid UTF-8 Tamil text, though standard Windows monospace terminals (`VS Code` / `PowerShell`) have limited Indic vowel-shaping support. Copy-pasting the output displays the exact Tamil Unicode text.
