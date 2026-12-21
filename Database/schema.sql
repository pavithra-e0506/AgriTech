CREATE DATABASE AgriTechDB;
GO

USE AgriTechDB;
GO

-- 1. Farmers
CREATE TABLE Farmers (
    FarmerId      INT IDENTITY(1,1) PRIMARY KEY,
    FullName      NVARCHAR(100) NOT NULL,
    Phone         VARCHAR(20)   NOT NULL UNIQUE,
    Email         VARCHAR(100)  NOT NULL UNIQUE,
    Village       NVARCHAR(100) NOT NULL,
    CreatedAt     DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME()
);
GO

-- 2. Plots (One-to-Many: Farmers -> Plots)
CREATE TABLE Plots (
    PlotId        INT IDENTITY(1,1) PRIMARY KEY,
    FarmerId      INT           NOT NULL,
    PlotName      NVARCHAR(100) NOT NULL,
    AreaAcres     DECIMAL(10,2) NOT NULL CHECK (AreaAcres > 0),
    SoilType      NVARCHAR(50)  NOT NULL,
    Location      NVARCHAR(150) NOT NULL,
    CONSTRAINT FK_Plots_Farmers FOREIGN KEY (FarmerId) REFERENCES Farmers(FarmerId),
    CONSTRAINT UQ_Plots_Farmer_Name UNIQUE (FarmerId, PlotName)
);
GO

-- 3. Crops
CREATE TABLE Crops (
    CropId               INT IDENTITY(1,1) PRIMARY KEY,
    CropName             NVARCHAR(100) NOT NULL UNIQUE,
    Category             NVARCHAR(50)  NOT NULL,
    ExpectedDurationDays INT           NOT NULL CHECK (ExpectedDurationDays > 0),
    Unit                 VARCHAR(20)   NOT NULL DEFAULT 'kg'
);
GO

-- 4. CropCycles (Links Plots & Crops; Lifecycle: Planned -> Sown -> Harvested -> Sold)
CREATE TABLE CropCycles (
    CycleId              INT IDENTITY(1,1) PRIMARY KEY,
    PlotId               INT           NOT NULL,
    CropId               INT           NOT NULL,
    StartDate            DATE          NOT NULL,
    ExpectedHarvestDate  DATE          NOT NULL,
    ActualHarvestDate    DATE          NULL,
    HarvestedQty         DECIMAL(12,2) NOT NULL DEFAULT 0 CHECK (HarvestedQty >= 0),
    Status               VARCHAR(20)   NOT NULL DEFAULT 'Planned'
                         CHECK (Status IN ('Planned', 'Sown', 'Harvested', 'Sold')),
    CONSTRAINT FK_CropCycles_Plots FOREIGN KEY (PlotId) REFERENCES Plots(PlotId),
    CONSTRAINT FK_CropCycles_Crops FOREIGN KEY (CropId) REFERENCES Crops(CropId),
    CONSTRAINT CK_CropCycles_Dates CHECK (ExpectedHarvestDate >= StartDate),
    CONSTRAINT CK_CropCycles_ActualHarvest CHECK (ActualHarvestDate IS NULL OR ActualHarvestDate >= StartDate)
);
GO

-- 5. Inputs (Seeds, Fertilizers, Pesticides)
CREATE TABLE Inputs (
    InputId               INT IDENTITY(1,1) PRIMARY KEY,
    InputName             NVARCHAR(100) NOT NULL UNIQUE,
    InputType             VARCHAR(30)   NOT NULL
                          CHECK (InputType IN ('Seed', 'Fertilizer', 'Pesticide', 'Other')),
    UnitCost              DECIMAL(10,2) NOT NULL CHECK (UnitCost >= 0),
    Unit                  VARCHAR(20)   NOT NULL,
    IsRestrictedPesticide BIT           NOT NULL DEFAULT 0
);
GO

-- 6. InputUsages (Junction Table for Many-to-Many: CropCycles <-> Inputs)
CREATE TABLE InputUsages (
    UsageId       INT IDENTITY(1,1) PRIMARY KEY,
    CycleId       INT           NOT NULL,
    InputId       INT           NOT NULL,
    Quantity      DECIMAL(10,2) NOT NULL CHECK (Quantity > 0),
    AppliedDate   DATE          NOT NULL,
    TotalCost     DECIMAL(12,2) NOT NULL CHECK (TotalCost >= 0),
    CONSTRAINT FK_InputUsages_CropCycles FOREIGN KEY (CycleId) REFERENCES CropCycles(CycleId),
    CONSTRAINT FK_InputUsages_Inputs     FOREIGN KEY (InputId) REFERENCES Inputs(InputId)
);
GO

-- 7. ProduceLots (One-to-Many: CropCycles -> ProduceLots)
CREATE TABLE ProduceLots (
    LotId         INT IDENTITY(1,1) PRIMARY KEY,
    CycleId       INT           NOT NULL,
    LotCode       VARCHAR(50)   NOT NULL UNIQUE,
    Quantity      DECIMAL(12,2) NOT NULL CHECK (Quantity > 0),
    ReservePrice  DECIMAL(12,2) NOT NULL CHECK (ReservePrice >= 0),
    Status        VARCHAR(20)   NOT NULL DEFAULT 'Listed'
                  CHECK (Status IN ('Listed', 'Sold')),
    ListedDate    DATE          NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    CONSTRAINT FK_ProduceLots_CropCycles FOREIGN KEY (CycleId) REFERENCES CropCycles(CycleId)
);
GO

-- 8. Buyers
CREATE TABLE Buyers (
    BuyerId       INT IDENTITY(1,1) PRIMARY KEY,
    BuyerName     NVARCHAR(100) NOT NULL,
    CompanyName   NVARCHAR(150) NULL,
    Phone         VARCHAR(20)   NOT NULL UNIQUE,
    Email         VARCHAR(100)  NOT NULL UNIQUE,
    City          NVARCHAR(100) NOT NULL
);
GO

-- 9. Sales (Main transaction table: links ProduceLots & Buyers)
CREATE TABLE Sales (
    SaleId        INT IDENTITY(1,1) PRIMARY KEY,
    LotId         INT           NOT NULL UNIQUE,
    BuyerId       INT           NOT NULL,
    SalePrice     DECIMAL(12,2) NOT NULL CHECK (SalePrice >= 0),
    CommissionAmt DECIMAL(12,2) NOT NULL CHECK (CommissionAmt >= 0),
    SaleDate      DATE          NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    CONSTRAINT FK_Sales_ProduceLots FOREIGN KEY (LotId)   REFERENCES ProduceLots(LotId),
    CONSTRAINT FK_Sales_Buyers      FOREIGN KEY (BuyerId) REFERENCES Buyers(BuyerId),
    CONSTRAINT CK_Sales_Commission CHECK (CommissionAmt <= SalePrice)
);
GO

CREATE TABLE AuditLogs (
    AuditId     INT IDENTITY(1,1) PRIMARY KEY,
    ActionName  VARCHAR(50)   NOT NULL,
    EntityName  VARCHAR(50)   NOT NULL,
    RecordId    INT           NULL,
    PerformedBy VARCHAR(50)   NOT NULL DEFAULT 'System',
    Details     NVARCHAR(500) NOT NULL,
    LoggedAt    DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME()
);
GO