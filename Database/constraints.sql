USE AgriTechDB;
GO

-- SQL View supporting Cost vs Revenue / Profitability reports
CREATE OR ALTER VIEW vw_CropCycleProfitability AS
SELECT
    cc.CycleId,
    f.FullName                                        AS FarmerName,
    p.PlotName,
    p.AreaAcres,
    c.CropName,
    cc.Status,
    cc.HarvestedQty,
    ISNULL(iu.TotalInputCost, 0)                      AS TotalInputCost,
    ISNULL(s.TotalRevenue, 0)                         AS TotalRevenue,
    ISNULL(s.TotalCommission, 0)                      AS TotalCommission,
    ISNULL(s.TotalRevenue, 0)
        - ISNULL(iu.TotalInputCost, 0)
        - ISNULL(s.TotalCommission, 0)                AS NetProfit
FROM CropCycles cc
INNER JOIN Plots p   ON cc.PlotId = p.PlotId
INNER JOIN Farmers f ON p.FarmerId = f.FarmerId
INNER JOIN Crops c   ON cc.CropId = c.CropId
LEFT JOIN (
    SELECT CycleId, SUM(TotalCost) AS TotalInputCost
    FROM InputUsages
    GROUP BY CycleId
) iu ON cc.CycleId = iu.CycleId
LEFT JOIN (
    SELECT pl.CycleId,
           SUM(sa.SalePrice)     AS TotalRevenue,
           SUM(sa.CommissionAmt) AS TotalCommission
    FROM ProduceLots pl
    INNER JOIN Sales sa ON pl.LotId = sa.LotId
    GROUP BY pl.CycleId
) s ON cc.CycleId = s.CycleId;
GO

-- R1: Yield per acre per crop
SELECT
    c.CropName,
    SUM(cc.HarvestedQty)                              AS TotalHarvestQty,
    SUM(p.AreaAcres)                                  AS TotalAcres,
    CAST(SUM(cc.HarvestedQty) / NULLIF(SUM(p.AreaAcres), 0) AS DECIMAL(12,2)) AS YieldPerAcre
FROM CropCycles cc
INNER JOIN Crops c ON cc.CropId = c.CropId
INNER JOIN Plots p ON cc.PlotId = p.PlotId
WHERE cc.HarvestedQty > 0
GROUP BY c.CropName
ORDER BY YieldPerAcre DESC;
GO

-- R2: Cost versus revenue per crop cycle
SELECT
    CycleId,
    FarmerName,
    PlotName,
    CropName,
    Status,
    TotalInputCost,
    TotalRevenue,
    TotalCommission,
    NetProfit
FROM vw_CropCycleProfitability
ORDER BY CycleId;
GO

-- R3: Most profitable crops
SELECT
    CropName,
    COUNT(CycleId)                                    AS TotalCycles,
    SUM(TotalRevenue)                                 AS TotalRevenue,
    SUM(TotalInputCost)                               AS TotalInputCost,
    SUM(TotalCommission)                              AS TotalCommission,
    SUM(NetProfit)                                    AS TotalNetProfit
FROM vw_CropCycleProfitability
GROUP BY CropName
ORDER BY TotalNetProfit DESC;
GO